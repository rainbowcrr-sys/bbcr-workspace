#!/usr/bin/env python3
"""Unity 状态跨 VM 迁移：收集 -> zip -> 加密；或解密 -> 还原。
只用标准库。密钥由各机共有的 GH_TOKEN(PUSH_PAT) 派生，或读 C:\\run\\unity-state-key.txt。
public 仓库里只放密文，登录 token / 许可证不会明文外泄。
用法: unity_state_crypto.py save <repo_root> | restore <repo_root>
"""
import os, sys, io, json, zipfile, hashlib, hmac, base64, shutil

MAGIC = b'BBCRSTATE1'
BLOCK = 32

def get_key():
    # 每台 VM 都持有同一个 PUSH_PAT（服务环境 GH_TOKEN / workflow env GH_TOKEN），
    # 用它派生密钥，保证跨机器可解；public 仓库里只有密文，没有 PAT 解不开。
    k = (os.environ.get('UNITY_STATE_KEY') or os.environ.get('GH_TOKEN') or '').strip()
    if not k:
        p = r'C:\run\unity-state-key.txt'
        if os.path.isfile(p):
            k = open(p, encoding='utf-8', errors='ignore').read().strip()
    if not k:
        raise SystemExit('FATAL: 缺少密钥（GH_TOKEN / UNITY_STATE_KEY / key 文件）')
    return hashlib.sha256(k.encode('utf-8')).digest()

def _ks(key, nonce, n):
    out = bytearray()
    i = 0
    while len(out) < n:
        out += hmac.new(key, nonce + i.to_bytes(4, 'big'), hashlib.sha256).digest()
        i += 1
    return bytes(out[:n])

def enc(data, key):
    nonce = os.urandom(16)
    ct = bytes(a ^ b for a, b in zip(data, _ks(key, nonce, len(data))))
    mac = hmac.new(key, nonce + ct, hashlib.sha256).digest()
    return MAGIC + nonce + mac + ct

def dec(blob, key):
    if blob[:len(MAGIC)] != MAGIC: raise ValueError('bad magic')
    p = len(MAGIC); nonce = blob[p:p+16]; p += 16
    mac = blob[p:p+32]; p += 32
    ct = blob[p:]
    if not hmac.compare_digest(mac, hmac.new(key, nonce + ct, hashlib.sha256).digest()):
        raise ValueError('MAC 校验失败（密钥不一致或文件损坏）')
    return bytes(a ^ b for a, b in zip(ct, _ks(key, nonce, len(ct))))

SKIP_DIR = {'logs', 'gpucache', 'shadercache', 'crashpad', 'temp', 'tmp'}
MAX_ONE = 6 * 1024 * 1024
MAX_ALL = 24 * 1024 * 1024

def walk(src, prefix, out, total):
    if not os.path.isdir(src): return total
    for base, dirs, files in os.walk(src):
        dirs[:] = [d for d in dirs if d.lower() not in SKIP_DIR]
        for fn in files:
            fp = os.path.join(base, fn)
            try: sz = os.path.getsize(fp)
            except OSError: continue
            if sz > MAX_ONE: continue
            rel = os.path.relpath(fp, src).replace('\\', '/')
            if total + sz > MAX_ALL: return total
            try: data = open(fp, 'rb').read()
            except OSError: continue
            out[prefix + rel] = data
            total += sz
    return total

