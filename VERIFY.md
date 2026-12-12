# 校验报告

## 来源链

| 项 | 值 |
|---|---|
| 本体 | itch.io `basically-games.itch.io/baldis-basics-classic-remastered` → `BaldisBasicsCR_1.1a_Windows.zip`（upload 15130731） |
| 包大小 | 141,778,316 字节，解压 472 MB，内含 `BALDI_Data/` |
| 导出工具 | AssetRipper 2.0.0 Linux x64，`--headless`，LoadFolder → Export/UnityProject |
| 导出结果 | 7586 文件 / 300.8 MB 未压缩，落盘 289 MB |
| 工程版本 | `m_EditorVersion: 2020.3.38f1` |

## 文件构成

| 类型 | 数量 |
|---|---|
| `.meta` | 3645 |
| `.asset` | 1284 |
| `.cs` | 647 |
| `.png` | 622 |
| `.wav` | 435 |
| `.prefab` | 386 |
| `.mat` | 256 |
| `.dll` | 136（Assets/Plugins 23 + AuxiliaryFiles 113） |
| `.anim` | 58 |
| `.shader` | 47 |
| `.controller` | 24 |
| `.unity` | 5 |
| `.ttf` | 1 |

`Assets/Texture2D/` 1234 文件、`Assets/Mesh/` 90、`Assets/AudioClip/` 578、`Assets/Resources/` 384、`Assets/GameObject/` 766。

## GUID 链

扫描 `Assets/` 下 `.unity` / `.prefab` / `.asset` / `.mat` / `.controller` / `.anim` / `.mixer` / `.shader` 等：

- `.meta` 带 GUID：3645 / 3645
- 引用到的 GUID 种类：3211，总引用次数 18278
- 未命中：3 种、各 1 次（`f0befff8…` / `6e2e357c…` / `06949312…`），排除 Unity 内置零 GUID 后，均不是脚本引用
- `m_Script` GUID：273 种，**缺失 0**

结论：场景挂脚本不断，材质/贴图引用基本完整。这是它和 Archuser 那份（`internal/loading` 没导出、TMP 崩、GUID 断）的实质区别。

## 关键配置

- `ProjectSettings/ProjectSettings.asset`：`companyName: Basically Games`、`productName: Baldi's Basics Classic Remastered`、`bundleVersion: 1.1`、`activeInputHandler: 0`
- `GraphicsSettings.asset`：`m_CustomRenderPipeline` → URP 资产 GUID `d2f6ab57ce912614b98633c4b0e9d4f6`
- `Assets/Plugins/`：Rewired_Core / Rewired_Windows / NavMeshComponents / AlmostEngine / Steamworks.NET 等 23 个 dll
- TMP：`Assets/Resources/TMP Settings.asset`、`fonts & materials/LiberationSans SDF.asset`、`Assets/Texture2D/LiberationSans SDF Atlas.png`
- 音色库：`Assets/Resources/soundfontsdb/gmgsx_unmodified/wave/*.wav` + `GMGSx_Unmodified_data.bytes`，游戏内 MIDI 播放器调用它发声

## 已处理项

1. **`Packages/manifest.json` 不需要补 URP / TMP 显式版本**。原判断有误：AssetRipper 把 UPM 包的托管 dll 一并导出到了 `Assets/Plugins/`（含 `Unity.RenderPipelines.Universal.Runtime.dll`、`Unity.TextMeshPro.dll`、`UnityEngine.UI.dll` 等 23 个），这些 dll 各带 `.meta` 且 GUID 被场景/资产正确引用。若再在 manifest 里声明同名 UPM 包，Unity 会加载两份同名程序集并报 `CS1704`。对应关系与版本说明见 `Packages/DEPENDENCIES.md`。
2. **160 个缺失 `.cs.meta` 已补齐**：按 `sha1(Assets/... 相对路径)` 取前 32 位生成固定 GUID，逐一与现有 3645 个 GUID 去重，格式与导出工程现有 `.cs.meta` 一致（`MonoImporter` / `serializedVersion: 2`）。这些脚本本就未被 `m_Script` 引用，补齐后 Unity 首次导入不会在工作区多生成文件。

## 剩余说明

3. `Packages/packages-lock.json` 不存在。manifest 仅含 `com.unity.modules.*`（Unity 内置模块，无需联网解析），Unity 会在本地自动生成 lock 文件。
4. `AuxiliaryFiles/GameAssemblies/` 是全量程序集留档，与 `Assets/Plugins/` 有重叠，**不要**整体拖进 Assets。
5. 5 个场景里 `Game.unity` 是程序化生成关卡的入口，地图不是烘焙好的静态场景；改布局要动 `LevelBuilder.cs` 那套。
6. 3 处未命中 GUID 全部位于 `Assets/AudioMixerController/*.mixer` 的 `m_ExposedParameters` 里（AudioMixer 暴露参数的内部 ID，不是资源引用），无害。
7. 646 个 `.cs` 共 91156 行，**注释 0 行**（IL 不保留注释）；12 处 `NotImplementedException` 来自 Rewired 插件自身的显式接口实现，不是反编译占位；十六进制常量行 16 处属正常位运算，无 dnSpy Token 残留。
8. 未在 Unity 编辑器内实际编译运行过（沙箱无 Unity）。GUID 链、脚本引用、第三方依赖均已静态校验，但编译期结果以本地打开为准。

## 这一步没做的事

- 没把之前那份 1762 文件 itch 素材包、13 个 mid、外部 ogg / sf2 合并进来——本工程自带全部资源与音色库。
- 没删 `bbcr-unity6-assets` 素材仓库。
- 没建新场景、没写玩法脚本、没改机制数值（按 1:1 贴原版口径）。
