$ErrorActionPreference = 'Continue'
# 持久化核心：把 Unity 工程改动 + 诊断日志推回仓库，接力机 checkout 即恢复。
# 上一版 0 提交的原因：没配 git user.name/email，git commit 直接失败且错误被吞。
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
Set-Location $root
$log = "$root\ci-logs\snapshot.log"
function W($s) {
  $line = "$(Get-Date -Format o) $s"
  $line | Tee-Object -FilePath $log -Append
  Write-Host $line
}

git config user.email "bbcr-vm@users.noreply.github.com"
git config user.name  "bbcr-vm"
git config pull.rebase true
W "snapshot 启动 workspace=$root"

function Do-Snapshot {
  # 音频转发未部署则顺手部署（热更新重启本服务时立即生效）
  if (-not (Test-Path 'C:\run\bbcr-audio-ready')) { & "$root\scripts\win-audio-setup.ps1" | Out-Null }
  # 地盘 C:\Inbox 的文件先同步进仓库 inbox/
  & "$root\scripts\win-inbox.ps1" | Out-Null
  # 先把 Unity Hub 登录 / 许可证 / 偏好加密打包（每 5 分钟一次，随快照推回仓库）
  & "$root\scripts\win-unity-state-save.ps1" | Out-Null
  # -f 覆盖 .gitignore 的忽略，保证诊断日志、状态包与地盘文件能回传
  git add -A -f -- ci-logs unity-state inbox 2>&1 | ForEach-Object { W "add: $_" }
  $dirty = git status --porcelain
  if (-not $dirty) { W "无变更，跳过提交"; return }
  git commit -m "auto snapshot $(Get-Date -Format o) [skip ci]" 2>&1 | ForEach-Object { W "commit: $_" }
  # 多机并发接力时先 rebase；残留 rebase-merge 会死锁，先 abort 兜底
  Remove-Item -Recurse -Force '.git\rebase-merge','.git\rebase-apply','.git\index.lock' -ErrorAction SilentlyContinue
  git fetch -q origin main 2>&1 | ForEach-Object { W "fetch: $_" }
  git -c user.email=bbcr-bot@users.noreply.github.com -c user.name=bbcr-bot merge -q --no-edit -X ours origin/main 2>&1 | ForEach-Object { W "merge: $_" }
  git push origin HEAD:main 2>&1 | ForEach-Object { W "push: $_" }
}

# 立刻做一次，证明链路是通的（也把中文/自动登录的日志带回去）
Do-Snapshot
while ($true) {
  Start-Sleep -Seconds 300
  Do-Snapshot
}
