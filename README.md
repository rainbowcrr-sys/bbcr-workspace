# Windows 图形桌面（自动接力 + 数据持久化）

本仓库只保存桌面基础设施，不含任何工程/游戏内容，也不预装 Unity。

- 入口：`https://windows-actions.rainbowcrrsys.de5.net/vnc.html`
- 每台 VM 开机：装 VNC/noVNC/cloudflared/nssm → 简体中文+自动登录 → 还原已保存的登录/许可/偏好 → 起服务与隧道
- 系统服务：`bbcr-novnc` / `bbcr-cloudflared` / `bbcr-guard` / `bbcr-snapshot` / `bbcr-handoff`，全部 Automatic + 崩溃自重启
- 锁屏可用：安全桌面、屏保、睡眠全禁，VNC 以 SYSTEM 服务抓屏
- 每分钟：`BBCR-Guard` 计划任务巡检，服务被关/端口掉了/策略被刷掉都自动拉回；脚本热更新也在这里
- 每 5 分钟：把 Unity 相关登录/许可/偏好加密打包进 `unity-state/`，连同诊断日志推回仓库
- 3h45：最后一次提交并自动拉起影子机；新机 checkout 最新 main 后开机自动还原，域名不变

密钥由各机共有的 PAT 派生，公开仓库里只有密文。

## 地盘（放文件 → 自动进仓库 → 接力机自动拉下来）

VM 里把文件放进 `C:\Inbox`（桌面「地盘」快捷方式），5 分钟内自动提交到 `inbox/`；
新 VM 开机 `checkout` 后反向同步回 `C:\Inbox`，换机后位置不变。

不限大小的上传：https://windows-actions.rainbowcrrsys.de5.net/upload/ —— 前端把文件切成 8 MB 分片，
逐片提交到 `inbox/.chunks/<key>/`，完成后写 `manifest.json`；接力机开机 `win-inbox.ps1` 按清单流式合并回
`C:\Inbox` 原文件名。仓库里只存分片，不再重复存完整副本。

## 画面 + 操作 + 声音（一个网址）

`https://windows-actions.rainbowcrrsys.de5.net/av.html`

单页内嵌 noVNC（画面与鼠标键盘操作），点顶部「开启声音」后通过
`wss://windows-actions.rainbowcrrsys.de5.net/audio` 接收 VM 系统声音，
由浏览器 Web Audio 直接播放 PCM（48kHz/16bit/立体声），无转码、积压自动跳帧。
VM 侧：Scream 虚拟声卡 UDP 组播 → `bbcr-audio` 服务（WebSocket 6081）→ 隧道 `/audio` 路径。
`/audio` 由 Cloudflare Tunnel ingress 的 path 规则单独转发，与 6080 的 noVNC 互不干扰。
浏览器自动播放策略要求点一下按钮，之后断线自动重连。
