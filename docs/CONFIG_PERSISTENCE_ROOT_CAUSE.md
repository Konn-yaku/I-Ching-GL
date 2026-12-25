# 重启后功能自动关闭：根因与修复计划

日期：2026-12-25

## 结论

**主因是主设置对象 `SamplePlugin.Configuration` 从未接入持久化。**

插件启动时只通过 Dalamud 加载了 `SamplePlugin.ConfigurationToSave`。绝大多数功能开关——包括技能距离 `SirenActionRange`、移动读条 `SirenCastMove` 和它们对应的数值——都保存在 `Configuration` 中；重启后 `Configuration` 被重新构造为默认值，因此功能开关全部回到关闭状态。

这不是随机失效，也不是配置没有被写入权限。它是一个确定的持久化接线缺失问题。

## 代码证据

### 1. 只有 `ConfigurationToSave` 实现了持久化接口

恢复后源码中：

```csharp
public class Configuration
{
    // 技能距离、移动读条、速度、Hook 签名、运行时状态等大部分字段
}

public class ConfigurationToSave : IPluginConfiguration
{
    // bgblur、Version、SirenSetCastTime、通知选项、部分自动移动选项
}
```

全局搜索 `IPluginConfiguration` 的实现类，只有 `ConfigurationToSave`。`Configuration` 没有实现 `IPluginConfiguration`，也没有看到对它整体调用 `SavePluginConfig` 或 JSON 序列化的路径。

`ConfigurationToSave.Save()` 中的持久化调用是：

```csharp
dalamudPluginInterface.SavePluginConfig(this);
```

保存的是 `this`，即 `ConfigurationToSave`，不是运行时使用的 `Configuration`。

### 2. 启动加载路径只恢复 `ConfigurationToSave`

恢复后的 `Plugin` 初始化代码中可以看到：

```csharp
IPluginConfiguration? pluginConfig = PluginInterface.GetPluginConfig();
object obj = pluginConfig as ConfigurationToSave;
if (obj == null)
    obj = new ConfigurationToSave();
// 将 obj 赋给本插件的 ConfigurationToSave
```

而 `Configuration` 则另行构造后赋给插件：

```csharp
Configuration configuration = /* 新建默认 Configuration */;
// 赋给 this.Configuration
```

没有从磁盘反序列化 `Configuration` 的步骤。`ConfigLoader` 只处理几个附属文件（`UIConfig.json`、`action_move_config.json`、`targetInfo.json`），同样没有保存主 `Configuration`。

### 3. 磁盘文件与现象一致

本机实际配置目录 `%APPDATA%\XIVLauncherCN\pluginConfigs\I-Ching-GL.json` 仅包含：

```json
{
  "$type": "SamplePlugin.ConfigurationToSave, I-Ching-GL",
  "bgblur": 0.2,
  "Version": 0,
  "_statusBlacklist": [],
  "SirenSetCastTime": 1.0,
  "允许右下角通知提示": true,
  "允许通知栏目显示": true,
  "自启动移速": false,
  "自启动移速数值": 0.0,
  "移速最大加速度": false,
  "强制移动": false,
  "防击退": false,
  "KncokDistence": 0.0,
  "KnockTime": 0.0
}
```

没有 `SirenActionRange`、`SirenActionRangeValue`、`SirenCastMove` 等字段，文件修改时间也停留在初次配置附近，没有随界面功能开关变化。`UIConfig.json`、`action_move_config.json` 能保存，所以“部分附属配置存在”并不能说明主功能设置已持久化。

### 4. 为什么表现为“所有功能都关了”

`Configuration` 的公开布尔字段默认值为 `false`，数值字段为 `0`；重启后新建实例就是关闭状态。即使界面上一次明确勾选了功能，也只会改内存中的 `Configuration`。`ConfigurationToSave` 中的少数字段（如 `SirenSetCastTime`）会留存，但它们不包含主要功能开关。

此外，原 `ConfigurationToSave.Version` 为 `0`，没有真正的版本迁移框架；后续扩展保存字段时也需要处理旧文件兼容。

## 修复计划

### 方案选择

不推荐直接让整个 `Configuration` 实现 `IPluginConfiguration` 并原样序列化：它混有 Hook 签名、内存地址、运行时列表、非序列化状态等字段，体积大且容易把版本相关数据固化。

推荐引入一份**独立的持久化用户设置 DTO**，运行时 `Configuration` 只保存本次进程的状态，两者在启动/修改时同步。

### 步骤 1：定义可版本化的用户设置 DTO

例如 `UserSettings : IPluginConfiguration`：

```csharp
public sealed class UserSettings : IPluginConfiguration
{
    public int Version { get; set; } = 2;
    public bool ActionRangeEnabled { get; set; }
    public float ActionRangeBonus { get; set; } = 2f;
    public bool MovingCastEnabled { get; set; }
    public float MovingCastWindow { get; set; } = 0.8f;
    // 其他确实需要跨重启保存的用户选项
}
```

