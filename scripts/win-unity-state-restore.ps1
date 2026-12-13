$ErrorActionPreference = 'Continue'
# 开机、Unity 编辑器启动之前调用：解密并还原上一台 VM 的 Unity 登录/许可/偏好。
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
$log = "$root\ci-logs\unity-restore.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }
# Hub 正在跑会锁住 hub.db / Cookies，先停
Get-Process -Name 'Unity Hub','UnityHub' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
try {
  $r = & python "$root\scripts\unity_state_crypto.py" restore "$root" 2>&1
  $r | ForEach-Object { W $_ }
} catch { W "还原失败: $_" }
$global:LASTEXITCODE = 0
