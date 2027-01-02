using System.Diagnostics; using System.Numerics; using System.Reflection; using System.Runtime.InteropServices; using System.Security.Cryptography; using System.Text; using Kithlight.Core; using Kithlight.Render;
/// <summary>A camera like the game's, and where it is looking from and how wide.</summary>
public readonly struct View
{
    public readonly Matrix4x4 VP; public readonly Vector3 Eye, F, R, U; public readonly float Tx, Ty; public readonly int W, H;
    /// <summary>nudge: part of a pixel, as DLAA moves its camera about. tight: only the middle of the picture, at so many times the size.</summary>
    public View(Vector3 eye, Vector3 at, int w, int h, float fov = .78f, float tight = 1, Vector2 nudge = default) { W = w; H = h; Eye = eye; F = Vector3.Normalize(at - eye); R = Vector3.Normalize(Vector3.Cross(F, Vector3.UnitY)); U = Vector3.Cross(R, F); Ty = MathF.Tan(fov / 2) / tight; Tx = Ty * w / h; const float n = .1f, f = 10000, a = -n / (f - n), b = n * f / (f - n); Nudge = nudge; VP = Matrix4x4.CreateLookAt(eye, at, Vector3.UnitY) * new Matrix4x4(1 / Tx, 0, 0, 0, 0, 1 / Ty, 0, 0, -2 * nudge.X / w, 2 * nudge.Y / h, -a, -1, 0, 0, b, 0); }
    public readonly Vector2 Nudge; public Vector3 Ray(float x, float y) { x -= Nudge.X / W; y -= Nudge.Y / H; return F + R * ((x * 2 - 1) * Tx) + U * ((1 - y * 2) * Ty); }
    /// <summary>Where a point of the world is in this picture, in pixels, and how far ahead.</summary>
    public Vector3 Seen(Vector3 p) { p -= Eye; float w = Vector3.Dot(p, F); return new((Vector3.Dot(p, R) / (w * Tx) * .5f + .5f) * W, (.5f - Vector3.Dot(p, U) / (w * Ty) * .5f) * H, w); }
    public Vector3 Point(int x, int y, float w) => Eye + Ray((x + .5f) / W, (y + .5f) / H) * w;
}
/// <summary>The meadow's field with memory in place of a graphics card, as MeadowTest has it, with a switch for each thing that changes from frame to frame.</summary>
sealed unsafe class Rig
{
    [StructLayout(LayoutKind.Sequential)] struct SceneData { public Matrix4x4 VP; public Vector4 Size, Scene, Lin, RayX, RayY, Ray0, RayO, Sun, SunC, Amb, FogC, FogD; }
    [StructLayout(LayoutKind.Sequential)] struct Call { public int Base, First, Count, At, N; }
#if STEADY
    #if HUB
    const string Flags = "-DSTEADY -DHUB";
#else
    const string Flags = "-DSTEADY";
#endif
    static delegate* unmanaged<SceneData*, Vector4*, MeadowStand*, uint*, Vector4*, Vector4*, Vector4*, float*, Vector3*, int, int, void> setup; readonly Vector4[] foot = new Vector4[MeadowField.Plants], near = new Vector4[MeadowShaders.NearW * MeadowShaders.NearH];
#else
    const string Flags = ""; static delegate* unmanaged<SceneData*, Vector4*, MeadowStand*, uint*, Vector4*, float*, Vector3*, int, int, void> setup;
#endif
    static delegate* unmanaged<uint*, int, float, void> learn; static delegate* unmanaged<MeadowLeaf*, ushort*, Call*, int, uint*, Vector4*, float*, long> draw; static delegate* unmanaged<uint*, int, float*, int, void> probe;
    public static string Tree = typeof(Rig).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().First(a => a.Key == "Tree").Value!; static string Folder([System.Runtime.CompilerServices.CallerFilePath] string f = "") => Path.GetDirectoryName(f)!; public static readonly string Tmp = Path.Combine(Path.GetTempPath(), "kith-motion");
    static void Load()
    {
        if (draw != null) return; string soft = Path.Combine(Tree, "tests/MeadowTest/soft.cpp"), mine = Path.Combine(Folder(), "probe.cpp"), body = MeadowShaders.Shared + MeadowShaders.Body + MeadowShaders.Look + MeadowShaders.See, all = body + File.ReadAllText(soft) + File.ReadAllText(mine); Directory.CreateDirectory(Tmp); string key = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(all)))[..12], so = Path.Combine(Tmp, key + ".so");
        if (!File.Exists(so)) { var h = Path.Combine(Tmp, key + ".h"); File.WriteAllText(h, body); var defs = Path.Combine(Tmp, key + "n.h"); File.WriteAllText(defs, MeadowShaders.Shared); var p = Process.Start(new ProcessStartInfo("clang++", $"-std=c++20 -O3 -march=native -ffast-math -fsingle-precision-constant -shared -fPIC -pthread -w {Flags} -include {defs} -DBODY=\\\"{h}\\\" -DSOFT=\\\"{soft}\\\" -o {so} {mine}"))!; p.WaitForExit(); if (p.ExitCode != 0) throw new Exception("clang said no"); }
        var lib = NativeLibrary.Load(so); nint set = NativeLibrary.GetExport(lib, "setup");
