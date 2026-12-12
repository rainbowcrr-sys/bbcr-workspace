# BBCR 自反编译 Unity 工程

从官方 `BaldisBasicsCR_1.1a_Windows.zip`（itch.io，141.8 MB）拿本体，用 AssetRipper 2.0.0 headless 导出的完整工程。**不是复刻，不是素材包，是 BBCR 本体反编译。**

## 版本

`ProjectSettings/ProjectVersion.txt` → **Unity 2020.3.38f1**。仓库名沿用之前约定的 `bbcr-unity6-project`，工程本身不是 Unity 6。

Unity Hub → Add → 选仓库根目录 → 用 2020.3.38f1（或 2020.3 LTS 接近的小版本）打开。首次导入会重建 Library，等它跑完。

## 目录

| 路径 | 内容 |
|---|---|
| `Assets/Scripts/Assembly-CSharp/` | 646 个反编译 `.cs`，BBCR 全部玩法逻辑 |
| `Assets/Scenes/` | 5 个场景：MainMenu / Logo / Game / Warnings / ClassicLauncher |
| `Assets/GameObject/`、`Assets/Resources/` | 386 个 prefab |
| `Assets/AudioClip/` | 435 个 wav（原版音色） |
| `Assets/Texture2D/`、`Assets/Sprite/` | 622 png / 1234 Texture2D |
| `Assets/Mesh/`、`Assets/Material/`、`Assets/Shader/` | 90 mesh / 256 mat / 47 shader |
| `Assets/Plugins/` | 23 个第三方 dll（Rewired、NavMeshComponents、AlmostEngine、Steamworks 等） |
| `AuxiliaryFiles/GameAssemblies/` | 113 个全量程序集，仅作参考，不参与编译 |
| `Assets/Resources/soundfontsdb/gmgsx_unmodified/` | **GMGSx 音色库波形**，`000079.wav` 这类就是 cuica（布谷鸟叫）采样，Boss 战 MIDI 在游戏里就是靠它发声 |

## 为什么这份能用

之前手动反编译工程"这缺失那缺失"，断的是 GUID 链。这份是 AssetRipper 按原包重建的，`.meta` 和场景引用是配套的：

- 3645 个 `.meta`，**全部带 GUID**
- 场景/prefab/材质里共 18278 处 `guid:` 引用，**只有 3 处未命中**（各 1 次）
- `m_Script` 引用 273 种 GUID，**0 缺失**，脚本组件全挂得上
- TMP 完整：`Assets/Resources/TMP Settings.asset`、`LiberationSans SDF.asset`、材质和 Atlas 都在，不会像 Archuser 那份一样 TMP 崩
- 输入插件齐全：`Rewired_Core.dll` / `Rewired_Windows.dll` 已在 `Assets/Plugins/`，`activeInputHandler: 0`（老 Input Manager）

四风格和 Boss 逻辑都在源码里：`ClassicStyle.cs`、`ClassicPartyManager.cs`、`ClassicNullManager.cs`、`NullNPC.cs`、`NullProjectile.cs`、`NullBlocker.cs`、`PartyEndingTrigger.cs`、`ClassicDemoManager` / `DemoEndlessManager`、`Baldi.cs`、`MusicManager.cs`、`MusicPlayer.cs`、`MidiFile.cs`（NAudio MIDI 栈）。

**一处纠正**：原版不是 Built-in 管线。`GraphicsSettings.asset` 里 `m_CustomRenderPipeline` 指向 URP 资产，导出含 `Unity.RenderPipelines.Universal.Runtime.dll` 和 `Hidden_Universal Render Pipeline_Sampling.shader` 等 URP shader。

## 打开前状态（已在仓库内处理完）

- `Packages/manifest.json` 只有 `com.unity.modules.*` 是**正确的**，不是缺口：URP / TMP / uGUI / Timeline 等包的托管 dll 已由 AssetRipper 导出到 `Assets/Plugins/`，再用 UPM 声明同名包会产生 `CS1704` 重复程序集。版本与对应关系见 `Packages/DEPENDENCIES.md`。
- 646 个 `.cs` 原本有 160 个缺 `.cs.meta`，**本仓库已全部补齐**（`sha1(相对路径)` 固定 GUID，与现有 3645 个 GUID 无冲突），Unity 打开不会再生成新文件。
- `AuxiliaryFiles/` 是全量程序集留档，不要拖进 `Assets/`，会和 `Assets/Plugins/` 里的重复。
- 分发：资源与代码版权归 Basically Games。GameBanana 的 BBCR 规则禁止分发 decompiled project 与 build 文件，这个公开仓库仅作本地开发底座，公开发布前自行处理授权。

详细校验数据见 `VERIFY.md`。
