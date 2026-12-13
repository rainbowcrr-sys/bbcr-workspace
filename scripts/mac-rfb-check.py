#!/usr/bin/env python3
"""TCP 直连 5900，验 macOS 屏幕共享的 RFB banner 与 security-types。"""
import socket
try:
    s = socket.create_connection(('127.0.0.1', 5900), 5)
    s.settimeout(5)
    b = s.recv(12)
    print('1) banner:', b[:11].decode(errors='replace'))
    s.sendall(b'RFB 003.008\n')
    n = s.recv(1)[0]
    types = list(s.recv(n)) if n else []
    print('2) security-types =', types, '（含 2 = VNC DES 密码认证）')
    print('RFB PASS' if 2 in types or 1 in types else 'RFB WARN')
    s.close()
except Exception as e:
    print('RFB FAIL', e)
