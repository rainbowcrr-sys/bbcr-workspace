$ErrorActionPreference = 'Continue'
# 3h45m：最后一次提交 → 拉起下一台（每台都会再拉下一台，无限接力）
Start-Sleep -Seconds 13500
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
Set-Location $root
git config user.email "bbcr-vm@users.noreply.github.com"
git config user.name  "bbcr-vm"
git config pull.rebase true
# 最终一次：登录/许可/偏好加密包 + 全部诊断数据
& "$root\scripts\win-unity-state-save.ps1" | Out-Null
& "$root\scripts\win-inbox.ps1" | Out-Null
git add -A -f -- ci-logs unity-state inbox 2>$null
git commit -m 'final handoff snapshot [skip ci]' 2>$null
git -c rebase.autoStash=true pull --rebase origin main 2>$null
git push origin HEAD:main 2>$null
$tm = $env:TUNNEL_MODE
if (-not $tm) { $tm = 'main' }
gh workflow run windows-unity-desktop.yml --repo rainbowcrr-sys/bbcr-workspace -f role=shadow -f tunnel=$tm
