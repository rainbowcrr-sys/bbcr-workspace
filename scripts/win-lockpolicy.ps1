$ErrorActionPreference = 'Continue'
# 锁屏也能操作：服务模式抓 console + 禁锁屏/屏保/睡眠 + 关 UAC 安全桌面。
# 每台 VM 开机跑一次，守护服务每分钟也会调用它修复被组策略刷掉的值。
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\lockpolicy.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }

function SetD($path,$name,$val) {
  try {
    New-Item -Path $path -Force | Out-Null
    New-ItemProperty -Path $path -Name $name -Value $val -PropertyType DWord -Force | Out-Null
  } catch { W "  !! $path\$name 写入失败: $_" }
}
function SetS($path,$name,$val) {
  try {
    New-Item -Path $path -Force | Out-Null
    New-ItemProperty -Path $path -Name $name -Value $val -PropertyType String -Force | Out-Null
  } catch { W "  !! $path\$name 写入失败: $_" }
}

W "===== 锁屏可用策略 ====="
# 1) 不锁屏、无屏保、屏保不要求重新登录
SetD 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\Personalization' 'NoLockScreen' 1
SetS 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\Control Panel\Desktop' 'ScreenSaveActive' '0'
SetS 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\Control Panel\Desktop' 'SCRNSAVE.EXE' ''
SetD 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\Control Panel\Desktop' 'ScreenSaverIsSecure' 0
SetD 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System' 'InactivityTimeoutSecs' 0
SetD 'HKCU:\Control Panel\Desktop' 'ScreenSaveActive' 0
SetD 'HKCU:\Control Panel\Desktop' 'ScreenSaverIsSecure' 0

# 2) UAC 安全桌面会让 VNC 看得见却点不动（输入被切到 Winlogon 安全桌面）
SetD 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System' 'PromptOnSecureDesktop' 0
SetD 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System' 'ConsentPromptBehaviorAdmin' 0
SetD 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System' 'EnableLUA' 0
W "  PromptOnSecureDesktop=0 / ConsentPromptBehaviorAdmin=0 / EnableLUA=0（EnableLUA 重启后完全生效）"

# 3) 不睡眠不休眠不关显示器，避免会话断开
powercfg /change standby-timeout-ac 0 2>&1 | Out-Null
powercfg /change hibernate-timeout-ac 0 2>&1 | Out-Null
powercfg /change monitor-timeout-ac 0 2>&1 | Out-Null
powercfg /hibernate off 2>&1 | Out-Null
W "  powercfg: 待机/休眠/关屏 全部 0"

# 4) TightVNC 必须是 SYSTEM 服务，才能在登录屏/锁屏桌面继续抓屏与注入输入
$tvn = "C:\Program Files\TightVNC\tvnserver.exe"
$svc = @(Get-Service -ErrorAction SilentlyContinue | Where-Object { $_.Name -match 'vnc|tight' -or $_.DisplayName -match 'TightVNC' })
if (-not $svc -and (Test-Path $tvn)) {
  W "  未发现 TightVNC 服务，执行 -install 注册为系统服务"
  & $tvn -install 2>&1 | ForEach-Object { W "  install: $_" }
  Start-Sleep -Seconds 3
  $svc = @(Get-Service -ErrorAction SilentlyContinue | Where-Object { $_.Name -match 'vnc|tight' -or $_.DisplayName -match 'TightVNC' })
}
foreach ($s in $svc) {
  sc.exe config $s.Name start= auto 2>&1 | Out-Null
  sc.exe failure $s.Name reset= 0 actions= restart/5000 2>&1 | Out-Null
  W "  VNC 服务 $($s.Name): StartType=Automatic, SCM 失败自动重启"
  if ($s.Status -ne 'Running') {
    Start-Service $s.Name -ErrorAction SilentlyContinue
    W "  已启动 $($s.Name)"
  }
}
if (-not $svc) { W "  !! TightVNC 服务仍未注册（锁屏下可能无法操作）" }
W "===== 完成 ====="
