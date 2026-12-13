$ErrorActionPreference = 'SilentlyContinue'
# 轻量兜底：每 60 秒从磁盘调一次 tick 脚本。
# 主力保障是 schtasks 注册的 BBCR-Guard 每分钟计划任务（独立进程，不受本循环影响）。
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
$log = "$root\ci-logs\service-guard.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
"$(Get-Date -Format o) guard 服务启动，每 60s 调 tick" | Out-File $log -Append
while ($true) {
  Start-Sleep -Seconds 60
  & "$root\scripts\win-guard-tick.ps1"
  # 计划任务被删了就重建
  $t = schtasks /Query /TN 'BBCR-Guard' 2>&1
  if ($LASTEXITCODE -ne 0) {
    "$(Get-Date -Format o) 计划任务缺失 -> 重建" | Out-File $log -Append
    $tr = 'pwsh.exe -NoProfile -ExecutionPolicy Bypass -File "' + "$root\scripts\win-guard-tick.ps1" + '"'
    schtasks /Create /TN 'BBCR-Guard' /TR $tr /SC MINUTE /MO 1 /RU SYSTEM /RL HIGHEST /F 2>&1 | Out-Null
  }
}
