using System.Buffers.Binary;
using System.Numerics;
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
Check(replay.FrozenAnchor is null, "replay buffer starts without a frozen anchor");
byte[] earlierPosition = [0xD2, 0x01, 0x00, 0x01];
byte[] finalPosition = [0xD2, 0x01, 0x00, 0x02];
byte[] serverAcknowledgedState = [0xD2, 0x01, 0x00, 0x00];
Check(replay.Record(earlierPosition, serverAcknowledgedState) == 1, "first suppressed packet starts round count");
Check(ReferenceEquals(replay.FrozenAnchor, serverAcknowledgedState), "round anchor is the last forwarded state, not the first suppressed packet");
Check(!ReferenceEquals(replay.FrozenAnchor, earlierPosition), "first suppressed packet is not used as the anchor when a previous state exists");
Check(replay.Record(finalPosition, finalPosition) == 2, "second suppressed packet increments round count");
Check(ReferenceEquals(replay.FrozenAnchor, serverAcknowledgedState), "later packets cannot replace the frozen anchor");
Check(ReferenceEquals(replay.LatestPacket, finalPosition), "latest suppressed position is retained");
Check(replay.HasPending && replay.SuppressedCount == 2, "pending final position survives until restore");
Check(ReferenceEquals(replay.LatestPacket, finalPosition), "no extra position packet is required after stopping");
Check(replay.Record([0xD2, 0x01, 0x00, 0x03], null) == 3, "continuing to move replaces the pending position");
Check(replay.LatestPacket![3] == 3, "newer position wins over the earlier pending position");
replay.Clear();
Check(!replay.HasPending && replay.SuppressedCount == 0, "successful replay clears pending state");
Check(replay.FrozenAnchor is null, "successful replay clears the frozen anchor");
Check(replay.Record(earlierPosition, null) == 1, "next cast without a previous state starts a fresh count");
Check(replay.FrozenAnchor is null, "without a last-forwarded state the round has no anchor and falls back to whole-packet drop");
replay.Clear();
Check(replay.Record(earlierPosition, earlierPosition) == 1, "next cast with a previous state starts a fresh count");
Check(ReferenceEquals(replay.FrozenAnchor, earlierPosition), "next cast takes its fresh anchor from the last forwarded state");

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
Check(settings.MovingCastPreserveFacing, "default moving-cast preserves the live facing");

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
Check(legacy.MovingCastPreserveFacing, "version 1 migration enables preserve-facing default");

var v2 = new PluginDto { Version = 2, MovingCastResumeGuard = 0.25f, MovingCastPreserveFacing = false };
v2.Normalize();
Check(v2.Version == UserSettingsData.CurrentVersion, "version 2 migrates to current DTO version");
Check(v2.MovingCastPreserveFacing, "version 2 migration enables preserve-facing default");
Check(Math.Abs(v2.MovingCastResumeGuard - 0.25f) < 0.0001f, "version 2 migration keeps its existing guard");

var v3Disabled = new PluginDto { Version = 3, MovingCastPreserveFacing = false };
v3Disabled.Normalize();
Check(!v3Disabled.MovingCastPreserveFacing, "explicit v3 disabled preserve-facing survives normalize");

string json = JsonSerializer.Serialize(settings);
PluginDto? roundTrip = JsonSerializer.Deserialize<PluginDto>(json);
Check(roundTrip is not null, "JSON round-trip returns object");
Check(roundTrip!.ActionRangeEnabled && roundTrip.MovingCastEnabled, "JSON round-trip enabled flags");
Check(roundTrip.ActionRangeBonus == settings.ActionRangeBonus, "JSON round-trip bonus");
Check(roundTrip.MovingCastWindow == settings.MovingCastWindow, "JSON round-trip window");
Check(roundTrip.MovingCastResumeGuard == settings.MovingCastResumeGuard, "JSON round-trip tail-resume guard");
Check(roundTrip.MovingCastPreserveFacing == settings.MovingCastPreserveFacing, "JSON round-trip preserve-facing flag");
Check(roundTrip.Version == UserSettingsData.CurrentVersion, "JSON round-trip version");
Check(json.Contains("ActionRangeEnabled") && json.Contains("MovingCastWindow") && json.Contains("MovingCastResumeGuard") && json.Contains("MovingCastPreserveFacing"), "DTO serializes intended fields");
Check(!json.Contains("Hook") && !json.Contains("Address") && !json.Contains("Signature"), "DTO excludes runtime hook data");

