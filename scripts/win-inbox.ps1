$ErrorActionPreference = 'Continue'
# 地盘 <-> 仓库 双向同步（不联网、不提交，供 snapshot / 开机 step 调用）
# VM 里把文件丢进 C:\Inbox，本脚本复制到仓库 inbox/；接力机开机则反向复制回 C:\Inbox。
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
$drop = 'C:\Inbox'
$dest = Join-Path $root 'inbox'
$log  = "$root\ci-logs\inbox.txt"
New-Item -ItemType Directory -Force $drop | Out-Null
New-Item -ItemType Directory -Force $dest | Out-Null
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }

# 桌面快捷方式「地盘」（失败不影响同步）
try {
  $desk = [Environment]::GetFolderPath('Desktop')
  $lnk = Join-Path $desk '地盘.lnk'
  if (-not (Test-Path $lnk)) {
    $w = New-Object -ComObject WScript.Shell
    $s = $w.CreateShortcut($lnk)
    $s.TargetPath = $drop
    $s.Description = '放文件到这里，会自动进仓库'
    $s.Save()
  }
} catch {}

function Same($a, $b) {
  if (-not (Test-Path $b)) { return $false }
  $x = Get-Item $a; $y = Get-Item $b
  return ($x.Length -eq $y.Length -and $x.LastWriteTimeUtc -le $y.LastWriteTimeUtc)
}

# 1) 上传：地盘 -> 仓库 inbox/
$up = 0
Get-ChildItem $drop -File -ErrorAction SilentlyContinue | ForEach-Object {
  $t = Join-Path $dest $_.Name
  if (-not (Same $_.FullName $t)) {
    Copy-Item $_.FullName $t -Force
    $up++
    W "上传 $($_.Name) ($([Math]::Round($_.Length/1MB,2)) MB)"
    if ($_.Length -gt 95MB) { W "  !! 超过 GitHub 单文件 95MB 实际可用上限，push 可能被拒" }
  }
}
# 2) 下载：仓库 inbox/ -> 地盘（接力机首次拿到历史文件）
$down = 0
Get-ChildItem $dest -File -ErrorAction SilentlyContinue | Where-Object { $_.Name -ne 'README.md' -and $_.Name -ne '.gitkeep' } | ForEach-Object {
  $t = Join-Path $drop $_.Name
  if (-not (Same $_.FullName $t)) {
    Copy-Item $_.FullName $t -Force
    $down++
    W "下载到地盘 $($_.Name)"
  }
}
W "同步完成 up=$up down=$down 地盘=$drop 仓库=$dest"
