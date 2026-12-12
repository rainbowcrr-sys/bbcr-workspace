$ErrorActionPreference = 'Continue'
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\vnc-setup.txt"
function W($s) { $s | Tee-Object -FilePath $log -Append }

W "===== TightVNC 彻底重启（注册表只在进程启动时读）====="

# 1) 按 5900 的实际监听 PID 杀干净，别只靠进程名/服务名猜
$before = Get-NetTCPConnection -LocalPort 5900 -State Listen -ErrorAction SilentlyContinue
foreach ($c in $before) {
  W "杀掉占用 5900 的 PID $($c.OwningProcess)"
  Stop-Process -Id $c.OwningProcess -Force -ErrorAction SilentlyContinue
}
Get-Process -Name tvnserver -ErrorAction SilentlyContinue | Stop-Process -Force
Get-Service -ErrorAction SilentlyContinue | Where-Object { $_.Name -match 'vnc' -or $_.DisplayName -match 'TightVNC' } | ForEach-Object {
  W "停止服务 $($_.Name)"; Stop-Service -Name $_.Name -Force -ErrorAction SilentlyContinue
}
Start-Sleep -Seconds 3
W ("残留 5900 监听: " + (@(Get-NetTCPConnection -LocalPort 5900 -State Listen -ErrorAction SilentlyContinue).Count))

# 2) 写注册表。TightVNC 官方键名是 AllowLoopback（不是 AllowLoopbackConnections）
$key = "HKLM:\SOFTWARE\TightVNC\Server"
New-Item -Path $key -Force | Out-Null
$vals = @{
  AllowLoopback            = 1
  LoopbackOnly             = 0
  AcceptRfbConnections     = 1
  UseVncAuthentication     = 0
  UseControlAuthentication = 0
  QueryAcceptOnTimeout     = 0
  QueryTimeout             = 1
  RfbPort                  = 5900
  HttpPort                 = 5800
  RunControlInterface      = 0
  AlwaysShared             = 1
  NeverShared              = 0
  DisconnectClients        = 0
  EnableFileTransfers      = 0
  AcceptHttpConnections    = 0
  IpAccessControl          = ""
}
foreach ($k in $vals.Keys) {
  $v = $vals[$k]
  if ($v -is [int]) { New-ItemProperty -Path $key -Name $k -Value $v -PropertyType DWord -Force | Out-Null }
  else { New-ItemProperty -Path $key -Name $k -Value $v -PropertyType String -Force | Out-Null }
}
# 兜底：万一 UseVncAuthentication=0 没被读进去，服务端仍会要 VNC Auth，
# 这里预置一个已知密码 bbcr2026 的 DES 值，URL 带上就能进。
$pwBytes = [byte[]](0x1c,0xf5,0x90,0xce,0x50,0x8b,0x26,0x95)
New-ItemProperty -Path $key -Name 'Password'         -Value $pwBytes -PropertyType Binary -Force | Out-Null
New-ItemProperty -Path $key -Name 'PasswordViewOnly' -Value $pwBytes -PropertyType Binary -Force | Out-Null
W "注册表关键值:"
Get-ItemProperty $key | Select-Object AllowLoopback, LoopbackOnly, AcceptRfbConnections, UseVncAuthentication, RfbPort |
  Format-List | Out-String | ForEach-Object { W $_ }

# 3) 应用模式重启，确保重读注册表
$tvn = "C:\Program Files\TightVNC\tvnserver.exe"
if (Test-Path $tvn) {
  Start-Process $tvn -WindowStyle Hidden
  W "tvnserver.exe 已重启（应用模式）"
} else { W "!! 未找到 $tvn" }
Start-Sleep -Seconds 7

W "===== 5900 监听 ====="
$after = Get-NetTCPConnection -LocalPort 5900 -State Listen -ErrorAction SilentlyContinue
foreach ($c in $after) { W ("  PID $($c.OwningProcess)  LocalAddress $($c.LocalAddress)") }
if (-not $after) { W "  !! 5900 未监听" }

# 4) websockify 连本机真实网卡 IP，源地址非 loopback（双保险）
$ip = (Get-NetIPAddress -AddressFamily IPv4 -ErrorAction SilentlyContinue |
       Where-Object { $_.IPAddress -notlike '127.*' -and $_.IPAddress -notlike '169.254.*' } |
       Select-Object -First 1).IPAddress
if (-not $ip) { $ip = "127.0.0.1" }
W "websockify 目标: $ip`:5900"
Set-Content -Path "C:\run\vnc-target.txt" -Value "$ip`:5900" -NoNewline

netsh advfirewall firewall add rule name="bbcr-vnc-5900" dir=in action=allow protocol=TCP localport=5900 2>&1 | Out-Null
W "===== 完成 ====="
