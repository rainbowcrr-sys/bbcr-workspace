$ErrorActionPreference = 'Continue'
# VM-side chunk resume: one git commit per 8MB chunk. Pure ASCII on purpose:
# Windows PowerShell 5.1 reads BOM-less UTF-8 as GBK and corrupts CJK comments.
$root = $env:GITHUB_WORKSPACE
if (-not $root) { $root = 'D:\a\bbcr-workspace\bbcr-workspace' }
Set-Location $root
$log = "$root\ci-logs\chunk-resume.txt"
$lock = 'C:\run\chunk-resume.lock'
New-Item -ItemType Directory -Force "$root\ci-logs" | Out-Null
function W($s) { "$(Get-Date -Format o) $s" | Tee-Object -FilePath $log -Append }

if (Test-Path $lock) {
  $lk = Get-Item $lock
  if (((Get-Date) - $lk.LastWriteTime).TotalMinutes -lt 20) { W 'another resume running, skip'; exit }
}
Set-Content $lock -Value (Get-Date -Format o) -NoNewline
$CH = 8 * 1048576
$chunksRoot = Join-Path $root 'inbox\.chunks'
try {
  $dir = @(Get-ChildItem $chunksRoot -Directory -ErrorAction SilentlyContinue |
           Where-Object { @(Get-ChildItem $_.FullName -File -Filter 'manifest.json' -ErrorAction SilentlyContinue).Count -eq 0 } |
           Sort-Object LastWriteTime -Descending)[0]
  if (-not $dir) { W 'no pending chunk dir, exit'; Remove-Item $lock -Force; exit }
  $key = $dir.Name
  W "resume key=$key dir=$($dir.FullName)"
  $name = 'Am-I-Nima-AnkerGames.zip'
  $mf = Join-Path $dir.FullName 'manifest.json'
  if (Test-Path $mf) {
    try { $j = Get-Content $mf -Raw | ConvertFrom-Json; if ($j.name) { $name = $j.name } } catch {}
  }
  $srcPath = Get-Content 'C:\run\chunk-source.txt' -ErrorAction SilentlyContinue
  if (-not $srcPath -or -not (Test-Path $srcPath)) {
    $cands = @('C:\Inbox','C:\Users','D:\a','C:\run','C:\Downloads','C:\Temp')
    foreach ($c in $cands) {
      if (-not (Test-Path $c)) { continue }
      $hit = @(Get-ChildItem $c -Recurse -File -Filter '*.zip' -ErrorAction SilentlyContinue |
               Where-Object { $_.Length -gt 100MB } | Sort-Object Length -Descending)[0]
      if ($hit) { $srcPath = $hit.FullName; break }
    }
  }
  if (-not $srcPath -or -not (Test-Path $srcPath)) { W '!! local zip not found, exit'; Remove-Item $lock -Force; exit }
  Set-Content 'C:\run\chunk-source.txt' -Value $srcPath -NoNewline
  $src = Get-Item $srcPath
  $total = [int][Math]::Ceiling($src.Length / $CH)
  W "source $($src.FullName) $($src.Length) bytes -> $total chunks"

  Remove-Item -Recurse -Force '.git\rebase-merge','.git\rebase-apply','.git\index.lock' -ErrorAction SilentlyContinue
  $null = git fetch -q origin main 2>&1
  $null = git -c user.email=bbcr-bot@users.noreply.github.com -c user.name=bbcr-bot merge -q --no-edit -X ours origin/main 2>&1

  $fs = $null
  try {
    for ($i = 1; $i -le $total; $i++) {
      $pad = '{0:D4}' -f $i
      $rel = "inbox/.chunks/$key/$pad"
      $null = git cat-file -e "HEAD:$rel" 2>$null
      if ($LASTEXITCODE -eq 0) { continue }
      $dst = Join-Path $dir.FullName $pad
      if (-not (Test-Path $dst)) {
        if (-not $fs) { $fs = [System.IO.File]::OpenRead($src.FullName) }
        $buf = New-Object byte[] $CH
        $off = ($i - 1) * $CH
        $want = [int][Math]::Min($CH, $src.Length - $off)
        $null = $fs.Seek($off, [System.IO.SeekOrigin]::Begin)
        $got = 0
        while ($got -lt $want) { $n = $fs.Read($buf, $got, $want - $got); if ($n -le 0) { break }; $got += $n }
        if ($got -ne $want) { W "!! chunk $pad read short ($got/$want), stop"; break }
        $out = [System.IO.File]::Open($dst, [System.IO.FileMode]::Create, [System.IO.FileAccess]::Write)
        $out.Write($buf, 0, $got); $out.Close()
      }
      $ok = $false
      for ($a = 0; $a -lt 8 -and -not $ok; $a++) {
        $null = git add -f -- $rel 2>&1
        $null = git -c user.email=bbcr-bot@users.noreply.github.com -c user.name=bbcr-bot commit -q -m "chunk $name $pad/$total [skip ci]" 2>&1
        $p = git push origin HEAD:main 2>&1
        if ($LASTEXITCODE -eq 0) { $ok = $true }
        else { W "$pad push failed, retry $a : $($p | Select-Object -Last 1)"; Start-Sleep -Seconds (4 + 4*$a) }
      }
      if ($ok) { W "$pad/$total committed" } else { W "!! $pad failed 8 times, stop this round"; break }
    }
  } finally { if ($fs) { $fs.Close() } }

  $inRepo = @(git ls-tree -r --name-only HEAD "inbox/.chunks/$key/" 2>$null | Where-Object { $_ -match '/\d{4}$' }).Count
  W "in repo: $inRepo/$total"
  if ($inRepo -ge $total -and -not (Test-Path $mf)) {
    $m = @{ name = $name; size = $src.Length; total = $total; chunkSize = $CH; key = $key; at = (Get-Date -Format o) }
    $json = $m | ConvertTo-Json -Compress
    [System.IO.File]::WriteAllText($mf, $json, (New-Object System.Text.UTF8Encoding($false)))
    for ($a = 0; $a -lt 6; $a++) {
      $null = git add -f -- "inbox/.chunks/$key/manifest.json" 2>&1
      $null = git -c user.email=bbcr-bot@users.noreply.github.com -c user.name=bbcr-bot commit -q -m "finish $name $total [skip ci]" 2>&1
      $null = git push origin HEAD:main 2>&1
      if ($LASTEXITCODE -eq 0) { break }
      Start-Sleep -Seconds (5 + 5*$a)
    }
    W "===== ALL $total CHUNKS IN REPO, MANIFEST WRITTEN ====="
  }
} catch { W "exception: $($_.Exception.Message)" }
Remove-Item $lock -Force -ErrorAction SilentlyContinue
