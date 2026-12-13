$ErrorActionPreference = 'SilentlyContinue'
# 后台安装 zh-CN 语言包/功能（下载可能十几分钟），不阻塞桌面可用。
# 在「起 VNC」step 里以隐藏 pwsh 启动；日志由 snapshot 回传仓库。
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\language-pack.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Out-File $log -Append }

W "===== 后台安装简体中文语言包 ====="
try {
  $cmd = Get-Command Install-Language -ErrorAction SilentlyContinue
  if ($cmd) {
    W "尝试 Install-Language zh-CN"
    Install-Language -Language zh-CN -CopyToSettings 2>&1 | ForEach-Object { W ("  " + $_) }
    W "Install-Language 返回"
  } else {
    W "无 Install-Language cmdlet，转 Add-WindowsCapability"
  }
} catch { W "Install-Language 异常: $_" }

$caps = @(
  'Language.Basic~~~zh-CN~0.0.1.0',
  'Language.OCR~~~zh-CN~0.0.1.0',
  'Language.Handwriting~~~zh-CN~0.0.1.0',
  'Language.TextToSpeech~~~zh-CN~0.0.1.0',
  'Language.Speech~~~zh-CN~0.0.1.0'
)
foreach ($c in $caps) {
  try {
    W "安装 $c"
    Add-WindowsCapability -Online -Name $c 2>&1 | ForEach-Object { W ("  " + $_) }
    W "$c 完成"
  } catch { W "$c 失败: $_" }
}
try {
  $ok = @(Get-WindowsCapability -Online -Name 'Language*zh-CN*' -ErrorAction SilentlyContinue |
           Where-Object State -eq 'Installed')
  W ("已装 zh-CN 能力 = " + ($ok.Name -join ','))
} catch {}
W "===== 后台语言包安装结束 ====="
