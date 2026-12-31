# I-Ching-GL 逆向研究与最小修复插件

本仓库记录了对 FF14 Dalamud 插件 **I-Ching-GL 0.1.6.6** 的逆向分析、运行时解保护工具、问题根因，以及一个**只用干净源码重写的独立最小插件**。

> **重要范围说明**
>
> - 这个仓库里的新插件**只包含两个功能模块**：**战斗 → 技能距离**、**移动 → 移动读条**。
> - 它**不是**原 I-Ching-GL 的完整重实现，也不是原作者的官方修复版。原插件的其余功能（其他战斗/移动辅助、钓鱼动画、雷达透视、包体管理等）都没有包含在新插件里，也不会因为安装新插件而恢复。
> - 只保留这两个模块是因为需求从一开始就限定为这两项，而且原插件的完整源码不可得、原 DLL 受 Agile.NET / CliSecure 保护；把全部平坦化反编译结果重新做成可编译工程成本高且不稳妥。
> - 新插件是依据逆向分析、恢复后的方法语义和公开 MIT 移植代码重新编写的干净实现；它不链接、不加载、也不包含原插件受保护的二进制代码。
> - 当前版本为 `0.1.4.4`，在 0.1.4.3 基础上修复已确认的**面向夹角**问题：窗口内发送的 rotation 不再用客户端 rotation（移动时是移动方向），而改为从冻结 anchor 位置指向目标的方向 `atan2(target.x-anchor.x, target.z-anchor.z)`（0x1D2 同时写 interpolateRotation）；无目标时回退 live rotation。0.1.4.3 的诊断已确认：提前取消时最大夹角 82.4°/96.3°，走到安全值时最大 53.8–66.3°，距离未变。0.1.4.3 只增加了移动施法几何诊断日志（不改冻结/补发/发包逻辑），每轮记录 anchor/live/target 位置、距离、rotation 与 anchor→target 方向夹角。0.1.4.2 在 `0.1.4.1` 基础上修正 anchor 来源：0.1.4.1 仍用窗口内首个被拦截包当 anchor，而日志显示该包已经是玩家开始移动后的状态（位置和动画/flags 都已移动），所以启用“保留实时朝向”后仍在 41–85ms 内被取消。0.1.4.2 记录**窗口前最后一个正常转发的位置包**作为 anchor（服务器已知的静止状态），窗口内补丁包以它为底、只覆盖 live 的 rotation；没有可用上一状态时退回 0.1.3.2 的整包丢弃。0.1.4.0 的核心目标不变：窗口内不再整包丢弃，而是**冻结状态、保留实时的 rotation（朝向）**再转发；`MovingCastPreserveFacing` 默认开启，关闭可回退到 0.1.3.2 的整包丢弃行为。`0.1.3.2` 修复“移动后提前停下，服务器仍停在原地”的位置不同步：移动读条拦截期间保存最新位置包，在离开拦截窗口时补发。`0.1.3.1` 修复开发插件警告“未注册主界面回调”：同时注册 `UiBuilder.OpenMainUi`。用户已验证 `0.1.0.0` 的技能距离与持久化、`0.1.1.0` 的移动读条基本功能和数值直接输入；`0.1.2.0` 的连发炽炎中断问题在 `0.1.3.0` 由“可调安全恢复值 + 提前恢复发包”方案解决。用户已确认 `0.1.3.0` 在默认安全值 `0.4` 下可以正常使用；其他参数组合和极端网络情况未逐一验证。游戏内验证由使用者本人进行。
> - 仓库和分析工作没有修改、也不会修改已经安装的 I-Ching-GL 插件目录。

## 现在可以直接拿到什么

当前可安装候选包：

