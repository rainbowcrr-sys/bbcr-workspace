#!/bin/bash
# 每台 macOS VM（含接力机）开机执行：系统/用户语言与区域设为简体中文。
set +e
ROOT="$GITHUB_WORKSPACE"
LOG="$ROOT/ci-logs/mac-chinese.txt"
mkdir -p "$ROOT/ci-logs"
log(){ echo "$(date -u +%FT%TZ) $*" | tee -a "$LOG"; }
log "===== 简体中文 ====="
sudo defaults write /Library/Preferences/.GlobalPreferences AppleLanguages -array zh-Hans-CN 2>&1 | tee -a "$LOG"
sudo defaults write /Library/Preferences/.GlobalPreferences AppleLocale -string zh_CN 2>&1 | tee -a "$LOG"
defaults write NSGlobalDomain AppleLanguages -array zh-Hans-CN 2>&1 | tee -a "$LOG"
defaults write NSGlobalDomain AppleLocale -string zh_CN 2>&1 | tee -a "$LOG"
killall Finder 2>/dev/null
log "AppleLanguages=$(defaults read NSGlobalDomain AppleLanguages 2>&1 | tr '\n' ' ')"
log "===== 完成（系统级 UI 需重新登录才 100% 生效）====="