#if STEADY
        setup = (delegate* unmanaged<SceneData*, Vector4*, MeadowStand*, uint*, Vector4*, Vector4*, Vector4*, float*, Vector3*, int, int, void>)set;
#else
        setup = (delegate* unmanaged<SceneData*, Vector4*, MeadowStand*, uint*, Vector4*, float*, Vector3*, int, int, void>)set;
#endif
        learn = (delegate* unmanaged<uint*, int, float, void>)NativeLibrary.GetExport(lib, "learn"); draw = (delegate* unmanaged<MeadowLeaf*, ushort*, Call*, int, uint*, Vector4*, float*, long>)NativeLibrary.GetExport(lib, "draw"); probe = (delegate* unmanaged<uint*, int, float*, int, void>)NativeLibrary.GetExport(lib, "lab_probe");
    }
    public readonly MeadowShapes Shapes = new(); public readonly MeadowField Field; public readonly MeadowStand[] Stands = new MeadowStand[MeadowField.Plants]; readonly Vector4[] light = new Vector4[MeadowField.Plants]; public readonly MeadowTread Tread = new(); readonly Vector4[] notes = new Vector4[MeadowShaders.Rows]; public uint[] Ids = []; public int Bytes, Puts; public double Took, TookTend; public readonly uint[] Planted = new uint[MeadowField.Plants]; uint puts; public uint Planting => puts;
    public Rig() { Load(); Field = new(Shapes.Pieces); }
    void Put(ReadOnlySpan<MeadowStand> p, int at) { p.CopyTo(Stands.AsSpan(at)); light.AsSpan(at, p.Length).Clear();
#if STEADY
        foot.AsSpan(at, p.Length).Clear();
#endif
        Planted.AsSpan(at, p.Length).Fill(++puts); Bytes += p.Length * 16; Puts++; }

#if NATIVE
    SceneCamera? before; float drift;
