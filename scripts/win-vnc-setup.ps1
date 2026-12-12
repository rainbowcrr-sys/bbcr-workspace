$ErrorActionPreference = 'Continue'
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\vnc-setup.txt"
function W($s) { $s | Tee-Object -FilePath $log -Append }

W "===== TightVNC 彻底重启（关键：注册表在启动时才读）====="

# 1) 先杀干净：choco 安装时 tvnserver 可能已经以默认配置跑起来了
Get-Process -Name tvnserver, tvnviewer -ErrorAction SilentlyContinue | Stop-Process -Force
Stop-Service -Name tvnserver, "TightVNC Server" -ErrorAction SilentlyContinue -Force
Start-Sleep -Seconds 2
W ("残留 tvnserver 进程: " + (@(Get-Process -Name tvnserver -ErrorAction SilentlyContinue).Count))

# 2) 写注册表（TightVNC 官方键名就是 AllowLoopback，不是 AllowLoopbackConnections）
$key = "HKLM:\SOFTWARE\TightVNC\Server"
New-Item -Path $key -Force | Out-Null
$vals = @{
  AllowLoopback          = 1
  LoopbackOnly           = 0
  AcceptRfbConnections   = 1
  UseVncAuthentication   = 0
  UseControlAuthentication = 0
  QueryAcceptOnTimeout   = 0
  QueryTimeout           = 1
  RfbPort                = 5900
  HttpPort               = 5800
  RunControlInterface    = 0
  AlwaysShared           = 1
  NeverShared            = 0
  DisconnectClients      = 0
  EnableFileTransfers    = 0
  AcceptHttpConnections  = 0
  IpAccessControl        = ""
}
foreach ($k in $vals.Keys) {
  $v = $vals[$k]
  if ($v -is [int]) { New-ItemProperty -Path $key -Name $k -Value $v -PropertyType DWord -Force | Out-Null }
  else { New-ItemProperty -Path $key -Name $k -Value $v -PropertyType String -Force | Out-Null }
}
W "注册表已写入:"
Get-ItemProperty $key | Select-Object AllowLoopback, LoopbackOnly, AcceptRfbConnections, UseVncAuthentication, RfbPort |
  Format-List | Out-String | ForEach-Object { W $_ }

# 3) 以应用模式重启（不带 -start，避免走服务缓存配置）
$tvn = "C:\Program Files\TightVNC\tvnserver.exe"
if (Test-Path $tvn) {
  Start-Process $tvn -WindowStyle Hidden
  W "tvnserver.exe 已重启（应用模式，重读注册表）"
} else {
  W "!! 未找到 $tvn"
}
Start-Sleep -Seconds 6

# 4) 监听状态
W "===== 5900 监听 ====="
netstat -ano -p TCP | Select-String ':5900' | ForEach-Object { W $_.ToString().Trim() }

# 5) 算本机真实网卡 IP：websockify 连它而不是 127.0.0.1，
#    源地址不是 loopback，TightVNC 就不会触发"禁止 loopback"判定（双保险）
$ip = (Get-NetIPAddress -AddressFamily IPv4 -ErrorAction SilentlyContinue |
       Where-Object { $_.IPAddress -notlike '127.*' -and $_.IPAddress -notlike '169.254.*' } |
       Select-Object -First 1).IPAddress
if (-not $ip) { $ip = "127.0.0.1" }
W "websockify 目标: $ip`:5900"
Set-Content -Path "C:\run\vnc-target.txt" -Value "$ip`:5900" -NoNewline

# 6) 防火墙放行（本机回环/本机 IP 之间）
netsh advfirewall firewall add rule name="bbcr-vnc-5900" dir=in action=allow protocol=TCP localport=5900 2>&1 | Out-Null
W "===== 完成 ====="
