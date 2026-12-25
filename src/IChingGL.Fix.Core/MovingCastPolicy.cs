namespace IChingGL.Fix.Core;

public static class MovingCastPolicy
{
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
}
