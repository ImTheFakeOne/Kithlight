using System.Diagnostics; using System.Numerics; using System.Runtime.InteropServices; using System.Security.Cryptography; using System.Text; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Render; using Kithlight.Sculpting;
/// <summary>Pictures of sculpted kith without a graphics card: the real shader, compiled as C++ by clang, behind a small rasteriser. Start it with: dotnet run -c Release -- look 2</summary>
static unsafe class Look
{
    [StructLayout(LayoutKind.Sequential)] struct Scene { public Matrix4x4 VP; public Vector3 Eye, Sun, SunC, Amb; public float Pixels, Time, InvH, Ground; public Vector3 Back0, Back1; public float Dusk; public int W, H, Shells; }
    public readonly record struct Light(Vector3 Sun, Vector3 SunC, Vector3 Amb, Vector3 Top, Vector3 Low);
    public static readonly Light Day = new(Vector3.Normalize(new(.55f, 1, .62f)), new(1, .95f, .86f), new(.60f, .62f, .70f), new(.56f, .66f, .74f), new(.40f, .46f, .36f)), Evening = new(Vector3.Normalize(new(.9f, .42f, .3f)), new(1, .72f, .48f), new(.50f, .47f, .58f), new(.62f, .50f, .50f), new(.30f, .30f, .26f)), Night = new(Vector3.Normalize(new(-.5f, 1, .4f)), new(.46f, .52f, .74f) /*as Stage tells it at night*/, new(.40f, .43f, .58f), new(.10f, .13f, .22f), new(.10f, .13f, .14f));
    static delegate* unmanaged<SkinVertex*, int, int*, int, float*, Scene*, byte**, float*, void> draw; static byte*[] grain = [];
    static void Ready()
    {
        if (draw != null) return; string here = Folder(), cpp = File.ReadAllText(Path.Combine(here, "soft.cpp")), all = SkinShaders.Surface + cpp, tmp = Path.Combine(Path.GetTempPath(), "kith-soft"); Directory.CreateDirectory(tmp); var so = Path.Combine(tmp, Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(all)))[..12] + ".so");
        if (!File.Exists(so)) { var h = Path.Combine(tmp, $"surface{Environment.ProcessId}.h"); File.WriteAllText(h, SkinShaders.Surface); var p = Process.Start(new ProcessStartInfo("clang++", $"-std=c++20 -O3 -march=native -ffast-math -fsingle-precision-constant -shared -fPIC -pthread -w -DSURFACE=\\\"{h}\\\" -o {so}.{Environment.ProcessId} {Path.Combine(here, "soft.cpp")}"))!; p.WaitForExit(); if (p.ExitCode != 0) throw new InvalidOperationException("The shader does not compile as C++"); File.Move($"{so}.{Environment.ProcessId}", so, true); File.Delete(h); }
        draw = (delegate* unmanaged<SkinVertex*, int, int*, int, float*, Scene*, byte**, float*, void>)NativeLibrary.GetExport(NativeLibrary.Load(so), "draw"); var g = SkinGrain.Make(); grain = new byte*[g.Length]; for (int i = 0; i < g.Length; i++) { grain[i] = (byte*)NativeMemory.Alloc((nuint)g[i].Length); g[i].CopyTo(new Span<byte>(grain[i], g[i].Length)); }
    }
    static string Folder([System.Runtime.CompilerServices.CallerFilePath] string f = "") => Path.GetDirectoryName(f)!;
    /// <summary>One picture. yaw in degrees: 0 from the front, 90 its left side... like the concept sheets.</summary>
    public static Vector3[] Shoot(RawLevel l, KithMesh m, in KithPose pose, float yaw, Light light, int w, int h, Vector3 eye, Vector3 at, float fov, int ss = 2, int shells = 14, bool floor = true, Matrix4x4[]? posed = null)
    {
        Ready(); int W = w * ss, H = h * ss; var parts = posed ?? new Matrix4x4[m.Parts.Length]; if (posed is null) KithRenderer.Pose(m, pose, Matrix4x4.CreateRotationY(yaw * MathF.PI / 180), parts); var s = new Scene { VP = Matrix4x4.CreateLookAt(default, at - eye, Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(fov, w / (float)h, .05f, 200), Eye = eye, Sun = light.Sun, SunC = light.SunC, Amb = light.Amb, Pixels = H / (2 * MathF.Tan(fov / 2)), Time = pose.Time, InvH = 1 / m.Height, Ground = floor ? 0 : -1e6f, Back0 = light.Top, Back1 = light.Low, Dusk = 1, W = W, H = H, Shells = shells }; var px = new Vector3[W * H];
        var g = stackalloc byte*[grain.Length]; for (int i = 0; i < grain.Length; i++) g[i] = grain[i]; fixed (SkinVertex* v = l.V) fixed (int* ix = l.I) fixed (Matrix4x4* p = parts) fixed (Vector3* o = px) draw(v, l.V.Length, ix, l.I.Length, (float*)p, &s, g, (float*)o);
        var r = new Vector3[w * h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { var c = Vector3.Zero; for (int j = 0; j < ss; j++) for (int i = 0; i < ss; i++) c += px[(y * ss + j) * W + x * ss + i]; r[y * w + x] = c / (ss * ss); } return r;
    }
    static void Lay(Raster r, Vector3[] px, int w, int x0, int y0) { for (int i = 0; i < px.Length; i++) { int x = x0 + i % w, y = y0 + i / w; if (x < r.W && y < r.H) r.Px[y * r.W + x] = px[i]; } }
    /// <summary>everybody [level=0..2] [night|evening] [cell=240] [1 2 3...] [out=folder]: all kith as they ship, each once.</summary>
    public static void Everybody(string[] a)
    {
        string Of(string k, string d) => a.FirstOrDefault(x => x.StartsWith(k + "="))?[(k.Length + 1)..] ?? d; int level = int.Parse(Of("level", "0")), C = int.Parse(Of("cell", "240")); var dir = Of("out", "../out"); Directory.CreateDirectory(dir); var nos = a.Where(x => int.TryParse(x, out _)).Select(int.Parse).ToList(); if (nos.Count == 0) nos = Enumerable.Range(1, GameData.AllSpecies.Count).ToList(); int cols = Math.Min(9, nos.Count); var r = new Raster(cols * C, (nos.Count + cols - 1) / cols * C); var light = a.Contains("night") ? Night : a.Contains("evening") ? Evening : Day;
        for (int i = 0; i < nos.Count; i++)
        {
            var m = KithModels.Get(nos[i]); if (m.Skin is null) { Console.WriteLine($"{nos[i]} has no sculpt"); continue; } var q = m.Skin.Levels[Math.Min(level, 2)]; var l = new RawLevel { V = q.V, I = Array.ConvertAll(q.I, x => (int)x) }; var lo = new Vector3(1e9f); var hi = -lo; foreach (var v in l.V) { lo = Vector3.Min(lo, v.P); hi = Vector3.Max(hi, v.P); } float span = MathF.Max(hi.Y - MathF.Min(0, lo.Y), MathF.Max(hi.X - lo.X, hi.Z - lo.Z) * .86f); var mid = new Vector3(0, (lo.Y + hi.Y) * .5f, 0); const float fov = .42f; float far = span * .60f / MathF.Tan(fov / 2); Lay(r, Shoot(l, m, new KithPose { Time = 1.1f }, 40, light, C, C, mid + new Vector3(0, .26f, .966f) * far, mid, fov, 2, level == 0 ? 10 : 0), C, i % cols * C, i / cols * C);
        }
        r.Save(Path.Combine(dir, $"everybody_{level}{(a.Contains("night") ? "_night" : a.Contains("evening") ? "_evening" : "")}.png"));
    }
    /// <summary>look 2 [fine] [moves] [night] [lods] [face] [big] [out=folder]</summary>
    public static void Run(string[] a)
    {
        bool Has(string s) => a.Contains(s); string dir = a.FirstOrDefault(x => x.StartsWith("out="))?[4..] ?? "../out"; Directory.CreateDirectory(dir); var nos = a.Where(x => int.TryParse(x, out _)).Select(int.Parse).ToList(); if (nos.Count == 0) nos = Workshop.All.ToList();
        foreach (int no in nos)
        {
            var sw = Stopwatch.StartNew(); var b = Workshop.Make(no, Has("fine") || Has("lods") || Has("baked") ? Care.Fine : Care.Draft); var made = sw.ElapsedMilliseconds; var skin = new KithSkin { Levels = [] }; var m = new KithMesh { V = [], I = [], Parts = b.Parts, Names = b.Names, Height = b.Height, Hover = b.Hover, Skin = skin }; var l = b.Levels[0];
            if (Has("baked")) { var file = KithSkin.Write(Sculpt.Ship(b)); var back = KithSkin.Read(file); b.Levels = back.Skin!.Levels.Select(q => new RawLevel { V = q.V, I = Array.ConvertAll(q.I, i => (int)i) }).ToArray(); l = b.Levels[0]; Console.WriteLine($"  {file.Length / 1024} KB"); }
            var lo = new Vector3(1e9f); var hi = -lo; foreach (var v in l.V) { lo = Vector3.Min(lo, v.P); hi = Vector3.Max(hi, v.P); } float span = MathF.Max(hi.Y, MathF.Max(MathF.Max(MathF.Abs(lo.X), hi.X) * 1.7f, MathF.Max(MathF.Abs(lo.Z), hi.Z) * 1.7f)); var mid = new Vector3(0, (lo.Y + hi.Y) * .5f - span * .03f, 0); const float fov = .42f; float far = span * .66f / MathF.Tan(fov / 2); const float tilt = .30f; var eye = mid + new Vector3(0, MathF.Sin(tilt), MathF.Cos(tilt)) * far; int C = Has("big") ? 620 : 440; var rest = new KithPose { Time = 1.1f }; float[] yaws = [0, 42, 90, 140, 180]; Raster r; var light = Has("night") ? Night : Has("evening") ? Evening : Day;
            if (Has("face"))
            {   // Close by, the way it is when it stands beside you: front, half, side
                var hd = Array.FindIndex(b.Parts, p => p.Anim is Anim.Skull or Anim.Head); var ball = hd >= 0 ? b.Balls[hd] : new Vector4(0, b.Height * .7f, 0, b.Height * .4f); var at = new Vector3(ball.X, ball.Y, ball.Z); float d = ball.W * 1.15f / MathF.Tan(.19f); r = new Raster(3 * 620, 620); int i = 0; foreach (float y in new[] { 8f, 48, 90 }) { var q = Vector3.Transform(at, Matrix4x4.CreateRotationY(y * MathF.PI / 180)); Lay(r, Shoot(l, m, rest, y, light, 620, 620, q + new Vector3(0, .16f, 1) * d, q, .38f, 2, 18), 620, i++ * 620, 0); } r.Save(Path.Combine(dir, $"face_{no:000}.png"));
            }
            else if (Has("moves"))
            {
                var poses = new[] { new KithPose { Time = .2f, WalkSpeed = 3, Stride = .8f }, new() { Time = .5f, WalkSpeed = 3, Stride = 2.4f }, new() { Time = .7f, WalkSpeed = 3, Stride = 4.1f }, new() { Time = 1, Attack = .45f }, new() { Time = 1, Faint = 1 } }; r = new Raster(5 * C, 2 * C); for (int i = 0; i < 5; i++) { Lay(r, Shoot(l, m, poses[i], 50, light, C, C, eye, mid, fov, 2, 10), C, i * C, 0); Lay(r, Shoot(l, m, poses[i], 90, light, C, C, eye, mid, fov, 2, 10), C, i * C, C); } r.Save(Path.Combine(dir, $"moves_{no:000}.png"));
            }
            else if (Has("lods"))
            {
                r = new Raster(b.Levels.Length * 2 * C, C); for (int i = 0; i < b.Levels.Length; i++) { Lay(r, Shoot(b.Levels[i], m, rest, 42, light, C, C, eye, mid, fov, 2, i == 0 ? 14 : 0), C, i * C, 0); float away = i == 0 ? 2f : i == 1 ? 6f : 16f; int s = Math.Max(24, (int)(C / away)); Lay(r, Shoot(b.Levels[i], m, rest, 42, light, s, s, eye, mid, fov, 2, i == 0 ? 14 : 0), s, (b.Levels.Length + i) * C + 20, 20); } r.Save(Path.Combine(dir, $"lods_{no:000}.png"));
            }
            else
            {   // Five sides in one row like the concept, and the concept beneath it.
                r = new Raster(5 * C, C + Concept(no, 5 * C, out var art)); for (int i = 0; i < 5; i++) Lay(r, Shoot(l, m, rest, yaws[i], light, C, C, eye, mid, fov), C, i * C, 0); if (art != null) Lay(r, art, 5 * C, 0, C); r.Save(Path.Combine(dir, $"look_{no:000}.png"));
            }
            Console.WriteLine($"{no} {GameData.GetSpecies(no).Name}: {b.Notes}; made in {made} ms, drawn after {sw.ElapsedMilliseconds} ms; {l.V.Length} corners, {b.Parts.Length} joints, {l.I.Length / 3} triangles");
        }
    }
    /// <summary>The first row of the concept sheet, if this machine has it.</summary>
    static int Concept(int no, int width, out Vector3[]? px)
    {
        px = null; var f = $"/home/claude/concept/{no:000}.png"; if (!File.Exists(f)) return 0; var ppm = Path.Combine(Path.GetTempPath(), $"c{no}_{Environment.ProcessId}.raw"); var p = Process.Start(new ProcessStartInfo("python3", ["-I", "-c", "import sys; from PIL import Image; i = Image.open(sys.argv[1]).convert('RGB'); w, h = i.size; i = i.crop((0, 0, w, h * 27 // 100)); n = int(sys.argv[3]); i = i.resize((n, i.height * n // i.width)); open(sys.argv[2], 'wb').write(i.height.to_bytes(4, 'little') + i.tobytes())", f, ppm, width.ToString()]))!; p.WaitForExit(); if (p.ExitCode != 0) return 0;
        var b = File.ReadAllBytes(ppm); File.Delete(ppm); int h = BitConverter.ToInt32(b); px = new Vector3[width * h]; for (int i = 0; i < px.Length; i++) px[i] = new Vector3(b[4 + i * 3], b[5 + i * 3], b[6 + i * 3]) / 255f; return h;
    }
}
