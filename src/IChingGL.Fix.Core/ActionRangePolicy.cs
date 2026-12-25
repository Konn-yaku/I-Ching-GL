namespace IChingGL.Fix.Core;

public static class ActionRangePolicy
{
    public const float MaxBonus = 3f;

    /// <summary>
    /// Applies the user's bonus to the native return value.
    /// 0..3 is honored exactly; values above 3 are capped at 3.
    /// </summary>
    public static float Apply(float originalRange, float configuredBonus)
    {
        if (!float.IsFinite(originalRange) || originalRange <= 0f || !float.IsFinite(configuredBonus) || configuredBonus <= 0f)
        {
            return originalRange;
        }

        float bonus = configuredBonus > MaxBonus ? MaxBonus : configuredBonus;
        return originalRange + bonus;
    }
}
