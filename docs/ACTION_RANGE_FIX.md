# 技能距离阈值修复记录

日期：2026-12-25

## 目标变更

用户给出的目标逻辑是：

```csharp
if (SirenActionRangeValue > 3f)
    return Original(a1) + 3f;
return Original(a1) + SirenActionRangeValue;
```

与原逻辑相比，配置值 `2` 不再被固定值 `3` 覆盖；配置 `0..3` 时按配置值增加，超过 `3` 才封顶为 `3`。

## 等价实现

在恢复后的 `ActionRangeDetour` IL 中，阈值不是直接的 `ldc.r4 2.0`，而是由整数运算后 `BitConverter.ToSingle` 构造出来。恢复后的 C# 片段是：

```csharp
int num102 = num - -959279912;
int num103 = num + 2033021736;
float num104 = BitConverter.ToSingle(BitConverter.GetBytes(num102 ^ num103), ...);
if (num101 >= num104)
```

对原常量计算后得到 `num102 ^ num103 == 0x40000000`，即 `2.0f`。将 `num103` 使用的立即数从 `2033021736` 改为 `2037216040` 后，异或结果为 `0x40400000`，即 `3.0f`。

IL 级改动：

```text
- ldc.i4 2033021736
+ ldc.i4 2037216040
```

比较指令仍是 `blt.un`（C# 显示为 `if (num101 >= num104)`），但阈值变为 `3.0f`：

- `SirenActionRangeValue > 3f`：走固定 `+3.0f` 分支；
- `SirenActionRangeValue <= 3f`：走 `Original + SirenActionRangeValue`；
- 边界 `== 3f` 时两者结果同为 `Original + 3f`，所以 `>= 3f` 与要求的 `> 3f` 在数值上等价。

## 已完成的验证

- 使用 dnlib 在恢复后的 DLL 上把上述整数立即数替换为 `2037216040`，共命中 1 处。
- 再次用 ILSpy 11.3 反编译 `ActionRangeHook`，确认阈值计算处显示 `num103 = num + 2037216040`，条件仍为 `if (num101 >= num104)`。
- 打了阈值补丁的本地恢复 DLL 的 SHA-256 为：
  `EDE9B588B551613CC6C1ECF21B68F9AB5C720ABCD4BA4D37CB9AB49D7AE3B4FA`。

该 patched recovered DLL 仅保存在本地分析目录，没有提交到仓库，也没有放进游戏插件目录。

## 为什么还不是可直接进游戏的 DLL

当前能直接反编译的 DLL 是运行时解密后写回的副本。它包含完整的还原 IL，但并没有把保护器的运行时状态全部持久化：

- 它的 `<Module>::.cctor` 再次运行时会尝试对已解密的方法体重复执行初始化，实测在新进程里抛 `BadImageFormatException: Bad IL range`；
- 即使跳过保护器初始化，代理调用所需的运行时数组也没有初始化，直接调用 helper 会 `NullReferenceException`。

因此，不能把打了一个立即数补丁的恢复 DLL 当作可安装修复版。这个补丁验证了“改哪条指令能得到目标语义”，可作为后续干净重写/可重建版本的精确依据。

## 部署到游戏前的必要步骤

1. 在可重建的源码（优先：重新实现的最小干净插件）中采用 `Original + (Bonus > 3f ? 3f : Bonus)`。
2. 保留原有技能筛选条件：技能表存在、`CanTargetHostile`、`AffectsPosition`、跳过的 RowId 列表和原始返回值为 0 的回退路径。
3. 用 .NET 10 / x64 编译为新的插件 DLL。
4. 在测试环境对比 `Bonus = 1 / 2 / 3 / 4` 的实际返回距离，验证 `2` 不再变成 `3`，且辅助/位移技能仍按原规则回退。

## 在最小插件中的实际实现

`src/IChingGL.Fix.Core/ActionRangePolicy.cs` 已实现上述目标语义：

```csharp
if (originalRange <= 0f || configuredBonus <= 0f) return originalRange;
float bonus = configuredBonus > 3f ? 3f : configuredBonus;
return originalRange + bonus;
```

`src/IChingGL.Fix/ActionRangeService.cs` 通过原插件 `Configuration.ActionRange` 的签名安装 Hook，并保留 `CanTargetHostile`、`AffectsPosition` 与 `RowId` 跳过列表过滤。`tests/IChingGL.Fix.Core.Tests` 已验证 `+2` 返回 `+2`、超过 `+3` 封顶等分支。用户已在 `0.1.0.0` 游戏内测试中确认技能距离延长正常；`4` 封顶 `3` 的边界仍建议继续验证。