- [dist/I-Ching-GL-Fix/I-Ching-GL-Fix.dll](dist/I-Ching-GL-Fix/I-Ching-GL-Fix.dll)
- [dist/I-Ching-GL-Fix/I-Ching-GL-Fix.json](dist/I-Ching-GL-Fix/I-Ching-GL-Fix.json)
- [dist/I-Ching-GL-Fix/I-Ching-GL-Fix.deps.json](dist/I-Ching-GL-Fix/I-Ching-GL-Fix.deps.json)
- [dist/I-Ching-GL-Fix-0.1.4.4.zip](dist/I-Ching-GL-Fix-0.1.4.4.zip)（整包）
- [dist/I-Ching-GL-Fix-0.1.3.2.zip](dist/I-Ching-GL-Fix-0.1.3.2.zip)（回退用旧包，非当前版本）

插件身份：

- 显示名称：`I-Ching-GL Fix`
- `InternalName`：`I-Ching-GL-Fix`
- 版本：`0.1.4.4`（`0.1.0.0`、`0.1.1.0`、`0.1.2.0`、`0.1.3.0`、`0.1.3.1`、`0.1.3.2`、`0.1.4.0`、`0.1.4.1`、`0.1.4.2`、`0.1.4.3` 是历史构建，不再作为当前包）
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
  - `0.1.0.0` 首次测试时沿用公开移植的短签名扫描 normal opcode；当前客户端该短签名有两个匹配，`ScanText` 返回错误的一个，导致移动读条初始化时直接关闭。`0.1.1.0` 改为唯一的 normal 函数入口长签名，并从 `+82` 读取 opcode；combat 使用唯一长签名从 `+81` 读取。详见[移动读条签名修复记录](docs/MOVING_CAST_SIGNATURE_FIX.md)。
  - 本地读条剩余时间进入窗口时，暂不发送位置包；检测到旧读条结束（包括直接进入下一发读条的情况）后恢复位置包发送。
  - `0.1.1.0/0.1.2.0` 曾使用 `UseAction` Hook 暂存并重放下一发动作。用户测试 `0.1.2.0` 后连发炽炎仍会中断；最新日志显示动作到达时旧读条已结束，插件等待一个未出现的转发位置包，约 0.5 秒后才超时重放。
  - `0.1.3.0` 采用“提前恢复发包”的方案：新增可调安全值 `MovingCastResumeGuard`（默认 `0.4s`）；只拦截 `安全值 < 剩余读条 <= 窗口` 的位置包，剩余时间到达安全值后恢复游戏原生发包。现已移除 `UseAction` Hook 和动作暂存/重放逻辑，让游戏原生动作队列处理下一发技能。详见[可调尾段安全恢复值](docs/MOVING_CAST_TAIL_GUARD.md)。
  - `0.1.3.1` 修复开发警告：在保留 `UiBuilder.OpenConfigUi` 的同时注册 `UiBuilder.OpenMainUi` 指向同一个设置窗口，并在 `Dispose` 中反注册。详见[开发警告修复记录](docs/OPENMAINUI_WARNING_FIX.md)。
  - `0.1.3.2` 修复“剩余 2→1 秒移动，1 秒时停下，读条结束后服务器仍认为玩家在移动前原地”：拦截时保存最新位置包和原始发送上下文，在到达安全值、离开拦截窗口或关闭功能时由原始发送路径补发一次。玩家停下后即使客户端不再产生位置包，服务器也能收到最终位置。没有恢复动作暂存/重放。详见[停止移动后的位置补发](docs/MOVING_CAST_POSITION_REPLAY_FIX.md)。
  - `0.1.4.0` 初步修复“读条中 Boss 移出角色正面后，自动转向本来能保住读条，启用移动读条却中断”：`UpdatePositionInstance` / `UpdatePositionHandler` 也携带 rotation，之前整包丢弃让服务器停在旧朝向。做法是窗口内第一包作为冻结位置，后续每包复制实时 rotation 后把 position / interpolatePos 换回冻结位置再发送。新增 `MovingCastPreserveFacing`（默认开启）。**实测回归**：只换坐标时服务器仍按移动取消读条（animation/flags 还是 live 值），详见[0.1.4.1 修正记录](docs/MOVING_CAST_ANIMATION_STATE_FIX.md)。
  - `0.1.4.1` 修复上述回归：补丁包改为以 anchor 整包为底，`rotation` 之外的全部状态（`animationType/animationState/clientAnimationType/headPosition`、Instance `flags`、位置、插值位置）都取 anchor，仅 `rotation/interpolateRotation` 覆盖为 live；live 的 32 字节头保留。**实测仍会中断**：anchor 取的是“首个被拦截包”，而日志显示它已经是开始移动后的状态。详见[0.1.4.2 anchor 来源修正](docs/MOVING_CAST_ANCHOR_SOURCE_FIX.md)。
  - `0.1.4.2` 修正 anchor 来源：记录**窗口前最后一个正常转发位置包**（服务器已知的静止状态）作为 anchor，进入窗口后首包不再覆盖它；正常路径转发成功的包和补发成功的 latest 都会更新这个 lastForwarded 状态；无可用上一状态时退回 0.1.3.2 的整包丢弃。补丁包仍是 live 头 + live rotation + anchor 的其余全部状态。测试 105 项。
  - `0.1.4.3` **只增加几何诊断日志，不改发包/冻结逻辑**：每轮首包和 `TryReplayLatestPositionLocked` 成功后输出 anchor/live/target 位置、位移、`anchor→target` / `live→target` 距离、rotation 与 `anchor→target` 方向夹角，以及本轮最大夹角/最大距离。用来确认 0.30/0.40 下 0.43–0.46s 的提前取消是否角度超限。详见[几何诊断日志](docs/MOVING_CAST_GEOMETRY_DIAGNOSTICS.md)。
  - `0.1.4.4` 根据诊断确认的“面向夹角超限”修复：窗口内发送的 rotation 改为 `atan2(target.x-anchor.x, target.z-anchor.z)`（从冻结 anchor 位置指向目标），0x1D2 同时写 interpolateRotation；无目标/自身目标/重合时回退 live rotation。其余补丁（live 头、anchor 的位置/动画/flags）不变；设置文案改为“冻结位置时保持面向目标”。详见[面向夹角修复计划](docs/MOVING_CAST_ANCHOR_FACING_FIX_PLAN.md)。测试 144 项。
