using Dalamud.Configuration;
using IChingGL.Fix.Core;

namespace IChingGL.Fix;

/// <summary>
/// Versioned Dalamud-persisted DTO. It contains user settings only.
/// </summary>
[Serializable]
public sealed class PluginConfiguration : UserSettingsData, IPluginConfiguration
{
}
