$ErrorActionPreference = 'Continue'
# 把 Unity Hub 登录 / 许可证 / 编辑器偏好 加密打包进 unity-state/，随快照推回仓库。
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
$log = "$root\ci-logs\unity-state.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }
try {
  $r = & python "$root\scripts\unity_state_crypto.py" save "$root" 2>&1
  $r | ForEach-Object { W $_ }
} catch { W "保存失败: $_" }
