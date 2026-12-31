using System.Diagnostics; using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

/// <summary>
/// Draws thickets for WorldRenderer: the soil straight onto the scene, the plants among the kith, then what glows. What is planted is worked out once for each thicket and kept on the card; every frame only says where it is, how the wind blows and who walks there.
/// Plants stand in tiles. Each tile is left out when it is out of view, and loses detail and plants with distance. Should anything go wrong here, thickets stay away and everything else is drawn as ever.
/// </summary>
sealed unsafe class ThicketPainter : IDisposable
{
    [StructLayout(LayoutKind.Sequential)] struct Clump { public Vector3 At; public float Alpha; public Vector3 StirAt; public float Stir; public uint WalkAt, WalkN; public float Sway, Night; public Vector4 Halo; public float HaloY, HaloK, Rise, Drift; public Vector4 Spore; public float SporeA, SporeChance, SporeAdds, Phase; public Vector4 Rect; public Vector3 Soil; public float SoilA, R, EdgeA, EdgeB, Side, Tall, Rime, P0, P1; }
    [StructLayout(LayoutKind.Sequential)] struct Stand { public Vector3 At; public Half Yaw, Size, Rank, Seed, Rim, TiltX, TiltZ, Slot; }
    struct Tile { public Vector3 Mid; public float R; public int At, N, Layer; }
    /// <summary>What is kept for one thicket.</summary>
    sealed class Patch { public Thicket Shape = null!; public float[] Ground = []; public ID3D11Buffer* Stands, Heights; public ID3D11ShaderResourceView* HeightsV; public Tile[] Tiles = []; public Vector3 Mid; public float Low, High; public long Used; public void Free() { Gpu.Free(ref HeightsV); Gpu.Free(ref Heights); Gpu.Free(ref Stands); } }
    /// <summary>How a kind stands and shines. The plants themselves are in ThicketShapes.</summary>
    readonly record struct Look(float Fill, float Tall, float Height, float Sway, Vector3 Soil, float SoilA, float Rime, Vector4 Halo, float HaloY, float HaloK, Vector4 Spore, float SporeA, float SporeChance, bool Adds, float Rise, float Drift);
    static readonly Look[] looks =
    [
        new(9.5f, 3.6f, 1.00f, 1.00f, new(.07f, .13f, .06f), .66f, 0, new(1, .60f, .20f, .28f), .84f, .20f, new(1, .82f, .42f, .020f), .9f, .16f, true, .9f, .30f), // lantern grass: seeds that drift up like sparks
        new(9.0f, 3.8f, 1.08f, .55f, new(.09f, .12f, .10f), .66f, 0, new(.40f, .90f, .84f, .24f), .55f, .16f, new(1, .94f, .88f, .022f), .75f, .10f, false, .7f, .60f), // reeds: silk off the plumes
        new(5.4f, 2.8f, .72f, .60f, new(.03f, .10f, .11f), .74f, 0, new(.24f, .92f, .80f, .36f), .52f, .13f, new(.50f, 1, .86f, .018f), .9f, .22f, true, .55f, .35f), // glowing fern: spores
        new(9.0f, 3.1f, .82f, .35f, new(.12f, .06f, .05f), .74f, .3f, new(1, .38f, .10f, .34f), .66f, .17f, new(1, .56f, .16f, .017f), 1, .30f, true, 1.1f, .25f), // ember brush: sparks
        new(9.0f, 4.0f, .66f, .40f, new(.62f, .74f, .86f), .50f, 1, new(.56f, .84f, 1, .30f), .55f, .13f, new(.92f, .98f, 1, .018f), .9f, .22f, false, .5f, .45f), // frost bloom: rime
        new(12f, 3.4f, .74f, .20f, new(.17f, .13f, .21f), .72f, .2f, new(.68f, .46f, 1, .36f), .46f, .16f, new(.86f, .78f, 1, .015f), .9f, .16f, true, .4f, .20f), // crystal scrub: glints
        new(7.0f, 2.6f, .92f, .70f, new(.07f, .13f, .11f), .68f, 0, new(.66f, .64f, 1, .32f), .74f, .13f, new(.88f, .92f, 1, .70f), .13f, .40f, false, .35f, .50f), // mist bells: mist
        new(8.0f, 3.3f, .78f, .40f, new(.20f, .24f, .25f), .60f, .3f, new(.42f, .60f, 1, .30f), .62f, .14f, new(.86f, .92f, 1, .016f), .7f, .08f, false, .5f, .50f), // sea holly
    ];
    const int Room = 32, WalkMost = 12; const float TileSize = 5;

