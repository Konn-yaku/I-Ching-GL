using System.Buffers.Binary;
using System.Numerics;

namespace IChingGL.Fix.Core;

/// <summary>
/// Read-only helpers for the moving-cast geometry diagnostics. They do not affect the packet
/// patch: they only decode the frozen anchor position and compute the direction from that
/// position to the target, so we can compare it with the client rotation that we forward.
/// </summary>
public static class MovingCastGeometry
{
    private const float DegreesPerRadian = 180f / MathF.PI;

    /// <summary>Reads the position vector from a captured position packet (handler or instance).</summary>
    public static bool TryReadPosition(
        byte[] packet,
        ushort packetOpcode,
        uint normalPositionOpcode,
        uint combatPositionOpcode,
        out Vector3 position)
    {
        position = default;
        if (packet is null)
        {
            return false;
        }

        int offset;
        if (packetOpcode == normalPositionOpcode)
        {
            offset = MovingCastRotationPatch.UpdatePositionInstancePositionOffset;
        }
        else if (packetOpcode == combatPositionOpcode)
        {
            offset = MovingCastRotationPatch.UpdatePositionHandlerPositionOffset;
        }
        else
        {
            return false;
        }

        if (packet.Length < offset + 12)
        {
            return false;
        }

        float x = BinaryPrimitives.ReadSingleLittleEndian(packet.AsSpan(offset));
        float y = BinaryPrimitives.ReadSingleLittleEndian(packet.AsSpan(offset + 4));
        float z = BinaryPrimitives.ReadSingleLittleEndian(packet.AsSpan(offset + 8));
        if (!float.IsFinite(x) || !float.IsFinite(y) || !float.IsFinite(z))
        {
            return false;
        }

        position = new Vector3(x, y, z);
        return true;
    }

    /// <summary>
    /// Direction from <paramref name="from"/> to <paramref name="to"/> in the rotation convention
    /// used by the game: forward = (sin(rot), 0, cos(rot)), so rot = atan2(dx, dz).
    /// </summary>
    public static float BearingRadians(Vector3 from, Vector3 to) =>
        MathF.Atan2(to.X - from.X, to.Z - from.Z);

    /// <summary>
    /// Computes the rotation the server should see when it thinks the caster is at
    /// <paramref name="anchorPos"/> and the target is at <paramref name="targetPos"/>.
    /// Returns false for coincident points (e.g. a self target) or a non-finite result.
    /// </summary>
    public static bool TryComputeAnchorFacing(Vector3 anchorPos, Vector3 targetPos, out float rotationRadians)
    {
        rotationRadians = 0f;
        if (HorizontalDistance(anchorPos, targetPos) < 0.01f)
        {
            return false;
        }

        float bearing = BearingRadians(anchorPos, targetPos);
        if (!float.IsFinite(bearing))
        {
            return false;
        }

        rotationRadians = bearing;
        return true;
    }

    /// <summary>Absolute difference between two rotations, normalized to [0, 180] degrees.</summary>
    public static float AngleDeltaDegrees(float aRadians, float bRadians)
    {
        float delta = MathF.IEEERemainder(aRadians - bRadians, MathF.PI * 2f);
        return MathF.Abs(delta) * DegreesPerRadian;
    }

    public static float RadiansToDegrees(float radians) => radians * DegreesPerRadian;

    public static float Distance(Vector3 a, Vector3 b) => Vector3.Distance(a, b);

    public static float HorizontalDistance(Vector3 a, Vector3 b)
    {
        float dx = a.X - b.X;
        float dz = a.Z - b.Z;
        return MathF.Sqrt(dx * dx + dz * dz);
    }
}
