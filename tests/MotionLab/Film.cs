using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core; using Kithlight.Render;
/// <summary>One moment: where the one who plays stands, and the camera round them.</summary>
public readonly record struct Shot(Vector2 Who, float Yaw, float Pitch, float Away);
/// <summary>How a camera moves. The eye swings round the one who plays, as in FFXIV, so that turning also moves it.</summary>
sealed record Film(string Name, float Seconds, Func<float, Shot> At)
{
    static float Ease(float t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); } const float D = MathF.PI / 180; static readonly Vector2 Start = new(.9f, 3.4f);
    /// <summary>FFXIV: six yalms a second at a run. A hand on a mouse turns half round in a third to half a second.</summary>
    public static readonly Film[] All =
    [
        new("turn", 1, t => new(Start, 20 * D + 30 * D * t, 20 * D, 8)), new("flick", 1, t => new(Start, 20 * D + 180 * D * Ease((t - .1f) / .6f), 20 * D, 8)), new("look", 1, t => new(Start, 20 * D + 180 * D * Ease((t - .1f) / .6f), 12 * D, .05f)), new("tilt", 1, t => new(Start, 20 * D, (10 + 45 * Ease(t)) * D, 8)), new("zoom", 1, t => new(Start, 20 * D, 20 * D, 3 + 15 * Ease(t))),
        new("walk", 1, t => new(Start + new Vector2(.3f, -1) * 2.3f * t, 17 * D, 20 * D, 8)), new("run", 1, t => new(Start + new Vector2(.3f, -1) * 5.75f * t, 17 * D, 20 * D, 8)), new("ride", 1, t => new(Start + new Vector2(.3f, -1) * 14 * t, 17 * D, 20 * D, 12)), new("turnrun", 1, t => new(Start + new Vector2(.3f, -1) * 5.75f * t, 17 * D + 100 * D * t, 20 * D, 8)),
    ];
    /// <summary>eye and the point it looks at.</summary>
    public (Vector3 Eye, Vector3 To) Camera(float t) { var s = At(t); var to = new Vector3(s.Who.X, Land.Height(s.Who.X, s.Who.Y) + 1.4f, s.Who.Y); var d = new Vector3(MathF.Sin(s.Yaw) * MathF.Cos(s.Pitch), MathF.Sin(s.Pitch), MathF.Cos(s.Yaw) * MathF.Cos(s.Pitch)); var eye = to + d * s.Away; eye.Y = MathF.Max(eye.Y, Land.Height(eye.X, eye.Z) + .8f); return (eye, to); }
    public View Cam(float t, int w, int h, float tight = 1, Vector2 nudge = default) { var (e, to) = Camera(t); return new(e, to, w, h, .78f, tight, nudge); }
}
/// <summary>What the game would have drawn. It takes longer than the meadow, so it is kept on disk from one run to the next.</summary>
static class Scenes
{
    public static (Vector3[] Px, float[] Z) Of(Land land, in View v)
    {
        int w = v.W, h = v.H; var v1 = v; string key = $"{land.Hour}_{w}x{h}_{BitConverter.SingleToInt32Bits(v.VP.M11 + v.VP.M31 * 3 + v.VP.M32 * 7 + v.VP.M41 * 11 + v.VP.M42 * 13 + v.VP.M43):X8}{BitConverter.SingleToInt32Bits(v.VP.M31 + v.VP.M12 * 5 + v.VP.M22 * 3 + v.VP.M44 + (land.Person is { } p ? p.X * 17 + p.Y : 0)):X8}"; var f = Path.Combine(Rig.Tmp, key + ".raw"); var px = new Vector3[w * h]; var z = new float[w * h];
        if (File.Exists(f)) { var b = File.ReadAllBytes(f); if (b.Length == w * h * 16) { MemoryMarshal.Cast<byte, Vector3>(b.AsSpan(0, w * h * 12)).CopyTo(px); MemoryMarshal.Cast<byte, float>(b.AsSpan(w * h * 12)).CopyTo(z); return (px, z); } }
        Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { var d = v1.Ray((x + .5f) / w, (y + .5f) / h); var t = land.Trace(v1.Eye, d, land.Most); z[y * w + x] = t.T; px[y * w + x] = land.Shade(v1.Eye, d, t); } }); Directory.CreateDirectory(Rig.Tmp); using var o = File.Create(f); o.Write(MemoryMarshal.AsBytes(px.AsSpan())); o.Write(MemoryMarshal.AsBytes(z.AsSpan())); return (px, z);
    }
}
