# RuntimeRecovery

用于在隔离的 .NET 10 进程中运行 I-Ching-GL 保护器的模块初始化器，比较映射前后的 PE 镜像，并把解密后的方法体/元数据写回 DLL 副本的小工具。

> **这不是通用脱壳器。** 它包含针对该版本 I-Ching-GL（0.1.6.6）的探针和固定方法 token，并会执行被分析程序集的保护器代码。只应对你合法持有的副本使用，建议放在隔离环境或测试账号环境中。

## 环境

- Windows x64
- .NET 10 SDK（项目目标为 `net10.0-windows`、x64）
- 一份完整的 I-Ching-GL 0.1.6.6 插件目录副本（带有 `ECommons.dll`、`System.Management.dll` 等插件目录依赖）
- 可解析 `Dalamud.dll`、`Dalamud.Bindings.ImGui.dll`、`FFXIVClientStructs.dll`、`Lumina.dll`、`Lumina.Excel.dll`、`TerraFX.Interop.Windows.dll` 等依赖的 XIVLauncherCN Hooks 目录

## 用法

在仓库根目录：

```powershell
dotnet build tools/RuntimeRecovery/RuntimeRecovery.csproj -c Release

New-Item -ItemType Directory -Force work | Out-Null
Copy-Item -Recurse '<你的 I-Ching-GL 插件目录>' 'work\I-Ching-GL'

dotnet tools/RuntimeRecovery/bin/Release/net10.0-windows/RuntimeRecovery.dll `
  'work\I-Ching-GL\I-Ching-GL.dll' `
  'work\recovered' `
  "$env:APPDATA\XIVLauncherCN\addon\Hooks\dev"
```

第三个参数是 Dalamud 依赖目录。如果当前 `%APPDATA%` 下的目录结构不同，请把它改成包含 `Dalamud.dll` 的实际 Hooks 目录（通常为 `addon\Hooks\dev` 或带版本号的子目录）。

## 输出

输出目录中会生成：

- `I-Ching-GL.recovered.dll`：将内存中的变化按原 PE 布局写回后的恢复 DLL，可用于 ILSpy/dnSpy 分析；
- `before.mem` / `after.mem`：模块初始化前后的映射镜像快照；
- `recovery-report.txt`：初始化结果、变化字节数、变化区间等；
- `bodies/*.il`：目标方法的恢复后 IL 字节（探针）；
- `config-getter-probe.txt`、`config-bool-helper-probe.txt`、`config-string-helper-probe.txt`、`config-string-fields.txt`、`netre-helper-probe.txt`、`string-helpers.tsv` 等：运行时探针结果；其中 `config-string-fields.txt` 包含插件 `Configuration` 中保存的原生 Hook 签名等字符串字段。

在本机 0.1.6.6 副本上，工具报告模块初始化成功并写回 5,203,066 字节变化，生成 DLL 的 SHA-256 为 `130D1F94CC6EBE99F026DC568686F713B32CB35ADDEB1EA1047D876C71DF2BD4`。不同运行时/依赖版本可能产生不同结果。

## 工作原理

1. 用默认 `AssemblyLoadContext` 加载 DLL 副本，并通过 `Resolving` 事件从插件目录和传入的 Dalamud 目录解析依赖；
2. 读取模块内存镜像作为 `before`；
3. 调用 `RuntimeHelpers.RunModuleConstructor`，让保护器自己的初始化方法解密方法体、恢复元数据（此过程会动态解析并调用 `VirtualProtect`）；
4. 读取 `after` 镜像，把变化的字节按原 PE 节表写回文件；
5. 用反射探针验证 `ActionRangeHook` / `CastHook` / `NetRe` 的方法体，并通过运行时切换标记值来解析代理 getter/setter 对应的配置字段。

## 注意

- 生成物包含原插件代码；请只留在本地，不要提交到 Git。仓库的 `.gitignore` 已排除 `decompiled/*.dll`、`work/` 和 `analysis/`。
- 反编译 C# 仍带有 Agile.NET 的控制流平坦化，不能当作清理后的原码。
- 这个工具只恢复方法体/元数据，不是可安装插件，也不执行修复逻辑。
