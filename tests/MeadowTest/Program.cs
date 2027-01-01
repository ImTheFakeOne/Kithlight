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
    public static (Vector3[] Px, float[] Z) Trace(Land land, View v, int w, int h) { var px = new Vector3[w * h]; var z = new float[w * h]; Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { var d = v.Ray((x + .5f) / w, (y + .5f) / h); var t = land.Trace(v.Eye, d); z[y * w + x] = t.T; px[y * w + x] = land.Shade(v.Eye, d, t); } }); return (px, z); }
    static string dir = "../out";
    static void Save(string name, Vector3[] px, int w) { var r = new Raster(w, px.Length / w); px.CopyTo(r.Px, 0); r.Save(Path.Combine(dir, name + ".png")); }
    static Vector3 On(float x, float z, float up) => new(x, Land.Height(x, z) + up, z);
    static int Main(string[] a)
    {
        string Of(string k, string d) => a.FirstOrDefault(x => x.StartsWith(k + "="))?[(k.Length + 1)..] ?? d; dir = Of("out", "../out"); Directory.CreateDirectory(dir); if (a.Length > 0 && a[0] == "look") { Looks(a.Length > 1 && !a[1].Contains('=') ? a[1] : "", int.Parse(Of("w", "1720"))); return 0; }
        Checks(); Console.WriteLine($"{good} checks passed, {bad} failed"); return bad > 0 ? 1 : 0;
    }
    static void Checks() { }
    static void Looks(string only, int w)
    {
        int h = w * 1440 / 3440; void One(string name, Land land, Vector3 eye, Vector3 at, float fov = .78f, int detail = 1, List<MeadowSpot>? spots = null, List<Vector4>? walkers = null)
        {
            if (only != "" && !name.StartsWith(only)) return; var sw = Stopwatch.StartNew(); var v = new View(eye, at, w, h, fov); var (px, z) = Trace(land, v, w, h); var t1 = sw.ElapsedMilliseconds; var s = new Soft(); if (walkers == null && land.Person is { } p) walkers = [new(On(p.X, p.Y, 0), .45f)]; var o = s.Shoot(land, eye, v.VP, w, h, px, z, detail: detail, spots: spots, walkers: walkers); Save("meadow-" + name, o, w); if (only != "") Save("meadow-" + name + "-bare", px, w);
            Console.WriteLine($"{name}: scene {t1} ms, all {sw.ElapsedMilliseconds} ms; {s.Field.Shown} squares, {s.Field.Total:N0} plants, {s.Field.Triangles:N0} triangles in {s.Field.CallCount} calls, {s.Reached:N0} got through, ease {s.Field.Ease:F2}, kept {s.Field.Kept}+{s.Field.KeptClose}");
        }
        One("walk", new Land(), On(0, 8, 3.1f), On(1.2f, -6, .6f)); One("dusk", new Land(hour: 19), On(0, 8, 3.1f), On(1.2f, -6, .6f)); One("night", new Land(hour: 0), On(0, 8, 3.1f), On(1.2f, -6, .6f));
        One("vista", new Land(), On(-62, 26, 7f), On(20, -60, 0)); One("close", new Land(), On(0, 5.4f, 1.25f), On(.8f, 1, .5f)); foreach (var k in Enum.GetValues<MeadowKind>()) if (k != MeadowKind.None) One("kind-" + k.ToString().ToLowerInvariant(), new Land(k), On(0, 7, 2.6f), On(1, -4, .5f));
    }
}
