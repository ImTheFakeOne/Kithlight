using System.Numerics; using Kithlight.Render; using TerraFX.Interop.DirectX; using static TerraFX.Interop.DirectX.DXGI_FORMAT;
/// <summary>Whether Arrival tells the truth: first with made-up numbers, thousands of looks of every kind, then with real pictures.</summary>
static unsafe class Arriving
{
    static float Pq(float v) { float y = MathF.Pow(MathF.Max(0, MathF.Pow(MathF.Max(v, 0), 2.2f) * 203 / 10000), .1593017578125f); return MathF.Pow((.8359375f + 18.8515625f * y) / (1 + 18.6875f * y), 78.84375f); }
    static readonly (string Name, Func<float, float> F)[] codes = [("as it is", v => v), ("8 bits, dimmed", v => MathF.Round(v * 140) / 255), ("HDR10", v => MathF.Round(Pq(v) * 1023) / 1023), ("linear, three times as bright", v => MathF.Pow(v, 2.2f) * 3)];
    public static void Numbers(Action<bool, string> ok)
    {
        var rnd = new Random(7); const int N = Arrival.Points, K = Arrival.OnKith, T = 4000; var a = new float[N]; var b = new float[N]; var e = new float[N]; var m = new bool[N]; float R() => rnd.NextSingle();
        // ground: how light it is under the kith and how uneven. coat: the same for the kith. hit: how many of the points on kith really are on one.
        (int A, int L, int D) Many(Func<float, float> code, Func<int, float, float, float> shown)
        {
            int A = 0, L = 0, D = 0; for (int t = 0; t < T; t++)
            {
                float g = .1f + .5f * R(), gu = .05f + .25f * R(), coat = .15f + .6f * R(), cu = .05f + .3f * R(), hit = .4f + .6f * R(); int one = rnd.Next(); for (int i = 0; i < N; i++) { bool on = i < K; a[i] = on ? Math.Clamp(g + gu * (R() - .5f) * 2, 0, 1) : R(); m[i] = on && R() < hit; b[i] = m[i] ? Math.Clamp(coat + cu * (R() - .5f) * 2, 0, 1) : a[i]; m[i] = MathF.Abs(a[i] - b[i]) > .006f; e[i] = code(Math.Clamp(shown(i, a[i], b[i]), 0, 1)); }
                switch (Arrival.Judge(a, b, e, m)) { case Arrival.Answer.Arrives: A++; break; case Arrival.Answer.Lost: L++; break; case Arrival.Answer.Dark: D++; break; }
            } return (A * 100 / T, L, D);
        }
        foreach (var (name, f) in codes)
        {
            var r = Many(f, (_, _, now) => now); ok(r.A > 50 && r.L == 0, $"arriving, {name}: {r.A}% of {T} looks say so, {r.L} say lost"); r = Many(f, (_, was, _) => was); ok(r.L > T / 4 && r.A == 0, $"lost, {name}: {r.L * 100 / T}% of looks say so, {r.A}% say arriving");
            r = Many(f, (i, _, now) => i % 5 < 2 ? .1f + .02f * (i % 3) : now); ok(r.L == 0, $"arriving, {name}, two in five points under windows: {r.A}% say arriving, {r.L} looks say lost");
            r = Many(f, (i, _, now) => i % 5 < 1 ? .1f + .02f * (i % 3) : now); ok(r.A > 20 && r.L == 0, $"arriving, {name}, one in five points under windows: {r.A}% say arriving, {r.L} looks say lost"); r = Many(f, (i, was, _) => i % 5 < 1 ? .1f + .02f * (i % 3) : was); ok(r.A == 0, $"lost, {name}, one in five points under windows: {r.L * 100 / T}% say lost, {r.A}% say arriving");
            // What must never be called lost: kith wholly under a window, dark, light or full of writing, while the rest of the picture is in plain sight.
            foreach (var (what, cover) in new (string, Func<int, float>)[] { ("a dark window", _ => .08f), ("a light window", _ => .8f), ("a window full of writing", _ => R() < .3f ? .9f : .1f) }) { r = Many(f, (i, _, now) => i < K ? cover(i) : now); ok(r.L <= T / 200, $"kith under {what}, {name}: {r.L} of {T} looks say lost"); }
            r = Many(f, (i, _, now) => i < K ? now * .35f + .05f : now); ok(r.L == 0, $"kith behind a see-through window, {name}: {r.A}% say arriving, {r.L} looks say lost"); r = Many(f, (_, _, _) => R()); ok(r.L == 0 && r.A == 0, $"another picture altogether, {name}: {r.A}% and {r.L} looks");
        }
        ok(Many(v => v, (_, _, now) => now).D == 0, "a look with changed pixels is never an empty one");
    }

