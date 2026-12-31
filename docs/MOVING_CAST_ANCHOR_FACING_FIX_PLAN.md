# 0.1.4.4 修复计划：用 anchor 位置计算“服务器看到的面向”

日期：2026-12-31

依据：0.1.4.3 几何诊断（见 [0.1.4.2 后约 0.45 秒中断的分析](MOVING_CAST_GEOMETRY_RESIDUAL_ANALYSIS.md)）与用户确认的正常滑步规则：**允许滑步（约 0.5s）前，玩家必须正面朝向目标；移动时客户端 rotation 是移动方向，不是目标方向**。

状态：**已实施（0.1.4.4），离线测试 144 项通过；用户实测确认安全值 0.40 和 0.30 均正常。**

## 诊断确认的事实

0.1.4.3 在安全值 0.40 的 6 轮 `opcode=321`（目标固定）：

- 提前取消的两轮（非离群点）：最大/末次夹角 **82.4°、96.3°**；
- 走到安全值的轮次：最大夹角 **53.8–66.3°**；
- 成功轮次位移（2.63/2.14/1.84m）大于失败轮次（1.71/1.22m）→ **不是移动距离**；
- 目标位置全程不变，`anchor→target` 6.9–8.9m，与 `live→target` 只差 0–0.24m → **不是距离/射程**；
- 每轮开始时夹角 0.7–0.9°（在目标正面），移动后 `player.Rotation` 越来越偏离 `anchor→target` → **夹角超限**。

另一个单包轮（最大夹角 4.8°、位移 0.02m 就结束）是离群点，不是本机制。

根因：补丁包发送的 rotation 是客户端 rotation（移动时≈移动方向）；服务器的正面判定却用**它自己保存的冻结位置（last-forwarded anchor）→目标**的方向。两者夹角随移动增大，超过服务器阈值就取消读条。

## 修复原则

**窗口内发送的 rotation 不再取客户端 rotation，改取从 anchor 位置指向目标的方向**：

```text
rotation_send = atan2(target.x - anchor.x, target.z - anchor.z)
```

这样服务器用它的 anchor 位置 + 我们发送的 rotation 做面向判定时，目标始终在正前方（理论上夹角≈0°）。其他补丁内容保持 0.1.4.2/0.1.4.3 不变：

- `0x141`：live 的 32 字节头 + 写 `rotation`（+32）+ anchor 的 animation/flags/position；
- `0x1D2`：同上，并把 `rotation`（+32）和 `interpolateRotation`（+36）都写成计算值；
- 位置、动画/flags、last-forwarded anchor、0.1.3.2 latest 补发、安全值逻辑都不动。

## 实现步骤

### 1. Core：计算与写入

`MovingCastGeometry`（0.1.4.3 已有 `BearingRadians`）：

- 新增纯函数 `TryComputeAnchorFacing(Vector3 anchorPos, Vector3 targetPos, out float rotationRadians)`：
  - 用水平面 `atan2(target.x-anchor.x, target.z-anchor.z)`（沿用游戏 `forward=(sin(rot),0,cos(rot))` 约定，已有测试）；
  - 距离过近/为 0（如自身目标）返回 false；
  - 输出必须有限。
- `MovingCastRotationPatch` 新增 `TryWriteRotation(byte[] patched, ushort opcode, uint normalOpcode, uint combatOpcode, float rotationRadians)`：
  - `0x1D2`：写 `+32` 的 rotation 与 `+36` 的 interpolateRotation；
  - `0x141`：写 `+32` 的 rotation；
  - 校验长度/有限值，失败返回 false。

### 2. Service：取目标的实时位置并覆盖 rotation

在窗口内每个被拦截包（`SendPacketDetour` 里）：

```text
anchorPos = MovingCastGeometry.TryReadPosition(anchor, opcode, ...)

if (player.TargetObjectId != 0)                          // 或 CastTargetObjectId
    target = ObjectTable.SearchByEntityId((uint)player.TargetObjectId)
    if (target != null && HorizontalDistance(anchorPos, target.Position) > epsilon)
        facing = atan2(target.Position - anchorPos)
        hasAnchorFacing = true
```

- `TryBuildPatched(...)` 成功后，若 `hasAnchorFacing` 为 true，调用 `TryWriteRotation(patched, opcode, ..., facing)`；
- 若 `hasAnchorFacing` 为 false（无目标、目标等于自己、找不到、长度/浮点异常）**退回 live rotation**，即 0.1.4.2 的现有行为；
- 目标每包实时取，目标切换时下一包即用新目标的方向；
- 计算失败不能影响发包：按现有异常/回退路径处理，绝不让诊断/朝向计算异常导致不发包；
- 不需要新增设置：仍由 `MovingCastPreserveFacing` 开关控制整条“保留实时朝向”路径；关闭时回到 0.1.3.2 的整包丢弃。考虑把设置项说明文案从“保留实时朝向”改成“冻结位置时保持面向目标”。

### 3. 诊断日志（沿用 0.1.4.3 的结构）

- 开始日志区分：
  - `客户端rotation=...°`（`player.Rotation`）
  - `发送rotation=...°`（补偿后的值）
  - `anchor→target方向=...°`
  - `发送夹角=...°`（应为≈0°）
- 结束日志改成以**实际发送的 rotation** 计算：
  - `最大发送夹角`（补偿后应≈0°）；可保留 `最大客户端夹角` 作为对照；
  - 增加 `朝向补偿 N 包 / 回退 live M 包` 计数（可加上回退原因：无目标、目标重合、无效）；
  - 每轮首包和结束各一条，不按每包刷屏。
