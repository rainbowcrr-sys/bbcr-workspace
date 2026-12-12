# CI 设置（现行）

Unity Personal 已不支持手动 `.alf -> .ulf` 离线激活，只能 Named User Licensing 在线登录。完整说明见 **`LICENSE-AUTO.md`**。

最小流程：

1. 发我 Unity ID 邮箱 + 密码（2FA 开着就临时关一次，或给 TOTP secret）。
2. 我写进本仓 Secrets：`UNITY_EMAIL` / `UNITY_PASSWORD`。
3. 我 dispatch `Unity 2020 CI` → `task=nul`，容器在线激活后直接导入工程、编译 646 个脚本，日志回传 `ci-logs/import.log`。

不需要下载 Unity Hub、不需要下载或粘贴 `.ulf`、不需要开网页。

`activation/Unity_v2020.3.38f1.alf` 与 `ci-logs/license/` 是探测留档，不再作为主流程。
