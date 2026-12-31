namespace IChingGL.Fix.Core;

/// <summary>
/// Keeps the latest position packet swallowed by the moving-cast window so it can be replayed
/// when suppression ends. The client sends no position heartbeat while stationary, so without
/// this final replay the server can remain at the pre-movement position forever.
/// </summary>
public sealed class MovingCastPositionBuffer
{
    private byte[]? latestPacket;
    private byte[]? frozenAnchor;

    public bool HasPending => latestPacket is not null;

    public int SuppressedCount { get; private set; }

    public byte[]? LatestPacket => latestPacket;

    /// <summary>
    /// The first suppressed packet of the current round. Its position bytes stay frozen for the
    /// whole round while every forwarded packet keeps the live rotation.
    /// </summary>
    public byte[]? FrozenAnchor => frozenAnchor;

    /// <summary>Store a fresh copy of the newest suppressed packet and return this round's count.</summary>
    public int Record(byte[] packet)
    {
        ArgumentNullException.ThrowIfNull(packet);
        if (packet.Length == 0)
        {
            throw new ArgumentException("A position packet snapshot cannot be empty.", nameof(packet));
        }

        latestPacket = packet;
        frozenAnchor ??= packet;
        return ++SuppressedCount;
    }

    /// <summary>Clear the pending replay only after it was sent successfully (or explicitly abandoned).</summary>
    public void Clear()
    {
        latestPacket = null;
        frozenAnchor = null;
        SuppressedCount = 0;
    }
}
