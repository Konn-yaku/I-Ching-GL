# 0.1.3.1：开发警告“未注册主界面回调”的修复

日期：2026-12-25

## 现象

用户以开发插件（本地 DLL）方式加载 `0.1.3.0` 后，Dalamud 插件详情页显示 1 条开发警告：

```text
未注册主界面回调。若有主界面，可注册 UiBuilder.OpenMainUi 以便于外部打开。
```

截图中的来源路径为：

```text
D:\Codes\I-Ching-GL\dist\I-Ching-GL-Fix\I-Ching-GL-Fix.dll
```

## 原因

这是 Dalamud 对开发插件的接口完整性提示，不是运行时异常，也不影响已注册的 `/iching-fix` 命令、设置窗口、技能距离和移动读条 Hook。

`0.1.3.0` 只注册了 `UiBuilder.OpenConfigUi`：

```csharp
PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigWindow;
```

`UiBuilder.OpenMainUi` 是 Dalamud/其它插件请求“打开插件主界面”的标准回调。该入口没有订阅者时，插件安装器的主界面按钮或 IPC 调用无法打开窗口，开发插件列表就会显示这条警告。

## 修复

这个最小插件的设置窗口同时就是它的主界面，因此把 `OpenMainUi` 指向同一处理函数：

```csharp
// 构造函数
PluginInterface.UiBuilder.OpenMainUi += ToggleConfigWindow;

// Dispose()
PluginInterface.UiBuilder.OpenMainUi -= ToggleConfigWindow;
```

修复位于 `src/IChingGL.Fix/Plugin.cs`。不影响任何 Hook 参数、DTO 格式或游戏内行为。

## 发布

- 版本：`0.1.3.1`；
- 更新 GitHub Release 资产 `I-Ching-GL-Fix-0.1.3.1.zip`；
- 更新 `Konn-yaku/DalamudPlugins` 的 `pluginmaster.json` 与 README 到 `0.1.3.1`；
- `0.1.3.0` 的 Release 与历史记录保留。

## 验证

- 离线构建与 52 项核心逻辑测试通过；
- 新的 `0.1.3.1` 应不再出现该开发警告；
- 游戏内验证由用户完成。
