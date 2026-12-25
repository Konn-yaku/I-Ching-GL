using System.Runtime.InteropServices;
using Dalamud;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using Dalamud.Game.ClientState.Objects.SubKinds;
using FFXIVClientStructs.FFXIV.Client.Game;
using IChingGL.Fix.Core;

namespace IChingGL.Fix;

internal sealed class MovingCastService : IDisposable
{
    private const string SendPacketCallSignature =
        "E8 ?? ?? ?? ?? 84 ?? 74 ?? 48 ?? ?? C7 87 ?? ?? ?? ?? ?? ?? ?? ??";
    private const string NormalPositionSignature = "41 B8 ?? ?? ?? ?? F6 C2";
    private const string CombatPositionSignature =
        "48 89 5C 24 ?? 48 89 74 24 ?? 57 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 48 8B F9 41 8B D8";
    private const string UseActionSignature = "E8 ?? ?? ?? ?? B0 01 EB B6 ?? ?? ?? ?? ?? ?? ?? ?? ??";

    private readonly PluginConfiguration config;
    private readonly IPluginLog log;
    private readonly Hook<SendPacketDelegate>? packetHook;
    private readonly Hook<UseActionDelegate>? useActionHook;
    private readonly uint normalPositionOpcode;
    private readonly uint combatPositionOpcode;

    private bool dirtyPosition;
    private bool flushPending;
    private bool flushPacketForwarded;
    private long flushStartedAt;
    private PendingAction? pendingAction;

