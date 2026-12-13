# 现成 Unity 工程 · 图形桌面说明

## 工程来源
`Joalor64-Archives/BBIEAL-Decompiled`（Baldi's Basics 1.4.3 社区反编译工程），
**Unity 2019.2.8f1**，完整 2920 文件：74 个 .cs、1107 个 .meta、622 png、118 wav、
8 个场景、`EditorBuildSettings` 已配好 7 个场景，且**自带 Library 导入缓存**（802 文件），
打开即用，不用重建索引。

与之前那份 AssetRipper 导出工程的关键差别：社区版把付费插件 **Rewired 完全移除**
（源码里只剩 `//using Rewired;` 注释），因此不存在 `GetPlayer(0)` 返回 null、
`InputManager.cs:206/288` 每帧空引用刷屏、"missing script" 导致无画面那一串问题。
场景里 `m_Script` 未在本仓命中的 22 个 GUID 全部是 `com.unity.textmeshpro` /
`com.unity.ugui` 包内脚本，由 `Packages/manifest.json` 在打开时解析，属正常。

## 入口
https://windows-actions.rainbowcrrsys.de5.net/vnc.html?autoconnect=1&resize=scale&v=4

## VM 上工程路径
`D:\a\bbcr-workspace\bbcr-workspace`
工作流会用 2019.2.8f1 编辑器带 `-projectPath` 直接打开它。

## 持久化
每 5 分钟把 `Assets / ProjectSettings / Packages / ci-logs` 提交回 main（`[skip ci]`），
3h45m 做最终提交并自动拉起下一台影子机；新机 checkout 拿到最新快照，复用同一
隧道令牌 / DNS / 域名。每台都会再拉下一台，无限接力。
`git pull` 用 `rebase.autoStash`，避免 Unity 持续写文件挡住拉取。

## 边界
- 不是 BBCR 三风格完整版：这是 1.4.3 Classic 工程，没有 Party/Null/Demo Style、
  没有 Boss 战与 GMGSx MIDI 音色库。要 BBCR 内容得在这个工程上自己搬。
- `UserSettings/` 不进仓库；Unity 里没 Ctrl+S 的东西不进 git，**切机前保存**。
- 新旧机重叠时有 3–8 分钟中断；GitHub 可能提前回收 runner。
- 素材版权归 Basically Games，非商业自用；公开发包会撞社区分发条款。
