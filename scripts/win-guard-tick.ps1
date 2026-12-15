$ErrorActionPreference = 'SilentlyContinue'
# 单次巡检：被 Windows 计划任务每分钟独立触发，跑完即退出，不会累积卡死。
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
$log = "$root\ci-logs\service-guard.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Out-File $log -Append }

$cfEnabled = Test-Path 'C:\run\cloudflared-enabled.txt'
$names = @('tvnserver','bbcr-novnc','bbcr-cloudflared','bbcr-guard','bbcr-snapshot','bbcr-handoff','bbcr-audio')

# 1) 服务被关 / 被禁用 -> 拉回来（sc.exe start 非阻塞，不会挂起）
foreach ($n in $names) {
  if ($n -eq 'bbcr-cloudflared' -and -not $cfEnabled) { continue }
  $svc = Get-Service -Name $n -ErrorAction SilentlyContinue
  if (-not $svc -and $n -eq 'tvnserver') {
    $svc = @(Get-Service -ErrorAction SilentlyContinue | Where-Object { $_.Name -match 'vnc|tight' })[0]
  }
  if (-not $svc) { W "  $n 服务不存在"; continue }
  if ($svc.StartType -eq 'Disabled') {
    sc.exe config $svc.Name start= auto | Out-Null
    W "  $($svc.Name) 被禁用 -> Automatic"
  }
  if ($svc.Status -ne 'Running') {
    W "  $($svc.Name) 状态 $($svc.Status) -> 启动"
    sc.exe start $svc.Name | Out-Null
  }
}

# 2) 端口掉了 -> 重启对应服务（sc.exe stop/start，不等服务就绪）
$p5900 = @(Get-NetTCPConnection -LocalPort 5900 -State Listen -ErrorAction SilentlyContinue)
if (-not $p5900) {
  W '  5900 无监听 -> 重启 VNC 服务'
  Get-Service -ErrorAction SilentlyContinue | Where-Object { $_.Name -match 'vnc|tight' } |
    ForEach-Object { sc.exe stop $_.Name | Out-Null; Start-Sleep -Seconds 2; sc.exe start $_.Name | Out-Null }
}
$p6080 = @(Get-NetTCPConnection -LocalPort 6080 -State Listen -ErrorAction SilentlyContinue)
if (-not $p6080) {
  W '  6080 无监听 -> 重启 bbcr-novnc'
  sc.exe stop bbcr-novnc | Out-Null; Start-Sleep -Seconds 2; sc.exe start bbcr-novnc | Out-Null
}
$p6081 = @(Get-NetTCPConnection -LocalPort 6081 -State Listen -ErrorAction SilentlyContinue)
if (-not $p6081) {
  W '  6081 无监听 -> 重启 bbcr-audio'
  sc.exe stop bbcr-audio | Out-Null; Start-Sleep -Seconds 2; sc.exe start bbcr-audio | Out-Null
}

# 3) 锁屏/注销后回到可操作桌面
if (-not (Get-Process explorer -ErrorAction SilentlyContinue)) {
  W '  explorer 不在 -> 拉起'; Start-Process explorer.exe
}

