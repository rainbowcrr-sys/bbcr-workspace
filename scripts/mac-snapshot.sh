#!/bin/bash
# 每 5 分钟把工程改动与诊断日志推回仓库；Library 是提交的基线缓存，不进快照。
set +e
ROOT="$GITHUB_WORKSPACE"
cd "$ROOT"
LOG="$ROOT/ci-logs/mac-snapshot.log"
mkdir -p ci-logs
log(){ echo "$(date -u +%FT%TZ) $*" | tee -a "$LOG"; }
git config user.email "bbcr-mac@users.noreply.github.com"
git config user.name  "bbcr-mac"
git config pull.rebase true
log "snapshot 启动 workspace=$ROOT"
snap(){
  git add -A -f -- Assets ProjectSettings Packages ci-logs 2>&1 | sed 's/^/add: /' >>"$LOG"
  if [ -z "$(git status --porcelain)" ]; then log "无变更"; return; fi
  git commit -m "mac auto snapshot $(date -u +%FT%TZ) [skip ci]" 2>&1 | sed 's/^/commit: /' >>"$LOG"
  git -c rebase.autoStash=true pull --rebase origin main 2>&1 | sed 's/^/pull: /' >>"$LOG"
  git push origin HEAD:main 2>&1 | sed 's/^/push: /' >>"$LOG"
}
snap
while true; do sleep 300; snap; done
