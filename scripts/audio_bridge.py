#!/usr/bin/env python3
"""VM 系统声音 -> 浏览器。Scream 虚拟声卡 UDP PCM(48k/16bit/stereo) -> WebSocket(6081)。
只用标准库；无转码、队列满则丢旧帧，保证低延迟。
"""
import socket, struct, base64, hashlib, threading, time, os

UDP_PORT = 4010
MCAST = '239.255.77.77'
WS_PORT = 6081
clients = []
lock = threading.Lock()
MAXQ = 24


def log(s):
    line = '%s %s' % (time.strftime('%Y-%m-%dT%H:%M:%S'), s)
    print(line, flush=True)
    try:
        p = os.path.join(os.environ.get('GITHUB_WORKSPACE', r'D:\a\bbcr-workspace\bbcr-workspace'),
                         'ci-logs', 'audio-bridge.txt')
        os.makedirs(os.path.dirname(p), exist_ok=True)
        open(p, 'a', encoding='utf-8').write(line + '\n')
    except OSError: pass


def ws_frame(data):
    n = len(data); h = bytearray([0x82])
    if n < 126: h.append(n)
    elif n < 65536: h.append(126); h += struct.pack('>H', n)
    else: h.append(127); h += struct.pack('>Q', n)
    return bytes(h) + data


def udp_loop():
    s = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    try: s.bind(('0.0.0.0', UDP_PORT))
    except OSError: s.bind(('127.0.0.1', UDP_PORT))
    try:
        s.setsockopt(socket.IPPROTO_IP, socket.IP_ADD_MEMBERSHIP,
                     socket.inet_aton(MCAST) + socket.inet_aton('0.0.0.0'))
    except OSError: pass
    log('UDP 监听 0.0.0.0:%d 组播 %s' % (UDP_PORT, MCAST))
    while True:
        try: data, _ = s.recvfrom(4096)
        except OSError: continue
        if len(data) < 64: continue
        frame = ws_frame(data)
        with lock:
            dead = []
            for c in clients:
                q = c['q']
                if len(q) >= MAXQ: q.pop(0)
                q.append(frame)
                if c['closed']: dead.append(c)
            for c in dead: clients.remove(c)


def handle(conn):
    try:
        conn.settimeout(8); buf = b''
        while b'\r\n\r\n' not in buf and len(buf) < 8192:
            d = conn.recv(4096)
            if not d: return
            buf += d
        head = buf.split(b'\r\n\r\n', 1)[0].decode('latin1')
        key = ''
        for L in head.split('\r\n'):
            if L.lower().startswith('sec-websocket-key:'): key = L.split(':', 1)[1].strip()
        if not key: return
        acc = base64.b64encode(hashlib.sha1(
            (key + '258EAFA5-E914-47DA-95CA-C5AB0DC85B11').encode()).digest()).decode()
        conn.sendall(('HTTP/1.1 101 Switching Protocols\r\nUpgrade: websocket\r\n'
                      'Connection: Upgrade\r\nSec-WebSocket-Accept: ' + acc + '\r\n\r\n').encode())
        c = {'q': [], 'closed': False, 'sock': conn}
        with lock: clients.append(c)
        log('浏览器音频客户端接入，当前 %d' % len(clients))
        conn.settimeout(0.2)
        while not c['closed']:
            with lock:
                frames, c['q'] = c['q'], []
            for f in frames:
                try: conn.sendall(f)
                except OSError: c['closed'] = True; break
            if frames: continue
            try:
                d = conn.recv(1024)
                if not d: break
            except socket.timeout: pass
            except OSError: break
    except Exception as e:
        log('客户端异常: %s' % e)
    finally:
        with lock:
            for c in clients:
                if c['sock'] is conn: c['closed'] = True
        try: conn.close()
        except OSError: pass
        log('客户端断开')


def main():
    threading.Thread(target=udp_loop, daemon=True).start()
    s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    s.bind(('0.0.0.0', WS_PORT)); s.listen(16)
    log('WebSocket 音频服务 0.0.0.0:%d' % WS_PORT)
    while True:
        try: c, a = s.accept()
        except OSError: continue
        threading.Thread(target=handle, args=(c,), daemon=True).start()

if __name__ == '__main__': main()
