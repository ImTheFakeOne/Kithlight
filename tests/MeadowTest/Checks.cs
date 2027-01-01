using System.Diagnostics; using System.Numerics; using Kithlight.Core; using Kithlight.Render;
static partial class Program
{
    static readonly Vector3 Home = new(1873.4f, 42.7f, -2961.8f);
    /// <summary>A plant's place in the world, read back the way the shader does.</summary>
    static Vector3 Where(MeadowTile t, in MeadowStand s) { float low = t.Low - .01f, span = MathF.Max(.01f, t.High - t.Low + .02f); return new(t.X * 32f + (s.X & 0xFFFF) / 2048f, low + (s.Y & 0xFFFF) / 65535f * span, t.Z * 32f + (s.X >> 16) / 2048f); }
    static List<(Vector3 At, MeadowStand S)> Grow(Land l, int x, int z, MeadowGarden g) { var o = new List<(Vector3, MeadowStand)>(); foreach (int set in new[] { MeadowGarden.OfBase, MeadowGarden.OfFine, MeadowGarden.OfThick }) { g.Take(l.Tile(x, z)!, set); g.Run(); if (g.Fault != null) throw new Exception(g.Fault); for (int i = 0; i < g.Count; i++) o.Add((Where(g.Tile!, g.Stands[i]), g.Stands[i])); } return o; }
    static void Checks()
    {
        var land = new Land(); var g = new MeadowGarden();
        {   // On the ground, and nowhere where nothing may grow
            int n = 0, off = 0, bare = 0, near = 0; float worst = 0; var all = new List<(Vector3 At, MeadowStand S)>(); for (int z = -3; z < 2; z++) for (int x = -3; x < 3; x++) { var t = land.Tile(x, z)!; foreach (var (at, s) in Grow(land, x, z, g)) { n++; all.Add((at, s)); float lx = at.X - x * 32, lz = at.Z - z * 32; int i = Math.Min(31, (int)lx), j = Math.Min(31, (int)lz), k = j * 33 + i; float u = lx - i, v = lz - j, h = float.Lerp(float.Lerp(t.Ground[k], t.Ground[k + 1], u), float.Lerp(t.Ground[k + 33], t.Ground[k + 34], u), v); worst = MathF.Max(worst, MathF.Abs(h - at.Y)); if (MathF.Abs(h - at.Y) > .01f) off++; if (t.Cover[(j + (v > .5f ? 1 : 0)) * 33 + i + (u > .5f ? 1 : 0)] == 0) bare++; } }
            Ok(n > 200_000 && off == 0, $"{n:N0} plants stand on the ground, the worst {worst * 1000:F1} mm off"); Ok(bare == 0, $"{bare} of them where Cover is 0");
            // No seam: as many in the strips along the borders of squares as in the strips through their middles
            int Strip(float from) => all.Count(p => { float a = ((p.At.X % 32) + 32) % 32; return a >= from && a < from + 1; }); int edge = Strip(0) + Strip(31), middle = Strip(15) + Strip(16); Ok(Math.Abs(edge - middle) < middle * .08f, $"along the seams stand {edge:N0} plants, along the middles {middle:N0}");
            var twice = all.GroupBy(p => ((int)MathF.Floor(p.At.X * 4), (int)MathF.Floor(p.At.Z * 4))).Max(q => q.Count()); Ok(twice <= 2, $"at most {twice} plants in a quarter of a yalm");
        }
        {   // Neighbours agree about the ground between them, and everybody gets the same meadow
            var flat = new Land(MeadowKind.Lush); var a = Grow(flat, 3, 1, g); var b = Grow(new Land(MeadowKind.Lush), 3, 1, new MeadowGarden()); Ok(a.Count > 5000 && a.Select(p => p.S).SequenceEqual(b.Select(p => p.S)), $"a square is the same whoever plants it ({a.Count:N0} plants)");
            var ranks = new float[16]; for (int z = 0; z < 128; z++) for (int x = 0; x < 128; x++) ranks[Math.Min(15, (int)(MeadowGarden.Rank(x - 40, z + 700) * 16))]++; Ok(ranks.Max() == ranks.Min(), $"ranks are spread evenly ({ranks.Min()} to {ranks.Max()} in each sixteenth)");
        }
        {   // Odd ground
            var odd = new Land { Change = t => { for (int i = 0; i < t.Ground.Length; i++) if (i % 33 > 16) t.Ground[i] = float.NaN; } }; var got = Grow(odd, -1, 0, g); Ok(got.Count > 1000 && got.All(p => p.At.X < -32 + 16.01f), $"where the ground is not a number nothing grows ({got.Count:N0} beside it)");
            g.Take(new MeadowTile { X = 0, Z = 0, Ground = new float[3], Cover = [], Tint = [], Kind = [] }, 0); g.Run(); Ok(g.Count == 0 && g.Fault == null, "a square that makes no sense stays bare"); var wild = new MeadowTile { X = 1, Z = 2, High = 1, Ground = new float[1089], Cover = Enumerable.Repeat((byte)255, 1089).ToArray(), Tint = new uint[1089], Kind = Enumerable.Repeat((MeadowKind)99, 1089).ToArray() }; g.Take(wild, 1); g.Run(); Ok(g.Count == 0 && g.Fault == null, "nor does an unknown kind trouble it");
        }
        const int W = 3440, H = 1440; Change(W, H); Budgets(W, H); Travel(W, H); Trodden(); Steady(); Roads();
    }
    static Lens Look(View v) => Lens.Of(v.VP, v.Eye, true);
    /// <summary>Somebody changes the detail while standing there: after a while every square is there and none is planted over and over.</summary>
    static void Change(int w, int h)
    {
        var land = new Land { Home = Home }; var s = new Soft(); var eye = Home + On(0, 8, 3.1f); var v = new View(eye, Home + On(1.2f, -6, .6f), w, h); var L = Look(v); float scale = L.Cy.Length() * h * .5f, time = 0; for (int x = -9; x < 10; x++) for (int z = -9; z < 10; z++) land.Tile((int)MathF.Floor(eye.X / 32) + x, (int)MathF.Floor(eye.Z / 32) + z); string said = ""; bool fine = true; foreach (var (detail, nap) in new[] { (1, 2), (0, 2), (1, 2), (2, 30), (1, 2), (2, 2), (1, 30) }) // long frames too: then every worker is always ready by the next one
        {
            int n = 0, put = 0, after = 0; MeadowField.Put to = (p, at) => { s.Put(p, at); put++; }; Vector2 lo = new(9), hi = new(-9); do { s.Field.Fill(land, L, eye, scale, time += .016f, detail, to, ref lo, ref hi); Thread.Sleep(nap); n++; } while (n < (nap > 9 ? 300 : 3000) && (s.Field.Waiting > 0 || n < 10)); int was = put; for (int i = 0; i < 60; i++) { s.Field.Fill(land, L, eye, scale, time += .016f, detail, to, ref lo, ref hi); Thread.Sleep(nap / 2); } after = put - was; fine &= s.Field.Waiting == 0 && after == 0; said += $" {detail}{(nap > 9 ? " in long frames" : "")}: {put} squares put on the card in {n} frames, {after} after that, {s.Field.KeptClose} fine;";
        }
        Ok(fine, $"changing the detail:{said}");
    }
    /// <summary>Never more than was promised, wherever one looks from.</summary>
    static void Budgets(int w, int h)
    {
        var land = new Land(); var s = new Soft(); for (int detail = 0; detail < 3; detail++)
        {
            float time = 0; string each = ""; long most = 0, sum = 0; int calls = 0, n = 0, plants = 0; float ease = 1; double took = 0; int cap = MeadowField.Details[detail].Most; foreach (var (ex, ez, up, fall, fov) in new[] { (0f, 8f, 3.1f, .2f, .78f), (-62, 26, 7, .25f, .78f), (-90, -128, 9, .2f, .78f), (70, -90, 3, .12f, .78f), (0, 8, 40, .9f, .78f), (20, 30, 1.2f, .02f, .78f), (0, 8, 3.1f, .2f, .35f) }) for (int yaw = 0; yaw < 360; yaw += 60)
                {
                    float a = yaw * MathF.PI / 180; var eye = On(ex, ez, up); var v = new View(eye, eye + new Vector3(MathF.Cos(a), -fall, MathF.Sin(a)), w, h, fov); var L = Look(v); float scale = L.Cy.Length() * h * .5f; if (yaw == 0) s.Field.Ready(land, eye, scale, detail, s.Put); Vector2 lo = new(9), hi = new(-9); for (int i = 0; i < 60; i++) { time += .2f; var sw = Stopwatch.StartNew(); s.Field.Fill(land, L, eye, scale, time, detail, s.Put, ref lo, ref hi); if (i > 40 && yaw > 0) { took += sw.Elapsed.TotalMilliseconds; n++; } most = Math.Max(most, s.Field.Triangles); } sum += s.Field.Triangles; calls = Math.Max(calls, s.Field.CallCount); plants = Math.Max(plants, s.Field.Total); if (yaw == 240) each += $" {s.Field.Triangles / 1000}k at {s.Field.Ease:F2}"; ease = MathF.Min(ease, s.Field.Ease);
                }
            Ok(most <= cap && calls <= 58, $"detail {detail}: at most {most:N0} triangles of {cap:N0} ({sum / 42:N0} on average), {plants:N0} plants, {calls} calls, coarsened to {ease:F2}; {took / n:F2} ms to work out;{each}");
        }
    }
    /// <summary>The tread map alone: nobody, somebody, a crowd.</summary>
    static void Trodden()
    {
        var t = new MeadowTread(); string said = ""; float time = 1; foreach (int n in new[] { 0, 1, 150 }) { var sw = new Stopwatch(); for (int i = 0; i < 600; i++) { var eye = new Vector3(i * .1f, 0, 0); for (int k = 0; k < n; k++) { var q = eye + new Vector3(MathF.Sin(k * 7.1f) * 25, 0, MathF.Cos(k * 3.7f) * 25); t.Step(q, .5f); t.Small(q, .5f); } if (i == 300) sw.Restart(); t.Turn(eye, time += .016f); if (i == 599) sw.Stop(); } said += $" {n} walkers {sw.Elapsed.TotalMilliseconds / 300:F3} ms"; }
        t.Step(new(60, 0, 0), .5f); var at = t.Turn(new(60, 0, 0), time += .016f); int c = (int)at.Y * MeadowShaders.PressSide + (int)at.X; bool down = (t.Map[c] >> 16 & 255) > 100; for (int i = 0; i < 440; i++) t.Turn(new(60 + i * .05f, 0, 0), time += .016f); Ok(down && t.Map.All(v => v == 0), $"where somebody stood the grass lies, and after seven seconds it all stands again;{said}");
    }
    /// <summary>Two thousand yalms at a run: nothing may pile up, and no frame may take long.</summary>
    static void Travel(int w, int h)
    {
        var land = new Land(); var s = new Soft(); int frames = 0, late = 0, bytes = 0, mostBytes = 0; double worst = 0, sum = 0; var times = new List<double>(); MeadowField.Put put = (p, at) => { s.Put(p, at); bytes += p.Length * 16; }; for (int z = -14; z < 15; z++) for (int x = -12; x < 70; x++) land.Tile(x, z); long m0 = 0; for (float x = 0; x < 2000; x += .15f * 1.4f * 2)
        {
            var eye = new Vector3(x, Land.Height(x, 8) + 3, 8); var v = new View(eye, eye + new Vector3(1, -.2f, -.5f), w, h); var L = Look(v); float scale = L.Cy.Length() * h * .5f; Vector2 lo = new(9), hi = new(-9); if (frames == 0) s.Field.Ready(land, eye, scale, 1, put); if (frames == 600) { m0 = GC.GetTotalMemory(true); } bytes = 0; var sw = Stopwatch.StartNew(); s.Field.Fill(land, L, eye, scale, frames / 60f, 1, put, ref lo, ref hi); double t = sw.Elapsed.TotalMilliseconds; if (frames > 200) { times.Add(t); } mostBytes = Math.Max(mostBytes, bytes); if (s.Field.Waiting > 0) late++; frames++; if (frames % 4 == 0) Thread.Sleep(1);
        }
        long m1 = GC.GetTotalMemory(true); times.Sort(); Ok(m1 - m0 < 6_000_000 && s.Field.KeptClose <= MeadowField.FineSlots, $"after 2000 yalms the memory is {(m1 - m0) / 1048576.0:+0.0;-0.0} MB away from where it was; {s.Field.Kept} squares kept, {s.Field.KeptClose} of them with fine plants; the plants' place on the card is {MeadowField.Plants * 16 / 1048576.0:F0} MB and never grows");
        Ok(times[times.Count / 2] < 1, $"working it out takes {times[times.Count / 2]:F2} ms in the middle, {times[(int)(times.Count * .99)]:F2} ms in the worst hundredth, at most {mostBytes / 1024} KB put on the card in a frame, {100 * late / frames}% of frames with a square still to come (two slow cores)");
        long was = GC.GetAllocatedBytesForCurrentThread(); { var eye = new Vector3(2000, Land.Height(2000, 8) + 3, 8); var v = new View(eye, eye + new Vector3(1, -.2f, -.5f), w, h); var L = Look(v); Vector2 lo = new(9), hi = new(-9); s.Field.Ready(land, eye, 1751, 1, put); for (int i = 0; i < 4; i++) s.Field.Fill(land, L, eye, 1751, 200 + i * .016f, 1, put, ref lo, ref hi); was = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 30; i++) s.Field.Fill(land, L, eye, 1751, 201 + i * .016f, 1, put, ref lo, ref hi); } Ok(GC.GetAllocatedBytesForCurrentThread() - was == 0, $"{GC.GetAllocatedBytesForCurrentThread() - was} bytes of garbage in 30 frames");
    }
    /// <summary>Nothing may be seen to change with distance: the eye walks on a little at a time while the wind stands still, and no step may change the picture much more than the steps around it do.</summary>
    static void Steady()
    {
        const int w = 860, h = 360; var land = new Land { Person = null }; var s = new Soft(); var steps = new List<double>(); Vector3[]? was = null; var grey = new Vector3[w * h]; Array.Fill(grey, new(.3f)); var far = new float[w * h]; Array.Fill(far, float.PositiveInfinity); int worst = 0; string said = ""; foreach (float fov in new[] { .5f, .12f })
        {
            steps.Clear(); was = null; for (int i = 0; i < 34; i++) { var eye = On(0, 20, 3.5f) + new Vector3(i * .03f, 0, -i * .06f); var v = new View(eye, eye + new Vector3(.1f, fov > .3f ? -.28f : -.07f, -1), w, h, fov); var px = s.Shoot(land, eye, v.VP, w, h, grey, far, learns: 0, hide: false); if (was != null) { double sum = 0; for (int k = 0; k < px.Length; k++) sum += Vector3.Distance(px[k], was[k]); steps.Add(sum / px.Length); } was = px; }
            var o = steps.Order().ToList(); double r = o[^1] / o[o.Count / 2]; if (r > 1.35) worst++; said += $" {(fov > .3f ? "near" : "far")}: {o[o.Count / 2]:F4}, worst x{r:F2};";
        }
        Ok(worst == 0, $"walking on, change from step to step:{said}");
    }
    /// <summary>A road stays a road, a wall a wall, and what is hidden stays hidden.</summary>
    static void Roads()
    {
        const int w = 1720, h = 720; var land = new Land(); var s = new Soft(); var eye = On(0, 8, 3.1f); var v = new View(eye, On(1.2f, -6, .6f), w, h); var (px, z) = Trace(land, v, w, h); var ours = new float[w * h]; var o = s.Shoot(land, eye, v.VP, w, h, px, z, ours: ours); int road = 0, on = 0, wall = 0, wallOn = 0, sky = 0, head = 0, headOn = 0; for (int i = 0; i < z.Length; i++)
        {
            if (float.IsInfinity(z[i])) { if (o[i] != px[i]) sky++; continue; } var p = v.Eye + v.Ray((i % w + .5f) / w, (i / w + .5f) / h) * z[i]; bool c = Vector3.Distance(o[i], px[i]) > .02f; if (MathF.Abs(p.Y - Land.Height(p.X, p.Z)) < .03f && MathF.Abs(p.Z - Land.Road(p.X)) < 1.2f && z[i] < 60) { road++; if (c) on++; } if (Land.walls.Any(b => p.X > b.A.X - .01f && p.X < b.B.X + .01f && p.Z > b.A.Z - .01f && p.Z < b.B.Z + .01f) && p.Y > Land.Height(p.X, p.Z) + 1.2f) { wall++; if (c) wallOn++; } if (land.Person is { } q && Vector2.Distance(new(p.X, p.Z), q) < .3f && p.Y > Land.Height(q.X, q.Y) + .9f) { head++; if (c) headOn++; }
        }
        Ok(road > 20000 && on < road * .2f, $"{100.0 * on / road:F1}% of the middle of a road is hidden by grass in front of it, seen from a walking camera"); { var e2 = On(0, -14, 30); var v2 = new View(e2, On(0, Land.Road(0), 0) + new Vector3(.01f, 0, .01f), 900, 380); var (p2, z2) = Trace(land, v2, 900, 380); var o2 = s.Shoot(land, e2, v2.VP, 900, 380, p2, z2); int r2 = 0, n2 = 0; for (int i = 0; i < z2.Length; i++) { if (float.IsInfinity(z2[i])) continue; var p = e2 + v2.Ray((i % 900 + .5f) / 900, (i / 900 + .5f) / 380) * z2[i]; if (MathF.Abs(p.Y - Land.Height(p.X, p.Z)) > .03f || MathF.Abs(p.Z - Land.Road(p.X)) > 1.5f) continue; r2++; if (Vector3.Distance(o2[i], p2[i]) > .02f) n2++; } Ok(r2 > 2000 && n2 < r2 * .01f, $"from above {100.0 * n2 / r2:F1}% of it"); } Ok(wall > 5000 && wallOn == 0 && head > 500 && headOn == 0, $"{wallOn} of {wall:N0} pixels of a wall and {headOn} of {head:N0} of somebody's upper half are touched");
        // Nothing hangs: every one of our pixels against the sky has the land's edge just below it
        int hang = 0; for (int x = 0; x < w; x++) { int top = -1, ground = -1; for (int y = 0; y < h; y++) { int i = y * w + x; if (top < 0 && float.IsInfinity(z[i]) && ours[i] > 0) top = y; if (ground < 0 && !float.IsInfinity(z[i])) ground = y; } if (top >= 0) { float far = 1 / ours[top * w + x], tall = 1.1f * s.Field.Fine * 0 + h * .5f / MathF.Tan(.39f) / far * 1.1f; if (ground < 0 || ground - top > tall + 2) hang++; } } Ok(hang == 0, $"{hang} columns in which something hangs in the air; {sky} pixels of sky behind blades");
    }
}
