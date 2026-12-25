# I-Ching-GL 逆向研究与修复记录

本仓库记录对 FF14 Dalamud 插件 **I-Ching-GL 0.1.6.6** 的逆向分析、运行时解保护工具、目标功能反编译摘录，以及后续修复路线。

> **这不是可以直接安装的 Dalamud 插件发行版。** 仓库目前没有经过游戏内验证的修复版 DLL，也不分发原插件二进制或其依赖。

## 当前进展

- 对原插件 `I-Ching-GL.dll`（SHA-256 `DA648072A2CE0856B4884A332EFAC063FC8F0E03236D7D4DBC9334BF0B2A2AA8`）完成了可行性预检与首轮反编译。
- 原 DLL 是 .NET 10 / x64 的 IL-only 程序集，方法体被 Agile.NET/CliSecure 保护；普通 ILSpy 只能恢复出元数据和少量声明。
- 编写并实际运行了隔离的 .NET 10 运行时恢复工具，执行保护器自己的模块初始化器，将解密后的方法体与元数据写回 PE 副本。
- 恢复后的 DLL 可被 ILSpy 11.3 正常解析；目标类型 `ActionRangeHook`、`NetRe`、`CastHook` 的反编译结果没有 `Invalid MethodBodyBlock`。
- 反编译 C# 仍保留控制流平坦化，不是干净的原作者源码；本仓库提供的是分析摘录和后续重写依据。
- 已定位“技能距离 +2 变 +3”的代码原因，并形成了“移动读条”的根因判断与分阶段修复路线。
- 已在恢复后的 IL 中验证技能距离阈值补丁：阈值由 `2.0f` 变为 `3.0f`，等价于超过 `3` 才封顶为 `+3`。恢复后的 DLL 仍不是可直接替换进游戏的二进制，详见 [技能距离阈值修复记录](docs/ACTION_RANGE_FIX.md)。
- 已定位重启后功能关闭的根因：主配置 `Configuration` 没有接入持久化，只有 `ConfigurationToSave` 被保存；详见 [配置持久化根因与修复计划](docs/CONFIG_PERSISTENCE_ROOT_CAUSE.md)。

## 已定位的问题

| 功能 | 结论 |
|---|---|
| 战斗 → 技能距离 | 原 `ActionRangeDetour` 中存在配置值 `>= 2.0f` 时固定加 `3.0f` 的覆盖分支；不是游戏取整。修复改为 `>3f` 时封顶 `+3f`，否则 `Original(actionId) + 配置值`；已在恢复后 IL 中验证等价阈值补丁。 |
| 移动 → 移动读条 | 原 `NetRe` 的发送包 Hook 只在创建 `NetRe` 时安装，UI 勾选只修改 `SirenCastMove`，不会自动创建它；这是“完全不生效”的主要生命周期问题。即便修好启动路径，旧的“读条尾段丢弃位置包”策略仍有位置不同步问题，需要补发位置并推迟下一条动作请求。 |
| 重启后设置丢失 | 主设置类 `Configuration` 没有实现 `IPluginConfiguration`，启动/保存只经过 `ConfigurationToSave`；功能开关和距离等值重启后回到默认 `false/0`。 |

完整证据与逐项路线见：

- [反编译结果与配置字段映射](docs/DECOMPILATION_RESULTS.md)
- [两个模块的根因分析与修复技术路线](docs/BUG_ANALYSIS_AND_FIX_PLAN.md)
- [技能距离阈值修复记录](docs/ACTION_RANGE_FIX.md)
- [配置持久化根因与修复计划](docs/CONFIG_PERSISTENCE_ROOT_CAUSE.md)
- [最初的可行性判断与计划（保留历史记录）](docs/REVERSE_ENGINEERING_PLAN.md)

## 仓库结构

```text
.
├─ README.md
├─ LICENSE                         # 仅覆盖本仓库原创文档、工具；不覆盖反编译摘录
├─ NOTICE.md                       # 权利归属、无关联声明与风险说明
├─ docs/
│  ├─ DECOMPILATION_RESULTS.md     # 恢复过程、哈希、字段/方法映射
│  ├─ BUG_ANALYSIS_AND_FIX_PLAN.md # 两个模块的 bug 根因与修复路线
│  ├─ ACTION_RANGE_FIX.md          # 技能距离阈值修复记录与 IL 验证
│  ├─ CONFIG_PERSISTENCE_ROOT_CAUSE.md # 重启后功能关闭的根因与修复计划
│  └─ REVERSE_ENGINEERING_PLAN.md  # 初始计划
├─ decompiled/
│  ├─ README.md
│  └─ SamplePlugin/Hook/
│     ├─ ActionRangeHook.cs        # 技能距离（控制流仍平坦化）
│     ├─ NetRe.cs                  # 移动读条核心
│     └─ CastHook.cs               # 读条时长缩减相关；不是移动读条
├─ references/
│  └─ musicyyin-port/              # 第三方 MIT 移植参考，附原 LICENSE
│     ├─ IChingMovingCastService.cs
│     ├─ IChingCombatService.cs
│     ├─ IChingPort.md
│     └─ LICENSE
└─ tools/
   └─ RuntimeRecovery/             # .NET 10 运行时恢复/探针工具
      ├─ Program.cs
      ├─ RuntimeRecovery.csproj
      └─ README.md
```

