using System.Buffers.Binary;

namespace IChingGL.Fix.Core;

/// <summary>
/// Builds the replacement for an intercepted position packet that the moving-cast window will
/// forward instead of dropping. The full non-rotation state (animation/movement flags, position
/// and interpolated position) comes from the frozen anchor from the start of the window, while
/// the live packet's rotation (and interpolated rotation) is kept on top. The server therefore
/// keeps seeing a standing-still player but continues to receive the client's auto-facing updates.
/// </summary>
public static class MovingCastRotationPatch
{
    /// <summary>Rotation is the first field after the 32-byte packet header in both layouts.</summary>
    public const int RotationOffset = 32;

    // UpdatePositionInstance (0x1D2): rotation @32, interpolateRotation @36, flags @40,
    // position @44/48/52, interpolatePosition @56/60/64, trailing u32 @68.
    public const int UpdatePositionInstancePositionOffset = 44;
    public const int UpdatePositionInstancePositionLength = 24;

    // UpdatePositionHandler (0x141): rotation @32, animation bytes @36..39, position @40/44/48,
    // then four bytes of padding (capture buffer is 64 bytes).
    public const int UpdatePositionHandlerPositionOffset = 40;
    public const int UpdatePositionHandlerPositionLength = 12;

    /// <summary>
    /// Returns a copy of <paramref name="livePacket"/> whose header stays live, whose rotation
    /// fields stay live, and whose entire remaining state (animation/movement state, flags,
    /// position and interpolated position) comes from <paramref name="frozenAnchor"/>. Returns
    /// false (and an empty array) for an unknown opcode, a short buffer, or non-finite floats,
    /// so callers can fall back to the old whole-packet drop.
    /// </summary>
    public static bool TryBuildPatched(
        byte[] livePacket,
        byte[] frozenAnchor,
        ushort packetOpcode,
        uint normalPositionOpcode,
        uint combatPositionOpcode,
        out byte[] patched)
    {
        patched = Array.Empty<byte>();
        if (livePacket is null || frozenAnchor is null)
        {
            return false;
        }

        int length;
        int positionOffset;
        int positionLength;
        int rotationLength;

        if (packetOpcode == normalPositionOpcode)
        {
            length = MovingCastPolicy.UpdatePositionInstanceCaptureBytes;
            positionOffset = UpdatePositionInstancePositionOffset;
            positionLength = UpdatePositionInstancePositionLength;
            rotationLength = 8; // rotation + interpolateRotation
        }
        else if (packetOpcode == combatPositionOpcode)
        {
            length = MovingCastPolicy.UpdatePositionHandlerCaptureBytes;
            positionOffset = UpdatePositionHandlerPositionOffset;
            positionLength = UpdatePositionHandlerPositionLength;
            rotationLength = 4;
        }
        else
        {
            return false;
        }

        if (livePacket.Length < length || frozenAnchor.Length < length)
        {
            return false;
        }

        // Validate the fields this patch will trust. A wrong offset will usually surface here as
        // a non-finite float; in that case the caller keeps the older whole-packet drop behavior.
        if (!AllFinite(livePacket, RotationOffset, rotationLength) ||
            !AllFinite(frozenAnchor, positionOffset, positionLength))
        {
            return false;
        }

        // Keep the live header (bytes 0..31) and the live rotation fields. Everything after the
        // rotation comes from the anchor: animationType/animationState/jump_state for
        // UpdatePositionHandler, flags and both positions for UpdatePositionInstance. Leaving any
        // of those live would still tell the server that the player is moving.
        var output = new byte[length];
        Buffer.BlockCopy(livePacket, 0, output, 0, RotationOffset);
        Buffer.BlockCopy(frozenAnchor, RotationOffset, output, RotationOffset, length - RotationOffset);
        Buffer.BlockCopy(livePacket, RotationOffset, output, RotationOffset, rotationLength);
        patched = output;
        return true;
    }

    /// <summary>
    /// Overwrites the rotation field(s) of an already built patched packet. For
    /// UpdatePositionInstance both rotation and interpolateRotation are written; for
    /// UpdatePositionHandler only rotation is. Returns false for unknown opcode, a short
    /// buffer or a non-finite angle.
    /// </summary>
    public static bool TryWriteRotation(
        byte[] packet,
        ushort packetOpcode,
        uint normalPositionOpcode,
        uint combatPositionOpcode,
        float rotationRadians)
    {
        if (packet is null || !float.IsFinite(rotationRadians))
        {
            return false;
        }

        if (packetOpcode == normalPositionOpcode)
        {
            if (packet.Length < MovingCastPolicy.UpdatePositionInstanceCaptureBytes)
            {
                return false;
            }

            BinaryPrimitives.WriteSingleLittleEndian(packet.AsSpan(RotationOffset), rotationRadians);
            BinaryPrimitives.WriteSingleLittleEndian(packet.AsSpan(RotationOffset + 4), rotationRadians);
            return true;
        }

        if (packetOpcode == combatPositionOpcode)
        {
            if (packet.Length < MovingCastPolicy.UpdatePositionHandlerCaptureBytes)
            {
                return false;
            }

            BinaryPrimitives.WriteSingleLittleEndian(packet.AsSpan(RotationOffset), rotationRadians);
            return true;
        }

        return false;
    }

    private static bool AllFinite(byte[] data, int offset, int byteCount)
    {
        for (int i = 0; i < byteCount; i += 4)
        {
            if (!float.IsFinite(BinaryPrimitives.ReadSingleLittleEndian(data.AsSpan(offset + i, 4))))
            {
                return false;
            }
        }

        return true;
    }
}
