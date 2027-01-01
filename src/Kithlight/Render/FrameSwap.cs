namespace Kithlight.Render;

/// <summary>
/// Three frames that change hands without waiting: one being filled, one being drawn, and the newest finished one in between.
/// One thread fills (Begin, Submit) and one at a time draws (Take). Nothing is allocated after the first few frames.
/// </summary>
public sealed class FrameSwap
{
    /// <summary>A frame is shown again while a new one is late, or kith and the whole meadow would be gone from that picture. But only for a tenth of a second, so nothing hangs in the air when Kithlight stops.</summary>
    public const int Uses = 6; public const long Lifetime = 1000;
    const int New = 4; readonly WorldFrame[] frames = [new(), new(), new()]; readonly long[] born = new long[3]; int back, front = 1, middle = 2, used = Uses; long submitted = long.MinValue / 2;

    /// <summary>When the last frame was handed over, in the caller's milliseconds.</summary>
    public long LastSubmit => Volatile.Read(ref submitted);
    public WorldFrame Begin() { var f = frames[back]; f.Clear(); return f; }
    /// <summary>False when it isn't the frame Begin gave out.</summary>
    public bool Submit(WorldFrame f, long now) { if (!ReferenceEquals(f, frames[back])) return false; born[back] = now; back = Interlocked.Exchange(ref middle, back | New) & 3; Volatile.Write(ref submitted, now); return true; }
    /// <summary>The newest finished frame, or null when there is none recent enough to show.</summary>
    public WorldFrame? Take(long now)
    {
        if ((Volatile.Read(ref middle) & New) != 0) { front = Interlocked.Exchange(ref middle, front) & 3; used = 0; }
        if (used >= Uses || now - born[front] > Lifetime) return null; used++; return frames[front];
    }
}