- **独立版本化设置**
  - 新增 `UserSettingsData` / `PluginConfiguration` DTO，实现 `IPluginConfiguration`。
  - 只保存 `Version`、`ActionRangeEnabled`、`ActionRangeBonus`、`MovingCastEnabled`、`MovingCastWindow`、`MovingCastResumeGuard`、`MovingCastPreserveFacing`。
  - 修改设置时立即调用 `SavePluginConfig` 保存；新 `InternalName` 使用独立配置文件，避免旧 `ConfigurationToSave` 的 `$type` 冲突。
  - 默认两个功能均为关闭，首次启用后重启仍保持启用和数值。
  - 设置窗口中的两个数值都同时提供拖动条和 `InputFloat` 直接输入，输入提交或失去焦点时保存。

#### 为什么仍然没有“原插件全部功能”

- 我们的目标范围只有技能距离和移动读条；其他模块没有重新实现。
- 新插件和原插件不是同一个代码库、不是同一份 UI，也不复用原插件的其他 Hook。
- 把本插件当“精简版 I-Ching-GL Fix”理解更准确；不要把它当成完整替代原插件的所有功能。

### 3. 已做的验证与未做的验证

已完成（离线）：

- `dotnet build -c Release` 0 警告 0 错误。
- 纯逻辑测试全部通过（144 项）：技能距离公式（含 `+2` 不再变 `+3`）、配置序列化与校验、可调安全值的 `(安全值, 窗口]` 边界、v1→v2→v3 迁移、位置包缓存与补发状态、last-forwarded anchor 语义、anchor 完整状态冻结+实时 rotation 补丁的字节布局、几何诊断的位置解码/方向角/夹角/距离、anchor→target 朝向写入等。
- ILSpy 完整项目反编译编译产物，无无效 IL。
- 清单 JSON 与 DLL 版本/InternalName 一致性检查由打包脚本执行。

