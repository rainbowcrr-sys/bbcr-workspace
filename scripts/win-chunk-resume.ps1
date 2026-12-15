$ErrorActionPreference = 'Continue'
# VM 端分片补传兜底：浏览器页面关了 / 503 卡住时，直接从本地 zip 按断点补片到仓库。
# 用 git 提交（不走 API），不受 CF/GitHub 503 影响；写出的二进制分片与上传页格式完全一致。
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
Set-Location $root
$log = "$root\ci-logs\chunk-resume.txt"
$lock = 'C:\run\chunk-resume.lock'
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }

if (Test-Path $lock) {
  $lk = Get-Item $lock
  if (((Get-Date) - $lk.LastWriteTime).TotalMinutes -lt 20) { W '已有补传进程，跳过'; exit }
}
Set-Content $lock -Value (Get-Date -Format o) -NoNewline
$CH = 8 * 1048576
$chunksRoot = Join-Path $root 'inbox\.chunks'

try {
  # 1) 找到仓库里那个未完成的分片目录
  $dir = @(Get-ChildItem $chunksRoot -Directory -ErrorAction SilentlyContinue |
           Where-Object { @(Get-ChildItem $_.FullName -File -Filter 'manifest.json' -ErrorAction SilentlyContinue).Count -eq 0 } |
           Sort-Object LastWriteTime -Descending)[0]
  if (-not $dir) { W '没有待补的分片目录，退出'; Remove-Item $lock -Force; exit }
  $key = $dir.Name
  W "补传目标 key=$key dir=$($dir.FullName)"

  # 2) 从 manifest 或目录推断原文件名（上传页命名规则：clean 后同名）
  $name = 'Am-I-Nima-AnkerGames.zip'
  $mf = Join-Path $dir.FullName 'manifest.json'
  if (Test-Path $mf) {
    try { $j = Get-Content $mf -Raw | ConvertFrom-Json; if ($j.name) { $name = $j.name } } catch {}
  }

  # 3) 找本地源文件
  $srcPath = Get-Content 'C:\run\chunk-source.txt' -ErrorAction SilentlyContinue
  if (-not $srcPath -or -not (Test-Path $srcPath)) {
    $cands = @('C:\Inbox','C:\Users','D:\a','C:\run','C:\Downloads','C:\Temp')
    foreach ($c in $cands) {
      if (-not (Test-Path $c)) { continue }
      $hit = @(Get-ChildItem $c -Recurse -File -Filter $name -ErrorAction SilentlyContinue |
               Where-Object { $_.Length -gt 100MB } | Sort-Object Length -Descending)[0]
      if ($hit) { $srcPath = $hit.FullName; break }
    }
  }
  if (-not $srcPath -or -not (Test-Path $srcPath)) { W "!! 本地找不到 $name（可能不在 VM 上），退出"; Remove-Item $lock -Force; exit }
  Set-Content 'C:\run\chunk-source.txt' -Value $srcPath -NoNewline
  $src = Get-Item $srcPath
  $total = [int][Math]::Ceiling($src.Length / $CH)
  W "源文件 $($src.FullName) $($src.Length) 字节 -> $total 片"

  # 4) 逐片补：先 pull 拿最新，存在就跳过，不存在就用原始字节写入并 git push
  $fs = [System.IO.File]::OpenRead($src.FullName)
  $buf = New-Object byte[] $CH
  try {
    for ($i = 1; $i -le $total; $i++) {
      $pad = '{0:D4}' -f $i
      $dst = Join-Path $dir.FullName $pad
      if (Test-Path $dst) { continue }
      Remove-Item -Recurse -Force '.git\rebase-merge','.git\rebase-apply','.git\index.lock' -ErrorAction SilentlyContinue
      $null = git fetch -q origin main 2>&1
      $null = git -c user.email=bbcr-bot@users.noreply.github.com -c user.name=bbcr-bot merge -q --no-edit -X ours origin/main 2>&1
      if (Test-Path $dst) { continue }   # 浏览器刚写上了
      $off = ($i - 1) * $CH
      $want = [int][Math]::Min($CH, $src.Length - $off)
      $null = $fs.Seek($off, [System.IO.SeekOrigin]::Begin)
      $got = 0
      while ($got -lt $want) {
        $n = $fs.Read($buf, $got, $want - $got)
        if ($n -le 0) { break }
        $got += $n
      }
      if ($got -ne $want) { W "!! 第 $i 片读取不足 ($got/$want)，稍后重试"; break }
      $out = [System.IO.File]::Open($dst, [System.IO.FileMode]::Create, [System.IO.FileAccess]::Write)
      $out.Write($buf, 0, $got); $out.Close()
      $rel = "inbox/.chunks/$key/$pad"
      $ok = $false
      for ($a = 0; $a -lt 8 -and -not $ok; $a++) {
        $null = git add -f -- $rel 2>&1
        $null = git -c user.email=bbcr-bot@users.noreply.github.com -c user.name=bbcr-bot commit -m "chunk $name $pad/$total [skip ci]" 2>&1
        $p = git push origin HEAD:main 2>&1
        if ($LASTEXITCODE -eq 0) { $ok = $true }
        else { W "第 $i 片 push 失败，重试 $a : $($p | Select-Object -Last 1)"; Start-Sleep -Seconds (5 + 5*$a) }
      }
      if ($ok) { W "补传 $pad/$total 已提交" } else { W "!! 第 $i 片连续失败，本轮停止"; break }
    }
  } finally { $fs.Close() }

  # 5) 全部齐了写 manifest（与上传页 finish 完全同格式）
  $nums = @(Get-ChildItem $dir.FullName -File -ErrorAction SilentlyContinue |
            Where-Object { $_.Name -match '^\d{4}$' }).Count
  if ($nums -ge $total -and -not (Test-Path $mf)) {
    $m = @{ name = $name; size = $src.Length; total = $total; chunkSize = $CH; key = $key; at = (Get-Date -Format o) }
    $json = $m | ConvertTo-Json -Compress
    [System.IO.File]::WriteAllText($mf, $json, (New-Object System.Text.UTF8Encoding($false)))
    for ($a = 0; $a -lt 6; $a++) {
      $null = git add -f -- "inbox/.chunks/$key/manifest.json" 2>&1
      $null = git -c user.email=bbcr-bot@users.noreply.github.com -c user.name=bbcr-bot commit -m "finish $name $total 片 [skip ci]" 2>&1
      $null = git push origin HEAD:main 2>&1
      if ($LASTEXITCODE -eq 0) { break }
      Start-Sleep -Seconds (5 + 5*$a)
    }
    W "===== 全部 $total 片齐，manifest 已写：$name 可接力合并 ====="
  } else { W "本轮结束，当前 $nums/$total 片，下轮继续" }
} catch { W "异常: $($_.Exception.Message)" }
Remove-Item $lock -Force -ErrorAction SilentlyContinue
