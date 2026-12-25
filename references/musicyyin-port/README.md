# 公开的 I-Ching 0.1.6.6 功能移植（仅作参考）

来源：<https://github.com/MusicYYin/DalamudPlugins/pull/42>

- PR head commit：`9ae20a501454a7df137d0f73cf619dbbfb2da8e2`
- 许可证：MIT，见同目录 `LICENSE`（Copyright (c) 2026 MusicYYin）
- 本目录保存了与该任务最相关的参考文件：
  - `IChingMovingCastService.cs`
  - `IChingCombatService.cs`
  - `IChingPort.md`

这不是目标插件作者发布的原始源码，也不是从目标 DLL 自动反编译出来的代码。它是由第三方公开移植的 I-Ching 0.1.6.6 部分功能，适合用来交叉核对控制流和实现思路。

已知差异：例如该移植的技能距离实现检查的是 `action.TargetArea`，而恢复后的目标二进制里能看到 `CanTargetHostile`、`AffectsPosition`、`SkipRowIds` 等判定。因此实际修改应以恢复后的 DLL/IL 为准，不能盲目录入该参考代码。
