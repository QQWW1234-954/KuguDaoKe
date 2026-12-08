# 枯骨镖客

Slay the Spire 2 自制角色模组工程，目标游戏版本 **0.113.1**。

## 当前阶段：弹仓 HUD 与关键词系统接入

本仓库以 Alchyr 的 StS2 Character Mod Template 结构为基础：
- 模组 ID：`KuguDaoKe`
- 角色名称：枯骨镖客
- 独立卡牌池、遗物池、药水池
- 已接入六格弹仓战斗 HUD，直接显示弹药类型和槽位状态
- 已接入击发、装填、退膛、命中要害及弹药/状态关键词的原生提示
- 当前已实现卡牌描述按角色卡文档中的加粗标记进行黄色高亮
- 暂不依赖自制美术资源，优先保证可玩性

## 构建方式

GitHub Actions 自动完成云端构建：
- .NET SDK 9
- Godot .NET 4.5.1
- `lamali.StS2.RefLib` 0.113.0 公开引用程序集
- BaseLib 运行时依赖与编译引用
- RitsuLib 0.6.17（使用 0.113.0 API 兼容包编译）

**不需要在用户设备上安装电脑端开发工具，也不需要把商业游戏 DLL 上传到仓库。** 游戏引用通过公开的 reference package 提供；最终运行仍需使用目标游戏版本和匹配的 Android 兼容包。

构建产物包含：
- `KuguDaoKe.dll`
- `KuguDaoKe.pck`
- `mod_manifest.json`

## 运行时依赖

- Slay the Spire 2：0.113.1
- BaseLib：3.4.9 或更新版本，且需与目标游戏 API 兼容
- RitsuLib：0.6.17 或更新版本（需安装运行时 MOD）
- 手机版启动器：需要启用 Android 兼容包和普通 MOD 加载

## 尚未完成

Android 实机加载与战斗测试；关键词和 HUD 已通过云端编译，但仍需在游戏内验证实际位置、缩放和提示框表现。

## 模板与参考

- <https://github.com/Alchyr/ModTemplate-StS2>
- <https://github.com/Alchyr/BaseLib-StS2>
- <https://github.com/ModinMobileSTS/Sts2MobileLauncher>
