using System.Diagnostics; using System.Numerics; using Kithlight.Core; using Kithlight.Render;
/// <summary>Nothing in the meadow may be seen to change because somebody moves the camera. The same plant is compared from one frame to the next, as the card's own shader makes it: how high it is, how much surface it has, how bright it is, and whether it is there at all.</summary>
static partial class Program
{
    /// <summary>A walk of the camera: where the eye is and what it looks at, for a share of the way (0 to 1).</summary>
    readonly record struct Walk(string Name, int Frames, Func<float, (Vector3 Eye, Vector3 At)> Path, float High, float Area, float Light, Func<float, Vector3>? Hub = null);
    /// <summary>The land as the game would draw it. Kept in a folder, for it takes far longer than the meadow.</summary>
    static void Still()
    {
        const int w = 688, h = 288; const float dt = 1 / 60f; Vector3 Man(float x, float z) => On(x, z, 1.2f); (Vector3, Vector3) Round(float yaw, float far, float up, float x = 0, float z = -2) { var m = Man(x, z); var e = m + new Vector3(MathF.Sin(yaw) * far, up, MathF.Cos(yaw) * far); return (e, m); }
        Walk[] all = [
            new("turning on the spot", 60, t => { var e = On(0, 8, 3.1f); float a = -MathF.PI / 2 + t * 3.4f; return (e, e + new Vector3(MathF.Cos(a), -.22f, MathF.Sin(a))); }, .02f, .02f, .03f),
            new("swinging round somebody", 60, t => Round(t * 2.1f, 9, 2.6f), .05f, .08f, .03f),
            new("looking up and down", 40, t => { float a = .06f + .9f * t; return Round(.3f, 9 * MathF.Cos(a), 9 * MathF.Sin(a)); }, .05f, .08f, .03f),
            new("coming closer", 40, t => Round(.3f, 15 - 11 * t, 4.2f - 3 * t), .06f, .10f, .03f),
            new("walking", 40, t => Round(.2f, 9, 2.6f, 0, -2 - 4 * t), .05f, .08f, .03f),
            new("riding", 40, t => Round(.2f, 9, 2.6f, 0, -2 - 13 * t), .13f, .20f, .05f) ];
        foreach (var k in all)
        {
            if (walk != "" && !k.Name.Contains(walk)) continue; var land = new Land(hour: 19); var s = new Soft(); var was = new Soft.Sig[MeadowField.Plants]; var now = new Soft.Sig[MeadowField.Plants]; float time = 40; List<Vector4> small = [new(On(-1.5f, -1, .2f), .45f), new(On(1.8f, -4, .2f), .5f), new(On(3.4f, 1, .2f), .4f), new(On(-4, -6, .3f), .6f)], feet = [new(Man(0, -2) - new Vector3(0, 1.2f, 0), .45f)];
            long n = 0, high = 0, area = 0, light = 0, gone = 0, big = 0; double sumL = 0; float worst = 0; string where = ""; var hist = new int[4]; var rel = new List<float>(); for (int i = -14; i <= k.Frames; i++)
            {
                var (eye, at) = k.Path(Math.Max(0, i) / (float)k.Frames); var v = new View(eye, at, w, h); var (px, z) = Old("still-" + k.Name.Replace(" ", "") + Math.Max(0, i), w, land, v, h); s.Shoot(land, eye, v.VP, w, h, px, z, time: time += i < 0 ? .3f : dt, learns: 1, sigs: now, wind: 9, dt: i < 0 ? .3f : dt, walkers: feet, small: small, hub: k.Name.Contains("spot") ? null : at - new Vector3(0, 1.2f, 0), ready: i == -14);
                float scale = h * .5f / MathF.Tan(.39f); if (i > 0) for (int id = 0; id < MeadowField.Plants; id++)
                {   // Only what can be seen, and only what is larger than a pixel: three quarters of a plant's corners in the picture would do, a tenth is asked.
                    ref var a = ref was[id]; ref var b = ref now[id]; if (a.Level == 0 && a.Far == 0 && b.Far == 0) continue; bool ia = a.Far > 0 && MathF.Abs(a.X) < .96f && MathF.Abs(a.Y) < .94f && a.Seen > .1f, ib = b.Far > 0 && MathF.Abs(b.X) < .96f && MathF.Abs(b.Y) < .94f && b.Seen > .1f; if (!ia && !ib) continue; float far = ia ? a.Far : b.Far, pixels = scale * 5 / far; /* on his screen */ if (ia != ib) { ref var q = ref (ia ? ref a : ref b); if ((ia ? b.Far : a.Far) > 0) continue; /* only its root left the picture, or the rest is behind something */ if (q.High * pixels > 2 && q.Area * pixels * pixels > 10 && Inside(land, q, eye, v)) { gone++; if (loud && gone % 60 == 3) Console.WriteLine($"  {i}: {id} {(ia ? "gone" : "come")} at {q.Far:F0} ({q.X:F2},{q.Y:F2}) {q.High:F2} high seen {q.Seen:F2}: {Soft.Why(id)}"); if (gone < 4) where += $" {id} at {q.Far:F0} yalms ({q.X:F2},{q.Y:F2}), {q.High:F2} high, seen {q.Seen:F1};"; } continue; }
                    n++; float dh = MathF.Abs(a.High - b.High), da = MathF.Abs(a.Area - b.Area) / MathF.Max(.15f, MathF.Max(a.Area, b.Area)), dl = MathF.Abs(a.Light / MathF.Max(b.Light, 1e-9f) - 1); sumL += dl; if (dh > k.High * MathF.Max(a.High, b.High) && dh * pixels > .7f) { high++; if (loud && high % 400 == 7) Console.WriteLine($"  {i}: {id} at {a.Far:F1}>{b.Far:F1} ({a.X:F2},{a.Y:F2}) high {a.High:F3}>{b.High:F3} area {a.Area:F4}>{b.Area:F4} level {a.Level}>{b.Level} seen {a.Seen:F2}"); if (dh * pixels > 6) big++; if (dh * pixels > worst) { worst = dh * pixels; } } if (da > k.Area && MathF.Abs(a.Area - b.Area) * pixels * pixels > 12) area++; if (dl > k.Light) light++;
                }
                (was, now) = (now, was);
            }
            double per = 1e6 / Math.Max(1, n); Ok((k.Name == "riding" || high * per < (k.Name == "coming closer" ? 15000 : 4500) && area * per < (k.Name == "coming closer" ? 12000 : 2500) && light * per < 8000 && gone * per < (k.Name == "coming closer" ? 6000 : 2500)) && sumL / Math.Max(1, n) < .0015, $"{k.Name}: of a million looks at a plant {high * per:F0} find it higher or lower at a stroke ({big * per:F0} by more than six pixels, {worst:F0} at most), {area * per:F0} broader or narrower, {light * per:F0} brighter or darker ({100 * sumL / Math.Max(1, n):F3}% on average), {gone * per:F1} there or gone ({n:N0} looks){where}");
        }
        static bool Inside(Land l, in Soft.Sig q, Vector3 eye, View v) => MathF.Abs(q.X) < .9f && MathF.Abs(q.Y) < .9f;
    }
    /// <summary>Blades narrower than a pixel crawl as the camera moves. The picture is moved by half a pixel: a smooth one then lies half way between itself and itself a pixel on, and what is off that is flicker. At his screen's size, seen through a part of it.</summary>
    static void Crawls()
    {
        const int w = 860, h = 360; var land = new Land { Person = null }; string said = ""; bool fine = true; foreach (var (name, fall, most) in new[] { ("ten yalms off", .32f, 9f), ("twenty-five", .125f, 9f), ("sixty", .05f, 8f), ("a hundred and fifty", .02f, 7f) })
        {
            var eye = On(0, 20, 3.2f); var s = new Soft(); Vector3[] One(float px) { float a = px * .78f / 4 / h; var v = new View(eye, eye + new Vector3(.1f + a, -fall, -1), w, h, .78f / 4); var (q, z) = Old("crawl" + name.Replace(" ", "") + px, w, land, v, h); return s.Shoot(land, eye, v.VP, w, h, q, z, learns: px == 0 ? 8 : 1, hub: eye + new Vector3(0, -2.6f, -9)); } var p0 = One(0); var p1 = One(.5f); var p2 = One(1); double sum = 0, contrast = 0; int n = 0; static float G(Vector3 c) => (c.X * .3f + c.Y * .59f + c.Z * .11f) * 255;
            for (int y = 60; y < h - 60; y++) for (int x = 60; x < w - 60; x++) { int i = y * w + x; float d = G(p1[i]) - (G(p0[i]) + G(p2[i])) / 2; sum += d * d; float e = G(p0[i]) - G(p0[i + 3]); contrast += e * e; n++; } double c = Math.Sqrt(sum / n); fine &= c < most; said += $" {name} {c:F2} (contrast {Math.Sqrt(contrast / n):F1});";
        }
        Ok(fine, $"half a pixel on, flicker in steps of 255:{said}");
    }
    static string walk = ""; static bool loud => walk != "";
    /// <summary>One number thins all grass when there is more than the card should have to draw. It may hang on where one stands, never on where one looks.</summary>
    static void Eases(int w, int h)
    {
        foreach (int detail in new[] { 1, 0, 2 }) { var land = new Land(); var s = new Soft(); float lo = 9, hi = 0, step = 0, was = 0, time = 20; long most = 0; var eye = On(0, 8, 3.1f); int n = 0; double took = 0; for (int i = 0; i < 1500; i++)
            {
                float a = i < 300 ? 0 : i < 900 ? (i - 300) * .0105f * 2 : (i - 900) * .21f, fall = i < 900 ? .2f : .2f + .15f * MathF.Sin(i * .1f); var v = new View(eye, eye + new Vector3(MathF.Cos(a), -fall, MathF.Sin(a)), w, h, .55f); var L = Look(v); float scale = L.Cy.Length() * h * .5f; if (i == 0) s.Field.Ready(land, eye, scale, detail, s.Put); Vector2 p = new(9), q = new(-9); var sw = Stopwatch.StartNew(); s.Field.Fill(land, L, eye, scale, time += 1 / 60f, detail, s.Put, ref p, ref q); took += sw.Elapsed.TotalMilliseconds; n++; float e = s.Field.Ease; if (i > 300) { lo = MathF.Min(lo, e); hi = MathF.Max(hi, e); step = MathF.Max(step, MathF.Abs(e - was)); most = Math.Max(most, s.Field.Triangles); } was = e;
            }
            Ok(hi - lo < .004f && step < .001f && most <= MeadowField.Details[detail].Most, $"detail {detail}, turning round and round: how fine it is stays between {lo:F3} and {hi:F3}, at most {step:F4} from one frame to the next; at most {most:N0} triangles; {took / n:F2} ms; weighed as {s.Field.Weighed:N0}"); }
    }
}
static partial class Program
{
    /// <summary>From close behind somebody to far behind them within a second, and back: there is more to draw then, but how fine it is may only follow slowly.</summary>
    static void Zooms(int w, int h)
    {
        foreach (int detail in new[] { 1, 2, 0 })
        {
            var land = new Land(); var s = new Soft(); var man = On(0, -2, 1.2f); s.Field.Hub = man - new Vector3(0, 1.2f, 0); float time = 20, step = 0, was = 0, lo = 9, hi = 0; long most = 0; string each = ""; for (int i = 0; i < 900; i++)
            {
                float far = i < 200 ? 3 : i < 260 ? 3 + 15 * (i - 200) / 60f : i < 600 ? 18 : i < 660 ? 18 - 15 * (i - 600) / 60f : 3; var eye = man + Vector3.Normalize(new Vector3(.3f, .32f, 1)) * far; eye.Y = MathF.Max(eye.Y, Land.Height(eye.X, eye.Z) + .5f); var v = new View(eye, man, w, h); var L = Look(v); float scale = L.Cy.Length() * h * .5f; if (i == 0) s.Field.Ready(land, eye, scale, detail, s.Put); Vector2 p = new(9), q = new(-9); s.Field.Fill(land, L, eye, scale, time += 1 / 60f, detail, s.Put, ref p, ref q); float e = s.Field.Ease; if (i > 0) step = MathF.Max(step, MathF.Abs(e - was)); was = e; lo = MathF.Min(lo, e); hi = MathF.Max(hi, e); most = Math.Max(most, s.Field.Triangles); if (i is 199 or 300 or 599 or 899) each += $" {s.Field.Triangles / 1000}k at {e:F2}";
            }
            Ok(step <= .0021f && (detail != 1 || lo > .9f) && most < new[] { 450_000, 5_000_000, 8_500_000 }[detail], $"detail {detail}, zooming out and in: fineness {lo:F2} to {hi:F2}, at most {step:F4} a frame, at most {most:N0} triangles:{each}");
        }
    }
}
