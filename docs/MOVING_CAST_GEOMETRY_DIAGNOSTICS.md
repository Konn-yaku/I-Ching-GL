# 0.1.4.3：移动施法几何诊断日志

日期：2026-12-31

只增加诊断日志；**修改/冻结/补发的逻辑没有变化**（仍然用 0.1.4.2 的 last-forwarded anchor + live rotation 补丁包）。

## 为什么加这个

0.1.4.2 实测（`opcode=321`、窗口 1.00s、保留实时朝向=开）：

- 安全值 `0.30`：17 轮里 10 轮提前结束，结束剩余约 0.40–0.45s；
- 安全值 `0.40`：9 轮里 3 轮提前结束，结束剩余约 0.43–0.46s（另 1 轮 0.93s）；
- 安全值 `0.50`：6 轮都在 0.50s 安全值边界恢复，没有提前结束，但恢复后仍出现中断（恢复点太早，真实移动立刻被判移动）。

0.30/0.40 下在冻结期间（还没到安全值）被取消，说明服务器仍拿它自己的冻结位置做面向/距离判定；而“发送的 rotation 是客户端从真实位置看目标的方向”。两者夹角随玩家移动、目标移动而增大。用户指出以前窗口调到 3 秒也没有距离超限，所以更可能是**夹角**。

## 新增的两条日志

### 开始

在每轮第 1 个被拦截包时输出一次：

```text
[I-Ching-GL Fix] 移动读条几何诊断 开始：opcode=321，剩余读条=0.755s，targetId=0x...，
anchor=(x,y,z)，live=(x,y,z)，位移=0.10m，target=(x,y,z)，
anchor→target=20.00m，live→target=20.03m，
rotation=78.3°，anchor→target方向=77.1°，夹角=1.2°。
```

含义：

- `anchor`：本轮冻结模板的位置（从 anchor 包解出的 x/y/z，来自 last-forwarded）；
- `live`：当前真实玩家位置（`player.Position`）；
- `target`：当前目标的 `Position`（`player.TargetObjectId` → `ObjectTable.SearchByEntityId`）；
- `位移`：`anchor` 到 `live` 的三维距离；
- `anchor→target` / `live→target`：这两个位置到目标的距离（看距离是否变化）；
- `rotation`：客户端当前朝向（弧度转换后的度）；
- `anchor→target方向`：从 anchor 位置看目标的方向 `atan2(target.x-anchor.x, target.z-anchor.z)`；
- `夹角`：`rotation` 与该方向的绝对夹角（0–180°）——若服务器用冻结位置做正面锥判定，这就是它实际看到的“偏差”。

若没有可用目标：`target=无，无法计算夹角`。

### 结束

每次 `TryReplayLatestPositionLocked` 补发成功后输出（正常到安全值、提前取消、关闭功能都会走这里）：

```text
[I-Ching-GL Fix] 移动读条几何诊断 结束：reason=已离开拦截窗口，仍在读条=False，本轮=22 包，
最大位移=0.88m，最大夹角=31.4°，末次夹角=30.9°，
最大anchor→target=20.15m，最大live→target=20.90m。
```

- `仍在读条=False`：补发时已不在读条 → 属于**提前取消**（安全值之前）；
- `仍在读条=True`：是到达安全值时插件主动恢复（正常边界）；
- `最大夹角/末次夹角`：本轮所有被拦截包采样到的最大/最后夹角；
- `最大anchor→target` / `最大live→target`：对应的最大距离；若失败时 anchor→target 已经明显超过技能距离，则说明是距离，否则支持夹角假说。

## 预期结论（如何读日志）

- 若 `仍在读条=False`（提前取消）那一条出现时 **最大夹角明显变大（例如 > 20–30°）**，而 `anchor→target` 与 `live→target` 差距很小 → **夹角超限**，下一步用 `anchor→target方向` 作为 `rotation` 发送（0x1D2 同时写 interpolateRotation）即可；
- 若失败时 `最大anchor→target` 明显变大或超过技能范围 → 距离问题（但用户用 3 秒窗口的旧实验否定过高概率）；
- 若失败时夹角很小、距离也稳定 → 不是几何，需要另查（例如服务器朝向刷新时序/旋转按周期量化）。

## 离线验证

- 新增 `MovingCastGeometry` 的纯函数测试：instance/handler 位置解码、朝向角 `atan2(dx,dz)`、夹角差的 0/180/跨 0 回绕、三维距离和水平距离；
- 测试总数 **105 → 123 项**，全部通过；
- `dotnet build -c Release`：0 警告 0 错误。
- 本轮**没有**改 `MovingCastRotationPatch`、`MovingCastPositionBuffer`、anchor 选取或任何发包行为；只额外写日志与读取 `player.Position` / `player.Rotation` / target。
