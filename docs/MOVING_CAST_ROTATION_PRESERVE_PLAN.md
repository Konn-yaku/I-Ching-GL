# 0.1.4.0 更新方案：冻结位置时保留实时朝向

日期：2026-12-31

依据：[移动读条下目标移出正面视野时读条中断：朝向（rotation）发包分析](MOVING_CAST_FACING_ROTATION_ANALYSIS.md)

状态：**已实施（0.1.4.0），实测发现只冻结坐标仍会中断 → 0.1.4.1 改为“非 rotation 状态全部取 anchor”，实测仍中断 → 0.1.4.2 改为 anchor 取“窗口前最后一个正常转发的包”。** 0.1.4.2 离线构建与 105 项测试通过；游戏内验证待用户进行。详见 [0.1.4.1 修正记录](MOVING_CAST_ANIMATION_STATE_FIX.md) 和 [0.1.4.2 anchor 来源修正](MOVING_CAST_ANCHOR_SOURCE_FIX.md)。

## 1. 目标

修掉“读条中 Boss 移动、角色自动转向后，启用移动读条却中断读条”的问题，同时**不回退** 0.1.3.0 的连发和 0.1.3.2 的最后位置补发：

- 服务器认为玩家仍停在原地（移动读条成立）；
- 但服务器收到的玩家朝向跟着客户端实时更新（不会因为视线/面向检查取消读条）；
- 读条结束离开窗口时，仍把真实的最终位置和朝向补回服务器；
- 不增加新的 Hook 点，不恢复 `UseAction` 排队，不改读条窗口/安全值语义。

版本号：**0.1.4.0**。设置 DTO 升到 **v3**（只新增一个默认开启的对照/回退开关）。

## 2. 核心改动（一句话）

> 窗口内在“整包丢弃”之前先做一次**改包转发**：保留实时 rotation，只把位置字节换成本轮进入窗口时的冻结位置，再调用 `Original` 发送；同时仍保存最新原始包，离开窗口时按 0.1.3.2 的逻辑补发真实位置。

这就是把 `Drop` 换成“冻结位置转发（ReplayFrozen 思路）”。自动转向时位置没有变，所以本质上就是让原来的旋转更新照常通过；移动时服务器仍只看到冻结位置。

## 3. 状态机与流程

每一轮（一次读条窗口）有两个东西：

| 名称 | 内容 | 用途 |
|---|---|---|
| `anchor` / 冻结快照 | 本轮**第一包**被拦截时的原始包（或至少它的位置字节） | 之后所有改包都从这里取冻结位置 |
| `latest` / 最新原始包 | 本轮最后一包原始快照（0.1.3.2 已有） | 离开窗口时补发真实位置和最新朝向 |

`SendPacketDetour` 在命中 `ShouldSuppress(...)` 时的流程：

```text
snapshot = Marshal.Copy(packet, captureLength)         // 原始包，不改
positionBuffer.Record(snapshot)                        // 首包时把 snapshot 记为 anchor
if (config.MovingCastPreserveFacing 且 TryBuildPatched(snapshot, anchor, opcode, out patched))
{
    return Original(client, patchedPtr, third, fourth, priority)   // 发补丁包，不走整包丢弃
}
return true                                            // 失败/关闭开关：退回 0.1.3.2 的整包丢弃
```

`TryBuildPatched`：

```text
patched = snapshot.Clone()                                   // 保留实时 rotation、头部、动画状态
switch (opcode)
    0x1D2 (UpdatePositionInstance):  patched[44..68) = anchor[44..68)   // pos + interpolatePos，24 字节
    0x141 (UpdatePositionHandler):   patched[40..52) = anchor[40..52)   // pos，12 字节
return true                                                  // 其它 opcode / 长度不够 / 非有限数 -> false
```

不变的部分：

- `IsSuppressionWindowActive`、`MovingCastPolicy.IsInSuppressionWindow`、窗口/安全值计算不动；
- `OnFrameworkUpdate` 在离开窗口时仍调用 `TryReplayLatestPositionLocked`，用 `latest`（原始、未改的）快照补发；
- `SendPacketDetour` 在离开窗口时仍先补发 `latest`，再 `Original` 当前包；
- `Clear` / 失败重试 / 放弃补发 / 卸载的行为不动，但 `Clear` 要同时清掉 anchor。

每轮状态转移：

```text
空闲 ──首包命中窗口──▶ 冻结转发中（anchor = 首包；latest 每包覆盖）
冻结转发中 ──首包之外每包──▶ 继续发“anchor 位置 + 当前旋转”的补丁包
冻结转发中 ──剩余 ≤ 安全值 / 读条结束 / 关闭功能 / 卸载──▶ 已有逻辑补发 latest ──▶ 空闲（清 anchor）
```

