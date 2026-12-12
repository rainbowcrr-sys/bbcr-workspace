$ErrorActionPreference = 'SilentlyContinue'
Set-Location $env:GITHUB_WORKSPACE
while ($true) {
  Start-Sleep -Seconds 300
  git add Assets ProjectSettings Packages UserSettings ci-logs 2>$null
  git commit -m "auto snapshot $(Get-Date -Format o) [skip ci]" 2>$null
  git push 2>$null
}
