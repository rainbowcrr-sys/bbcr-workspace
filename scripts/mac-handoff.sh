#!/bin/bash
# 3h45m：最终提交后拉起下一台 macOS 影子机，域名/隧道不变，形成接力链。
set +e
sleep 13500
ROOT="$GITHUB_WORKSPACE"; cd "$ROOT"
git config user.email "bbcr-mac@users.noreply.github.com"
git config user.name  "bbcr-mac"
git add -A -f -- Assets ProjectSettings Packages ci-logs 2>/dev/null
git commit -m 'mac final handoff snapshot [skip ci]' 2>/dev/null
git -c rebase.autoStash=true pull --rebase origin main 2>/dev/null
git push origin HEAD:main 2>/dev/null
gh workflow run macos-unity-desktop.yml --repo rainbowcrr-sys/bbcr-workspace -f role=shadow >>"$ROOT/ci-logs/mac-handoff.log" 2>&1
