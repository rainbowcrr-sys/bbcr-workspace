$ErrorActionPreference = 'Continue'
# 每台 VM（含接力机）开机执行：立即生效的全系统简体中文区域/UI 设置。
# 本脚本只做秒级操作，不启任何子进程（否则会继承 CI 日志句柄，导致 step 永远不结束）。
# 语言包下载交给 scripts/win-language-pack.ps1 在后台跑。
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\chinese-setup.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }

W "===== 用户级区域 / UI 覆盖 ====="
try { Set-WinUserLanguageList -LanguageList zh-CN -Force; W "  Set-WinUserLanguageList zh-CN OK" } catch { W "  语言列表失败: $_" }
try { Set-Culture zh-CN; W "  Set-Culture zh-CN OK" } catch { W "  Culture 失败: $_" }
try { Set-WinSystemLocale zh-CN; W "  Set-WinSystemLocale zh-CN OK" } catch { W "  SystemLocale 失败: $_" }
try { Set-WinUILanguageOverride -Language zh-CN; W "  UI 语言覆盖 zh-CN OK" } catch { W "  UIOverride 失败: $_" }
try { Set-WinHomeLocation -GeoId 45; W "  地理位置 中国 OK" } catch { W "  HomeLocation 失败: $_" }

W "===== 系统默认账户 / 欢迎屏 / 新用户 ====="
try {
  Copy-UserInternationalSettingsToSystem -Force -ErrorAction Stop
  W "  Copy-UserInternationalSettingsToSystem OK"
} catch {
  W "  改用 reg copy 把 HKCU 国际设置整键复制到 .DEFAULT"
  reg copy "HKCU\Control Panel\International" "HKU\.DEFAULT\Control Panel\International" /s /f 2>&1 | ForEach-Object { W "  reg copy: $_" }
}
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
try {
  $mui = 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\MUI\Settings'
  New-Item -Path $mui -Force | Out-Null
  New-ItemProperty -Path $mui -Name 'PreferredUILanguages' -Value @('zh-CN') -PropertyType MultiString -Force | Out-Null
  W "  系统 MUI PreferredUILanguages=zh-CN"
} catch { W "  MUI 写入失败（多为权限）: $_" }

W "===== 刷新桌面会话 ====="
# 只杀 explorer，Windows shell 会自动把它拉起来（中文 UI 生效）；
# 不手动 Start-Process，避免子进程继承 CI 日志管道导致 step 挂住。
Get-Process explorer -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 3
W "  explorer 已重启（由 Windows 自动拉起）"

W "===== 自检 ====="
try { W ("  Get-WinUserLanguageList = " + ((Get-WinUserLanguageList).LanguageTag -join ',')) } catch {}
try { W ("  Get-Culture = " + (Get-Culture).Name) } catch {}
try { W ("  Get-WinSystemLocale = " + (Get-WinSystemLocale).Name) } catch {}
try { W ("  Get-WinUILanguageOverride = " + (Get-WinUILanguageOverride)) } catch {}
W "===== 区域设置完成；语言包由后台脚本继续安装 ====="
