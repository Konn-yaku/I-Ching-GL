# I-Ching-GL 反编译结果（2026-12-25）

## 1. 结果概述

**已完成运行时解保护，并恢复了原 DLL 的方法体和元数据，目标类现在可以被 ILSpy 完整解析。**

这里的“恢复”是指：在隔离的 .NET 10 测试进程中加载 DLL 的副本，让保护器自己的模块初始化器把原始 IL 解密并写回内存，然后把这些变化写回 PE 文件。**没有修改游戏目录中的原始 DLL。**

恢复后的 C# 仍然带有 **Agile.NET/CliSecure 的控制流平坦化**，所以反编译文件很大，但已经不再有无效方法体。目标功能的入口、Hook 签名、配置字段和关键判断都可以阅读。

## 2. 产物与校验值

| 产物 | 路径/说明 |
|---|---|
| 原始 DLL（未修改，未分发） | 本地 I-Ching-GL 0.1.6.6 插件目录下的 `I-Ching-GL.dll` |
| 原始 SHA-256 | `DA648072A2CE0856B4884A332EFAC063FC8F0E03236D7D4DBC9334BF0B2A2AA8` |
| 恢复后的 DLL | 在本地用 `tools/RuntimeRecovery` 生成；为遵守原始插件权利人的权利，本仓库不分发该二进制 |
| 恢复后 SHA-256 | `130D1F94CC6EBE99F026DC568686F713B32CB35ADDEB1EA1047D876C71DF2BD4` |
| 恢复后文件大小 | 5,811,712 字节（与原文件相同） |
| 目标源码（仍为平坦化反编译） | `decompiled/SamplePlugin/Hook/ActionRangeHook.cs`、`NetRe.cs`、`CastHook.cs` |
| 隔离恢复工程 | `tools/RuntimeRecovery/` |

恢复后的 DLL 是被动脱壳/解密的结果；它是否适合直接替代游戏中的 DLL 不是本次验证目标，当前没有替换插件目录。

## 3. 解保护过程

1. **隔离复制**：原始 DLL 只被读取一次；后续加载、初始化和输出文件都使用工作区副本。
2. **确认保护类型**：原始文件是 IL-only 托管程序集，但方法体头无效。de4dot 在指定 Agile 配置时将其识别为 CliSecure（Agile.NET 的旧名称）。静态 de4dot/AgileDotNetSlayer/NETReactorSlayer++ 没能直接恢复这份新版本程序集的方法体。
3. **定位运行时初始化器**：原始模块的 `.cctor` 会调用一个已经可读的大型初始化方法 `0x06001CC8`。该方法通过动态解析 `kernel32!GetModuleHandle/GetProcAddress` 找到 `VirtualProtect`，修改代码页保护并还原加密的方法体、元数据及字符串。
4. **执行保护器自身代码**：编写 .NET 10 x64 控制台程序 `RuntimeRecovery`，从 XIVLauncherCN 的 `addon\Hooks\dev` 和插件目录解析 Dalamud 等依赖，加载原始 DLL 的隔离副本并执行 `RuntimeHelpers.RunModuleConstructor`。
5. **内存镜像对比与写回**：在模块初始化前后读取映射后的 PE 镜像，记录变化字节，将这些差异按原 PE 布局写回原 DLL 副本。共应用 5,203,066 字节的变化。
6. **反编译验证**：使用 ILSpy 11.3.0.10298 读取恢复后的 DLL。目标类的 `Invalid MethodBodyBlock` 数量为 0，所有目标方法均有有效 IL。

完整日志、探针输出和恢复报告只保留在本地工作目录中，未纳入版本控制。

## 4. 两个目标功能的映射

### 4.1 战斗相关——技能距离

| 项目 | 值 |
|---|---|
| 实现类型 | `SamplePlugin.Hook.ActionRangeHook` |
| 核心方法 | `ActionRangeDetour(uint a1)`，token `0x0600021D` |
| 开关字段 | `SamplePlugin.Configuration.SirenActionRange` |
| 距离附加值 | `SamplePlugin.Configuration.SirenActionRangeValue` |
| UI 标签 | `技能距离`（解密后的字符串 token `0x06000FD4`） |
| 帮助信息中出现的说明 | `突进技能无限制，其他技能会自动修正至+3`（这是该插件的原始说明文本） |

**已经从恢复后的方法中确认的实际操作：**

- 通过 `IDataManager.GetExcelSheet<Lumina.Excel.Sheets.Action>()` 取得技能表，并以 `uint a1` 调用 `GetRowOrDefault(a1)`。
- 读取 `action.HasValue`、`action.Value.CanTargetHostile`、`action.Value.RowId`、`action.Value.AffectsPosition`、`action.Value.Value` 等字段。
- 读取静态跳过的技能 RowId 数组；运行时探针读到的实际值为 **34675、3573、2262、29513**。
- 在需要修改的分支里调用 `_ActionRangeHook.Original(a1)`，并把 `SirenActionRangeValue` 加到原始返回值上；部分分支会把 `"ActionID: " + a1` 写入 `Configuration.ActionRangeHookMessage`。
- 不满足条件时回退到 `_ActionRangeHook.Original(a1)`。

