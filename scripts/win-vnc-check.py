#!/usr/bin/env python3
"""通过 websockify 的 WebSocket 端口做一次真实 RFB 握手自检。
成功标志：收到 VNC 服务端发来的 'RFB 003.00x' banner。
"""
import socket, base64, os, sys, time

HOST, PORT = "127.0.0.1", 6080


def main():
    try:
        s = socket.create_connection((HOST, PORT), timeout=10)
    except Exception as e:
        print("FAIL 6080 未监听:", e)
        return 1
    key = base64.b64encode(os.urandom(16)).decode()
    req = (f"GET /websockify HTTP/1.1\r\nHost: {HOST}:{PORT}\r\n"
           "Upgrade: websocket\r\nConnection: Upgrade\r\n"
           f"Sec-WebSocket-Key: {key}\r\nSec-WebSocket-Version: 13\r\n\r\n")
    s.sendall(req.encode())
    s.settimeout(12)
    try:
        head = s.recv(4096)
    except Exception as e:
        print("FAIL 握手超时:", e)
        return 1
    first = head.split(b"\r\n", 1)[0].decode(errors="ignore")
    print("WS 握手:", first)
    if b"101" not in head.split(b"\r\n", 1)[0]:
        print("FAIL 不是 101 Switching Protocols")
        return 1
    # 头部之后可能已带 WS 帧
    idx = head.find(b"\r\n\r\n")
    buf = head[idx + 4:] if idx >= 0 else b""
    for _ in range(6):
        if len(buf) >= 2:
            break
        try:
            buf += s.recv(4096)
        except Exception:
            break
    if len(buf) < 2:
        print("FAIL 未收到 RFB 数据帧")
        return 1
    b0, b1 = buf[0], buf[1]
    ln = b1 & 0x7F
    off = 2
    if ln == 126:
        ln = int.from_bytes(buf[2:4], "big"); off = 4
    elif ln == 127:
        ln = int.from_bytes(buf[2:10], "big"); off = 10
    payload = buf[off:off + ln]
    text = payload.decode("utf-8", errors="ignore").strip()
    print("首个 WS 帧 payload:", repr(text[:120]))
    if "RFB " in text:
        print("PASS VNC 握手成功，RFB banner 已到达")
        return 0
    if "loopback" in text.lower() or "security" in text.lower():
        print("FAIL VNC 服务端拒绝:", text[:120])
        return 1
    print("WARN 收到非 banner 数据（可能只是握手帧），继续观察")
    try:
        more = s.recv(4096)
        print("后续数据:", repr(more[:120]))
    except Exception:
        pass
    return 2


if __name__ == "__main__":
    sys.exit(main())
