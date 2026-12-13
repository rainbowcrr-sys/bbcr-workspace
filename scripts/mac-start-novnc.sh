#!/bin/bash
# websockify 把 5900 的 RFB 包成 WebSocket，6080 提供 noVNC 页面。
set +e
ROOT="$GITHUB_WORKSPACE"
VENV="$HOME/.bbcr-venv"
NOVNC="$HOME/novnc"
mkdir -p "$ROOT/ci-logs"
LOG="$ROOT/ci-logs/mac-novnc.txt"
log(){ echo "$(date -u +%FT%TZ) $*" | tee -a "$LOG"; }

if [ ! -d "$NOVNC" ]; then git clone --depth 1 https://github.com/novnc/noVNC.git "$NOVNC" >>"$LOG" 2>&1; fi
# macOS 屏幕共享把 ARD 类型 30/33/36 排在 type 2 前面；noVNC 按服务端顺序选，
# 会走 ARD 要 macOS 账号密码。这里强制只认 type 2（VNC DES，密码由 kickstart 设）。
if [ -f "$NOVNC/core/rfb.js" ]; then
  export NOVNC
  python3 - <<'PYPATCH'
p = __import__('os').environ['NOVNC'] + '/core/rfb.js'
s = open(p, encoding='utf-8').read()
old = 'return clientTypes.includes(type);'
if old in s and 'BBCR_FORCE_VNC_AUTH' not in s:
    s = s.replace(old, 'return type === 2; // BBCR_FORCE_VNC_AUTH', 1)
    open(p, 'w', encoding='utf-8').write(s)
    print('  patched rfb.js -> force security type 2')
else:
    print('  rfb.js already patched or pattern missing')
PYPATCH
fi
if [ ! -x "$VENV/bin/websockify" ]; then
  python3 -m venv "$VENV" >>"$LOG" 2>&1
  "$VENV/bin/pip" -q install websockify >>"$LOG" 2>&1
fi
log "websockify=$($VENV/bin/websockify --version 2>&1 | head -1)"
exec "$VENV/bin/websockify" --web="$NOVNC" 6080 127.0.0.1:5900 >>"$LOG" 2>&1
