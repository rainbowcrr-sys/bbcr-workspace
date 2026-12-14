# 地盘 / inbox

在 VM 里把文件放进 **`C:\Inbox`**（桌面有「地盘」快捷方式），最多 5 分钟自动进本仓库 `inbox/`。

接力新 VM 开机 checkout 后会反向同步回 `C:\Inbox`，所以换机后文件还在原位置。

- 不限大小：走 https://windows-actions.rainbowcrrsys.de5.net/upload/ 自动分片，接力机开机自动合并回地盘
- 直接丢进地盘的单文件建议 < 95 MB（GitHub 单文件硬限 100 MB）
- 文件名建议别带空格和特殊符号
- 手动立刻上传：VM 里 PowerShell 跑 `& .\scripts\win-inbox.ps1; git add -f inbox; git commit -m inbox; git push`
