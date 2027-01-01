using System.Diagnostics; using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

/// <summary>
/// Draws thickets for WorldRenderer: the ground below straight onto the scene, the plants among the kith, then what glows. What is planted is worked out once for each thicket, by ThicketGarden on a worker thread, and kept on the card. Every frame only says where it is, how the wind blows and who walks there.
/// Nothing may be seen to change with distance. Every plant works out its own detail in the shader: each level's shape turns into the next one's before it takes over, plants that are no longer needed shrink one by one while the others grow wider, and no leaf gets thinner than a pixel. This class only picks which tiles and levels can matter at all.
/// Should anything go wrong here, thickets stay away and everything else is drawn as ever.
/// </summary>
sealed unsafe partial class ThicketPainter : IDisposable
{
    /// <summary>0 low, 1 normal, 2 high: how dense thickets are, how fine, and from how far they are seen. May be changed at any time.</summary>
    public static int Detail { get => Lavish.Level; set => Lavish.Level = value; }
    /// <summary>From how far plants are seen at the normal and the highest detail. They sink into the haze over the last stretch.</summary>
    public const float Seen = 222, SeenMost = 240;
    static readonly (float Dense, float Fine, float Far)[] details = [(.42f, .72f, 150), (.72f, 1, Seen), (1, 1.3f, SeenMost)];

    [StructLayout(LayoutKind.Sequential)] struct Clump
    {
        public Vector3 At; public float Alpha; public Vector3 StirAt; public float Stir; public uint WalkAt, WalkN; public float Sway, Fine; public Vector4 Halo; public float HaloY, HaloK, Rise, Drift; public Vector4 Spore; public float SporeA, SporeChance, SporeAdds, Phase; public Vector4 Rect;
        public Vector3 Soil; public float SoilA; public Vector3 Mean; public float Dense; public Vector2 World; public float Far, Tall; public float R, EdgeA, EdgeB, Side; public Vector3 Dry; public float Rime; public Vector3 From; public float Height; public float Instead, Grow, Stretch, Body;
    }
    [StructLayout(LayoutKind.Sequential)] struct Foot { public Vector3 At; public float R, Push, Dark, Press, Small; }
    struct Print { public Vector3 At; public float R, Last; }
    /// <summary>What is kept for one thicket.</summary>
    sealed class Patch { public Thicket Shape = null!; public float[] Ground = []; public ID3D11Buffer* Stands, Heights; public ID3D11ShaderResourceView* HeightsV; public ThicketTile[] Tiles = [], Wide = []; public Vector3 Mid; public float Low, High; public long Used; public void Free() { Gpu.Free(ref HeightsV); Gpu.Free(ref Heights); Gpu.Free(ref Stands); } }
    struct Call { public int Slot, At, N, Piece; public bool Glows; }
    /// <summary>How a kind stands and shines. The plants themselves are in ThicketShapes. Grow and Stretch: how much larger and taller than it is made there the kind's own plant stands, so that it looks out of the tall grass. Part: how much lower the meadow's grass is in its drifts.</summary>
    readonly record struct Look(float Tall, float Sway, Vector3 Soil, Vector3 Dry, float Rime, Vector4 Halo, float HaloY, float HaloK, Vector4 Spore, float SporeA, float SporeChance, bool Adds, float Rise, float Drift, float Grow, float Stretch, float Part);
    static readonly Look[] looks =
    [
        new(.62f, 1.00f, new(.115f, .125f, .060f), new(.52f, .44f, .24f), 0, new(1, .60f, .22f, .17f), .84f, .057f, new(1, .80f, .44f, .016f), .8f, .07f, true, .9f, .30f, 1.25f, 1.48f, .24f), // lantern grass: seeds that drift up like sparks
        new(.78f, .70f, new(.110f, .120f, .085f), new(.56f, .50f, .34f), 0, new(.46f, .86f, .78f, .11f), .50f, .030f, new(.94f, .90f, .82f, .018f), .6f, .10f, false, .7f, .60f, 1.25f, 1.30f, .14f), // reeds: silk off the plumes
        new(.56f, .60f, new(.085f, .115f, .062f), new(.36f, .31f, .17f), 0, new(.38f, .88f, .70f, .19f), .50f, .040f, new(.56f, 1, .80f, .014f), .8f, .10f, true, .55f, .35f, 1.5f, 1.25f, .50f), // glowing fern: spores
        new(.56f, .45f, new(.115f, .080f, .060f), new(.46f, .33f, .20f), .25f, new(1, .42f, .14f, .14f), .62f, .033f, new(1, .56f, .20f, .013f), .9f, .12f, true, 1.1f, .25f, 1.5f, 1.42f, .46f), // ember brush: sparks
        new(.44f, .60f, new(.310f, .350f, .350f), new(.58f, .57f, .50f), 1, new(.62f, .82f, 1, .15f), .50f, .033f, new(.90f, .95f, 1, .014f), .8f, .20f, false, .5f, .45f, 1.5f, 1.45f, .55f), // frost bloom: rime
        new(.50f, .40f, new(.130f, .110f, .125f), new(.48f, .42f, .36f), .2f, new(.66f, .50f, .94f, .18f), .36f, .043f, new(.84f, .76f, 1, .013f), .8f, .07f, true, .4f, .20f, 1.7f, 1.45f, .54f), // crystal scrub: glints
        new(.50f, .75f, new(.070f, .095f, .060f), new(.42f, .39f, .24f), 0, new(.66f, .66f, 1, .17f), .66f, .033f, new(.86f, .90f, 1, .70f), .10f, .36f, false, .35f, .50f, 1.55f, 1.50f, .48f), // mist bells: mist
        new(.50f, .50f, new(.200f, .205f, .165f), new(.60f, .55f, .40f), .25f, new(.46f, .62f, 1, .14f), .60f, .030f, new(.86f, .92f, 1, .014f), .6f, .08f, false, .5f, .50f, 1.5f, 1.45f, .44f), // sea holly
    ];
    const int Room = 96, WalkMost = 48, Hands = 3; const float Spring = 4.5f;

