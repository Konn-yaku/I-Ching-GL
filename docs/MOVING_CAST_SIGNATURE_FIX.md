# 移动读条首次游戏内测试失败：签名与 opcode 定位修复

日期：2026-12-25

## 测试反馈与日志

用户在游戏内加载了首个 `0.1.0.0` 测试包。用户反馈：

- 技能距离正常；
- 重新打开游戏后设置能保存；
- 移动读条完全不生效，日志中有“无法确认客户端数据包版本”一类报错。

实际 Dalamud 日志（`%APPDATA%\XIVLauncherCN\dalamud.log`，2026-12-25 12:14）：

```text
12:14:05.445 [INF] [I-Ching-GL-Fix] [I-Ching-GL Fix] 技能距离 Hook 已安装。
12:14:05.479 [ERR] [I-Ching-GL-Fix] [I-Ching-GL Fix] 未能确认当前客户端的移动包编号，移动读条将保持关闭。
12:14:05.479 [INF] [I-Ching-GL-Fix] [I-Ching-GL Fix] 已加载（设置版本 1）。
```

日志还确认 `pluginConfigs\I-Ching-GL-Fix.json` 已创建并写入了设置（`Version=1`、两个功能启用、`ActionRangeBonus=2.0`、`MovingCastWindow=0.99`）。

## 根因

首个构建沿用了公开移植参考的扫描方式：

```text
normal  = ScanText("41 B8 ?? ?? ?? ?? F6 C2")
normalOpcode = Read<uint>(normal + 2)
```

对当前国服客户端 `ffxiv_dx11.exe`（2026-12-03，文件长度 `0x3182D00`，SHA-256
`15A24E8E26491B0CD0CB210897B8CC3540B786CF9D982E4102F6681FEFDB3FB4`）做只读字节扫描后发现，这个短签名有 **2 个匹配**：

| 匹配 | 文件偏移 | 实际字节 | `+2` 处的值 |
|---|---|---|---|
| 第一个（`ScanText` 返回） | `0x5F0B8E` | `41 B8 01 48 89 03 F6 C2` | `0x03894801`，不是 ushort opcode |
| 第二个（真正的目标） | `0x629FA0` | `41 B8 D2 01 00 00 F6 C2` | `0x1D2` |

`ISigScanner.ScanText` 只返回第一个匹配。第一个值大于 `ushort.MaxValue`，于是我们的校验直接进入“未能确认当前客户端的移动包编号”分支，**移动读条的发送包 Hook 和动作排队 Hook 都没有安装**。这解释了“完全不生效”以及用户看到的报错。

与此无关但同样核对过：原 `combat` 长签名 `... 41 8B D8` 在当前客户端只有 1 个匹配（文件偏移 `0x629EA0`，VA `0x14062AAA0`），`+81` 处读取到 `0x141`，是合法战斗位置 opcode；`SendPacketCall`、`UseAction` 和 `ActionRange` 签名也都各有 1 个匹配。因此本次失败点是 **normal 签名不唯一**。

公开移植参考里还有一条 `ModuleMemorySize != 0x380A000` 的版本白名单检查。当前国服客户端文件长度是 `0x3182D00`，那个检查会误拒当前版本；本插件没有照搬该检查。

## 修复

1. 把 normal 扫描改为完整的函数入口签名（与 combat 一样是版本相关的长签名）：

   ```text
   48 89 5C 24 ?? 48 89 74 24 ?? 57 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 48 8B F9 41 8B F0
   ```

   它在当前客户端唯一匹配文件偏移 `0x629F50`（VA `0x14062AB50`），反汇编显示入口后：

   ```text
   14062ab9d: shr dl, 0x6
   14062aba0: mov r8d, 0x1d2
   14062aba6: test dl, 0x1
   ```

   因此 normal opcode 从 `normal + 82` 读取（`0x1D2`）。

2. combat 保持原长签名 `... 41 8B D8`，从 `combat + 81` 读取（当前为 `0x141`）。
3. 失败日志增加 normal/combat 地址、读取是否成功、读取值、`moduleSize`，便于下一次从日志直接判断。
4. 成功时日志列出正常/战斗 opcode 的十进制与十六进制值。
5. 第一次拦截、恢复位置包发送时记录日志和本轮拦截数量，方便确认 Hook 是否真的触发。

## 离线验证状态

- 用当前客户端静态 EXE 重新扫描了所有用到的签名，并反汇编核对了 normal（`0x1D2`）与 combat（`0x141`）的立即数位置。
- 重新编译（0.1.1.0）无错误。
- 用户随后在 `0.1.1.0` 游戏内验证：移动读条已修复并能正常使用。日志确认插件正确读到 `0x1D2 / 0x141` 并安装了两个 Hook。
- 同一轮测试还发现连发炽炎时下一发偶尔被中断；这是动作请求暂存时机的问题，不是本文件中的签名问题，见 [MOVING_CAST_ACTION_QUEUE_FIX.md](MOVING_CAST_ACTION_QUEUE_FIX.md)。
