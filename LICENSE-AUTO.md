# 许可证：现行政策与自动方案

## 纠正：`.alf -> .ulf` 手动激活路线作废

Unity 官方支持文档现行规定：**Unity Personal 只能通过 Named User Licensing（登录 Unity ID）激活，没有序列号，也不支持手动/离线激活**。`license.unity3d.com/manual` 的上传 `.alf` 下载 `.ulf` 流程只对 Plus/Pro 有效。GameCI 旧文档里"用 devtools 把 Personal 选项显示出来"的 workaround 属于旧版网页遗留，不作为主路径。

仓库里 `activation/Unity_v2020.3.38f1.alf` 只是留档，不再要求你拿它去换文件。

## 主路径：CI 里用 Unity ID 在线激活（你零下载）

1. 你把 **Unity ID 邮箱 + 密码** 两行发我（2FA 开着就临时关一次，或把 TOTP secret 一起给）。
2. 我写进本仓 Settings → Secrets：`UNITY_EMAIL` / `UNITY_PASSWORD`（加密存储，不进任何提交、不回显）。
3. 我 dispatch `Unity 2020 CI` → task=`nul`：
   - 容器 `unityci/editor:ubuntu-2020.3.38f1-base-1`
   - `xvfb-run unity-editor -batchmode -nographics -quit -username ... -password ...` 走 NUL 在线激活
   - 同一次容器里接着 `-projectPath /project` 导入 7750 个资源、编译 646 个脚本
   - 日志回传 `ci-logs/import.log` + artifact `Unity_Import_Log`
4. 编译报错我在本仓改，不动归档仓。

不需要下载 Unity Hub、不需要下载 `.ulf`、不需要粘贴许可证文件、不需要开网页。

## 为什么 Service Account API 不行

Dashboard → Manage organization → Administration → Service Accounts → New → Add key 产出的 Key ID / Secret key / Authorization header，只能调 Unity **Services admin API**（Cloud Save、Economy、Leaderboards、SCIM 等）。官方支持列表里**没有 licensing**，且要求 Organization Owner/Manager；Personal 许可不挂组织。这个 key 换不出编辑器许可，不用建。

门户（能打开就够，不必下载）：
- Unity ID：https://id.unity.com/
- Dashboard：https://dashboard.unity.com/
- 手动激活页（Plus/Pro 才用）：https://license.unity3d.com/manual

## 2FA

老式 `-username/-password` 在线激活遇到 2FA 会 401。两条路：临时关 2FA 跑一次，或把 TOTP secret 给我，我在 CI 里改用 headless Chromium 登录拿会话态再激活。

## 备选

- 手上已有 `.ulf` 全文：发我，写进 `UNITY_LICENSE`，dispatch `task=import`。
- Plus/Pro 序列号：发我，改走 `-serial`，同样不需要网页。
