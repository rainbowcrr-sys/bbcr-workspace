# Windows Unity 2020 图形桌面

## 入口

- 图形桌面（推荐，WebSocket 原生支持）：
  https://windows-actions.rainbowcrrsys.de5.net/vnc.html
- 路径代理（自动给页面所有根相对链接补 `/windows-actions/` 前缀）：
  https://rainbowcrrsys.de5.net/windows-actions/vnc.html

打开后是 noVNC，连的是 GitHub-hosted Windows runner 的桌面。Unity Hub / Unity 2020.3.38f1 已装在该机器里，
工程在 `%GITHUB_WORKSPACE%`（仓库根，即 `ProjectSettings/` 所在目录）。

## 许可证

在桌面里自己打开 Unity Hub 登录 Unity ID 即可，不再走命令行/短信码自动化。
这是本方案绕开之前那串验证码问题的关键。

## 4 小时与接力

- 单个 job `timeout-minutes: 240`（4 小时；GitHub 单 job 硬上限 6 小时）。
- 每 5 分钟把 `Assets / ProjectSettings / Packages / UserSettings / ci-logs` 提交回本仓。
- 3h45m 时做一次最终提交，然后 `gh workflow run ... -f role=shadow` 拉起下一台。
- 新旧 runner 复用同一个 Tunnel Token（CF 多 connector 高可用），DNS 和域名不变，
  新机 checkout 仓库后自动恢复工程。**每台都会拉下一台**，形成无限接力。
- 要彻底停止：cancel 当前 Windows run，或把 `windows-unity-desktop.yml` 禁用。

## 必须知道的几个硬限制

1. **不是热迁移**。新机器是 checkout 仓库快照 + 重新打开工程，中途有 3–8 分钟中断；
   Unity 编辑器里没落盘的东西不会进 git。**切机前在 Unity 里 Ctrl+S 保存场景/资源**。
2. `Library/` 不进仓库（太大），新机首次打开工程会重建导入索引，第一次打开会慢。
3. GitHub 可能因维护/排队提前回收 runner，不保证满 4 小时。
4. 路径形式的 Worker 对 WebSocket Upgrade 不保证透传；**实际操作走子域直连**，
   路径形式主要用于静态页面/文件链接自动带前缀。
5. VNC 关了认证且只监听 loopback，公网入口只有 Cloudflare 隧道，别把 5900 直接暴露。
6. 所有令牌只在本地 600 权限文件和仓库 Actions Secret 里，没有进任何提交、没有回显。

## 相关文件

- `.github/workflows/cf-bootstrap.yml` — Cloudflare 引导（zone / Tunnel / DNS / 拉起桌面）
- `.github/workflows/cf-fix-worker.yml` — wrangler 部署路径代理 Worker
- `.github/workflows/windows-unity-desktop.yml` — 4 小时桌面主体
- `.github/workflows/entry-probe.yml` — 入口与 connector 连通性探测
- `cloudflare/worker.js` / `wrangler.toml` — 前缀剥离与链接改写
- `scripts/win-*.ps1` — VNC / 快照 / 接力

## 手机端两点补充

- 若看到 "Sorry, loopback connections are not enabled"：这是 TightVNC 服务端拒绝 loopback 连接，
  已通过注册表 `AllowLoopback=1` 修好，重启桌面 run 后生效。
- 手机 WebView 不支持 Fullscreen API，noVNC 1.7 点全屏按钮会报
  `Fullscreen is not supported`；已注入兜底脚本并隐藏全屏按钮。
- 精简入口（无设置面板、无全屏按钮，手机更顺手）：
  https://windows-actions.rainbowcrrsys.de5.net/vnc_lite.html?path=websockify&autoconnect=1&resize=scale

## 12:54 那次"还是 loopback 拒绝"的根因（重要更正）

上一版我说"修好了"是错的，两个原因：

1. **验证是假的**：旧自检只收到 `RFB 003.008` banner 就宣布 PASS。
   而 `Sorry, loopback connections are not enabled` 是在**下一步 Security 协商**
   （服务端返回 security-types=0 + reason 字符串）才出现的。压根没验到失败点。
2. **注册表没被读进去**：choco 装 TightVNC 时服务已用默认配置启动，
   我后来才写 `AllowLoopback=1`；TightVNC 只在进程启动时读注册表，
   所以改了等于没改。TightVNC 官方键名就是 `AllowLoopback`。

本版改为：按 5900 实际监听 PID 杀干净 → 写注册表 → 应用模式重启 →
websockify 连本机真实网卡 IP（源地址非 loopback，双保险）；
自检重写成完整 RFB 3.8 协商，必须读到 security-types > 0 才算通过。

**最终确认（公网侧完整自检）**：`security-types = [1, 16]`，含 1=None（认证已关），
`SecurityResult = 0`，全链路握手 + 认证通过。不需要密码。

手机入口（带参数防缓存）：
https://windows-actions.rainbowcrrsys.de5.net/vnc.html?autoconnect=1&resize=scale&v=2

精简页：
https://windows-actions.rainbowcrrsys.de5.net/vnc_lite.html?path=websockify&autoconnect=1&resize=scale&v=2
