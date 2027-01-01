using System.Numerics; using Kithlight.Core.Models;
namespace Kithlight.Sculpting;

/// <summary>Do two levels of a kith have the same outline? Seen from the front, the side and between, at about the size at which one gives way to the other.</summary>
public static class Outline
{
    /// <summary>Part of the finer outline that the two don't share, and the part of it that has nothing of the coarser one within two pixels: a limb that is gone. The worst of three views.</summary>
    public static (float Differ, float Gone) Of(SkinLevel fine, SkinLevel rough, int tall) => Of(Array.ConvertAll(fine.V, v => v.P), Array.ConvertAll(fine.I, i => (int)i), Array.ConvertAll(rough.V, v => v.P), Array.ConvertAll(rough.I, i => (int)i), tall);
    public static (float Differ, float Gone) Of(Vector3[] fine, int[] fineI, Vector3[] rough, int[] roughI, int tall)
    {
        var lo = new Vector3(1e9f); var hi = -lo; foreach (int i in fineI) { lo = Vector3.Min(lo, fine[i]); hi = Vector3.Max(hi, fine[i]); } var mid = (lo + hi) / 2; float k = tall / MathF.Max(hi.Y - lo.Y, 1e-4f); float differ = 0, gone = 0;
        foreach (float turn in new[] { 0, .9f, MathF.PI / 2 })
        {
            var x = new Vector3(MathF.Cos(turn), 0, MathF.Sin(turn)) * k; float reach = Vector3.Distance(lo, hi) * k; int w = (int)reach + 8; var a = Cover(Fill(fine, fineI, mid, x * Sub, k * Sub, w * Sub), w); var b = Cover(Fill(rough, roughI, mid, x * Sub, k * Sub, w * Sub), w); float all = 0, odd = 0, lost = 0;
            for (int i = 0; i < a.Length; i++) { all += a[i]; odd += MathF.Abs(a[i] - b[i]); if (a[i] < .4f) continue; bool near = false; for (int dy = -2; dy <= 2 && !near; dy++) for (int dx = -2; dx <= 2; dx++) { int j = i + dy * w + dx; if (j >= 0 && j < b.Length && b[j] > .12f) { near = true; break; } } if (!near) lost += a[i]; }
            differ = MathF.Max(differ, odd / MathF.Max(all, 1)); gone = MathF.Max(gone, lost / MathF.Max(all, 1));
        }
        return (differ, gone);
    }
    const int Sub = 4;
    /// <summary>How much of each pixel is covered.</summary>
    static float[] Cover(bool[] a, int w) { var o = new float[w * w]; for (int y = 0; y < w * Sub; y++) for (int x = 0; x < w * Sub; x++) if (a[y * w * Sub + x]) o[y / Sub * w + x / Sub] += 1f / (Sub * Sub); return o; }
    static bool[] Fill(Vector3[] P, int[] I, Vector3 mid, Vector3 x, float k, int w)
    {
        var o = new bool[w * w]; var p = new Vector2[P.Length]; for (int i = 0; i < p.Length; i++) { var d = P[i] - mid; p[i] = new(Vector3.Dot(d, x) + w / 2f, w / 2f - d.Y * k); }
        for (int t = 0; t < I.Length; t += 3)
        {
            Vector2 a = p[I[t]], b = p[I[t + 1]], c = p[I[t + 2]]; float area = (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X); if (MathF.Abs(area) < 1e-6f) continue; int x0 = Math.Max(0, (int)MathF.Min(a.X, MathF.Min(b.X, c.X))), x1 = Math.Min(w - 1, (int)MathF.Max(a.X, MathF.Max(b.X, c.X))), y0 = Math.Max(0, (int)MathF.Min(a.Y, MathF.Min(b.Y, c.Y))), y1 = Math.Min(w - 1, (int)MathF.Max(a.Y, MathF.Max(b.Y, c.Y)));
            for (int y = y0; y <= y1; y++) for (int q = x0; q <= x1; q++) { var s = new Vector2(q + .5f, y + .5f); float u = ((b.X - a.X) * (s.Y - a.Y) - (b.Y - a.Y) * (s.X - a.X)) / area, v = ((c.X - b.X) * (s.Y - b.Y) - (c.Y - b.Y) * (s.X - b.X)) / area; if (u >= 0 && v >= 0 && u + v <= 1) o[y * w + q] = true; }
        }
        return o;
    }
}