**用户已做的首次游戏内验证（0.1.0.0）：**

- 技能距离延长正常（用户确认）。
- 设置在重新打开游戏后可以持续保存（用户确认）。
- 移动读条完全不生效。用户提供的 Dalamud 日志显示：`未能确认当前客户端的移动包编号，移动读条将保持关闭。` 日志定位和修复见[移动读条签名修复记录](docs/MOVING_CAST_SIGNATURE_FIX.md)。

**用户后续游戏内验证（0.1.1.0）：**

- 移动读条已修复并可以正常使用（用户确认）。
- 拖动条和直接输入框都正常（用户确认）。
- 黑魔法师连发炽炎时，下一发炽炎仍会偶发被中断。日志显示位置包已正常拦截/恢复，定位为动作请求暂存开始得太晚，详见[连发动作排队时机修复](docs/MOVING_CAST_ACTION_QUEUE_FIX.md)。

**用户后续游戏内验证（0.1.2.0）：**

- 连发炽炎仍会出现下一发被中断（用户确认）。
- 日志显示动作请求暂存时 `dirtyPosition=False、flushPending=True`，随后 500ms 没有观察到转发的位置包而超时，再重放动作；即继续等待读条结束后的位置包并不适合实际滑步时序。相关分析与新方案见[可调尾段安全恢复值](docs/MOVING_CAST_TAIL_GUARD.md)。

**用户已做的后续游戏内验证（0.1.3.0）：**

- 用户确认 `0.1.3.0` 以及默认安全值 `0.4s` 没有问题，可以正常使用（包括连发炽炎不再被中断）。
- 安全值的 0.4 秒经验值不是协议保证；其他安全值（如 0.3/0.5）、高延迟或丢包场景尚未逐一验证。

**0.1.3.1 的验证状态：** 仅增加 `OpenMainUi` 订阅/反订阅，未更改 Hook、DTO 或游戏内行为；离线构建和 52 项测试通过。开发警告是否消失、从插件库远程安装后的主界面入口是否正常仍需用户在游戏内确认。

**0.1.3.2 的验证状态：** 修复用户报告的“移动后提前停下，服务器位置不更新”问题；离线构建与 65 项测试通过。游戏内停止位置、范围伤害判定和补发时序仍需用户测试确认。

**0.1.4.0 的验证状态：已实测为回归版本。** 启用“保留实时朝向”时移动读条失效；日志显示 `opcode=321` 的轮次在开始拦截后 52–104ms（剩余 0.39–0.80s）就被取消，关闭开关则回到 0.1.3.2 的正常行为。离线 97 项测试通过，但测试只断言了位置与 rotation，没有覆盖 animation/flags 被保活的问题。详见[0.1.4.1 修正记录](docs/MOVING_CAST_ANIMATION_STATE_FIX.md)。

**0.1.4.1 的验证状态：已实测仍会中断。** 启用“保留实时朝向”的 5 轮 `opcode=321` 都只在开始拦截后 41–85ms（剩余约 0.63–0.67s）就恢复，关闭开关则正常到 0.30s；原因是 anchor 取了已经是移动状态的首个被拦截包。

**0.1.4.2 的验证状态：部分有效，但未消除残留。** 已实测：`0.30` 时 17 轮有 10 轮提前结束（约 0.40–0.45s）；`0.40` 时 9 轮有 3 轮提前结束（约 0.43–0.46s）；`0.50` 时 6 轮都在 0.50s 恢复，但恢复后仍中断。结论：调安全值只能降低概率，不能根除；残留与“服务器按冻结位置做面向/距离几何判定”一致。

**0.1.4.3 的验证状态：已实测确认问题。** 安全值 0.40 的 6 轮诊断：提前取消两轮最大夹角 82.4°/96.3°，走到安全值的轮次最大 53.8–66.3°；成功轮次位移更大、距离未变 → 确认是**面向夹角超限**，不是距离。

