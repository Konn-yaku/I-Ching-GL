# 移动读条下目标移出正面视野时读条中断：朝向（rotation）发包分析

日期：2026-12-31

范围：技术判断（写作时未修改插件行为）。后续 0.1.4.0 已按本结论实现，见 [0.1.4.0 更新方案](MOVING_CAST_ROTATION_PRESERVE_PLAN.md)。

## 结论

用户怀疑的方向成立，而且“被吞掉的不只是位置”这一点在协议和代码上都能直接确认：

- 当前被抑制的两个包 `UpdatePositionInstance (0x1D2 / 466)` 和 `UpdatePositionHandler (0x141 / 321)` **本身就同时携带位置和朝向**；
- `SendPacketDetour` 是在命中窗口时把**整包**丢弃（`return true`，不调用 `Original`），所以读条期间客户端为了自动面向 Boss 而发送的 rotation 更新也被一并丢弃；
- 服务器记录的玩家朝向不会自己改变，只会在收到这些包时更新。于是服务器还停在拦截开始前的朝向，而 Boss 已经移动到新的（服务器端）位置。两者叠加后，目标可能落在服务器判定的正面视野之外，触发“面向 / 视线”检查而取消读条。

判定强度：**高置信的方向性结论**（结构确定 + 本地抓包侧证 + 第三方服务器实现与社区机制说明一致）。
没有直接证明的最后一环：写实服务器（SQUARE ENIX 的正式服务器）的内部判定不是公开代码，只能靠社区分析和私有服务器实现来推断；手里也没有那次事故的原始 rotation 字节。因此下文把它写成“强推断”，并给出可做的对照实验来最终坐实。

## 1. 代码：被丢的是整包，包含朝向

当前实现（`src/IChingGL.Fix/MovingCastService.cs`）：

- `SendPacketDetour` 只在 `ShouldSuppress(...)` 为真时按 opcode 判断是否为位置包，然后把前 64 / 72 字节复制进 `positionBuffer`，随后 **`return true`（不调用 `hook.Original`）**，见 `MovingCastService.cs` 第 149–187 行；
- `MovingCastPolicy.ShouldSuppress` 只看是否命中位置包 opcode，不区分“位置”和“朝向”（`MovingCastPolicy.cs` 第 29–47 行）；
- 离开窗口时（`OnFrameworkUpdate` / `SendPacketDetour` / 卸载），`TryReplayLatestPositionLocked` 用 `Hook.Original` **只补发一次最新的原始快照**（`MovingCastService.cs` 第 229–291 行）。补发的快照同样包含它被捕获时的 rotation，但它只是一帧的样本，不包含窗口内被丢弃的历次转向更新。

今天（2026-12-31）的 Dalamud 日志里所有拦截都是 `opcode=466`（`0x1D2`，UpdatePositionInstance），没有出现 321。也就是说当前主要受影响的是 0x1D2 的布局。

## 2. 协议：这两个“位置包”也是朝向包

`UpdatePositionInstance`（466，`0x1D2`）的字段为：

```text
rotation, interpolateRotation, pos(x,y,z), interpolatePos(x,y,z), ...
```

`UpdatePositionHandler`（321，`0x141`）同样带 `rotation`，后面才是动画状态和位置。

外部可校对的定义：

