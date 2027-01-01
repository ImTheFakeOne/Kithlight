namespace Kithlight.Render;

/// <summary>What a player feels while the camera turns, in numbers for the log: how far the cameras we could have used were from the picture's own, how evenly pictures come, and how many came without our drawing.</summary>
public sealed class CameraDiary
{
    readonly System.Threading.Lock gate = new(); int scenes, drawn, shown, gap, longest; double slowest; long last, since; float turning;
    /// <summary>A picture was shown. t: Stopwatch ticks.</summary>
    public void Shown(long t) { lock (gate) { if (last != 0) { double ms = (t - last) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; if (ms < 1000) slowest = Math.Max(slowest, ms); } else since = t; last = t; shown++; } }
    /// <summary>The game drew its world once, and we drew onto it once.</summary>
    public void Scene() { lock (gate) { scenes++; longest = Math.Max(longest, gap); gap++; } } public void Drawn() { lock (gate) { drawn++; gap = 0; } }
    /// <summary>How far the camera turned since the picture before, as a part of half the screen.</summary>
    public void Turned(float by) { if (by < 1) lock (gate) turning = MathF.Max(turning, by); }
    public void Afresh() { lock (gate) { scenes = drawn = shown = longest = 0; slowest = 0; turning = 0; since = last; } }
    public string Tell(CameraChoice c, uint width)
    {
        string off = ""; for (int i = 0; i < CameraChoice.Choices; i++) off += $"{(i == 0 ? "" : ", ")}{CameraChoice.Names[i]} {c.Worst[i] * width / 2:0.0}"; lock (gate) { double s = (last - since) / (double)System.Diagnostics.Stopwatch.Frequency; return $"Turned by up to {turning * width / 2:0} pixels a picture; farthest off in pixels: {off}. {(s > 1 ? shown / s : 0):0} pictures a second, the slowest {slowest:0.0} ms, ours drawn in {drawn} of {scenes}, never missing for more than {longest} in a row."; }
    }
}

/// <summary>Which known tools for upscaling, smoothing or adding pictures are loaded in the game's process: they decide what becomes of ours after it is drawn.</summary>
static class Around
{
    static readonly string[] Known = ["nvngx", "sl.", "nvpresent", "nvlowlatency", "reshade", "renodx", "fsr", "ffx_", "libxess", "lsfg", "optiscaler", "specialk", "rtss", "streamline", "dlss"]; static volatile string names = "not looked yet"; public static string Names => names;
    /// <summary>Takes some milliseconds: for a worker thread.</summary>
    public static void Look()
    {
        try { var found = new SortedSet<string>(StringComparer.OrdinalIgnoreCase); using var me = System.Diagnostics.Process.GetCurrentProcess(); foreach (System.Diagnostics.ProcessModule m in me.Modules) { string n = m.ModuleName ?? ""; if (Known.Any(k => n.StartsWith(k, StringComparison.OrdinalIgnoreCase) || n.Contains(k, StringComparison.OrdinalIgnoreCase) && k.Length > 4) || n.EndsWith(".addon64", StringComparison.OrdinalIgnoreCase) || n.EndsWith(".addon", StringComparison.OrdinalIgnoreCase)) found.Add(n); } names = found.Count == 0 ? "nothing known" : string.Join(", ", found); } catch (Exception e) { names = e.Message; }
    }
}
