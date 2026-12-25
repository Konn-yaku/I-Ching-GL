using System.Runtime.InteropServices;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using IChingGL.Fix.Core;
using Lumina.Excel.Sheets;
using LuminaAction = Lumina.Excel.Sheets.Action;

namespace IChingGL.Fix;

internal sealed class ActionRangeService : IDisposable
{
    // Extracted from the original 0.1.6.6 Configuration.ActionRange signature.
    private const string ActionRangeSignature =
        "48 89 5C 24 ?? 57 48 ?? ?? ?? 48 ?? ?? ?? ?? ?? ?? 8B ?? 0F 29 74 24 20";

    private static readonly HashSet<uint> SkipRowIds = [34675u, 3573u, 2262u, 29513u];

    private readonly PluginConfiguration config;
    private readonly IDataManager dataManager;
    private readonly IPluginLog log;
    private readonly Hook<ActionRangeDelegate>? hook;
    private int faultLogged;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate float ActionRangeDelegate(uint actionId);

    public ActionRangeService(
        PluginConfiguration config,
        IGameInteropProvider gameInteropProvider,
        IDataManager dataManager,
        IPluginLog log)
    {
        this.config = config;
        this.dataManager = dataManager;
        this.log = log;

        try
        {
            hook = gameInteropProvider.HookFromSignature<ActionRangeDelegate>(
                ActionRangeSignature,
                ActionRangeDetour);
            hook.Enable();
            log.Information("[I-Ching-GL Fix] 技能距离 Hook 已安装。");
        }
        catch (Exception ex)
        {
            log.Error(ex, "[I-Ching-GL Fix] 技能距离 Hook 安装失败；该功能将保持关闭。");
        }
    }

    private float ActionRangeDetour(uint actionId)
    {
        if (hook is null)
        {
            return 0f;
        }

        float original = hook.Original(actionId);
        if (!config.ActionRangeEnabled || actionId == 0 || original <= 0f)
        {
            return original;
        }

        try
        {
            var sheet = dataManager.GetExcelSheet<LuminaAction>();
            if (sheet is null || !sheet.TryGetRow(actionId, out var action))
            {
                return original;
            }

            if (!action.CanTargetHostile || action.AffectsPosition || SkipRowIds.Contains(action.RowId))
            {
                return original;
            }

            return ActionRangePolicy.Apply(original, config.ActionRangeBonus);
        }
        catch (Exception ex)
        {
            if (Interlocked.Exchange(ref faultLogged, 1) == 0)
            {
                log.Error(ex, "[I-Ching-GL Fix] 技能距离 Detour 异常，已回退到原始返回值。");
            }
            return original;
        }
    }

    public void Dispose()
    {
        hook?.Dispose();
    }
}