    ID3D11Device* dev; ID3D11VertexShader* plantVs, glowVs, soilVs; ID3D11PixelShader* plantPs, glowPs, soilPs; ID3D11InputLayout* plantL, glowL; ID3D11Buffer* leaves, corners; readonly Piece[] pieces; readonly Vector3[] means;
    Feed clumpF = new((uint)sizeof(Clump)), walkF = new((uint)sizeof(Foot)); readonly Patch?[] kept = new Patch?[Room]; readonly int[] slots = new int[Room]; readonly bool[] bare = new bool[Room]; int shown, walkers;
    Call[] calls = new Call[512]; int[] order = new int[512]; float[] keys = new float[512]; int drawn; long ticks; bool anyGlow; readonly Print[] prints = new Print[256]; int printed; float printTime; readonly ThicketGarden?[] hands = new ThicketGarden?[Hands];

    /// <summary>Why no thickets are drawn. Null when all is well.</summary>
    public string? Problem { get; private set; }
    /// <summary>Thickets on screen the last time, and how many triangles and plants the card was asked to look at.</summary>
    public int Shown => shown; public long Triangles { get; private set; } public int Plants { get; private set; }
    /// <summary>How long working it all out took the last time, in milliseconds, and how many calls the plants need.</summary>
    public double Took { get; private set; } public int Calls => drawn;
    /// <summary>How far the meadow goes that WorldRenderer draws in this frame, or 0 when there is none: there its own grass is the body of every thicket on known land.</summary>
    public float Body; /// <summary>One pixel that says how bright the scene is against what we would make of it, as the meadow has learned it. May be null.</summary>
    public ID3D11ShaderResourceView* Air;
    /// <summary>How much lower the meadow's grass stands among a kind's own plants.</summary>
    public static float Part(ThicketKind k) => looks[(int)k & 7].Part;
    /// <summary>For tests: only the soil, no plants.</summary>
    public bool Bare;
    /// <summary>Thickets in the frame that are still being planted.</summary>
    public int Waiting { get; private set; }
    /// <summary>Thickets whose plants lie on the card, and how many can.</summary>
    public int Kept { get { int n = 0; foreach (var p in kept) if (p != null) n++; return n; } } public static int Most => Room;