def collect(root):
    app = os.environ.get('APPDATA', '')
    loc = os.environ.get('LOCALAPPDATA', '')
    up = os.path.expanduser('~')
    out = {}; total = 0
    specs = [
        (os.path.join(app, 'UnityHub'), 'UnityHub/'),
        (r'C:\ProgramData\Unity', 'ProgramDataUnity/'),
        (os.path.join(loc, 'Unity', 'licenses'), 'LocalUnityLicenses/'),
        (os.path.join(loc, 'VirtualStore', 'ProgramData', 'Unity'), 'VirtualStoreUnity/'),
        (os.path.join(root, 'UserSettings'), 'ProjectUserSettings/'),
    ]
    # 多用户兜底（自动登录账户与 runner 账户可能不同）
    for u in os.listdir(r'C:\Users') if os.path.isdir(r'C:\Users') else []:
        if u.lower() in ('public', 'default', 'default user', 'all users'): continue
        specs.append((os.path.join(r'C:\Users', u, 'AppData', 'Roaming', 'UnityHub'), 'UnityHub_%s/' % u))
        specs.append((os.path.join(r'C:\Users', u, 'AppData', 'Local', 'Unity', 'licenses'), 'LocalUnityLicenses_%s/' % u))
    seen = set()
    for src, pre in specs:
        if src in seen: continue
        seen.add(src)
        total = walk(src, pre, out, total)
    return out, total

def save(root):
    key = get_key()
    files, total = collect(root)
    bio = io.BytesIO()
    with zipfile.ZipFile(bio, 'w', zipfile.ZIP_DEFLATED, 9) as z:
        for name, data in sorted(files.items()):
            z.writestr(name, data)
    blob = enc(bio.getvalue(), key)
    d = os.path.join(root, 'unity-state'); os.makedirs(d, exist_ok=True)
    with open(os.path.join(d, 'unity-state.enc'), 'wb') as f: f.write(blob)
    mf = {'files': sorted(files), 'raw_bytes': total, 'cipher_bytes': len(blob)}
    with open(os.path.join(d, 'manifest.json'), 'w', encoding='utf-8') as f:
        json.dump(mf, f, ensure_ascii=False, indent=1)
    try:
        v = open(os.path.join(root, 'ProjectSettings', 'ProjectVersion.txt'), encoding='utf-8', errors='ignore').read().splitlines()[0]
    except OSError: v = 'unknown'
    with open(os.path.join(d, 'editor-version.txt'), 'w', encoding='utf-8') as f: f.write(v + '\n')
    print('SAVE OK: %d 个文件 / %.1f MB -> 密文 %.1f MB / 编辑器 %s' %
          (len(files), total/1048576, len(blob)/1048576, v.strip()))

def restore(root):
    key = get_key()
    p = os.path.join(root, 'unity-state', 'unity-state.enc')
    if not os.path.isfile(p):
        print('RESTORE SKIP: 尚无状态包（首台机器）'); return
    blob = open(p, 'rb').read()
    try: raw = dec(blob, key)
    except Exception as e:
        print('RESTORE FAIL:', e); return
    app = os.environ.get('APPDATA', ''); loc = os.environ.get('LOCALAPPDATA', '')
    z = zipfile.ZipFile(io.BytesIO(raw))
    n = 0
    for name in z.namelist():
        pre, rel = name.split('/', 1)
        if pre == 'UnityHub' or pre.startswith('UnityHub_'):
            dst = os.path.join(app, 'UnityHub', rel)
        elif pre == 'ProgramDataUnity': dst = os.path.join(r'C:\ProgramData\Unity', rel)
        elif pre == 'LocalUnityLicenses' or pre.startswith('LocalUnityLicenses_'):
            dst = os.path.join(loc, 'Unity', 'licenses', rel)
        elif pre == 'VirtualStoreUnity': dst = os.path.join(loc, 'VirtualStore', 'ProgramData', 'Unity', rel)
        elif pre == 'ProjectUserSettings': dst = os.path.join(root, 'UserSettings', rel)
        else: continue
        try:
            os.makedirs(os.path.dirname(dst), exist_ok=True)
            with open(dst, 'wb') as f: f.write(z.read(name))
            n += 1
        except OSError as e: print('  skip', name, e)
    z.close()
    print('RESTORE OK: %d 个文件已还原（Hub 登录 / 许可 / UserSettings）' % n)

if __name__ == '__main__':
    if len(sys.argv) != 3 or sys.argv[1] not in ('save', 'restore'):
        raise SystemExit('用法: unity_state_crypto.py save|restore <repo_root>')
    (save if sys.argv[1] == 'save' else restore)(sys.argv[2])