    ID3D11Device* dev; ID3D11VertexShader* plantVs, glowVs, soilVs; ID3D11PixelShader* plantPs, glowPs, soilPs; ID3D11InputLayout* plantL, glowL; ID3D11Buffer* leaves, corners; readonly Piece[] pieces;
    Feed clumpF = new((uint)sizeof(Clump)), walkF = new(16); readonly Patch?[] kept = new Patch?[Room]; readonly int[] slots = new int[Room]; int shown, walkers;
    int[] order = new int[256], first = new int[256], many = new int[256]; float[] keys = new float[256]; int tiles; long ticks; bool anyGlow;
    Stand[] raw = new Stand[4096], sorted = new Stand[4096]; ulong[] place = new ulong[4096]; int[] index = new int[4096];

    /// <summary>Why no thickets are drawn. Null when all is well.</summary>
    public string? Problem { get; private set; }
    /// <summary>Thickets on screen the last time, and how many triangles and plants they took.</summary>
    public int Shown => shown; public long Triangles { get; private set; } public int Plants { get; private set; }
    /// <summary>How long working it all out took the last time, in milliseconds, and how many calls the plants need.</summary>
    public double Took { get; private set; } public int Calls => tiles;
    /// <summary>Thickets still to be planted: only one or two a frame are.</summary>
    public int Waiting { get; private set; }
    /// <summary>Thickets whose plants lie on the card.</summary>
    public int Kept { get { int n = 0; foreach (var p in kept) if (p != null) n++; return n; } }

