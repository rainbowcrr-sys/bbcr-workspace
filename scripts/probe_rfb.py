#!/usr/bin/env python3
"""完整 RFB 3.8 握手：一路走到 Security 协商。
'loopback connections are not enabled' 是在 security-types=0 + reason 那一步返回的，
只验到 'RFB 003.008' banner 不算通过。本脚本必须验到 security types > 0。
"""
import socket, ssl, base64, os, struct, sys, time

HOST = os.environ.get("RFB_HOST", "windows-actions.rainbowcrrsys.de5.net")
PORT = int(os.environ.get("RFB_PORT", "443"))
PATH = os.environ.get("RFB_PATH", "/websockify")
TLS = os.environ.get("RFB_TLS", "1") == "1"


class WS:
    def __init__(self, s):
        self.s = s
        self.buf = b""

    def _raw(self, n):
        while len(self.buf) < n:
            d = self.s.recv(65536)
            if not d:
                raise EOFError("连接关闭")
            self.buf += d
        out, self.buf = self.buf[:n], self.buf[n:]
        return out

    def recv_frame(self):
        """读一个 WS 数据帧（服务端帧不掩码），返回 payload。"""
        while True:
            b0, b1 = self._raw(2)
            fin, opcode = b0 & 0x80, b0 & 0x0F
            masked = b1 & 0x80
            ln = b1 & 0x7F
            if ln == 126:
                ln = struct.unpack(">H", self._raw(2))[0]
            elif ln == 127:
                ln = struct.unpack(">Q", self._raw(8))[0]
            mask = self._raw(4) if masked else None
            payload = self._raw(ln)
            if mask:
                payload = bytes(c ^ mask[i % 4] for i, c in enumerate(payload))
            if opcode in (0x1, 0x2, 0x0):  # text / binary / continuation
                return fin, payload
            if opcode == 0x8:
                raise EOFError("服务端关闭帧")
            # ping/pong 等跳过

    def read_n(self, n):
        """跨 WS 帧累积读够 n 字节 payload（服务端可能分片）。"""
        out = b""
        while len(out) < n:
            fin, p = self.recv_frame()
            out += p
        return out[:n], out[n:]

    def send_text(self, data: bytes):
        """客户端帧必须掩码。"""
        key = os.urandom(4)
        n = len(data)
        hdr = bytearray([0x82])  # FIN + binary
        if n < 126:
            hdr.append(0x80 | n)
        elif n < 65536:
            hdr.append(0x80 | 126); hdr += struct.pack(">H", n)
        else:
            hdr.append(0x80 | 127); hdr += struct.pack(">Q", n)
        hdr += key
        masked = bytes(c ^ key[i % 4] for i, c in enumerate(data))
        self.s.sendall(bytes(hdr) + masked)


def main():
    try:
        raw = socket.create_connection((HOST, PORT), timeout=15)
        s = ssl.create_default_context().wrap_socket(raw, server_hostname=HOST) if TLS else raw
    except Exception as e:
        print("FAIL 连接:", e); return 1
    key = base64.b64encode(os.urandom(16)).decode()
    req = (f"GET {PATH} HTTP/1.1\r\nHost: {HOST}\r\n"
           "Upgrade: websocket\r\nConnection: Upgrade\r\n"
           f"Sec-WebSocket-Key: {key}\r\nSec-WebSocket-Version: 13\r\n"
           f"Origin: https://{HOST}\r\n\r\n")
    s.sendall(req.encode())
    s.settimeout(20)

    # 读 HTTP 响应头（可能和第一个 WS 帧粘在一起）
    head = b""
    while b"\r\n\r\n" not in head:
        d = s.recv(65536)
        if not d: break
        head += d
    first = head.split(b"\r\n", 1)[0].decode(errors="ignore")
    print("WS 握手:", first)
    if b" 101" not in head.split(b"\r\n", 1)[0]:
        print("FAIL 非 101:", head[:300]); return 1
    idx = head.find(b"\r\n\r\n")
    ws = WS(s)
    if idx >= 0 and len(head) > idx + 4:
        ws.buf = head[idx + 4:]

    # 1) 读 RFB banner
    fin, p = ws.recv_frame()
    banner = p.decode("utf-8", errors="ignore").strip()
    print("1) banner:", repr(banner))
    if not banner.startswith("RFB "):
        print("FAIL 没收到 RFB banner"); return 1
    ver = banner.split()[1]

    # 2) 回 banner（客户端选同版本）
    ws.send_text(("RFB " + ver + "\n").encode())
    print("2) 已回送客户端 banner:", ver)

    # 3) Security 协商 —— 报错就在这一步
    fin, p = ws.recv_frame()
    print("3) security 帧长度:", len(p), "首字节:", p[:1].hex())
    count = p[0] if p else 0
    if count == 0:
        # RFB 3.8：4 字节 reason length + reason string
        off = 1
        if len(p) >= 5:
            rlen = struct.unpack(">I", p[1:5])[0]
            reason = p[5:5 + rlen].decode("utf-8", errors="ignore")
        else:
            # 可能分片，再读一帧
            fin2, p2 = ws.recv_frame()
            rlen = struct.unpack(">I", p2[:4])[0] if len(p2) >= 4 else 0
            reason = p2[4:4 + rlen].decode("utf-8", errors="ignore")
        print("FAIL security-types=0，服务端拒绝理由:", repr(reason))
        if "loopback" in reason.lower():
            print(">>> 确认：仍是 TightVNC 禁止 loopback，注册表未生效")
        return 1

    types = list(p[1:1 + count])
    print("3) security-types count =", count, "types =", types)
    if count > 0:
        print("OK 走到 Security 协商且有可用认证类型，不再是 loopback 拒绝")
        choice = 1 if 1 in types else (2 if 2 in types else types[0])
        print("4) 选用 security type:", choice)
        ws.send_text(bytes([choice]))
        try:
            chal, rest = ws.read_n(16)
            if choice == 2:
                print("   challenge(16B):", chal.hex())
                try:
                    from Crypto.Cipher import DES
                    # 注册表里预置的是 DES_标准key("bbcr2026") = 1cf590ce508b2695
                    # 真实 VNC Auth：用这个哈希当 DES key，分别加密 challenge 前后 8 字节
                    pw_hash = bytes.fromhex("1cf590ce508b2695")
                    c = DES.new(pw_hash, DES.MODE_ECB)
                    resp = c.encrypt(chal[:8]) + c.encrypt(chal[8:16])
                    ws.send_text(resp)
                    fin4, p4 = ws.recv_frame()
                    # SecurityResult 4 字节，0 = OK
                    sr, _ = (p4[:4], p4[4:]) if len(p4) >= 4 else (b"", b"")
                    if len(p4) < 4:
                        sr, _ = ws.read_n(4)
                    code = int.from_bytes(sr[:4], "big") if len(sr) >= 4 else -1
                    print("5) SecurityResult =", code, "(0=通过)")
                    if code == 0:
                        print("PASS 密码 bbcr2026 认证通过，全链路可进桌面")
                    else:
                        print("FAIL 密码未通过，服务端仍拒绝认证")
                        return 1
                except Exception as e:
                    print("   DES 认证失败:", str(e)[:120]); return 1
            else:
                print("5) SecurityResult(None):", p3[:4].hex())
        except Exception as e:
            print("   （认证响应阶段读取结束）", str(e)[:80])
        return 0

    print("FAIL 未知状态"); return 1


if __name__ == "__main__":
    sys.exit(main())