**0.1.4.4 的验证状态：用户已确认通过。** 按“anchor→目标方向覆盖 rotation”修复；离线构建 0 警告 0 错误、144 项测试通过。用户实测确认：安全值 `0.40` 和 `0.30` 两种设置下均正常，不再出现约 0.45s 的提前中断。

## 安装与使用

本插件已收录到 [Konn-yaku/DalamudPlugins](https://github.com/Konn-yaku/DalamudPlugins) 自定义插件仓库：在 `/xlsettings` 的「实验性」→「自定义插件仓库」添加 `https://raw.githubusercontent.com/Konn-yaku/DalamudPlugins/main/pluginmaster.json`，保存后在 `/xlplugins` 搜索 **I-Ching-GL Fix** 即可安装。也可以直接使用上面的 GitHub Release 压缩包。无论哪种安装方式，都必须先禁用原 I-Ching-GL。

先确保原 I-Ching-GL 处于禁用状态（不要删除原目录，也不要修改其 DLL）。然后将 `dist/I-Ching-GL-Fix` 目录复制到你的本地插件目录，重新加载/重启后启用 **I-Ching-GL Fix**。插件加载后：

- 在游戏聊天框输入 `/iching-fix` 打开设置窗口；
- 勾选“启用技能距离”，设置额外距离（例如 `2`）；可以拖动滑条，也可以在“直接输入技能距离”框中输入数值后按 Enter 或点击别处提交；
- 勾选“启用移动读条”，设置读条窗口（默认 `0.8` 秒）和“读条结束前恢复发包的安全值”（默认 `0.40` 秒）；两个数值都支持拖动条和直接输入；“冻结位置时保留实时朝向（推荐）”默认勾选；界面会显示实际冻结区间 `(安全值, 窗口]`，安全值不小于窗口时会提示不会冻结任何位置包；
- 修改完成后配置会自动保存到新的 Dalamud 配置文件：`%APPDATA%\XIVLauncherCN\pluginConfigs\I-Ching-GL-Fix.json`。
- 重启游戏后再次打开设置窗口，确认勾选状态和数值已恢复。

**验证建议顺序：**

1. 禁用原版后仅启用本插件，确认插件列表和 xllog 加载成功。
2. 技能距离设置 `+2`，验证目标技能的实际距离确实是 `+2`；设置 `+4`，验证封顶 `+3`。
3. 移动读条保持 `保留实时朝向` 开、窗口 `1.00` 秒、安全值 `0.30` 秒：读条中让 Boss 移动到角色正面视野之外，角色自动转向；期望读条不中断。日志应出现“开始拦截…保留实时朝向=开”，恢复时出现“保留实时朝向转发 N 个”。
4. 对照验证：关掉“冻结位置时保留实时朝向”应回到 0.1.3.2 的整包丢弃行为；或把安全值设为等于窗口（不冻结任何包）确认不中断。之后记得改回。
5. 复测 0.1.3.2 的位置同步：剩余约 2→1 秒移动、1 秒时停下；读条结束后服务器位置应是新位置，不再吃旧位置 AOE。
6. 连续两到三发读条技能跨边界移动，确认下一发不再被中断（0.1.3.0 行为）。
7. 修改设置后退出并重启，确认设置不回到关闭状态，且 `MovingCastResumeGuard` / `MovingCastPreserveFacing` 字段保存成功（设置版本 v3）。
8. 如果出现 Hook 安装失败、回拉、断线或技能卡住，请附上 xllog、设置文件与本插件版本反馈；不要同时启用原版。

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
│  └─ IChingGL.Fix.Core.Tests/     # 无第三方测试框架的离线检查（144 项）
├─ scripts/
│  └─ package.ps1                  # 构建、校验并生成 dist/、zip、SHA256SUMS
├─ dist/
│  ├─ I-Ching-GL-Fix/              # 可安装候选：dll、插件 JSON、deps.json、README、许可证
│  └─ I-Ching-GL-Fix-0.1.4.4.zip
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
   ├─ MOVING_CAST_SIGNATURE_FIX.md # 0.1.0.0 移动读条失败日志、签名与 opcode 修复
   ├─ MOVING_CAST_ACTION_QUEUE_FIX.md # 0.1.1.0 连发炽炎中断的动作排队时机修复
   ├─ MOVING_CAST_TAIL_GUARD.md     # 0.1.3.0 可调安全恢复值、移除动作排队
   ├─ OPENMAINUI_WARNING_FIX.md      # 0.1.3.1 开发插件主界面回调警告修复
   ├─ MOVING_CAST_POSITION_REPLAY_FIX.md # 0.1.3.2 停止移动后的最后位置包补发
   ├─ MOVING_CAST_FACING_ROTATION_ANALYSIS.md # 读条时 Boss 移动导致中断的朝向/rotation 发包分析
   ├─ MOVING_CAST_ROTATION_PRESERVE_PLAN.md # 0.1.4.0 更新方案：冻结位置时保留实时朝向（已实施）
   ├─ MOVING_CAST_ANIMATION_STATE_FIX.md # 0.1.4.1 修正：只冻结坐标仍会被判定为移动
   ├─ MOVING_CAST_ANCHOR_SOURCE_FIX.md # 0.1.4.2 修正：anchor 要取窗口前最后一个正常转发的包
   ├─ MOVING_CAST_GEOMETRY_RESIDUAL_ANALYSIS.md # 0.1.4.2 后约 0.45s 中断的日志与几何判断
   ├─ MOVING_CAST_GEOMETRY_DIAGNOSTICS.md # 0.1.4.3 几何诊断日志字段与读法
   ├─ MOVING_CAST_ANCHOR_FACING_FIX_PLAN.md # 0.1.4.4 修复：用 anchor→目标方向作为发送 rotation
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

本次构建的插件版本为 `0.1.4.4`；其 `dist` 产物及校验值见 `dist/I-Ching-GL-Fix/SHA256SUMS.txt`。GitHub 仓库不包含原插件二进制；`decompiled/` 只是分析摘录。要复现反编译研究，请使用自己的合法插件副本和 `tools/RuntimeRecovery`。

## 第三方参考与许可证

- 公开的 [MusicYYin/DalamudPlugins PR #42](https://github.com/MusicYYin/DalamudPlugins/pull/42) 是 I-Ching 0.1.6.6 部分功能的第三方 MIT 移植；其相关文件和许可证保存在 `references/musicyyin-port/`。它被用来核对移动读条语义，不是原插件源码。
- 本仓库原创的文档、构建脚本、恢复工具和新插件源码采用 MIT 许可，见 [LICENSE](LICENSE)。`decompiled/` 的反编译摘录来自原插件二进制，不适用根目录 MIT 许可，详见 [NOTICE.md](NOTICE.md)。
- 本项目与 Siren、Square Enix、XIVLauncherCN / Dalamud 项目无关联。修改插件或使用网络层行为可能违反游戏服务条款，或导致回拉、掉线、账号风险；请自行评估。

## 状态

2026-12-25：`0.1.0.0` 经用户首次游戏内测试确认技能距离和持久化正常，但移动读条因错误匹配 normal opcode 而关闭；`0.1.1.0` 修复签名和直接输入后，用户确认移动读条与设置界面正常，但连发炽炎下一发仍会被中断；`0.1.2.0` 的动作暂存提前方案经用户测试仍未消除中断。`0.1.3.0` 采纳用户提出的提前恢复发包方案：安全值 `MovingCastResumeGuard` 可调（默认 `0.4s`），只拦截 `(安全值, 窗口]`，并移除 `UseAction` 暂存/重放与 500ms 超时状态机；**用户已确认 `0.1.3.0` 在默认安全值 0.4 下可以正常使用。** `0.1.3.1` 修复开发插件警告“未注册主界面回调”，注册并反注册 `UiBuilder.OpenMainUi`，不改变游戏内行为。

2026-12-26：用户确认退出游戏并完成临时抓包插件 PacketTrace 的清理。随后报告 `0.1.3.1` 的位置不同步：读条剩余约 2→1 秒移动、1 秒时停下，读条结束后服务器仍是移动前的原地并吃到旧位置 AOE。`0.1.3.2` 在拦截时保存最新位置包，在到达安全恢复值/离开窗口时补发，解决停止移动后没有新位置包可放行的问题。**`0.1.3.2` 已发布，等待用户游戏内验证。**

2026-12-31：用户报告读条时 Boss 移动、角色自动转向后，启用移动读条的情况下读条仍会中断。分析认为被拦截的 `UpdatePositionInstance` / `UpdatePositionHandler` 包同时携带 rotation（朝向），整包丢弃会让服务器停在旧朝向，可能在正面视野判定时取消读条；0.1.3.2 的窗口末尾一次性补发不能替代窗口内的连续朝向更新。详见 [读条时 Boss 移动导致中断的朝向/rotation 发包分析](docs/MOVING_CAST_FACING_ROTATION_ANALYSIS.md)。

2026-12-31（同日）：按 [0.1.4.0 更新方案](docs/MOVING_CAST_ROTATION_PRESERVE_PLAN.md) 实施“冻结位置 + 保留实时朝向”：窗口内用 anchor 首包冻结位置，每包复制实时 rotation 后转发，退出窗口仍补发最新真实位置；新增 `MovingCastPreserveFacing`（默认开，DTO v3）。离线构建 0 警告 0 错误、97 项测试通过。0.1.4.0 已打包发布。

2026-12-31（实测后）：0.1.4.0 的实际测试暴露出“只冻结坐标、未冻结 animation/flags”的回归：`opcode=321` 的 11 轮启用“保留实时朝向”中 10 轮在开始拦截后 52–104ms 被取消，关闭开关则正常。`0.1.4.1` 改为 anchor 整包为底、仅覆盖 live rotation；测试 101 项通过，已打包并发到 GitHub Release 和 DalamudPlugins 插件库，等待用户游戏内验证。详见[0.1.4.1 修正记录](docs/MOVING_CAST_ANIMATION_STATE_FIX.md)。

2026-12-31（再次实测后）：0.1.4.1 启用“保留实时朝向”的 5 轮 `opcode=321` 仍都在开始拦截后 41–85ms（剩余约 0.63–0.67s）恢复；关闭开关的两轮正常到 0.30s。日志显示首次拦截一直发生在剩余约 0.68–0.72s 而非 1.00s，首个被拦截包已经是玩家开始移动后的状态。`0.1.4.2` 改为把窗口前最后一个正常转发的包作为 anchor（服务端已知状态）；测试 105 项通过，已构建、发布并更新插件库，等待游戏内验证。

2026-12-31（0.1.4.2 实测）：`0.30` → 10/17 提前结束（约 0.40–0.45s）；`0.40` → 3/9 提前结束（约 0.43–0.46s）；`0.50` → 6 轮都到 0.50s 但恢复后仍中断。安全值只能降低概率，不能根除；残留支持“冻结位置 vs 服务器面向/距离几何”的判断。`0.1.4.3` 只增加几何诊断日志（不改发包逻辑），测试 123 项通过，已发布并更新插件库，等待诊断日志确认夹角。

2026-12-31（0.1.4.3 诊断实测）：安全值 0.40 的 6 轮中，提前取消的两轮最大夹角 82.4°/96.3°，到安全值的轮次最大 53.8–66.3°；成功轮次位移反而更大、距离稳定 6.9–8.9m。确认是**面向夹角超限**而不是距离。`0.1.4.4` 改为窗口内用 anchor→目标方向覆盖发送 rotation（0x1D2 同时写 interpolateRotation），无目标回退 live；测试 144 项通过，已发布并更新插件库，等待游戏内验证。

2026-12-31（用户验证）：用户确认 `0.1.4.4` 在安全值 **0.40 和 0.30** 两种设置下均正常。本次“移动时朝向是移动方向，导致服务器面向夹角超限”的问题已修复。`0.1.4.4` 为当前稳定验证版本。