# 4) 锁屏策略被组策略刷掉就修回（只写关键两项，不跑全量脚本）
$sys = 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System'
$psd = (Get-ItemProperty $sys -Name PromptOnSecureDesktop -ErrorAction SilentlyContinue).PromptOnSecureDesktop
$nls = (Get-ItemProperty 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\Personalization' -Name NoLockScreen -ErrorAction SilentlyContinue).NoLockScreen
if ($psd -ne 0 -or $nls -ne 1) {
  W "  锁屏策略被改动 -> 修复 (PromptOnSecureDesktop=$psd NoLockScreen=$nls)"
  New-ItemProperty $sys -Name PromptOnSecureDesktop -Value 0 -PropertyType DWord -Force | Out-Null
  New-ItemProperty 'HKLM:\SOFTWARE\Policies\Microsoft\Windows\Personalization' -Name NoLockScreen -Value 1 -PropertyType DWord -Force | Out-Null
}

# 6) 热更新：只比较 scripts/ 目录的实际版本，不受 inbox 分片提交干扰
Set-Location $root
Remove-Item -Recurse -Force '.git\rebase-merge','.git\rebase-apply','.git\index.lock' -ErrorAction SilentlyContinue
$null = git fetch -q origin main 2>&1
$null = git -c user.email=bbcr-bot@users.noreply.github.com -c user.name=bbcr-bot merge -q --no-edit -X ours origin/main 2>&1
if ($LASTEXITCODE -eq 0) {
  $marker = 'C:\run\scripts-rev.txt'
  # 取最近一次真正改动 scripts/ 的提交，而不是 HEAD（大文件上传时 HEAD 每分钟都变）
  $rev = (git log -1 --format=%H -- scripts 2>$null)
  $old = Get-Content $marker -ErrorAction SilentlyContinue
  if ($rev -and $old -and $rev -ne $old) {
    W "  脚本已更新 $old -> $rev，重启快照服务加载新逻辑"
    sc.exe stop bbcr-snapshot | Out-Null; Start-Sleep -Seconds 2; sc.exe start bbcr-snapshot | Out-Null
  }
  if ($rev) { Set-Content $marker -Value $rev -NoNewline }
}

# 7) 音频转发未部署/服务没了就补上（当前 VM 不重启，接力机开机也走这里）
# 只补缺失的服务/页面；虚拟声卡驱动装不上属已知限制，不再每分钟重装服务
if (-not (Get-Service -Name 'bbcr-audio' -ErrorAction SilentlyContinue) -or
    -not (Test-Path 'C:\novnc\av.html')) {
  W '  音频转发未就绪 -> 执行 win-audio-setup.ps1'
  & "$root\scripts\win-audio-setup.ps1" | Out-Null
}
# 虚拟声卡定时重试（INF 版脚本），10 分钟一次，不阻塞 tick
if (-not (Test-Path 'C:\run\bbcr-driver-ok')) {
  $try = Get-Item 'C:\run\bbcr-driver-running' -ErrorAction SilentlyContinue
  if (-not $try -or ((Get-Date) - $try.LastWriteTime).TotalMinutes -gt 10) {
    Set-Content 'C:\run\bbcr-driver-running' -Value (Get-Date -Format o) -NoNewline
    W '  虚拟声卡未就绪 -> 后台重试 INF 安装'
    Start-Process pwsh -ArgumentList '-NoProfile','-File',"$root\scripts\win-audio-driver.ps1" -WindowStyle Hidden
  }
}

# 8) 分片上传停滞自动接管：浏览器关了 / 503 卡住时，VM 自己从本地 zip 补片
$cdir = Join-Path $root 'inbox\.chunks\dfab5aac'
if ((Test-Path $cdir) -and -not (Test-Path (Join-Path $cdir 'manifest.json'))) {
  $cnt = @(Get-ChildItem $cdir -File -ErrorAction SilentlyContinue | Where-Object { $_.Name -match '^\d{4}$' }).Count
  $pf = 'C:\run\chunk-progress.txt'
  $raw = Get-Content $pf -ErrorAction SilentlyContinue
  $parts = if ($raw) { $raw.Split('|') } else { @('0','') }
  $ocnt = [int]$parts[0]; $ots = $parts[1]
  $age = 999
  if ($ots) { try { $age = ((Get-Date) - [datetime]$ots).TotalMinutes } catch {} }
  if ($cnt -ne $ocnt) {
    Set-Content $pf -Value "$cnt|$(Get-Date -Format o)" -NoNewline
  } elseif ($age -gt 6 -and -not (Test-Path 'C:\run\chunk-resume.lock')) {
    W "分片进度停在 $cnt 片已 $([int]$age) 分钟 -> VM 端自动接管补传"
    Set-Content $pf -Value "$cnt|$(Get-Date -Format o)" -NoNewline
    Start-Process pwsh -ArgumentList '-NoProfile','-File',"$root\scripts\win-chunk-resume.ps1" -WindowStyle Hidden
  }
}

# 9) 当前 VM 热补 IDM Edge 插件（新机开机脚本已自带，这里给已开机的机器补上）
if (-not (Test-Path 'C:\run\idm-edge-ext-ok')) {
  $crx = 'C:\Program Files (x86)\Internet Download Manager\IDMEdgeExt.crx'
  if (Test-Path $crx) {
    try {
      $k = 'HKLM:\SOFTWARE\Microsoft\Edge\Extensions\ngpampappnmepgilojfohaspphelhikceh'
      New-Item -Path $k -Force | Out-Null
      New-ItemProperty -Path $k -Name 'path' -Value $crx -PropertyType String -Force | Out-Null
      New-ItemProperty -Path $k -Name 'version' -Value '1.0.0' -PropertyType String -Force | Out-Null
      Set-Content 'C:\run\idm-edge-ext-ok' -Value (Get-Date -Format o) -NoNewline
      W '  IDM Edge 插件本地 crx 已注册'
    } catch {}
  }
}

$st = @(Get-Service -ErrorAction SilentlyContinue | Where-Object { $_.Name -match 'vnc|tight|bbcr-' } |
       ForEach-Object { "$($_.Name)=$($_.Status)" })
W "tick 5900=$([bool]$p5900) 6080=$([bool]$p6080) 6081=$([bool]$p6081) | $($st -join ' ')"
