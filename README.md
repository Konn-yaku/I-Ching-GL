# I-Ching-GL 逆向研究与最小修复插件

本仓库记录了对 FF14 Dalamud 插件 **I-Ching-GL 0.1.6.6** 的逆向分析、运行时解保护工具、问题根因，以及一个**只用干净源码重写的独立最小插件**。

> **重要范围说明**
>
> - 这个仓库里的新插件**只包含两个功能模块**：**战斗 → 技能距离**、**移动 → 移动读条**。
> - 它**不是**原 I-Ching-GL 的完整重实现，也不是原作者的官方修复版。原插件的其余功能（其他战斗/移动辅助、钓鱼动画、雷达透视、包体管理等）都没有包含在新插件里，也不会因为安装新插件而恢复。
> - 只保留这两个模块是因为需求从一开始就限定为这两项，而且原插件的完整源码不可得、原 DLL 受 Agile.NET / CliSecure 保护；把全部平坦化反编译结果重新做成可编译工程成本高且不稳妥。
> - 新插件是依据逆向分析、恢复后的方法语义和公开 MIT 移植代码重新编写的干净实现；它不链接、不加载、也不包含原插件受保护的二进制代码。
> - 目前提供的是**实验候选包**，尚未在游戏内验证。游戏内验证由使用者本人进行。
> - 仓库和分析工作没有修改、也不会修改已经安装的 I-Ching-GL 插件目录。

## 现在可以直接拿到什么

当前可安装候选包：

- [dist/I-Ching-GL-Fix/I-Ching-GL-Fix.dll](dist/I-Ching-GL-Fix/I-Ching-GL-Fix.dll)
- [dist/I-Ching-GL-Fix/I-Ching-GL-Fix.json](dist/I-Ching-GL-Fix/I-Ching-GL-Fix.json)
- [dist/I-Ching-GL-Fix/I-Ching-GL-Fix.deps.json](dist/I-Ching-GL-Fix/I-Ching-GL-Fix.deps.json)
- [dist/I-Ching-GL-Fix-0.1.0.0.zip](dist/I-Ching-GL-Fix-0.1.0.0.zip)（整包）

插件身份：

- 显示名称：`I-Ching-GL Fix`
- `InternalName`：`I-Ching-GL-Fix`
- 版本：`0.1.0.0`
- 目标 API Level：15（.NET 10 / x64）

**安装前必须由你本人确认：**先在 Dalamud 中禁用原 I-Ching-GL，再把本包复制到单独的本地插件目录；两个插件不能同时启用，否则会重复安装同一个原生 Hook。不要用本包覆盖已安装的原版 DLL。详细步骤见下文及包内 `README.txt`。

按约定，本包先使用独立的 `I-Ching-GL-Fix` 身份，方便随时回滚。你验证通过后，如果需要同名 `I-Ching-GL` 替换包，可以再另行构建并处理旧配置迁移；在该验证完成前不会生成或安装同名替换包。

## 实际完成的事情

### 1. 逆向与运行时恢复（研究部分）

- 对原插件 `I-Ching-GL.dll`（SHA-256 `DA648072A2CE0856B4884A332EFAC063FC8F0E03236D7D4DBC9334BF0B2A2AA8`）做了可行性检查与反编译。
- 确认它是 .NET 10 / x64 的 IL-only 程序集；方法体被 Agile.NET/CliSecure 加密，静态反编译只能看到无效方法体。
- 编写了隔离的 .NET 10 运行时恢复工具，执行保护器自己的模块初始化器，把解密后的方法体/元数据写回 DLL 副本，得到了可由 ILSpy 完整解析的恢复 DLL。
- 定位了两个功能的具体实现字段与 Hook，以及这些问题：
  - 技能距离把 `>= 2.0f` 的配置固定覆盖成 `+3.0f`；
  - 移动读条原先依赖手动创建 `NetRe`，仅改 UI 配置不会安装发送包 Hook；
  - 旧的移动读条只按本地读条时间吞位置包，没有读条结束后的位置同步或下一发动作排队；
  - 重启后设置丢失是因为主设置 `Configuration` 从未持久化，只有 `ConfigurationToSave` 被保存。

### 2. 最小修复插件（实际交付功能）

只做了以下功能，且全部是重新编写的源码：

