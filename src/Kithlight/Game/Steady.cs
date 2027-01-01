using System.Diagnostics;
namespace Kithlight.Game;

/// <summary>Tells how long a frame took, finely and evenly. Dalamud's own number may be in whole milliseconds, which at 144 frames a second is a seventh of a frame too little or nothing at all, and a frame's measured length always trembles a little.
/// Movement gets the calm length. What was trimmed off or added is paid back over the next frames, so no time is ever lost; after a real hitch all of it comes at once, because FFXIV's own people will have moved on as well.</summary>
public sealed class Steady
{
    long last; double usual, owed;
    /// <summary>Seconds since the last call.</summary>
    public float Next() { long now = Stopwatch.GetTimestamp(), was = last; last = now; return was == 0 ? 0 : Next((now - was) / (double)Stopwatch.Frequency); }
    public float Next(double raw)
    {
        raw = Math.Clamp(raw, 0, 1); owed += raw; if (usual <= 0) usual = raw; bool odd = raw > usual * 1.7 || raw < usual * .5; usual += (Math.Clamp(raw, usual * .5, usual * 1.7) - usual) * .04;
        double go = odd ? owed : Math.Clamp(usual + (owed - usual) * .06, 0, owed + usual * .5); owed -= go; return (float)Math.Max(0, go);
    }
}
