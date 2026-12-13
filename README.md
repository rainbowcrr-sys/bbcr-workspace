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
