namespace IChingGL.Fix.Core;

public static class MovingCastPolicy
{
    /// <summary>
    /// While a suppressed position packet has not yet been resynced, an action request must be held
    /// even if the cast has not ended yet. This catches the next Fire IV requested during the tail
    /// of the current cast, before it can start a new cast ahead of the position flush.
    /// </summary>
    public static bool ShouldHoldAction(bool enabled, bool dirtyPosition, bool flushPending)
    {
        return enabled && (dirtyPosition || flushPending);
    }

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
