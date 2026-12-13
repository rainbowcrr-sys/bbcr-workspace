# 现成可运行 Unity 工程（上一轮换源完成）

来源：`Joalor64-Archives/BBIEAL-Decompiled`（Baldi's Basics 1.4.3 的完整 decompile，Unity **2019.2.8f1**，已移除付费 Rewired 插件）。
本仓已把该工程完整落地：**74 个 .cs、7 个场景、1107 个 .meta、1107 个素材、自带 Library 缓存基线**，
并保留 `ProjectSettings/EditorBuildSettings.asset`（Warning → MainMenu → School → GameOver → Results → Secret → TestRoom）。

- 与 AssetRipper 那份的区别：这份是社区整理好、能直接打开/Play/出画面的工程，不是 IL 反编译出来的散文件
- 不是 BBCR：没有三风格 / Null Boss / Party / Steamworks，是 1.4.3 Classic 的 decompile
- 原 AssetRipper 反编译工程完整保存在归档仓 `bbcr-decompiled`

## 桌面 VM
- Windows：`.github/workflows/windows-unity-desktop.yml`（Unity 2019.2.8f1 + noVNC + 4h 接力）
- macOS：`.github/workflows/macos-unity-desktop.yml`（屏幕共享 VNC + noVNC + 4h 接力）
- CF 引导：`.github/workflows/macos-cf-bootstrap.yml` 建 macOS 专用隧道并把 token 写进 `TUNNEL_TOKEN_MACOS`
- 每台 VM 都跑简体中文设置、快照（每 5 分钟）、看门狗、3h45m 影子接力
- `Library/` 只作为基线提交一次（`.gitignore` 仍忽略它），快照不提交 Library，避免 git 被缓存撑爆
