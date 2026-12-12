# Unity 2020 许可证与 CI 三步

Linux runner 里跑 Unity 2020 需要 Personal 许可证文件 `.ulf`，存在仓库 secret `UNITY_LICENSE` 里。没有它 `-batchmode` 会直接退出。

## 第一步（已配置，无需本地装 Unity）

本仓 Actions → **Unity 2020 CI** → Run workflow → task 选 `activation`。
workflow 用 `game-ci/unity-request-activation-file@v2` 拉 Unity 2020.3.38f1 镜像，生成 `Unity_v2020.3.38f1.alf`，自动提交到仓库 `activation/` 并上传为 artifact。

## 第二步（需要你操作一次）

1. 从仓库 `activation/` 下载 `.alf`（或 Actions 的 artifact `Unity_Activation_File`）。
2. 打开 https://license.unity3d.com/manual ，上传 `.alf`，选 Unity Personal，下载生成的 `Unity_v2020.x.ulf`。
3. 把 `.ulf` 的**全文文本**发给我，我写进本仓 Settings → Secrets and variables → Actions → `UNITY_LICENSE`。不需要本地装 Unity，也不需要 Unity 账号密码。

## 第三步（我来跑）

Actions → **Unity 2020 CI** → Run workflow → task 选 `import`。
workflow 拉 Unity 2020.3.38f1 容器，挂载许可证，执行 `-batchmode -nographics -quit -projectPath /project`，Unity 重建 Library、导入全部资源、编译 646 个脚本。日志上传为 artifact `Unity_Import_Log`。编译报错我在这个仓库里改，不动归档仓。

## 备注

- 镜像 tag 若 `ubuntu-2020.3.38f1-base-1` 不可用，按 activation 日志里的实际 tag 改 `unity-ci.yml`。
- 导入生成的 `Library/` / `Temp/` / `Logs/` 已被 `.gitignore` 排除。
- 工程自带 TMP Essential Resources 与 23 个第三方 dll，CI 里不需要联网拉 UPM 包。
