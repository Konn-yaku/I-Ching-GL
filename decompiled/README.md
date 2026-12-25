# 目标类型反编译摘录

## 文件

- `SamplePlugin/Hook/ActionRangeHook.cs`：从本地恢复后的 DLL 反编译，对应“技能距离”。
- `SamplePlugin/Hook/NetRe.cs`：从本地恢复后的 DLL 反编译，移动读条的核心 `SendPacketInternalDetour` 在这里。
- `SamplePlugin/Hook/CastHook.cs`：一并保留的读条相关 Hook；它使用 `SirenDecCastTime`，**不是**“移动读条”。

仓库不包含原始 DLL、依赖文件，也不分发恢复后二进制。需要复现时，请用合法的本地副本按 [恢复工具说明](../tools/RuntimeRecovery/README.md) 自行生成；生成物应留在本地，不要提交。

## 状态

- 这些文件是**修复前**的原始反编译摘录；阈值修复记录见 [ACTION_RANGE_FIX.md](../docs/ACTION_RANGE_FIX.md)。
- ILSpy 11.3.0.10298 可以解析这些类型，目标方法不再出现 `Invalid MethodBodyBlock`。
- C# 仍然带有控制流平坦化（大量 `num`、`switch`、状态数组和无效分支），所以文件较大；这是保护器留下的混淆，不等于原码。
- 这是分析产物，未验证能否直接作为游戏插件加载，也没有改动游戏目录中的原始插件。

这些摘录不是完整插件源码，也不代表拥有原始代码的再分发许可。更完整的结论、运行验证和配置字段映射见 [反编译结果说明](../docs/DECOMPILATION_RESULTS.md)。
