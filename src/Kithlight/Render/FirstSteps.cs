namespace Kithlight.Render;

/// <summary>
/// Lets a player back in after a crash. An access violation in native code can't be caught, so before a way of drawing is first used in a
/// session a mark is written to disk, and it is wiped after some seconds of drawing without trouble. If the mark is still there at the next start, the
/// game went down in between, and that way isn't used again until the player asks for it or a new version comes.
/// A way whose drawing never reached the screen is remembered in the same mark, with the reason, and let in again the same way.
/// Ways: 1 inside the frame, 2 on top. All on the main thread.
/// </summary>
public sealed class FirstSteps
{
    public const long Long = 10000; public const int Enough = 120; readonly string version; readonly Action<string> save; readonly bool[] passed = new bool[3]; int trying, draws; long since;
    /// <summary>0: everything may be used. 1: not inside the frame. 2: not on top either.</summary>
    public int Banned { get; private set; } /// <summary>Why: 0 after a crash, otherwise what was seen (a Seen).</summary>
    public int Why { get; private set; } public bool Trying => trying != 0; /// <summary>This way has drawn long enough in this session.</summary>
    public bool Proven(int way) => way is 1 or 2 && passed[way];

    public FirstSteps(string version, string? mark, Action<string> save)
    {
        this.version = version; this.save = save; var p = (mark ?? "").Split('|'); if (p.Length is not (3 or 4) || p[0] != version || !int.TryParse(p[1], out int banned) || !int.TryParse(p[2], out int was)) return;
        Banned = Math.Clamp(Math.Max(banned, was), 0, 2); if (was <= banned && p.Length == 4 && int.TryParse(p[3], out int why)) Why = Math.Max(0, why); if (was != 0) Save();
    }
    void Save() => save(Banned == 0 && trying == 0 ? "" : $"{version}|{Banned}|{trying}|{Why}");
    /// <summary>Call before a way is used. The mark is on disk when this returns.</summary>
    public void Begin(int way, long now) { if (way is < 1 or > 2 || way <= Banned || trying == way || passed[way]) return; trying = way; since = now; draws = 0; Save(); }
    /// <summary>Something was drawn this way, and we are still here. The other way working says nothing about the one on trial.</summary>
    public void Drew(int way, long now) { if (trying == 0 || way != trying || ++draws < Enough || now - since < Long) return; passed[trying] = true; trying = 0; Save(); }
    /// <summary>Nothing is being drawn now, so a crash wouldn't be ours. The next Begin starts over.</summary>
    public void Rest() { if (trying == 0) return; trying = 0; Save(); }
    /// <summary>This way draws, but nobody sees it. It isn't used again until Forgive or a new version.</summary>
    public void Leave(int way, int why) { if (way is < 1 or > 2 || way <= Banned) return; Banned = way; Why = why; if (trying <= way) trying = 0; Save(); }
    /// <summary>The player wants it tried again.</summary>
    public void Forgive() { Array.Clear(passed); if (Banned == 0) return; Banned = Why = 0; Save(); }
}
