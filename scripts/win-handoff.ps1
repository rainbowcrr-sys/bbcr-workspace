$ErrorActionPreference = 'SilentlyContinue'
Start-Sleep -Seconds 13500
Set-Location $env:GITHUB_WORKSPACE
git add Assets ProjectSettings Packages UserSettings 2>$null
git commit -m 'final handoff snapshot [skip ci]'
git push
gh workflow run windows-unity-desktop.yml --repo rainbowcrr-sys/bbcr-workspace -f role=shadow
