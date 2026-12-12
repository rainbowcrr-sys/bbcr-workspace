$ErrorActionPreference = 'Continue'
# 3h45m：最后一次提交 → 拉起下一台（每台都会再拉下一台，无限接力）
Start-Sleep -Seconds 13500
Set-Location $env:GITHUB_WORKSPACE
git config user.email "bbcr-vm@users.noreply.github.com"
git config user.name  "bbcr-vm"
git config pull.rebase true
git add -A -f -- Assets ProjectSettings Packages ci-logs 2>$null
git commit -m 'final handoff snapshot [skip ci]' 2>$null
git -c rebase.autoStash=true pull --rebase origin main 2>$null
git push origin HEAD:main 2>$null
gh workflow run windows-unity-desktop.yml --repo rainbowcrr-sys/bbcr-workspace -f role=shadow
