# 包依赖说明

`Packages/manifest.json` 只列 `com.unity.modules.*` 是 AssetRipper 导出的正常形态，**不是缺包**。原游戏的 UPM 包托管程序集已被导出到 `Assets/Plugins/`，每份 dll 都带 `.meta` 且其 GUID 被场景 / prefab / ScriptableObject 正确引用。若再在 manifest 里声明同名 UPM 包，Unity 会同时载入两份同名程序集并报 `CS1704: An assembly with the same simple name has already been imported`。

## Assets/Plugins 里的包来源

| dll | 来源包 |
|---|---|
| Unity.RenderPipelines.Universal.Runtime / .Shaders / .ShaderLibrary, Unity.RenderPipelines.Core.Runtime / .ShaderLibrary, Unity.RenderPipelines.ShaderGraph.ShaderGraphLibrary | Universal RP（URP） |
| Unity.TextMeshPro.dll | TextMeshPro |
| UnityEngine.UI.dll | uGUI |
| Unity.Timeline.dll | Timeline |
| Unity.Mathematics.dll | Mathematics（Burst/DOTS 依赖） |
| UnityEngine.SpatialTracking.dll, UnityEngine.XR.LegacyInputHelpers.dll | XR Legacy Input Helpers |
| Rewired_Core.dll, Rewired_Windows.dll | Rewired（商业输入插件，闭源，不在 UPM） |
| NavMeshComponents.dll | NavMeshComponents |
| AlmostEngine.dll, AlmostEngine.Shared.dll, UModelerCommon.dll | AlmostEngine / UModeler |
| com.rlabrecque.steamworks.net.dll | Steamworks.NET |
| com.unity.multiplayer-hlapi.Runtime.dll | Multiplayer HLAPI |
| Unity.Analytics.DataPrivacy.dll, Unity.ProGrids.dll, System.Runtime.CompilerServices.Unsafe.dll | 编辑器/运行时辅助 |

dll 内未写入语义化版本字符串（`AssemblyVersion` 多为 `0.0.0.0` / `2.0.0.0`，Unity 包程序集惯例）。版本随工程锁定的 **Unity 2020.3.38f1** 走，不要手动改 UPM 版本号。

## 命名空间由谁提供

| 代码里的 using | 提供者 |
|---|---|
| `TMPro` | `Assets/Plugins/Unity.TextMeshPro.dll` |
| `Rewired.*` | `Assets/Plugins/Rewired_Core.dll` + `Assets/Scripts/Assembly-CSharp/Rewired/`（插件附带的反编译 demo 源码） |
| `Steamworks` | `Assets/Plugins/com.rlabrecque.steamworks.net.dll` |
| `MidiPlayerTK`、`MPTK.NAudio.*` | `Assets/Scripts/Assembly-CSharp/MidiPlayerTK/`（源码形式反编译，含 GMGSx 音色库调用） |
| `MEC` | `Assets/Scripts/Assembly-CSharp/MEC/`（More Effective Coroutines 源码形式） |
| `UnityCipher` | `Assets/Scripts/Assembly-CSharp/UnityCipher/`（源码形式） |
| `UnityEngine.AI` | Unity 内置模块 `com.unity.modules.ai` |
| `UnityEngine.Rendering.Universal` 等 | `Assets/Plugins/Unity.RenderPipelines.Universal.Runtime.dll` |

## 打开工程时

Unity Hub → Add → 选仓库根目录 → 用 **2020.3.38f1**。Package Manager 只解析内置模块，不联网拉包；`Assets/Plugins/` 的 dll 直接参与编译。不要执行 "Import TMP Essential Resources"（资源已在 `Assets/Resources/`），也不要手动添加 URP / TMP 包。

`Assets/Resources/TMP Settings.asset`、`fonts & materials/LiberationSans SDF.asset`、`Assets/Texture2D/LiberationSans SDF Atlas.png`、`Assets/Shader/TMP_*.shader` 都是导出工程自带的 TMP Essential Resources，不需要二次导入。
