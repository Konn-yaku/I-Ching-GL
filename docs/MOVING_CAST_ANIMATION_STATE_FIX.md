# 0.1.4.1：只冻结坐标仍然会被判定为移动

日期：2026-12-31

## 0.1.4.0 实测结果

用户更新到 `0.1.4.0` 后，在启用“冻结位置时保留实时朝向（推荐）”时，**移动读条失效**：读条在第一次拦截后很快中断。关闭该开关则回到 0.1.3.2 的整包丢弃行为，移动读条恢复正常。

Dalamud 日志（2026-12-31 21:41:44 重新加载 0.1.4.0 后，全部是 `opcode=321`，即 `0x141 UpdatePositionHandler`）：

```text
21:42:05.402 开始拦截：opcode=321，剩余读条=0.869s，保留实时朝向=开
21:42:05.468 恢复位置发送…本轮共拦截 4 个位置包，补发 64 字节，保留实时朝向转发 4 个
```

- 11 轮 `保留实时朝向=开` 中，10 轮在开始拦截后 **52–104ms** 就恢复；按剩余时间线性推算，恢复时还剩 `0.39–0.80s`，没有走到 `0.30s` 安全值边界。
- 只有一轮刚进入窗口时只剩 `0.457s`，163ms 后正常到达 0.30s。
- `21:43:31` 关闭开关（`保留实时朝向=关`）：`0.787s → 0.30s`，耗时 496ms，拦截 35 包，正常。
- 0.1.4.0 之前同一个 opcode 的 8 轮全部正常走到 0.30s。
- 没有出现“未能生成保留朝向的补丁包”或异常；转发数等于拦截数，说明补丁确实生成并发出去了。

结论：0.1.4.0 的“保留实时朝向”路径是新引入的回归；窗口逻辑、Hook 和 opcode 识别都正常。

## 根因

0.1.4.0 的 `TryBuildPatched` 以**当前 live 包**为底，只替换 `position` / `interpolatePos`；`rotation` 取自 live（这是目的），但**动画/移动状态字段也原样来自 live**：

- `UpdatePositionHandler (0x141)` 的 `rotation` 后还有 `animationType / animationState / clientAnimationType / headPosition` 四个字节（完整偏移 36–39），然后才是位置（+40）。移动时这些字段表示走/跑/侧移。
- `UpdatePositionInstance (0x1D2)` 的 `position` 前还有 `flags`（+40..+44，动画/移动 flags），也是 live 值。

服务器看到“位置没变，但动画/移动状态是奔跑”的包，仍按移动处理并取消了读条。旧版整包丢弃时这些字段根本没发出去，所以服务器认为静止。

字段偏移结论没有变：pcap-ffxiv 的 `updatePositionHandler` 解析器（rotation f32 → 4 个 u8 → Position3）和 Kawari 的 `binrw` 结构（rotation → anim_type → anim_state → jump_state → pad → position）都给出 position = 载荷 +8，即整个包内的 `+40`，与 `WirePackets` 的捕获常量一致。

## 0.1.4.1 修复

不再用 live 包做底，而把**非 rotation 状态全部来自 anchor**：

```text
patched[0..32)  = live[0..32)              // 保留 live 的 32 字节头
patched[32..)   = anchor[32..)             // 动画状态、flags、位置、插值位置、尾部字段全部冻结
patched[32..32+rotationLength) = live[32..32+rotationLength]   // rotation / interpolateRotation 实时
```

- `0x1D2`：rotationLength = 8（`rotation` + `interpolateRotation`），之后 `flags/position/interpolatePos/trailing` 全部取 anchor。
- `0x141`：rotationLength = 4，之后 `animationType/animationState/clientAnimationType/headPosition/position` 全部取 anchor。
- 校验仍保留：live 的 rotation 字段必须为有限浮点，anchor 的位置字段必须为有限浮点；失败则退回 0.1.3.2 的整包丢弃。
- 仍然保留 0.1.3.2 的 `latest` 原始包，在离开窗口时补发真实最终位置。

## 离线验证

- 新增/修改测试：补丁后 `header` 等于 live；`rotation` 等于 live；**rotation 之后的全部字节（包括 animation 字段 / flags / 位置 / trailing）等于 anchor**，且不等于 live 的移动状态。
- 原 65 条 + 0.1.4.0 新增 32 条 + 0.1.4.1 新增 4 条 = **101 项检查全部通过**。
- `dotnet build -c Release`：0 警告 0 错误。

## 游戏内验证（待用户完成）

设置保持 `窗口=1.00s、安全值=0.30s、保留实时朝向=开`：

1. 读条中让 Boss 转到角色正面视野外，确认读条不中断；
2. 复测连发和停止位置同步；
3. 如果仍然中断，先关闭开关确认回到 0.1.3.2 的正常行为，并反馈 xllog 中“开始拦截/恢复”的剩余时间。
