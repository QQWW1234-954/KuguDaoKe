# 枯骨镖客

Slay the Spire 2 自制角色模组工程，目标游戏版本 **0.113.1**。

## 当前阶段：角色模板与核心机制接入

本仓库以 Alchyr 的 StS2 Character Mod Template 结构为基础：
- 模组 ID：`KuguDaoKe`
- 角色名称：枯骨镖客
- 独立卡牌池、遗物池、药水池
- 暂用原版基础牌与遗物作为启动占位，避免把尚未实现的专属机制冒充为完成品
- 暂不依赖自制美术资源，优先保证可玩性

## 构建方式

GitHub Actions 自动完成云端构建：
- .NET SDK 9
- Godot .NET 4.5.1
- `lamali.StS2.RefLib` 0.113.0 公开引用程序集
- BaseLib 运行时依赖与编译引用

**不需要在用户设备上安装电脑端开发工具，也不需要把商业游戏 DLL 上传到仓库。** 游戏引用通过公开的 reference package 提供；最终运行仍需使用目标游戏版本和匹配的 Android 兼容包。

构建产物包含：
- `KuguDaoKe.dll`
- `KuguDaoKe.pck`
- `mod_manifest.json`

## 运行时依赖

- Slay the Spire 2：0.113.1
- BaseLib：3.4.9 或更新版本，且需与目标游戏 API 兼容
- 手机版启动器：需要启用 Android 兼容包和普通 MOD 加载

## 尚未完成

弹仓、装弹/击发/退膛、六种弹药、专属卡牌、牛仔左轮遗物、状态牌、完整本地化，以及 Android 实机加载与战斗测试。

## 模板与参考

- <https://github.com/Alchyr/ModTemplate-StS2>
- <https://github.com/Alchyr/BaseLib-StS2>
- <https://github.com/ModinMobileSTS/Sts2MobileLauncher>
