namespace IChingGL.Fix.Core;

public static class MovingCastPolicy
{
    // ZoneClient.SendPacket does not expose a packet length. These sizes come from the two
    // movement packet layouts already used by the previous capture/replay prototype: the
    // handler buffer is 64 bytes (52 bytes used plus slack), the instance buffer 72 bytes.
    public const int UpdatePositionHandlerCaptureBytes = 64;
    public const int UpdatePositionInstanceCaptureBytes = 72;

    public static bool IsInSuppressionWindow(
        bool isCasting,
        float totalCastTime,
        float currentCastTime,
        float windowSeconds,
        float resumeGuardSeconds)
    {
        if (!isCasting || !float.IsFinite(totalCastTime) || !float.IsFinite(currentCastTime) ||
            !float.IsFinite(windowSeconds) || windowSeconds <= 0f ||
            !float.IsFinite(resumeGuardSeconds) || resumeGuardSeconds < 0f)
        {
            return false;
        }

        float remaining = totalCastTime - currentCastTime;
        return remaining >= 0f && remaining <= windowSeconds && remaining > resumeGuardSeconds;
    }

    public static bool ShouldSuppress(
        bool enabled,
        bool isCasting,
        float totalCastTime,
        float currentCastTime,
        float windowSeconds,
        float resumeGuardSeconds,
        ushort packetOpcode,
        uint normalPositionOpcode,
        uint combatPositionOpcode)
    {
        if (!enabled || !IsInSuppressionWindow(
                isCasting, totalCastTime, currentCastTime, windowSeconds, resumeGuardSeconds))
        {
            return false;
        }

        return packetOpcode == normalPositionOpcode || packetOpcode == combatPositionOpcode;
    }

    /// <summary>
    /// Number of bytes to copy from a suppressed packet. The legacy "normal"/"combat" names in
    /// this project map to the original plugin's UpdatePositionInstance (first scan) and
    /// UpdatePositionHandler (second scan) respectively, including their different layouts.
    /// </summary>
    public static int GetPositionCaptureLength(
        ushort packetOpcode,
        uint normalPositionOpcode,
        uint combatPositionOpcode)
    {
        if (packetOpcode == normalPositionOpcode)
        {
            return UpdatePositionInstanceCaptureBytes;
        }

        if (packetOpcode == combatPositionOpcode)
        {
            return UpdatePositionHandlerCaptureBytes;
        }

        return 0;
    }
}