    /// <summary>Slow, safe on a worker thread, throws on failure.</summary>
    public ThicketPainter(ID3D11Device* device)
    {
        dev = device; dev->AddRef(); var s = new ThicketShapes(); pieces = s.Pieces; try
        {
            fixed (Leaf* v = CollectionsMarshal.AsSpan(s.V)) leaves = Gpu.Buffer(dev, (uint)(s.V.Count * sizeof(Leaf)), Gpu.Vertex, v); fixed (ushort* i = CollectionsMarshal.AsSpan(s.I)) corners = Gpu.Buffer(dev, (uint)s.I.Count * 2, Gpu.Index, i);
            (plantVs, plantL) = Vs(ThicketShaders.Plant, true); (glowVs, glowL) = Vs(ThicketShaders.Glow, false); var b = Gpu.Compile(ThicketShaders.Soil, "VS", "vs_5_0"); try { ID3D11VertexShader* x = null; Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &x), "CreateVertexShader"); soilVs = x; } finally { Gpu.Free(ref b); }
            plantPs = Ps(ThicketShaders.Plant); glowPs = Ps(ThicketShaders.Glow); soilPs = Ps(ThicketShaders.Soil);
            foreach (var m in typeof(ThicketPainter).GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)) System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(m.MethodHandle);
        }
        catch { Dispose(); throw; }
    }
    ID3D11PixelShader* Ps(string code) { var b = Gpu.Compile(code, "PS", "ps_5_0"); try { ID3D11PixelShader* s = null; Gpu.Check(dev->CreatePixelShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreatePixelShader"); return s; } finally { Gpu.Free(ref b); } }
    struct Pair { public ID3D11VertexShader* S; public ID3D11InputLayout* L; public readonly void Deconstruct(out ID3D11VertexShader* s, out ID3D11InputLayout* l) { s = S; l = L; } }
    Pair Vs(string code, bool shape)
    {
        var b = Gpu.Compile(code, "VS", "vs_5_0"); Pair p = default; try
        {
            ID3D11VertexShader* s = null; Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreateVertexShader"); p.S = s; ReadOnlySpan<byte> names = "P\0N\0C\0U\0A\0X\0Y\0"u8; fixed (byte* n = names)
            {
                var e = stackalloc D3D11_INPUT_ELEMENT_DESC[7]; int k = 0; var at0 = (sbyte*)n; void Add(int i, DXGI_FORMAT f, uint at, uint slot) => e[k++] = new() { SemanticName = at0 + i * 2, Format = f, AlignedByteOffset = at, InputSlot = slot, InputSlotClass = slot == 1 ? D3D11_INPUT_CLASSIFICATION.D3D11_INPUT_PER_INSTANCE_DATA : D3D11_INPUT_CLASSIFICATION.D3D11_INPUT_PER_VERTEX_DATA, InstanceDataStepRate = slot }; const DXGI_FORMAT F3 = DXGI_FORMAT.DXGI_FORMAT_R32G32B32_FLOAT, H4 = DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_FLOAT;
                if (shape) { Add(0, F3, 0, 0); Add(1, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_SNORM, 12, 0); Add(2, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM, 16, 0); Add(3, H4, 20, 0); } Add(4, F3, 0, 1); Add(5, H4, 12, 1); Add(6, H4, 20, 1); ID3D11InputLayout* l = null; Gpu.Check(dev->CreateInputLayout(e, (uint)k, b->GetBufferPointer(), b->GetBufferSize(), &l), "CreateInputLayout"); p.L = l; return p;
            }
        }
        catch { Gpu.Free(ref p.S); throw; } finally { Gpu.Free(ref b); }
    }

    // --- Planting: once for each thicket ---
    static float Rnd(ref uint s) { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return (s >> 8) / 16777216f; }
    /// <summary>The ground at a place, from the four heights around it. NaN where one of them is.</summary>
    static float Height(float[] g, int side, float u, float v) { u = Math.Clamp(u, 0, 1) * (side - 1); v = Math.Clamp(v, 0, 1) * (side - 1); int x = Math.Min((int)u, side - 2), z = Math.Min((int)v, side - 2); float fx = u - x, fz = v - z; int i = z * side + x; return float.Lerp(float.Lerp(g[i], g[i + 1], fx), float.Lerp(g[i + side], g[i + side + 1], fx), fz); }
    static bool Sound(in ThicketDraw t) => t.Shape is { } s && t.Ground is { } g && t.Side >= 2 && t.Side <= 512 && g.Length >= t.Side * t.Side && float.IsFinite(s.X + s.Z + s.Radius) && s.Radius is > .2f and < 60 && (uint)s.Kind < ThicketShapes.Kinds;
    Patch Plant(in ThicketDraw t, int slot)
    {
        var shape = t.Shape; var look = looks[(int)shape.Kind]; var g = t.Ground; int side = t.Side; float R = shape.Radius, low = float.MaxValue, high = float.MinValue; for (int i = 0; i < side * side; i++) if (float.IsFinite(g[i])) { low = MathF.Min(low, g[i]); high = MathF.Max(high, g[i]); }
        var p = new Patch { Shape = shape, Ground = g, Low = low, High = high, Used = ticks }; if (low > high) return p; p.Mid = new(shape.X, (low + high) / 2, shape.Z); int per = Math.Max(1, (int)MathF.Ceiling(2 * R / TileSize)), n = 0; float tile = 2 * R / per, bump = shape.Seed % 97 * .13f; uint s = shape.Seed * 2654435761u ^ 0x9E3779B9; if (s == 0) s = 1; for (int i = 0; i < 4; i++) Rnd(ref s);
        static float Lump(float x, float z) => .5f + .25f * (MathF.Sin(x * 1.31f + 1.7f * MathF.Sin(z * .83f)) + MathF.Sin(z * 1.57f + 1.3f * MathF.Sin(x * .71f)));
        for (int layer = 0; layer < ThicketShapes.Layers; layer++)
        {
            float gap = 1 / MathF.Sqrt(layer == 0 ? look.Fill : look.Tall); int cells = (int)MathF.Ceiling(2 * R / gap); for (int cz = 0; cz < cells; cz++) for (int cx = 0; cx < cells; cx++)
            {
                float x = -R + (cx + .5f + (cz & 1) * .5f - .25f + (Rnd(ref s) - .5f) * .8f) * gap, z = -R + (cz + .5f + (Rnd(ref s) - .5f) * .8f) * gap, luck = Rnd(ref s), size = Rnd(ref s), yaw = Rnd(ref s) * MathF.Tau, seed = Rnd(ref s), rank = Rnd(ref s), r = MathF.Sqrt(x * x + z * z), into = shape.Edge(MathF.Atan2(z, x)) - r; if (into < .04f || x < -R || z < -R || x >= R || z >= R) continue;
                // Lower and a little thinner over the last yalm, but no gaps: the rim has to be plain to see.
                float rim = Math.Clamp(into / 1.2f, 0, 1), lump = Lump(x + bump, z - bump); if (luck > (layer == 0 ? .90f + .10f * rim : (.55f + .45f * rim) * (.66f + .50f * lump))) continue; float u = (x / R + 1) / 2, v = (z / R + 1) / 2, y = Height(g, side, u, v); if (float.IsNaN(y)) continue;
                const float e = .02f; float hx = (Height(g, side, u + e, v) - Height(g, side, u - e, v)) / (4 * e * R), hz = (Height(g, side, u, v + e) - Height(g, side, u, v - e)) / (4 * e * R); if (!float.IsFinite(hx)) hx = 0; if (!float.IsFinite(hz)) hz = 0; hx = Math.Clamp(hx, -1.2f, 1.2f); hz = Math.Clamp(hz, -1.2f, 1.2f);
                if (n == raw.Length) { Array.Resize(ref raw, n * 2); sorted = new Stand[n * 2]; Array.Resize(ref place, n * 2); index = new int[n * 2]; }
                int tx = Math.Clamp((int)((x + R) / tile), 0, per - 1), tz = Math.Clamp((int)((z + R) / tile), 0, per - 1); raw[n] = new() { At = new(x, y - p.Mid.Y, z), Yaw = (Half)yaw, Size = (Half)((.80f + .30f * size) * (.66f + .34f * rim) * (.90f + .20f * lump)), Seed = (Half)seed, Rim = (Half)rim, TiltX = (Half)hx, TiltZ = (Half)hz, Slot = (Half)slot }; place[n++] = (ulong)((layer * per + tz) * per + tx) << 32 | (uint)(rank * 4e9f);
            }
        }
        if (n > 0)
        {
            for (int i = 0; i < n; i++) index[i] = i; Array.Sort(place, index, 0, n); int made = 0; for (int i = 0; i < n; i++) if (i == 0 || place[i] >> 32 != place[i - 1] >> 32) made++; p.Tiles = new Tile[made]; made = 0;
            for (int i = 0; i < n;)
            {
                int j = i; Vector3 lo = new(1e9f), hi = new(-1e9f); while (j < n && place[j] >> 32 == place[i] >> 32) { var at = raw[index[j++]].At; lo = Vector3.Min(lo, at); hi = Vector3.Max(hi, at); } for (int k = i; k < j; k++) { sorted[k] = raw[index[k]]; sorted[k].Rank = (Half)((k - i + .5f) / (j - i)); }
                hi.Y += 1.4f; p.Tiles[made++] = new() { Mid = (lo + hi) / 2, R = Vector3.Distance(lo, hi) / 2 + .7f, At = i, N = j - i, Layer = (int)((place[i] >> 32) / (ulong)(per * per)) }; i = j;
            }
        }
        try
        {
            if (n > 0) fixed (Stand* q = sorted) p.Stands = Gpu.Buffer(dev, (uint)(n * sizeof(Stand)), Gpu.Vertex, q); var heights = new float[side * side + 1]; heights[0] = slot; for (int i = 0; i < side * side; i++) heights[i + 1] = float.IsFinite(g[i]) ? g[i] - p.Mid.Y : 1e6f;
            fixed (float* q = heights) p.Heights = Gpu.Buffer(dev, (uint)heights.Length * 4, Gpu.Shader, q, 4); ID3D11ShaderResourceView* sv = null; Gpu.Check(dev->CreateShaderResourceView((ID3D11Resource*)p.Heights, null, &sv), "CreateShaderResourceView"); p.HeightsV = sv; return p;
        }
        catch { p.Free(); throw; }
    }
    /// <summary>The thicket's place on the card. -1 when it has to wait for a later frame.</summary>
    int Find(in ThicketDraw t, ref long late)
    {
        int free = -1, old = -1; for (int i = 0; i < Room; i++) { var p = kept[i]; if (p == null) { if (free < 0) free = i; continue; } if (ReferenceEquals(p.Ground, t.Ground) && p.Shape == t.Shape) { p.Used = ticks; return i; } if (p.Used < ticks - 1 && (old < 0 || p.Used < kept[old]!.Used)) old = i; }
        if (late == 0) return -1; if (free < 0) { if (old < 0) return -1; kept[old]!.Free(); kept[old] = null; free = old; } kept[free] = Plant(t, free); if (Stopwatch.GetTimestamp() > late) late = 0; return free;
    }
    /// <summary>Plants all of a frame's thickets right away, for when there is time to spare.</summary>
    public void Ready(WorldFrame f) { if (Problem != null) return; long late = long.MaxValue; ticks++; foreach (ref var t in CollectionsMarshal.AsSpan(f.Thickets)) if (Sound(t)) Find(t, ref late); }
    /// <summary>Lets go of thickets nobody has asked for in a while.</summary>
    void Sweep(int after) { for (int i = 0; i < Room; i++) if (kept[i] is { } p && ticks - p.Used > after) { p.Free(); kept[i] = null; } }
    /// <summary>For frames with nothing in them at all.</summary>
    public void Idle() { ticks++; Sweep(600); shown = tiles = 0; }

    // --- Every frame ---
    /// <summary>How many of the plants are left where a yalm covers this many pixels. The shader's Keep says the same.</summary>
    static float Keep(float pixels) => Math.Clamp(MathF.Pow(MathF.Min(1, pixels / 100), .55f), .25f, 1);
    /// <summary>Works out what to draw. Widens lo-hi by where it will show. `scale`: pixels a yalm covers at a distance of one.</summary>
    public void Fill(ID3D11DeviceContext* c, in Lens L, Vector3 eye, WorldFrame f, float scale, ref Vector2 lo, ref Vector2 hi)
    {
        ticks++; shown = tiles = walkers = Waiting = Plants = 0; Triangles = 0; anyGlow = false; if (Problem != null) return; if ((ticks & 63) == 0) Sweep(600); if (f.Thickets.Count == 0) return;
        long was = Stopwatch.GetTimestamp(); try { Choose(c, L, eye, f, scale, ref lo, ref hi); } catch (Exception e) { Problem = e.Message; shown = tiles = 0; anyGlow = false; } Took = Stopwatch.GetElapsedTime(was).TotalMilliseconds;
    }
    void Choose(ID3D11DeviceContext* c, in Lens L, Vector3 eye, WorldFrame f, float scale, ref Vector2 lo, ref Vector2 hi)
    {
        var all = CollectionsMarshal.AsSpan(f.Thickets); var walk = CollectionsMarshal.AsSpan(f.Walkers); long late = Stopwatch.GetTimestamp() + Stopwatch.Frequency / 1000; var to = (Clump*)clumpF.Open(dev, c, Room); Vector4* feet; try { feet = (Vector4*)walkF.Open(dev, c, Room * WalkMost); } catch { clumpF.Close(c); throw; }
        try
        {
            foreach (ref var t in all)
            {
                if (shown >= Room || !Sound(t) || !(t.Alpha > .004f)) continue; int slot = Find(t, ref late); if (slot < 0) { Waiting++; continue; } var p = kept[slot]!; if (p.Tiles.Length == 0) continue; bool twice = false; for (int i = 0; i < shown; i++) twice |= slots[i] == slot; if (twice) continue; // the same one handed over two times
                var shape = p.Shape; var at = p.Mid - eye; float half = (p.High - p.Low) / 2 + .8f; Vector2 a = new(9), b = new(-9); L.Bound(at + new Vector3(0, .5f, 0), MathF.Sqrt(shape.Radius * shape.Radius + half * half) + .5f, ref a, ref b); if (!(b.X > -1 && b.Y > -1 && a.X < 1 && a.Y < 1)) continue;
                var look = looks[(int)shape.Kind]; float near = MathF.Max(.5f, MathF.Sqrt(at.X * at.X + at.Z * at.Z) - shape.Radius); if (scale / near < 3) continue; int from = walkers, had = tiles;
                foreach (ref var w in walk) { float dx = w.X - shape.X, dz = w.Z - shape.Z, reach = shape.Radius + 1.5f; if (walkers - from < WalkMost && float.IsFinite(w.X + w.Y + w.Z + w.W) && dx * dx + dz * dz < reach * reach) feet[walkers++] = new(w.X - eye.X, w.Y - eye.Y, w.Z - eye.Z, Math.Clamp(w.W, 0, 4)); }
                for (int i = 0; i < p.Tiles.Length; i++)
                {
                    ref var q = ref p.Tiles[i]; var mid = at + q.Mid; Vector2 ta = new(9), tb = new(-9); L.Bound(mid, q.R, ref ta, ref tb); if (!(tb.X > -1 && tb.Y > -1 && ta.X < 1 && ta.Y < 1)) continue; float d = MathF.Max(.1f, mid.Length() - q.R), px = scale / d; int n = (int)MathF.Ceiling(q.N * MathF.Min(1, MathF.Min(Keep(px) * 1.1f, t.Alpha * 1.3f))); if (n == 0) continue; lo = Vector2.Min(lo, ta); hi = Vector2.Max(hi, tb);
                    if (tiles == order.Length) { int more = tiles * 2; Array.Resize(ref order, more); Array.Resize(ref first, more); Array.Resize(ref many, more); Array.Resize(ref keys, more); }
                    float mean = scale / MathF.Max(.1f, mid.Length()); int level = mean > 185 ? 0 : mean > 44 ? 1 : 2; keys[tiles] = d; first[tiles] = slot << 16 | i; many[tiles] = n | level << 28; order[tiles] = tiles; tiles++; Plants += n; Triangles += pieces[ThicketShapes.At((int)shape.Kind, q.Layer, level)].Count / 3 * (long)n;
                }
                uint ea = shape.Seed % 628, eb = shape.Seed / 628 % 628; slots[shown++] = slot; bool stirs = t.Stir > 0 && float.IsFinite(t.Stir + t.At.X + t.At.Z); var how = MathF.Max(.05f, look.Height);
                to[slot] = new Clump { At = at, Alpha = Math.Min(1, t.Alpha), StirAt = stirs ? t.At - eye : default, Stir = stirs ? Math.Min(1, t.Stir) : 0, WalkAt = (uint)from, WalkN = (uint)(walkers - from), Sway = look.Sway, Halo = look.Halo, HaloY = look.HaloY, HaloK = look.HaloK, Rise = look.Rise, Drift = look.Drift, Spore = look.Spore, SporeA = look.SporeA, SporeChance = look.SporeChance, SporeAdds = look.Adds ? 1 : 0, Phase = ea * .01f, Rect = L.Box(at, shape.Radius, half), Soil = look.Soil, SoilA = look.SoilA, R = shape.Radius, EdgeA = ea / 100f, EdgeB = eb / 100f, Side = t.Side, Tall = how, Rime = look.Rime };
            }
        }
        finally { clumpF.Close(c); walkF.Close(c); }
        if (tiles > 1) Array.Sort(keys, order, 0, tiles); anyGlow = tiles > 0;
    }
    /// <summary>The ground below, onto the scene itself, before shadows and rings.</summary>
    public void PaintSoil(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, ID3D11RasterizerState* flat, ID3D11DepthStencilState* off, ID3D11BlendState* mix)
    {
        if (shown == 0 || depth == null) return; c->IASetInputLayout(null); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLESTRIP); c->VSSetShader(soilVs, null, 0); c->PSSetShader(soilPs, null, 0); c->RSSetState(flat); c->OMSetBlendState(mix, null, ~0u); c->OMSetDepthStencilState(off, 0);
        for (int i = 0; i < shown; i++) { Views(c, depth, clumpF.V, kept[slots[i]]!.HeightsV); c->Draw(4, 0); }
    }
    /// <summary>The plants, into our own picture and its depth, the nearest tiles first.</summary>
    public void PaintPlants(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, ID3D11RasterizerState* flat, ID3D11DepthStencilState* write, ID3D11BlendState* set)
    {
        if (tiles == 0) return; Views(c, depth, clumpF.V, walkF.V); c->IASetInputLayout(plantL); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->VSSetShader(plantVs, null, 0); c->PSSetShader(plantPs, null, 0); c->RSSetState(flat); c->OMSetBlendState(set, null, ~0u); c->OMSetDepthStencilState(write, 0); c->IASetIndexBuffer(corners, DXGI_FORMAT.DXGI_FORMAT_R16_UINT, 0);
        int bound = -1; for (int i = 0; i < tiles; i++) { int k = order[i], slot = first[k] >> 16; var p = kept[slot]!; ref var q = ref p.Tiles[first[k] & 0xFFFF]; if (bound != slot) { Bind(c, p); bound = slot; } ref var m = ref pieces[ThicketShapes.At((int)p.Shape.Kind, q.Layer, many[k] >> 28)]; c->DrawIndexedInstanced((uint)m.Count, (uint)(many[k] & 0xFFFFFFF), (uint)m.First, m.Base, (uint)q.At); }
    }
    /// <summary>Light around seed heads and what drifts off them, after everything solid. Every other plant is enough.</summary>
    public void PaintGlow(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, ID3D11RasterizerState* flat, ID3D11DepthStencilState* test, ID3D11BlendState* over)
    {
        if (!anyGlow) return; Views(c, depth, clumpF.V, walkF.V); c->IASetInputLayout(glowL); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->VSSetShader(glowVs, null, 0); c->PSSetShader(glowPs, null, 0); c->RSSetState(flat); c->OMSetBlendState(over, null, ~0u); c->OMSetDepthStencilState(test, 0);
        int bound = -1; for (int i = tiles - 1; i >= 0; i--) { int k = order[i], slot = first[k] >> 16; var p = kept[slot]!; ref var q = ref p.Tiles[first[k] & 0xFFFF]; if (q.Layer == 0) continue; if (bound != slot) { Bind(c, p); bound = slot; } c->DrawInstanced(12, (uint)((many[k] & 0xFFFFFFF) + 1) / 2, 0, (uint)q.At); }
    }
    void Bind(ID3D11DeviceContext* c, Patch p) { var v = stackalloc ID3D11Buffer*[2]; v[0] = leaves; v[1] = p.Stands; var a = stackalloc uint[4]; a[0] = (uint)sizeof(Leaf); a[1] = (uint)sizeof(Stand); a[2] = a[3] = 0; c->IASetVertexBuffers(0, 2, v, a, a + 2); }
    static void Views(ID3D11DeviceContext* c, ID3D11ShaderResourceView* a, ID3D11ShaderResourceView* b, ID3D11ShaderResourceView* d) { var v = stackalloc ID3D11ShaderResourceView*[3]; v[0] = a; v[1] = b; v[2] = d; c->VSSetShaderResources(0, 3, v); c->PSSetShaderResources(0, 3, v); }
    public void Dispose()
    {
        for (int i = 0; i < Room; i++) { kept[i]?.Free(); kept[i] = null; } clumpF.Free(); walkF.Free(); Gpu.Free(ref leaves); Gpu.Free(ref corners); Gpu.Free(ref plantVs); Gpu.Free(ref glowVs); Gpu.Free(ref soilVs); Gpu.Free(ref plantPs); Gpu.Free(ref glowPs); Gpu.Free(ref soilPs); Gpu.Free(ref plantL); Gpu.Free(ref glowL); Gpu.Free(ref dev); shown = tiles = 0;
    }
}