// 0.1.4.1: a suppressed packet is forwarded with the anchor's full non-rotation state and the
// live rotation. Freezing only the coordinates was still treated as movement by the server.
const ushort instanceOpcode = 466;
const ushort handlerOpcode = 321;

var anchorInstance = MakeInstancePacket(0.10f, 0.11f, 10f, 20f, 30f, 11f, 21f, 31f);
var liveInstance = MakeInstancePacket(1.50f, 1.60f, 40f, 50f, 60f, 41f, 51f, 61f);
anchorInstance[4] = 0xA1;
liveInstance[4] = 0xB1;
anchorInstance[40] = 0x11;
anchorInstance[41] = 0x12;
anchorInstance[42] = 0x13;
anchorInstance[43] = 0x14;
liveInstance[40] = 0x81;
liveInstance[41] = 0x82;
liveInstance[42] = 0x83;
liveInstance[43] = 0x84;
var liveInstanceBefore = (byte[])liveInstance.Clone();
int instancePosOffset = MovingCastRotationPatch.UpdatePositionInstancePositionOffset;
int instancePosLength = MovingCastRotationPatch.UpdatePositionInstancePositionLength;

Check(MovingCastRotationPatch.TryBuildPatched(liveInstance, anchorInstance, instanceOpcode, instanceOpcode, handlerOpcode, out var patchedInstance),
    "instance patch builds");
Check(patchedInstance.Length == MovingCastPolicy.UpdatePositionInstanceCaptureBytes, "instance patch keeps the 72-byte capture length");
Check(patchedInstance.AsSpan(instancePosOffset, instancePosLength)
        .SequenceEqual(anchorInstance.AsSpan(instancePosOffset, instancePosLength)),
    "instance patch copies the frozen position and interpolated position");
Check(patchedInstance.AsSpan(MovingCastRotationPatch.RotationOffset, 4)
        .SequenceEqual(liveInstance.AsSpan(MovingCastRotationPatch.RotationOffset, 4)),
    "instance patch keeps the live rotation");
Check(patchedInstance.AsSpan(MovingCastRotationPatch.RotationOffset + 4, 4)
        .SequenceEqual(liveInstance.AsSpan(MovingCastRotationPatch.RotationOffset + 4, 4)),
    "instance patch keeps the live interpolated rotation");
Check(patchedInstance.AsSpan(0, 32).SequenceEqual(liveInstance.AsSpan(0, 32)),
    "instance patch keeps the live header");
Check(patchedInstance.AsSpan(40, 4).SequenceEqual(anchorInstance.AsSpan(40, 4)),
    "instance patch freezes the movement flags from the anchor");
Check(patchedInstance.AsSpan(40, 32).SequenceEqual(anchorInstance.AsSpan(40, 32)),
    "instance patch uses the anchor for flags, positions and the trailing u32");
Check(!patchedInstance.AsSpan(40, 4).SequenceEqual(liveInstance.AsSpan(40, 4)),
    "instance patch does not carry the live movement flags");
Check(liveInstance.AsSpan().SequenceEqual(liveInstanceBefore), "instance patch does not mutate the live source packet");

var anchorHandler = MakeHandlerPacket(0.20f, 10f, 20f, 30f);
var liveHandler = MakeHandlerPacket(2.20f, 40f, 50f, 60f);
anchorHandler[4] = 0xA2;
liveHandler[4] = 0xB2;
anchorHandler[36] = 0x21;
anchorHandler[37] = 0x22;
anchorHandler[38] = 0x23;
anchorHandler[39] = 0x24;
liveHandler[36] = 0x91;
liveHandler[37] = 0x92;
liveHandler[38] = 0x93;
liveHandler[39] = 0x94;
var liveHandlerBefore = (byte[])liveHandler.Clone();
int handlerPosOffset = MovingCastRotationPatch.UpdatePositionHandlerPositionOffset;
int handlerPosLength = MovingCastRotationPatch.UpdatePositionHandlerPositionLength;

Check(MovingCastRotationPatch.TryBuildPatched(liveHandler, anchorHandler, handlerOpcode, instanceOpcode, handlerOpcode, out var patchedHandler),
    "handler patch builds");
