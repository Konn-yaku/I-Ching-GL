using System.Text.Json;
using IChingGL.Fix.Core;

var checks = 0;

void Check(bool condition, string name)
{
    checks++;
    if (!condition)
    {
        throw new InvalidOperationException("FAILED: " + name);
    }
}

void Near(float actual, float expected, string name)
{
    Check(Math.Abs(actual - expected) < 0.0001f, name + " (actual=" + actual + ", expected=" + expected + ")");
}

// The bug this project fixes: a configured +2 must yield +2, not +3.
Near(ActionRangePolicy.Apply(20f, 2f), 22f, "bonus 2 is honored");
Near(ActionRangePolicy.Apply(20f, 1f), 21f, "bonus 1");
Near(ActionRangePolicy.Apply(20f, 1.5f), 21.5f, "bonus 1.5");
Near(ActionRangePolicy.Apply(20f, 2.5f), 22.5f, "bonus 2.5");
Near(ActionRangePolicy.Apply(20f, 3f), 23f, "bonus 3");
Near(ActionRangePolicy.Apply(20f, 3.01f), 23f, "bonus above 3 is capped");
Near(ActionRangePolicy.Apply(20f, 100f), 23f, "large bonus is capped");
Near(ActionRangePolicy.Apply(20f, 0f), 20f, "zero bonus");
Near(ActionRangePolicy.Apply(20f, -2f), 20f, "negative bonus ignored");
Near(ActionRangePolicy.Apply(0f, 2f), 0f, "zero native range stays zero");
Near(ActionRangePolicy.Apply(-1f, 2f), -1f, "invalid native range stays original");
Near(ActionRangePolicy.Apply(20f, float.NaN), 20f, "NaN bonus ignored");

// Moving-cast predicate: local cast state, remaining window, tail-resume guard, and position opcode.
Check(MovingCastPolicy.ShouldSuppress(true, true, 3f, 2.5f, 0.8f, 0.4f, 100, 100, 200), "suppress normal position in window");
Check(MovingCastPolicy.ShouldSuppress(true, true, 3f, 2.5f, 0.8f, 0.4f, 200, 100, 200), "suppress combat position in window");
Check(!MovingCastPolicy.ShouldSuppress(false, true, 3f, 2.5f, 0.8f, 0.4f, 100, 100, 200), "disabled never suppresses");
Check(!MovingCastPolicy.ShouldSuppress(true, false, 3f, 2.5f, 0.8f, 0.4f, 100, 100, 200), "not casting never suppresses");
Check(!MovingCastPolicy.ShouldSuppress(true, true, 3f, 2f, 0.8f, 0.4f, 100, 100, 200), "outside window does not suppress");
Check(!MovingCastPolicy.ShouldSuppress(true, true, 3f, 3.1f, 0.8f, 0.4f, 100, 100, 200), "negative remaining does not suppress");
Check(!MovingCastPolicy.ShouldSuppress(true, true, 3f, 2.5f, 0.8f, 0.4f, 999, 100, 200), "other opcode passes through");
Check(!MovingCastPolicy.ShouldSuppress(true, true, float.NaN, 2.5f, 0.8f, 0.4f, 100, 100, 200), "NaN cast times do not suppress");
Check(!MovingCastPolicy.ShouldSuppress(true, true, 3f, 2.5f, 0f, 0.4f, 100, 100, 200), "zero window does not suppress");

// A suppressed location must be copied and kept until the same round leaves the window.
// This is the regression case: move during remaining 2s..1s, stop, then reach the guard.
var replay = new MovingCastPositionBuffer();
Check(!replay.HasPending && replay.SuppressedCount == 0, "replay buffer starts empty");
byte[] earlierPosition = [0xD2, 0x01, 0x00, 0x01];
byte[] finalPosition = [0xD2, 0x01, 0x00, 0x02];
Check(replay.Record(earlierPosition) == 1, "first suppressed packet starts round count");
Check(replay.Record(finalPosition) == 2, "second suppressed packet increments round count");
Check(ReferenceEquals(replay.LatestPacket, finalPosition), "latest suppressed position is retained");
Check(replay.HasPending && replay.SuppressedCount == 2, "pending final position survives until restore");
Check(ReferenceEquals(replay.LatestPacket, finalPosition), "no extra position packet is required after stopping");
Check(replay.Record([0xD2, 0x01, 0x00, 0x03]) == 3, "continuing to move replaces the pending position");
Check(replay.LatestPacket![3] == 3, "newer position wins over the earlier pending position");
replay.Clear();
Check(!replay.HasPending && replay.SuppressedCount == 0, "successful replay clears pending state");
Check(replay.Record(earlierPosition) == 1, "next cast starts a fresh count");

// The two movement packets have different capture sizes in the original plugin's naming:
// normal/Instance (0x1D2) needs 72 bytes; combat/Handler (0x141) needs 64 bytes.
Check(MovingCastPolicy.GetPositionCaptureLength(100, 100, 200) == MovingCastPolicy.UpdatePositionInstanceCaptureBytes,
    "normal/instance packet length");
