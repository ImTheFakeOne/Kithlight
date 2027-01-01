using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>Small things that several kith between 37 and 51 share: mottled coats, petals that cup, paws.</summary>
static class HandsC
{
    public static Vector3 Mix(Vector3 a, uint b, float k) => Vector3.Lerp(a, Rgb(b), Math.Clamp(k, 0, 1));
    public static float Lerp(float a, float b, float t) => a + (b - a) * t;
    /// <summary>Two sizes of soft cloud, about 0 to 1 with a wide middle.</summary>
    public static float Cloud(Vector3 p, float often) => Noise(p * often) * .62f + Noise(p * often * 2.7f + new Vector3(7, 3, 11)) * .38f;
    /// <summary>A petal like a spoon: narrow foot, widest at `belly`, pointed or round end, its sides curling towards the inside.</summary>
    public static Piece Spoon(this Sculpt s, Vector3 root, Vector3 tip, float w, Coat coat, Vector3 face, float sag, float cup, float belly = .58f, float point = .7f, int nu = 7, int nv = 4)
    {
        var d = Vector3.Normalize(tip - root); var o = Vector3.Normalize(face - d * Vector3.Dot(face, d)); var x = Vector3.Cross(o, d); var mid = (root + tip) / 2 + o * sag * 2; float pw = MathF.Log(.5f) / MathF.Log(belly);
        var made = s.Sheet((u, v) => { float q = v * 2 - 1, a = 1 - u, t = MathF.Pow(u, pw), wide = w * MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * t)), point) + w * .10f * a + .002f; var on = root * a * a + mid * 2 * u * a + tip * u * u; float turn = q * cup; return on + x * (MathF.Abs(cup) < .01f ? q * wide : MathF.Sin(turn) / cup * wide) - o * ((1 - MathF.Cos(turn)) / MathF.Max(.01f, MathF.Abs(cup)) * wide); }, nu, nv, coat); made.Keep = 2; return made;
    }
    /// <summary>A paw with toes that are part of it: call it in the leg's or the paw's own skin. at: middle of the sole, on the ground.</summary>
    public static void Paw(this Sculpt s, Vector3 at, float w, float h, float l, int toes, Coat fur, string joint, float claw = 0, Coat? nail = null, float turn = 0)
    {
        float c = MathF.Cos(turn), n = MathF.Sin(turn); Vector3 P(float x, float y, float z) => at + new Vector3(x * c + z * n, y, z * c - x * n);
        s.Loft([P(0, h * .95f, -l * .55f), P(0, h * .78f, l * .05f), P(0, h * .52f, l * .55f)], [w * .78f, w * .96f, w * .80f], [h * .85f, h * .74f, h * .46f], fur).Ends(.7f).On(joint).Pair();
        for (int i = 0; i < toes; i++) { float q = toes == 1 ? 0 : i / (toes - 1f) * 2 - 1, x = q * w * .72f, z = l * (.78f - .20f * q * q), r = w * 1.02f / toes; s.Loft([P(x * .8f, h * .62f, z - l * .42f), P(x, h * .60f, z), P(x * 1.04f, h * .34f, z + l * .26f)], [r * .9f, r * 1.02f, r * .72f], [h * .44f, h * .50f, h * .32f], fur).Blend(r * .28f).Ends(.8f).On(joint).Pair(); if (claw > 0) s.Horn([P(x * 1.05f, h * .42f, z + l * .36f), P(x * 1.1f, h * .36f, z + l * .36f + claw * .6f), P(x * 1.12f, h * .06f, z + l * .36f + claw)], r * .42f, nail!).On(joint).Pair(); }
    }
    /// <summary>A bolt with hard corners: a four sided rod through points, as thick as `r` says for each.</summary>
    public static Piece Bolt(this Sculpt s, IReadOnlyList<Vector3> at, Func<float, float> r, Coat coat, float flat = .7f, Vector3? face = null)
    {
        int n = at.Count; var f = face ?? Vector3.UnitZ; Vector3 Side(int i) { var d = at[Math.Min(i + 1, n - 1)] - at[i]; if (i == n - 1) d = at[i] - at[i - 1]; return Vector3.Normalize(Vector3.Cross(f, Vector3.Normalize(d))); }
        var p = s.Sheet((u, v) => { int i = (int)MathF.Round(u * (n - 1)); var a = Side(Math.Max(0, i - 1)); var b = Side(i); var x = a + b; x = x.LengthSquared() < .05f ? b : Vector3.Normalize(x); float long_ = 1 / MathF.Max(.55f, Vector3.Dot(x, b)); float t = v * MathF.Tau, w = r(u); return at[i] + x * (MathF.Cos(t) * w * long_) + f * (MathF.Sin(t) * w * flat); }, n - 1, 4, coat); p.Keep = 3; return p;
    }
    /// <summary>A dry stem that wanders round a ball, kept away from a round window in it.</summary>
    public static Vector3[] Round(Random q, Vector3 mid, Vector3 r, Vector3 window, float open, float turn, int n = 9, float wobble = .06f)
    {
        float R() => q.NextSingle() * 2 - 1; var ax = Vector3.Normalize(new(R(), R(), R())); var a = Vector3.Normalize(Vector3.Cross(ax, MathF.Abs(ax.Y) < .8f ? Vector3.UnitY : Vector3.UnitX)); var b = Vector3.Cross(ax, a); float from = q.NextSingle() * MathF.Tau, lean = R() * .35f, ph = q.NextSingle() * 6; var o = new Vector3[n];
        for (int i = 0; i < n; i++) { float t = from + turn * i / (n - 1f); var d = Vector3.Normalize(a * MathF.Cos(t) + b * MathF.Sin(t) + ax * (lean + .16f * MathF.Sin(t * 2 + ph))); float c = Vector3.Dot(d, window); if (c > open) { var side = d - window * c; side = side.LengthSquared() < 1e-4f ? b : Vector3.Normalize(side); d = window * open + side * MathF.Sqrt(1 - open * open); } o[i] = mid + d * r * (1 + wobble * MathF.Sin(t * 3 + ph) + (i == 0 || i == n - 1 ? -.10f : 0)); } return o;
    }
    /// <summary>A hoop round an axis.</summary>
    public static Shape Ring(this Sculpt s, Vector3 mid, Vector3 axis, float r, float across, float thick, Coat coat, float oval = 1) { axis = Vector3.Normalize(axis); var x = Vector3.Normalize(Vector3.Cross(MathF.Abs(axis.Y) > .9f ? Vector3.UnitZ : Vector3.UnitY, axis)); var y = Vector3.Cross(axis, x); return s.Loft(Enumerable.Range(0, 31).Select(i => { float a = i * MathF.Tau / 30; return mid + x * (MathF.Cos(a) * r) + y * (MathF.Sin(a) * r * oval); }).ToArray(), [across, across], [thick, thick], coat, axis); }
    /// <summary>A sucker: a small cup with a raised lip.</summary>
    public static Piece Cup(this Sculpt s, Vector3 at, Vector3 out_, float r, Coat coat, uint deep) { out_ = Vector3.Normalize(out_); var x = Vector3.Normalize(Vector3.Cross(MathF.Abs(out_.Y) > .8f ? Vector3.UnitX : Vector3.UnitY, out_)); var y = Vector3.Cross(out_, x); var d = Rgb(deep); return s.Sheet((u, v) => { float a = v * MathF.Tau, q = u < .25f ? .02f : u < .7f ? .72f : 1, h = u < .25f ? .05f : u < .7f ? .42f : -.1f; return at + (x * MathF.Cos(a) - y * MathF.Sin(a)) * r * q + out_ * (r * h); }, 2, 7, coat).Tint((ref Spot p) => p.C = Vector3.Lerp(d, p.C, Smooth(.1f, .5f, p.U))); }
    /// <summary>Spares the eyes when a body is rich in other triangles: pupils stay round.</summary>
    public static void KeepEyes(this Sculpt s) { foreach (var p in s.Pieces) if (p.Pupil >= 0) p.Keep = 9; }
    /// <summary>Print on a page: `at` gives the place for x (0 to 1, left to right) and y (0 to 1, from the foot of the page), a hair above the paper. look: 0 text, 1 text with a round picture, 2 text with a rubric, 3 a ringed passage.</summary>
    public static void Print(this Sculpt s, Func<float, float, Vector3> at, int seed, int look, string joint, float y0 = .1f, float y1 = .92f, int lines = 8, float thick = .32f, uint ink = 0x2E2440, uint red = 0xB03048)
    {
        void Bar(float xa, float xb, float y, float h, uint c) { var p = s.Sheet((u, v) => at(Lerp(xa, xb, u), y + (v - .5f) * h), 2, 1, new Coat(Stuff.Cloth, c)).On(joint); p.Keep = 5; } float step = (y1 - y0) / lines, tall = step * thick;
        for (int i = 0; i < lines; i++)
        {
            float y = y1 - (i + .5f) * step, x = .12f + (i == 0 ? .08f : 0), end = .88f - (Noise(new(i * 3.7f, seed, 2)) > .6f ? .28f : .04f * Noise(new(i, seed, 5))); if (look == 1 && i < lines * .45f) continue; bool rubric = look == 2 && (i == 0 || i == lines - 1); int w = 0;
            while (x < end - .05f) { float len = .10f + .22f * Noise(new(i * 5.1f, w * 3.3f, seed)); float to = MathF.Min(end, x + len); Bar(x, to, y, tall, rubric || i == lines - 1 && seed % 3 == 0 ? red : ink); x = to + .035f; if (++w > 7) break; }
        }
        if (look == 1) { var m = new Vector2(.5f, y1 - (y1 - y0) * .22f); float r = (y1 - y0) * .19f; var p = s.Sheet((u, v) => at(m.X + MathF.Sin(v * MathF.Tau) * u * r * 1.1f, m.Y + MathF.Cos(v * MathF.Tau) * u * r), 2, 14, new Coat(Stuff.Cloth, red)).On(joint).Tint((ref Spot q) => q.C *= .8f + .35f * Smooth(.3f, 1, q.U)); p.Keep = 4; Bar(.42f, .58f, m.Y - r * .1f, tall * .8f, ink); var t = s.Sheet((u, v) => at(m.X + .10f - .2f * u + (v - .5f) * .03f, m.Y + r * 1.2f - u * r * 2), 1, 1, new Coat(Stuff.Cloth, ink)).On(joint); t.Keep = 4; }
        if (look == 3) { var m = new Vector2(.5f, (y0 + y1) * .5f); var p = s.Sheet((u, v) => at(m.X + MathF.Sin(u * 6.9f) * (.34f - .03f * u) * (v > .5f ? 1 : .92f), m.Y + MathF.Cos(u * 6.9f) * (y1 - y0) * (.25f - .02f * u) * (v > .5f ? 1 : .90f)), 18, 1, new Coat(Stuff.Cloth, red)).On(joint); p.Keep = 5; }
    }
    /// <summary>Craters: how far a place is from the middle of the nearest bowl (0 in it, 1 at its rim, more outside) and that bowl's chance. One place for a bowl to a unit; `many` of them are there.</summary>
    public static (float D, float Chance) Bowls(Vector3 p, float many = .6f)
    {
        static float H(int x, int y, int z, int s) { uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)z * 2246822519u + (uint)s * 3266489917u; h = (h ^ h >> 13) * 1274126177u; h = (h ^ h >> 15) * 2246822519u; return ((h ^ h >> 16) & 0xFFFF) / 65535f; }
        int x = (int)MathF.Floor(p.X), y = (int)MathF.Floor(p.Y), z = (int)MathF.Floor(p.Z); float best = 9, who = 0; for (int i = x - 1; i <= x + 1; i++) for (int j = y - 1; j <= y + 1; j++) for (int k = z - 1; k <= z + 1; k++) { float h = H(i, j, k, 1); if (h > many) continue; var at = new Vector3(i + H(i, j, k, 2), j + H(i, j, k, 3), k + H(i, j, k, 4)); float d = Vector3.Distance(p, at) / (.16f + .30f * H(i, j, k, 5)); if (d < best) { best = d; who = h; } } return (best, who);
    }
    /// <summary>Heaped cloud: round heads pushed together, 0 in the creases between them to about 1 on top of one. One head to a unit.</summary>
    public static float Puffs(Vector3 p, float soft = .16f)
    {
        static float H(int x, int y, int z, int s) { uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)z * 2246822519u + (uint)s * 3266489917u; h = (h ^ h >> 13) * 1274126177u; h = (h ^ h >> 15) * 2246822519u; return ((h ^ h >> 16) & 0xFFFF) / 65535f; }
        int x = (int)MathF.Floor(p.X), y = (int)MathF.Floor(p.Y), z = (int)MathF.Floor(p.Z); float top = 0; for (int i = x - 1; i <= x + 1; i++) for (int j = y - 1; j <= y + 1; j++) for (int k = z - 1; k <= z + 1; k++) { var d = p - new Vector3(i + .15f + .7f * H(i, j, k, 2), j + .15f + .7f * H(i, j, k, 3), k + .15f + .7f * H(i, j, k, 4)); float r = .78f + .25f * H(i, j, k, 5), q = r * r - d.LengthSquared(); if (q <= 0) continue; top = Shape.Smax(top, MathF.Sqrt(q), soft); } return top;
    }
}