## 4. 文件级改动

### 4.1 `src/IChingGL.Fix.Core`（纯逻辑、可单测）

新建 `MovingCastRotationPatch.cs`（名字可按实现调整）：

- 放 `UpdatePositionInstance` / `UpdatePositionHandler` 的 offset 常量和 `TryBuildPatched(...)`；
- 输入：原始包 `byte[]` / `ReadOnlySpan<byte>`、anchor、opcode、两个位置 opcode；输出：补丁包；
- 只做字节复制，不做 float 解码；做 `span.Length >= captureLength`、opcode 合法性校验；
- 可选：验证位置/旋转 float 为有限值，否则返回 false 走回退；
- 一个静态方法供 `MovingCastService` 调用，单测直接调用。

扩展 `MovingCastPositionBuffer.cs`：

- 新增 `byte[]? FrozenAnchor { get; }`（或 `ReadOnlyMemory<byte>`）；
- `Record(packet)`：若当前为空且 `FrozenAnchor == null`，记下首包作为 anchor；`latest` 照常覆盖；
- `Clear()`：清掉 `latest`、计数和 `FrozenAnchor`；
- 保留 `HasPending`、`SuppressedCount`、`LatestPacket` 的现有语义，0.1.3.2 的测试不改。

`MovingCastPolicy.cs`：

- 可加 `PreserveFacing` 的布尔配置？不需要；`ShouldSuppress` 保持不变；
- 需要的 offset 常量放 `MovingCastRotationPatch`，不要混进窗口判断。

`UserSettingsData.cs`：

- `CurrentVersion` 2 → 3；
- 新增 `public bool MovingCastPreserveFacing { get; set; } = true;`；
- `Normalize()`：`Version < 2` 的旧迁移照旧补 `MovingCastResumeGuard = 0.4`；随后 `Version < 3` 时设 `MovingCastPreserveFacing = true`，`Version = 3`。v3 配置若开关是 false 要保留，不能每次 Normalize 都改回 true；
- 现有 v2 配置反序列化时 bool 缺省为 false？**注意**：`bool` 属性的默认值是 false，所以迁移必须显式在 `Version < 3` 时写 true（或在属性初始化器写 true，但反序列化会覆盖，必须靠迁移）。

### 4.2 `src/IChingGL.Fix`（hook）

`MovingCastService.cs`：

- 构造函数日志加一句“保留实时朝向”。
- 在 `ShouldSuppress` 成功的分支里：
  1. `pendingClient/third/fourth/priority` 照旧保存；
  2. `snapshot = new byte[captureLength]; Marshal.Copy(...)`；
  3. `count = positionBuffer.Record(snapshot)`；
  4. 若 `config.MovingCastPreserveFacing`：调 `MovingCastRotationPatch.TryBuildPatched(snapshot, positionBuffer.FrozenAnchor!, opcode, out var patched)`，成功则 `fixed(patched)` 调 `hook.Original(...)` 并**直接返回其结果**（不再 fall through 到默认的 `Original(client, packet, ...)`，否则会发两次）；
  5. 若开关关 / patch 失败 / 异常：走原来的 `return true` 整包丢弃，并（首次）记一条降级日志，绝不能发坏包；
  6. 成功 patch 时仍保留快照供退出补发，不改变 `pending*`。
- 新增少量本轮计数（仅诊断用）：`rotationForwardedCount`、`fallbackDropCount`；`Record` 的第一包时清 0，`Clear` /结束时清 0。日志只写首包和恢复时，**不要每包写日志**。
- 退出时 `TryReplayLatestPositionLocked` 已发送原始 `latest`，它会覆盖最后一份“冻结位置补丁包”的位置和朝向；补发成功后 `positionBuffer.Clear()` 同时清 anchor。
- `Dispose` / `AbandonPendingLocked` / 失败次数耗尽：现状是走 `Clear`，无需额外动作。
- 不要改调用 `Original` 时的 `pendingClient` 等上下文（直接传当前调用的 `client` / `third` / `fourth` / `priority`）。

### 4.3 `ConfigWindow.cs`

移动读条区域加一个对照开关（默认勾选）：

```text
[x] 保留读条期间的实时朝向（推荐）
    冻结位置时只改位置，保留客户端自动转向发出的实时 rotation。
    关闭 = 旧行为（整包丢弃），仅用于对照/回退。
```

