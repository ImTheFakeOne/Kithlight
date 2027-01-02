using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core; using Kithlight.Render;
/// <summary>
/// Looks at every plant of every frame at the size of the real picture (3440x1440), without drawing: how high it is in pixels, and which of its reasons changed that since the frame before.
/// Distance is a fair reason, as long as it is slow. The others are what somebody sees as grass popping in.
/// </summary>
static class Census
{
    public static readonly string[] Causes = ["distance", "ease", "arriving", "near/far rim", "lanes, tread", "footing", "left out", "behind"]; const int N = 8; const int Cols = 16, Rows = 8;
    public sealed class Result
    {
        public string Film = ""; public int Fps; /// <summary>For each cause: the share of a patch's grass that came or went within a quarter of a second, in the worst patch, and in the middle of the patches' worst; and how many plants jumped by more than two pixels from one frame to the next, in the worst frame.</summary>
        public double[] Worst = new double[N], Typical = new double[N]; public int[] Jumps = new int[N]; /// <summary>Body: as Worst for distance, but of the surface the grass has: where there are fewer plants the rest are wider, so that the eye sees the same meadow.</summary>
        /// <summary>The same for brightness, in 255ths: what was learned of the light.</summary>
        public string Eases = ""; public double Body, LightWorst, LightTypical; public int LightJumps, LightBig; public double LightMost; public double EaseLow = 1, EaseStep; public double Took, TookWorst; public int Puts, PutsWorst, BytesWorst, Plants, Calls; public long Triangles; public List<(int Frame, double Ms, int Puts, int KB, int Plants)> Slow = [];
    }
    /// <summary>The most plants there may be, as MeadowField.Keep has it.</summary>
#if CROWDED
    const float Crowd = 3.6f;
#else
    const float Crowd = 2.7f;
#endif
    struct Was { public int Seen; public uint Planted; public float Px, E, Dist, Up, Most, Rim, Lane, Foot, Hid, Lum; }
    public static Result Run(Film film, int fps, Action<Rig>? how = null, float warm = .5f, int detail = 1, bool feet = true)
    {
        const int w = 430, h = 180; const float full = 1440 / 2 / .41081f; var land = new Land(); var rig = new Rig(); how?.Invoke(rig); var was = new Was[MeadowField.Plants]; float[] o = []; var r = new Result { Film = film.Name, Fps = fps }; int frames = (int)(film.Seconds * fps), span = Math.Max(1, fps / 4); float dt = 1f / fps; double worstEase = 1, lastEase = 1; View last = default; uint planted0 = 0;
        var patch = new double[frames + 1, Cols * Rows, N]; var total = new double[frames + 1, Cols * Rows]; var lum = new double[frames + 1, Cols * Rows]; var body = new double[frames + 1, Cols * Rows]; var bodyAll = new double[frames + 1, Cols * Rows];
        for (int i = -(int)(warm * 30); i <= frames; i++)
        {
            float t = Math.Max(0, i) * dt, time = i <= 0 ? 9 + i / 30f : 9 + t; var s = film.At(t); land.Person = s.Who; var v = film.Cam(t, w, h); var wide = film.Cam(t, 3440, 1440); var (px, z) = Scenes.Of(land, v); Vector4[] who = [new(s.Who.X, Land.Height(s.Who.X, s.Who.Y), s.Who.Y, .45f)]; rig.Hub = new(s.Who.X, Land.Height(s.Who.X, s.Who.Y), s.Who.Y); bool given = rig.AtOnce; var learns = rig.Learns; if (i == -(int)(warm * 30)) { rig.AtOnce = true; rig.Learns = 9; } /* somebody has stood here and looked for a while */ rig.Step(land, v, px, z, full, time, i <= 0 ? 1 / 30f : dt, feet ? who : null, Kith, wide, detail); rig.AtOnce = given; rig.Learns = learns; if (i < 0) continue; rig.Probe(px, ref o); double ease = rig.Field.Ease; r.Eases += $" {ease:F2}@{rig.Field.Triangles / 1000}k"; if (i > 0) r.EaseStep = Math.Max(r.EaseStep, Math.Abs(ease - lastEase)); lastEase = ease; worstEase = Math.Min(worstEase, ease);
            if (i > 0) { r.Took += rig.Took / frames; r.TookWorst = Math.Max(r.TookWorst, rig.Took); r.Puts += rig.Puts; r.PutsWorst = Math.Max(r.PutsWorst, rig.Puts); r.BytesWorst = Math.Max(r.BytesWorst, rig.Bytes); r.Slow.Add((i, rig.Took, rig.Puts, rig.Bytes / 1024, rig.Field.Total)); } r.Plants = Math.Max(r.Plants, rig.Field.Total); r.Triangles = Math.Max(r.Triangles, rig.Field.Triangles); r.Calls = Math.Max(r.Calls, rig.Field.CallCount);
            var reach = rig.Field.Reach; float fine = reach.Fine / (float)ease; var jumps = new int[N]; int lights = 0, big = 0; float Fade(float px0, float rank, float most) { float keep = MathF.Min(MathF.Min(Crowd, MathF.Pow(px0 / MeadowField.Dense, reach.Thins)), most); 
#if HUB
                float there = Math.Clamp((keep * MeadowField.Shrink - rank) / (keep * .66f), 0, 1); return there <= 0 ? 0 : float.Lerp(.4f, 1, there); /* MeadowShaders.Grows, and how high a plant is then */ }
            float Lean(float px0, float rank, float most) { float keep = MathF.Min(MathF.Min(Crowd, MathF.Pow(px0 / MeadowField.Dense, reach.Thins)), most); return Math.Clamp(Math.Clamp((keep * MeadowField.Shrink - rank) / (keep * .66f), 0, 1) * 1.6f, 0, 1); }
#else
                return Math.Clamp((keep * 1.10f - rank) / (keep * .36f), 0, 1); }
            float Lean(float px0, float rank, float most) => 1;
#endif
            
            int first = MeadowField.First(MeadowGarden.OfWide); for (int k = 0; k < rig.Field.Total; k++)
            {
                uint id = rig.Ids[k]; if (id >= first) continue; var q = o.AsSpan(k * Rig.Each, Rig.Each); ref var a = ref was[id]; if (a.Seen == i + 1) continue; /* in two levels at once */ float far = q[0], yalm = full / MathF.Max(far, .1f), rank = q[1], high = q[2] * yalm; if (MathF.Abs(q[10]) > 1 || MathF.Abs(q[11]) > 1) { a.Seen = 0; continue; }
                var b = new Was { Seen = i + 1, Planted = rig.Planted[id], Px = full / MathF.Max(q[16], .1f) * fine, E = (float)ease, Up = q[3], Most = q[4], Rim = Smooth(.6f, 1.9f, far) * (1 - Smooth(reach.Far * .74f, reach.Far, q[16])), Lane = q[5] * q[6], Foot = q[7], Hid = q[8], Lum = q[9] * 255 };
                b.Dist = Fade(b.Px * b.E, rank, 9); float H(float px0, float e, in Was u) => Fade(px0 * e, rank, u.Most) * u.Up * u.Rim * u.Lane * u.Foot * high; int at = Math.Min(Rows - 1, (int)((.5f - q[11] * .5f) * Rows)) * Cols + Math.Min(Cols - 1, (int)((q[10] * .5f + .5f) * Cols)); double h1 = H(b.Px, b.E, b); total[i, at] += h1; float Broad(float px0) => MathF.Pow(1 / MathF.Sqrt(Math.Clamp(MathF.Min(MathF.Pow(px0 / MeadowField.Dense, reach.Thins), Crowd) * .5f, .008f, 1)), 1.15f) * Lean(px0, rank, 9); bodyAll[i, at] += h1 * Broad(b.Px * b.E);
                if (i > 0)
                {
                    if (a.Planted != b.Planted || a.Seen == 0) { /* planted just now, where one was looking already */ if (b.Planted > planted0 && InSight(q)) Add(2, h1); }
                    else if (a.Seen != i) { if (InSight(q)) Add(6, h1); /* its root was in the picture, and nobody drew it */ }
                    else
                    {
                        double h0 = H(a.Px, a.E, a); Add(0, H(b.Px, a.E, a) - h0); body[i, at] += H(b.Px, b.E, a) * Broad(b.Px * b.E) - h0 * Broad(a.Px * a.E); Add(1, H(a.Px, b.E, a) - h0); var u = a; u.Up = b.Up; u.Most = b.Most; Add(2, H(a.Px, a.E, u) - h0); u = a; u.Rim = b.Rim; Add(3, H(a.Px, a.E, u) - h0); u = a; u.Lane = b.Lane; Add(4, H(a.Px, a.E, u) - h0); u = a; u.Foot = b.Foot; Add(5, H(a.Px, a.E, u) - h0); if (a.Hid != b.Hid) jumps[7]++;
                        if (h1 > 1 && a.Lum > 0 && b.Lum > 0 && a.Hid > 0 && b.Hid > 0) { double d = b.Lum - a.Lum; lum[i, at] += d * h1; if (Math.Abs(d) > 2) lights++; if (Math.Abs(d) > 8) big++; r.LightMost = Math.Max(r.LightMost, Math.Abs(d)); }
                    }
                    void Add(int c, double d) { patch[i, at, c] += d; if (Math.Abs(d) > 2) jumps[c]++; }
                }
                a = b;
            }
            if (i > 0) { for (int c = 0; c < N; c++) r.Jumps[c] = Math.Max(r.Jumps[c], jumps[c]); r.LightJumps = Math.Max(r.LightJumps, lights); r.LightBig = Math.Max(r.LightBig, big); }
            last = v; planted0 = rig.Planting; bool InSight(Span<float> q) { var e = last.Seen(v.Eye + new Vector3(q[13], q[14], q[15])); return e.Z > .2f && e.X > 2 && e.Y > 2 && e.X < last.W - 2 && e.Y < last.H - 2; } static float Smooth(float a, float b, float x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
        }
        // Somebody notices what comes or goes within about a quarter of a second.
        for (int c = 0; c <= N; c++) { var all = new List<double>(); for (int p = 0; p < Cols * Rows; p++) { double most = 0; for (int i = span; i <= frames; i++) { double sum = 0, has = 0; for (int j = i - span + 1; j <= i; j++) { sum += c == N ? lum[j, p] / Math.Max(1, total[j, p]) : patch[j, p, c]; has = Math.Max(has, total[j, p]); } if (has < 400) continue; most = Math.Max(most, Math.Abs(sum) / (c == N ? 1 : has)); } if (most > 0 || c < N) all.Add(most); } all.Sort(); if (all.Count == 0) continue; if (c == N) { r.LightWorst = all[^1]; r.LightTypical = all[all.Count / 2]; } else { r.Worst[c] = all[^1]; r.Typical[c] = all[all.Count / 2]; } }
        for (int p = 0; p < Cols * Rows; p++) for (int i = span; i <= frames; i++) { double sum = 0, has = 0; for (int j = i - span + 1; j <= i; j++) { sum += body[j, p]; has = Math.Max(has, bodyAll[j, p]); } if (has >= 400) r.Body = Math.Max(r.Body, Math.Abs(sum) / has); }
        r.EaseLow = worstEase; return r;
    }
    public static readonly Vector4[] Kith = [K(2.6f, -1.5f, .55f), K(-2.2f, -3, .8f), K(5, -7, .6f)]; static Vector4 K(float x, float z, float tall) => new(x, Land.Height(x, z), z, tall);
    public static void Table(IEnumerable<Result> all)
    {
        Console.WriteLine($"{"film",-9}{"fps",4} |{string.Join("", Causes.Take(7).Select(c => $"{c,13}"))} |           |{"light/255",11} | ease low, step  | ms mean worst | squares, KB/frame"); foreach (var r in all) Console.WriteLine($"{r.Film,-9}{r.Fps,4} |{string.Join("", Enumerable.Range(0, 7).Select(c => $"{r.Worst[c] * 100,5:F0}%{r.Jumps[c],6} "))} | body {r.Body * 100,3:F0}% |{r.LightWorst,5:F1}{r.LightJumps,6} {r.LightBig,4} {r.LightMost,3:F0} | {r.EaseLow:F2} {r.EaseStep:F3}      | {r.Took:F2} {r.TookWorst:F2}     | {r.Puts} {r.BytesWorst / 1024}   {r.Plants:N0} plants {r.Triangles / 1000}k tri {r.Calls} calls{(r.EaseStep > .01 ? "\n       how fine, and triangles, frame by frame:" + r.Eases : "")}");
    }
}
