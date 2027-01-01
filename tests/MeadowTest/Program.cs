using System.Diagnostics; using System.Numerics; using Kithlight.Core; using Kithlight.Render;
/// <summary>The meadow without a graphics card: checks by numbers, and pictures to look at. dotnet run -c Release [-- look [name] [w=1720] [out=folder]]</summary>
static partial class Program
{
    static int good, bad; static void Ok(bool ok, string what) { if (ok) good++; else bad++; Console.WriteLine($"{(ok ? "  ok  " : " FAIL ")} {what}"); }
    /// <summary>A camera like the game's.</summary>
    public readonly struct View
    {
        public readonly Matrix4x4 VP; public readonly Vector3 Eye, F, R, U; public readonly float Tx, Ty;
        public View(Vector3 eye, Vector3 at, int w, int h, float fov = .78f) { Eye = eye; F = Vector3.Normalize(at - eye); R = Vector3.Normalize(Vector3.Cross(F, Vector3.UnitY)); U = Vector3.Cross(R, F); Ty = MathF.Tan(fov / 2); Tx = Ty * w / h; const float n = .1f, f = 10000, a = -n / (f - n), b = n * f / (f - n); VP = Matrix4x4.CreateLookAt(eye, at, Vector3.UnitY) * new Matrix4x4(1 / Tx, 0, 0, 0, 0, 1 / Ty, 0, 0, 0, 0, -a, -1, 0, 0, b, 0); }
        public Vector3 Ray(float x, float y) => F + R * ((x * 2 - 1) * Tx) + U * ((1 - y * 2) * Ty);
    }
    /// <summary>What the game would have drawn.</summary>
    public static (Vector3[] Px, float[] Z) Trace(Land land, View v, int w, int h) { var px = new Vector3[w * h]; var z = new float[w * h]; Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { var d = v.Ray((x + .5f) / w, (y + .5f) / h); var t = land.Trace(v.Eye, d, land.Most); z[y * w + x] = t.T; px[y * w + x] = land.Shade(v.Eye, d, t); } }); return (px, z); }
    /// <summary>The scene takes longer than the meadow, so it is kept from one look to the next. Empty the folder after a change to Land.</summary>
    static (Vector3[], float[]) Old(string name, int w, Land land, View v, int h)
    {
        var f = Path.Combine(Path.GetTempPath(), "kith-meadow", $"{name}_{w}_{v.VP.M11 + v.VP.M31 + v.VP.M32 * 3 + v.VP.M41:F4}.raw"); if (File.Exists(f)) { var b = File.ReadAllBytes(f); var p0 = new Vector3[w * h]; var z0 = new float[w * h]; System.Runtime.InteropServices.MemoryMarshal.Cast<byte, Vector3>(b.AsSpan(0, w * h * 12)).CopyTo(p0); System.Runtime.InteropServices.MemoryMarshal.Cast<byte, float>(b.AsSpan(w * h * 12)).CopyTo(z0); return (p0, z0); }
        var (px, z) = Trace(land, v, w, h); Directory.CreateDirectory(Path.GetDirectoryName(f)!); using var o = File.Create(f); o.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(px.AsSpan())); o.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(z.AsSpan())); return (px, z);
    }
    static string dir = "../out"; static int how = 1;
    static void Save(string name, Vector3[] px, int w) { var r = new Raster(w, px.Length / w); px.CopyTo(r.Px, 0); r.Save(Path.Combine(dir, name + ".png")); }
    static Vector3 On(float x, float z, float up) => new(x, Land.Height(x, z) + up, z);
    static int Main(string[] a)
    {
        string Of(string k, string d) => a.FirstOrDefault(x => x.StartsWith(k + "="))?[(k.Length + 1)..] ?? d; dir = Of("out", "../out"); Directory.CreateDirectory(dir); if (a.Length > 0 && a[0] == "look") { how = int.Parse(Of("detail", "1")); Lavish.MeadowFar = int.Parse(Of("far", "1")); Looks(a.Length > 1 && !a[1].Contains('=') ? a[1] : "", int.Parse(Of("w", "1720"))); return 0; }
        if (a.Length > 1 && a[0] == "dump") { Real(a[1], int.Parse(Of("w", "1720")), Of("eye", ""), Of("name", "dump"), Of("wide", "") is { Length: > 0 } f ? f : null); return 0; }
        Program.only = Of("only", ""); walk = Of("walk", ""); if (a.Length == 0 || a[0] != "wilds") Checks(); if (only is "" or "wilds") Wilds(); Console.WriteLine($"{good} checks passed, {bad} failed"); return bad > 0 ? 1 : 0;
    }
    /// <summary>How much of the ground under full cover can't be seen any more, near, further and far.</summary>
    static string Covered(Land land, View v, int w, int h, float[] z, Vector3[] o, Vector3[] px)
    {
        var on = new int[3]; var all = new int[3]; for (int i = 0; i < z.Length; i += 7) { if (float.IsInfinity(z[i])) continue; var p = v.Eye + v.Ray((i % w + .5f) / w, (i / w + .5f) / h) * z[i]; if (MathF.Abs(p.Y - Land.Height(p.X, p.Z)) > .05f || land.CoverAt(p.X, p.Z) < .9f) continue; float d = Vector3.Distance(p, v.Eye); int k = d < 15 ? 0 : d < 50 ? 1 : 2; all[k]++; if (o[i] != px[i]) on[k]++; } return "covered " + string.Join("/", on.Select((n, k) => $"{100 * n / Math.Max(1, all[k])}%"));
    }

    /// <summary>A look at squares from a file: dump file [wide=file] [eye=x,z,height,towards in degrees,fall] [name=] [out=]</summary>
    static void Real(string file, int w, string eye, string name, string? wide)
    {
        int h = w * 1440 / 3440; var d = new Dump(file, wide); var land = new Land { Exposure = Vector3.One }; float X, Z, up = 3.2f, yaw = 0, fall = .22f; if (eye != "") { var q = eye.Split(',').Select(float.Parse).ToArray(); (X, Z, up, yaw, fall) = (q[0], q[1], q[2], q[3], q[4]); } else { var mid = d.Tiles.Values.OrderByDescending(t => t.Cover.Sum(c => (long)c)).First(); X = mid.X * 32 + 16; Z = mid.Z * 32 + 16; Console.WriteLine($"the greenest square is {mid.X}, {mid.Z}"); }
        var e = new Vector3(X, d.Height(X, Z) + up, Z); yaw *= MathF.PI / 180; var v = new View(e, e + new Vector3(MathF.Cos(yaw), -fall, MathF.Sin(yaw)), w, h); var (px, z) = d.Trace(land, e, v.Ray, w, h); var s = new Soft(); var o = s.Shoot(land, e, v.VP, w, h, px, z, from: d); Save(name, o, w); Save(name + "-bare", px, w); Console.WriteLine($"{s.Field.Total:N0} plants, {s.Field.Triangles:N0} triangles, ease {s.Field.Ease:F2}, {s.Field.CallCount} calls, {s.Reached:N0} got through");
    }
    static void Looks(string only, int w)
    {
        int h = w * 1440 / 3440; void One(string name, Land land, Vector3 eye, Vector3 at, float fov = .78f, int detail = -1, List<MeadowSpot>? spots = null, List<Vector4>? walkers = null)
        {
            if (detail < 0) detail = how; if (only != "" && !name.StartsWith(only)) return; var sw = Stopwatch.StartNew(); var v = new View(eye, at, w, h, fov); var (px, z) = Old(name, w, land, v, h); land.Home = Home; var moved = new View(Home + eye, Home + at, w, h, fov); var t1 = sw.ElapsedMilliseconds; var s = new Soft(); if (walkers == null && land.Person is { } p) walkers = [new(On(p.X, p.Y, 0), .45f)]; var o = s.Shoot(land, Home + eye, moved.VP, w, h, px, z, detail: detail, hub: name == "behind" ? Home + On(.9f, 1.4f, 0) : null, spots: spots?.Select(q => q with { At = Home + q.At, From = Home + q.From }).ToList(), walkers: walkers?.Select(q => q + new Vector4(Home, 0)).ToList()); Save("meadow-" + name, o, w); var gr = land.Grown(eye, v.Ray, w, h, z, i => o[i] != px[i], i => o[i]); Console.WriteLine($"{name}: {gr.All:P0} of the open ground overgrown, {gr.Worst:P0} in the barest of {gr.Patches} patches, its colour {gr.Mean.X:F3} {gr.Mean.Y:F3} {gr.Mean.Z:F3}"); if (only != "") Save("meadow-" + name + "-bare", px, w);
            Console.WriteLine($"{name}: scene {t1} ms, all {sw.ElapsedMilliseconds} ms; {s.Field.Shown} squares, {s.Field.Total:N0} plants, {s.Field.Triangles:N0} triangles in {s.Field.CallCount} calls, {s.Reached:N0} got through, ease {s.Field.Ease:F2}, {s.Took:F2} ms to choose, {Covered(land, v, w, h, z, o, px)}, kept {s.Field.Kept}+{s.Field.KeptClose}; by level {string.Join(" ", Enumerable.Range(0, 4).Select(l => { int n = 0; long t = 0; for (int i = 0; i < s.Field.CallCount; i++) { var c = s.Field.Calls[i]; if (c.Piece % 4 == l) { n += c.N; t += (long)c.N * s.Shapes.Pieces[c.Piece].Count / 3; } } return $"{n / 1000}k:{t / 1000}k"; }))}");
        }
        One("walk", new Land(), On(0, 8, 3.1f), On(1.2f, -6, .6f)); One("dusk", new Land(hour: 19), On(0, 8, 3.1f), On(1.2f, -6, .6f)); One("night", new Land(hour: 0), On(0, 8, 3.1f), On(1.2f, -6, .6f));
        One("vista", new Land(), On(-62, 26, 7f), On(20, -60, 0)); One("slope", new Land(), On(38, -62, 2.6f), On(70, -96, -1)); One("road", new Land(), On(-6, -7.5f, 1.9f), On(3, -17, .1f)); One("shade", new Land { Person = new(-7, -25) }, On(-5, -17, 2.7f), On(-10, -31, .6f)); One("pond", new Land(), On(24, -18, 3), On(35, -32, 0)); One("sun", new Land(hour: 19), On(3, 2, 1.7f), On(-14, -6, .9f));
        One("behind", new Land(), On(0, 8, 3.1f) + new Vector3(.4f, 0, 1.6f), On(.9f, 1.4f, 1.1f)); One("above", new Land(), On(2, 9, 15), On(2.5f, -3, 0)); One("down", new Land { Person = null }, On(6, 16, 24), On(6.01f, 15, 0)); foreach (var (name, hour) in new[] { ("horizon", 12f), ("horizon-dusk", 19), ("horizon-night", 0) }) One(name, new Land(hour: hour) { Haze = .62f, Most = 2200, Coarse = 16 }, On(-62, 26, 9f), On(120, -60, 2)); One("flight", new Land { Haze = .55f, Most = 2200, Coarse = 16 }, On(0, 30, 70), On(200, -160, 10)); One("faraway", new Land { Haze = .4f, Most = 2200, Coarse = 16 }, On(-62, 26, 9f), On(620, -360, 24), .12f);
        foreach (var k in new[] { MeadowKind.Lush, MeadowKind.Dry }) { var l = new Land(k, 0) { Person = new(.9f, 1.4f) }; foreach (var (x, z) in new[] { (-3.5f, .5f), (4f, -3f), (-1f, -9f) }) l.Lamps.Add((On(x, z, .8f), new Vector3(1.5f, 1.25f, .95f) * 1.2f)); One("lamp-" + k.ToString().ToLowerInvariant(), l, On(0, 9, 4.6f), On(.4f, -3, .2f)); }
        {
            var b = new Land { Person = new(.9f, 1.4f) }; var mid = On(-1.2f, -1, 0); List<Vector4> who = [new(On(.9f, 1.4f, 0), .45f), new(On(-3.4f, .8f, 0), .6f), new(On(-.6f, -4, 0), .6f), new(On(-3.9f, -3, 0), .7f)]; List<MeadowSpot> low = [new() { At = mid, R = 7, Height = .3f, Reach = 12.5f, From = mid }]; One("battle", b, On(1, 9, 4.2f), On(-1, -3, .2f), spots: low, walkers: who);
            var t = new Thicket("t", 1, -2, -3, 7, ThicketKind.LanternGrass, 7996); One("thicket", new Land(), On(0, 8, 3.1f), On(0, -6, .4f), spots: [new() { At = On(-2, -3, 0), R = 7, EdgeA = 7996 % 628 / 100f, EdgeB = 7996 / 628 % 628 / 100f, Wild = 1, Part = .14f, Height = 1, Reach = 10 }]);
            List<Vector4> trail = []; for (int i = 0; i < 9; i++) trail.Add(new(On(.9f + i * .05f, 1.4f - i * .45f, 0), .45f)); One("tread", new Land(), On(0, 5.6f, 2.4f), On(1, -1, .2f), walkers: trail);
        }
        One("close", new Land(), On(0, 5.4f, 1.25f), On(.8f, 1, .5f)); foreach (var k in Enum.GetValues<MeadowKind>()) if (k != MeadowKind.None) One("kind-" + k.ToString().ToLowerInvariant(), new Land(k), On(0, 7, 2.6f), On(1, -4, .5f));
    }
}
