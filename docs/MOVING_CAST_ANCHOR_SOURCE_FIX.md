# 0.1.4.2：anchor 要取“最后一个正常转发的包”

日期：2026-12-31

## 0.1.4.1 实测仍然中断

0.1.4.1 已把 rotation 之外的全部状态改用 anchor 首包，但实测仍然中断。21:55:13 重新加载 0.1.4.1 后，日志里的 `opcode=321`：

```text
21:55:28.624 开始拦截：剩余 0.710s，保留实时朝向=开 → 21:55:28.704 恢复（80ms），按时间推算约剩 0.63s
21:55:30.019 开始拦截：剩余 0.714s，保留实时朝向=开 → 21:55:30.060 恢复（41ms），约剩 0.67s
21:55:31.571 开始拦截：剩余 0.715s，保留实时朝向=开 → 21:55:31.628 恢复（57ms），约剩 0.66s
21:55:58.701 开始拦截：剩余 0.676s，保留实时朝向=开 → 21:55:58.743 恢复（42ms），约剩 0.63s
21:56:00.080 开始拦截：剩余 0.723s，保留实时朝向=开 → 21:56:00.165 恢复（85ms），约剩 0.64s

21:56:04.164 开始拦截：剩余 0.729s，保留实时朝向=关 → 21:56:04.605 恢复（441ms），到 0.29s，31 包
21:56:51.153 开始拦截：剩余 1.000s，保留实时朝向=关 → …到 0.30s，25 包
```

`=开` 的 5 轮全部在开始拦截后 41–85ms 被取消，`=关` 两轮都正常到 0.30s。说明 0.1.4.1 “以 anchor 为底、只覆盖 live rotation”的构造方向没有错，错的是 **anchor 选的是哪一个包**。

## 根因：anchor 是“已经开始移动的首包”

`MovingCastPositionBuffer.Record` 在 0.1.4.0/0.1.4.1 中使用第一次被拦截的包作为 `FrozenAnchor`（`frozenAnchor ??= packet`）：

```csharp
public int Record(byte[] packet) { latestPacket = packet; frozenAnchor ??= packet; ... }
```

但日志里所有 `=开` 的轮次，第一次拦截都在剩余 **0.676–0.723s**，不是 1.00s。也就是说从 1.00s 到约 0.72s 客户端没有产生任何位置包；第一包是在玩家开始移动的那一刻才出现的。它已经是移动中的包：

- 位置已经挪了一步；
- `animationType/animationState/jump_state` 已经是走、跑状态。

把它当作“静止模板”后，补丁包对服务器来说仍是“玩家开始移动了”，所以 41–85ms 内被 `CancelCast`。0.1.4.0（用 live 包为底）和 0.1.4.1（用首包为底）都是由同一个错误 anchor 导致的；0.1.3.2 的整包丢弃之所以有效，是因为服务器保留的是**窗口开始前最后收到的那个包**。

## 0.1.4.2 修复

`MovingCastService` 新增两份“最后正常转发状态”：

- `lastForwardedNormal`（0x1D2 / 466）和 `lastForwardedCombat`（0x141 / 321）；
- 任何**正常路径**的位置包（未被窗口拦截）在调用 `Original` 之前复制快照，若发送成功则记为最新的 `lastForwarded`；
- 补发成功（`TryReplayLatestPositionLocked` 的 `sent == true`）后，用补发的 `latest` 更新 `lastForwarded`（真实位置和朝向已经到服务器）；
- 本地玩家不可用时清空两份状态，避免跨区域复用旧坐标；
- 进入窗口的第一包：`positionBuffer.Record(snapshot, GetLastForwardedState(opcode))` → `FrozenAnchor` 是**窗口前最后一个正常转发的包**，不再是首个被拦截包；后续包不能替换它；
- 若没有任何可用的 `lastForwarded`（例如插件刚加载、读条前从未见过位置包），该轮 anchor 为空，补丁不生成，退回 0.1.3.2 的整包丢弃（保证移动读条本身仍可用）；
- 补丁包的构造不变：live 的 32 字节头 + live 的 `rotation / interpolateRotation` + anchor 的其余全部状态（动画、flags、位置、插值位置）。

## 测试

- 更新 `MovingCastPositionBuffer` 的 anchor 语义测试：显式给 `Record(packet, frozenAnchor)`；anchor 取传入的“最后正常状态”，不会取首个被拦截包；无 anchor 时 `FrozenAnchor == null`，表示走整包丢弃回退。
- 新增对照测试：首个被拦截的包与 anchor 状态不同时，anchor 仍保持 `lastForwarded`。
- 原 101 项全部通过，新增 4 项 → **105 项检查全部通过**。
- `dotnet build -c Release`：0 警告 0 错误。

## 游戏内验证

设置 `窗口=1.00s、安全值=0.30s、保留实时朝向=开`：

1. 读条中 Boss 移动到角色正面视野之外（角色自动转向）时读条不中断；
2. 连发读条技能与停止后位置同步不复现回退；
3. 如果日志出现 “anchorAvailable=False” 或仍很快恢复，请反馈相邻日志。
