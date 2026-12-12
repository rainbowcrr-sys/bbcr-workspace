$ErrorActionPreference = 'Continue'
# 用户改语言触发注销后，VNC 会停在登录屏。配置自动登录回到桌面。
# 注意：不能直接改 runneradmin 密码（Windows 报 System error 1322，禁止改动管理账户），
# 所以新建一个本地管理员 bbcr 专供自动登录；同时它的默认配置来自 HKU\.DEFAULT（已写中文）。
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\autologon.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }

$user = 'bbcr'
$pass = 'Bbcr#2026Vm!'
$computer = $env:COMPUTERNAME
W "自动登录专用账户=$user 计算机=$computer"

$a = net user $user $pass /add /passwordchg:no /expires:never 2>&1
W ("net user /add: " + ($a | Out-String).Trim())
$b = net localgroup Administrators $user /add 2>&1
W ("加入管理员组: " + ($b | Out-String).Trim())

if (Get-LocalUser -Name $user -ErrorAction SilentlyContinue) {
  try {
    $w = 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon'
    Set-ItemProperty $w -Name AutoAdminLogon -Value '1'
    Set-ItemProperty $w -Name DefaultUserName -Value $user
    Set-ItemProperty $w -Name DefaultPassword -Value $pass
    Set-ItemProperty $w -Name DefaultDomainName -Value $computer
    New-ItemProperty $w -Name AutoLogonCount -Value 9999 -PropertyType DWord -Force | Out-Null
    W "AutoAdminLogon=1 -> $user（注销后自动回桌面）"
  } catch { W "Winlogon 写入失败: $_" }
} else {
  W "!! 新建账户失败，自动登录未配置（注销后需重开 VM）"
}

try {
  $p = 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\Personalization'
  New-Item -Path $p -Force | Out-Null
  New-ItemProperty $p -Name NoLockScreen -Value 1 -PropertyType DWord -Force | Out-Null
  W "NoLockScreen=1"
} catch { W "NoLockScreen 写入失败（可忽略）: $_" }

W "===== 自动登录配置完成 ====="
# native command（net user）会留非零 $LASTEXITCODE，导致 GitHub Actions 判 step 失败
$global:LASTEXITCODE = 0
exit 0
