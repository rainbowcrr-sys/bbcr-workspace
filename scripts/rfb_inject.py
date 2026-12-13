#!/usr/bin/env python3
"""通过 noVNC 的 WebSocket/RFB 通道向当前 VM 桌面注入键盘输入。
用于在不取消、不重启 VM 的前提下修复 git 热更新死锁并触发音频部署。
"""
import socket, ssl, os, base64, struct, time, sys

HOST = 'windows-actions.rainbowcrrsys.de5.net'
PATH = '/websockify'
buf = b''


def ws_connect():
    s = socket.create_connection((HOST, 443), timeout=25)
    s = ssl.create_default_context().wrap_socket(s, server_hostname=HOST)
    key = base64.b64encode(os.urandom(16)).decode()
    req = ('GET %s HTTP/1.1\r\nHost: %s\r\nUpgrade: websocket\r\nConnection: Upgrade\r\n'
           'Sec-WebSocket-Key: %s\r\nSec-WebSocket-Version: 13\r\n'
           'Origin: https://%s\r\n\r\n' % (PATH, HOST, key, HOST))
    s.sendall(req.encode())
    s.settimeout(30)
    d = b''
    while b'\r\n\r\n' not in d:
        x = s.recv(65536)
        if not x: break
        d += x
    head, rest = d.split(b'\r\n\r\n', 1)
    if b'101' not in head.split(b'\r\n')[0]:
        raise SystemExit('WS 握手失败: ' + head.decode('latin1')[:300])
    global buf
    buf = rest
    print('WS 101 OK', flush=True)
    return s


def raw_read(s, n):
    global buf
    while len(buf) < n:
        d = s.recv(65536)
        if not d: raise SystemExit('连接关闭')
        buf += d
    r, buf = buf[:n], buf[n:]
    return r


def ws_recv(s):
    while True:
        h = raw_read(s, 2)
        op = h[0] & 0x0f
        n = h[1] & 0x7f
        if n == 126: n = struct.unpack('>H', raw_read(s, 2))[0]
        elif n == 127: n = struct.unpack('>Q', raw_read(s, 8))[0]
        if h[1] & 0x80:
            m = raw_read(s, 4); d = raw_read(s, n)
            d = bytes(b ^ m[i % 4] for i, b in enumerate(d))
        else: d = raw_read(s, n)
        if op == 1: continue          # text
        if op == 8: raise SystemExit('WS close')
        if op == 9: continue          # ping（略回 pong，服务端不强制）
        return d


def ws_send(s, data):
    m = os.urandom(4); n = len(data); h = bytearray([0x82])
    if n < 126: h.append(0x80 | n)
    elif n < 65536: h.append(0x80 | 126); h += struct.pack('>H', n)
    else: h.append(0x80 | 127); h += struct.pack('>Q', n)
    h += m
    s.sendall(bytes(h) + bytes(b ^ m[i % 4] for i, b in enumerate(data)))


def rfb_read(s, n):
    global buf
    r = b''
    while len(r) < n:
        r += ws_recv(s)
    return r[:n]


def key(s, sym, down):
    ws_send(s, struct.pack('>BBHI', 4, 1 if down else 0, 0, sym))


def tap(s, sym):
    key(s, sym, True); time.sleep(0.012); key(s, sym, False); time.sleep(0.018)


def type_text(s, txt):
    for ch in txt:
        sym = ord(ch)
        key(s, sym, True); time.sleep(0.008); key(s, sym, False); time.sleep(0.012)


def main():
    s = ws_connect()
    ver = rfb_read(s, 12)
    print('server', ver, flush=True)
    ws_send(s, ver)
    nt = rfb_read(s, 1)[0]
    types = rfb_read(s, nt)
    print('security types', list(types), flush=True)
    if 1 not in types: raise SystemExit('无 None 认证，放弃')
    ws_send(s, b'\x01')
    sr = struct.unpack('>I', rfb_read(s, 4))[0]
    print('SecurityResult', sr, flush=True)
    if sr != 0: raise SystemExit('认证失败')
    ws_send(s, b'\x01')  # ClientInit shared
    init = rfb_read(s, 24)
    nl = struct.unpack('>I', init[20:24])[0]
    print('desktop name', rfb_read(s, nl)[:80], flush=True)

    # 1) Win+R -> powershell -> Enter
    key(s, 0xffeb, True); time.sleep(0.05)
    tap(s, ord('r'))
    key(s, 0xffeb, False); time.sleep(1.2)
    type_text(s, 'powershell')
    tap(s, 0xff0d)
    print('已请求打开 PowerShell', flush=True)
    time.sleep(6)

    # 2) 修 git 死锁并拉最新脚本
    c1 = r'cd d:\a\bbcr-workspace\bbcr-workspace; git rebase --abort; git -c rebase.autoStash=true pull --rebase origin main'
    type_text(s, c1); tap(s, 0xff0d)
    print('已注入 git 修复命令', flush=True)
    time.sleep(14)

    # 3) 直接触发音频部署（不等热更新）
    c2 = r'& .\scripts\win-audio-setup.ps1'
    type_text(s, c2); tap(s, 0xff0d)
    print('已注入音频部署命令', flush=True)
    time.sleep(8)
    print('DONE', flush=True)
    s.close()

if __name__ == '__main__': main()