原始 DLL、依赖 DLL、恢复后的 DLL、内存快照和大量中间试跑结果均被 `.gitignore` 排除，**不会随仓库公开**。

## 复现反编译

需要：

- Windows x64；
- .NET 10 SDK；
- 一份你合法持有的 I-Ching-GL 0.1.6.6 插件目录；
- 对应版本 XIVLauncherCN / Dalamud 的 Hooks 运行时目录（例如 `%APPDATA%\XIVLauncherCN\addon\Hooks\dev`）。

在仓库根目录执行：

```powershell
dotnet build tools/RuntimeRecovery/RuntimeRecovery.csproj -c Release

# 先把原始插件目录复制到 work\ 下，绝不要直接对游戏目录运行
dotnet tools/RuntimeRecovery/bin/Release/net10.0-windows/RuntimeRecovery.dll `
  .\work\I-Ching-GL\I-Ching-GL.dll `
  .\work\recovered `
  "$env:APPDATA\XIVLauncherCN\addon\Hooks\dev"
```

工具会在输出目录生成 `I-Ching-GL.recovered.dll`、前后内存快照与恢复报告。随后可用 ILSpy 或 dnSpy 打开恢复后的 DLL。预期恢复后 SHA-256 为 `130D1F94CC6EBE99F026DC568686F713B32CB35ADDEB1EA1047D876C71DF2BD4`（同一输入与运行时环境下）。

> **安全提示：** 恢复工具会在独立进程中执行被分析程序集的保护器初始化代码。只应对副本运行，并在隔离环境/测试账号中操作。详见 [工具说明](tools/RuntimeRecovery/README.md)。

## 修复路线摘要

1. **技能距离：** 将阈值从 `2f` 改为 `3f`（可读语义为 `if (Bonus > 3f) +3f; else +Bonus`），保留敌对技能/位移技能/跳过 ID 过滤，并验证 `2` 实际就是 `+2`。
2. **移动读条：**
   - 先将移动读条重写为自动随配置启停的独立服务，不再依赖原插件的隐藏管理命令/对象生命周期；
   - 保留 MusicYYin 移植版已验证的发送包签名和两个位置 opcode 扫描；
   - 在其上增加 `Suppressing → Flushing → Release` 状态机：记录被吞的位置包，读条结束后主动补发最终位置，在同步完成前队列化下一个 `ActionRequest`；
   - 加超时、回退、日志与边界测试，避免永久卡技能或把不同步推迟到更后面的技能。

首版目标是“下一发不会被上一发延迟的位置包打断”，允许短暂动作排队；暂不承诺“最后 0.8 秒完全无缝自由移动”。

**配置持久化：** 所有用户开关需迁入版本化的持久化设置对象；启动时从旧 `ConfigurationToSave` 迁移，修改即时保存，重启后恢复。详见上面的配置持久化文档。

## 第三方参考

公开的 [MusicYYin/DalamudPlugins PR #42](https://github.com/MusicYYin/DalamudPlugins/pull/42) 是 I-Ching 0.1.6.6 部分功能的第三方 MIT 移植，被保存在 `references/musicyyin-port/` 中用于交叉验证。它不是原作者源码，且其判定细节与原二进制有差异，使用前请阅读其自己的说明。

## 许可证与免责声明

- 本仓库原创的文档、构建脚本与恢复工具采用 MIT 许可，见 [LICENSE](LICENSE)。
- `decompiled/` 中的反编译摘录来自原插件二进制，相关权利属于原作者；本仓库不主张对其拥有版权，也不保证再分发许可。详见 [NOTICE.md](NOTICE.md)。
- `references/musicyyin-port/` 适用其目录内的 MIT 许可证与版权声明。
- 本项目与 Siren、Square Enix、XIVLauncherCN / Dalamud 项目均无关联。修改插件或使用网络层功能可能违反游戏服务条款、造成回拉/掉线或账号风险；请自行评估，仅用于你有权分析的环境。

## 状态

研究阶段（2026-12-25）。尚未发布可安装的修复版本；欢迎围绕根因验证、干净的最小插件实现、发包同步状态机和回归测试继续推进。