    /// <summary>With a real device: before, after and a finished picture made from either.</summary>
    public static void Device(Rig rig, WorldRenderer r, Action<bool, string> ok, int W, int H, Vector3[] px, ID3D11Texture2D* z, ID3D11Texture2D* zHidden, Vector2 size, Matrix4x4 vp, Vector3 eye, WorldFrame f, Func<Vector2, float> truth)
    {
        r.Ready(f); long now = 0; foreach (var (name, fin, code) in new[] { ("8 bits", DXGI_FORMAT_R8G8B8A8_UNORM, codes[1].F), ("HDR10", DXGI_FORMAT_R10G10B10A2_UNORM, codes[2].F), ("16 bit float", DXGI_FORMAT_R16G16B16A16_FLOAT, codes[3].F) })
        {
            // What the finished picture looks like, for each case. A window over all kith is a panel over the whole middle.
            Vector3[] With(ID3D11Texture2D* zz) { var t = rig.Picture(W, H, px); rig.Draw(r, t, zz, size, true, vp, eye, f); var o = rig.Read(t).Select(v => new Vector3(v.X, v.Y, v.Z)).ToArray(); t->Release(); return o; } var drawn = With(z);
            ID3D11Texture2D* Done(Func<int, Vector3> at) { var o = new Vector3[W * H]; for (int i = 0; i < o.Length; i++) { var v = at(i); o[i] = Vector3.Clamp(new(code(v.X), code(v.Y), code(v.Z)), Vector3.Zero, Vector3.One); } return rig.Picture(W, H, o, fin); }
            var arrive = Done(i => drawn[i]); var lost = Done(i => px[i]); var covered = Done(i => i / W is var y && y > H / 4 && y < H * 9 / 10 ? new(.08f, .09f, .12f) : drawn[i]);
            (Verdict V, int Frames, string Told) Play(ID3D11Texture2D* end, bool draw, bool hidden, int frames, float walk, bool astray = false)
            {
                using var a = new Arrival { Clock = () => now }; r.Watch = a; var other = rig.Picture(W, H, px, DXGI_FORMAT_B8G8R8A8_UNORM); var ov = Gpu.TargetView(rig.D, other, DXGI_FORMAT_B8G8R8A8_UNORM); int n = 0; for (; n < frames && a.Now == Verdict.Unsure; n++) { now += 16; if (n % 15 == 14) rig.Finish(); /* A quarter of a second has gone by, so the card is done. This loop runs far faster than any game. */ var pic = n % 15 == 0 || end == null ? rig.Picture(W, H, px, DXGI_FORMAT_B8G8R8A8_UNORM) : null; if (pic == null) { a.Final(rig.C, end); continue; } var v = Gpu.TargetView(rig.D, pic, DXGI_FORMAT_B8G8R8A8_UNORM); var at = eye + new Vector3(n / 125 % 2 * walk * 30, 0, 0) /* to and fro, three yalms every two seconds */; a.Before(rig.C, v, f, vp, at); if (draw) r.Draw(rig.C, astray ? ov : v, hidden ? zHidden : z, size, true, vp, eye, f); a.After(rig.C, v); a.Final(rig.C, end != null ? end : pic); v->Release(); pic->Release(); } r.Watch = null; ov->Release(); other->Release(); return (a.Now, n, a.Tell() + a.Problem);
            }
            var got = Play(arrive, true, false, 3000, 0); ok(got.V == Verdict.Arrives && got.Frames < 200, $"{name}: seen to arrive after {got.Frames} frames ({got.Told})"); got = Play(lost, true, false, 3000, 0); ok(got.V == Verdict.Lost && got.Frames < 1200, $"{name}: seen to be lost after {got.Frames} frames ({got.Told})");
            got = Play(covered, true, false, 4000, .1f); ok(got.V == Verdict.Unsure, $"{name}: under a window it can't say ({got.Told})"); got = Play(lost, true, true, 1500, 0); ok(got.V == Verdict.Unsure, $"{name}: kith behind something, looked at from one place, is no proof ({got.Told})"); got = Play(lost, false, false, 6000, .1f); ok(got.V == Verdict.NothingDrawn, $"{name}: nothing drawn while walking about, noticed after {got.Frames} frames, that is {got.Frames * .016f:F0} s ({got.Told})");
            got = Play(lost, true, false, 3000, 0, true); ok(got.V == Verdict.NothingDrawn && got.Frames < 600, $"{name}: drawn somewhere else, while the depth says they are in plain view, noticed after {got.Frames} frames ({got.Told})");
            arrive->Release(); lost->Release(); covered->Release();
        }
        foreach (bool hidden in new[] { false, true })
        {   // The soundings against the truth.
            long t = 0; using var a = new Arrival { Clock = () => t += 400 }; r.Watch = a; var pic = rig.Picture(W, H, px); for (int i = 0; i < 6; i++) { rig.Draw(r, pic, hidden ? zHidden : z, size, true, vp, eye, f); rig.Finish(); } r.Watch = null; pic->Release(); var h = a.Heard; int far = h.Count(x => MathF.Abs(MathF.Min(truth(new(x.Spot.X, x.Spot.Y)), 9999) - MathF.Min(x.Heard.Y, 9999)) > .02f * x.Heard.Y + .02f), wrong = h.Count(x => x.Heard.Y > x.Spot.Z * 1.05f + .1f ? x.Heard.Z < .5f : x.Heard.Y < x.Spot.Z * .9f - .1f && x.Heard.Z > .5f);
            if (hidden) ok(h.Length >= 8 && h.All(x => x.Heard.Z == 0), $"soundings behind something: {h.Length}, none in plain view ({a.Tell()})"); else ok(h.Length >= 8 && far <= h.Length / 8 && wrong <= h.Length / 8, $"soundings in the open: {h.Length}, {far} with another distance than the scene has there, {wrong} seen or hidden against what the distances say ({a.Tell()})");
        }
        {   // It changes nothing, holds nothing, and a format it can't read is told apart from having nothing to look at.
            var pic = rig.Picture(W, H, px); var odd = Gpu.Texture(rig.D, 64, 64, DXGI_FORMAT_BC1_UNORM, 8); var v = Gpu.TargetView(rig.D, pic, DXGI_FORMAT_R8G8B8A8_UNORM); rig.C->ClearState(); uint refs = Rig.Refs(pic); var a = new Arrival { Clock = () => now += 300 }; var s0 = rig.State(); a.Before(rig.C, v, f, vp, eye); a.After(rig.C, v); a.Final(rig.C, pic); var s1 = rig.State(); rig.Finish(); a.Reset(); bool same = s0.Count == s1.Count && s0.All(x => s1.GetValueOrDefault(x.Key) == x.Value); ok(same && Rig.Refs(pic) == refs, $"Arrival leaves the context as it was, and holds no picture ({refs}>{Rig.Refs(pic)})");
            a.Before(rig.C, v, new WorldFrame(), vp, eye); a.After(rig.C, v); a.Final(rig.C, pic); ok(a.Now == Verdict.Unsure && a.Problem is null, "no kith, no answer and no problem"); a.Before(rig.C, v, f, vp, eye); a.Before(rig.C, v, f, vp, eye); a.After(rig.C, v); a.Final(rig.C, odd); ok(a.Now == Verdict.Unsure && a.Problem is not null, "a picture it can't read: " + a.Problem); a.Dispose(); v->Release(); pic->Release(); odd->Release();
            using var g = new Arrival { Clock = () => 0 }; long was = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 100; i++) g.Before(rig.C, null, f, vp, eye); ok(GC.GetAllocatedBytesForCurrentThread() == was, "and it makes no garbage while it waits");
        }
    }
}