Check(patchedHandler.Length == MovingCastPolicy.UpdatePositionHandlerCaptureBytes, "handler patch keeps the 64-byte capture length");
Check(patchedHandler.AsSpan(handlerPosOffset, handlerPosLength)
        .SequenceEqual(anchorHandler.AsSpan(handlerPosOffset, handlerPosLength)),
    "handler patch copies the frozen position");
Check(patchedHandler.AsSpan(MovingCastRotationPatch.RotationOffset, 4)
        .SequenceEqual(liveHandler.AsSpan(MovingCastRotationPatch.RotationOffset, 4)),
    "handler patch keeps the live rotation");
Check(patchedHandler.AsSpan(0, 32).SequenceEqual(liveHandler.AsSpan(0, 32)),
    "handler patch keeps the live header");
Check(patchedHandler.AsSpan(36, 4).SequenceEqual(anchorHandler.AsSpan(36, 4)),
    "handler patch freezes animation state from the anchor");
Check(patchedHandler.AsSpan(36, 28).SequenceEqual(anchorHandler.AsSpan(36, 28)),
    "handler patch uses the anchor for animation state, position and trailing bytes");
Check(!patchedHandler.AsSpan(36, 4).SequenceEqual(liveHandler.AsSpan(36, 4)),
    "handler patch does not carry the live animation state");
Check(liveHandler.AsSpan().SequenceEqual(liveHandlerBefore), "handler patch does not mutate the live source packet");

Check(!MovingCastRotationPatch.TryBuildPatched(liveInstance, anchorInstance, 999, instanceOpcode, handlerOpcode, out var unknownPatch),
    "unknown opcode is not patched");
Check(unknownPatch.Length == 0, "failed patch returns an empty array");
Check(!MovingCastRotationPatch.TryBuildPatched(liveInstance.AsSpan(0, 71).ToArray(), anchorInstance, instanceOpcode, instanceOpcode, handlerOpcode, out _),
    "short live instance packet is not patched");
Check(!MovingCastRotationPatch.TryBuildPatched(liveHandler, anchorHandler.AsSpan(0, 51).ToArray(), handlerOpcode, instanceOpcode, handlerOpcode, out _),
    "short anchor handler packet is not patched");
BinaryPrimitives.WriteSingleLittleEndian(liveInstance.AsSpan(MovingCastRotationPatch.RotationOffset), float.NaN);
Check(!MovingCastRotationPatch.TryBuildPatched(liveInstance, anchorInstance, instanceOpcode, instanceOpcode, handlerOpcode, out _),
    "non-finite live rotation falls back");
var nonFiniteAnchor = MakeInstancePacket(0.10f, 0.11f, 10f, 20f, 30f, 11f, 21f, 31f);
BinaryPrimitives.WriteSingleLittleEndian(nonFiniteAnchor.AsSpan(instancePosOffset), float.PositiveInfinity);
var freshLiveInstance = MakeInstancePacket(1.50f, 1.60f, 40f, 50f, 60f, 41f, 51f, 61f);
Check(!MovingCastRotationPatch.TryBuildPatched(freshLiveInstance, nonFiniteAnchor, instanceOpcode, instanceOpcode, handlerOpcode, out _),
    "non-finite frozen position falls back");

// 0.1.4.3: geometry diagnostics helpers (decode anchor position, compute facing angle).
var geometryInstance = MakeInstancePacket(0.10f, 0.11f, 10f, 20f, 30f, 11f, 21f, 31f);
Check(MovingCastGeometry.TryReadPosition(geometryInstance, instanceOpcode, instanceOpcode, handlerOpcode, out var geometryInstancePos),
    "geometry reads instance position");
Near(geometryInstancePos.X, 10f, "geometry instance x");
Near(geometryInstancePos.Y, 20f, "geometry instance y");
Near(geometryInstancePos.Z, 30f, "geometry instance z");

var geometryHandler = MakeHandlerPacket(0.10f, 12f, 22f, 32f);
Check(MovingCastGeometry.TryReadPosition(geometryHandler, handlerOpcode, instanceOpcode, handlerOpcode, out var geometryHandlerPos),
    "geometry reads handler position");
Near(geometryHandlerPos.X, 12f, "geometry handler x");
Near(geometryHandlerPos.Y, 22f, "geometry handler y");
Near(geometryHandlerPos.Z, 32f, "geometry handler z");