只放用户设置和必要版本号；不要放 `ActionRange` 签名、地址、运行时缓存、线程/对象引用等。

### 步骤 2：启动时加载并迁移旧配置

1. 先尝试 `PluginInterface.GetPluginConfig() as UserSettings`；
2. 新类型不存在时，读取旧的 `ConfigurationToSave` 作为迁移源；
3. 将旧的 `SirenSetCastTime` 等字段映射到新 DTO 对应字段；旧文件没有的新功能字段使用默认值；
4. 写回新 DTO 并记录一次迁移日志；写回前备份旧配置；
5. 把 DTO 的字段拷贝到运行时 `Configuration` 后再初始化 Hook。

因为同一个配置文件在过去带有 `$type: SamplePlugin.ConfigurationToSave`，迁移时不要先覆盖文件；应先成功读出旧类型，再另存/备份后写新类型。若担心类型切换风险，也可以使用新的独立文件名，例如 `UserSettings.json`，但需要保留旧字段的首次迁移。

### 步骤 3：让界面修改走同一个保存入口

- 所有功能开关、数值控件修改后更新运行时状态，同时更新 DTO；
- 每次改动后调用 `PluginInterface.SavePluginConfig(settings)`（或防抖 200–500ms 保存）；
- 在 `Dispose` 时再保存一次；
- 保存失败写日志，不要让异常中断绘制；
- 避免现在这种“UI 改了 `Configuration`，但实际持久化的却是另一个对象”的双轨状态。

### 步骤 4：版本与兜底

- 设置 `UserSettings.Version` 并写迁移函数；
- 读取失败/文件损坏时备份坏文件、回退默认设置并记录日志，不直接崩溃；
- 启动后校验数值范围（技能距离 0–3 或 0–可配置上限；移动窗口 0–总读条时间）；
- 为 UI 显示“已保存”状态或至少记录一次保存日志，便于排查。

### 步骤 5：验证清单

1. 旧版 `I-Ching-GL.json` 可迁移，`SirenSetCastTime` 等旧字段不丢失；
2. 打开技能距离（`Bonus=2`）和移动读条后退出游戏，检查配置文件包含对应字段；
3. 重启游戏后两功能仍为开启，且 UI 数值仍为 `2`；
4. 关闭功能后再重启，确认关闭状态同样被保存；
5. 删除/损坏配置文件时回退默认值且可以重新保存；
6. 模拟旧版本升级和新版本回退，确认不会解析失败或丢配置。

## 短期与长期

- **短期最小修复：** 扩展 `ConfigurationToSave`，加入需要持久化的功能字段，在启动时把这些字段拷回新的 `Configuration`，UI 修改时同步写入 `ConfigurationToSave` 并调用 `Save()`。这能快速解决用户可见的自动关闭问题，但会让保存对象继续混有历史字段。
- **推荐最终修复：** 用版本化的 `UserSettings` DTO 做唯一真相源，`Configuration` 作为进程内映射；这样技能距离和移动读条重写完成后能共享可靠的跨重启保存。

## 已在新最小插件中的实施（2026-12-25）

新插件使用独立 `InternalName`（`I-Ching-GL-Fix`），因此不复用旧 `ConfigurationToSave` 的 `$type` 配置文件，也不存在旧文件类型冲突。

- `src/IChingGL.Fix.Core/UserSettingsData.cs`：版本化 DTO（当前 `Version = 2`），包含技能距离、移动读条窗口、可调 `MovingCastResumeGuard`（0.1.3.0 新增，默认 0.4 秒）及规范化/迁移逻辑；
- `src/IChingGL.Fix/PluginConfiguration.cs`：DTO 的 Dalamud `IPluginConfiguration` 包装；
- `src/IChingGL.Fix/SettingsStore.cs`：启动加载、版本检查、创建默认值、每次修改后 `SavePluginConfig`；
- `src/IChingGL.Fix/ConfigWindow.cs`：复选框/滑条修改后保存，并在关闭窗口时再保存；
- 新配置保存到 `%APPDATA%\XIVLauncherCN\pluginConfigs\I-Ching-GL-Fix.json`。

离线测试验证了 DTO 默认值、规范化与 JSON 往返。用户随后在 `0.1.0.0` 游戏内测试中确认设置在重新打开游戏后仍能保存；并实际出现 `%APPDATA%\XIVLauncherCN\pluginConfigs\I-Ching-GL-Fix.json`，其中 `$type` 为 `IChingGL.Fix.PluginConfiguration, I-Ching-GL-Fix`，当时写有 `Version: 1`、`ActionRangeEnabled: true`、`ActionRangeBonus: 2.0`、`MovingCastEnabled: true`、`MovingCastWindow: 0.99`。该持久化路径已由用户验证。0.1.3.0 会把这个旧 Version 1 文件自动迁移为 Version 2 并保底补上 `MovingCastResumeGuard: 0.4`；此迁移目前只有离线逻辑测试，尚未由用户在游戏内验证。
