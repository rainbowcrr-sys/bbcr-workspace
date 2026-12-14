$ErrorActionPreference = 'Continue'
# 后台安装虚拟声卡（Scream），装好后 VM 里所有程序声音会经 UDP 组播给 bbcr-audio。
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
$log = "$root\ci-logs\audio-driver.txt"
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }
W "===== 虚拟声卡安装 ====="
$has = $false
try {
  Get-PnpDevice -Class AudioEndpoint -ErrorAction SilentlyContinue |
    Where-Object { $_.FriendlyName -match 'Scream' } | ForEach-Object { $has = $true }
} catch {}
if ($has) { W "  Scream 已存在" }
else {
  try {
    $rel = Invoke-RestMethod 'https://api.github.com/repos/duncanthrax/scream/releases/latest' -TimeoutSec 25
    $a = @($rel.assets | Where-Object { $_.name -match '\.zip$' })[0]
    if ($a) {
      W "  下载 $($a.name)"
      Invoke-WebRequest $a.browser_download_url -OutFile 'C:\run\scream.zip' -TimeoutSec 120
      Expand-Archive 'C:\run\scream.zip' 'C:\run\scream' -Force
      # 必须装 INF，只 add-driver .sys 会被忽略（Added driver packages: 0）
      # 必须选 x64 目录的 INF：递归第一个是 arm64，x64 runner 装不上且签名校验会报证书过期
      $infs = @(Get-ChildItem 'C:\run\scream' -Recurse -Filter '*.inf' -ErrorAction SilentlyContinue)
      $inf = @($infs | Where-Object { $_.FullName -match '\\x64\\' })[0]
      if (-not $inf) { $inf = @($infs | Where-Object { $_.FullName -notmatch '\\arm64\\' })[0] }
      if (-not $inf) { $inf = $infs[0] }
      if ($inf) {
        W "  安装 INF: $($inf.FullName)"
        pnputil /add-driver "$($inf.FullName)" /install 2>&1 | ForEach-Object { W "  pnputil: $_" }
        pnputil /scan-devices 2>&1 | Out-Null
        Start-Sleep -Seconds 4
        Get-PnpDevice -Class AudioEndpoint -ErrorAction SilentlyContinue |
          Where-Object { $_.FriendlyName -match 'Scream' } | ForEach-Object {
            $has = $true; W "  虚拟声卡上线: $($_.FriendlyName) [$($_.Status)]" }
      } else { W "  !! zip 内无 INF" }
    } else { W "  !! release 无 zip" }
  } catch { W "  安装异常: $($_.Exception.Message)" }
}
if ($has) {
  Set-Content 'C:\run\bbcr-driver-ok' -Value (Get-Date -Format o) -NoNewline
  choco install -y --no-progress nircmd 2>&1 | Select-Object -Last 3 | Out-Null
  $nc = 'C:\ProgramData\chocolatey\bin\nircmd.exe'
  if (-not (Test-Path $nc)) { $nc = (Get-Command nircmd.exe -ErrorAction SilentlyContinue).Source }
  if ($nc) {
    & $nc setdefaultsounddevice 'Scream' 1 2>&1 | Out-Null
    & $nc setdefaultsounddevice 'Scream' 2 2>&1 | Out-Null
    W "  默认播放设备 -> Scream"
  } else { W "  nircmd 未找到" }
} else {
  W "  !! 无虚拟声卡，系统声音无法转发（画面/操作不受影响）"
  Get-PnpDevice -Class AudioEndpoint -ErrorAction SilentlyContinue |
    ForEach-Object { W "  现有音频端点: $($_.FriendlyName) [$($_.Status)]" }
}
W "===== 驱动完成 ====="