Check(MovingCastPolicy.GetPositionCaptureLength(200, 100, 200) == MovingCastPolicy.UpdatePositionHandlerCaptureBytes,
    "combat/handler packet length");
Check(MovingCastPolicy.GetPositionCaptureLength(999, 100, 200) == 0, "other opcodes have no position length");

// Window 1.0s with guard 0.4s suppresses only (0.4s, 1.0s].
Check(MovingCastPolicy.IsInSuppressionWindow(true, 3f, 2f, 1f, 0.4f), "remaining 1.0s is at window edge");
Check(MovingCastPolicy.IsInSuppressionWindow(true, 1f, 0.5f, 1f, 0.4f), "remaining 0.5s is inside guarded window");
Check(MovingCastPolicy.IsInSuppressionWindow(true, 1f, 0.599609375f, 1f, 0.4f), "remaining 0.400390625s is still inside guarded window");
Check(!MovingCastPolicy.IsInSuppressionWindow(true, 1f, 0.609375f, 1f, 0.4f), "remaining 0.390625s resumes position packets");
Check(!MovingCastPolicy.IsInSuppressionWindow(true, 1f, 0.625f, 1f, 0.375f), "remaining exactly at guard resumes position packets");
Check(MovingCastPolicy.IsInSuppressionWindow(true, 1f, 0.609375f, 1f, 0.375f), "remaining just above guard is inside guarded window");
Check(!MovingCastPolicy.IsInSuppressionWindow(true, 3f, 2.2f, 1f, 1f), "guard equal to window gives an empty interval");
Check(MovingCastPolicy.IsInSuppressionWindow(true, 1f, 0.95f, 1f, 0f), "guard zero allows suppression to cast end");
Check(!MovingCastPolicy.IsInSuppressionWindow(true, 3f, 2.2f, 1f, -1f), "negative guard is invalid");

var settings = new PluginDto();
Check(settings.Version == UserSettingsData.CurrentVersion, "default DTO version");
Check(!settings.ActionRangeEnabled && !settings.MovingCastEnabled, "features default off");
Check(Math.Abs(settings.ActionRangeBonus - 2f) < 0.0001f, "default bonus is 2");
Check(Math.Abs(settings.MovingCastWindow - 0.8f) < 0.0001f, "default moving-cast window is 0.8");
Check(Math.Abs(settings.MovingCastResumeGuard - 0.4f) < 0.0001f, "default tail-resume guard is 0.4");

settings.Version = 0;
settings.ActionRangeBonus = float.NaN;
settings.ActionRangeEnabled = true;
settings.MovingCastEnabled = true;
settings.MovingCastWindow = 100f;
settings.Normalize();
Check(settings.Version == UserSettingsData.CurrentVersion, "invalid version normalizes");
Check(Math.Abs(settings.ActionRangeBonus - 2f) < 0.0001f, "NaN bonus normalizes");
Check(settings.ActionRangeEnabled && settings.MovingCastEnabled, "enabled flags persist through normalize");
Check(Math.Abs(settings.MovingCastWindow - 10f) < 0.0001f, "window upper bound");
settings.MovingCastWindow = 0f;
settings.Normalize();
Check(Math.Abs(settings.MovingCastWindow - 0.05f) < 0.0001f, "window lower bound");
settings.MovingCastResumeGuard = float.NaN;
settings.Normalize();
Check(Math.Abs(settings.MovingCastResumeGuard - 0.4f) < 0.0001f, "NaN guard normalizes to 0.4");
settings.MovingCastResumeGuard = 20f;
settings.Normalize();
Check(Math.Abs(settings.MovingCastResumeGuard - 10f) < 0.0001f, "guard upper bound");

var legacy = new PluginDto { Version = 1, MovingCastResumeGuard = 0f };
legacy.Normalize();
Check(legacy.Version == UserSettingsData.CurrentVersion, "version 1 migrates to current DTO version");
Check(Math.Abs(legacy.MovingCastResumeGuard - 0.4f) < 0.0001f, "version 1 migration adds default 0.4 guard");

string json = JsonSerializer.Serialize(settings);
PluginDto? roundTrip = JsonSerializer.Deserialize<PluginDto>(json);
Check(roundTrip is not null, "JSON round-trip returns object");
Check(roundTrip!.ActionRangeEnabled && roundTrip.MovingCastEnabled, "JSON round-trip enabled flags");
Check(roundTrip.ActionRangeBonus == settings.ActionRangeBonus, "JSON round-trip bonus");
Check(roundTrip.MovingCastWindow == settings.MovingCastWindow, "JSON round-trip window");
Check(roundTrip.MovingCastResumeGuard == settings.MovingCastResumeGuard, "JSON round-trip tail-resume guard");
Check(roundTrip.Version == UserSettingsData.CurrentVersion, "JSON round-trip version");
Check(json.Contains("ActionRangeEnabled") && json.Contains("MovingCastWindow") && json.Contains("MovingCastResumeGuard"), "DTO serializes intended fields");
Check(!json.Contains("Hook") && !json.Contains("Address") && !json.Contains("Signature"), "DTO excludes runtime hook data");

Console.WriteLine($"All {checks} checks passed.");

public sealed class PluginDto : UserSettingsData
{
}