- [@ffxiv-teamcraft/pcap-ffxiv · UpdatePositionInstance](https://ffxiv-teamcraft.github.io/pcap-ffxiv/interfaces/definitions.UpdatePositionInstance.html)：`rotation`、`interpolateRotation`、`pos`、`interpolatePos`；
- [@ffxiv-teamcraft/pcap-ffxiv · UpdatePositionHandler](https://ffxiv-teamcraft.github.io/pcap-ffxiv/interfaces/definitions.UpdatePositionHandler.html)：`rotation`、`animationType`、`animationState`、`clientAnimationType`、`headPosition`、`pos`；
- 本仓库参考项目 `analysis/SlidecastExtender/src/SlidecastExtender.Core/WirePackets.cs` 记录了捕获确认后的偏移：`UpdatePositionHandler` 的 rotation 在 `+32`，位置在 `+40/+44/+48`；`UpdatePositionInstance` 的 rotation 在 `+32`、interpolateRotation 在 `+36`，位置在 `+44/+48/+52`，插值位置在 `+56/+60/+64`。按 Kawari 的 binrw 字段排布推算（`jump_state` 后 1 字节 pad、`position` 后 4 字节 pad）得到的 Handler 位置偏移也是 `+40`，与本地 `WirePackets` 一致。**实现改包时仍建议用一次当前版本客户端的 hex 抓包复核。**

服务器侧（私有服务器实现，可读源码）：

- Kawari 的 `servers/world/src/main.rs` 里，`UpdatePositionHandler` 和 `UpdatePositionHandlerInstance` 两个分支都会做：
  `player_data.volatile.rotation = *rotation as f64; player_data.volatile.position = *position;`
- `core/src/ipc/zone/client/action_request.rs` 表明 `ActionRequest` 也带 `rotation1/rotation2`，但那只发生在读条开始/动作请求时，不能提供读条过程中持续转向的更新。

也就是说：**读条开始之后，玩家朝向的连续更新来源就是这些被整体丢弃的位置包**。`PingSync` 的字段里虽然也有 position/rotation，但 Kawari 只把它当 ping（只回显 timestamp），不更新 rotation；本次抓包里转向突发期间 `other_packets` 也基本为 0，没有看到另一条可替代的周期通道。

## 3. 本地抓包侧证：读条中“原地不动却在发包”就是自动转向

`analysis/packet-captures/capture-20261226-181617-113.csv`（730 个 110ms 采样）：

- 18:17:07.640 进入一个 3.5s 的读条（`total_cast_ms=3.5`，`remaining_ms=3.4`）；
- 18:17:07.640 → 18:17:08.292 的 7 个采样里 `moved=0`、`travel_units=0.00`，但 `pos_321` 分别为 **5, 6, 6, 7, 6, 7, 6**，合计 43 个 `UpdatePositionHandler`；同一时段 `other_packets` 只有第一行 2 个，其余都是 0；
- 对比：不读条且原地不动的 449 个采样里只有 6 个位置包（约 0.12 个/秒）；读条中移动的 64 个采样有 720 个位置包（约 103 个/秒）；18:16:39 那个 2.0s 的“原地读条”全程只有 1 个位置包。

解读：**读条开始时并非移动、坐标完全不变，却出现一串高频位置包**。按包结构，能变化且有意义的字段只剩 rotation / interpolateRotation，这与“目标移动后角色自动转向、客户端把新朝向随位置包发出”吻合。这一段正是当前窗口策略会整段吞掉的内容（该抓包没有保存 rotation 数值本身，只有计数与位移，所以这是强侧证而不是角度级别的直接证据）。

## 4. 服务器为什么会因为朝向中断读条

SQUARE ENIX 没有公开服务器判定源码，以下是玩家社区 / 私有服务器实现层面的资料：

- Seba Stes 的 Lodestone 分析「[なぜ詠唱中に敵の向きを追いかけて向く仕様になったのに、視線切りが発生してしまうのか！その２](https://jp.finalfantasyxiv.com/lodestone/character/5829172/blog/3667750)」：
  - 詠唱完了時に目标不在自己正面视野内就会取消（“視線切り”）；
  - 客户端会自动追踪目标并转身，但**服务器端的朝向是按间隔从客户端收到“已转身”的信息后才更新**，所以画面上面向正确时服务器上还可能是上一帧的朝向；
  - 客户端看到的 Boss 位置也是过去的信息（服务器已经走得更远），“客户端朝向 + 服务器 Boss 位置”的差别越大越容易视线切。
- [官方论坛玩家帖：The Combat in FFXIV ...](https://forum.square-enix.com/ffxiv/threads/479611)：读条期间角色持续追踪目标，否则目标离开 FOV 读条会被中断；并指出转身更新受 ping 影响。
- NGA 相关讨论（如 [释放技能好像会自动改变人物朝向](https://ngabbs.com/read.php?tid=43501589)、[标准模式按技能会转面向的问题怎么解决](https://ngabbs.com/read.php?tid=46365716)）同样描述：“读条持续期间（除可滑步时间）目标必须在视野内”“敌人从身前跑到身后就会断读条”。社区给出的角度有 30°、90° 等不同说法，具体阈值不可靠；但“服务器会在意正面视野、朝向来自客户端的转身更新”这一点是多来源一致的。

把第 1–3 节接上这里，链条就完整了：

```text
画面里角色自动转向 Boss（客户端朝向正确）
  → 新朝向随 UpdatePositionInstance/Handler 发包
  → 插件在拦截窗口整包丢弃
  → 服务器的 rotation 停在旧值（Kawari 中就是 volatile.rotation）
  → 服务器用旧朝向 + 已移动的 Boss 位置做正面判定
  → 读条被取消
```

## 5. 为什么 0.1.3.2 的“补发最后位置包”没有消除它

用户当前配置是 `MovingCastWindow=1.0`、`MovingCastResumeGuard=0.3`，拦截区间为剩余 `(0.30, 1.00]` 秒，共 0.70s。0.1.3.2 只在**离开窗口时**补发一次最新的位置快照：

- 它确实把“停止移动 → 服务器位置停在原地”的问题补上了（那正是它要修的 0.1.3.1 位置不同步）；
- 但拦截期间的所有中间 rotation 更新都已丢失。补发的是窗口末尾的那一帧，补发之后原生包才会继续；它不等于“整个窗口期间都持续同步朝向”；
- 如果服务器在客户端剩余时间到达 0.30s 之前就做了判定（可能是读条完成时间在客户端/服务器之间有差，或者判定发生在读条过程中而不只是完成瞬间），那一刻服务器仍然只有旧朝向；
- 即使判定在完成瞬间：补发的旋转来自“窗口内最后一包”。通常它很新（自动转向时每秒几十包），但若客户端此后不再产生位置包（目标停下、玩家停下），服务器能拿到的也就只有这一帧。它仍比正常情况多了一段最多 0.7s 的朝向空档。

因此 0.1.3.2 是在“位置同步”上正确的补救，但“朝向连续性”这件事没有被设计进去。

## 6. 日志里的一个可疑旁证

2026-12-31 这次运行（`%APPDATA%\XIVLauncherCN\dalamud.log`，17:39 以后）有 86 轮“开始拦截 → 恢复位置发送”：

- 84 轮的恢复都落在按线性推算剩余约 **0.29–0.30s**（即安全值 `0.30` 的边界），属于正常离开窗口；
- 有 2 轮提前结束：
  - `21:06:56.039` 开始（剩余 0.993s，本轮拦截 51 包）→ `21:06:56.648` 就恢复；约剩 **0.384s**；
  - `21:09:26.833` 开始（剩余 0.991s，本轮拦截 46 包）→ `21:09:27.404` 就恢复；约剩 **0.420s**；
- 两次恢复后下一发 “开始拦截” 分别只隔了 1.237s / 1.035s，而其余 62 个可比较的正常轮次间隔中位数约 2.093s、最小值 1.448s。提前结束 + 更早接下一发，和“读条在窗口内被打断”一致。

注意：日志只说“已离开拦截窗口”，这个分支在**到安全值**和**cast 提前消失（被打断/取消）**时都会走，所以无法区分原因；不读条/手动取消/被其他机制打断也会产生同样的记录。这两条只能当旁证，不能当定论。

## 7. 建议的修复方向（下一步）

核心原则：**冻结发出去的位置，但不要冻结朝向。**

1. 仍是拦截 `(0.30, 1.00]` 内的位置包，但不再“整包丢弃”：
   - 进入窗口时记下最后一次放行的**服务器位置**（当前的“冻结位置”），保持现有 `positionBuffer` 记录最新原始包用于退出时补发；
   - 窗口内每个位置包：复制到临时 buffer，**把 position / interpolatePos 改成冻结位置，rotation / interpolateRotation 保留实时值**，再用 `Original` 发出（不要改客户端原 buffer）；
   - 动画状态等非坐标字段是否改回冻结模板可按效果决定，关键是位置冻结而旋转实时。
2. 退出窗口时仍保留 0.1.3.2 的“补发最新原始包”，把真实位置与当帧旋转一起同步回服务器；之后的原生包继续正常发送。
3. 需要先对当前 `0x1D2`（以及 `0x141`）的 hex 核实 rotation / position 的偏移，再写改包代码；`analysis/SlidecastExtender` 的 `ReplayFrozen` 模式就是“只改位置不动 rotation”的现成先例（`WirePackets.PatchMovePosition`）。
4. 不要把“调大安全值 / 缩小窗口”当成修复（那只会减少功能或把风险挪个位置）；那是验证假设的临时手段。

### 如何最终确认

- **对照组**：同一 Boss 绕背场景，临时设 `guard = window`（不拦截任何包）→ 应不中断；设 `1.0 / 0.3` → 应复现。若两者一致，说明不是朝向命中；若前者好后者坏，假设即得到行为层面的确认。
- **日志探针**：在拦截开始 / 补发时记录 rotation 差值（例如解析 `+32` 的 float，记录每次被吞包的 rotation 变化范围和最后一个值），同时看是否收到 `ActorControlSelf` 类别 15 的 `CancelCast`（Kawari 的 `CancelCast` magic 是 15，与 SlidecastExtender 抓到的中断 category 一致）。
- **修复 A/B**：实现“冻结位置 + 实时 rotation”的改包后，同一场景若不再中断，则根因坐实。

## 8. 参考

- 本地代码：`src/IChingGL.Fix/MovingCastService.cs`、`src/IChingGL.Fix.Core/MovingCastPolicy.cs`、`src/IChingGL.Fix.Core/MovingCastPositionBuffer.cs`
- 本地抓包：`analysis/packet-captures/capture-20261226-181617-113.csv`
- 本地参考：`analysis/SlidecastExtender/src/SlidecastExtender.Core/WirePackets.cs`（rotation 字段与 ReplayFrozen）
- [UpdatePositionInstance · pcap-ffxiv](https://ffxiv-teamcraft.github.io/pcap-ffxiv/interfaces/definitions.UpdatePositionInstance.html)
- [UpdatePositionHandler · pcap-ffxiv](https://ffxiv-teamcraft.github.io/pcap-ffxiv/interfaces/definitions.UpdatePositionHandler.html)
- [Kawari · client zone IPC definitions](https://github.com/redstrate/Kawari)（本地浅克隆核对：`core/src/ipc/zone/client/mod.rs`、`servers/world/src/main.rs` 的 `volatile.rotation` 更新）
- [Seba Stes · 为什么读条中会追着敌人转身却还是发生视线切（其二）](https://jp.finalfantasyxiv.com/lodestone/character/5829172/blog/3667750)
- [官方论坛玩家帖 · The Combat in FFXIV ...](https://forum.square-enix.com/ffxiv/threads/479611)
- [NGA · 释放技能好像会自动改变人物朝向](https://ngabbs.com/read.php?tid=43501589)
