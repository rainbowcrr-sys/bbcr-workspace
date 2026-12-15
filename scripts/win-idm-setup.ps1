$ErrorActionPreference = 'Continue'
# 每台 VM 开机执行：装 IDM + Edge 集成插件 + 桌面放一个 .url 双击开 Edge 上传页。
# 桌面那个是纯文本 Internet Shortcut（.url），不是 cmd/bat/vbs/脚本。
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
$log = "$root\ci-logs\idm-setup.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }
W "===== IDM / Edge 插件 / 桌面快捷方式 ====="

# 1) 装 IDM
$idm = Get-Item 'C:\Program Files (x86)\Internet Download Manager\IDMan.exe' -ErrorAction SilentlyContinue
if (-not $idm) { $idm = Get-Item 'C:\Program Files\Internet Download Manager\IDMan.exe' -ErrorAction SilentlyContinue }
if ($idm) { W "  IDM 已装: $($idm.FullName)" }
else {
  W '  choco 安装 internet-download-manager ...'
  choco install -y --no-progress internet-download-manager 2>&1 | Select-Object -Last 8 | ForEach-Object { W "  choco: $_" }
  $idm = Get-Item 'C:\Program Files (x86)\Internet Download Manager\IDMan.exe' -ErrorAction SilentlyContinue
  if (-not $idm) { $idm = Get-Item 'C:\Program Files\Internet Download Manager\IDMan.exe' -ErrorAction SilentlyContinue }
  if ($idm) { W "  IDM 装好: $($idm.FullName)" }
  else {
    # 官方安装器兜底（静默参数），不阻塞太久
    W '  choco 未装上，试官方安装器'
    try {
      Invoke-WebRequest 'https://www.internetdownloadmanager.com/idman632.exe' -OutFile 'C:\run\idman.exe' -TimeoutSec 90
      Start-Process 'C:\run\idman.exe' -ArgumentList '/VERYSILENT','/NORESTART' -Wait -Timeout 180 -ErrorAction SilentlyContinue
      $idm = Get-Item 'C:\Program Files (x86)\Internet Download Manager\IDMan.exe' -ErrorAction SilentlyContinue
      if ($idm) { W "  官方安装器装好: $($idm.FullName)" }
    } catch { W "  官方安装器异常: $($_.Exception.Message)" }
  }
}
if (-not $idm) { W '  !! IDM 最终未安装（不影响桌面与上传页）' }

# 2) Edge 强制装 IDM Integration Module 扩展
# ngpampappnmepgilojfohaspphelhikceh = IDM Integration Module（Chrome/Edge 通用扩展 ID）
$ext = 'ngpampappnmepgilojfohaspphelhikceh'
try {
  $base = 'HKLM:\SOFTWARE\Policies\Microsoft\Edge\ExtensionInstallForcelist'
  New-Item -Path $base -Force | Out-Null
  New-ItemProperty -Path $base -Name '1' -Value "$ext;https://edge.microsoft.com/extensionwebstorebase/v1/crx" -PropertyType String -Force | Out-Null
  New-ItemProperty -Path $base -Name '2' -Value "$ext;https://clients2.google.com/service/update2/crx" -PropertyType String -Force | Out-Null
  $allow = 'HKLM:\SOFTWARE\Policies\Microsoft\Edge\ExtensionInstallAllowlist'
  New-Item -Path $allow -Force | Out-Null
  New-ItemProperty -Path $allow -Name '1' -Value $ext -PropertyType String -Force | Out-Null
  $src = 'HKLM:\SOFTWARE\Policies\Microsoft\Edge\ExtensionInstallSources'
  New-Item -Path $src -Force | Out-Null
  New-ItemProperty -Path $src -Name '1' -Value 'https://clients2.google.com/service/update2/crx' -PropertyType String -Force | Out-Null
  W "  Edge 策略已写：强制安装 IDM Integration Module ($ext)"
} catch { W "  Edge 策略写入异常: $($_.Exception.Message)" }
# IDM 自带的浏览器集成（若安装器已注册则确认；没有也不影响）
$idmExt = Get-ChildItem 'C:\Program Files (x86)\Internet Download Manager' -Recurse -Filter '*.crx' -ErrorAction SilentlyContinue | Select-Object -First 1
if ($idmExt) { W "  IDM 自带扩展文件: $($idmExt.FullName)" }

# 3) 桌面 .url（纯文本 Internet Shortcut，双击用默认浏览器=Edge 打开上传页）
$URL = 'https://windows-actions.rainbowcrrsys.de5.net/upload/'
$content = "[InternetShortcut]`r`nURL=$URL`r`nIconFile=C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe`r`nIconIndex=0`r`n"
$desks = @([Environment]::GetFolderPath('Desktop'), 'C:\Users\Public\Desktop') | Where-Object { $_ } | Select-Object -Unique
foreach ($d in $desks) {
  try {
    New-Item -ItemType Directory -Force $d | Out-Null
    $f = Join-Path $d '上传到仓库.url'
    [System.IO.File]::WriteAllText($f, $content, (New-Object System.Text.UTF8Encoding($false)))
    W "  桌面快捷方式: $f -> $URL"
  } catch { W "  桌面写入失败 $d : $($_.Exception.Message)" }
}
# 记录默认浏览器，确认 .url 会落在 Edge
try {
  $uc = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts\.html\UserChoice'
  $p = (Get-ItemProperty $uc -Name ProgId -ErrorAction SilentlyContinue).ProgId
  W "  默认 html 关联: $p"
} catch {}
$edge = Get-Item 'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe' -ErrorAction SilentlyContinue
W "  Edge 存在: $([bool]$edge)"
W '===== 完成 ====='
