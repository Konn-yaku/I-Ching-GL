# 两个模块的根因分析与修复技术路线

日期：2026-12-25
依据：本地生成的 `I-Ching-GL.recovered.dll`（未分发）、`decompiled/SamplePlugin/Hook/ActionRangeHook.cs`、`decompiled/SamplePlugin/Hook/NetRe.cs` 及公开移植 `MusicYYin/DalamudPlugins` PR #42。

## 1. 技能距离：+2 变 +3

### 根因

不是游戏距离取整，也不是 UI 的 `+2` 没有写进配置。原二进制的 `ActionRangeDetour` 中存在一个**硬编码阈值分支**：

- `Configuration.SirenActionRangeValue` 被读出后，会与 `2.0f` 比较；恢复后的源文件约在 `ActionRangeHook.cs:1629-1636`。
- 另一个返回路径中，原始距离返回值 `num77` 被加上一个固定 Float 常量 `3.0f`，约在 `ActionRangeHook.cs:1281-1293`。
- 这个 Float 常量不是猜测：对这段 XOR/BitConverter 还原后，32 位值为 `0x40400000`，即 `3.0f`；阈值常量的位模式为 `0x40000000`，即 `2.0f`。
- 原 UI 的提示文字也印证了这个设计：`突进技能无限制，其他技能会自动修正至+3`（解密后 token `0x0600138B`）。

因此设置 `+2` 时，实际进入的是“把额外距离修正为 3”的分支：**配置值 >= 2 被固定奖励 3.0 覆盖**。可以把等价逻辑理解成：

```csharp
if (SirenActionRangeValue >= 2f)
    return Original(a1) + 3f;
return Original(a1) + SirenActionRangeValue;
```

这段等价逻辑还省略了原方法的过滤条件；重点在于额外距离不是始终采用用户值。

### 已确定的修复方案

按 2026-12-25 的修正决定，改为“超过 3 才封顶，其余使用用户配置值”：

```csharp
if (SirenActionRangeValue > 3f)
    return Original(a1) + 3f;
return Original(a1) + SirenActionRangeValue;
```

在恢复后的 IL 中，与 `>= 3f` 等价（边界值 `3f` 两个分支结果相同），具体 IL 修改与验证结果见 [ACTION_RANGE_FIX.md](ACTION_RANGE_FIX.md)。

### 原有修复路线（已由上面方案取代）

1. 保留原有的筛选路径：技能表查找、`CanTargetHostile`、`AffectsPosition`、`SkipRowIds`（实测为 `34675, 3573, 2262, 29513`）等。
2. ~~删除 `>= 2f` 的固定 3 分支，统一为 `Original + 配置值`。~~ 该方案已被“超过 3 才封顶”的最终方案取代：

   ```csharp
   float original = Hook.Original(actionId);
   return original + configuration.SirenActionRangeValue;
   ```

   原方法需要保留的过滤条件仍在前面继续生效；不满足条件的路径必须 `return Original(a1)`。最终实现保留 `>3f` 时的 `+3f` 上限，不再保留 `>=2f` 就强制变成 3 的旧行为。
3. 在写入配置或 UI 控件处做范围校验（例如 0–3，步长 0.5），但**不要暗中把 2 改成 3**。界面上直接显示“当前额外距离 = 配置值”。
4. 回归测试：对 0 / 1 / 1.5 / 2 / 2.5 / 3 分别比较 `Original(id)` 与 Detour 返回值，确认当 `n` 设置时差值就是 `n`；同时回归非敌对技能、地面技能、跳过 RowId 和失败回退路径。
5. 若改成最小干净插件，不要直接照搬 MusicYYin 的 `GetActionRange`：公开移植版使用的是 `action.TargetArea` 判定，而恢复出的原二进制里有 `CanTargetHostile`、`AffectsPosition`、跳过列表。需要保留原版筛选规则，再只修额外距离的计算。

**优先级：** 低风险、局部修改；可先于移动读条完成。

## 2. 移动读条

### 2.1 原插件为什么完全不生效

恢复后的 `NetRe.SendPacketInternalDetour` 本身确实有“读条窗口内拦截位置包”的代码，但 **`NetRe` 对象没有被配置开关自动启动**：

