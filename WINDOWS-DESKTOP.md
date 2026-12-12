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

## 简体中文（每台 VM 自动执行）

`scripts/win-chinese.ps1` 在工作流里作为独立 step，**首台和每台 3h45m 接力机都跑**：
安装 zh-CN 语言包/功能（`Install-Language`，失败自动退到 `Add-WindowsCapability`）→
`Set-WinUserLanguageList / Set-Culture / Set-WinSystemLocale / Set-WinUILanguageOverride /
Set-WinHomeLocation` 全部 zh-CN → `Copy-UserInternationalSettingsToSystem` + 写
`HKU\.DEFAULT\Control Panel\International` + 系统 MUI 首选语言（覆盖欢迎屏和新用户）→
重启 explorer 刷新当前桌面。自检结果写 `ci-logs/chinese-setup.txt`。

**限制（如实说）**：部分系统内置组件/欢迎屏要重启才 100% 切中文，GitHub 托管 runner
不能重启；但桌面、资源管理器、Unity、新开的应用都是简体中文，且每台新 VM 开机都重跑一遍。
所以**不要再在系统设置里手动改语言**——Windows 会要求注销，那就是上次断连的原因。

## 自动登录与看门狗

`scripts/win-autologon.ps1`：配置 Winlogon `AutoAdminLogon=1`（含默认账户/密码）、
关锁屏。以后万一又注销，系统自动回到桌面，VNC 不会停在登录屏。
`scripts/win-watchdog.ps1`：每 30 秒检查 5900 监听和 explorer，掉了自动重启 VNC 服务。

## 文件持久化：原理 + 之前的故障

**原理**：每台 VM 跑 `scripts/win-snapshot.ps1`，每 5 分钟把
`Assets / ProjectSettings / Packages / ci-logs` 提交并 push 到本仓 main 分支（
`[skip ci]` 防触发其它工作流）；3h45m 时 `win-handoff.ps1` 做最终提交，再
`gh workflow run ... -f role=shadow` 拉起下一台。新 VM 用 `actions/checkout` 拿到
仓库最新快照，复用同一个 Tunnel Token / DNS / 域名，于是接着开发。每台都再拉下一台，
形成无限链。

**之前没跑通（必须承认）**：查过最近 30 条提交，`auto snapshot` 数量 **0**，
`ci-logs/vnc-setup.txt` 等也没回传。两个原因：
1. 快照脚本没配 `git config user.name/user.email`，`git commit` 直接报
   Author identity unknown 失败，错误还被 `2>$null` 吞了；
2. `.gitignore` 只放行 `!ci-logs/*.log`，`.txt` 诊断日志被忽略。
本版修法：快照脚本显式配置身份、写 `ci-logs/snapshot.log`、用 `git add -A -f`、
启动即刻先提交一次证明链路通、并发时 `git pull --rebase` 再 push；
`.gitignore` 改成 `!ci-logs/*`。

**边界**：`Library/`（导入缓存，太大）和 `UserSettings/`（编辑器个人偏好）按 Unity
惯例不进版本库；新 VM 首次打开工程会重建 Library，慢几分钟。
Unity 里没 Ctrl+S 的内容不进 git。**切机前保存**。新旧机重叠时可能有 3–8 分钟中断。

## 补充：为什么中文脚本拆成两段

第一次把语言包安装放在前台 step 时，step 卡住 9 分钟不结束：
`Install-Language` / `Add-WindowsCapability` 从 Windows Update 下载，且
`Start-Process explorer.exe` 会继承 GitHub Actions 的日志管道句柄，让 step 永不退出。
现拆为：
- `win-chinese.ps1`（前台，秒级）：区域 / UI / 欢迎屏 / 新用户默认全部 zh-CN，
  只杀 explorer 让 Windows 自己拉起，不启任何子进程；
- `win-language-pack.ps1`（后台）：慢慢下载 zh-CN 语言包与功能，日志
  `ci-logs/language-pack.txt` 由快照回传。
桌面因此能很快进去用，语言包在后台补齐。

## 再补：step 为什么曾整段失败

日志实证：中文设置**全部成功**（`Set-WinUserLanguageList=zh-Hans-CN`、
`Get-WinUILanguageOverride=zh-Hans-CN`、欢迎屏/新用户注册表写入完成），
但 `net user runneradmin <新密码>` 被 Windows 拒绝（System error 1322，
禁止改动管理账户），native 命令留下 `$LASTEXITCODE=1`，GitHub Actions 据此把整个
step 判失败，后面的「起 VNC」被 skipped，VM 直接没了。
修法：不再碰 runneradmin，改为新建本地管理员 `vmdesktop` 专供自动登录；
密码改用不含账户名且满足复杂性的 `Unity6-VM-2026-December!#7xQm`；
step 加 `continue-on-error: true` 且末尾 `$LASTEXITCODE=0`。

**中文生效边界（实测）**：`Get-WinUserLanguageList` 与 UI 覆盖已是 zh-Hans-CN，
但 `Get-Culture` / `Get-WinSystemLocale` 在当前已登录会话仍读 en-US——这两项
Windows 规定要**重新登录/重启**才切。所以：新账户 vmdesktop 首次登录会拿到
HKU\.DEFAULT 里写好的中文默认，当前会话里新开的应用用 UI 覆盖，
语言包由后台脚本补齐。别再手动在系统设置里改语言/注销。

## 手动 `git pull` 报 "cannot pull with rebase: You have unstaged changes"

起因：快照脚本设了 `git config pull.rebase true`，而 Unity 每时每刻都在写
`ProjectSettings/*.asset` 和 `ci-logs/*.txt`，工作区几乎永远有未暂存改动，
所以 `git pull` 必被拒。快照脚本自己的 `git pull --rebase` 也因此长期失败
（日志里每 5 分钟一条 `Please commit or stash them`），导致远程补丁拉不下来。

修法：`git -c rebase.autoStash=true pull --rebase origin main`——Git 自动把
未暂存改动 stash 起来，rebase 完再放回。快照与接力脚本均已改用它。
注意：已经跑起来的 VM 加载的是旧脚本内存副本，当前这台仍需手动执行一次上面那行；
之后 3h45m 接力出的新 VM 会自动用新版。

VM 上工程路径固定为 `D:\a\bbcr-workspace\bbcr-workspace`（两层同名目录）。
