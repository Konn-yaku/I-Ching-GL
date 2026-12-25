using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace IChingGL.Fix;

public sealed class Plugin : IDalamudPlugin
{
    private const string CommandName = "/iching-fix";

    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IGameInteropProvider GameInteropProvider { get; private set; } = null!;
    [PluginService] internal static ISigScanner SigScanner { get; private set; } = null!;
    [PluginService] internal static IDataManager DataManager { get; private set; } = null!;
    [PluginService] internal static IObjectTable ObjectTable { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IChatGui ChatGui { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;

    private readonly PluginConfiguration config;
    private readonly SettingsStore settingsStore;
    private readonly WindowSystem windowSystem = new("I-Ching-GL Fix");
    private readonly ConfigWindow configWindow;
    private readonly ActionRangeService actionRangeService;
    private readonly MovingCastService movingCastService;

    public Plugin()
    {
        settingsStore = new SettingsStore(PluginInterface, Log);
        config = settingsStore.LoadOrCreate();
        configWindow = new ConfigWindow(config, settingsStore);
        windowSystem.AddWindow(configWindow);
        actionRangeService = new ActionRangeService(config, GameInteropProvider, DataManager, Log);
        movingCastService = new MovingCastService(config, GameInteropProvider, SigScanner, Log);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "打开 I-Ching-GL Fix 设置窗口。",
        });

        PluginInterface.UiBuilder.Draw += windowSystem.Draw;
        PluginInterface.UiBuilder.OpenMainUi += ToggleConfigWindow;
        PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigWindow;
        Framework.Update += movingCastService.OnFrameworkUpdate;

        Log.Information($"[I-Ching-GL Fix] 已加载（设置版本 {config.Version}）。原版 I-Ching-GL 必须禁用，避免重复 Hook。");
    }

    private void OnCommand(string command, string args)
    {
        configWindow.Toggle();
    }

    private void ToggleConfigWindow()
    {
        configWindow.Toggle();
    }

    public void Dispose()
    {
        Framework.Update -= movingCastService.OnFrameworkUpdate;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleConfigWindow;
        PluginInterface.UiBuilder.OpenConfigUi -= ToggleConfigWindow;
        PluginInterface.UiBuilder.Draw -= windowSystem.Draw;
        CommandManager.RemoveHandler(CommandName);
        movingCastService.Dispose();
        actionRangeService.Dispose();
        settingsStore.Save(config);
    }
}