- 文案要明确两个开关的关系：这个开关只影响“窗口内包怎么处理”，不会把窗口关掉；
- 开关改了就 `store.Save(config)`；现有 `MovingCastWindow` / `MovingCastResumeGuard` 的滑块和直接输入不改；
- 底部的“实际拦截区间”文案可改成“实际冻结区间”，避免“拦截 = 整包丢弃”的旧印象。

### 4.4 版本与发布产物

- `src/IChingGL.Fix/IChingGL.Fix.csproj`：`Version` / `AssemblyVersion` / `FileVersion` → `0.1.4.0`；
- `scripts/package.ps1`：manifest 版本断言 `0.1.3.2` → `0.1.4.0`；
- 新增 `analysis/release-notes-0.1.4.0.md`；
- `README.md`：新版本一节、更新日志入口、验证状态（**先写“待游戏内验证”**，用户确认后再改成已确认）；`packaging/I-Ching-GL-Fix.README.txt` 同步安装说明；
- 生成 `dist/I-Ching-GL-Fix-0.1.4.0.zip`（保留 0.1.3.2 zip 作为回退）。

## 5. 字节偏移（实现前必须核对）

当前客户端的本轮日志里 **全部是 466（0x1D2，UpdatePositionInstance）**，先以它为准；0x141 也保留旧路径。

| 包 | 总捕获长度 | rotation | interpolateRotation | position | interpolatePosition | 要覆盖的字节 |
|---|---:|---:|---:|---:|---:|---|
| UpdatePositionInstance 0x1D2 | 72 | +32 | +36 | +44/+48/+52 | +56/+60/+64 | `[44,68)`（24B） |
| UpdatePositionHandler 0x141 | 64 | +32 | 无 | +40/+44/+48（按本地 `WirePackets`） | 无 | `[40,52)`（12B） |

来源：`analysis/SlidecastExtender/src/SlidecastExtender.Core/WirePackets.cs` 的捕获确认常量；Instance 的结构与公开的 pcap-ffxiv / Kawari 定义一致。

**注意**：按 Kawari 的 binrw 字段排布推算（`jump_state` 后 1 字节 pad、`position` 后 4 字节 pad）得到的 Handler 位置偏移也是 `+40`，与 `WirePackets` 的捕获结果一致。实现时仍建议用一次临时 hex log（或已装抓包插件）确认当前 7.58h 客户端的位置与 rotation 字段，并至少用真实包验证 rotation 字段确实在 +32。

## 6. 日志

保持旧日志关键字，方便 grep 和回归对比：

- 首包：
  `移动读条开始拦截位置包：opcode=...，剩余读条=...，窗口=...，安全值=...。`（可加 `保留朝向=True/False`）
- 恢复：
  `移动读条恢复位置发送（已离开拦截窗口），已补发最后位置包；本轮共拦截 N 个位置包，补发 72 字节……`（可加 `其中改包保留朝向 M 个`）
- 降级（只首次/每个错误一次）：
  `保留朝向改包失败，退回整包丢弃：opcode=...，原因=...`

验证用的诊断字段（可选，一次一行）：

- 本轮首包 rotation、尾包 rotation；折算成角度差（0–180°）供肉眼对比；
- `rotationForwardedCount`（实际走 patch 转发的包数）。

不做每包日志，不改变现有日志等级。

## 7. 测试

### 7.1 纯逻辑（`tests/IChingGL.Fix.Core.Tests/Program.cs`）

现有 65 项必须全部通过。新增建议（约 15–20 项）：

- Instance 夹具（72 字节，带哨兵字节）：
  - patch 后 `[44,68)` 与 anchor 一致（pos + interpolatePos）；
  - patch 后 `[32,40)`（rotation + interpolateRotation）与 live 一致；
  - 头部、flags、动画字段与 live 一致；
  - 长度不变；
  - anchor 的 rotation 不会覆盖 live 的 rotation。
- Handler 夹具（64 字节）：
  - patch 后 `[40,52)` 与 anchor 一致；
  - rotation 保持 live；
  - 其余字节不动。
- anchor：
  - 本轮第一个 `Record` 的 `FrozenAnchor` 等于首包；
  - 后续 `Record` 不改 anchor；
  - `Clear` 后 anchor 为 null，下一轮用新首包；
  - `HasPending` / `LatestPacket` 仍是最后一包原始包（未被 patch 污染）。
- 非法输入：
  - 未知 opcode / 长度不足 / 非有限 float / anchor 为空 → `TryBuildPatched` 返回 false，调用方走旧丢弃；
  - patch 不改动传入的原 live 数组（如实现返回新数组）。
- 设置 DTO：
  - v2 → v3 迁移后 `MovingCastPreserveFacing == true`、`MovingCastResumeGuard` 保持不变；
  - v3 下显式 false 经过 Normalize 仍为 false；
  - 序列化/反序列化往返。

