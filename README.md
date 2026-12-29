# RedRunner Enhanced

**Unity 6 · C# · 2D 横版跑酷 · Windows x64**

在平台边缘晚按一点跳跃，角色仍能起跳。空中按 **E**，角色会沿朝向冲刺，身后的残影记录每个身体部件的姿态。这是基于 [Bayat Games / RedRunner](https://github.com/BayatGames/RedRunner) 的客户端二次开发练习，重点是输入响应、物理控制和渲染对象复用。

[下载 Windows 游戏](https://github.com/kuokuo-king/RedRunner-Enhanced/releases/download/v1.0.0/RedRunnerEnhanced_Windows.zip) · [查看测试报告](Docs/04_功能测试报告.md) · [阅读原作说明](README_ORIGINAL.md)

![Windows 实机截图：角色向右冲刺，身后留下多部件残影，底部显示冷却时间](Portfolio/dash.png)

## 快速试玩

解压整个 ZIP，保留 exe 旁的 Data 目录和 DLL，运行 **RedRunnerEnhanced.exe**，点击开始。

| 操作 | 按键 | 可以观察的效果 |
| --- | --- | --- |
| 移动 | A / D 或 ← / → | 改变角色朝向和下一次冲刺方向 |
| 跳跃 | 空格 | 空中可再跳一次，落地恢复次数 |
| 冲刺 | E | 持续 0.2 秒，冷却 3 秒，支持空中释放 |
| 暂停 | 右上角按钮 | 冷却与游戏时间同步冻结 |

## 实现细节与源码入口

- **避免速度冲突** · [RedCharacter](Assets/Scripts/RedRunner/Characters/RedCharacter.cs) 在 Update 捕获按键。[RunnerSkills](Assets/PersonalExtensions/RunnerSkills.cs) 锁存请求，在 FixedUpdate 接管刚体速度，结束时恢复重力、碰撞检测模式和纵向速度。
- **保留跳跃机会** · 离开平台后提供 100 毫秒宽限期，落地前允许提前 120 毫秒输入。通过接地状态变化重置跳数，避免起跳初期射线仍触地导致重复补充。
- **复用残影** · [RunnerTrail](Assets/PersonalExtensions/RunnerTrail.cs) 预热 7 组快照，每组复制 9 个精灵的姿态。槽位寿命归零后可再次使用。副本只保留渲染器，不复制角色控制脚本和碰撞器。
- **显示与配置** · [DashHud](Assets/PersonalExtensions/DashHud.cs) 仅在十分秒读数变化时更新文本。[RunnerConfig](Assets/PersonalExtensions/RunnerConfig.cs) 通过 ScriptableObject 保存参数，当前冷却和剩余跳数由角色实例管理。

## 在 Unity 中运行

1. 用 **Unity 6000.7.0f1** 打开仓库根目录，等待依赖导入完成。
2. 打开 [Play.unity](Assets/Scenes/Play.unity)，依次执行 Tools → RedRunner → Setup Enhancements 和 Validate Enhancements。
3. 进入播放模式。需要调整手感时，选中 Assets/PersonalExtensions/Resources/RunnerTuning.asset。
4. 用 Tools → RedRunner → Build Windows 打包。此菜单明确指定 Play 场景，避免旧构建设置引用已缺失的场景。

## 验证范围

Windows x64 独立构建与 ZIP 解压副本各通过 **17 项自动检查**，覆盖移动、跳跃次数、冲刺恢复、暂停、死亡和连续重开。可查看[测试代码](Assets/PersonalExtensions/RunnerSmoke.cs)及[执行结果](Docs/WindowsSmoke.txt)。

测试直接调用角色方法，真实按键组合、薄墙碰撞和长时间运行仍需人工验证。WebGL 已构建，尚未在浏览器中验收。[性能分析](Docs/05_性能分析报告.md)记录了对象数量推算及对照实验方案，目前没有实测性能提升数据。

## 来源与贡献

原作由 **Bayat Games** 开发，采用 [MIT 许可证](LICENSE)。角色、美术、地形、计分等来自原项目，本地开发基线已有翻滚和收集物池。原作者及资源署名见[原始 README](README_ORIGINAL.md#credits)。

本项目由我提出玩法需求、参数及验收标准，AI 辅助完成新增代码、编辑器工具、自动测试与文档。详见[贡献说明](Docs/06_个人开发贡献.md)和[开发记录](Docs/14_AI辅助开发记录.md)。
