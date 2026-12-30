namespace Kithlight.Render;

/// <summary>What became of our drawing. Blind: it can't be found out here.</summary>
public enum Seen { Unsure, Arrives, Nothing, Lost, Blind }

/// <summary>
/// Decides when to leave a way of drawing because the player doesn't see what it draws. "The call succeeded" proves nothing: another tool may
/// show a copy of the picture we never touched. So each frame that was looked at is told here, and bad news that lasts sends us one step
/// down, from inside the frame to on top, and from there to simple. Only time spent drawing counts, and one odd look changes nothing.
/// Knows no game types. All on the main thread.
/// </summary>
public sealed class StepDown
{
    /// <summary>How long bad news has to last, in milliseconds. Arrival took some seconds to be sure of it already. Usually, once this way has been seen to work, and when nothing can be found out.</summary>
    public const long Patience = 600, Trusting = 1500, Guessing = 4000; const long Longest = 100; long bad, blind, heard = long.MinValue / 2;
    public bool Proven { get; private set; } public Seen Last { get; private set; } public long Looks { get; private set; }

    /// <summary>A way is being tried from the beginning.</summary>
    public void Start() { bad = blind = Looks = 0; Proven = false; Last = Seen.Unsure; }
    /// <summary>One frame was looked at. True: leave this way.</summary>
    public bool Tell(Seen s, long now)
    {
        long time = Math.Clamp(now - heard, 0, Longest); heard = now; Last = s; Looks++;
        switch (s)
        {
            case Seen.Arrives: Proven = true; bad = blind = 0; return false;
            case Seen.Unsure: bad = Math.Max(0, bad - time); blind = Math.Max(0, blind - time); return false; // Nobody in sight. Old news slowly stops counting.
            case Seen.Blind: blind += time; return !Proven && blind >= Guessing;
            default: bad += time; return bad >= (Proven ? Trusting : Patience);
        }
    }

    /// <summary>Why a way was left, for the settings page. why is 0 after a crash, otherwise a Seen.</summary>
    public static string Reason(int way, int why) => (Seen)why switch
    {
        Seen.Unsure => "FFXIV closed suddenly the last time", Seen.Lost => way == 1 ? "kith drawn inside FFXIV's frame didn't reach the screen" : "kith laid on top didn't reach the screen",
        Seen.Nothing => way == 1 ? "nothing appeared when drawing inside FFXIV's frame" : "nothing appeared when drawing on top", _ => way == 1 ? "it can't be checked that drawing inside FFXIV's frame works" : "it can't be checked that drawing on top works",
    };
    /// <summary>The whole line for the settings page. left is the last way given up: 1 inside the frame, 2 on top.</summary>
    public static string Line(int left, int why) => $"{(left == 1 ? "On top" : "Simple drawing")}, because {Reason(left, why)}. Untick this and tick it again to retry";
}
