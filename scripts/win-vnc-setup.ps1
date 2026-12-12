$ErrorActionPreference = 'Continue'
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\vnc-setup.txt"
function W($s) { $s | Tee-Object -FilePath $log -Append }

W "===== 查清 TightVNC 到底以什么身份在跑 ====="
$svcs = @(Get-Service -ErrorAction SilentlyContinue | Where-Object {
    $_.Name -match 'vnc|tight' -or $_.DisplayName -match 'TightVNC|VNC' })
foreach ($s in $svcs) { W ("服务: Name=$($s.Name) Display=$($s.DisplayName) Status=$($s.Status) StartType=$($s.StartType)") }
if (-not $svcs) { W "未发现 VNC 服务（可能是应用模式）" }

$listen = @(Get-NetTCPConnection -LocalPort 5900 -State Listen -ErrorAction SilentlyContinue)
foreach ($c in $listen) {
  $p = Get-Process -Id $c.OwningProcess -ErrorAction SilentlyContinue
  W ("5900 PID=$($c.OwningProcess) 进程=$($p.ProcessName) 路径=$($p.Path) 监听地址=$($c.LocalAddress)")
}

# ---- 配置：三处都写，覆盖服务(SYSTEM)/当前用户/默认用户三种 HKCU 视图 ----
$keys = @(
  "HKLM:\SOFTWARE\TightVNC\Server",
  "HKCU:\SOFTWARE\TightVNC\Server",
  "Registry::HKEY_USERS\.DEFAULT\Software\TightVNC\Server"
)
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
}
$pwBytes = [byte[]](0x1c,0xf5,0x90,0xce,0x50,0x8b,0x26,0x95)  # DES("bbcr2026")

foreach ($key in $keys) {
  New-Item -Path $key -Force | Out-Null
  foreach ($k in $vals.Keys) {
    New-ItemProperty -Path $key -Name $k -Value $vals[$k] -PropertyType DWord -Force | Out-Null
  }
  New-ItemProperty -Path $key -Name 'IpAccessControl' -Value '' -PropertyType String -Force | Out-Null
  New-ItemProperty -Path $key -Name 'Password' -Value $pwBytes -PropertyType Binary -Force | Out-Null
  New-ItemProperty -Path $key -Name 'PasswordViewOnly' -Value $pwBytes -PropertyType Binary -Force | Out-Null
  W "已写 $key"
}
W "HKLM 关键值:"
Get-ItemProperty $keys[0] | Select-Object AllowLoopback, LoopbackOnly, AcceptRfbConnections, UseVncAuthentication, RfbPort |
  Format-List | Out-String | ForEach-Object { W $_ }

# ---- 停掉现有监听进程，再重启服务（服务才会重新读配置）----
foreach ($c in $listen) { Stop-Process -Id $c.OwningProcess -Force -ErrorAction SilentlyContinue }
Get-Process -Name tvnserver -ErrorAction SilentlyContinue | Stop-Process -Force
foreach ($s in $svcs) { Stop-Service -Name $s.Name -Force -ErrorAction SilentlyContinue }
Start-Sleep -Seconds 3

$started = $false
foreach ($s in $svcs) {
  try {
    Start-Service -Name $s.Name -ErrorAction Stop
    W "已重启服务 $($s.Name)"; $started = $true
  } catch { W "服务 $($s.Name) 启动失败: $_" }
}
if (-not $started) {
  $tvn = "C:\Program Files\TightVNC\tvnserver.exe"
  if (Test-Path $tvn) { Start-Process $tvn -WindowStyle Hidden; W "以应用模式启动 tvnserver" }
}
Start-Sleep -Seconds 8

W "===== 重启后 5900 ====="
$after = @(Get-NetTCPConnection -LocalPort 5900 -State Listen -ErrorAction SilentlyContinue)
foreach ($c in $after) {
  $p = Get-Process -Id $c.OwningProcess -ErrorAction SilentlyContinue
  W ("  PID=$($c.OwningProcess) 进程=$($p.ProcessName) 地址=$($c.LocalAddress)")
}
if (-not $after) { W "  !! 5900 无监听" }

# websockify 连本机真实网卡 IP，源地址非 127.0.0.1，绕开 TightVNC 的 loopback 判定
$ip = (Get-NetIPAddress -AddressFamily IPv4 -ErrorAction SilentlyContinue |
       Where-Object { $_.IPAddress -notlike '127.*' -and $_.IPAddress -notlike '169.254.*' } |
       Select-Object -First 1).IPAddress
if (-not $ip) { $ip = "127.0.0.1" }
W "websockify 目标: $ip`:5900"
Set-Content -Path "C:\run\vnc-target.txt" -Value "$ip`:5900" -NoNewline
netsh advfirewall firewall add rule name="bbcr-vnc-5900" dir=in action=allow protocol=TCP localport=5900 2>&1 | Out-Null
W "===== 完成 ====="
