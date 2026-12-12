$ErrorActionPreference = 'SilentlyContinue'
Start-Process python -ArgumentList '-m','websockify','6080','localhost:5900','--web','C:\novnc' -WindowStyle Hidden
