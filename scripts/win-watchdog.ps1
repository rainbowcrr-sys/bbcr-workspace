$ErrorActionPreference = 'SilentlyContinue'
# 每 30 秒检查 VNC 服务与 5900 监听，掉了就自动重启，避免"连不上"。
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\watchdog.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
while ($true) {
  Start-Sleep -Seconds 30
  $listen = @(Get-NetTCPConnection -LocalPort 5900 -State Listen -ErrorAction SilentlyContinue)
  if (-not $listen) {
    "$(Get-Date -Format o) 5900 掉了，重启 VNC 服务" | Out-File $log -Append
    Get-Service -ErrorAction SilentlyContinue |
      Where-Object { $_.Name -match 'vnc|tight' -or $_.DisplayName -match 'TightVNC' } |
      ForEach-Object { Restart-Service -Name $_.Name -Force -ErrorAction SilentlyContinue }
    Start-Sleep -Seconds 5
    $listen = @(Get-NetTCPConnection -LocalPort 5900 -State Listen -ErrorAction SilentlyContinue)
    if (-not $listen) {
      "$(Get-Date -Format o) 服务重启仍无监听，拉起 tvnserver" | Out-File $log -Append
      Start-Process 'C:\Program Files\TightVNC\tvnserver.exe' -WindowStyle Hidden
    }
  }
  if (-not (Get-Process explorer -ErrorAction SilentlyContinue)) {
    "$(Get-Date -Format o) explorer 不在，拉起" | Out-File $log -Append
    Start-Process explorer.exe
  }
}