- 这些日志用于验证：如果补偿后 `发送夹角≈0°` 且不再提前取消，即修复成立。

### 4. 测试（Core 纯逻辑）

现有 123 项必须全过，新增建议：

- `TryWriteRotation`：
  - Instance 的 `+32`、`+36` 都写入给定值，其他字节不动；
  - Handler 的 `+32` 写入给定值，其他字节不动；
  - 未知 opcode/长度不足/NaN 返回 false；
  - 写后长度仍为 72/64。
- `TryComputeAnchorFacing`：
  - 目标在 +Z → 0；目标在 +X → π/2；目标在 -Z → ±π；目标在 -X → ∓π/2；
  - 与 `BearingRadians` 一致；
  - 重合点/近点返回 false。
- 组合：
  - live rotation 是 1.5、anchor 在 (0,0,0)、目标在 (0,0,10)、anchor 的 rotation 是 0.2 → 补丁包在 rotation 上写 0、其它（头、animation、position）仍分别来自 live/anchor；
  - 无目标 → 补丁 rotation 保持 live（回退）。
- 可加一个"服务器视角"断言：补丁 rotation 与 anchor→target 的夹角≈0°（用现有 `AngleDeltaDegrees`）。

### 5. 构建/发布

- 版本 `0.1.4.4`；`scripts/package.ps1` 版本断言；
- 构建 0 warning / 0 error，跑完整测试；
- 更新 README / 发布说明 / 文档；
- git commit、tag `v0.1.4.4`、GitHub Release（zip + SHA256SUMS）、更新 DalamudPlugins `pluginmaster.json`/README 并推送。

## 游戏内验证

设置：窗口 1.00s、**安全值 0.40**、保留实时朝向=开，`opcode=321`。

1. 复现原场景：读条中移动（朝向变成移动方向）时，**不应再在约 0.45s 提前取消**；`仍在读条=True` 到 0.40s 安全值。
2. 看新日志：`发送rotation` ≈ `anchor→target方向`，`发送夹角`≈0°；`最大客户端夹角` 仍可能大，但那是客户端 rotation，不再是发送值。
3. 无目标/自身目标：回退 live rotation，行为与 0.1.4.2 一致。
4. 回归：0.1.3.2 停止位置补发、连发技能、0.1.3.0 安全值边界。
5. 若补偿后仍提前取消：看 `发送夹角` 是否真的≈0°，以及 `目标` 是否移动（客户端目标位置可能滞后服务器目标位置，后续可考虑目标位置预判/提前量）。

## 风险

- **目标位置是客户端的、可能滞后于服务器**：目标静止时没问题；高速移动的目标可能仍有小角度误差。先按当前目标位置做，若还残留，再考虑对目标位置做速度外推。
- **目标切换/无目标**：回退 live rotation，不会让原来能用的场景变坏。
- **服务器可能不只看向量夹角**：诊断数据已排除距离；若补偿后仍失败，再看新日志。
- **其它玩家视角**：服务器可能把玩家可信 rotation 广播成指向目标；这是服务的“面向目标”状态，与正常站桩读条一致，风险可接受。
- 不改窗口/安全值/设置字段，回退只需关闭 `MovingCastPreserveFacing` 或回装旧包。

## 不做的事

- 不新增 Hook，不改 UseAction / 动作队列。
- 不改“冻结位置 / 补发 latest / 安全值”的逻辑。
- 不再把客户端 rotation 当作发送值（仅在无目标时回退用）。
- 不更改历史 `0.1.4.3` 的诊断语义；新语义写进 0.1.4.4 日志与文档。

## 实施结果（0.1.4.4）

- `MovingCastRotationPatch.TryWriteRotation`：按 opcode 覆盖 rotation（Instance 同时写 interpolateRotation），只改对应 4/8 字节；
- `MovingCastGeometry.TryComputeAnchorFacing`：`atan2(target.x-anchor.x, target.z-anchor.z)`，重合/近点返回 false；
- `MovingCastService.TryGetAnchorFacing`：从 anchor 包解位置、按 `player.TargetObjectId` 查目标位置，计算 anchor→target 朝向；目标为自身、找不到目标、重合或异常时返回 false，回退 live rotation；
- 每个被拦截包：`TryBuildPatched` 成功后，若 `TryGetAnchorFacing` 成功，`TryWriteRotation` 覆盖 patched 的 rotation；否则保持 live rotation（0.1.4.2 行为）；
- 诊断日志开始行增加 `发送rotation` / `发送夹角` / `客户端夹角`，结束行改为 `最大发送夹角`、`最大客户端夹角`，并增加 `朝向补偿 N 包 / 回退 live M 包` 计数；
- 设置窗口文案改成“冻结位置时保持面向目标（推荐）”（内部字段名 `MovingCastPreserveFacing` 不变）；
- 测试从 123 增至 144 项（`TryWriteRotation` 两种布局、`TryComputeAnchorFacing`、组合后补丁 rotation 与 anchor→target 夹角≈0 等），全部通过；Release 构建 0 警告 0 错误；
- 版本号、打包脚本、README、包内说明与 release notes 更新。

## 用户验证（2026-12-31）

用户实测确认：`0.1.4.4` 在 **安全值 0.40** 与 **安全值 0.30** 两种设置下均正常，不再出现约 0.45s 的提前中断。本修复关闭。