- **技能距离**
  - 启用后，在原有技能筛选条件满足时，返回 `原始距离 + 配置额外值`。
  - 修正后的语义：`Bonus` 为 `0–3` 时按配置值生效；当 `Bonus > 3` 时封顶为 `+3`。设置 `+2` 的返回值就是 `+2`。
- **移动读条**
  - 不再依赖原 `NetRe` 的手动生命周期；插件加载后自动安装 Hook，勾选启用即生效。
  - 使用与公开移植相同的发送包签名及普通/战斗位置 opcode 扫描。
  - 本地读条剩余时间进入窗口时，暂不发送位置包；检测到旧读条结束（包括直接进入下一发读条的情况）后恢复位置包发送。
  - 通过 `UseAction` Hook 短暂排队下一发动作请求，等待至少一个恢复后的位置包发出并经过 100ms 最小同步窗口（最长 500ms 超时），再放行；没有发生位移吞包时不增加延迟。
- **独立版本化设置**
  - 新增 `UserSettingsData` / `PluginConfiguration` DTO，实现 `IPluginConfiguration`。
  - 只保存 `Version`、`ActionRangeEnabled`、`ActionRangeBonus`、`MovingCastEnabled`、`MovingCastWindow`。
  - 修改设置时立即调用 `SavePluginConfig` 保存；新 `InternalName` 使用独立配置文件，避免旧 `ConfigurationToSave` 的 `$type` 冲突。
  - 默认两个功能均为关闭，首次启用后重启仍保持启用和数值。

#### 为什么仍然没有“原插件全部功能”

- 我们的目标范围只有技能距离和移动读条；其他模块没有重新实现。
- 新插件和原插件不是同一个代码库、不是同一份 UI，也不复用原插件的其他 Hook。
- 把本插件当“精简版 I-Ching-GL Fix”理解更准确；不要把它当成完整替代原插件的所有功能。

### 3. 已做的验证与未做的验证

已完成（离线）：

- `dotnet build -c Release` 0 警告 0 错误。
- 纯逻辑测试全部通过（37 项）：技能距离公式（含 `+2` 不再变 `+3`）、配置序列化与校验、移动读条窗口判定。
- ILSpy 完整项目反编译编译产物，无无效 IL。
- 清单 JSON 与 DLL 版本/InternalName 一致性检查由打包脚本执行。

**未完成、必须由你验证：**

- 没有在游戏进程内安装该插件，没有连接 FF14，没有在游戏内验证技能距离、读条行为或任何 Hook 是否稳定。
- 移动读条的位置同步与动作排队属于实验性时序，仍可能出现拉回、动作延迟、技能丢失或断线风险；请先在可控环境/测试账号验证。

## 安装与使用

先确保原 I-Ching-GL 处于禁用状态（不要删除原目录，也不要修改其 DLL）。然后将 `dist/I-Ching-GL-Fix` 目录复制到你的本地插件目录，重新加载/重启后启用 **I-Ching-GL Fix**。插件加载后：

- 在游戏聊天框输入 `/iching-fix` 打开设置窗口；
- 勾选“启用技能距离”，设置额外距离（例如 `2`）；
- 勾选“启用移动读条”，设置读条窗口（默认 `0.8` 秒）；
- 修改完成后配置会自动保存到新的 Dalamud 配置文件：`%APPDATA%\XIVLauncherCN\pluginConfigs\I-Ching-GL-Fix.json`。
- 重启游戏后再次打开设置窗口，确认勾选状态和数值已恢复。

**验证建议顺序：**

1. 禁用原版后仅启用本插件，确认插件列表和 xllog 加载成功。
2. 技能距离设置 `+2`，验证目标技能的实际距离确实是 `+2`；设置 `+4`，验证封顶 `+3`。
3. 移动读条先测试单次读条：末尾移动时应可继续读条，读条结束后角色位置应在短时间内同步到服务器位置。
4. 再测试连续两次读条跨边界移动：观察下一发是否还会在刚开始时被移动打断。
5. 修改设置后退出并重启，确认设置不回到关闭状态。
6. 如果出现 Hook 安装失败、回拉、断线或技能卡住，请附上 xllog、设置文件与本插件版本反馈；不要同时启用原版。

## 仓库结构

