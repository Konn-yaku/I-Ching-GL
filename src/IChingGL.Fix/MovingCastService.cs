using System.Runtime.InteropServices;
using Dalamud;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using IChingGL.Fix.Core;

namespace IChingGL.Fix;

internal sealed class MovingCastService : IDisposable
{
    private const string SendPacketCallSignature =
        "E8 ?? ?? ?? ?? 84 ?? 74 ?? 48 ?? ?? C7 87 ?? ?? ?? ?? ?? ?? ?? ??";
    // Current CN client: the short instruction ("41 B8 ?? ?? ?? ?? F6 C2") has two matches
    // and ScanText returns the wrong one. This function prologue is unique; its normal
    // position opcode immediate is at +82 (0x1D2 on the tested client).
    private const string NormalPositionSignature =
        "48 89 5C 24 ?? 48 89 74 24 ?? 57 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 48 8B F9 41 8B F0";
    private const string CombatPositionSignature =
        "48 89 5C 24 ?? 48 89 74 24 ?? 57 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 48 8B F9 41 8B D8";

    private readonly PluginConfiguration config;
    private readonly IPluginLog log;
    private readonly Hook<SendPacketDelegate>? packetHook;
    private readonly uint normalPositionOpcode;
    private readonly uint combatPositionOpcode;

    private int suppressedInWindow;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.U1)]
    private delegate bool SendPacketDelegate(nint client, nint packet, uint third, uint fourth, bool priority);

    public MovingCastService(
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
            bool normalRead = SafeMemory.Read<uint>(normalAddress + 82, out normalPositionOpcode);
            bool combatRead = SafeMemory.Read<uint>(combatAddress + 81, out combatPositionOpcode);
            if (!normalRead ||
                !combatRead ||
                normalPositionOpcode == 0 ||
                combatPositionOpcode == 0 ||
                normalPositionOpcode > ushort.MaxValue ||
                combatPositionOpcode > ushort.MaxValue)
            {
                log.Error(
                    "[I-Ching-GL Fix] 未能确认当前客户端的移动包编号，移动读条将保持关闭。" +
                    $" normalAddr=0x{normalAddress:X}, normalRead={normalRead}, normalValue=0x{normalPositionOpcode:X};" +
                    $" combatAddr=0x{combatAddress:X}, combatRead={combatRead}, combatValue=0x{combatPositionOpcode:X};" +
                    $" moduleSize=0x{sigScanner.Module.ModuleMemorySize:X}.");
                return;
            }

            packetHook = gameInteropProvider.HookFromSignature<SendPacketDelegate>(
                SendPacketCallSignature,
                SendPacketDetour);
            packetHook.Enable();
            log.Information(
                $"[I-Ching-GL Fix] 移动读条发送包 Hook 已安装：普通 {normalPositionOpcode} (0x{normalPositionOpcode:X}) / " +
                $"战斗 {combatPositionOpcode} (0x{combatPositionOpcode:X})，moduleSize=0x{sigScanner.Module.ModuleMemorySize:X}。");
        }
        catch (Exception ex)
        {
            log.Error(ex, "[I-Ching-GL Fix] 移动读条初始化失败；该功能将保持关闭。");
        }
    }

    public void OnFrameworkUpdate(IFramework framework)
    {
        if (!config.MovingCastEnabled)
        {
            suppressedInWindow = 0;
            return;
        }

        if (suppressedInWindow > 0 && !IsSuppressionWindowActive(Plugin.ObjectTable.LocalPlayer))
        {
            int count = suppressedInWindow;
            suppressedInWindow = 0;
            log.Information(
                $"[I-Ching-GL Fix] 移动读条已到安全恢复点，恢复位置包发送；本轮共拦截 {count} 个位置包" +
                $"（窗口 {config.MovingCastWindow:F2}s，安全值 {config.MovingCastResumeGuard:F2}s）。");
        }
    }

    public void Dispose()
    {
        suppressedInWindow = 0;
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
            if (config.MovingCastEnabled && player is not null &&
                MovingCastPolicy.ShouldSuppress(
                    true,
                    player.IsCasting,
                    player.TotalCastTime,
                    player.CurrentCastTime,
                    config.MovingCastWindow,
                    config.MovingCastResumeGuard,
                    opcode,
                    normalPositionOpcode,
                    combatPositionOpcode))
            {
                if (suppressedInWindow == 0)
                {
                    float remaining = player.TotalCastTime - player.CurrentCastTime;
                    log.Information(
                        $"[I-Ching-GL Fix] 移动读条开始拦截位置包：opcode={opcode}，剩余读条={remaining:F3}s，" +
                        $"窗口={config.MovingCastWindow:F2}s，安全值={config.MovingCastResumeGuard:F2}s。");
                }
                suppressedInWindow++;
                return true;
            }
        }

        return packetHook.Original(client, packet, third, fourth, priority);
    }

    private bool IsSuppressionWindowActive(IPlayerCharacter? player)
    {
        if (!config.MovingCastEnabled || player is null)
        {
            return false;
        }

        return MovingCastPolicy.IsInSuppressionWindow(
            player.IsCasting,
            player.TotalCastTime,
            player.CurrentCastTime,
            config.MovingCastWindow,
            config.MovingCastResumeGuard);
    }
}