1. UI 的“移动读条”复选框只读取/写回 `Configuration.SirenCastMove`；恢复后的 `MoveHackSettings.Draw` 中，读取该值的代理在约 `5854` 行，写回在约 `8735` 行。
2. 真正安装发送包 Hook 的代码在 `NetRe` 构造函数中：扫描发送包签名、`compSig.GetHook(detour)`，然后 `.Enable()`（`NetRe.cs:674-753`）。
3. 在全量反编译中，唯一创建/销毁 `NetRe` 的位置是 `IAMCommander.NetworkRe`（`IAMCommander.cs:13664-13701`）；它再写入 `HookManager.myNetRe`。
4. 因此只勾选 UI 复选框不会创建 `NetRe`，`SendPacketInternalDetour` 根本不会成为发送包 Hook 的 Detour。除非之前走过那条包体管理入口/命令，否则这个模块在结构上就是“没启动”。

验证方法：在 xllog 中查有没有原版的 `I-Ching 包体管理器已安装。`。如果没有，就能确认是生命周期/激活路径问题。若日志中有“已安装”，下一步才检查 `CompSig.GetHook` 是否扫描失败、Hook 是否为 null，或 `UpdatePositionInstance/UpdatePositionHandler` 是否为零。

另外，恢复后的 IL 扫描没有发现 `FrameCastTime` 的直接调用或 `ldftn` 引用；它负责更新的 `SirenCurrentCastTime` 很可能也不会刷新。但核心拦截条件用的是 `IsCasting` 和本地 `TotalCastTime/CurrentCastTime`，所以这个死代码不是“完全不生效”的主因。

### 2.2 按 MusicYYin 重写后仍会有的同步缺陷

公开移植 `IChingMovingCastService.InterceptPacket` 的行为和这个 LLM 描述一致：

- 只看本地 `player.IsCasting`、`TotalCastTime - CurrentCastTime` 与配置窗口；
- 只丢弃当前帧的移动包（`return true`，不调用 Original）；
- 不保存最终位置，不在读条结束后补发，不等待服务器确认，也不拦截下一条 ActionRequest。

结果是：读条尾段本地从 P0 移动到 P1，服务器还停留在 P0；读条结束、下一条 `ActionRequest` 先到，客户端随后恢复发送的位置包 P1 才到，服务器把这次位移算到新读条上，新读条因此被移动打断。窗口设为 0.8 或更小只是降低触发概率，不能消除根因。

### 2.3 修复路线

目标需要先明确：**先修到“下一发不会因为上一发的延迟位置包被打断”**，允许在两次读条之间多等一个位置同步短窗口；先不要承诺“最后 0.8 秒完全自由移动且无缝连发”。

#### 阶段 A：干净重写与自动生命周期

1. 新建独立的 `MovingCastService`（不沿用原 `NetRe` 的隐藏管理命令）：
   - `Framework.Update` 中根据 `SirenCastMove` 自动安装/启用/停用 Hook；
   - 关闭配置、卸载插件、角色为空、切换地图/副本、死亡、退出游戏时释放 Hook 和状态；
   - Hook 安装失败或签名/opcode 校验失败要写诊断日志，不静默失败。
2. 采用公开移植已经验证可用的发包签名与两个位置 opcode 扫描：
   - 普通位置包签名读取 offset 2；
   - 战斗位置包签名读取 offset 81；
   - 检查读出的 opcode 非零且不超过 `ushort.MaxValue`。
3. 继续用修复后的拦截状态机，而不是逐帧无条件吞包。

#### 阶段 B：同步状态机（先实现可用的安全版本）

建议状态：`Idle → Suppressing → Flushing → Release`。

1. **Suppressing**
   - 本地读条中、剩余时间在窗口内、opcode 是普通/战斗位置包时，保留**最新位置/可重放的移动包副本**，并设置 `dirtyPosition = true`；
   - 丢弃这次位置包，维持服务器上旧的 P0。
2. **读条结束**
   - 一旦 `IsCasting` 从 true 变 false：立刻停止吞位置包，允许正常移动包发送；
   - 若 `dirtyPosition` 为 true，进入 `Flushing`；若整个过程没有吞过位置包，直接回到 `Idle`，不增加延迟。