```text
.
├─ README.md
├─ LICENSE                         # 仅覆盖原创文档、工具和新插件源码；不覆盖反编译摘录
├─ NOTICE.md                       # 权利归属、无关联声明与风险说明
├─ src/
│  ├─ IChingGL.Fix.Core/           # 纯逻辑与 DTO（可单元测试，不依赖 Dalamud）
│  └─ IChingGL.Fix/                # 最小 Dalamud 插件（技能距离、移动读条、设置窗口）
├─ tests/
│  └─ IChingGL.Fix.Core.Tests/     # 无第三方测试框架的离线检查（37 项）
├─ scripts/
│  └─ package.ps1                  # 构建、校验并生成 dist/、zip、SHA256SUMS
├─ dist/
│  ├─ I-Ching-GL-Fix/              # 可安装候选：dll、插件 JSON、deps.json、README、许可证
│  └─ I-Ching-GL-Fix-0.1.0.0.zip
├─ decompiled/
│  ├─ README.md
│  └─ SamplePlugin/Hook/
│     ├─ ActionRangeHook.cs        # 修复前的原版反编译摘录（未修改）
│     ├─ NetRe.cs                  # 修复前的原版移动读条摘录
│     └─ CastHook.cs               # 原版读条时长缩减 Hook（不是移动读条）
├─ references/
│  └─ musicyyin-port/              # 公开 MIT 移植参考，附原许可证
├─ tools/
│  └─ RuntimeRecovery/             # .NET 10 运行时恢复/探针工具
└─ docs/
   ├─ DECOMPILATION_RESULTS.md     # 恢复过程、哈希、字段/方法映射
   ├─ BUG_ANALYSIS_AND_FIX_PLAN.md # 原版两个模块的根因与修复路线
   ├─ ACTION_RANGE_FIX.md          # 技能距离阈值修复记录与 IL 验证
   ├─ CONFIG_PERSISTENCE_ROOT_CAUSE.md # 重启后设置丢失的根因与修复计划
   └─ REVERSE_ENGINEERING_PLAN.md  # 最初的可行性计划
```

原 DLL、依赖 DLL、恢复后的 DLL、内存快照与大量中间试跑结果被 `.gitignore` 排除，不会随仓库公开。`dist/` 里的 DLL 是本次重新编译的新插件，不是原插件或恢复后的原 DLL。

## 构建与测试

环境：Windows x64、.NET 10 SDK、已安装的 Dalamud API 15 运行时（`Dalamud.NET.Sdk/15.0.0` 已在本地 NuGet 缓存）。在本机构建时 SDK 会从 XIVLauncherCN 的 Hooks 目录定位 Dalamud 引用。

```powershell
# 纯逻辑测试
dotnet run --project tests/IChingGL.Fix.Core.Tests/IChingGL.Fix.Core.Tests.csproj -c Release

# 构建插件
dotnet build src/IChingGL.Fix/IChingGL.Fix.csproj -c Release

# 生成 dist/、zip 和 SHA256SUMS
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/package.ps1
```

本次构建的插件版本为 `0.1.0.0`；其 `dist` 产物及校验值见 `dist/I-Ching-GL-Fix/SHA256SUMS.txt`。GitHub 仓库不包含原插件二进制；`decompiled/` 只是分析摘录。要复现反编译研究，请使用自己的合法插件副本和 `tools/RuntimeRecovery`。

## 第三方参考与许可证

- 公开的 [MusicYYin/DalamudPlugins PR #42](https://github.com/MusicYYin/DalamudPlugins/pull/42) 是 I-Ching 0.1.6.6 部分功能的第三方 MIT 移植；其相关文件和许可证保存在 `references/musicyyin-port/`。它被用来核对移动读条语义，不是原插件源码。
- 本仓库原创的文档、构建脚本、恢复工具和新插件源码采用 MIT 许可，见 [LICENSE](LICENSE)。`decompiled/` 的反编译摘录来自原插件二进制，不适用根目录 MIT 许可，详见 [NOTICE.md](NOTICE.md)。
- 本项目与 Siren、Square Enix、XIVLauncherCN / Dalamud 项目无关联。修改插件或使用网络层行为可能违反游戏服务条款，或导致回拉、掉线、账号风险；请自行评估。

## 状态

2026-12-25：研究分析、运行时恢复、独立最小修复插件源码、离线测试与候选包均已完成。**候选包待用户游戏内验证；尚未在游戏内测试。**