### 7.2 构建与打包

```powershell
dotnet run --project tests/IChingGL.Fix.Core.Tests/IChingGL.Fix.Core.Tests.csproj -c Release
dotnet build src/IChingGL.Fix/IChingGL.Fix.csproj -c Release
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/package.ps1
```

- 构建 0 error / 0 warning；
- package 脚本的版本断言过 0.1.4.0；
- 检查 `dist/I-Ching-GL-Fix-0.1.4.0.zip` 和 SHA256SUMS；
- 可选：ILSpy 反编译新产物，确认没有无效 IL（沿用之前流程）。

### 7.3 游戏内验证清单（建议顺序）

设置：`窗口 = 1.00s`、`安全值 = 0.30s`、`保留实时朝向 = 开`。

1. **读条中 Boss 绕后**（本次问题的复现场景）：读条剩余约 1s 内 Boss 移动到角色正面视野外，角色客户端自动转向；期望读条不中断。需要至少 2–3 次。
2. **原地读条、Boss 移动但不移动角色**：验证的是自动转向包（抓包里的 43 包那种）；期望读条正常，服务器能认出朝向。
3. **复测 0.1.3.2**：剩余 2→1 秒移动、1 秒停下；读条结束后服务器位置应是新位置（不被旧位置 AOE 命中）。
4. **复测 0.1.3.0**：连发同一读条技能，跨窗口移动；下一发不中断。
5. **全窗口移动直到安全值或读条结束**：仍能正常完成，位置在离开窗口后补发；观察是否回拉/掉线。
6. **读条结束时正好在窗口边界**：不出现重复发送、闪回、取消。
7. **功能关闭 / `安全值 >= 窗口`（无拦截）**：行为与未启用归一。
8. **读条中关闭功能、插件卸载、切图**：不残留 anchor/pending，不崩溃。
9. **两个 opcode**：在副本内（上次抓包是 0x141）和城内外（今天日志是 0x1D2）各测一次。
10. **日志核对**：出现“开始拦截”和“恢复…已补发最后位置包”，没有“保留朝向改包失败”的重复报错；第一次拦截与恢复之间的 rotation 日志有变化。

对照（只用于确认假设，可先做/后做）：

- 把 `保留实时朝向` 关掉 → 回到 0.1.3.2 的整包丢弃行为，看原问题是否复现；
- 或把 `安全值 = 窗口`（例如都 1.00）→ 完全不拦截，确认不中断；再改回 1.00/0.30。
- 这两组是行为层面确认“朝向丢失 → 中断”的关键证据。

## 8. 风险与回退

- **偏移写错**：最坏是位置字段被写坏 → 服务器回拉/掉线。缓解：先核对 hex、单元测试夹具、非法值回退旧丢弃、先只启用 Instance。本次范围尽量只动 position 的字节块。
- **行为面变大**：窗口内从“不发”变成“每秒几十个补丁包”。量级不超过原生自动转向时的包速率（抓包里静止 0.12/s，自动转向约 56/s，移动约 103/s）；只复制 64/72 字节，开销可忽略。仍要观察掉线与回拉。
- **服务器是否接受**：这一机制在正常游戏里就存在（角色原地自动转身发出的位置包只有 rotation 变化），所以预期服务器不会因此判定异常。若服务器仍取消，可能说明它的朝向来源另有通道或判定更严，需要按第 6 节日志继续查。
- **回退**：新设置默认 true；出问题时用户可在设置窗口关掉 `保留实时朝向`（即时回到 0.1.3.2 行为），或回装 `dist/I-Ching-GL-Fix-0.1.3.2.zip`。设置 v3 对旧版本是更高版本号，旧版 `Normalize` 会 `Version > CurrentVersion → CurrentVersion`，字段不丢失但旧版不认这个 bool，回退时不要依赖它。
- 不改变 `InternalName` / 插件身份 / 配置文件名，不需要重装原版或改自定义仓库。

## 9. 不做的事

- 不恢复 `UseAction` Hook、动作排队/重放（0.1.3.0 已移除）；
- 不加收包 Hook（本次只改发包路径；要跟踪 `CancelCast` 先放在诊断选项里，不进 0.1.4.0 的必要路径）；
- 不修改 `ActionRequest` 的 rotation 或任何其它 opcode；
- 不改窗口/安全值的数学和默认值（仍 `0.8 / 0.4`，用户当前 `1.0 / 0.3`）；
- 不改 `ActionRange`、设置持久化的其它字段；
- 不修改原版 I-Ching-GL 或已安装包。