    private const int FlushMinWaitMs = 100;
    private const int FlushTimeoutMs = 500;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.U1)]
    private delegate bool SendPacketDelegate(nint client, nint packet, uint third, uint fourth, bool priority);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private unsafe delegate bool UseActionDelegate(
        ActionManager* actionManager,
        ActionType actionType,
        uint actionId,
        ulong targetId,
        uint extraParam,
        ActionManager.UseActionMode queueState,
        uint comboRouteId,
        bool* outOptAreaTargeted);

    private readonly record struct PendingAction(
        nint ActionManager,
        ActionType ActionType,
        uint ActionId,
        ulong TargetId,
        uint ExtraParam,
        ActionManager.UseActionMode QueueState,
        uint ComboRouteId);

    public unsafe MovingCastService(
        PluginConfiguration config,
        IGameInteropProvider gameInteropProvider,
        ISigScanner sigScanner,
        IPluginLog log)
    {
        this.config = config;
        this.log = log;

        try
        {
            nint normalAddress = sigScanner.ScanText(NormalPositionSignature);
            nint combatAddress = sigScanner.ScanText(CombatPositionSignature);
            if (!SafeMemory.Read<uint>(normalAddress + 2, out normalPositionOpcode) ||
                !SafeMemory.Read<uint>(combatAddress + 81, out combatPositionOpcode) ||
                normalPositionOpcode == 0 ||
                combatPositionOpcode == 0 ||
                normalPositionOpcode > ushort.MaxValue ||
                combatPositionOpcode > ushort.MaxValue)
            {
                log.Error("[I-Ching-GL Fix] 未能确认当前客户端的移动包编号，移动读条将保持关闭。");
                return;
            }

            packetHook = gameInteropProvider.HookFromSignature<SendPacketDelegate>(
                SendPacketCallSignature,
                SendPacketDetour);
            packetHook.Enable();
            log.Information($"[I-Ching-GL Fix] 移动读条发送包 Hook 已安装：普通 {normalPositionOpcode} / 战斗 {combatPositionOpcode}。");
        }
        catch (Exception ex)
        {
            log.Error(ex, "[I-Ching-GL Fix] 移动读条初始化失败；该功能将保持关闭。");
            return;
        }

        try
        {
            useActionHook = gameInteropProvider.HookFromSignature<UseActionDelegate>(
                UseActionSignature,
                UseActionDetour);
            useActionHook.Enable();
            log.Information("[I-Ching-GL Fix] 动作请求排队 Hook 已安装。");
        }
        catch (Exception ex)
        {
            // The position suppression is still useful without this optional gate; keep it fail-soft.
            log.Warning("[I-Ching-GL Fix] 动作请求排队 Hook 安装失败，移动读条仍可用，但无法保证下一发不会被延迟位置包打断。");
            log.Error(ex, "[I-Ching-GL Fix] 动作请求排队 Hook 异常。");
        }
    }

    public void OnFrameworkUpdate(IFramework framework)
    {
        if (!config.MovingCastEnabled)
        {
            ResetState();
            return;
        }

        var player = Plugin.ObjectTable.LocalPlayer;
        if (dirtyPosition && !flushPending && !IsSuppressionWindowActive(player))
        {
            BeginFlush();
        }

        if (flushPending)
        {
            long elapsed = Environment.TickCount64 - flushStartedAt;
            if (elapsed >= FlushTimeoutMs)
            {
                log.Warning("[I-Ching-GL Fix] 移动读条位置同步等待超时，已恢复动作请求。");
                CompleteFlush();
            }
            else if (flushPacketForwarded && elapsed >= FlushMinWaitMs)
            {
                CompleteFlush();
            }
        }

    }

    public unsafe void Dispose()
    {
        ResetState();
        useActionHook?.Dispose();
        packetHook?.Dispose();
    }

    private unsafe bool SendPacketDetour(nint client, nint packet, uint third, uint fourth, bool priority)
    {
        if (packetHook is null)
        {
            return false;
        }

        if (packet != 0)
        {
            ushort opcode = *(ushort*)packet;
            var player = Plugin.ObjectTable.LocalPlayer;
            bool casting = player?.IsCasting == true;
            bool isPositionPacket = opcode == normalPositionOpcode || opcode == combatPositionOpcode;

            if (config.MovingCastEnabled && casting && player is not null &&
                MovingCastPolicy.ShouldSuppress(
                    true,
                    casting,
                    player.TotalCastTime,
                    player.CurrentCastTime,
                    config.MovingCastWindow,
                    opcode,
                    normalPositionOpcode,
                    combatPositionOpcode))
            {
                dirtyPosition = true;
                return true;
            }

            // If a new cast has started (IsCasting never became false locally), the remaining-time
            // window is no longer active. Treat that transition as the end of the old cast.
            if (dirtyPosition && !flushPending && !IsSuppressionWindowActive(player))
            {
                BeginFlush();
            }

            if (flushPending && isPositionPacket)
            {
                // The natural post-cast position packet goes through; this is the resync flush.
                flushPacketForwarded = true;
            }
        }

        return packetHook.Original(client, packet, third, fourth, priority);
    }

    private unsafe bool UseActionDetour(
        ActionManager* actionManager,
        ActionType actionType,
        uint actionId,
        ulong targetId,
        uint extraParam,
        ActionManager.UseActionMode queueState,
        uint comboRouteId,
        bool* outOptAreaTargeted)
    {
        if (useActionHook is null)
        {
            return false;
        }

        if (config.MovingCastEnabled && dirtyPosition && !flushPending &&
            !IsSuppressionWindowActive(Plugin.ObjectTable.LocalPlayer))
        {
            // Close the old cast's state before deciding whether this action has to wait for resync.
            BeginFlush();
        }

        if (config.MovingCastEnabled && flushPending)
        {
            if (pendingAction is null)
            {
                pendingAction = new PendingAction(
                    (nint)actionManager,
                    actionType,
                    actionId,
                    targetId,
                    extraParam,
                    queueState,
                    comboRouteId);
            }
            return false;
        }

        return useActionHook.Original(
            actionManager,
            actionType,
            actionId,
            targetId,
            extraParam,
            queueState,
            comboRouteId,
            outOptAreaTargeted);
    }

    private void BeginFlush()
    {
        dirtyPosition = false;
        flushPending = true;
        flushPacketForwarded = false;
        flushStartedAt = Environment.TickCount64;
    }

    private void CompleteFlush()
    {
        flushPending = false;
        flushPacketForwarded = false;
        PendingAction? action = pendingAction;
        pendingAction = null;
        if (action is { } pending && useActionHook is not null)
        {
            unsafe
            {
                bool areaTargeted = false;
                useActionHook.Original(
                    (ActionManager*)pending.ActionManager,
                    pending.ActionType,
                    pending.ActionId,
                    pending.TargetId,
                    pending.ExtraParam,
                    pending.QueueState,
                    pending.ComboRouteId,
                    &areaTargeted);
            }
        }
    }

    private void ResetState()
    {
        dirtyPosition = false;
        flushPending = false;
        flushPacketForwarded = false;
        pendingAction = null;
    }

    private bool IsSuppressionWindowActive(IPlayerCharacter? player)
    {
        if (!config.MovingCastEnabled || player is null || !player.IsCasting)
        {
            return false;
        }

        float total = player.TotalCastTime;
        float current = player.CurrentCastTime;
        if (!float.IsFinite(total) || !float.IsFinite(current))
        {
            return false;
        }

        float remaining = total - current;
        return remaining >= 0f && remaining <= config.MovingCastWindow;
    }
}
