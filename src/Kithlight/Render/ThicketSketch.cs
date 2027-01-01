using System.Numerics; using Kithlight.Core;
namespace Kithlight.Render;

/// <summary>One stroke of a thicket for the old painter: a slim triangle from two points beside Root to Tip, and a dot of radius Dot on the tip when that is more than nothing. Colours are ImGui's: alpha, blue, green, red. Wide and Dot are in yalms.</summary>
public readonly record struct Stroke(Vector3 Root, Vector3 Tip, float Wide, float Dot, uint Colour, uint Light);

/// <summary>A thicket in a few strokes, for when nothing can be drawn inside FFXIV's frame. Nothing hides anything there, so it is an airy sketch: enough to see where the growth is and of what kind, and never a carpet over people's legs. No Direct3D, no garbage.</summary>
public static class ThicketSketch
{
    static readonly (uint Leaf, uint Light, float High, float Wide, float Dot)[] looks = [(0x4C8A52, 0xFFB648, .85f, .030f, .055f), (0x74967F, 0xF2D8CC, .98f, .024f, .045f), (0x147078, 0x74F0D0, .62f, .050f, .030f), (0xA8301A, 0xFFA040, .70f, .045f, .040f), (0x7FB4CC, 0xE8F6FF, .55f, .040f, .070f), (0x7A48C0, 0xDCC0FF, .58f, .075f, 0), (0x357C60, 0xC8C4FF, .82f, .030f, .065f), (0x6E95A8, 0x78A0F0, .68f, .030f, .065f)];
    /// <summary>Fills `into` and says how many strokes it holds. A third of them stand along the rim, so its shape can be seen. 60 to 90 are plenty up close, 24 at thirty yalms. They stay the same for the same thicket and length of `into`, and only sway with `time`, lean away from `walkers` and shake with Stir.</summary>
    public static int Fill(in ThicketDraw t, float time, ReadOnlySpan<Vector4> walkers, Span<Stroke> into)
    {
        if (t.Shape is not { } s || t.Ground is not { } g || t.Side < 2 || g.Length < t.Side * t.Side || !(t.Alpha > .01f) || (uint)s.Kind >= looks.Length || !(s.Radius > 0)) return 0; var k = looks[(int)s.Kind]; int n = 0, rim = into.Length / 3; uint a = (uint)(Math.Clamp(t.Alpha, 0, 1) * 215) << 24, leaf = a | Turned(k.Leaf), light = a | Turned(k.Light);
        for (int i = 0; i < into.Length; i++)
        {
            float luck = (i * .7548777f + s.Seed % 997 * .013f) % 1, turn = i < rim ? (i + luck * .6f) * MathF.Tau / rim : i * 2.399963f, far = i < rim ? .95f : .90f * MathF.Sqrt((i - rim + .5f) / (into.Length - rim)), edge = s.Edge(MathF.IEEERemainder(turn, MathF.Tau)) * far, x = MathF.Cos(turn) * edge, z = MathF.Sin(turn) * edge;
            float u = Math.Clamp((x / s.Radius + 1) / 2, 0, 1) * (t.Side - 1), v = Math.Clamp((z / s.Radius + 1) / 2, 0, 1) * (t.Side - 1); int cx = Math.Min((int)u, t.Side - 2), cz = Math.Min((int)v, t.Side - 2), at = cz * t.Side + cx; float y = float.Lerp(float.Lerp(g[at], g[at + 1], u - cx), float.Lerp(g[at + t.Side], g[at + t.Side + 1], u - cx), v - cz); if (!float.IsFinite(y)) continue;
            var root = new Vector3(s.X + x, y, s.Z + z); float high = k.High * (.75f + .4f * luck) * (i < rim ? .75f : 1), wave = .10f + .07f * MathF.Sin(time * sway + (x + z) * .7f + luck * 3); var lean = new Vector2(.82f, .57f) * wave + new Vector2(MathF.Cos(turn), MathF.Sin(turn)) * (.12f * luck);
            foreach (ref readonly var w in walkers) { var d = new Vector2(root.X - w.X, root.Z - w.Z); float r = d.Length(), p = 1 - r / (w.W + .6f); if (p > 0) lean += d / MathF.Max(r, .05f) * (p * .7f); } if (t.Stir > 0) { float dx = root.X - t.At.X, dz = root.Z - t.At.Z, near = t.Stir * MathF.Exp(-(dx * dx + dz * dz) / 3.2f); if (near > .01f) lean += new Vector2(MathF.Sin(time * shake1 + luck * 6), MathF.Sin(time * shake2 + luck * 4)) * (near * .3f); }
            float l = lean.Length(); if (l > .8f) lean *= .8f / l; l = MathF.Min(l, .8f); into[n++] = new(root, root + new Vector3(lean.X * high, high * MathF.Sqrt(1 - l * l), lean.Y * high), k.Wide, k.Dot * (.8f + .4f * luck), leaf, light);
        }
        return n;
    }
    static readonly float sway = Kithlight.Core.Models.KithRenderer.Beat(1.7f), shake1 = Kithlight.Core.Models.KithRenderer.Beat(17), shake2 = Kithlight.Core.Models.KithRenderer.Beat(14);
    static uint Turned(uint rgb) => rgb >> 16 & 0xFF | rgb & 0xFF00 | (rgb & 0xFF) << 16;
}