## 10. 完成定义（DoD）

- [x] Core 新补丁逻辑 + anchor 状态 + v3 设置迁移，全部单测通过（原 65 + 新增 32，共 97）；
- [x] `dotnet build -c Release` 无 error/warning；
- [x] `0.1.4.0` 产物与包通过 `package.ps1` 校验；
- [x] README / 设置窗口文案 / release notes 更新；
- [ ] 游戏内验证 1–4 项通过（特别是“Boss 绕后不中断”和“停止后位置正确”）；
- [ ] 用户确认后，再把 README 的“待游戏内验证”改为“已确认”。

## 11. 实施结果（2026-12-31）

- 新增 `src/IChingGL.Fix.Core/MovingCastRotationPatch.cs`：按 opcode 选择布局，只替换 position / interpolatePosition，保留 live rotation / interpolateRotation，校验非有限 float 并返回失败以走旧回退；
- `MovingCastPositionBuffer` 增加 `FrozenAnchor`：本轮首包建立，`Clear()` 清除；`LatestPacket` 仍是最后一包未改的原始包；
- `MovingCastService`：窗口内命中后先尝试发补丁包（保持 0.1.3.2 的 pending/replay 不变），开关关闭或补丁失败时退回整包丢弃；首包和恢复日志记录“保留实时朝向=开/关”“保留实时朝向转发 N 个/回退整包丢弃 N 个”；
- `UserSettingsData.CurrentVersion = 3`，新增 `MovingCastPreserveFacing`（默认 true，v2→v3 显式置 true，v3 的显式 false 保留）；设置窗口新增开关并更新文案/窗口高度；
- 版本号与 `scripts/package.ps1` 断言升为 `0.1.4.0`；新增 `analysis/release-notes-0.1.4.0.md`；README/release notes 已更新；
- 离线：**97 项检查全部通过**，Release 构建 0 警告 0 错误；
- 待办：用户游戏内验证（第 7.3 节清单）。验证通过前 README 的 0.1.4.0 状态保持“待游戏内验证”。

### 0.1.4.1 修正（2026-12-31 实测后）

0.1.4.0 实测在 `保留实时朝向=开` 时移动读条失效，`opcode=321` 的轮次在开始拦截后 52–104ms 就被取消。根因是 `TryBuildPatched` 以 live 包为底只替换位置，`UpdatePositionHandler` 的 `animationType/animationState/clientAnimationType/headPosition` 和 `UpdatePositionInstance` 的 `flags` 仍是 live 的“移动中”状态，服务器仍按移动处理。

0.1.4.1 改为：

- `patched[0..32)` 来自 live（保留包头）；
- `patched[32..)` 来自 anchor（动画状态、flags、位置、插值位置、尾部字段全部冻结）；
- 再把 live 的 rotation（Instance 含 interpolateRotation）覆盖回 `[32..36/40)`；
- 剩余校验/回退、0.1.3.2 的 `latest` 原始包补发逻辑不变。

测试从 97 增至 101 项（新增“rotation 之后的全部字节等于 anchor，且不等于 live 的移动状态”等 4 条断言），全部通过；版本号 0.1.4.1；发布包与插件库同步更新。

### 0.1.4.2 修正（2026-12-31 再次实测后）

0.1.4.1 实测在 `保留实时朝向=开` 时仍中断：5 轮 `opcode=321` 都在开始拦截后 41–85ms（剩余约 0.63–0.67s）就恢复，`=关` 两轮正常到 0.30s。日志显示首次拦截发生在剩余约 0.68–0.72s 而非 1.00s：首个被拦截包已经是玩家开始移动后的状态（位置和动画/flags 都已移动），把它当 anchor 仍会让服务器看到移动。

0.1.4.2 改为：

- `MovingCastService` 记住“窗口前最后一个正常转发的包” `lastForwardedNormal / lastForwardedCombat`；正常路径的位置包发送成功后更新，补发 latest 成功后也更新；本地玩家不可用时清空；
- 进入窗口的第一包调用 `positionBuffer.Record(snapshot, GetLastForwardedState(opcode))`，anchor 取 last-forwarded；首个被拦截包不再成为 anchor；
- 没有任何可用上一状态时 anchor 为 null，该轮不生成补丁，退回 0.1.3.2 的整包丢弃（移动读条仍可用）；
- 补丁包构造不变：live 32 字节头 + live rotation/interpolateRotation + anchor 的其余全部状态。

测试 101 → 105 项（anchor 取 last-forwarded、无 anchor 回退、后续包不覆盖 anchor 等），全部通过；版本号 0.1.4.2；发布包与插件库同步更新。
