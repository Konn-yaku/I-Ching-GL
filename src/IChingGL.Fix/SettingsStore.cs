using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using IChingGL.Fix.Core;

namespace IChingGL.Fix;

internal sealed class SettingsStore
{
    private readonly IDalamudPluginInterface pluginInterface;
    private readonly IPluginLog log;

    public SettingsStore(IDalamudPluginInterface pluginInterface, IPluginLog log)
    {
        this.pluginInterface = pluginInterface;
        this.log = log;
    }

    public PluginConfiguration LoadOrCreate()
    {
        PluginConfiguration? config = null;
        try
        {
            config = pluginInterface.GetPluginConfig() as PluginConfiguration;
        }
        catch (Exception ex)
        {
            log.Error(ex, "[I-Ching-GL Fix] 读取设置失败，将使用默认设置。");
        }

        if (config is null)
        {
            config = new PluginConfiguration();
            Save(config);
            return config;
        }

        bool changed = false;
        if (config.Version > UserSettingsData.CurrentVersion)
        {
            log.Warning($"[I-Ching-GL Fix] 设置版本 {config.Version} 高于当前支持的版本 {UserSettingsData.CurrentVersion}，未识别部分可能被忽略。");
            config.Version = UserSettingsData.CurrentVersion;
            changed = true;
        }
        else if (config.Version < UserSettingsData.CurrentVersion)
        {
            // Version 1 is the first DTO schema. Future migrations belong here.
            config.Version = UserSettingsData.CurrentVersion;
            changed = true;
        }

        config.Normalize();
        if (changed)
        {
            Save(config);
        }

        return config;
    }

    public void Save(PluginConfiguration config)
    {
        config.Normalize();
        try
        {
            pluginInterface.SavePluginConfig(config);
        }
        catch (Exception ex)
        {
            log.Error(ex, "[I-Ching-GL Fix] 保存设置失败。");
        }
    }
}
