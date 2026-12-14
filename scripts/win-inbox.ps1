$ErrorActionPreference = 'Continue'
# 地盘 <-> 仓库 双向同步 + 大文件分片自动合并（不联网、不提交）
# VM 里把文件丢进 C:\Inbox，本脚本复制到仓库 inbox/；
# 接力机开机则：先把 inbox/ 反向复制回 C:\Inbox，再把 inbox/.chunks/ 里的分片合并还原大文件。
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
$drop = 'C:\Inbox'
$dest = Join-Path $root 'inbox'
$chunksRoot = Join-Path $dest '.chunks'
$mergedDir = 'C:\run\inbox-merged'
$log  = "$root\ci-logs\inbox.txt"
New-Item -ItemType Directory -Force $drop | Out-Null
New-Item -ItemType Directory -Force $dest | Out-Null
New-Item -ItemType Directory -Force $mergedDir | Out-Null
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

# 0) 先收集所有由分片合并出来的文件名，上传时跳过，避免仓库里重复存一份完整副本
$mergedNames = @{}
$manifests = @()
Get-ChildItem $chunksRoot -Directory -ErrorAction SilentlyContinue | ForEach-Object {
  $mf = Join-Path $_.FullName 'manifest.json'
  if (Test-Path $mf) {
    try {
      $m = Get-Content $mf -Raw -ErrorAction Stop | ConvertFrom-Json
      if ($m.name) { $mergedNames[$m.name] = $true; $manifests += @{ dir = $_.FullName; m = $m } }
    } catch { W "清单解析失败 $mf" }
  }
}

# 1) 上传：地盘 -> 仓库 inbox/
$up = 0
Get-ChildItem $drop -File -ErrorAction SilentlyContinue |
  Where-Object { $_.Name -notlike '*.merging' -and -not $mergedNames.ContainsKey($_.Name) } |
  ForEach-Object {
    $t = Join-Path $dest $_.Name
    if (-not (Same $_.FullName $t)) {
      Copy-Item $_.FullName $t -Force
      $up++
      W "上传 $($_.Name) ($([Math]::Round($_.Length/1MB,2)) MB)"
      if ($_.Length -gt 95MB) { W "  !! 单文件超过 95MB，建议用上传页走分片" }
    }
  }

# 2) 下载：仓库 inbox/ -> 地盘（接力机首次拿到历史小文件）
$down = 0
Get-ChildItem $dest -File -ErrorAction SilentlyContinue |
  Where-Object { $_.Name -ne 'README.md' -and $_.Name -ne '.gitkeep' -and $_.Name -notlike '*.merging' } |
  ForEach-Object {
    $t = Join-Path $drop $_.Name
    if (-not (Same $_.FullName $t)) {
      Copy-Item $_.FullName $t -Force
      $down++
      W "下载到地盘 $($_.Name)"
    }
  }

# 3) 合并分片 -> 地盘原文件（8MB 一片，流式写，不全量进内存）
$mg = 0
foreach ($e in $manifests) {
  $m = $e.m; $dir = $e.dir
  $key = $m.key; if (-not $key) { $key = (Split-Path $dir -Leaf) }
  $stamp = Join-Path $mergedDir ($key + '.done')
  $target = Join-Path $drop $m.name
  if ((Test-Path $stamp) -and (Test-Path $target) -and ((Get-Item $target).Length -eq $m.size)) { continue }
  $parts = @(); $ok = $true
  for ($i = 0; $i -lt $m.total; $i++) {
    $p = Join-Path $dir ('{0:D4}' -f ($i + 1))
    if (-not (Test-Path $p)) { $ok = $false; break }
    $parts += $p
  }
  if (-not $ok) { W "分片不全，$($m.name) 暂不合并"; continue }
  $tmp = $target + '.merging'
  try {
    $fs = [System.IO.File]::Open($tmp, [System.IO.FileMode]::Create, [System.IO.FileAccess]::Write, [System.IO.FileShare]::None)
    foreach ($p in $parts) {
      $b = [System.IO.File]::ReadAllBytes($p)
      $fs.Write($b, 0, $b.Length)
    }
    $fs.Close()
    if ((Get-Item $tmp).Length -ne $m.size) { W "合并大小不符 $($m.name)"; Remove-Item $tmp -Force; continue }
    Move-Item $tmp $target -Force
    Set-Content $stamp -Value (Get-Date -Format o) -NoNewline
    $mg++
    W "合并完成 $($m.name) ($([Math]::Round($m.size/1MB,2)) MB / $($m.total) 片)"
  } catch {
    W "合并异常 $($m.name): $($_.Exception.Message)"
    try { $fs.Close() } catch {}
    Remove-Item $tmp -Force -ErrorAction SilentlyContinue
  }
}
W "同步完成 up=$up down=$down merged=$mg 地盘=$drop 仓库=$dest"
