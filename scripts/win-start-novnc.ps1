$ErrorActionPreference = 'SilentlyContinue'
$target = Get-Content 'C:\run\vnc-target.txt' -Raw
if (-not $target) { $target = '127.0.0.1:5900' }
$target = $target.Trim()
$log = Join-Path $env:GITHUB_WORKSPACE 'ci-logs\novnc.txt'
"websockify -> $target" | Out-File $log -Append
Start-Process python -ArgumentList '-m','websockify','6080',$target,'--web','C:\novnc' -WindowStyle Hidden
