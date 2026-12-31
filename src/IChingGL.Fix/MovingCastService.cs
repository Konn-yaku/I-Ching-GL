using System.Runtime.InteropServices;
using System.Numerics;
using Dalamud;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using IChingGL.Fix.Core;

namespace IChingGL.Fix;

internal sealed class MovingCastService : IDisposable
{
    private const int MaxReplayAttempts = 3;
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
    private readonly object gate = new();
    private readonly MovingCastPositionBuffer positionBuffer = new();
    private nint pendingClient;
    private uint pendingThird;
    private uint pendingFourth;
    private bool pendingPriority;
    private int replayAttempts;
    private int rotationForwardedCount;
    private int rotationPatchFallbackCount;
    private bool rotationPatchFailureLogged;
    private byte[]? lastForwardedNormal;
    private byte[]? lastForwardedCombat;
    private bool geometryHasTarget;
    private bool geometryDiagnosticFailureLogged;
    private float geometryMaxAngleDegrees;
    private float geometryMaxAnchorTargetDistance;
    private float geometryMaxLiveTargetDistance;
    private float geometryMaxDisplacement;
    private float geometryLastAngleDegrees;
    private float geometryMaxClientAngleDegrees;
    private int geometryCompensatedCount;
    private int geometryFallbackCount;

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
        lock (gate)
        {
            var player = Plugin.ObjectTable.LocalPlayer;
            if (player is null)
            {
                lastForwardedNormal = null;
                lastForwardedCombat = null;
                if (positionBuffer.HasPending)
                {
                    AbandonPendingLocked("本地玩家已不可用");
                }
                return;
            }

            if (!positionBuffer.HasPending)
            {
                return;
            }

            if (IsSuppressionWindowActive(player))
            {
                return;
            }

            string reason = config.MovingCastEnabled ? "已离开拦截窗口" : "功能已关闭";
            TryReplayLatestPositionLocked(reason);
        }
    }

    public void Dispose()
    {
        lock (gate)
        {
            if (positionBuffer.HasPending)
            {
                try
                {
                    if (Plugin.ObjectTable.LocalPlayer is not null)
                    {
                        TryReplayLatestPositionLocked("插件卸载", retryOnFailure: false);
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex, "[I-Ching-GL Fix] 插件卸载时补发最后位置包失败。");
                }

                positionBuffer.Clear();
                replayAttempts = 0;
            }

            packetHook?.Dispose();
        }
    }

    private unsafe bool SendPacketDetour(nint client, nint packet, uint third, uint fourth, bool priority)
    {
        var hook = packetHook;
        if (hook is null)
        {
            return false;
        }

        if (packet == 0)
        {
            return hook.Original(client, packet, third, fourth, priority);
        }

        ushort opcode = *(ushort*)packet;
        lock (gate)
        {
            int captureLength = MovingCastPolicy.GetPositionCaptureLength(
                opcode, normalPositionOpcode, combatPositionOpcode);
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
                if (captureLength > 0)
                {
                    byte[]? snapshot = null;
                    bool recorded = false;
                    float sentRotationRadians = player.Rotation;
                    bool facingCompensated = false;
                    try
                    {
                        snapshot = new byte[captureLength];
                        Marshal.Copy(packet, snapshot, 0, captureLength);
                        pendingClient = client;
                        pendingThird = third;
                        pendingFourth = fourth;
                        pendingPriority = priority;
                        // The frozen template is the last position state the server actually
                        // acknowledged before this window, not the first suppressed packet
                        // (which may already contain the player's first moved state).
                        int count = positionBuffer.Record(snapshot, GetLastForwardedState(opcode));
                        recorded = true;

                        if (count == 1)
                        {
                            rotationForwardedCount = 0;
                            rotationPatchFallbackCount = 0;
                            ResetGeometryDiagnostics();
                            float remaining = player.TotalCastTime - player.CurrentCastTime;
                            log.Information(
                                $"[I-Ching-GL Fix] 移动读条开始拦截位置包：opcode={opcode}，剩余读条={remaining:F3}s，" +
                                $"窗口={config.MovingCastWindow:F2}s，安全值={config.MovingCastResumeGuard:F2}s，" +
                                $"保留实时朝向={(config.MovingCastPreserveFacing ? "开" : "关")}。");
                        }

                        var anchor = positionBuffer.FrozenAnchor;
                        if (config.MovingCastPreserveFacing && anchor is not null &&
                            TryGetAnchorFacing(player, opcode, anchor, out float anchorFacing))
                        {
                            sentRotationRadians = anchorFacing;
                            facingCompensated = true;
                        }

                        UpdateGeometryDiagnostics(player, opcode, count == 1, sentRotationRadians, facingCompensated);
                    }
                    catch (Exception ex)
                    {
                        // Never turn a diagnostic/buffering failure into a broken client send.
                        log.Error(ex, "[I-Ching-GL Fix] 保存待补发的位置包失败；本次位置包将按原路径发送。");
                    }

                    if (recorded && snapshot is not null)
                    {
                        if (config.MovingCastPreserveFacing)
                        {
                            var anchor = positionBuffer.FrozenAnchor;
                            if (anchor is not null &&
                                MovingCastRotationPatch.TryBuildPatched(
                                    snapshot,
                                    anchor,
                                    opcode,
                                    normalPositionOpcode,
                                    combatPositionOpcode,
                                    out byte[] patched))
                            {
                                try
                                {
                                    if (facingCompensated &&
                                        !MovingCastRotationPatch.TryWriteRotation(
                                            patched,
                                            opcode,
                                            normalPositionOpcode,
                                            combatPositionOpcode,
                                            sentRotationRadians))
                                    {
                                        log.Error("[I-Ching-GL Fix] 写入 anchor 朝向失败；本包将使用 live rotation 发送。");
                                    }

                                    bool sent;
                                    fixed (byte* patchedPointer = patched)
                                    {
                                        sent = hook.Original(client, (nint)patchedPointer, third, fourth, priority);
                                    }

                                    rotationForwardedCount++;
                                    return sent;
                                }
                                catch (Exception ex)
                                {
                                    rotationPatchFallbackCount++;
                                    log.Error(ex, "[I-Ching-GL Fix] 发送保留朝向的补丁位置包时发生异常；本次退回整包丢弃。");
                                }
                            }
                            else
                            {
                                rotationPatchFallbackCount++;
                                if (!rotationPatchFailureLogged)
                                {
                                    rotationPatchFailureLogged = true;
                                    log.Warning(
                                        $"[I-Ching-GL Fix] 未能生成保留朝向的补丁位置包（opcode={opcode}，" +
                                        $"captureLength={captureLength}，anchorAvailable={anchor is not null}）；" +
                                        "该包退回为整包丢弃。");
                                }
                            }
                        }

                        return true;
                    }
                }
            }

            if (positionBuffer.HasPending && !IsSuppressionWindowActive(player))
            {
                if (player is null)
                {
                    AbandonPendingLocked("本地玩家已不可用");
                }
                else
                {
                    TryReplayLatestPositionLocked(
                        config.MovingCastEnabled ? "已离开拦截窗口" : "功能已关闭");
                }
            }

            // Any position packet that takes the normal path is the newest state the server
            // actually knows. Keep it as the template for the next suppression round.
            byte[]? outgoingSnapshot = null;
            if (captureLength > 0)
            {
                outgoingSnapshot = new byte[captureLength];
                Marshal.Copy(packet, outgoingSnapshot, 0, captureLength);
            }

            bool forwarded = hook.Original(client, packet, third, fourth, priority);
            if (forwarded && outgoingSnapshot is not null)
            {
                RememberLastForwarded(outgoingSnapshot, opcode);
            }

            return forwarded;
        }
    }

    private byte[]? GetLastForwardedState(ushort opcode)
    {
        if (opcode == normalPositionOpcode)
        {
            return lastForwardedNormal;
        }

        if (opcode == combatPositionOpcode)
        {
            return lastForwardedCombat;
        }

        return null;
    }

    private void RememberLastForwarded(byte[] snapshot, ushort opcode)
    {
        if (opcode == normalPositionOpcode)
        {
            lastForwardedNormal = snapshot;
        }
        else if (opcode == combatPositionOpcode)
        {
            lastForwardedCombat = snapshot;
        }
    }

    private bool TryGetAnchorFacing(
        IPlayerCharacter player,
        ushort opcode,
        byte[] anchor,
        out float rotationRadians)
    {
        rotationRadians = 0f;
        try
        {
            if (!MovingCastGeometry.TryReadPosition(
                    anchor, opcode, normalPositionOpcode, combatPositionOpcode, out var anchorPos))
            {
                return false;
            }

            uint targetId = (uint)player.TargetObjectId;
            if (targetId == 0 || targetId == (uint)player.GameObjectId)
            {
                return false;
            }

            var target = Plugin.ObjectTable.SearchByEntityId(targetId);
            if (target is null)
            {
                return false;
            }

            var targetPos = target.Position;
            if (!MovingCastGeometry.TryComputeAnchorFacing(anchorPos, targetPos, out float bearing))
            {
                return false;
            }

            rotationRadians = bearing;
            return true;
        }
        catch (Exception ex)
        {
            if (!geometryDiagnosticFailureLogged)
            {
                geometryDiagnosticFailureLogged = true;
                log.Warning(ex, "[I-Ching-GL Fix] 计算 anchor→目标朝向失败，本包回退 live rotation。");
            }

            return false;
        }
    }

    private void ResetGeometryDiagnostics()
    {
        geometryHasTarget = false;
        geometryMaxAngleDegrees = 0f;
        geometryMaxAnchorTargetDistance = 0f;
        geometryMaxLiveTargetDistance = 0f;
        geometryMaxDisplacement = 0f;
        geometryLastAngleDegrees = 0f;
        geometryMaxClientAngleDegrees = 0f;
        geometryCompensatedCount = 0;
        geometryFallbackCount = 0;
    }

    /// <summary>
    /// Read-only diagnostics for the residual "cancelled around 0.45s" issue. We compare the
    /// rotation actually sent in the patched packet (anchor-facing when compensation succeeds)
    /// with the direction from the frozen anchor to the current target. The client rotation is
    /// logged too for comparison; it follows the movement direction while moving.
    /// </summary>
    private void UpdateGeometryDiagnostics(
        IPlayerCharacter player,
        ushort opcode,
        bool firstPacket,
        float sentRotationRadians,
        bool facingCompensated)
    {
        try
        {
            var anchor = positionBuffer.FrozenAnchor;
            if (anchor is null ||
                !MovingCastGeometry.TryReadPosition(
                    anchor, opcode, normalPositionOpcode, combatPositionOpcode, out var anchorPos))
            {
                return;
            }

            var livePos = player.Position;
            float displacement = MovingCastGeometry.Distance(anchorPos, livePos);
            geometryMaxDisplacement = MathF.Max(geometryMaxDisplacement, displacement);

            bool hasTarget = false;
            Vector3 targetPos = default;
            uint targetId = (uint)player.TargetObjectId;
            if (targetId != 0)
            {
                var target = Plugin.ObjectTable.SearchByEntityId(targetId);
                if (target is not null)
                {
                    targetPos = target.Position;
                    hasTarget = true;
                }
            }

            float sentAngle = 0f;
            float clientAngle = 0f;
            if (hasTarget)
            {
                float bearing = MovingCastGeometry.BearingRadians(anchorPos, targetPos);
                sentAngle = MovingCastGeometry.AngleDeltaDegrees(sentRotationRadians, bearing);
                clientAngle = MovingCastGeometry.AngleDeltaDegrees(player.Rotation, bearing);
                float anchorTarget = MovingCastGeometry.Distance(anchorPos, targetPos);
                float liveTarget = MovingCastGeometry.Distance(livePos, targetPos);

                geometryHasTarget = true;
                geometryLastAngleDegrees = sentAngle;
                geometryMaxAngleDegrees = MathF.Max(geometryMaxAngleDegrees, sentAngle);
                geometryMaxClientAngleDegrees = MathF.Max(geometryMaxClientAngleDegrees, clientAngle);
                geometryMaxAnchorTargetDistance = MathF.Max(geometryMaxAnchorTargetDistance, anchorTarget);
                geometryMaxLiveTargetDistance = MathF.Max(geometryMaxLiveTargetDistance, liveTarget);
            }

            if (facingCompensated)
            {
                geometryCompensatedCount++;
            }
            else
            {
                geometryFallbackCount++;
            }

            if (!firstPacket)
            {
                return;
            }

            float remaining = player.TotalCastTime - player.CurrentCastTime;
            if (hasTarget)
            {
                float bearing = MovingCastGeometry.BearingRadians(anchorPos, targetPos);
                log.Information(
                    $"[I-Ching-GL Fix] 移动读条几何诊断 开始：opcode={opcode}，剩余读条={remaining:F3}s，" +
                    $"targetId=0x{targetId:X}，" +
                    $"anchor=({anchorPos.X:F2},{anchorPos.Y:F2},{anchorPos.Z:F2})，" +
                    $"live=({livePos.X:F2},{livePos.Y:F2},{livePos.Z:F2})，位移={displacement:F2}m，" +
                    $"target=({targetPos.X:F2},{targetPos.Y:F2},{targetPos.Z:F2})，" +
                    $"anchor→target={MovingCastGeometry.Distance(anchorPos, targetPos):F2}m，" +
                    $"live→target={MovingCastGeometry.Distance(livePos, targetPos):F2}m，" +
                    $"客户端rotation={MovingCastGeometry.RadiansToDegrees(player.Rotation):F1}°，" +
                    $"发送rotation={MovingCastGeometry.RadiansToDegrees(sentRotationRadians):F1}°" +
                    $"（{(facingCompensated ? "anchor→target" : "live 回退")}），" +
                    $"anchor→target方向={MovingCastGeometry.RadiansToDegrees(bearing):F1}°，" +
                    $"发送夹角={sentAngle:F1}°，客户端夹角={clientAngle:F1}°。");
            }
            else
            {
                log.Information(
                    $"[I-Ching-GL Fix] 移动读条几何诊断 开始：opcode={opcode}，剩余读条={remaining:F3}s，target=无，" +
                    $"anchor=({anchorPos.X:F2},{anchorPos.Y:F2},{anchorPos.Z:F2})，" +
                    $"live=({livePos.X:F2},{livePos.Y:F2},{livePos.Z:F2})，位移={displacement:F2}m，" +
                    $"发送rotation={MovingCastGeometry.RadiansToDegrees(sentRotationRadians):F1}°（live 回退），无法计算夹角。");
            }
        }
        catch (Exception ex)
        {
            if (!geometryDiagnosticFailureLogged)
            {
                geometryDiagnosticFailureLogged = true;
                log.Warning(ex, "[I-Ching-GL Fix] 几何诊断日志记录失败（不影响读条和发包）。");
            }
        }
    }

    private void LogGeometryDiagnosticsSummary(string reason, int packetCount)
    {
        try
        {
            var player = Plugin.ObjectTable.LocalPlayer;
            string casting = player is null ? "player=null" : $"仍在读条={player.IsCasting}";
            string geometry = geometryHasTarget
                ? $"最大发送夹角={geometryMaxAngleDegrees:F1}°，末次发送夹角={geometryLastAngleDegrees:F1}°，" +
                  $"最大客户端夹角={geometryMaxClientAngleDegrees:F1}°，" +
                  $"最大anchor→target={geometryMaxAnchorTargetDistance:F2}m，" +
                  $"最大live→target={geometryMaxLiveTargetDistance:F2}m"
                : "没有可用目标，夹角未计算";
            log.Information(
                $"[I-Ching-GL Fix] 移动读条几何诊断 结束：reason={reason}，{casting}，本轮={packetCount} 包，" +
                $"朝向补偿 {geometryCompensatedCount} 包 / 回退 live {geometryFallbackCount} 包，" +
                $"最大位移={geometryMaxDisplacement:F2}m，{geometry}。");
        }
        catch (Exception ex)
        {
            if (!geometryDiagnosticFailureLogged)
            {
                geometryDiagnosticFailureLogged = true;
                log.Warning(ex, "[I-Ching-GL Fix] 几何诊断汇总日志记录失败（不影响读条和发包）。");
            }
        }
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

    private unsafe void TryReplayLatestPositionLocked(string reason, bool retryOnFailure = true)
    {
        byte[]? pending = positionBuffer.LatestPacket;
        if (pending is null || packetHook is null)
        {
            return;
        }

        replayAttempts++;
        bool sent = false;
        try
        {
            fixed (byte* pendingPointer = pending)
            {
                sent = packetHook.Original(
                    pendingClient,
                    (nint)pendingPointer,
                    pendingThird,
                    pendingFourth,
                    pendingPriority);
            }
        }
        catch (Exception ex)
        {
            log.Error(ex, $"[I-Ching-GL Fix] 补发最后位置包时发生异常（尝试 {replayAttempts}/{MaxReplayAttempts}）。");
        }

        if (sent)
        {
            int count = positionBuffer.SuppressedCount;
            int bytes = pending.Length;
            int forwarded = rotationForwardedCount;
            int fallback = rotationPatchFallbackCount;
            if (pending.Length >= 2)
            {
                ushort pendingOpcode = (ushort)(pending[0] | (pending[1] << 8));
                RememberLastForwarded(pending, pendingOpcode);
            }
            positionBuffer.Clear();
            replayAttempts = 0;
            rotationForwardedCount = 0;
            rotationPatchFallbackCount = 0;
            log.Information(
                $"[I-Ching-GL Fix] 移动读条恢复位置发送（{reason}），已补发最后位置包；" +
                $"本轮共拦截 {count} 个位置包，补发 {bytes} 字节" +
                $"（窗口 {config.MovingCastWindow:F2}s，安全值 {config.MovingCastResumeGuard:F2}s），" +
                $"保留实时朝向转发 {forwarded} 个" +
                (fallback > 0 ? $"、回退整包丢弃 {fallback} 个" : string.Empty) + "。");
            LogGeometryDiagnosticsSummary(reason, count);
            return;
        }

        if (retryOnFailure && replayAttempts < MaxReplayAttempts)
        {
            log.Warning(
                $"[I-Ching-GL Fix] 补发最后位置包未成功（尝试 {replayAttempts}/{MaxReplayAttempts}）；" +
                "将在后续帧继续重试。");
            return;
        }

        int droppedCount = positionBuffer.SuppressedCount;
        positionBuffer.Clear();
        replayAttempts = 0;
        if (!retryOnFailure)
        {
            log.Error(
                $"[I-Ching-GL Fix] 补发最后位置包失败（{reason}），已放弃；" +
                $"本轮拦截 {droppedCount} 个位置包。");
            return;
        }

        log.Error(
            $"[I-Ching-GL Fix] 补发最后位置包连续失败 {MaxReplayAttempts} 次，已放弃；" +
            $"本轮拦截 {droppedCount} 个位置包。服务器位置可能尚未同步，请反馈日志。");
    }

    private void AbandonPendingLocked(string reason)
    {
        if (!positionBuffer.HasPending)
        {
            return;
        }

        int count = positionBuffer.SuppressedCount;
        positionBuffer.Clear();
        replayAttempts = 0;
        lastForwardedNormal = null;
        lastForwardedCombat = null;
        log.Warning(
            $"[I-Ching-GL Fix] 放弃补发最后位置包（{reason}）；本轮已拦截 {count} 个位置包。");
    }
}
