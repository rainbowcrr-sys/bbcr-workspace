#!/usr/bin/env python3
"""从公网经 Cloudflare 隧道做一次真实 WebSocket + RFB 握手。
成功标志：收到 VNC 服务端 'RFB 003.00x' banner，说明 loopback 限制已解除。
"""
import socket, ssl, base64, os, sys

HOST = "windows-actions.rainbowcrrsys.de5.net"
PATH = "/websockify"


def main():
    try:
        raw = socket.create_connection((HOST, 443), timeout=15)
        s = ssl.create_default_context().wrap_socket(raw, server_hostname=HOST)
    except Exception as e:
        print("FAIL TLS 连接:", e); return 1
    key = base64.b64encode(os.urandom(16)).decode()
    req = (f"GET {PATH} HTTP/1.1\r\nHost: {HOST}\r\n"
           "Upgrade: websocket\r\nConnection: Upgrade\r\n"
           f"Sec-WebSocket-Key: {key}\r\nSec-WebSocket-Version: 13\r\n"
           "Origin: https://windows-actions.rainbowcrrsys.de5.net\r\n\r\n")
    s.sendall(req.encode())
    s.settimeout(15)
    try:
        head = s.recv(8192)
    except Exception as e:
        print("FAIL 握手超时:", e); return 1
    line = head.split(b"\r\n", 1)[0].decode(errors="ignore")
    print("WS 握手:", line)
    if b" 101" not in head.split(b"\r\n", 1)[0]:
        print("FAIL 非 101:", head[:300]); return 1
    idx = head.find(b"\r\n\r\n")
    buf = head[idx + 4:] if idx >= 0 else b""
    for _ in range(8):
        if len(buf) >= 2: break
        try: buf += s.recv(8192)
        except Exception: break
    if len(buf) < 2:
        print("FAIL 未收到 WS 数据帧"); return 1
    ln = buf[1] & 0x7F
    off = 2
    if ln == 126:
        ln = int.from_bytes(buf[2:4], "big"); off = 4
    elif ln == 127:
        ln = int.from_bytes(buf[2:10], "big"); off = 10
    payload = buf[off:off + ln]
    text = payload.decode("utf-8", errors="ignore").strip()
    print("首个 WS 帧:", repr(text[:160]))
    if "RFB " in text:
        print("PASS 全链路 VNC 握手成功（RFB banner 已到达）"); return 0
    if "loopback" in text.lower() or "security" in text.lower():
        print("FAIL VNC 服务端仍拒绝:", text[:160]); return 1
    # 可能第一帧是分片/延迟，再读一次
    try:
        more = s.recv(8192)
        t2 = more.decode("utf-8", errors="ignore").strip()
        print("后续帧:", repr(t2[:160]))
        if "RFB " in t2:
            print("PASS 全链路 VNC 握手成功（后续帧）"); return 0
    except Exception:
        pass
    print("WARN 未捕获 RFB banner，需人工点连接确认"); return 2


if __name__ == "__main__":
    sys.exit(main())
