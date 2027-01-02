using System.Diagnostics; using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core.Models; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows; using static TerraFX.Interop.DirectX.DXGI_FORMAT;
namespace Kithlight.Render;

/// <summary>
/// Draws sculpted kith for WorldRenderer: bodies in one piece that bend on the graphics card, in three levels of detail that melt into one another, with layers of hair on those near by and a shadow of their own, thrown on themselves and on the ground.
/// Should it fail to start, WorldRenderer draws these kith the old way, from stiff parts.
/// </summary>
sealed unsafe partial class SkinPainter : IDisposable
{
    [StructLayout(LayoutKind.Sequential)] struct Beast { public float Alpha, Flash, Dim, Time; public Vector3 FlashC; public float InvH, Prismatic, Elder, From, To; public uint Parts; public int Tile; public float Fur, Layers; public Vector4 Ball; public float Small, P0, P1, P2; }
    [StructLayout(LayoutKind.Sequential)] struct Square { public Vector4 Ball; public uint Parts, P0, P1, P2; }
    [StructLayout(LayoutKind.Sequential)] struct Fall { public Vector4 Rect, Ball; public Vector3 At; public float Alpha, Reach, Tall; public int Tile; public float Pad; }
    [StructLayout(LayoutKind.Sequential)] struct Foot { public Vector2 From, At; public float Size, W, P0, P1; }
    static readonly float[] Lengths = [0, .0025f, .004f, .0065f, .010f, .016f, .025f];
    struct Level { public ID3D11Buffer* V, I; public uint Count; }
    sealed class Shape { public readonly Level[] L = new Level[3]; public int Levels; public ID3D11Buffer* HairI; public uint HairCount; public readonly uint[] Longer = new uint[Lengths.Length]; /* corners whose hair is at least that long: they come first */ public float Hair; public int Id; public long Used; public void Free() { for (int i = 0; i < 3; i++) { Gpu.Free(ref L[i].V); Gpu.Free(ref L[i].I); } Gpu.Free(ref HairI); } }
    /// <summary>One call to draw: a level of somebody, or two of them while one gives way to the other.</summary>
    struct Job { public Shape S; public int Level; public Beast B; public float Key; public uint Hairs; public bool Solid; }
    const int Tiles = 16, Sheet = 2048, Most = 1024; const float NearSize = 230, FarSize = 54; int[] byAway = new int[128]; float[] away_ = new float[128];

    ID3D11Device* dev; ID3D11VertexShader* bodyVs, hairVs, sunVs, groundVs; ID3D11PixelShader* bodyPs, hairPs, groundPs; ID3D11InputLayout* bodyL, hairL, sunL; ID3D11Buffer* numbers; ID3D11Texture3D* grain; ID3D11ShaderResourceView* grainV, castV; ID3D11Texture2D* cast; ID3D11DepthStencilView* castD; ID3D11SamplerState* wrap, compare; ID3D11DepthStencilState* sunZ; ID3D11RasterizerState* sunR;
    ID3D11VertexShader* wholeVs; ID3D11PixelShader* underPs; ID3D11Texture2D* under, ground; ID3D11RenderTargetView* underR; ID3D11ShaderResourceView* underV, groundV; DXGI_FORMAT groundF; bool noShade; readonly Vector4[] feet = new Vector4[Tiles]; Feed footF = new((uint)sizeof(Foot)); const int Patch_ = 64;
    ID3D11PixelShader* openPs; ID3D11Texture2D* open, picture; ID3D11RenderTargetView* openR; ID3D11ShaderResourceView* openV, pictureV; DXGI_FORMAT pictureF; uint pictureW, pictureH; readonly Vector4[] spots = new Vector4[Tiles]; Feed spotF = new(16); Vector2 lowest, highest, wideLow, wideHigh;
    Feed beastF = new((uint)sizeof(Beast)), partF = new(48), squareF = new((uint)sizeof(Square)), fallF = new((uint)sizeof(Fall)); readonly Dictionary<KithSkin, Shape> shapes = new(ReferenceEqualityComparer.Instance); long ticks; int nextId;
    Job[] jobs = new Job[128]; int[] order = new int[128]; float[] keys = new float[128]; int count, solid, squares, falls; readonly (int Kith, float Away)[] closest = new (int, float)[Tiles]; readonly Shape[] sunShape = new Shape[Tiles]; Seen[] seen = new Seen[128]; readonly Dictionary<int, float> patch = new();
    struct Seen { public int Kith; public Shape S; public Vector3 Mid; public float R, Away, Size, Scale; public uint Parts, Was; public int Tile; }

    /// <summary>Kith drawn the last time, how many were left for the next frames because their shapes were not ready, and how many triangles it took.</summary>
    public int Shown { get; private set; } public int Waiting { get; private set; } public long Triangles { get; private set; }
    /// <summary>0 low, 1 normal, 2 high: the player's choice. How far fine levels reach, how many throw shadows of their own, and how much hair is grown.</summary>
    public static int Quality { get => Lavish.Level; set => Lavish.Level = value; } readonly record struct Means(float Fine, int Shadows, float Reach, float HairReach, int Hair, int Layers); static readonly Means[] means = [new(.70f, 4, 22, 9, 0, 0) /* no hair at all */, new(1, 10, 36, 15, 260_000, 10), new(1.35f, 16, 46, 20, 600_000, 14)];
    /// <summary>For tests: more or less of it.</summary>
    public float Detail = 1; /// <summary>What the last frame took: calls, layers of hair, kith with hair and with shadows, and milliseconds of processor time to work out and to hand over.</summary>
    public int Calls { get; private set; } public int HairLayers { get; private set; } public int Haired { get; private set; } public int Shadowed => squares; public double TookFill { get; private set; } public double TookPaint { get; private set; }
    /// <summary>Shadows they throw can be left out.</summary>
    public bool Shadows = true; /// <summary>And so can hair, to see what it adds.</summary>
    public bool Fur = true; /// <summary>Whether the scene's own picture is asked where there is shade already. Drawing apart never can.</summary>
    public bool AsksScene = true;

