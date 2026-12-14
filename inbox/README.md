# 地盘 / inbox

在 VM 里把文件放进 **`C:\Inbox`**（桌面有「地盘」快捷方式），最多 5 分钟自动进本仓库 `inbox/`。

接力新 VM 开机 checkout 后会反向同步回 `C:\Inbox`，所以换机后文件还在原位置。

- 单文件请小于 **95 MB**（GitHub 硬限 100 MB）；更大的文件先说一声，换别的路子
- 文件名建议别带空格和特殊符号
- 手动立刻上传：VM 里 PowerShell 跑 `& .\scripts\win-inbox.ps1; git add -f inbox; git commit -m inbox; git push`
