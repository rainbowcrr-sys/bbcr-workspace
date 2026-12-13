#!/bin/bash
# 启用 macOS 屏幕共享（ARD）的 legacy VNC，设标准 RFB 密码供 noVNC 连入。
set +e
K=/System/Library/CoreServices/RemoteManagement/ARDAgent.app/Contents/Resources/kickstart
PW=Bbcr2026
ROOT="$GITHUB_WORKSPACE"
mkdir -p "$ROOT/ci-logs"
LOG="$ROOT/ci-logs/mac-vnc.txt"
log(){ echo "$(date -u +%FT%TZ) $*" | tee -a "$LOG"; }

log "===== 启用 macOS 屏幕共享 ====="
sudo "$K" -configure -allowAccessFor -allUsers -privs -all 2>&1 | tee -a "$LOG"
sudo "$K" -configure -clientopts -setvnclegacy -vnclegacy yes 2>&1 | tee -a "$LOG"
sudo "$K" -configure -clientopts -setvncpw -vncpw "$PW" 2>&1 | tee -a "$LOG"
sudo "$K" -activate 2>&1 | tee -a "$LOG"
sudo "$K" -restart -agent -console 2>&1 | tee -a "$LOG"
sleep 3
if nc -z 127.0.0.1 5900 2>/dev/null; then log "OK 5900 监听已起"; else log "WARN 5900 未监听"; fi
sudo launchctl list | grep -i -E 'screensharing|ARD' | tee -a "$LOG"
log "===== 完成 ====="
