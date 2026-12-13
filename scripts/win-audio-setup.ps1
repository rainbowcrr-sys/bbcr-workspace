$ErrorActionPreference = 'Continue'
# 当前 VM 不重启的前提下装好音频转发：虚拟声卡 -> UDP PCM -> WebSocket(6081) -> 浏览器。
# 由 bbcr-guard 的每分钟 tick 检测到 marker 缺失时自动调用；接力新 VM 由 win-services 注册服务。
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

# 2) 虚拟声卡 Scream（不重启：pnputil 在线安装 PnP 驱动）
$hasScream = $false
try {
  Get-PnpDevice -Class AudioEndpoint -ErrorAction SilentlyContinue |
    Where-Object { $_.FriendlyName -match 'Scream' } | ForEach-Object { $hasScream = $true }
} catch {}
if ($hasScream) { W "  Scream 虚拟声卡已存在" }
else {
  try {
    $rel = Invoke-RestMethod 'https://api.github.com/repos/duncanthrax/scream/releases/latest' -TimeoutSec 30
    $a = @($rel.assets | Where-Object { $_.name -match '\.zip$' })[0]
    if ($a) {
      W "  下载 $($a.name)"
      Invoke-WebRequest $a.browser_download_url -OutFile 'C:\run\scream.zip' -TimeoutSec 180
      Expand-Archive 'C:\run\scream.zip' 'C:\run\scream' -Force
      $sys = @(Get-ChildItem 'C:\run\scream' -Recurse -Filter 'Scream.sys' -ErrorAction SilentlyContinue)[0]
      if ($sys) {
        $p = pnputil /add-driver "$($sys.FullName)" /install 2>&1
        $p | ForEach-Object { W "  pnputil: $_" }
        pnputil /scan-devices 2>&1 | Out-Null
        Start-Sleep -Seconds 4
        Get-PnpDevice -Class AudioEndpoint -ErrorAction SilentlyContinue |
          Where-Object { $_.FriendlyName -match 'Scream' } | ForEach-Object {
            $hasScream = $true; W "  虚拟声卡上线: $($_.FriendlyName) [$($_.Status)]" }
      } else { W "  !! zip 内未找到 Scream.sys" }
    } else { W "  !! release 无 zip" }
  } catch { W "  Scream 安装异常: $($_.Exception.Message)" }
}

# 3) 设为默认播放设备（nircmd 子串匹配），让所有程序声音走虚拟声卡
if ($hasScream) {
  choco install -y --no-progress nircmd 2>&1 | Select-Object -Last 3 | Out-Null
  $nc = 'C:\ProgramData\chocolatey\bin\nircmd.exe'
  if (-not (Test-Path $nc)) { $nc = (Get-Command nircmd.exe -ErrorAction SilentlyContinue).Source }
  if ($nc) {
    & $nc setdefaultsounddevice 'Scream' 1 2>&1 | Out-Null
    & $nc setdefaultsounddevice 'Scream' 2 2>&1 | Out-Null
    W "  默认播放设备 -> Scream"
  } else { W "  nircmd 未找到，默认设备可能未切换" }
} else {
  W "  !! 未检测到虚拟声卡：系统声音可能无法转发（画面/操作不受影响）"
  # 兜底探测：把现有音频端点写进日志，便于后续定位
  Get-PnpDevice -Class AudioEndpoint -ErrorAction SilentlyContinue |
    ForEach-Object { W "  音频端点: $($_.FriendlyName) [$($_.Status)]" }
}

# 4) 注册 bbcr-audio 系统服务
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
  W "  bbcr-audio 服务已注册并启动"
} else { W "  !! nssm/python 缺失，音频服务未注册" }

netsh advfirewall firewall add rule name="bbcr-audio-6081" dir=in action=allow protocol=TCP localport=6081 2>&1 | Out-Null
Set-Content $marker -Value (Get-Date -Format o) -NoNewline
W "===== 完成 marker=$marker ====="