    /// <summary>Slow, safe on a worker thread, throws on failure.</summary>
    public SkinPainter(ID3D11Device* device)
    {
        dev = device; dev->AddRef(); try
        {
            (bodyVs, bodyL) = Vs(SkinShaders.Body, null, 1); (hairVs, hairL) = Vs(SkinShaders.Body, "HAIR", 64); (sunVs, sunL) = Vs(SkinShaders.Sunward, null, 1); var g = Gpu.Compile(SkinShaders.Ground, "VS", "vs_5_0"); try { ID3D11VertexShader* x = null; Gpu.Check(dev->CreateVertexShader(g->GetBufferPointer(), g->GetBufferSize(), null, &x), "CreateVertexShader"); groundVs = x; } finally { Gpu.Free(ref g); }
            bodyPs = Ps(SkinShaders.Body); hairPs = Ps(SkinShaders.Body, "HAIR"); groundPs = Ps(SkinShaders.Ground); var n = new uint[Most]; for (int i = 0; i < n.Length; i++) n[i] = (uint)i; fixed (uint* p = n) numbers = Gpu.Buffer(dev, Most * 4, Gpu.Vertex, p); Noise();
            cast = Gpu.Texture(dev, Sheet, Sheet, DXGI_FORMAT_R32_TYPELESS, Gpu.Depth | Gpu.Shader); castV = Gpu.View(dev, cast, DXGI_FORMAT_R32_FLOAT); var dv = new D3D11_DEPTH_STENCIL_VIEW_DESC { Format = DXGI_FORMAT_D32_FLOAT, ViewDimension = D3D11_DSV_DIMENSION.D3D11_DSV_DIMENSION_TEXTURE2D }; ID3D11DepthStencilView* d = null; Gpu.Check(dev->CreateDepthStencilView((ID3D11Resource*)cast, &dv, &d), "CreateDepthStencilView"); castD = d;
            under = Gpu.Texture(dev, Tiles, 1, DXGI_FORMAT_R16_FLOAT, Gpu.Target | Gpu.Shader); underR = Gpu.TargetView(dev, under, DXGI_FORMAT_R16_FLOAT); underV = Gpu.View(dev, under, DXGI_FORMAT_R16_FLOAT); underPs = Ps(SkinShaders.Under); openPs = Ps(SkinShaders.Open); open = Gpu.Texture(dev, Tiles, 1, DXGI_FORMAT_R16_FLOAT, Gpu.Target | Gpu.Shader); openR = Gpu.TargetView(dev, open, DXGI_FORMAT_R16_FLOAT); openV = Gpu.View(dev, open, DXGI_FORMAT_R16_FLOAT); g = Gpu.Compile(SkinShaders.Under, "VS", "vs_5_0"); try { ID3D11VertexShader* x = null; Gpu.Check(dev->CreateVertexShader(g->GetBufferPointer(), g->GetBufferSize(), null, &x), "CreateVertexShader"); wholeVs = x; } finally { Gpu.Free(ref g); }
            wrap = Sampler(D3D11_FILTER.D3D11_FILTER_MIN_MAG_MIP_LINEAR, D3D11_TEXTURE_ADDRESS_MODE.D3D11_TEXTURE_ADDRESS_WRAP, D3D11_COMPARISON_FUNC.D3D11_COMPARISON_NEVER); compare = Sampler(D3D11_FILTER.D3D11_FILTER_COMPARISON_MIN_MAG_LINEAR_MIP_POINT, D3D11_TEXTURE_ADDRESS_MODE.D3D11_TEXTURE_ADDRESS_CLAMP, D3D11_COMPARISON_FUNC.D3D11_COMPARISON_LESS_EQUAL);
            var zd = new D3D11_DEPTH_STENCIL_DESC { DepthEnable = true, DepthWriteMask = D3D11_DEPTH_WRITE_MASK.D3D11_DEPTH_WRITE_MASK_ALL, DepthFunc = D3D11_COMPARISON_FUNC.D3D11_COMPARISON_LESS }; zd.FrontFace = zd.BackFace = new() { StencilFailOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilDepthFailOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilPassOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilFunc = D3D11_COMPARISON_FUNC.D3D11_COMPARISON_ALWAYS }; ID3D11DepthStencilState* zs = null; Gpu.Check(dev->CreateDepthStencilState(&zd, &zs), "CreateDepthStencilState"); sunZ = zs;
            var rd = new D3D11_RASTERIZER_DESC { FillMode = D3D11_FILL_MODE.D3D11_FILL_SOLID, CullMode = D3D11_CULL_MODE.D3D11_CULL_NONE, DepthClipEnable = true, SlopeScaledDepthBias = 1.5f }; ID3D11RasterizerState* rs = null; Gpu.Check(dev->CreateRasterizerState(&rd, &rs), "CreateRasterizerState"); sunR = rs;
            foreach (var m in typeof(SkinPainter).GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)) if (!m.ContainsGenericParameters) System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(m.MethodHandle);
        }
        catch { Dispose(); throw; }
    }
    ID3D11PixelShader* Ps(string code, string? def = null) { var b = Gpu.Compile(code, "PS", "ps_5_0", def); try { ID3D11PixelShader* s = null; Gpu.Check(dev->CreatePixelShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreatePixelShader"); return s; } finally { Gpu.Free(ref b); } }
    struct Pair { public ID3D11VertexShader* S; public ID3D11InputLayout* L; public readonly void Deconstruct(out ID3D11VertexShader* s, out ID3D11InputLayout* l) { s = S; l = L; } }
    Pair Vs(string code, string? def, uint step)
    {
        var b = Gpu.Compile(code, "VS", "vs_5_0", def); ID3D11VertexShader* s = null; try
        {
            Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreateVertexShader"); ReadOnlySpan<byte> names = "P\0N\0T\0C\0M\0J\0W\0K\0"u8; fixed (byte* at = names)
            {
                var e = stackalloc D3D11_INPUT_ELEMENT_DESC[8]; var n = (sbyte*)at; void Add(int i, DXGI_FORMAT f, uint o) => e[i] = new() { SemanticName = n + i * 2, Format = f, AlignedByteOffset = o }; Add(0, DXGI_FORMAT_R32G32B32_FLOAT, 0); Add(1, DXGI_FORMAT_R16G16B16A16_SNORM, 12); Add(2, DXGI_FORMAT_R8G8B8A8_SNORM, 20); Add(3, DXGI_FORMAT_R8G8B8A8_UNORM, 24); Add(4, DXGI_FORMAT_R8G8B8A8_UINT, 28); Add(5, DXGI_FORMAT_R8G8B8A8_UINT, 32); Add(6, DXGI_FORMAT_R8G8B8A8_UNORM, 36);
                e[7] = new() { SemanticName = n + 14, Format = DXGI_FORMAT_R32_UINT, InputSlot = 1, InputSlotClass = D3D11_INPUT_CLASSIFICATION.D3D11_INPUT_PER_INSTANCE_DATA, InstanceDataStepRate = step }; ID3D11InputLayout* l = null; Gpu.Check(dev->CreateInputLayout(e, 8, b->GetBufferPointer(), b->GetBufferSize(), &l), "CreateInputLayout"); return new Pair { S = s, L = l };
            }
        }
        catch { Gpu.Free(ref s); throw; } finally { Gpu.Free(ref b); }
    }
    ID3D11SamplerState* Sampler(D3D11_FILTER f, D3D11_TEXTURE_ADDRESS_MODE a, D3D11_COMPARISON_FUNC c) { var d = new D3D11_SAMPLER_DESC { Filter = f, AddressU = a, AddressV = a, AddressW = a, ComparisonFunc = c, MaxLOD = float.MaxValue, MaxAnisotropy = 1 }; ID3D11SamplerState* s = null; Gpu.Check(dev->CreateSamplerState(&d, &s), "CreateSamplerState"); return s; }
    void Noise()
    {
        var all = SkinGrain.Make(); var pins = new GCHandle[all.Length]; try
        {
            var init = stackalloc D3D11_SUBRESOURCE_DATA[all.Length]; for (int i = 0; i < all.Length; i++) { pins[i] = GCHandle.Alloc(all[i], GCHandleType.Pinned); uint s = (uint)(SkinGrain.Side >> i); init[i] = new() { pSysMem = (void*)pins[i].AddrOfPinnedObject(), SysMemPitch = s * 4, SysMemSlicePitch = s * s * 4 }; }
            var d = new D3D11_TEXTURE3D_DESC { Width = SkinGrain.Side, Height = SkinGrain.Side, Depth = SkinGrain.Side, MipLevels = (uint)all.Length, Format = DXGI_FORMAT_R8G8B8A8_UNORM, Usage = D3D11_USAGE.D3D11_USAGE_IMMUTABLE, BindFlags = Gpu.Shader }; ID3D11Texture3D* t = null; Gpu.Check(dev->CreateTexture3D(&d, init, &t), "CreateTexture3D"); grain = t; ID3D11ShaderResourceView* v = null; Gpu.Check(dev->CreateShaderResourceView((ID3D11Resource*)t, null, &v), "CreateShaderResourceView"); grainV = v;
        }
        finally { foreach (var p in pins) if (p.IsAllocated) p.Free(); }
    }
    /// <summary>Has every shape of a frame made right away, for when there is time to spare.</summary>
    public void Ready(WorldFrame f) { long late = long.MaxValue; foreach (var k in f.Kith) if (k.Mesh?.Skin is { } s) Find(s, ref late); }
    Shape? Find(KithSkin m, ref long late)
    {
        if (shapes.TryGetValue(m, out var s)) { s.Used = ticks; return s; } if (late == 0 || m.Levels.Length == 0) return null; if (shapes.Count >= 72) foreach (var (k, old) in shapes) if (ticks - old.Used > 1800) { old.Free(); shapes.Remove(k); }
        s = new Shape { Id = ++nextId, Used = ticks, Levels = Math.Min(3, m.Levels.Length) }; try
        {
            for (int i = 0; i < s.Levels; i++) { var l = m.Levels[i]; if (l.V.Length == 0 || l.I.Length == 0) throw new InvalidOperationException("A level of a kith is empty"); fixed (SkinVertex* p = l.V) s.L[i].V = Gpu.Buffer(dev, (uint)(l.V.Length * sizeof(SkinVertex)), Gpu.Vertex, p); fixed (ushort* p = l.I) s.L[i].I = Gpu.Buffer(dev, (uint)l.I.Length * 2, Gpu.Index, p); s.L[i].Count = (uint)l.I.Length; }
            // The triangles hair grows on, for its layers.
            var v = m.Levels[0].V; var ix = m.Levels[0].I; var hair = new List<ushort>(); var sorts = new List<ushort>[Lengths.Length]; for (int i = 0; i < sorts.Length; i++) sorts[i] = new(); static bool Furry(uint a) => (a & 127) is (uint)Stuff.ShortFur or (uint)Stuff.LongFur; for (int t = 0; t < ix.Length; t += 3) { ref var q = ref v[ix[t]]; if ((q.M & 128) != 0 || (q.M & 127) == (uint)Stuff.Eye /*its second byte is the kind of pupil*/ || !Furry(q.M) && !Furry(q.M >> 8)) continue; float most = 0; for (int j = 0; j < 3; j++) { float w = KithSkin.UnpackS(v[ix[t + j]].T).W; most = MathF.Max(most, w * w * .25f); } if (most < .0015f) continue; s.Hair = MathF.Max(s.Hair, most); int sort = Lengths.Length - 1; while (Lengths[sort] > most) sort--; sorts[sort].Add(ix[t]); sorts[sort].Add(ix[t + 1]); sorts[sort].Add(ix[t + 2]); }
            for (int i = sorts.Length - 1; i >= 0; i--) { hair.AddRange(sorts[i]); s.Longer[i] = (uint)hair.Count; }
            if (hair.Count > 0) { fixed (ushort* p = CollectionsMarshal.AsSpan(hair)) s.HairI = Gpu.Buffer(dev, (uint)hair.Count * 2, Gpu.Index, p); s.HairCount = (uint)hair.Count; }
        }
        catch { s.Free(); throw; } if (Stopwatch.GetTimestamp() > late) late = 0; return shapes[m] = s;
    }
    static float Ease(float a, float b, float x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }

    /// <summary>Works out what to draw. Nothing on the context changes here except our own buffers. lo and hi grow to hold what is on screen.</summary>
    public void Fill(ID3D11DeviceContext* c, in Lens L, Vector3 eye, WorldFrame f, Vector3 sun, float dusk, float pixels, ref Vector2 lo, ref Vector2 hi)
    {
        long began = Stopwatch.GetTimestamp(); var how = means[Math.Clamp(Quality, 0, 2)]; float ShadowReach = how.Reach, fine = Detail * how.Fine; ticks++; count = solid = squares = falls = 0; Shown = Waiting = Calls = HairLayers = Haired = 0; Triangles = 0; TookFill = TookPaint = 0; patch.Clear(); var all = CollectionsMarshal.AsSpan(f.Kith); long late = Stopwatch.GetTimestamp() + Stopwatch.Frequency * 3 / 1000; int n = 0, parts = 0; if (seen.Length < all.Length) Array.Resize(ref seen, all.Length * 2); int close = 0;
        for (int i = 0; i < all.Length; i++)
        {
            ref var k = ref all[i]; if (k.Mesh?.Skin is not { } skin || !float.IsFinite(k.Centre.LengthSquared() + k.Radius) || !(k.Alpha > .004f) || k.PartsAt < 0 || k.PartsAt + k.Mesh.Parts.Length > f.PartCount) continue; var s = Find(skin, ref late); if (s is null) { Waiting++; continue; }
            { Vector2 a0 = new(9), b0 = new(-9); var far0 = k.Centre - eye; L.Bound(far0, k.Radius * 2.2f + .5f, ref a0, ref b0); if (!(b0.X > -1 && b0.Y > -1 && a0.X < 1 && a0.Y < 1) && far0.LengthSquared() > 200) continue; }
            Vector2 a = new(9), b = new(-9); var mn = new Vector3(1e9f); var mx = -mn; for (int p = 0; p < skin.Balls.Length && p < k.Mesh.Parts.Length; p++) { var v = skin.Balls[p]; if (v.W <= 0) continue; ref var m = ref f.Parts[k.PartsAt + p]; float big = v.W * MathF.Sqrt(MathF.Max(m.M11 * m.M11 + m.M12 * m.M12 + m.M13 * m.M13, MathF.Max(m.M21 * m.M21 + m.M22 * m.M22 + m.M23 * m.M23, m.M31 * m.M31 + m.M32 * m.M32 + m.M33 * m.M33))) + s.Hair; var at = Vector3.Transform(new Vector3(v.X, v.Y, v.Z), m) - eye; mn = Vector3.Min(mn, at - new Vector3(big)); mx = Vector3.Max(mx, at + new Vector3(big)); }
            if (!(mx.X >= mn.X)) continue; ref var r0 = ref f.Parts[k.PartsAt]; var mid = (mn + mx) / 2; float R = Vector3.Distance(mn, mx) / 2 * .86f; L.Bound(mid, Vector3.Distance(mn, mx) / 2 + .03f, ref a, ref b); float away = MathF.Max(.1f, mid.Length()), scale = MathF.Max(.01f, MathF.Sqrt(r0.M31 * r0.M31 + r0.M32 * r0.M32 + r0.M33 * r0.M33)); bool on = b.X > -1 && b.Y > -1 && a.X < 1 && a.Y < 1;
            // Its shadow may be in the picture while it is not itself, but only just.
            if (!on && away > 12) continue; if (on) { lo = Vector2.Min(lo, a); hi = Vector2.Max(hi, b); Shown++; }
            seen[n] = new Seen { Kith = i, S = s, Mid = mid, R = R, Away = away, Size = on ? (mx.Y - mn.Y) * pixels / away * fine : 0, Scale = scale, Tile = -1 }; if (Shadows && k.Alpha > .25f && away < ShadowReach) { int q = close < how.Shadows ? close++ : how.Shadows; while (q > 0 && closest[q - 1].Away > away) { if (q < how.Shadows) closest[q] = closest[q - 1]; q--; } if (q < how.Shadows) closest[q] = (n, away); } parts += k.Mesh.Parts.Length; n++;
        }
        if (n == 0) return; if (sun.Y > .12f) for (int q = 0; q < close; q++) seen[closest[q].Kith].Tile = q; else close = 0;
        uint at0 = 0; bool follow = Follows && PartsBefore(f); var room = (Vector4*)partF.Open(dev, c, follow ? parts * 2 : parts); for (int j = 0; j < n; j++) { ref var s = ref seen[j]; ref var k = ref all[s.Kith]; s.Parts = at0; for (int p = 0; p < k.Mesh.Parts.Length; p++, at0++) { ref var m = ref f.Parts[k.PartsAt + p]; *room++ = new(m.M11, m.M21, m.M31, m.M41 - eye.X); *room++ = new(m.M12, m.M22, m.M32, m.M42 - eye.Y); *room++ = new(m.M13, m.M23, m.M33, m.M43 - eye.Z); } } if (follow) for (int j = 0; j < n; j++) { ref var s = ref seen[j]; int was = Where(all[s.Kith]); int many = all[s.Kith].Mesh.Parts.Length; s.Was = was < 0 ? 0 : at0; for (int p = 0; p < many; p++, at0++) { ref var m = ref (was < 0 ? ref f.Parts[all[s.Kith].PartsAt + p] : ref wasParts[was + p]); *room++ = new(m.M11, m.M21, m.M31, m.M41 - eye.X); *room++ = new(m.M12, m.M22, m.M32, m.M42 - eye.Y); *room++ = new(m.M13, m.M23, m.M33, m.M43 - eye.Z); } } partF.Close(c);
        // Hair goes to the nearest first, until there is enough of it in the picture.
        if (byAway.Length < n) { byAway = new int[n * 2]; away_ = new float[n * 2]; } for (int j = 0; j < n; j++) { byAway[j] = j; away_[j] = seen[j].Away; } Array.Sort(away_, byAway, 0, n); float hairLeft = how.Hair;
        for (int z = 0; z < n; z++)
        {
            ref var s = ref seen[byAway[z]]; if (s.Size <= 0) continue; ref var k = ref all[s.Kith]; bool whole = k.Alpha > .996f; float hairPx = s.S.Hair * s.Scale * pixels / s.Away, fur = Ease(1, 2.6f, hairPx) * Ease(NearSize * 1.1f, NearSize * 1.5f, s.Size) * (1 - Ease(how.HairReach * .75f, how.HairReach, s.Away)); float layers = Math.Clamp(MathF.Ceiling(hairPx * .8f), 4, Math.Max(4, how.Layers)); if (!Fur || how.Hair == 0) fur = 0; /* Hair shorter than a pixel is not seen, nor are layers closer together than one. */ int sort = Lengths.Length - 1; while (sort > 0 && Lengths[sort] * s.Scale * pixels / s.Away > .9f) sort--; uint hairs = s.S.Longer[sort]; if (hairs == 0) fur = 0; if (s.S.HairCount > 0 && fur > .02f) { float cost = hairs / 3 * layers, part = Math.Clamp(hairLeft / cost, 0, 1); fur *= Ease(.25f, 1, part); layers = MathF.Max(4, MathF.Ceiling(layers * (.4f + .6f * part))); hairLeft -= cost * part; }
            var b = new Beast { Alpha = whole ? 1 : k.Alpha, Flash = k.Flash, Dim = k.Dim, Time = (k.Time + k.Seed * 7.3f) % 3600, FlashC = k.FlashColor == default ? Vector3.One : k.FlashColor, InvH = 1 / MathF.Max(.05f, k.Mesh.Height), Prismatic = k.Prismatic ? 1 : 0, Elder = k.Elder ? 1 : 0, From = 0, To = 1.1f, Parts = s.Parts, Tile = s.Tile, Fur = s.S.HairCount > 0 ? fur : 0, Layers = layers, Ball = new(s.Mid, s.R), Small = 1 / s.Scale, P0 = s.Was }; float away = 1e7f - s.Away;
            void Put(int level, float from, float to, ref Seen s, ref Beast b) { level = Math.Min(level, s.S.Levels - 1); if (count == jobs.Length) { Array.Resize(ref jobs, count * 2); Array.Resize(ref order, count * 2); Array.Resize(ref keys, count * 2); } b.From = from; b.To = to; jobs[count++] = new Job { S = s.S, Level = level, B = b, Hairs = hairs, Solid = whole, Key = whole ? s.S.Id * 4 + level : away }; }
            // Round the border between two levels both are drawn, each in the pixels the other leaves out.
            float t0 = Ease(NearSize * .90f, NearSize * 1.10f, s.Size), t1 = Ease(FarSize * .88f, FarSize * 1.12f, s.Size); if (t0 >= 1) Put(0, 0, 1.1f, ref s, ref b); else if (t0 > 0) { Put(0, 0, t0, ref s, ref b); Put(1, t0, 1.1f, ref s, ref b); } else if (t1 >= 1) Put(1, 0, 1.1f, ref s, ref b); else if (t1 > 0) { Put(1, 0, t1, ref s, ref b); Put(2, t1, 1.1f, ref s, ref b); } else Put(2, 0, 1.1f, ref s, ref b);
        }
        if (count > 0) { count = Math.Min(count, Most); for (int i = 0; i < count; i++) { order[i] = i; keys[i] = jobs[i].Key; if (jobs[i].Solid) solid++; } Array.Sort(keys, order, 0, count); var to = (Beast*)beastF.Open(dev, c, count); for (int i = 0; i < count; i++) to[i] = jobs[order[i]].B; beastF.Close(c); }
        // The sun's view of the nearest, and where their shadows fall. The patch they used to stand on stays as the dark of their feet, but lighter.
        TookFill = Stopwatch.GetElapsedTime(began).TotalMilliseconds; if (close == 0) return; var sq = (Square*)squareF.Open(dev, c, close); for (int q = 0; q < close; q++) { ref var s = ref seen[closest[q].Kith]; sq[q] = new Square { Ball = new(s.Mid, s.R), Parts = s.Parts }; sunShape[q] = s.S; } squareF.Close(c); squares = close; var light = f.Light; static float Lum(Vector3 v) => Vector3.Dot(v * v, new(.3f, .55f, .15f)); float so = Lum(light.SunColour) * 1.08f, share = so / MathF.Max(so + Lum(light.Ambient) * .9f, 1e-4f) * .74f * (.45f + .55f * dusk * dusk) * Ease(.12f, .36f, sun.Y); var sh = CollectionsMarshal.AsSpan(f.Shadows); var fl = (Fall*)fallF.Open(dev, c, close);
        Array.Clear(feet); Array.Clear(spots); lowest = wideLow = new(9); highest = wideHigh = new(-9); for (int q = 0; q < close; q++)
        {
            ref var s = ref seen[closest[q].Kith]; ref var k = ref all[s.Kith]; var foot = k.Centre - eye; int hit = -1; float best = MathF.Max(.3f, s.R * .6f); for (int i = 0; i < sh.Length; i++) { var d = sh[i].Centre - eye - foot; float a = MathF.Sqrt(d.X * d.X + d.Z * d.Z); if (a < best && !patch.ContainsKey(i) && MathF.Abs(d.Y) < s.R * 3 + 9) { best = a; hit = i; } } if (hit < 0) continue;
            var on = sh[hit].Centre - eye; if (s.Mid.Y - on.Y < s.R * 2.5f) feet[q] = new(on, MathF.Max(.25f, s.R * .55f)); float high = MathF.Max(0, s.Mid.Y - on.Y), fade = (1 - Ease(ShadowReach * .7f, ShadowReach, s.Away)) * (1 - Ease(3, 9, high - s.R)); if (fade <= 0) continue; var under = s.Mid - sun * (high / sun.Y); under.Y = on.Y; float wide = s.R / MathF.Max(sun.Y, .3f) * 1.03f, tall = MathF.Max(.5f, s.R * .8f); patch[hit] = 1 - .52f * fade;
            var rect = L.Box(under, wide, tall); spots[q] = new(on, Vector2.Distance(new(under.X, under.Z), new(on.X, on.Z)) + wide * 1.4f); var all2 = L.Box(on, spots[q].W, .3f); lowest = Vector2.Min(lowest, new(rect.X, rect.Y)); highest = Vector2.Max(highest, new(rect.Z, rect.W)); wideLow = Vector2.Min(wideLow, new(all2.X, all2.Y)); wideHigh = Vector2.Max(wideHigh, new(all2.Z, all2.W));
            fl[falls++] = new Fall { Rect = rect, Ball = new(s.Mid, s.R), At = on, Alpha = share * fade * Math.Min(1, k.Alpha), Reach = Vector2.Distance(new(under.X, under.Z), new(on.X, on.Z)) + wide, Tall = tall, Tile = q };
        }
        fallF.Close(c); TookFill = Stopwatch.GetElapsedTime(began).TotalMilliseconds;
    }
    /// <summary>How strong the round patch under somebody should still be.</summary>
    public float Patch(int shadow) => patch.TryGetValue(shadow, out float k) ? k : 1;
    public bool Any => count > 0; public bool Falls => falls > 0;

    /// <summary>The sun's view, before anything else is drawn. Leaves no target bound.</summary>
    public void PaintSun(ID3D11DeviceContext* c, ID3D11BlendState* set)
    {
        if (squares == 0) return; long began = Stopwatch.GetTimestamp(); Calls += squares; ID3D11ShaderResourceView* none = null; c->PSSetShaderResources(4, 1, &none); c->OMSetRenderTargets(0, null, castD); c->ClearDepthStencilView(castD, 1, 1, 0); c->OMSetBlendState(set, null, ~0u); c->OMSetDepthStencilState(sunZ, 0); c->RSSetState(sunR); c->IASetInputLayout(sunL); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->VSSetShader(sunVs, null, 0); c->PSSetShader(null, null, 0); var v = stackalloc ID3D11ShaderResourceView*[2]; v[0] = squareF.V; v[1] = partF.V; c->VSSetShaderResources(1, 2, v);
        for (int q = 0; q < squares; q++) { var vp = new D3D11_VIEWPORT { TopLeftX = q % 4 * (Sheet / 4), TopLeftY = q / 4 * (Sheet / 4), Width = Sheet / 4, Height = Sheet / 4, MaxDepth = 1 }; c->RSSetViewports(1, &vp); var s = sunShape[q]; ref var l = ref s.L[Math.Min(1, s.Levels - 1)]; Bind(c, l.V, l.I); c->DrawIndexedInstanced(l.Count, 1, 0, 0, (uint)q); Triangles += l.Count / 3; } c->OMSetRenderTargets(0, null, null); TookPaint += Stopwatch.GetElapsedTime(began).TotalMilliseconds;
    }
    /// <summary>Asks the finished picture which of the near ones stand in shade. `onto` may be null, when there is no picture to ask: then nobody does. Whatever goes wrong here, only the asking stops.</summary>
    public void PaintUnder(ID3D11DeviceContext* c, ID3D11RenderTargetView* onto, ID3D11ShaderResourceView* depth, in Lens L, float pixels, uint w, uint h)
    {
        var all = stackalloc float[4]; all[0] = all[1] = all[2] = all[3] = 1; ID3D11ShaderResourceView* none = null; c->VSSetShaderResources(5, 1, &none); c->PSSetShaderResources(5, 1, &none); c->ClearRenderTargetView(underR, all); if (squares == 0 || onto == null || depth == null || noShade || !AsksScene) return; ID3D11Resource* r = null; try
        {
            var p = Gpu.PictureOf(onto); if (p.Samples != 1 || p.W < w || p.H < h) return; onto->GetResource(&r); D3D11_RENDER_TARGET_VIEW_DESC vd; onto->GetDesc(&vd); D3D11_TEXTURE2D_DESC d; ((ID3D11Texture2D*)r)->GetDesc(&d); if (vd.ViewDimension != D3D11_RTV_DIMENSION.D3D11_RTV_DIMENSION_TEXTURE2D || vd.Anonymous.Texture2D.MipSlice != 0 || d.ArraySize != 1) return;
            if (ground == null || groundF != d.Format) { Gpu.Free(ref groundV); Gpu.Free(ref ground); groundF = d.Format; ground = Gpu.Texture(dev, Patch_ * 4, Patch_ * 4, d.Format, Gpu.Shader); groundV = Gpu.View(dev, ground, Gpu.Srgb(p.Format) ? p.Format : Gpu.Picture(d.Format)); }
            var to = (Foot*)footF.Open(dev, c, Tiles); int any = 0; for (int q = 0; q < Tiles; q++) { to[q] = default; var f = feet[q]; if (q >= squares || f.W <= 0) continue; var at = new Vector3(f.X, f.Y, f.Z); float dist = L.W(at); if (!(dist > .3f)) continue; var s = new Vector2((Vector3.Dot(at, L.Cx) + L.Tx) / dist * .5f + .5f, .5f - (Vector3.Dot(at, L.Cy) + L.Ty) / dist * .5f) * new Vector2(w, h); int side = (int)Math.Clamp(f.W * pixels / dist * 2, 12, Patch_), x = (int)s.X - side / 2, y = (int)s.Y - side / 2; if (x < 0 || y < 0 || x + side > w || y + side > h) continue; var box = new D3D11_BOX { left = (uint)x, top = (uint)y, right = (uint)(x + side), bottom = (uint)(y + side), back = 1 }; int tx = q % 4 * Patch_, ty = q / 4 * Patch_; c->CopySubresourceRegion((ID3D11Resource*)ground, 0, (uint)tx, (uint)ty, 0, r, 0, &box); to[q] = new Foot { From = new(tx, ty), At = new(x, y), Size = side, W = dist }; any++; } footF.Close(c); if (any == 0) return;
            var vp = new D3D11_VIEWPORT { Width = Tiles, Height = 1, MaxDepth = 1 }; c->RSSetViewports(1, &vp); var t = underR; c->OMSetRenderTargets(1, &t, null); var v = stackalloc ID3D11ShaderResourceView*[3]; v[0] = depth; v[1] = footF.V; v[2] = groundV; c->PSSetShaderResources(0, 3, v); c->IASetInputLayout(null); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->VSSetShader(wholeVs, null, 0); c->PSSetShader(underPs, null, 0); c->RSSetState(sunR); c->OMSetDepthStencilState(null, 0); c->Draw(3, 0); c->OMSetRenderTargets(0, null, null);
        }
        catch (Exception e) { noShade = true; ShadeTrouble = e.Message; c->OMSetRenderTargets(0, null, null); } finally { Gpu.Free(ref r); }
    }
    /// <summary>The scene's picture before any of ours is on it, where shadows fall: what is dark there already is not to be darkened twice. Null when there is none.</summary>
    public ID3D11ShaderResourceView* Before { get; private set; } /// <summary>The part of the screen the shadows need, from -1 to 1.</summary>
    public (Vector2 Lo, Vector2 Hi) Reach => (lowest, highest);
    public void PaintOpen(ID3D11DeviceContext* c, ID3D11RenderTargetView* onto, ID3D11ShaderResourceView* depth, uint w, uint h)
    {
        Before = null; var zero = stackalloc float[4]; ID3D11ShaderResourceView* none = null; c->VSSetShaderResources(6, 1, &none); c->ClearRenderTargetView(openR, zero); if (falls == 0 || onto == null || depth == null || noShade || !AsksScene) return; ID3D11Resource* r = null; try
        {
            var p = Gpu.PictureOf(onto); if (p.Samples != 1 || p.W < w || p.H < h) return; onto->GetResource(&r); D3D11_RENDER_TARGET_VIEW_DESC vd; onto->GetDesc(&vd); D3D11_TEXTURE2D_DESC d; ((ID3D11Texture2D*)r)->GetDesc(&d); if (vd.ViewDimension != D3D11_RTV_DIMENSION.D3D11_RTV_DIMENSION_TEXTURE2D || vd.Anonymous.Texture2D.MipSlice != 0 || d.ArraySize != 1) return;
            if (picture == null || pictureF != d.Format || pictureW != w || pictureH != h) { ReleaseTargets(); picture = Gpu.Texture(dev, w, h, d.Format, Gpu.Shader); pictureF = d.Format; pictureW = w; pictureH = h; pictureV = Gpu.View(dev, picture, Gpu.Srgb(p.Format) ? p.Format : Gpu.Picture(d.Format)); }
            var lo = Vector2.Clamp(Vector2.Min(lowest, wideLow), new(-1), new(1)); var hi = Vector2.Clamp(Vector2.Max(highest, wideHigh), new(-1), new(1)); int x0 = Math.Max(0, (int)((lo.X * .5f + .5f) * w) - 24), x1 = Math.Min((int)w, (int)((hi.X * .5f + .5f) * w) + 25), y0 = Math.Max(0, (int)((.5f - hi.Y * .5f) * h) - 24), y1 = Math.Min((int)h, (int)((.5f - lo.Y * .5f) * h) + 25); if (x1 <= x0 || y1 <= y0) return;
            var box = new D3D11_BOX { left = (uint)x0, top = (uint)y0, right = (uint)x1, bottom = (uint)y1, back = 1 }; c->CopySubresourceRegion((ID3D11Resource*)picture, 0, (uint)x0, (uint)y0, 0, r, 0, &box); var to = (Vector4*)spotF.Open(dev, c, Tiles); for (int q = 0; q < Tiles; q++) to[q] = q < squares ? spots[q] : default; spotF.Close(c);
            var vp = new D3D11_VIEWPORT { Width = Tiles, Height = 1, MaxDepth = 1 }; c->RSSetViewports(1, &vp); var t = openR; c->OMSetRenderTargets(1, &t, null); var v = stackalloc ID3D11ShaderResourceView*[3]; v[0] = depth; v[1] = spotF.V; v[2] = pictureV; c->PSSetShaderResources(0, 3, v); c->IASetInputLayout(null); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->VSSetShader(wholeVs, null, 0); c->PSSetShader(openPs, null, 0); c->RSSetState(sunR); c->OMSetDepthStencilState(null, 0); c->Draw(3, 0); c->OMSetRenderTargets(0, null, null); Before = pictureV;
        }
        catch (Exception e) { noShade = true; ShadeTrouble = e.Message; c->OMSetRenderTargets(0, null, null); } finally { Gpu.Free(ref r); }
    }
    /// <summary>Lets go of what is as large as the screen.</summary>
    public void ReleaseTargets() { Before = null; Gpu.Free(ref pictureV); Gpu.Free(ref picture); pictureW = pictureH = 0; }
    /// <summary>Why the scene's shade is not asked for. Null when all is well.</summary>
    public string? ShadeTrouble { get; private set; }
    void Bind(ID3D11DeviceContext* c, ID3D11Buffer* vb, ID3D11Buffer* ib) { var v = stackalloc ID3D11Buffer*[2]; v[0] = vb; v[1] = numbers; var a = stackalloc uint[4]; a[0] = (uint)sizeof(SkinVertex); a[1] = 4; a[2] = a[3] = 0; c->IASetVertexBuffers(0, 2, v, a, a + 2); c->IASetIndexBuffer(ib, DXGI_FORMAT_R16_UINT, 0); }
    void Views(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, ID3D11ShaderResourceView* list) { var v = stackalloc ID3D11ShaderResourceView*[7]; v[6] = openV; v[0] = depth; v[1] = list; v[2] = partF.V; v[3] = grainV; v[4] = castV; v[5] = underV; c->VSSetShaderResources(0, 7, v); c->PSSetShaderResources(0, 5, v); var s = stackalloc ID3D11SamplerState*[2]; s[0] = wrap; s[1] = compare; c->PSSetSamplers(Saved.Samplers, 2, s); }
    /// <summary>The bodies, into our own picture: solid ones first, then those that fade, the furthest first.</summary>
    public void Paint(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, ID3D11RasterizerState* flat, ID3D11RasterizerState* front, ID3D11DepthStencilState* write, ID3D11DepthStencilState* same, ID3D11BlendState* set, ID3D11BlendState* over, ID3D11BlendState* none)
    {
        if (count == 0) return; long began = Stopwatch.GetTimestamp(); Views(c, depth, beastF.V); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->RSSetState(front); c->OMSetBlendState(set, null, ~0u); c->OMSetDepthStencilState(write, 0); for (int i = 0; i < solid; i++) Hair(c, jobs[order[i]], i); c->RSSetState(flat); // hair first, tips before roots: what they hide costs nothing
        for (int i = 0; i < solid;) { ref var j = ref jobs[order[i]]; int n = i + 1; while (n < solid && jobs[order[n]].S == j.S && jobs[order[n]].Level == j.Level) n++; Body(c, j, i, n - i); i = n; }
        for (int i = solid; i < count; i++) { ref var j = ref jobs[order[i]]; c->OMSetBlendState(none, null, ~0u); c->OMSetDepthStencilState(write, 0); Body(c, j, i, 1); Hair(c, j, i); c->OMSetBlendState(over, null, ~0u); c->OMSetDepthStencilState(same, 0); Body(c, j, i, 1); Hair(c, j, i); } TookPaint += Stopwatch.GetElapsedTime(began).TotalMilliseconds;
    }
    void Body(ID3D11DeviceContext* c, in Job j, int first, int n) { c->IASetInputLayout(bodyL); c->VSSetShader(Stirs ? stirBodyVs : bodyVs, null, 0); c->PSSetShader(Stirs ? stirBodyPs : bodyPs, null, 0); ref var l = ref j.S.L[j.Level]; Bind(c, l.V, l.I); c->DrawIndexedInstanced(l.Count, (uint)n, 0, 0, (uint)first); Triangles += l.Count / 3 * n; Calls++; }
    void Hair(ID3D11DeviceContext* c, in Job j, int at) { if (j.Level != 0 || j.B.Fur <= .02f || j.Hairs == 0) return; c->IASetInputLayout(hairL); c->VSSetShader(Stirs ? stirHairVs : hairVs, null, 0); c->PSSetShader(Stirs ? stirHairPs : hairPs, null, 0); Bind(c, j.S.L[0].V, j.S.HairI); c->DrawIndexedInstanced(j.Hairs, (uint)j.B.Layers, 0, 0, (uint)at); Triangles += j.Hairs / 3 * (int)j.B.Layers; Calls++; HairLayers += (int)j.B.Layers; Haired++; }
    /// <summary>Their shadows, into the mask: `mix` keeps the darkest.</summary>
    public void PaintGround(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, ID3D11RasterizerState* flat, ID3D11DepthStencilState* off, ID3D11BlendState* mix)
    {
        if (falls == 0) return; Views(c, depth, fallF.V); c->IASetInputLayout(null); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLESTRIP); c->VSSetShader(groundVs, null, 0); c->PSSetShader(groundPs, null, 0); c->RSSetState(flat); c->OMSetBlendState(mix, null, ~0u); c->OMSetDepthStencilState(off, 0); c->DrawInstanced(4, (uint)falls, 0, 0);
    }
    public void Dispose()
    {
        FreeStirs(); foreach (var s in shapes.Values) s.Free(); shapes.Clear(); beastF.Free(); partF.Free(); squareF.Free(); fallF.Free(); footF.Free(); spotF.Free(); ReleaseTargets(); Gpu.Free(ref openPs); Gpu.Free(ref openV); Gpu.Free(ref openR); Gpu.Free(ref open); Gpu.Free(ref wholeVs); Gpu.Free(ref underPs); Gpu.Free(ref underR); Gpu.Free(ref underV); Gpu.Free(ref under); Gpu.Free(ref groundV); Gpu.Free(ref ground); Gpu.Free(ref bodyVs); Gpu.Free(ref hairVs); Gpu.Free(ref sunVs); Gpu.Free(ref groundVs); Gpu.Free(ref bodyPs); Gpu.Free(ref hairPs); Gpu.Free(ref groundPs); Gpu.Free(ref bodyL); Gpu.Free(ref hairL); Gpu.Free(ref sunL); Gpu.Free(ref numbers); Gpu.Free(ref grainV); Gpu.Free(ref grain); Gpu.Free(ref castV); Gpu.Free(ref castD); Gpu.Free(ref cast); Gpu.Free(ref wrap); Gpu.Free(ref compare); Gpu.Free(ref sunZ); Gpu.Free(ref sunR); Gpu.Free(ref dev);
    }
}