Check(!MovingCastGeometry.TryReadPosition(geometryInstance, 999, instanceOpcode, handlerOpcode, out _),
    "geometry rejects unknown opcode");
Check(!MovingCastGeometry.TryReadPosition(geometryHandler.AsSpan(0, 51).ToArray(), handlerOpcode, instanceOpcode, handlerOpcode, out _),
    "geometry rejects short packet");

Near(MovingCastGeometry.BearingRadians(Vector3.Zero, new Vector3(0f, 0f, 1f)), 0f, "bearing north is zero");
Near(MovingCastGeometry.BearingRadians(Vector3.Zero, new Vector3(1f, 0f, 0f)), MathF.PI / 2f, "bearing east is pi/2");
Near(MathF.Abs(MovingCastGeometry.BearingRadians(new Vector3(5f, 0f, 5f), new Vector3(5f, 0f, 4f))), MathF.PI, "bearing south is +/-pi");

Near(MovingCastGeometry.AngleDeltaDegrees(0.1f, 0.1f), 0f, "same rotation gives zero angle");
Near(MovingCastGeometry.AngleDeltaDegrees(0f, MathF.PI), 180f, "opposite rotation gives 180 degrees");
Near(MovingCastGeometry.AngleDeltaDegrees(MathF.PI * 2f - 0.1f, 0.1f), 0.2f * 180f / MathF.PI, "angle delta wraps across zero");
Near(MovingCastGeometry.Distance(new Vector3(0f, 0f, 0f), new Vector3(3f, 4f, 0f)), 5f, "3D distance");
Near(MovingCastGeometry.HorizontalDistance(new Vector3(0f, 100f, 0f), new Vector3(3f, 0f, 4f)), 5f, "horizontal distance ignores y");

// 0.1.4.4: send the anchor->target bearing as the rotation while the server holds the anchor position.
Check(MovingCastGeometry.TryComputeAnchorFacing(new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 10f), out var northFacing),
    "anchor facing computes for a target to the north");
Near(northFacing, 0f, "anchor facing to the north is zero");
Near(MovingCastGeometry.AngleDeltaDegrees(northFacing,
        MovingCastGeometry.BearingRadians(Vector3.Zero, new Vector3(0f, 0f, 10f))), 0f,
    "anchor facing equals the anchor->target bearing");
Check(!MovingCastGeometry.TryComputeAnchorFacing(Vector3.Zero, Vector3.Zero, out _),
    "coincident target has no anchor facing");
Check(!MovingCastGeometry.TryComputeAnchorFacing(Vector3.Zero, new Vector3(0.005f, 0f, 0f), out _),
    "near-coincident target has no anchor facing");

var rotationWriteInstance = MakeInstancePacket(1.0f, 1.1f, 10f, 20f, 30f, 11f, 21f, 31f);
var rotationWriteInstanceBefore = (byte[])rotationWriteInstance.Clone();
Check(MovingCastRotationPatch.TryWriteRotation(rotationWriteInstance, instanceOpcode, instanceOpcode, handlerOpcode, 0.75f),
    "instance rotation write succeeds");
Near(BinaryPrimitives.ReadSingleLittleEndian(rotationWriteInstance.AsSpan(MovingCastRotationPatch.RotationOffset)), 0.75f,
    "instance rotation write updates rotation");
Near(BinaryPrimitives.ReadSingleLittleEndian(rotationWriteInstance.AsSpan(MovingCastRotationPatch.RotationOffset + 4)), 0.75f,
    "instance rotation write updates interpolated rotation");
Check(rotationWriteInstance.AsSpan(0, 32).SequenceEqual(rotationWriteInstanceBefore.AsSpan(0, 32)),
    "instance rotation write leaves bytes before rotation untouched");
Check(rotationWriteInstance.AsSpan(40).SequenceEqual(rotationWriteInstanceBefore.AsSpan(40)),
    "instance rotation write leaves bytes after rotation untouched");

var rotationWriteHandler = MakeHandlerPacket(1.0f, 10f, 20f, 30f);
var rotationWriteHandlerBefore = (byte[])rotationWriteHandler.Clone();
Check(MovingCastRotationPatch.TryWriteRotation(rotationWriteHandler, handlerOpcode, instanceOpcode, handlerOpcode, 0.75f),
    "handler rotation write succeeds");
