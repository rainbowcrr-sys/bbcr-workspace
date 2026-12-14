#!/usr/bin/env python3
"""通过 noVNC 的 WebSocket/RFB 通道向当前 VM 桌面注入键盘输入。
用于在不取消、不重启 VM 的前提下修复 git 热更新死锁并触发音频部署。
"""
import socket, ssl, os, base64, struct, time, sys

HOST = 'windows-actions.rainbowcrrsys.de5.net'
PATH = '/websockify'
buf = b''


class WS:
    def __init__(self, s, rest=b''):
        self.s = s
        self.buf = rest
        self.app = b''

    def _raw(self, n):
        while len(self.buf) < n:
            d = self.s.recv(65536)
            if not d: raise SystemExit('连接关闭')
            self.buf += d
        out, self.buf = self.buf[:n], self.buf[n:]
        return out

    def _frame(self):
        while True:
            h = self._raw(2)
            op, masked = h[0] & 0x0F, h[1] & 0x80
            n = h[1] & 0x7F
            if n == 126: n = struct.unpack('>H', self._raw(2))[0]
            elif n == 127: n = struct.unpack('>Q', self._raw(8))[0]
            m = self._raw(4) if masked else None
            p = self._raw(n)
            if m: p = bytes(c ^ m[i % 4] for i, c in enumerate(p))
            if op in (0, 1, 2): return p
            if op == 8: raise SystemExit('WS close')

    def read_n(self, n):
        while len(self.app) < n:
            self.app += self._frame()
        out, self.app = self.app[:n], self.app[n:]
        return out

    def send(self, data):
        m = os.urandom(4); n = len(data); h = bytearray([0x82])
        if n < 126: h.append(0x80 | n)
        elif n < 65536: h.append(0x80 | 126); h += struct.pack('>H', n)
        else: h.append(0x80 | 127); h += struct.pack('>Q', n)
        h += m
        self.s.sendall(bytes(h) + bytes(c ^ m[i % 4] for i, c in enumerate(data)))


def ws_connect():
    s = socket.create_connection((HOST, 443), timeout=25)
    s = ssl.create_default_context().wrap_socket(s, server_hostname=HOST)
    k = base64.b64encode(os.urandom(16)).decode()
    req = ('GET %s HTTP/1.1\r\nHost: %s\r\nUpgrade: websocket\r\nConnection: Upgrade\r\n'
           'Sec-WebSocket-Key: %s\r\nSec-WebSocket-Version: 13\r\n'
           'Origin: https://%s\r\n\r\n' % (PATH, HOST, k, HOST))
    s.sendall(req.encode())
    s.settimeout(30)
    d = b''
    while b'\r\n\r\n' not in d:
        x = s.recv(65536)
        if not x: break
        d += x
    head = d.split(b'\r\n\r\n', 1)[0]
    if b' 101' not in head.split(b'\r\n')[0]:
        raise SystemExit('WS 握手失败: ' + head.decode('latin1')[:300])
    print('WS 101 OK', flush=True)
    return WS(s, d.split(b'\r\n\r\n', 1)[1]), s


def key(ws, sym, down):
    ws.send(struct.pack('>BBHI', 4, 1 if down else 0, 0, sym))


def tap(ws, sym):
    key(ws, sym, True); time.sleep(0.012); key(ws, sym, False); time.sleep(0.018)


def type_text(ws, txt):
    for ch in txt:
        sym = ord(ch)
        key(ws, sym, True); time.sleep(0.008); key(ws, sym, False); time.sleep(0.012)


def main():
    ws, s = ws_connect()
    ver = ws.read_n(12)
    print('server', ver, flush=True)
    ws.send(ver)
    nt = ws.read_n(1)[0]
    types = ws.read_n(nt)
    print('security types count', nt, 'types', list(types), flush=True)
    if 1 not in types: raise SystemExit('无 None 认证，放弃')
    ws.send(b'\x01')
    sr = struct.unpack('>I', ws.read_n(4))[0]
    print('SecurityResult', sr, flush=True)
    if sr != 0: raise SystemExit('认证失败')
    ws.send(b'\x01')  # ClientInit shared
    init = ws.read_n(24)
    nl = struct.unpack('>I', init[20:24])[0]
    print('desktop name', ws.read_n(nl)[:80], flush=True)

    # 剪贴板注入（RFB ClientCutText），避免逐字符 keysym 映射问题
    cmd = r'''powershell -NoProfile -Command "cd 'd:\a\bbcr-workspace\bbcr-workspace'; git rebase --abort; Remove-Item -Recurse -Force '.git\rebase-merge','.git\rebase-apply' -ErrorAction SilentlyContinue; sc.exe stop bbcr-snapshot; sc.exe stop bbcr-guard; sc.exe start bbcr-guard; sc.exe start bbcr-snapshot"'''
    ws.send(struct.pack('>BBBBI', 6, 0, 0, 0, len(cmd)) + cmd.encode('latin1'))
    print('剪贴板已写入命令 (%d 字节)' % len(cmd), flush=True)

    # 1) Ctrl+Esc 打开开始菜单 -> 输入 cmd -> Enter
    key(ws, 0xffe3, True); time.sleep(0.05)
    tap(ws, 0xff1b)
    key(ws, 0xffe3, False); time.sleep(1.5)
    type_text(ws, 'cmd'); tap(ws, 0xff0d)
    print('已请求打开命令提示符', flush=True)
    time.sleep(8)

    # 2) Ctrl+V 粘贴命令并回车（同时完成 git 修复与音频部署）
    key(ws, 0xffe3, True); time.sleep(0.05)
    tap(ws, ord('v'))
    key(ws, 0xffe3, False); time.sleep(1.2)
    tap(ws, 0xff0d)
    print('已粘贴并执行命令', flush=True)
    time.sleep(20)

    # 3) Win+R 兜底：若开始菜单没起来，用运行框再试一次
    key(ws, 0xffeb, True); time.sleep(0.05)
    tap(ws, ord('r'))
    key(ws, 0xffeb, False); time.sleep(1.5)
    key(ws, 0xffe3, True); time.sleep(0.05)
    tap(ws, ord('v'))
    key(ws, 0xffe3, False); time.sleep(1.0)
    tap(ws, 0xff0d)
    print('Win+R 兜底已注入', flush=True)
    time.sleep(15)

    print('DONE', flush=True)
    s.close()

if __name__ == '__main__': main()
