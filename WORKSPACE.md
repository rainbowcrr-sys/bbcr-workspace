# BBCR 工作仓

这里是**主工作仓**：以后所有改动、Unity 2020 导入、编译验证、机制修改都在这个仓库里做。

- 代码归档仓（已冻结，只作对照）：https://github.com/rainbowcrr-sys/bbcr-decompiled
- 本仓包含该工程 7750 个文件的完整副本，外加 `.github/workflows/` 的 CI。
- 工程锁 **Unity 2020.3.38f1**，URP，老 Input Manager + Rewired。

## CI 机制

GitHub Actions 不会把 Unity 编辑器二进制塞进仓库（几 GB，超 GitHub 单文件 100MB 限制）。做法是 runner 拉 `unityci/editor:ubuntu-2020.3.38f1-*` 容器镜像，以 `-batchmode -nographics -quit -projectPath` 打开工程，完成资源导入与脚本编译。仓库里存的是工程 + workflow + 配置。镜像 tag 由 workflow 自动探测，实际值写在 `ci-logs/image-tag.txt`。

详见 `CI-SETUP.md`。
