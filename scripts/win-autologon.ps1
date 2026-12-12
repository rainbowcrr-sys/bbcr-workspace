$ErrorActionPreference = 'Continue'
# 用户改系统语言会触发 Windows 注销；注销后如果没有自动登录，VNC 就停在登录屏回不去。
# 本脚本配置 Winlogon 自动登录，注销/锁屏后自动回到桌面。
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\autologon.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }

$user = $env:USERNAME
$computer = $env:COMPUTERNAME
$pass = 'Bbcr#2026Vm!'
W "当前用户=$user 计算机=$computer"

Get-CimInstance Win32_Service -ErrorAction SilentlyContinue |
  Where-Object { $_.Name -match 'runner|actions' -or $_.PathName -match 'Runner.Listener' } |
  ForEach-Object { W ("服务 $($_.Name) 运行身份=$($_.StartName)") }

$out = net user $user $pass /passwordchg:no /expires:never 2>&1
W ("net user 结果: " + ($out | Out-String).Trim())

try {
  $w = 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon'
  Set-ItemProperty $w -Name AutoAdminLogon -Value '1'
  Set-ItemProperty $w -Name DefaultUserName -Value $user
  Set-ItemProperty $w -Name DefaultPassword -Value $pass
  Set-ItemProperty $w -Name DefaultDomainName -Value $computer
  New-ItemProperty $w -Name AutoLogonCount -Value 9999 -PropertyType DWord -Force | Out-Null
  W "AutoAdminLogon=1 已配置（注销后自动回桌面，VNC 不会停在登录屏）"
} catch { W "Winlogon 写入失败: $_" }

# 关锁屏，避免移动端误触锁屏后黑屏
try {
  $p = 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\Personalization'
  New-Item -Path $p -Force | Out-Null
  New-ItemProperty $p -Name NoLockScreen -Value 1 -PropertyType DWord -Force | Out-Null
  W "NoLockScreen=1"
} catch { W "NoLockScreen 写入失败（可忽略）: $_" }

W "===== 自动登录配置完成 ====="
