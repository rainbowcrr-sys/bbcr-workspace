$ErrorActionPreference = 'Continue'
# 把 noVNC / cloudflared / 守护 / 快照 / 接力 全部注册成 Windows 系统服务。
# 每台 VM（含 3h45m 接力出的新机）都会跑这个脚本，所以换机=自动重建服务。
$root = $env:GITHUB_WORKSPACE
$log  = "$root\ci-logs\services.txt"
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
New-Item -ItemType Directory -Force C:\run | Out-Null
# 计划任务进程不继承 workflow env，落一份密钥材料给它（只管理员可读）
if ($env:GH_TOKEN) {
  Set-Content 'C:\run\unity-state-key.txt' -Value $env:GH_TOKEN -NoNewline
  icacls 'C:\run\unity-state-key.txt' /inheritance:r /grant:r '*S-1-5-32-544:(F)' 2>&1 | Out-Null
  W "Unity 状态密钥材料已落盘（受限 ACL）"
}
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }

# 服务需要这些环境变量（runner 的 env 不会自动继承给 SCM 启动的进程）
$envMap = @{
  GITHUB_WORKSPACE = $root
  GH_TOKEN         = $env:GH_TOKEN
  TUNNEL_TOKEN     = $env:TUNNEL_TOKEN
  ROLE             = $env:ROLE
  UNITY_STATE_KEY  = $env:UNITY_STATE_KEY
  TUNNEL_MODE      = $env:TUNNEL_MODE
}
$envExtra = @($envMap.Keys | ForEach-Object { "$_=$($envMap[$_])" })

$nssm = (Get-Command nssm.exe -ErrorAction SilentlyContinue).Source
if (-not $nssm) { $nssm = 'C:\ProgramData\chocolatey\bin\nssm.exe' }
if (-not (Test-Path $nssm)) { W "!! 找不到 nssm，服务注册中止"; exit 1 }
W "nssm=$nssm"

$python = (Get-Command python.exe -ErrorAction SilentlyContinue).Source
if (-not $python) { $python = 'C:\Python313\python.exe' }
$cf = (Get-Command cloudflared.exe -ErrorAction SilentlyContinue).Source
if (-not $cf) { $cf = 'C:\ProgramData\chocolatey\bin\cloudflared.exe' }
$pwsh = (Get-Command pwsh.exe -ErrorAction SilentlyContinue).Source
if (-not $pwsh) { $pwsh = 'C:\Program Files\PowerShell\7\pwsh.exe' }
$target = (Get-Content 'C:\run\vnc-target.txt' -Raw -ErrorAction SilentlyContinue)
if (-not $target) { $target = '127.0.0.1:5900' }
$target = $target.Trim()

# 名称 | 可执行 | 参数 | 是否设 token 环境变量
$defs = @(
  @{ n='bbcr-novnc';      exe=$python; args=@('-m','websockify','6080',$target,'--web','C:\novnc') },
  @{ n='bbcr-cloudflared';exe=$cf;     args=@('tunnel','run','--token',$env:TUNNEL_TOKEN) },
  @{ n='bbcr-guard';      exe=$pwsh;   args=@('-NoProfile','-ExecutionPolicy','Bypass','-File',"$root\scripts\win-service-guard.ps1") },
  @{ n='bbcr-snapshot';   exe=$pwsh;   args=@('-NoProfile','-ExecutionPolicy','Bypass','-File',"$root\scripts\win-snapshot.ps1") },
  @{ n='bbcr-handoff';    exe=$pwsh;   args=@('-NoProfile','-ExecutionPolicy','Bypass','-File',"$root\scripts\win-handoff.ps1") },
  @{ n='bbcr-audio';      exe=$python; args=@("$root\scripts\audio_bridge.py") }
)

foreach ($d in $defs) {
  $n = $d.n
  # 先移除旧实例，保证换机/重跑是干净的（不打印含 token 的参数）
  & $nssm stop $n confirm 2>&1 | Out-Null
  & $nssm remove $n confirm 2>&1 | Out-Null
  & $nssm install $n $d.exe 2>&1 | Out-Null
  & $nssm set $n AppParameters ($d.args -join ' ') 2>&1 | Out-Null
  & $nssm set $n AppDirectory $root 2>&1 | Out-Null
  & $nssm set $n DisplayName "BBCR $n" 2>&1 | Out-Null
  & $nssm set $n Start SERVICE_AUTO_START 2>&1 | Out-Null
  # NSSM 的 AppEnvironmentExtra 要多个 KEY=VALUE 实参，不能用空格拼成一个字符串
  & $nssm set $n AppEnvironmentExtra @envExtra 2>&1 | Out-Null
  # 进程被关/崩溃：SCM 层 5 秒后自动重启（守护服务另有一层每分钟兜底）
  & $nssm set $n AppExit Default Restart 2>&1 | Out-Null
  & $nssm set $n AppRestartDelay 5000 2>&1 | Out-Null
  & $nssm set $n AppStdout "$root\ci-logs\$n.out.log" 2>&1 | Out-Null
  & $nssm set $n AppStderr "$root\ci-logs\$n.err.log" 2>&1 | Out-Null
  & $nssm set $n AppRotateFiles 1 2>&1 | Out-Null
  & $nssm set $n AppRotateBytes 1048576 2>&1 | Out-Null
  sc.exe failure $n reset= 0 actions= restart/5000 2>&1 | Out-Null
  W "已注册服务 $n (Automatic, 崩溃自重启)"
}

# 影子机预热期不抢同一条隧道：标记文件存在时守护才拉起 cloudflared
if ($env:ROLE -eq 'shadow') {
  Remove-Item 'C:\run\cloudflared-enabled.txt' -Force -ErrorAction SilentlyContinue
  & $nssm set bbcr-cloudflared Start SERVICE_DEMAND_START 2>&1 | Out-Null
  W "shadow: cloudflared 设手动，600s 后由前台 step 启用"
} else {
  Set-Content 'C:\run\cloudflared-enabled.txt' -Value '1' -NoNewline
}

foreach ($d in $defs) {
  if ($d.n -eq 'bbcr-cloudflared' -and $env:ROLE -eq 'shadow') { continue }
  # sc.exe start 是异步的；nssm start 会等服务完全就绪，个别服务会卡住整个 step
  sc.exe start $d.n 2>&1 | Out-Null
}
# 每分钟独立触发的守护计划任务（SYSTEM / 最高权限 / 跑完即退，不会卡死累积）
$tick = "$root\scripts\win-guard-tick.ps1"
$tr = 'pwsh.exe -NoProfile -ExecutionPolicy Bypass -File "' + $tick + '"'
schtasks /Create /TN 'BBCR-Guard' /TR $tr /SC MINUTE /MO 1 /RU SYSTEM /RL HIGHEST /F 2>&1 |
  ForEach-Object { W "  schtasks: $_" }
if ($env:ROLE -ne 'shadow') { & "$root\scripts\win-guard-tick.ps1" }

Start-Sleep -Seconds 5
W "===== 服务状态（sc query，不等待）====="
foreach ($d in $defs) {
  $q = (sc.exe query $d.n 2>&1 | Select-String 'STATE').ToString().Trim()
  W ("  {0,-20} {1}" -f $d.n,$q)
}
W "===== 完成 ====="
