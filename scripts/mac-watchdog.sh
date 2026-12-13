#!/bin/bash
# 每 30 秒检查 5900 与 6080，掉了就拉起，避免"连不上"。
set +e
ROOT="$GITHUB_WORKSPACE"; LOG="$ROOT/ci-logs/mac-watchdog.txt"
mkdir -p "$ROOT/ci-logs"
while true; do
  sleep 30
  if ! nc -z 127.0.0.1 5900 2>/dev/null; then
    echo "$(date -u +%FT%TZ) 5900 掉了，重启 ARD" >>"$LOG"
    K=/System/Library/CoreServices/RemoteManagement/ARDAgent.app/Contents/Resources/kickstart
    sudo "$K" -restart -agent -console >>"$LOG" 2>&1
  fi
  if ! nc -z 127.0.0.1 6080 2>/dev/null; then
    echo "$(date -u +%FT%TZ) 6080 掉了，重启 websockify" >>"$LOG"
    nohup bash "$ROOT/scripts/mac-start-novnc.sh" >>"$LOG" 2>&1 &
  fi
done
