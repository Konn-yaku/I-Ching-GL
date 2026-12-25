namespace IChingGL.Fix.Core;

/// <summary>
/// Persistent user settings only. Runtime hook addresses, signatures and state are intentionally excluded.
/// </summary>
public class UserSettingsData
{
    public const int CurrentVersion = 1;

    public int Version { get; set; } = CurrentVersion;
    public bool ActionRangeEnabled { get; set; }
    public float ActionRangeBonus { get; set; } = 2f;
    public bool MovingCastEnabled { get; set; }
    public float MovingCastWindow { get; set; } = 0.8f;

    public void Normalize()
    {
        if (Version <= 0)
        {
            Version = CurrentVersion;
        }

        if (!float.IsFinite(ActionRangeBonus) || ActionRangeBonus < 0f)
        {
            ActionRangeBonus = 2f;
        }

        if (!float.IsFinite(MovingCastWindow))
        {
            MovingCastWindow = 0.8f;
        }
        MovingCastWindow = Math.Clamp(MovingCastWindow, 0.05f, 10f);
    }
}