3. **主动补发位置**
   - 将最后保存的位置通过原始发送路径补发一次；
   - 优先调用游戏原先用于发送位置更新的原生函数/委托，避免自行拼接不稳定的包字节；
   - 如果只能重放，必须复制完整包并校验长度/序列号；不能保存随后会被复用的 `packet` 裸指针；
   - 大位移若造成服务器拉回，应分步发送多个中间位置，而不是一次跳到 P1。
4. **同步完成前拦住下一个 ActionRequest**
   - 在 `Flushing` 状态拦截动作请求；最好在高层的 `UseAction`/`ActionRequest` 入口拦截并排队参数，不能用普通发包钩子直接把请求静默丢掉；
   - 可见的成功判据是补发包已发出，且满足以下之一：观测到服务器读条结果/位置确认，或经过保守的同步等待时间（可设 100–200ms 起步，按实际延迟调整）；
   - 同步完成后只释放队首的一个动作；队列为空再回到 `Idle`；
   - 设置超时（例如 250–500ms）作为防卡死保险，超时后退出 Flushing 并写日志，不能永久禁止技能输入。

最小状态机示意：

```csharp
if (casting && remaining <= window && IsPositionPacket(opcode))
{
    SaveLatestPositionOrPacket(packet);
    dirtyPosition = true;
    return true;                         // 暂不发送位置
}

if (!casting && dirtyPosition)
{
    dirtyPosition = false;
    flushing = true;
    SendLatestPosition();                // 通过原生路径补发
}

if (flushing)
{
    if (IsActionRequest(opcode))
    {
        QueueAction(packet);
        return true;
    }
    if (SyncSettled() || TimedOut())
    {
        flushing = false;
        ReleaseOneQueuedAction();
    }
}

return Original(module, packet, a3, a4, priority);
```

**关键点：** “停止吞包”和“服务器已经看到 P1”不是同一件事。因此至少要保证一个可观察的同步窗口，并优先让下一个 `ActionRequest` 排在补发包之后。

#### 阶段 C：提高精度、减少队列迟疑

1. 在发包 Hook 中额外捕获服务器侧“旧读条结束/动作结果”的确认，而不是只依赖本地 `IsCasting` 结束；若无法可靠取到，保守使用本地结束 + 延迟窗口。
2. 若游戏里补发和下一个动作能在同一帧由同一发送路径按顺序发出，可先测试“先调用 Original 发位置、再放行 ActionRequest”的排序优化，减少固定等待；但必须保留超时和回退。
3. 记录诊断状态迁移：进入窗口、拦截数量、最终位置、补发时间、队列长度、等待耗时、超时原因。只在开发者日志输出，不刷屏。
4. 先在安全环境验证以下用例：
   - 读条期间没有移动：零延迟、零拦截；
   - 单个炎系读条尾段移动：服务器最终位置正确；
   - 连续两次炽炎、跨读条边界持续移动：第二个 ActionRequest 被延后到补发完成后，不再一开始就被打断；
   - 手动取消读条、死亡、切换地图、断线、关闭开关：状态清空，不补发旧位置；
   - 高延迟/丢包：超时后安全退出，不永久锁住技能。

### 2.4 建议的落地顺序

1. **先修技能距离**：删掉固定 `+3` 分支，确保 `配置 n` 就返回 `Original + n`。
2. **将 `NetRe` 重写为独立自动启动的 `MovingCastService`**：先把“按 MusicYYin 能安装、能吞包”跑通，且开启时自动安装 Hook。
3. **立即加入 `Flushing` 状态与 ActionRequest 排队**：不要只交付 MusicYYin 的无同步版本，否则只是把“完全不生效”变成“下一发随机被打断”。
4. 验证稳定后，再考虑服务器结果确认、分步补位置、降低队列等待；真正“最后 0.8 秒无缝自由移动”属于高风险增强项，不应作为首版验收标准。

## 3. 改动范围建议

从原插件代码结构看，继续直接改被 Agile.NET 平坦化的 `NetRe` 不划算：它和认证、包体管理、其他 Hook 混在一起。建议只保留/复刻这两个功能到一个小插件：

- 技能距离：复用原版的 Hook 地址/签名和筛选条件，只重写干净的 `float Detour(uint actionId)`；
- 移动读条：复用 MusicYYin 的签名扫描和 Hook 方式，但使用上述带 `Flushing` 与动作队列的状态机；
- 不复制原插件的登录、授权、其他战斗/移动/雷达模块。
