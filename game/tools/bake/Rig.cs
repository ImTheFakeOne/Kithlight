using System.Numerics; using Kithlight.Core.Models;
namespace Bake;
/// <summary>How one model is turned into pixels: its size, its charm and its own colour choices.</summary>
sealed record Look
{
    public float Px = 24;            // pixels per unit
    public float Head = 1, HeadY = 1; // charm: bigger heads
    public float Eye = 1;            // bigger eyes
    public float Tall = 1;           // squeezes everything below the head
    public float Fat = .010f;        // swells thin limbs, in units
    public float Up = .92f, Lean = .42f; // how much of height, and of depth, is seen
    public float Line = .075f;       // depth step that earns an inner line
    public float Swing = 1;          // how far limbs move
    public float Grow = 1;           // larger than life
    public string Mood = "plain";     // for portraits: plain, glad, sad, cross
    public float EyeOut = 1;         // eyes further apart
    public (uint, uint)[] SkipPair = []; // shapes of two colours to leave out
    public bool Still, Plain;        // Plain: no brows or mouth, which only smudge a small face
    public Dictionary<uint, string>? Own; // model colour -> "ramp:step"
    public HashSet<uint> Skip = [];  // model colours to leave out: too small to read
    public float[] Yaw = [0, 40, 76, 138, 180];
}
struct EyeSpot { public Vector3 C, Look; public float R, Tall; public Vector3 Iris; public int Part; }
/// <summary>A model taken apart into the shapes it was built of, and the eyes set aside to be drawn by hand rules.</summary>
sealed class Rig
{
    public readonly KithMesh M; public readonly Look K; public readonly int[] Comp; public readonly int Comps; public readonly Vector3[] P; public readonly (Vector3 A, Vector3 B, bool Two)[] Tint; public readonly bool[] Gone; public readonly List<EyeSpot> Eyes = new();
    public readonly float[] Glow, Bias, Size; public readonly int[] PartOf; public readonly bool[] Foot, InHead; public readonly float Height; public readonly Vector3[] Pivot; public Vector3 Mouth; public int MouthPart = -1; public Vector3 SkinColor;
    public Rig(KithMesh m, Look k)
    {
        M = m; K = k; int n = m.V.Length; var up = Enumerable.Range(0, n).ToArray(); int Find(int a) { while (up[a] != a) a = up[a] = up[up[a]]; return a; }
        for (int i = 0; i < m.I.Length; i += 3) { int a = Find(m.I[i]), b = Find(m.I[i + 1]), c = Find(m.I[i + 2]); up[b] = a; up[Find(c)] = a; }
        // Flat faceted shapes share no corners: join what touches at the same spot in the same part and was made in one go
        var last = new Dictionary<(int, int, int, int), int>(); for (int i = 0; i < n; i++) { var q = m.V[i].P * 2000; var key = ((int)MathF.Round(q.X), (int)MathF.Round(q.Y), (int)MathF.Round(q.Z), m.V[i].Part); if (last.TryGetValue(key, out int j) && i - j < 90) { int a = Find(i), b = Find(j); if (a != b) up[a] = b; } last[key] = i; }
        var ids = new Dictionary<int, int>(); Comp = new int[n]; for (int i = 0; i < n; i++) { int r = Find(i); if (!ids.TryGetValue(r, out int c)) ids[r] = c = ids.Count; Comp[i] = c; } Comps = ids.Count;
        P = m.V.Select(v => v.P).ToArray(); Tint = new (Vector3, Vector3, bool)[Comps]; Gone = new bool[Comps]; Glow = new float[Comps]; Bias = new float[Comps]; PartOf = new int[Comps]; Size = new float[Comps];
        var by = Enumerable.Range(0, n).GroupBy(i => Comp[i]).OrderBy(g => g.Key).Select(g => g.ToArray()).ToArray();
        for (int c = 0; c < Comps; c++)
        {
            var g = by[c]; var a = m.V[g[0]].C; var far = g.MaxBy(i => Vector3.DistanceSquared(m.V[i].C, a)); var b = m.V[far].C; var a2 = m.V[g.MaxBy(i => Vector3.DistanceSquared(m.V[i].C, b))].C; Tint[c] = (a2, b, Vector3.Distance(Pal.Lab(a2), Pal.Lab(b)) > .035f);
            Glow[c] = g.Average(i => m.V[i].Glow); Bias[c] = g.Average(i => m.V[i].Bias); PartOf[c] = m.V[g[0]].Part; var mid = g.Aggregate(Vector3.Zero, (s, i) => s + m.V[i].P) / g.Length; Size[c] = g.Max(i => Vector3.Distance(m.V[i].P, mid)); if (k.Skip.Contains(Pal.Hex(a)) || k.Skip.Contains(Pal.Hex(b)) || k.SkipPair.Contains((Pal.Hex(m.V[g[0]].C), Pal.Hex(b)))) Gone[c] = true; if (g.Length == 17 && Bias[c] is > .03f and < .07f && k.Plain) { Gone[c] = true; if (MathF.Abs(mid.X) < .03f && Size[c] < .12f) { Mouth = mid; MouthPart = PartOf[c]; } }
        }
        // An eye is three balls in a row: dark, iris, glint
        for (int c = 0; c + 2 < Comps; c++) if (Pal.Hex(m.V[by[c][0]].C) == 0x17131F && Pal.Hex(m.V[by[c + 2][0]].C) == 0xFFFFFF && by[c].Length == 63)
        {
            var g = by[c]; var mid = g.Aggregate(Vector3.Zero, (s, i) => s + m.V[i].P) / g.Length; var up2 = m.V[g[0]].P - m.V[g[^1]].P; float tall = up2.Length() / 2; var upN = Vector3.Normalize(up2); float rad = 0; foreach (int i in g) { var d = m.V[i].P - mid; d -= upN * Vector3.Dot(d, upN); rad = MathF.Max(rad, d.Length()); }
            var im = by[c + 1].Aggregate(Vector3.Zero, (s, i) => s + m.V[i].P) / by[c + 1].Length; var look = im - mid; look -= upN * Vector3.Dot(look, upN); Eyes.Add(new EyeSpot { C = mid, R = rad, Tall = tall / rad, Look = Vector3.Normalize(look), Iris = m.V[by[c + 1][0]].C, Part = PartOf[c] }); Gone[c] = Gone[c + 1] = Gone[c + 2] = true;
        }
        int np = m.Parts.Length; InHead = new bool[np]; int[] headOf = new int[np]; Array.Fill(headOf, -1); for (int i = 1; i < np; i++) { int p = m.Parts[i].Parent; headOf[i] = p > 0 && headOf[p] >= 0 ? headOf[p] : m.Parts[i].Anim == Anim.Head ? i : -1; InHead[i] = headOf[i] >= 0; }
        Vector3 Charm(Vector3 p, int part) { if (headOf[part] >= 0) { var v = m.Parts[headOf[part]].Pivot; var d = p - v; return new Vector3(v.X, v.Y * k.Tall, v.Z) + new Vector3(d.X * k.Head, d.Y * k.Head * k.HeadY, d.Z * k.Head); } return new(p.X, p.Y * k.Tall, p.Z); }
        for (int i = 0; i < n; i++) P[i] = Charm(m.V[i].P + m.V[i].N * k.Fat * (Size[Comp[i]] < .5f ? 1 : .3f), m.V[i].Part);
        for (int i = 0; i < Eyes.Count; i++) { var e = Eyes[i]; e.C.X *= k.EyeOut; e.C = Charm(e.C, e.Part); if (headOf[e.Part] >= 0) e.R *= k.Head; e.R *= k.Eye; Eyes[i] = e; }
        if (MouthPart >= 0) { Mouth = Charm(Mouth, MouthPart); var skull = Enumerable.Range(0, Comps).Where(c => PartOf[c] == MouthPart).MaxBy(c => Size[c] < .4f && !Gone[c] && Bias[c] == 0 ? Vector3.Dot(m.V[by[c][0]].C, new(1)) * 0 + (c == Enumerable.Range(0, Comps).First(q => PartOf[q] == MouthPart) ? 1 : 0) : -1); SkinColor = Tint[skull].A; }
        // Moods bend the brows and the mouth, which are the only thin tubes on a face
        if (k.Mood != "plain") for (int c = 0; c < Comps; c++)
        {
            var g = by[c]; if (g.Length != 17 || !InHead[PartOf[c]] || Bias[c] is < .03f or > .07f) continue; var mid = g.Aggregate(Vector3.Zero, (s, i) => s + P[i]) / g.Length; float half = g.Max(i => MathF.Abs(P[i].X - mid.X)); bool mouth = MathF.Abs(mid.X) < .03f; float u = k.Head * .06f;
            foreach (int i in g) { float x = (P[i].X - mid.X) / half; if (mouth) P[i].Y += u * (k.Mood == "glad" ? x * x * .75f - .25f : k.Mood == "sad" ? -x * x * .8f + .3f : -x * x * .45f + .1f); else { float inner = -x * MathF.Sign(mid.X); P[i].Y += u * (k.Mood == "glad" ? .35f : k.Mood == "sad" ? inner * .55f + .25f : -inner * .60f - .15f); } }
        }
        Pivot = m.Parts.Select((q, i) => Charm(q.Pivot, i)).ToArray(); Height = P.Max(p => p.Y);
        // What stands on the ground stays there while the rest breathes
        var low = new float[np]; Array.Fill(low, 9); for (int i = 0; i < n; i++) low[m.V[i].Part] = MathF.Min(low[m.V[i].Part], P[i].Y); var tree = (float[])low.Clone(); for (int i = np - 1; i > 0; i--) if (m.Parts[i].Parent > 0) tree[m.Parts[i].Parent] = MathF.Min(tree[m.Parts[i].Parent], tree[i]);
        Foot = new bool[np]; for (int i = 1; i < np; i++) Foot[i] = m.Hover <= 0 && (m.Parts[i].Anim is Anim.Leg or Anim.Tap && tree[i] < Height * .12f || m.Parts[i].Parent > 0 && Foot[m.Parts[i].Parent]);
    }
}
/// <summary>One drawing's pose: where every part is turned, and how many whole pixels it is moved.</summary>
sealed class Pose { public Matrix4x4[] M = []; public Matrix4x4 Root = Matrix4x4.Identity; public int[] Dy = [], Dx = []; public bool Shut; }
static class Motion
{
    static float S(float x) => MathF.Sin(x); const float Tau = MathF.Tau;
    static Matrix4x4 About(Vector3 p, Matrix4x4 r) => Matrix4x4.CreateTranslation(-p) * r * Matrix4x4.CreateTranslation(p);
    /// <summary>Every movement here runs a whole number of times in one loop, and small ones move by whole pixels, so nothing shimmers.</summary>
    public static Pose At(Rig g, string anim, int i, int n)
    {
        var m = g.M; var k = g.K; float p = i / (float)n, t = p * Tau, h = g.Height; bool hover = m.Hover > 0; var o = new Pose { M = new Matrix4x4[m.Parts.Length], Dy = new int[m.Parts.Length], Dx = new int[m.Parts.Length] };
        bool walk = anim is "walk" or "run", run = anim == "run"; float lean = 0, ahead = 0, squash = 1, roll = 0, flap = walk ? 1.25f : 1, legs = walk ? run ? 1.45f : 1.15f : 0; int body = 0, head = 0;
        switch (anim)
        {
            case "idle" or "talk" or "sit" or "hold": body = i is 1 or 2 ? 1 : 0; head = i is 2 or 3 ? 1 : 0; if (anim == "talk") { body = 0; head = i % 2; } if (hover) body = head = (int)MathF.Round(-S(t) * 1.4f); break;
            case "walk" or "run": body = MathF.Abs(S(t)) > .5f ? 1 : 0; head = body; if (run) { body *= 2; head = body; lean = .22f; } if (hover) { body = head = (int)MathF.Round(-S(t) * 1.4f); lean = .16f; } break;
            case "attack": { float[] q = [-.45f, 1f, .75f, .15f]; lean = q[i] * .30f; ahead = q[i] * MathF.Min(.30f, h * .22f); squash = i == 0 ? .93f : i == 1 ? 1.04f : 1; flap = 1.6f; t = i * Tau / 4 + .8f; legs = i is 1 or 2 ? .6f : 0; break; }
            case "hurt": lean = i == 0 ? -.26f : -.14f; ahead = -.10f * h * (1 - i * .5f); squash = i == 0 ? .90f : .97f; o.Shut = true; break;
            case "faint": { float[] q = [.18f, .55f, 1, 1]; roll = q[i] * 1.36f; squash = i == 3 ? .94f : 1; o.Shut = i > 0; flap = .4f; break; }
            case "sleep": squash = .90f; o.Shut = true; body = i == 1 ? 1 : 0; head = body + 1; if (hover) { body = head = i; } break;
            case "throw": { float[] q = [-.5f, -.8f, .9f, .3f]; lean = q[i] * .16f; break; }
        }
        o.Root = Matrix4x4.CreateScale(2 - squash, squash, 2 - squash) * Matrix4x4.CreateRotationX(lean) * Matrix4x4.CreateRotationZ(roll) * Matrix4x4.CreateTranslation(0, 0, ahead);
        for (int j = 0; j < m.Parts.Length; j++)
        {
            var a = m.Parts[j]; float w = a.Amp * k.Swing, ph = a.Phase; Matrix4x4 r = Matrix4x4.Identity; bool foot = g.Foot[j];
            switch (a.Anim)
            {
                case Anim.Leg: r = Matrix4x4.CreateRotationX(S(t + ph) * .62f * legs * MathF.Min(1.2f, w)); if (foot && walk && !(a.Parent > 0 && g.Foot[a.Parent])) o.Dy[j] -= (int)MathF.Round(MathF.Max(0, -MathF.Cos(t + ph)) * (run ? 3 : 2) * MathF.Min(1, k.Px * h / 40)); break;
                case Anim.Tail: r = Matrix4x4.CreateRotationY(S(t + ph) * .30f * w) * Matrix4x4.CreateRotationX(S(t + ph + 1) * .07f * w); break;
                case Anim.WingL or Anim.WingR: { float f = (S(t + ph) * .46f * flap + .12f) * w; r = Matrix4x4.CreateRotationZ(a.Anim == Anim.WingL ? -f : f); break; }
                case Anim.Orbit: r = Matrix4x4.CreateRotationY(p * Tau / 3 * MathF.Sign(w) + ph); break; // rings carry three alike beads
                case Anim.Wave: r = Matrix4x4.CreateRotationY(S(t - ph) * .18f * w) * Matrix4x4.CreateRotationX(S(t - ph + 1) * .07f * w); break;
                case Anim.Hover: o.Dy[j] += S(t + ph + 1.6f) > .5f ? 1 : 0; break;
                case Anim.Swing: r = Matrix4x4.CreateRotationX(S(t + ph) * (walk ? .2f : .1f) * w) * Matrix4x4.CreateRotationZ(S(t + ph) * .05f * w); break;
                case Anim.Turn: r = Matrix4x4.CreateRotationY(a.Amp); break;
            }
            int par = Math.Max(0, a.Parent); o.M[j] = j == 0 ? Matrix4x4.Identity : About(g.Pivot[j], r) * o.M[par];
            if (!foot && anim is not ("faint" or "hurt" or "attack")) o.Dy[j] += g.InHead[j] ? head : body; else if (foot && a.Parent > 0 && g.Foot[a.Parent]) o.Dy[j] = o.Dy[a.Parent];
        }
        return o;
    }
}