Near(BinaryPrimitives.ReadSingleLittleEndian(rotationWriteHandler.AsSpan(MovingCastRotationPatch.RotationOffset)), 0.75f,
    "handler rotation write updates rotation");
Check(rotationWriteHandler.AsSpan(0, 32).SequenceEqual(rotationWriteHandlerBefore.AsSpan(0, 32)),
    "handler rotation write leaves bytes before rotation untouched");
Check(rotationWriteHandler.AsSpan(36).SequenceEqual(rotationWriteHandlerBefore.AsSpan(36)),
    "handler rotation write leaves bytes after rotation untouched");
Check(!MovingCastRotationPatch.TryWriteRotation(rotationWriteHandler, 999, instanceOpcode, handlerOpcode, 0.5f),
    "rotation write rejects unknown opcode");
Check(!MovingCastRotationPatch.TryWriteRotation(rotationWriteHandler.AsSpan(0, 63).ToArray(), handlerOpcode, instanceOpcode, handlerOpcode, 0.5f),
    "rotation write rejects short handler packet");
Check(!MovingCastRotationPatch.TryWriteRotation(rotationWriteInstance, instanceOpcode, instanceOpcode, handlerOpcode, float.NaN),
    "rotation write rejects non-finite rotation");

var facingBuildAnchor = MakeInstancePacket(0.10f, 0.11f, 10f, 20f, 30f, 11f, 21f, 31f);
var facingBuildLive = MakeInstancePacket(1.50f, 1.60f, 40f, 50f, 60f, 41f, 51f, 61f);
Check(MovingCastRotationPatch.TryBuildPatched(facingBuildLive, facingBuildAnchor, instanceOpcode, instanceOpcode, handlerOpcode, out var facingPatched),
    "anchor-facing patch builds");
var facingBuildBearing = MovingCastGeometry.BearingRadians(
    new Vector3(10f, 20f, 30f), new Vector3(40f, 50f, 60f));
Check(MovingCastRotationPatch.TryWriteRotation(facingPatched, instanceOpcode, instanceOpcode, handlerOpcode, facingBuildBearing),
    "anchor-facing rotation writes into the patched packet");
Near(MovingCastGeometry.AngleDeltaDegrees(
        BinaryPrimitives.ReadSingleLittleEndian(facingPatched.AsSpan(MovingCastRotationPatch.RotationOffset)),
        facingBuildBearing), 0f,
    "patched rotation matches anchor->target after compensation");
Check(facingPatched.AsSpan(40, 32).SequenceEqual(facingBuildAnchor.AsSpan(40, 32)),
    "anchor-facing compensation leaves the frozen anchor state in place");

Console.WriteLine($"All {checks} checks passed.");

static void FillPattern(byte[] data)
{
    for (int i = 0; i < data.Length; i++)
    {
        data[i] = (byte)(0x40 + ((i * 7 + 13) % 61));
    }
}

static byte[] MakeInstancePacket(float rotation, float interpolateRotation,
    float x, float y, float z, float ix, float iy, float iz)
{
    var data = new byte[MovingCastPolicy.UpdatePositionInstanceCaptureBytes];
    FillPattern(data);
    BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(0), 466);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.RotationOffset), rotation);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.RotationOffset + 4), interpolateRotation);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.UpdatePositionInstancePositionOffset), x);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.UpdatePositionInstancePositionOffset + 4), y);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.UpdatePositionInstancePositionOffset + 8), z);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.UpdatePositionInstancePositionOffset + 12), ix);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.UpdatePositionInstancePositionOffset + 16), iy);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.UpdatePositionInstancePositionOffset + 20), iz);
    return data;
}

static byte[] MakeHandlerPacket(float rotation, float x, float y, float z)
{
    var data = new byte[MovingCastPolicy.UpdatePositionHandlerCaptureBytes];
    FillPattern(data);
    BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(0), 321);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.RotationOffset), rotation);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.UpdatePositionHandlerPositionOffset), x);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.UpdatePositionHandlerPositionOffset + 4), y);
    BinaryPrimitives.WriteSingleLittleEndian(data.AsSpan(MovingCastRotationPatch.UpdatePositionHandlerPositionOffset + 8), z);
    return data;
}

public sealed class PluginDto : UserSettingsData
{
}