#endif
    /// <summary>The processor's camera is always a frame behind the picture's, and a tree that knows chooses with more in sight all round, as WorldRenderer does.</summary>
    public bool Late;
    /// <summary>Where the one who plays stands. Trees that measure from there are told.</summary>
    public Vector3? Hub;
    /// <summary>Everything arrives the moment it is wanted, fully grown.</summary>
    public bool AtOnce; /// <summary>0: nobody learns anything. Large: everybody knows at once. As in the game otherwise.</summary>
    public float? Learns; /// <summary>A share that stays as it is.</summary>
    public float? Ease; /// <summary>What the wind's clock says, if not the time.</summary>
    public float? Wind; public bool Lanes = true, Hides = true;
    static readonly FieldInfo easeF = typeof(MeadowField).GetField("ease", BindingFlags.NonPublic | BindingFlags.Instance)!, handsF = typeof(MeadowField).GetField("hands", BindingFlags.NonPublic | BindingFlags.Instance)!;
    /// <summary>Waits until whoever is planting is done, so that a film doesn't hang on how fast this computer is: in it a square comes the frame after it was asked for.</summary>
    void Settle() { foreach (var h in (MeadowGarden?[])handsF.GetValue(Field)!) while (h is { State: MeadowGarden.Is.Busy }) Thread.Sleep(0); }
    public static SceneLight Light(Land l) => l.Light;

    /// <summary>Works out one frame: what to draw, the notes for the shader, and what each plant learns. px and z: the scene. full: how many of the real picture's pixels a yalm covers at a distance of one. look: what is chosen from, when that is more than the picture.</summary>
    public void Step(Land land, in View v, Vector3[] px, float[] z, float full, float time, float dt, IReadOnlyList<Vector4>? walkers, IReadOnlyList<Vector4>? small, View? look = null, int detail = 1)
    {
#if HUB
        Field.Hub = Hub;
#endif
        var cam = look ?? v; var L = Lens.Of(cam.VP, v.Eye, true);
#if NATIVE
        { SceneCamera.From(cam.VP, out var c1); float off = before is { } c0 ? SceneCamera.Apart(c1, c0) : 0; before = c1; drift = MathF.Max(drift * .9f, Late ? off : 0); if (drift > .004f) L = L.Wider(1 + MathF.Min(.25f, drift * 1.5f)); }
#endif
        var M = Lens.Of(v.VP, v.Eye, true); Bytes = Puts = 0; Vector2 lo = new(9), hi = new(-9); if (Ease is { } e0) easeF.SetValue(Field, e0); if (AtOnce) Field.Ready(land, v.Eye, full, detail, Put); else Settle();
        long t0 = Stopwatch.GetTimestamp(); Field.Fill(land, L, v.Eye, full, time, detail, Put, ref lo, ref hi); if (AtOnce && Lanes && small != null) for (int k = 0; k < 60; k++) { foreach (var q in small) Tread.Small(new(q.X, q.Y, q.Z), q.W); Tread.Turn(v.Eye, time - 6 + k * .1f); } /* the kith have stood there for a while */ if (walkers != null) foreach (var q in walkers) Tread.Step(new(q.X, q.Y, q.Z), q.W); if (small != null && Lanes) foreach (var q in small) Tread.Small(new(q.X, q.Y, q.Z), q.W); var press = Tread.Turn(v.Eye, time); if (Ids.Length < Field.Total) Ids = new uint[Field.Total * 2]; fixed (uint* q = Ids) Field.Write(q);
#if COMES
        MeadowShaders.Looks(notes, press, Field.Reach, Field.From, Field.Flat, AtOnce || Learns > 1 ? 1 : 1 - MathF.Exp(-dt * MeadowShaders.LightComes));
#elif HUB
        MeadowShaders.Looks(notes, press, Field.Reach, Field.From, Field.Flat);
#elif STEADY
        MeadowShaders.Looks(notes, press, Field.Reach);
#else
        MeadowShaders.Looks(notes, press, Field.Reach, 1);
#endif
        Field.Notes(notes.AsSpan(MeadowShaders.TilesAt), v.Eye, default, notes.AsSpan(MeadowShaders.ListsAt, MeadowShaders.MostLists), MeadowShaders.ListsAt, out _); Took = Stopwatch.GetElapsedTime(t0).TotalMilliseconds;
        int w = v.W, h = v.H; if (inv.Length != w * h) inv = new float[w * h]; for (int i = 0; i < inv.Length; i++) inv[i] = float.IsInfinity(z[i]) ? 1e-6f : 1 / z[i]; var l = land.Light; float dusk = land.Night ? .62f : 1; now = new SceneData { VP = M.VP, Size = new(w, h, 1f / w, 1f / h), Scene = new(w, h, 0, 0), Lin = new(0, 0, Hides ? 1 : 0, 0), RayX = new(M.RayX, 0), RayY = new(M.RayY, 0), Ray0 = new(M.Ray0, 0), RayO = new(M.RayO, 0), Sun = new(l.SunDir, 0), SunC = new(l.SunColour * dusk, 0), Amb = new(l.Ambient * dusk, dusk), FogC = new(l.FogColour, l.FogMost), FogD = new(l.FogStart, 1 / (l.FogEnd - l.FogStart), Wind ?? time, full) };
        With(px, () => { fixed (uint* ids = Ids) for (int i = 0; i < (Learns > 1 ? 8 : 1); i++) learn(ids, Field.Total, Rate(dt)); });
    }
