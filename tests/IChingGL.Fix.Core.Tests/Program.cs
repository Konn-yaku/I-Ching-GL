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

// Moving-cast predicate: local cast state, remaining window, and position opcode.
Check(MovingCastPolicy.ShouldSuppress(true, true, 3f, 2.5f, 0.8f, 100, 100, 200), "suppress normal position in window");
Check(MovingCastPolicy.ShouldSuppress(true, true, 3f, 2.5f, 0.8f, 200, 100, 200), "suppress combat position in window");
Check(!MovingCastPolicy.ShouldSuppress(false, true, 3f, 2.5f, 0.8f, 100, 100, 200), "disabled never suppresses");
Check(!MovingCastPolicy.ShouldSuppress(true, false, 3f, 2.5f, 0.8f, 100, 100, 200), "not casting never suppresses");
Check(!MovingCastPolicy.ShouldSuppress(true, true, 3f, 2f, 0.8f, 100, 100, 200), "outside window does not suppress");
Check(!MovingCastPolicy.ShouldSuppress(true, true, 3f, 3.1f, 0.8f, 100, 100, 200), "negative remaining does not suppress");
Check(!MovingCastPolicy.ShouldSuppress(true, true, 3f, 2.5f, 0.8f, 999, 100, 200), "other opcode passes through");
Check(!MovingCastPolicy.ShouldSuppress(true, true, float.NaN, 2.5f, 0.8f, 100, 100, 200), "NaN cast times do not suppress");
Check(!MovingCastPolicy.ShouldSuppress(true, true, 3f, 2.5f, 0f, 100, 100, 200), "zero window does not suppress");
Check(MovingCastPolicy.ShouldHoldAction(true, true, false), "hold next action during dirty suppression window");
Check(MovingCastPolicy.ShouldHoldAction(true, false, true), "hold next action while flushing");
Check(MovingCastPolicy.ShouldHoldAction(true, true, true), "hold next action for whole dirty flush cycle");
Check(!MovingCastPolicy.ShouldHoldAction(true, false, false), "do not delay actions when no position was suppressed");
Check(!MovingCastPolicy.ShouldHoldAction(false, true, true), "disabled moving cast never holds actions");

var settings = new PluginDto();
Check(settings.Version == UserSettingsData.CurrentVersion, "default DTO version");
Check(!settings.ActionRangeEnabled && !settings.MovingCastEnabled, "features default off");
Check(Math.Abs(settings.ActionRangeBonus - 2f) < 0.0001f, "default bonus is 2");
Check(Math.Abs(settings.MovingCastWindow - 0.8f) < 0.0001f, "default moving-cast window is 0.8");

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

string json = JsonSerializer.Serialize(settings);
PluginDto? roundTrip = JsonSerializer.Deserialize<PluginDto>(json);
Check(roundTrip is not null, "JSON round-trip returns object");
Check(roundTrip!.ActionRangeEnabled && roundTrip.MovingCastEnabled, "JSON round-trip enabled flags");
Check(roundTrip.ActionRangeBonus == settings.ActionRangeBonus, "JSON round-trip bonus");
Check(roundTrip.MovingCastWindow == settings.MovingCastWindow, "JSON round-trip window");
Check(roundTrip.Version == UserSettingsData.CurrentVersion, "JSON round-trip version");
Check(json.Contains("ActionRangeEnabled") && json.Contains("MovingCastWindow"), "DTO serializes intended fields");
Check(!json.Contains("Hook") && !json.Contains("Address") && !json.Contains("Signature"), "DTO excludes runtime hook data");

Console.WriteLine($"All {checks} checks passed.");

public sealed class PluginDto : UserSettingsData
{
}
