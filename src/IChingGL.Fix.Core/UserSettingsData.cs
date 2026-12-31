namespace IChingGL.Fix.Core;

/// <summary>
/// Persistent user settings only. Runtime hook addresses, signatures and state are intentionally excluded.
/// </summary>
public class UserSettingsData
{
    public const int CurrentVersion = 3;
    public const float DefaultResumeGuard = 0.4f;

    public int Version { get; set; } = CurrentVersion;
    public bool ActionRangeEnabled { get; set; }
    public float ActionRangeBonus { get; set; } = 2f;
    public bool MovingCastEnabled { get; set; }
    public float MovingCastWindow { get; set; } = 0.8f;
    public float MovingCastResumeGuard { get; set; } = DefaultResumeGuard;
    public bool MovingCastPreserveFacing { get; set; } = true;

    public void Normalize()
    {
        if (Version <= 0)
        {
            Version = 1;
        }

        if (Version < 2)
        {
            // Version 1 did not have the tail-resume guard.
            MovingCastResumeGuard = DefaultResumeGuard;
        }

        if (Version < 3)
        {
            // Version 2 did not have the rotation-preserving forwarding; it was whole-packet
            // drop only. Default to preserving the live facing for upgraded configs.
            MovingCastPreserveFacing = true;
        }

        if (Version != CurrentVersion)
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

        if (!float.IsFinite(MovingCastResumeGuard) || MovingCastResumeGuard < 0f)
        {
            MovingCastResumeGuard = DefaultResumeGuard;
        }
        MovingCastResumeGuard = Math.Clamp(MovingCastResumeGuard, 0f, 10f);
    }
}