    /// <summary>Slow, safe on a worker thread, throws on failure.</summary>
    public ThicketPainter(ID3D11Device* device)
    {
        dev = device; dev->AddRef(); var s = new ThicketShapes(); pieces = s.Pieces; means = s.Means; try
        {
            fixed (Leaf* v = CollectionsMarshal.AsSpan(s.V)) leaves = Gpu.Buffer(dev, (uint)(s.V.Count * sizeof(Leaf)), Gpu.Vertex, v); fixed (ushort* i = CollectionsMarshal.AsSpan(s.I)) corners = Gpu.Buffer(dev, (uint)s.I.Count * 2, Gpu.Index, i);
            (plantVs, plantL) = Vs(ThicketShaders.Plant, true); (glowVs, glowL) = Vs(ThicketShaders.Glow, false); var b = Gpu.Compile(ThicketShaders.Soil, "VS", "vs_5_0"); try { ID3D11VertexShader* x = null; Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &x), "CreateVertexShader"); soilVs = x; } finally { Gpu.Free(ref b); }
            plantPs = Ps(ThicketShaders.Plant); glowPs = Ps(ThicketShaders.Glow); soilPs = Ps(ThicketShaders.Soil);
            foreach (var t in new[] { typeof(ThicketPainter), typeof(ThicketGarden) }) foreach (var m in t.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)) System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(m.MethodHandle);
        }
        catch { Dispose(); throw; }
    }
    ID3D11PixelShader* Ps(string code) { var b = Gpu.Compile(code, "PS", "ps_5_0"); try { ID3D11PixelShader* s = null; Gpu.Check(dev->CreatePixelShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreatePixelShader"); return s; } finally { Gpu.Free(ref b); } }
    struct Pair { public ID3D11VertexShader* S; public ID3D11InputLayout* L; public readonly void Deconstruct(out ID3D11VertexShader* s, out ID3D11InputLayout* l) { s = S; l = L; } }
    Pair Vs(string code, bool shape)
    {
        var b = Gpu.Compile(code, "VS", "vs_5_0"); Pair p = default; try
        {
            ID3D11VertexShader* s = null; Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreateVertexShader"); p.S = s; ReadOnlySpan<byte> names = "P\0N\0C\0U\0W\0D\0A\0X\0Y\0Z\0T\0"u8; fixed (byte* n = names)
            {
                var e = stackalloc D3D11_INPUT_ELEMENT_DESC[11]; int k = 0; var at0 = (sbyte*)n; void Add(int i, DXGI_FORMAT f, uint at, uint slot) => e[k++] = new() { SemanticName = at0 + i * 2, Format = f, AlignedByteOffset = at, InputSlot = slot, InputSlotClass = slot == 1 ? D3D11_INPUT_CLASSIFICATION.D3D11_INPUT_PER_INSTANCE_DATA : D3D11_INPUT_CLASSIFICATION.D3D11_INPUT_PER_VERTEX_DATA, InstanceDataStepRate = slot }; const DXGI_FORMAT F3 = DXGI_FORMAT.DXGI_FORMAT_R32G32B32_FLOAT, H4 = DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_FLOAT;
                if (shape) { Add(0, F3, 0, 0); Add(1, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_SNORM, 12, 0); Add(2, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM, 16, 0); Add(3, H4, 20, 0); Add(4, H4, 28, 0); Add(5, H4, 36, 0); } Add(6, F3, 0, 1); Add(7, H4, 12, 1); Add(8, H4, 20, 1); Add(9, H4, 28, 1); Add(10, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM, 36, 1); ID3D11InputLayout* l = null; Gpu.Check(dev->CreateInputLayout(e, (uint)k, b->GetBufferPointer(), b->GetBufferSize(), &l), "CreateInputLayout"); p.L = l; return p;
            }
        }
        catch { Gpu.Free(ref p.S); throw; } finally { Gpu.Free(ref b); }
    }

    // --- Planting: once for each thicket. The garden does the work, this puts it on the card ---
    static bool Sound(in ThicketDraw t) => t.Shape is { } s && t.Ground is { } g && t.Side >= 2 && t.Side <= 512 && g.Length >= t.Side * t.Side && float.IsFinite(s.X + s.Z + s.Radius) && s.Radius is > .2f and < 60 && (uint)s.Kind < ThicketShapes.Kinds;
    static bool Same(Patch p, in ThicketDraw t) => ReferenceEquals(p.Ground, t.Ground) && p.Shape == t.Shape;
    int Have(in ThicketDraw t) { for (int i = 0; i < Room; i++) if (kept[i] is { } p && Same(p, t)) { p.Used = ticks; return i; } return -1; }
    /// <summary>Puts a finished garden on the card, in place of the thicket nobody has asked for longest. False when every place is in use.</summary>
    bool Settle(ThicketGarden g)
    {
        int free = -1, old = -1; for (int i = 0; i < Room; i++) { var q = kept[i]; if (q == null) { free = i; break; } if (q.Used < ticks - 1 && (old < 0 || q.Used < kept[old]!.Used)) old = i; } if (free < 0) { if (old < 0) return false; kept[old]!.Free(); kept[old] = null; free = old; }
        var p = new Patch { Shape = g.Shape, Ground = g.Ground, Low = g.Low, High = g.High, Mid = g.Mid, Used = ticks, Tiles = g.Tiles, Wide = g.Wide }; int side = g.Side; try
        {
            if (g.Count > 0)
            {
                for (int i = 0; i < g.Count; i++) g.Stands[i].Slot = (Half)(free + ((float)g.Stands[i].Slot % 1)); fixed (ThicketStand* q = g.Stands) p.Stands = Gpu.Buffer(dev, (uint)(g.Count * sizeof(ThicketStand)), Gpu.Vertex, q); var heights = new float[side * side + 1]; heights[0] = free; for (int i = 0; i < side * side; i++) heights[i + 1] = float.IsFinite(g.Ground[i]) ? g.Ground[i] - p.Mid.Y : 1e6f;
                fixed (float* q = heights) p.Heights = Gpu.Buffer(dev, (uint)heights.Length * 4, Gpu.Shader, q, 4); ID3D11ShaderResourceView* sv = null; Gpu.Check(dev->CreateShaderResourceView((ID3D11Resource*)p.Heights, null, &sv), "CreateShaderResourceView"); p.HeightsV = sv;
            }
            kept[free] = p; return true;
        }
        catch { p.Free(); throw; }
    }
    /// <summary>Takes finished gardens in, as many as fit into a good half millisecond, and sends the hands that are free to the nearest thickets that still have none.</summary>
    void Tend(Span<ThicketDraw> all, Vector3 eye)
    {
        long late = Stopwatch.GetTimestamp() + Stopwatch.Frequency / 1700; foreach (ref var t in all) if (Sound(t) && Have(t) < 0) Waiting++; if (Waiting == 0) { foreach (var h in hands) if (h is { State: ThicketGarden.Is.Done }) h.State = ThicketGarden.Is.Idle; return; }
        for (int i = 0; i < Hands; i++)
        {
            var h = hands[i]; if (h is { State: ThicketGarden.Is.Busy }) continue; if (h is { State: ThicketGarden.Is.Done }) { if (Stopwatch.GetTimestamp() > late) continue; if (h.Fault is { } why) throw new InvalidOperationException(why); bool wanted = false; foreach (ref var t in all) if (Sound(t) && ReferenceEquals(t.Ground, h.Ground) && t.Shape == h.Shape) { wanted = Have(t) < 0; break; } h.State = ThicketGarden.Is.Idle; if (wanted && Settle(h)) Waiting--; }
            int best = -1; float by = float.MaxValue; for (int k = 0; k < all.Length; k++) { ref var t = ref all[k]; if (!Sound(t)) continue; float dx = t.Shape.X - eye.X, dz = t.Shape.Z - eye.Z, d = dx * dx + dz * dz; if (d >= by || Have(t) >= 0) continue; bool taken = false; foreach (var o in hands) taken |= o is { State: not ThicketGarden.Is.Idle } && ReferenceEquals(o.Ground, t.Ground) && o.Shape == t.Shape; if (!taken) { best = k; by = d; } }
            if (best < 0) continue; h = hands[i] ??= new ThicketGarden(); h.Set(all[best]); ThreadPool.UnsafeQueueUserWorkItem(static g => g.Run(), h, false);
        }
    }
    /// <summary>Plants all of a frame's thickets right away, for when there is time to spare.</summary>
    public void Ready(WorldFrame f) { if (Problem != null) return; ticks++; ThicketGarden? g = null; try { foreach (ref var t in CollectionsMarshal.AsSpan(f.Thickets)) if (Sound(t) && Have(t) < 0) { g ??= new(); g.Set(t); g.Run(); if (g.Fault is { } why) throw new InvalidOperationException(why); Settle(g); } } catch (Exception e) { Problem = e.Message; } }
    /// <summary>Lets go of thickets nobody has asked for in a while.</summary>
    void Sweep(int after) { for (int i = 0; i < Room; i++) if (kept[i] is { } p && ticks - p.Used > after) { p.Free(); kept[i] = null; } }
    /// <summary>For frames with nothing in them at all.</summary>
    public void Idle() { ticks++; Sweep(600); shown = drawn = 0; }

    // --- Every frame ---
    // These two stand in the shader as well, under the same names: change both.
    /// <summary>How many of the plants are left where a yalm covers this many pixels.</summary>
    static float Keep(float px) => Math.Clamp(MathF.Sqrt(MathF.Min(1, px / 230)), .16f, 1);
    /// <summary>Which level of detail a plant has where a yalm covers this many pixels, and behind the point how far it has turned into the next.</summary>
    static float Level(float px) => Math.Clamp(MathF.Log2(820 / px) * .69f, 0, 3.99f);
    /// <summary>The size at which the first plants come to this level.</summary>
    static float Start(int level) => 820 * MathF.Pow(2, -(level - .13f) / .69f);
    /// <summary>Everybody leaves a track that stands up again after a while.</summary>
    void Tread(WorldFrame f)
    {
        float now = f.Time; if (now < printTime - 3590) { /* the clock has started again */ for (int i = 0; i < printed; i++) prints[i].Last -= 3600; printTime -= 3600; } if (now < printTime - .5f || now > printTime + 20) printed = 0; printTime = now; for (int i = 0; i < printed;) if (now - prints[i].Last > Spring) prints[i] = prints[--printed]; else i++;
        foreach (ref var w in CollectionsMarshal.AsSpan(f.Walkers))
        {
            if (!float.IsFinite(w.X + w.Y + w.Z + w.W) || w.W <= 0) continue; var at = new Vector3(w.X, w.Y, w.Z); float r = Math.Min(w.W, 4), apart = MathF.Max(.5f, r * 1.1f); int near = -1, old = 0; for (int i = 0; i < printed; i++) { if (Vector3.DistanceSquared(prints[i].At, at) < apart * apart) { near = i; break; } if (prints[i].Last < prints[old].Last) old = i; }
            if (near < 0) { near = printed < prints.Length ? printed++ : old; prints[near].At = at; } prints[near].R = r; prints[near].Last = now;
        }
    }
    /// <summary>Works out what to draw. Widens lo-hi by where it will show. `scale`: pixels a yalm covers at a distance of one.</summary>
    public void Fill(ID3D11DeviceContext* c, in Lens L, Vector3 eye, WorldFrame f, float scale, ref Vector2 lo, ref Vector2 hi)
    {
        ticks++; shown = drawn = walkers = Waiting = Plants = 0; Triangles = 0; anyGlow = false; if (Problem != null) return; if ((ticks & 63) == 0) Sweep(600); if (f.Thickets.Count == 0) return;
        long was = Stopwatch.GetTimestamp(); try { Choose(c, L, eye, f, scale, ref lo, ref hi); } catch (Exception e) { Problem = e.Message; shown = drawn = 0; anyGlow = false; } Took = Stopwatch.GetElapsedTime(was).TotalMilliseconds;
    }
    void Choose(ID3D11DeviceContext* c, in Lens L, Vector3 eye, WorldFrame f, float scale, ref Vector2 lo, ref Vector2 hi)
    {
        var all = CollectionsMarshal.AsSpan(f.Thickets); var walk = CollectionsMarshal.AsSpan(f.Walkers); var how = details[Math.Clamp(Detail, 0, 2)]; scale *= how.Fine; Tend(all, eye); Tread(f); var to = (Clump*)clumpF.Open(dev, c, Room); Foot* feet; try { feet = (Foot*)walkF.Open(dev, c, Room * WalkMost); } catch { clumpF.Close(c); throw; }
        try
        {
            foreach (ref var t in all)
            {
                if (shown >= Room || !Sound(t) || !(t.Alpha > .004f)) continue; int slot = Have(t); if (slot < 0) continue; var p = kept[slot]!; if (p.Tiles.Length == 0) continue; bool twice = false; for (int i = 0; i < shown; i++) twice |= slots[i] == slot; if (twice) continue; // the same one handed over two times
                float high = float.IsFinite(t.Height) ? Math.Clamp(t.Height, .1f, 1) : 1, lie = 1 - high; var shape = p.Shape; var at = p.Mid - eye; float wide0 = shape.Radius + ThicketGarden.Over; float half = (p.High - p.Low) / 2 + 1.1f; Vector2 a = new(9), z = new(-9); L.Bound(at + new Vector3(0, .5f, 0), MathF.Sqrt(wide0 * wide0 + half * half) + .5f + lie, ref a, ref z); if (!(z.X > -1 && z.Y > -1 && a.X < 1 && a.Y < 1)) continue;
                var look = looks[(int)shape.Kind]; float reach0 = MathF.Sqrt(wide0 * wide0 + half * half), near = MathF.Max(.5f, at.Length() - reach0); if (near > how.Far || scale / near < 3) continue; bool body = Body > 0 && t.Land != null; float standIn = body ? Math.Clamp((near + reach0 - Body * .74f) / (Body * .2f), 0, 1) : 1; int from = walkers;
                void Step(Vector3 w, float r, float push, float dark, float press = 0, float small = 0) { float dx = w.X - shape.X, dz = w.Z - shape.Z, reach = shape.Radius + 2.5f; if (walkers - from < WalkMost && dx * dx + dz * dz < reach * reach) feet[walkers++] = new() { At = w - eye, R = r, Push = push, Dark = dark, Press = press, Small = small }; }
                foreach (ref var b in CollectionsMarshal.AsSpan(f.Bare)) if (float.IsFinite(b.X + b.Y + b.Z + b.W) && b.W > 0) Step(new(b.X, b.Y, b.Z), MathF.Min(b.W, 12), .8f, 0, 1.25f); /* what the server has put there has room, as in the meadow */ foreach (ref var k in CollectionsMarshal.AsSpan(f.Kith)) if (k.Alpha > .3f && k.Radius is > 0 and < 2 && float.IsFinite(k.Centre.X + k.Centre.Y + k.Centre.Z))
                    {   // Round a small kith it is low, and on the way from there to the eye as well, as MeadowTread does it in the grass
                        float tall = k.Radius / 1.1f, press = Math.Clamp(1.15f - .45f * tall, 0, 1); if (press <= 0) continue; var foot = k.Centre - new Vector3(0, tall / 2, 0); var back = new Vector3(eye.X - foot.X, 0, eye.Z - foot.Z); float far1 = MathF.Max(.5f, back.Length()); back /= far1; Step(foot, tall * .6f + .3f, .5f, 0, press, MathF.Min(1, press * 1.2f)); for (int n = 1; n <= 4 && n * .9f < far1; n++) Step(foot + back * (tall * .4f + n * .9f), tall * .4f + .6f, .1f, 0, press * (1 - .17f * n), press * (1.1f - .17f * n));
                    } /* round a small kith it is low */ foreach (ref var w in walk) if (float.IsFinite(w.X + w.Y + w.Z + w.W)) Step(new(w.X, w.Y, w.Z), Math.Clamp(w.W, 0, 4), 1, 1, lie); // What somebody has trodden down lies flat for a moment and then rises, the oldest part of the track first. When there is no room for all, the oldest go.
                for (int pass = 0; pass < 2; pass++) for (int i = 0; i < printed; i++) { float age = f.Time - prints[i].Last, x = Math.Clamp((age / Spring - .12f) / .88f, 0, 1), flat = Math.Clamp(age / .3f, 0, 1) * (1 - x * x * (3 - 2 * x)); if (age < Spring / 2 == (pass == 0) && flat > .003f) Step(prints[i].At, prints[i].R, flat * 1.25f, flat * .5f, flat); }
                // Far enough away the whole thicket is one or two calls: fewer plants, already sorted by who stays longest.
                bool wide = Keep(scale / near) * how.Dense * 1.16f < ThicketGarden.WideShare; float share = wide ? 1 / ThicketGarden.WideShare : 1; var tiles = wide ? p.Wide : p.Tiles; for (int i = 0; i < tiles.Length; i++)
                {
                    ref var q = ref tiles[i]; if (q.Layer > 2 && standIn <= 0) continue; int layer = q.Layer > 2 ? 4 - q.Layer : q.Layer; var mid = at + q.Mid; Vector2 ta = new(9), tb = new(-9); L.Bound(mid, q.R + lie, ref ta, ref tb); if (!(tb.X > -1 && tb.Y > -1 && ta.X < 1 && ta.Y < 1)) continue; float d = (mid - new Vector3(0, ThicketTile.High, 0)).Length(), d0 = MathF.Max(.1f, d - q.Roots), px = scale / d0; if (d0 > how.Far || layer == 0 && px < 34) continue;
                    int Many(float px, in ThicketTile q, float alpha) => Math.Min(q.N, (int)(q.N * MathF.Min(1, MathF.Min(Keep(px) * how.Dense * 1.16f, alpha * 1.3f) * share)) + 1 + (wide ? q.N / 24 : 0)); int n = Many(px, q, t.Alpha); lo = Vector2.Min(lo, ta); hi = Vector2.Max(hi, tb); int l0 = (int)MathF.Max(0, Level(px) - .13f), l1 = (int)MathF.Min(3, Level(scale / (d + q.Roots)) + .13f); Plants += n;
                    for (int l = l0; l <= l1; l++)
                    {
                        if (l > l0) n = Math.Min(n, Many(Start(l), q, t.Alpha)); // who is drawn this coarsely is at least so far away
                        if (drawn == order.Length) { int more = drawn * 2; Array.Resize(ref order, more); Array.Resize(ref calls, more); Array.Resize(ref keys, more); }
                        int piece = ThicketShapes.At((int)shape.Kind, layer, l); if (pieces[piece].Count == 0) continue; keys[drawn] = d0 + l * .01f; calls[drawn] = new() { Slot = slot, At = q.At, N = n, Piece = piece, Glows = l == l0 && q.Layer == 2 }; order[drawn] = drawn; drawn++; Triangles += pieces[piece].Count / 3 * (long)n;
                    }
                }
                /* its own sward is lower than the meadow's grass is there */ float grow = body ? look.Grow : 1 + (look.Grow - 1) * .7f, stretch = body ? look.Stretch : 1 + (look.Stretch - 1) * .4f; uint ea = shape.Seed % 628, eb = shape.Seed / 628 % 628; bare[shown] = t.Land is { Barren: true } || standIn > 0; slots[shown++] = slot; bool stirs = t.Stir > 0 && float.IsFinite(t.Stir + t.At.X + t.At.Z);
                to[slot] = new Clump { At = at, Alpha = Math.Min(1, t.Alpha), StirAt = stirs ? t.At - eye : default, Stir = stirs ? Math.Min(1, t.Stir) : 0, WalkAt = (uint)from, WalkN = (uint)(walkers - from), Sway = look.Sway, Fine = how.Fine, Halo = look.Halo, HaloY = look.HaloY * grow * stretch, HaloK = look.HaloK, Rise = look.Rise, Drift = look.Drift, Spore = look.Spore, SporeA = look.SporeA, SporeChance = look.SporeChance, SporeAdds = look.Adds ? 1 : 0, Phase = ea * .01f, Rect = L.Box(at, shape.Radius, half), Soil = look.Soil, SoilA = .55f * (t.Land is { Barren: true } ? 1 : standIn), Mean = means[(int)shape.Kind], Dense = how.Dense, World = new(p.Mid.X, p.Mid.Z), Far = how.Far, Tall = look.Tall * 1.7f, R = shape.Radius, EdgeA = ea / 100f, EdgeB = eb / 100f, Side = t.Side, Dry = look.Dry, Rime = look.Rime, From = float.IsFinite(t.From.X + t.From.Y + t.From.Z) ? t.From - eye : at, Height = high, Instead = standIn, Grow = grow, Stretch = stretch, Body = body ? 1 : 0 };
            }
        }
        finally { clumpF.Close(c); walkF.Close(c); }
        if (drawn > 1) Array.Sort(keys, order, 0, drawn); anyGlow = drawn > 0;
    }
    /// <summary>The ground below, onto the scene itself, before shadows and rings.</summary>
    public void PaintSoil(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, ID3D11RasterizerState* flat, ID3D11DepthStencilState* off, ID3D11BlendState* mix)
    {
        if (shown == 0 || depth == null) return; c->IASetInputLayout(null); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLESTRIP); c->VSSetShader(soilVs, null, 0); c->PSSetShader(soilPs, null, 0); c->RSSetState(flat); c->OMSetBlendState(mix, null, ~0u); c->OMSetDepthStencilState(off, 0); var feet = walkF.V; c->PSSetShaderResources(3, 1, &feet);
        for (int i = 0; i < shown; i++) if (bare[i]) { Views(c, depth, clumpF.V, kept[slots[i]]!.HeightsV); c->Draw(4, 0); }
    }
    /// <summary>The plants, into our own picture and its depth, the nearest tiles first.</summary>
    public void PaintPlants(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, ID3D11RasterizerState* flat, ID3D11DepthStencilState* write, ID3D11BlendState* set)
    {
        if (drawn == 0 || Bare) return; Views(c, depth, clumpF.V, walkF.V); var air = Air; c->VSSetShaderResources(3, 1, &air); c->IASetInputLayout(plantL); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->VSSetShader(Stirs ? stirVs : plantVs, null, 0); c->PSSetShader(Stirs ? stirPs : plantPs, null, 0); c->RSSetState(flat); c->OMSetBlendState(set, null, ~0u); c->OMSetDepthStencilState(write, 0); c->IASetIndexBuffer(corners, DXGI_FORMAT.DXGI_FORMAT_R16_UINT, 0);
        int bound = -1; for (int i = 0; i < drawn; i++) { ref var q = ref calls[order[i]]; if (bound != q.Slot) { Bind(c, kept[q.Slot]!); bound = q.Slot; } ref var m = ref pieces[q.Piece]; c->DrawIndexedInstanced((uint)m.Count, (uint)q.N, (uint)m.First, m.Base, (uint)q.At); }
        air = null; c->VSSetShaderResources(3, 1, &air);
    }
    /// <summary>Light around seed heads and what drifts off them, after everything solid. Every other plant is enough.</summary>
    public void PaintGlow(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, ID3D11RasterizerState* flat, ID3D11DepthStencilState* test, ID3D11BlendState* over)
    {
        if (!anyGlow || Bare) return; Views(c, depth, clumpF.V, walkF.V); c->IASetInputLayout(glowL); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->VSSetShader(glowVs, null, 0); c->PSSetShader(glowPs, null, 0); c->RSSetState(flat); c->OMSetBlendState(over, null, ~0u); c->OMSetDepthStencilState(test, 0);
        int bound = -1; for (int i = drawn - 1; i >= 0; i--) { ref var q = ref calls[order[i]]; if (!q.Glows) continue; if (bound != q.Slot) { Bind(c, kept[q.Slot]!); bound = q.Slot; } c->DrawInstanced(12, (uint)(q.N + 1) / 2, 0, (uint)q.At); }
    }
    void Bind(ID3D11DeviceContext* c, Patch p) { var v = stackalloc ID3D11Buffer*[2]; v[0] = leaves; v[1] = p.Stands; var a = stackalloc uint[4]; a[0] = (uint)sizeof(Leaf); a[1] = (uint)sizeof(ThicketStand); a[2] = a[3] = 0; c->IASetVertexBuffers(0, 2, v, a, a + 2); }
    static void Views(ID3D11DeviceContext* c, ID3D11ShaderResourceView* a, ID3D11ShaderResourceView* b, ID3D11ShaderResourceView* d) { var v = stackalloc ID3D11ShaderResourceView*[3]; v[0] = a; v[1] = b; v[2] = d; c->VSSetShaderResources(0, 3, v); c->PSSetShaderResources(0, 3, v); }
    public void Dispose()
    {
        FreeStirs();         for (int i = 0; i < Room; i++) { kept[i]?.Free(); kept[i] = null; } clumpF.Free(); walkF.Free(); Gpu.Free(ref leaves); Gpu.Free(ref corners); Gpu.Free(ref plantVs); Gpu.Free(ref glowVs); Gpu.Free(ref soilVs); Gpu.Free(ref plantPs); Gpu.Free(ref glowPs); Gpu.Free(ref soilPs); Gpu.Free(ref plantL); Gpu.Free(ref glowL); Gpu.Free(ref dev); shown = drawn = 0;
    }
}
