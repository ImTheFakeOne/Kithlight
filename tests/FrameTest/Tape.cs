using System.Text.RegularExpressions; using Kithlight.Render;

/// <summary>Plays a frame that was recorded in the real game with "/kith render frame", target by target, to a FrameWatch.</summary>
sealed partial class Tape : ILooker
{
    /// <summary>One change of targets.</summary>
    public readonly record struct Pass(int N, string Colour, string Depth) { public bool OnScene => Depth == Scene; }
    public const string Scene = "SCENE"; public readonly FrameWatch Watch; readonly Dictionary<string, (int Id, int W, int H)> known = new(); readonly Dictionary<nint, Look> looks = new(); int next = 100; public int W, H, Frames; public string Back = "";
    /// <summary>Where kith were drawn: the frame, the pass in it, the picture.</summary>
    public readonly List<(int Frame, int Pass, string Picture)> Drawn = new();
    public Tape() => Watch = new(this); public Look At(nint view) => looks.GetValueOrDefault(view);
    [GeneratedRegex(@"(SCENE-DEPTH |BACKBUFFER )?(T\w+)\((\d+)x(\d+)\)")] private static partial Regex Target();
    public List<Pass> Read(string file)
    {
        var all = new List<Pass>(); foreach (var line in File.ReadAllLines(file))
        {
            if (line.Trim() == "") continue; int at = line.IndexOf(" depth ", StringComparison.Ordinal); string Name(string part) { var m = Target().Match(part); if (!m.Success) return ""; string n = m.Groups[1].Value.StartsWith("SCENE") ? Scene : m.Groups[2].Value; Add(n, int.Parse(m.Groups[3].Value), int.Parse(m.Groups[4].Value)); if (m.Groups[1].Value.StartsWith("BACK")) Back = n; return n; }
            all.Add(new(int.Parse(line[..line.IndexOf(' ')]), Name(line[..at]), Name(line[at..])));
        }
        (_, W, H) = known[Back]; return all;
    }
    public string Add(string name, int w, int h) { if (!known.ContainsKey(name)) { known[name] = (next, w, h); foreach (int kind in new[] { 0, 1 }) looks[next * 10 + kind] = new(next, w, h); next++; } return name; }
    public string NameOf(nint texture) => known.FirstOrDefault(k => k.Value.Id == texture).Key ?? "?";
    /// <summary>shownAt: the pass at which another thread says that a picture was shown. Usually the end.</summary>
    public void Play(IReadOnlyList<Pass> frame, int shownAt = int.MaxValue, Action<Pass, bool>? beside = null /* before FrameWatch hears of a pass, and after */)
    {
        for (int i = 0; i < frame.Count; i++) { if (i == shownAt) Watch.Presented(); var p = frame[i]; Watch.SceneDepth = known[Scene].Id; Watch.BackBuffer = known[Back].Id; Watch.ScreenW = W; Watch.ScreenH = H; beside?.Invoke(p, true); bool now = Watch.Bind(p.N, p.Colour == "" ? 0 : known[p.Colour].Id * 10, p.Depth == "" ? 0 : known[p.Depth].Id * 10 + 1); beside?.Invoke(p, false); if (now) Drawn.Add((Frames, i, NameOf(Watch.Picture))); }
        if (shownAt >= frame.Count) Watch.Presented(); Frames++;
    }
}
