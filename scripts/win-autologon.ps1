$ErrorActionPreference = 'Continue'
# 用户改语言触发注销后，VNC 会停在登录屏。配置自动登录回到桌面。
# 两个坑（日志实证）：
#  1) 改 runneradmin 密码 -> System error 1322（禁止改动管理账户）
#  2) 新建账户 bbcr 用密码 Bbcr#2026Vm! -> 2245（密码不能包含账户名）
# 所以：账户名与密码互不包含，密码满足复杂性（大小写+数字+符号，足够长）。
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\autologon.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }

$user = 'vmdesktop'
$pass = 'Unity6-VM-2026-December!#7xQm'
$computer = $env:COMPUTERNAME
W "自动登录专用账户=$user 计算机=$computer"

$ok = $false
try {
  $sec = ConvertTo-SecureString $pass -AsPlainText -Force
  if (-not (Get-LocalUser -Name $user -ErrorAction SilentlyContinue)) {
    New-LocalUser -Name $user -Password $sec -PasswordNeverExpires -AccountNeverExpires -ErrorAction Stop | Out-Null
  }
  Add-LocalGroupMember -Group 'Administrators' -Member $user -ErrorAction SilentlyContinue
  $ok = $true
  W "New-LocalUser 成功并加入管理员组"
} catch {
  W "New-LocalUser 失败: $($_.Exception.Message)"
  $a = net user $user $pass /add /passwordchg:no /expires:never 2>&1
  W ("net user /add: " + ($a | Out-String).Trim())
  $b = net localgroup Administrators $user /add 2>&1
  W ("加入管理员组: " + ($b | Out-String).Trim())
  $ok = [bool](Get-LocalUser -Name $user -ErrorAction SilentlyContinue)
}

if ($ok) {
  try {
    $w = 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon'
    Set-ItemProperty $w -Name AutoAdminLogon -Value '1'
    Set-ItemProperty $w -Name DefaultUserName -Value $user
    Set-ItemProperty $w -Name DefaultPassword -Value $pass
    Set-ItemProperty $w -Name DefaultDomainName -Value $computer
    New-ItemProperty $w -Name AutoLogonCount -Value 9999 -PropertyType DWord -Force | Out-Null
    W "AutoAdminLogon=1 -> $user（注销后自动回桌面，VNC 不会停在登录屏）"
  } catch { W "Winlogon 写入失败: $_" }
} else {
  W "!! 账户仍创建失败，自动登录未配置（注销后需重开 VM）"
}

try {
  $p = 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\Personalization'
  New-Item -Path $p -Force | Out-Null
  New-ItemProperty $p -Name NoLockScreen -Value 1 -PropertyType DWord -Force | Out-Null
  W "NoLockScreen=1"
} catch { W "NoLockScreen 写入失败（可忽略）: $_" }

W "===== 自动登录配置完成 ====="
$global:LASTEXITCODE = 0
exit 0
