$ErrorActionPreference = 'Continue'
# 每台 VM（含 3h45m 自动拉起的接力机）开机第一件事执行本脚本。
# 目标：系统 / 用户 / 欢迎屏 / 新用户默认全部简体中文。
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\chinese-setup.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) {
  $line = "$(Get-Date -Format o) $s"
  $line | Tee-Object -FilePath $log -Append
}

W "===== 1) 安装简体中文语言包 / 功能 ====="
$installed = $false
try {
  $j = Start-Job -ScriptBlock { Install-Language -Language zh-CN -CopyToSettings -ErrorAction SilentlyContinue }
  if (Wait-Job $j -Timeout 420) {
    Receive-Job $j 2>&1 | ForEach-Object { W "  Install-Language: $_" }
    W "  Install-Language 已返回"
    $installed = $true
  } else {
    Stop-Job $j; W "  Install-Language 超时，转 capabilities"
  }
} catch { W "  Install-Language 不可用: $_" }

if (-not $installed) {
  $caps = @(
    'Language.Basic~~~zh-CN~0.0.1.0',
    'Language.OCR~~~zh-CN~0.0.1.0',
    'Language.Handwriting~~~zh-CN~0.0.1.0',
    'Language.TextToSpeech~~~zh-CN~0.0.1.0',
    'Language.Speech~~~zh-CN~0.0.1.0'
  )
  foreach ($c in $caps) {
    try {
      Add-WindowsCapability -Online -Name $c -ErrorAction Stop | Out-Null
      W "  capability OK: $c"
    } catch { W "  capability 跳过 $c : $($_.Exception.Message.Substring(0,[Math]::Min(120,$_.Exception.Message.Length)))" }
  }
}

W "===== 2) 用户级区域 / UI 覆盖 ====="
try { Set-WinUserLanguageList -LanguageList zh-CN -Force; W "  Set-WinUserLanguageList zh-CN OK" } catch { W "  语言列表失败: $_" }
try { Set-Culture zh-CN; W "  Set-Culture zh-CN OK" } catch { W "  Culture 失败: $_" }
try { Set-WinSystemLocale zh-CN; W "  Set-WinSystemLocale zh-CN OK（系统区域，登记表已写）" } catch { W "  SystemLocale 失败: $_" }
try { Set-WinUILanguageOverride -Language zh-CN; W "  UI 语言覆盖 zh-CN OK" } catch { W "  UIOverride 失败: $_" }
try { Set-WinHomeLocation -GeoId 45; W "  地理位置 中国 OK" } catch { W "  HomeLocation 失败: $_" }

W "===== 3) 系统默认账户 / 欢迎屏 / 新用户 ====="
try {
  Copy-UserInternationalSettingsToSystem -Force -ErrorAction Stop
  W "  Copy-UserInternationalSettingsToSystem OK"
} catch {
  W "  改用 reg copy 把 HKCU 国际设置整键复制到 .DEFAULT"
  reg copy "HKCU\Control Panel\International" "HKU\.DEFAULT\Control Panel\International" /s /f 2>&1 | ForEach-Object { W "  reg copy: $_" }
}
# HKU\.DEFAULT 显式写关键值（覆盖欢迎屏与新建账户）
try {
  New-PSDrive -Name HKU -PSProvider Registry -Root HKEY_USERS -ErrorAction SilentlyContinue | Out-Null
  $d = 'HKU:\.DEFAULT\Control Panel\International'
  New-Item -Path $d -Force | Out-Null
  $vals = @{
    LocaleName='zh-CN'; Locale='00000804'; sLanguage='CHS'; sCountry='中国';
    sShortDate='yyyy/M/d'; sLongDate='yyyy年M月d日'; sDate='/'; sTime=':';
    sShortTime='H:mm'; sTimeFormat='H:mm:ss'; s1159='上午'; s2359='下午';
    iFirstDayOfWeek='6'; iTime='0'; iTLZero='1'; iDate='2'; iMeasure='0';
    sDecimal='.'; sThousand=','; sList=';'; sCurrency='¥'; iCurrency='0'; iDigits='2'
  }
  foreach ($k in $vals.Keys) {
    New-ItemProperty -Path $d -Name $k -Value $vals[$k] -PropertyType String -Force | Out-Null
  }
  W "  HKU\.DEFAULT International 已写入 zh-CN"
} catch { W "  HKU 写入失败: $_" }
# 系统级 MUI 首选 UI 语言
try {
  $mui = 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\MUI\Settings'
  New-Item -Path $mui -Force | Out-Null
  New-ItemProperty -Path $mui -Name 'PreferredUILanguages' -Value @('zh-CN') -PropertyType MultiString -Force | Out-Null
  W "  系统 MUI PreferredUILanguages=zh-CN"
} catch { W "  MUI 写入失败（多为权限）: $_" }

W "===== 4) 刷新当前桌面会话 ====="
Get-Process explorer -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 3
Start-Process explorer.exe -ErrorAction SilentlyContinue
W "  explorer 已重启（UI 语言刷新）"

W "===== 5) 自检 ====="
try { W ("  Get-WinUserLanguageList = " + ((Get-WinUserLanguageList).LanguageTag -join ',')) } catch {}
try { W ("  Get-Culture = " + (Get-Culture).Name) } catch {}
try { W ("  Get-WinSystemLocale = " + (Get-WinSystemLocale).Name) } catch {}
try { W ("  Get-WinUILanguageOverride = " + (Get-WinUILanguageOverride)) } catch {}
try {
  $caps = @(Get-WindowsCapability -Online -Name 'Language*zh-CN*' -ErrorAction SilentlyContinue | Where-Object State -eq 'Installed')
  W ("  已装 zh-CN 能力 = " + ($caps.Name -join ','))
} catch {}
W "===== 中文设置完成 ====="
