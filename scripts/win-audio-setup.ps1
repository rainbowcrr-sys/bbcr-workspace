$ErrorActionPreference = 'Continue'
# 音频转发部署（秒级完成，绝不能阻塞 workflow step）：
# av.html + bbcr-audio 服务(6081)。虚拟声卡驱动单独后台跑，不卡这里。
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
$log  = "$root\ci-logs\audio-setup.txt"
$marker = 'C:\run\bbcr-audio-ready'
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
New-Item -ItemType Directory -Force C:\run | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }

W "===== 音频转发部署 ====="
# 1) 单页 AV 页面放进 noVNC 静态目录
$src = "$root\scripts\av.html"
if ((Test-Path $src) -and (Test-Path 'C:\novnc')) {
  Copy-Item $src 'C:\novnc\av.html' -Force
  W "  av.html 已放到 C:\novnc"
}

# 2) 注册 bbcr-audio 系统服务（PCM UDP -> WebSocket 6081）
$nssm = (Get-Command nssm.exe -ErrorAction SilentlyContinue).Source
if (-not $nssm) { $nssm = 'C:\ProgramData\chocolatey\bin\nssm.exe' }
$python = (Get-Command python.exe -ErrorAction SilentlyContinue).Source
if (-not $python) { $python = 'C:\Python313\python.exe' }
if ((Test-Path $nssm) -and (Test-Path "$root\scripts\audio_bridge.py")) {
  & $nssm stop bbcr-audio confirm 2>&1 | Out-Null
  & $nssm remove bbcr-audio confirm 2>&1 | Out-Null
  & $nssm install bbcr-audio $python 2>&1 | Out-Null
  & $nssm set bbcr-audio AppParameters "`"$root\scripts\audio_bridge.py`"" 2>&1 | Out-Null
  & $nssm set bbcr-audio AppDirectory $root 2>&1 | Out-Null
  & $nssm set bbcr-audio DisplayName 'BBCR Audio Bridge' 2>&1 | Out-Null
  & $nssm set bbcr-audio Start SERVICE_AUTO_START 2>&1 | Out-Null
  & $nssm set bbcr-audio AppEnvironmentExtra "GITHUB_WORKSPACE=$root" 2>&1 | Out-Null
  & $nssm set bbcr-audio AppExit Default Restart 2>&1 | Out-Null
  & $nssm set bbcr-audio AppRestartDelay 5000 2>&1 | Out-Null
  & $nssm set bbcr-audio AppStdout "$root\ci-logs\bbcr-audio.out.log" 2>&1 | Out-Null
  & $nssm set bbcr-audio AppStderr "$root\ci-logs\bbcr-audio.err.log" 2>&1 | Out-Null
  sc.exe failure bbcr-audio reset= 0 actions= restart/5000 2>&1 | Out-Null
  sc.exe start bbcr-audio 2>&1 | Out-Null
  W "  bbcr-audio 服务已注册并启动 (6081)"
} else { W "  !! nssm/python/audio_bridge.py 缺失" }

netsh advfirewall firewall add rule name="bbcr-audio-6081" dir=in action=allow protocol=TCP localport=6081 2>&1 | Out-Null

# 3) 虚拟声卡驱动后台装，不阻塞本脚本
$drv = "$root\scripts\win-audio-driver.ps1"
if ((Test-Path $drv) -and -not (Test-Path 'C:\run\bbcr-driver-ok')) {
  $last = Get-Item 'C:\run\bbcr-driver-running' -ErrorAction SilentlyContinue
  if (-not $last -or ((Get-Date) - $last.LastWriteTime).TotalMinutes -gt 3) {
    Set-Content 'C:\run\bbcr-driver-running' -Value (Get-Date -Format o) -NoNewline
    Start-Process pwsh -ArgumentList '-NoProfile','-ExecutionPolicy','Bypass','-File',$drv -WindowStyle Hidden
    W "  驱动安装已后台启动"
  }
}

Set-Content $marker -Value (Get-Date -Format o) -NoNewline
W "===== 完成 ====="
