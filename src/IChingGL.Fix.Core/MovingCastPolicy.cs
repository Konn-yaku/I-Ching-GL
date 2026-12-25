namespace IChingGL.Fix.Core;

public static class MovingCastPolicy
{
    public static bool ShouldSuppress(
        bool enabled,
        bool isCasting,
        float totalCastTime,
        float currentCastTime,
        float windowSeconds,
        ushort packetOpcode,
        uint normalPositionOpcode,
        uint combatPositionOpcode)
    {
        if (!enabled || !isCasting || !float.IsFinite(totalCastTime) || !float.IsFinite(currentCastTime) ||
            !float.IsFinite(windowSeconds) || windowSeconds <= 0f)
        {
            return false;
        }

        float remaining = totalCastTime - currentCastTime;
        if (remaining < 0f || remaining > windowSeconds)
        {
            return false;
        }

        return packetOpcode == normalPositionOpcode || packetOpcode == combatPositionOpcode;
    }
}
