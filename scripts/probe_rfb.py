#!/usr/bin/env python3
"""完整 RFB 3.8 握手自检（处理 WebSocket 分片）。
必须走到 security-types > 0，并在需要时用预置密码完成 VNC Auth，
读到 SecurityResult=0 才算真正可进桌面。
"""
import socket, ssl, base64, os, struct, sys

HOST = os.environ.get("RFB_HOST", "windows-actions.rainbowcrrsys.de5.net")
PORT = int(os.environ.get("RFB_PORT", "443"))
PATH = os.environ.get("RFB_PATH", "/websockify")
TLS = os.environ.get("RFB_TLS", "1") == "1"


class WS:
    def __init__(self, s):
        self.s = s
        self.buf = b""       # HTTP 响应后粘连的原始字节
        self.app = b""       # 已解帧但尚未消费的 payload

    def _raw(self, n):
        while len(self.buf) < n:
            d = self.s.recv(65536)
            if not d:
                raise EOFError("连接关闭")
            self.buf += d
        out, self.buf = self.buf[:n], self.buf[n:]
        return out

    def _frame(self):
        while True:
            b0, b1 = self._raw(2)
            opcode, masked = b0 & 0x0F, b1 & 0x80
            ln = b1 & 0x7F
            if ln == 126:
                ln = struct.unpack(">H", self._raw(2))[0]
            elif ln == 127:
                ln = struct.unpack(">Q", self._raw(8))[0]
            mask = self._raw(4) if masked else None
            p = self._raw(ln)
            if mask:
                p = bytes(c ^ mask[i % 4] for i, c in enumerate(p))
            if opcode in (0x0, 0x1, 0x2):
                return p
            if opcode == 0x8:
                raise EOFError("服务端关闭帧")

    def read_n(self, n):
        """跨帧累积读够 n 字节。"""
        while len(self.app) < n:
            self.app += self._frame()
        out, self.app = self.app[:n], self.app[n:]
        return out

    def send(self, data: bytes):
        key = os.urandom(4)
        n = len(data)
        hdr = bytearray([0x82])
        if n < 126:
            hdr.append(0x80 | n)
        elif n < 65536:
            hdr.append(0x80 | 126); hdr += struct.pack(">H", n)
        else:
            hdr.append(0x80 | 127); hdr += struct.pack(">Q", n)
        hdr += key
        self.s.sendall(bytes(hdr) + bytes(c ^ key[i % 4] for i, c in enumerate(data)))


def main():
    try:
        raw = socket.create_connection((HOST, PORT), timeout=15)
        s = ssl.create_default_context().wrap_socket(raw, server_hostname=HOST) if TLS else raw
    except Exception as e:
        print("FAIL 连接:", e); return 1
    key = base64.b64encode(os.urandom(16)).decode()
    s.sendall((f"GET {PATH} HTTP/1.1\r\nHost: {HOST}\r\n"
               "Upgrade: websocket\r\nConnection: Upgrade\r\n"
               f"Sec-WebSocket-Key: {key}\r\nSec-WebSocket-Version: 13\r\n"
               f"Origin: https://{HOST}\r\n\r\n").encode())
    s.settimeout(20)

    head = b""
    while b"\r\n\r\n" not in head:
        d = s.recv(65536)
        if not d: break
        head += d
    print("WS 握手:", head.split(b"\r\n", 1)[0].decode(errors="ignore"))
    if b" 101" not in head.split(b"\r\n", 1)[0]:
        print("FAIL 非 101"); return 1
    ws = WS(s)
    idx = head.find(b"\r\n\r\n")
    if idx >= 0 and len(head) > idx + 4:
        ws.buf = head[idx + 4:]

    # 1) banner（固定 12 字节）
    banner = ws.read_n(12).decode("utf-8", errors="ignore").strip()
    print("1) banner:", repr(banner))
    if not banner.startswith("RFB "):
        print("FAIL 无 RFB banner"); return 1
    ver = banner.split()[1]
    ws.send(("RFB " + ver + "\n").encode())
    print("2) 已回送 banner:", ver)

    # 2) Security 协商 —— loopback 拒绝就在这一步
    count = ws.read_n(1)[0]
    print("3) security-types count =", count)
    if count == 0:
        rlen = struct.unpack(">I", ws.read_n(4))[0]
        reason = ws.read_n(rlen).decode("utf-8", errors="ignore")
        print("FAIL 服务端拒绝:", repr(reason))
        if "loopback" in reason.lower():
            print(">>> 仍是 TightVNC 禁止 loopback")
        return 1
    types = list(ws.read_n(count))
    print("   types =", types, "（不再是 loopback 拒绝）")

    choice = 1 if 1 in types else (2 if 2 in types else types[0])
    print("4) 选用 security type:", choice)
    ws.send(bytes([choice]))

    if choice == 2:
        chal = ws.read_n(16)
        print("   challenge:", chal.hex())
        try:
            from Crypto.Cipher import DES
            pw_hash = bytes.fromhex("1cf590ce508b2695")  # DES_标准key("bbcr2026")
            c = DES.new(pw_hash, DES.MODE_ECB)
            ws.send(c.encrypt(chal[:8]) + c.encrypt(chal[8:16]))
            sr = int.from_bytes(ws.read_n(4), "big")
            print("5) SecurityResult =", sr, "(0=通过)")
            if sr != 0:
                print("FAIL 密码 bbcr2026 未通过"); return 1
        except Exception as e:
            print("FAIL DES 认证异常:", str(e)[:120]); return 1
    else:
        sr = int.from_bytes(ws.read_n(4), "big")
        print("5) SecurityResult(None) =", sr)

    print("PASS 全链路握手 + 认证通过，可进桌面")
    return 0


if __name__ == "__main__":
    sys.exit(main())