**注意：** 由于控制流仍被平坦化，上述条件之间的精确先后顺序和控制流状态还未手工还原成原始 C#。安全起见，不要把 `ActionRangeDetour` 的完整条件逻辑当成已无歧义的原码。

### 4.2 移动相关——移动读条

**先纠正一个容易选错的目标：移动读条不在 `CastHook` 里。**

运行时字符串和代理字段的交叉确认如下：

| 项目 | 值 |
|---|---|
| 实现类型 | `SamplePlugin.Hook.NetRe` |
| 核心方法 | `SendPacketInternalDetour(...)`，token `0x0600028A` |
| 每帧状态更新 | `FrameCastTime(IFramework framework)`，token `0x0600028B` |
| 开关字段 | `SamplePlugin.Configuration.SirenCastMove` |
| 时间窗口字段 | `SamplePlugin.ConfigurationToSave.SirenSetCastTime` |
| 实时剩余读条字段 | `SamplePlugin.Configuration.SirenCurrentCastTime`（由 `FrameCastTime` 更新，主要用于界面/状态） |
| UI 标签 | `移动读条`（解密后 token `0x06000FB6`） |
| 时间窗口标签 | `读条剩余多少时进行移动咏唱`（解密后 token `0x0600136D`） |
| 原始提示 | `虽然视角是移动，打实际上是在原地不动的，直到读条结束再瞬移到目的地。...` |

**SendPacketInternalDetour 中确认的操作：**

- 读取 `Configuration.SirenCastMove`。
- 从 `IObjectTable.LocalPlayer` 取得当前玩家，并检查 `localPlayer != null`、`localPlayer.IsCasting`。
- 计算 `remaining = localPlayer.TotalCastTime - localPlayer.CurrentCastTime`，与 `ConfigurationToSave.SirenSetCastTime` 比较。
- 读取包首部的 `ushort` 操作码，与 `NetRe.UpdatePositionInstance`、`NetRe.UpdatePositionHandler` 两个实例字段（分别由代理 getter 读取）比较。
- 在命中窗口和移动包时**直接返回 `true`，不调用原发送函数**，即拦截本地位置更新包；未命中时调用 `_SendPacketInternalHook.Original(module, packet, a3, a4, priority)` 并返回其结果。
- `FrameCastTime` 会重新计算 `TotalCastTime - CurrentCastTime`，并写入 `Configuration.SirenCurrentCastTime`。

这一行为与公开的 MIT 许可 I-Ching 0.1.6.6 功能移植 [IChingMovingCastService.cs](https://github.com/MusicYYin/DalamudPlugins/pull/42/files) 中的 `InterceptPacket` 一致。该公开移植仅作为交叉验证参考，保存在 `references/musicyyin-port/`，不是原插件的原始源码。

### 4.3 为什么 `CastHook` 不是“移动读条”

`CastHook` 的两个 Detour 只用到了 `Configuration.SirenDecCastTime`：

- `GetAdjustedCastTimeDetour`：`Math.Max(original - (int)(SirenDecCastTime * 1000f), 0)`。
- `CastInfoUpdateTotalDetour`：在读条数据匹配时，用 `SirenDecCastTime` 减少 `processTotal`（最小为 0）并写回 `CastTimeCurrent`。

这是独立的“咏唱/读条缩减”类功能；它没有读取 `SirenCastMove`，也没有拦截移动包。保留“移动读条”时可以忽略它，或删掉它来减少插件体积。

## 5. 公开参考实现

检索时发现一个公开的第三方移植，范围是 I-Ching 0.1.6.6 部分功能：

- 仓库/PR：<https://github.com/MusicYYin/DalamudPlugins/pull/42>
- 参考 commit：`9ae20a501454a7df137d0f73cf619dbbfb2da8e2`
- 许可证：MIT（`references/musicyyin-port/LICENSE`）
- 相关文件：
  - `IChingMovingCastService.cs`
  - `IChingCombatService.cs`
  - `IChingPort.md`

它提供较干净的实现，适合用来理解这两个功能或作为重写的最小插件基础；但它不是原插件源码，部分判定与二进制中实际看到的不完全一致（例如技能距离判定），因此**实际修改前必须与恢复后的二进制行为对照**。

## 6. 当前限制与建议下一步

- 恢复后的 C# 仍有 Agile.NET 控制流平坦化；它不再是“不可读方法体”，但也不是干净的原生源码。
- 尚未修改任何功能逻辑，也没有在游戏内运行恢复版本。
- 下一步应先确定具体修改需求，再选择：
  1. 直接基于恢复后的 `ActionRangeHook` / `NetRe` IL 做小范围修改；
  2. 或参考公开的 MIT 移植，写一个只包含这两个功能的最小 Dalamud 插件；
  3. 或继续做控制流还原，把目标方法整理成可读的 C#。

如果需要继续，最有价值的是先确认目标修改项（例如距离加多少、是否仅对敌对技能生效、移动读条的时间窗口、是否只在特定技能上生效）。
