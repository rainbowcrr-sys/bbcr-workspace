# Unity 2020 许可证与 CI 三步

Linux runner 里跑 Unity 2020 需要 Personal 许可证文件 `.ulf`，存在仓库 secret `UNITY_LICENSE` 里。没有它 `-batchmode` 会直接退出。

## 第一步（已配置，无需本地装 Unity）

本仓 Actions → **Unity 2020 CI** → Run workflow → task 选 `activation`。
workflow 自动探测镜像 tag，**已确认为 `unityci/editor:ubuntu-2020.3.38f1-base-1`**（见 `ci-logs/image-tag.txt`），用 `-createManualActivationFile` 生成 `Unity_v2020.3.38f1.alf`，提交到 `activation/`，日志写进 `ci-logs/activation.log`，并上传为 artifact `Unity_Activation_File`。

## 第二步（需要你操作一次）

1. 从仓库 `activation/` 下载 `.alf`（或 Actions 的 artifact `Unity_Activation_File`）。
2. 打开 https://license.unity3d.com/manual ，上传 `.alf`，选 Unity Personal，下载生成的 `Unity_v2020.x.ulf`。
3. 把 `.ulf` 的**全文文本**发给我，我写进本仓 Settings → Secrets and variables → Actions → `UNITY_LICENSE`。不需要本地装 Unity，也不需要 Unity 账号密码。

## 第三步（我来跑）

Actions → **Unity 2020 CI** → Run workflow → task 选 `import`。
workflow 拉同版本 Unity 容器，挂载许可证，执行 `-batchmode -nographics -quit -projectPath /project`。Unity 重建 Library、导入全部 7750 个资源、编译 646 个脚本。日志上传为 artifact `Unity_Import_Log`。编译报错我在这个仓库里改，不动归档仓。

## 备注

- 导入生成的 `Library/` / `Temp/` / `Logs/` 已被 `.gitignore` 排除。
- 工程自带 TMP Essential Resources 与 23 个第三方 dll，CI 里不需要联网拉 UPM 包。
- `.alf` 不是许可证，可以公开；`.ulf` 才是许可证，**不要**提交进仓库，只能存 Secret。