#if STEADY
    float Rate(float dt) => Learns > 1 ? .5f : dt;
#else
    float Rate(float dt) => Learns > 1 ? .6f : 1 - MathF.Exp(-dt * 14);
#endif
    SceneData now; float[] inv = [];
    void With(Vector3[] px, Action run) { fixed (SceneData* sd = &now) fixed (Vector4* no = notes, li = light) fixed (MeadowStand* st = Stands) fixed (uint* pr = Tread.Map) fixed (float* iv = inv) fixed (Vector3* pic = px)
#if STEADY
        fixed (Vector4* ne = near, fe = foot) { setup(sd, no, st, pr, li, ne, fe, iv, pic, (int)now.Size.X, (int)now.Size.Y); run(); } }
#else
        { setup(sd, no, st, pr, li, iv, pic, (int)now.Size.X, (int)now.Size.Y); run(); } }
#endif
    /// <summary>Draws what Step worked out. ours: 1/distance of the grass. over: another camera to draw it with, as if ours and the scene's were not the same.</summary>
    public Vector3[] Draw(Vector3[] px, float[] ours, View? over = null, float[]? cover = null)
    {
        var keep = now; if (over is { } c0) { var M = Lens.Of(c0.VP, c0.Eye, true); now.VP = M.VP; now.RayX = new(M.RayX, 0); now.RayY = new(M.RayY, 0); now.Ray0 = new(M.Ray0, 0); now.RayO = new(M.RayO, 0); }
        var calls = new Call[Field.CallCount]; for (int i = 0; i < calls.Length; i++) { var c = Field.Calls[i]; ref var p = ref Shapes.Pieces[c.Piece]; calls[i] = new() { Base = p.Base, First = p.First, Count = p.Count, At = c.At, N = c.N }; } var o = new Vector4[px.Length];
        With(px, () => { fixed (Vector4* op = o) fixed (uint* ids = Ids) fixed (float* oz = ours) fixed (Call* cs = calls) fixed (MeadowLeaf* lv = CollectionsMarshal.AsSpan(Shapes.V)) fixed (ushort* ix = CollectionsMarshal.AsSpan(Shapes.I)) draw(lv, ix, cs, calls.Length, ids, op, oz); }); now = keep;
        var r = new Vector3[px.Length]; for (int i = 0; i < r.Length; i++) { var c = o[i]; r[i] = px[i] * (1 - c.W) + new Vector3(c.X, c.Y, c.Z); if (cover != null) cover[i] = c.W; } return r;
    }
    public const int Each = 17; /// <summary>What every plant of this frame is like: see probe.cpp.</summary>
    public void Probe(Vector3[] px, ref float[] to) { if (to.Length < Field.Total * Each) to = new float[Field.Total * Each * 3 / 2]; var t = to; With(px, () => { fixed (float* o = t) fixed (uint* ids = Ids) probe(ids, Field.Total, o, Each); }); }
}
