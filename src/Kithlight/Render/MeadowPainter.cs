using System.Diagnostics; using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

/// <summary>
/// Draws the meadow for WorldRenderer, beside ThicketPainter: grass from the camera's feet to the horizon, out of an IMeadowSource. MeadowField decides what, MeadowShaders how it looks, MeadowStyle in which colours.
/// Every frame: Fill (own buffers only), then Learn (each plant looks at the ground FFXIV drew below it), then Paint into our own picture among the kith.
/// Should anything go wrong here, the meadow stays away, Problem says why, and everything else is drawn as ever.
/// </summary>
sealed unsafe partial class MeadowPainter : IDisposable
{
    /// <summary>Whether there is a meadow. May be changed at any time, from any thread: off lets go of its squares after a while.</summary>
    public static volatile bool Enabled = true;
    static volatile IMeadowSource? source; /// <summary>Where the ground comes from. Null: no meadow.</summary>
    public static IMeadowSource? Source { get => source; set => source = value; }
    /// <summary>A battle on open ground, so that the grass lies low there as thickets do: where, how far, how high it still stands (1 as usual, .3 in battle; ease it over a second), and away from where it leans.</summary>
    public sealed record Battle(Vector3 At, float Radius, float Height, Vector3 From);
    static volatile Battle[] battles = []; /// <summary>Battles going on now. Thickets that lie low are known already and need none. Give a new array when something changes.</summary>
    public static Battle[] Battles { get => battles; set => battles = value ?? []; }
    /// <summary>0 low, 1 normal, 2 high: the same setting as for thickets and kith.</summary>
    public static int Detail => Lavish.Level;
    /// <summary>Whether WorldRenderer has to draw even when nothing else is in a frame.</summary>
    public static bool Wanted => Enabled && source != null;

    ID3D11Device* dev; ID3D11VertexShader* plantVs, learnVs, nearVs; ID3D11PixelShader* plantPs, learnPs, onePs; ID3D11InputLayout* plantL, learnL; ID3D11Buffer* leaves, corners, stands, ids; uint idRoom; ID3D11ShaderResourceView* standsV; ID3D11BlendState* under, fade; ID3D11VertexShader* allVs;
    ID3D11Texture2D* light, foot, near, picture; ID3D11RenderTargetView* lightR, footR, nearR; ID3D11ShaderResourceView* lightV, footV, nearV, pictureV; uint pw, ph; DXGI_FORMAT pf; bool noPicture;
    readonly MeadowShapes shapes = new(); readonly MeadowField land; readonly MeadowTread tread = new(); Feed notes = new(16), press = new(4); ID3D11DeviceContext* now; readonly MeadowField.Put put; readonly MeadowSpot[] spots = new MeadowSpot[MeadowShaders.MostSpots]; readonly ulong[] plain = new ulong[MeadowGarden.Thick + MeadowShaders.LightW]; long idle; float clock; Vector2 shown0, shown1; bool any, fresh = true; uint known; float passed; int strip; (int X, int Z)[] cell = new (int, int)[2];

    /// <summary>Why there is no meadow. Null when all is well.</summary>
    public string? Problem { get; private set; }
    /// <summary>The last frame: squares in sight, plants and triangles sent to the card, calls, milliseconds to work it out, and squares still on their way.</summary>
    public int Shown => any ? land.Shown : 0; public int Plants => any ? land.Total : 0; public long Triangles => any ? land.Triangles : 0; public int Calls => any ? land.CallCount + 2 : 0; public double Took { get; private set; } /// <summary>How much of Took went by inside Direct3D: putting plants on the card, and opening our buffers. With a card that lags behind (or none, as in tests) it makes us wait there.</summary>
    public double TookCard => card * 1000.0 / Stopwatch.Frequency; long card; /// <summary>Kilobytes of plants put on the card in the last frame.</summary>
    public int Put0 { get; private set; } public int Waiting => land.Waiting; public int Kept => land.Kept; public int KeptClose => land.KeptClose; public float Ease => land.Ease;
    /// <summary>What lies on the card, in bytes: always the same, however far somebody travels, but for the copy of the picture, which is as large as the screen.</summary>
    public long Memory => (long)MeadowField.Plants * sizeof(MeadowStand) + (long)MeadowShaders.LightW * MeadowShaders.LightH * 12 + (long)shapes.V.Count * sizeof(MeadowLeaf) + shapes.I.Count * 2 + idRoom * 4 + MeadowShaders.Rows * 16 * 2 + MeadowShaders.PressSide * MeadowShaders.PressSide * 4 * 2; public long PictureMemory => (long)pw * ph * (pf == DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_FLOAT ? 8 : 4);

    /// <summary>Slow, safe on a worker thread, throws on failure.</summary>
    public MeadowPainter(ID3D11Device* device)
    {
        dev = device; dev->AddRef(); land = new(shapes.Pieces); put = Put; try
        {
            fixed (MeadowLeaf* v = CollectionsMarshal.AsSpan(shapes.V)) leaves = Gpu.Buffer(dev, (uint)(shapes.V.Count * sizeof(MeadowLeaf)), Gpu.Vertex, v); fixed (ushort* i = CollectionsMarshal.AsSpan(shapes.I)) corners = Gpu.Buffer(dev, (uint)shapes.I.Count * 2, Gpu.Index, i);
            var d = new D3D11_BUFFER_DESC { ByteWidth = (uint)(MeadowField.Plants * sizeof(MeadowStand)), BindFlags = Gpu.Shader, Usage = D3D11_USAGE.D3D11_USAGE_DEFAULT, StructureByteStride = (uint)sizeof(MeadowStand), MiscFlags = 0x40 }; ID3D11Buffer* b = null; Gpu.Check(dev->CreateBuffer(&d, null, &b), "CreateBuffer"); stands = b; ID3D11ShaderResourceView* sv = null; Gpu.Check(dev->CreateShaderResourceView((ID3D11Resource*)stands, null, &sv), "CreateShaderResourceView"); standsV = sv;
            const DXGI_FORMAT M = DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_FLOAT, L = M; /* beside a lamp the ground is many times as bright as we would make it */ light = Gpu.Texture(dev, MeadowShaders.LightW, MeadowShaders.LightH, L, Gpu.Target | Gpu.Shader); lightR = Gpu.TargetView(dev, light, L); lightV = Gpu.View(dev, light, L); const DXGI_FORMAT E = DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM; foot = Gpu.Texture(dev, MeadowShaders.LightW, MeadowShaders.LightH, E, Gpu.Target | Gpu.Shader); footR = Gpu.TargetView(dev, foot, E); footV = Gpu.View(dev, foot, E); near = Gpu.Texture(dev, MeadowShaders.NearW, MeadowShaders.NearH, M, Gpu.Target | Gpu.Shader); nearR = Gpu.TargetView(dev, near, M); nearV = Gpu.View(dev, near, M);
            Gpu.Warm((MeadowShaders.Plant, "VS", null), (MeadowShaders.Plant, "PS", null), (MeadowShaders.Learn, "VS", null), (MeadowShaders.Learn, "VS", "MEAN"), (MeadowShaders.Learn, "VS", "ALL")); var c = Gpu.Compile(MeadowShaders.Plant, "VS", "vs_5_0"); try { plantVs = Vs(c); plantL = Layout(c, true); } finally { Gpu.Free(ref c); } c = Gpu.Compile(MeadowShaders.Learn, "VS", "vs_5_0"); try { learnVs = Vs(c); learnL = Layout(c, false); } finally { Gpu.Free(ref c); } c = Gpu.Compile(MeadowShaders.Learn, "VS", "vs_5_0", "MEAN"); try { nearVs = Vs(c); } finally { Gpu.Free(ref c); } c = Gpu.Compile(MeadowShaders.Learn, "VS", "vs_5_0", "ALL"); try { allVs = Vs(c); } finally { Gpu.Free(ref c); } plantPs = Ps(MeadowShaders.Plant); learnPs = Ps(MeadowShaders.Learn); onePs = Ps(MeadowShaders.Learn, "ONE");
            under = Blend(D3D11_BLEND.D3D11_BLEND_INV_DEST_ALPHA, D3D11_BLEND.D3D11_BLEND_ONE); fade = Blend(D3D11_BLEND.D3D11_BLEND_ZERO, D3D11_BLEND.D3D11_BLEND_BLEND_FACTOR);
            foreach (var t in new[] { typeof(MeadowPainter), typeof(MeadowField), typeof(MeadowGarden), typeof(MeadowTread), typeof(MeadowShaders) }) foreach (var m in t.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)) if (!m.ContainsGenericParameters && !m.IsAbstract) System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(m.MethodHandle);
        }
        catch { Dispose(); throw; }
    }
    ID3D11VertexShader* Vs(ID3DBlob* b) { ID3D11VertexShader* s = null; Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreateVertexShader"); return s; }
    ID3D11PixelShader* Ps(string code, string? def = null) { var b = Gpu.Compile(code, "PS", "ps_5_0", def); try { ID3D11PixelShader* s = null; Gpu.Check(dev->CreatePixelShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreatePixelShader"); return s; } finally { Gpu.Free(ref b); } }
    ID3D11InputLayout* Layout(ID3DBlob* b, bool whole)
    {
        ReadOnlySpan<byte> names = "P\0N\0C\0U\0W\0D\0R\0A\0"u8; fixed (byte* n = names)
        {
            var e = stackalloc D3D11_INPUT_ELEMENT_DESC[8]; uint k = 0; var at0 = (sbyte*)n; const DXGI_FORMAT H4 = DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_FLOAT; void Add(int i, DXGI_FORMAT f, uint at) => e[k++] = new() { SemanticName = at0 + i * 2, Format = f, AlignedByteOffset = at };
            if (whole) { Add(0, DXGI_FORMAT.DXGI_FORMAT_R32G32B32_FLOAT, 0); Add(1, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_SNORM, 12); Add(2, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM, 16); Add(3, H4, 20); Add(4, H4, 28); Add(5, H4, 36); Add(6, H4, 44); } e[k++] = new() { SemanticName = at0 + 14, Format = DXGI_FORMAT.DXGI_FORMAT_R32_UINT, InputSlot = whole ? 1u : 0, InputSlotClass = whole ? D3D11_INPUT_CLASSIFICATION.D3D11_INPUT_PER_INSTANCE_DATA : D3D11_INPUT_CLASSIFICATION.D3D11_INPUT_PER_VERTEX_DATA, InstanceDataStepRate = whole ? 1u : 0 };
            ID3D11InputLayout* l = null; Gpu.Check(dev->CreateInputLayout(e, k, b->GetBufferPointer(), b->GetBufferSize(), &l), "CreateInputLayout"); return l;
        }
    }
    ID3D11BlendState* Blend(D3D11_BLEND s, D3D11_BLEND d) { var q = new D3D11_BLEND_DESC(); q.RenderTarget[0] = new() { BlendEnable = true, SrcBlend = s, DestBlend = d, BlendOp = D3D11_BLEND_OP.D3D11_BLEND_OP_ADD, SrcBlendAlpha = s, DestBlendAlpha = d, BlendOpAlpha = D3D11_BLEND_OP.D3D11_BLEND_OP_ADD, RenderTargetWriteMask = 15 }; ID3D11BlendState* b = null; Gpu.Check(dev->CreateBlendState(&q, &b), "CreateBlendState"); return b; }

    /// <summary>Puts a finished square in its place on the card, and forgets what the plants there before it had learned about their ground.</summary>
    void Put(ReadOnlySpan<MeadowStand> p, int at)
    {
        if (now == null) throw new InvalidOperationException("No context to put plants on the card with"); long t0 = Stopwatch.GetTimestamp(); var box = new D3D11_BOX { left = (uint)(at * sizeof(MeadowStand)), right = (uint)((at + p.Length) * sizeof(MeadowStand)), bottom = 1, back = 1 }; fixed (MeadowStand* q = p) now->UpdateSubresource((ID3D11Resource*)stands, 0, &box, q, 0, 0);
        Put0 += p.Length * sizeof(MeadowStand) / 1024; uint row = (uint)(at / MeadowShaders.LightW), rows = (uint)((p.Length + MeadowShaders.LightW - 1) / MeadowShaders.LightW); box = new() { top = row, right = MeadowShaders.LightW, bottom = row + rows, back = 1 }; fixed (ulong* q = plain) now->UpdateSubresource((ID3D11Resource*)light, 0, &box, q, MeadowShaders.LightW * 8, 0); fixed (ulong* q = plain) now->UpdateSubresource((ID3D11Resource*)foot, 0, &box, q, MeadowShaders.LightW * 4, 0); card += Stopwatch.GetTimestamp() - t0;
    }
    /// <summary>Plants all that is in sight right away, for when there is time to spare.</summary>
    public void Ready(ID3D11DeviceContext* c, in Matrix4x4 vp, Vector3 eye, uint h) { if (Problem != null || !Wanted || source is not { } from) return; now = c; try { Blank(c); land.Ready(from, eye, new Vector3(vp.M12, vp.M22, vp.M32).Length() * h * .5f, Detail, put); } catch (Exception e) { Problem = e.Message; } finally { now = null; } }
    void Blank(ID3D11DeviceContext* c) { if (!fresh) return; fresh = false; var clear = stackalloc float[4]; c->ClearRenderTargetView(lightR, clear); c->ClearRenderTargetView(footR, clear); c->ClearRenderTargetView(nearR, clear); }

    /// <summary>Empties those cells that stood for a place on the far side and now stand for a new one.</summary>
    void Roll(ID3D11DeviceContext* c, Vector3 eye)
    {
        const int S = MeadowShaders.NearSide; for (int k = 0; k < 2; k++)
        {
            float size = k == 0 ? 8 : 64; int x = (int)MathF.Floor(eye.X / size), z = (int)MathF.Floor(eye.Z / size); var (ax, az) = cell[k]; cell[k] = (x, z); if (x == ax && z == az) continue; if (Math.Abs(x - ax) >= S / 2 || Math.Abs(z - az) >= S / 2) { Empty(c, k * S, 0, S, S); continue; }
            for (int i = ax; i != x;) { int q = i < x ? ++i + S / 2 - 1 : --i - S / 2; Empty(c, k * S + (q & S - 1), 0, 1, S); } for (int i = az; i != z;) { int q = i < z ? ++i + S / 2 - 1 : --i - S / 2; Empty(c, k * S, q & S - 1, S, 1); }
        }
    }
    void Empty(ID3D11DeviceContext* c, int x, int y, int w, int h) { var box = new D3D11_BOX { left = (uint)x, top = (uint)y, right = (uint)(x + w), bottom = (uint)(y + h), back = 1 }; fixed (ulong* q = plain) c->UpdateSubresource((ID3D11Resource*)near, 0, &box, q, (uint)w * 8, 0); }

    /// <summary>Works out what to draw and writes our own buffers. Widens lo-hi by where it will show. scale: pixels a yalm covers at a distance of one.</summary>
    public void Fill(ID3D11DeviceContext* c, in Lens L, Vector3 eye, WorldFrame f, float scale, ref Vector2 lo, ref Vector2 hi)
    {
        any = false; if (Problem != null) return; if (!Enabled || source is not { } from) { if (idle >= 0 && ++idle > 600) { land.Clear(); idle = -1; } return; } idle = 0; long was = Stopwatch.GetTimestamp(), t0; card = 0; Put0 = 0; now = c; try
        {
            if (from.Territory != known) { known = from.Territory; fresh = true; } Blank(c); Roll(c, eye); shown0 = new(9); shown1 = new(-9); land.Hub = f.Hub; land.Fill(from, L, eye, scale, f.Time, Detail, put, ref shown0, ref shown1); foreach (ref var w in CollectionsMarshal.AsSpan(f.Walkers)) tread.Step(new(w.X, w.Y, w.Z), w.W); foreach (ref var k in CollectionsMarshal.AsSpan(f.Kith)) if (k.Alpha > .3f) tread.Small(k.Centre, k.Radius / 1.1f); /* as Stage makes them, a kith is that tall */ var at = tread.Turn(eye, f.Time); float dt = f.Time - clock; clock = f.Time; passed = dt is >= 0 and < .5f ? dt : .03f; if (land.Total == 0) return;
            int n = 0; foreach (ref var t in CollectionsMarshal.AsSpan(f.Thickets))
            {
                if (n == spots.Length || t.Shape is not { } s || !(t.Alpha > .004f)) continue; float height = float.IsFinite(t.Height) ? Math.Clamp(t.Height, .1f, 1) : 1; var centre = new Vector3(s.X, eye.Y, s.Z); float y = Middle(t); if (!float.IsFinite(y)) continue; centre.Y = y; var rel = centre - eye; if (rel.Length() > land.Far + 20) continue; uint a = s.Seed % 628, b = s.Seed / 628 % 628;
                spots[n++] = new() { At = rel, R = s.Radius, EdgeA = a / 100f, EdgeB = b / 100f, Wild = t.Land == null ? 0 : Math.Min(1, t.Alpha), Part = ThicketPainter.Part(s.Kind), Height = height, Reach = s.Radius + (height < 1 ? 5.5f : 3), From = float.IsFinite(t.From.X + t.From.Y + t.From.Z) ? t.From - eye : rel };
            }
            foreach (var b in battles) if (n < spots.Length && float.IsFinite(b.At.X + b.At.Y + b.At.Z + b.Radius + b.Height + b.From.X + b.From.Z) && b.Height < .999f) spots[n++] = new() { At = b.At - eye, R = Math.Clamp(b.Radius, 0, 40), Height = Math.Clamp(b.Height, .1f, 1), Reach = Math.Clamp(b.Radius, 0, 40) + 5.5f, From = b.From - eye };
            foreach (ref var b in CollectionsMarshal.AsSpan(f.Bare)) if (n < spots.Length && float.IsFinite(b.X + b.Y + b.Z + b.W) && b.W > 0) { float r = MathF.Min(b.W, 12); spots[n++] = new() { At = new Vector3(b.X, b.Y, b.Z) - eye, R = r, Thin = 1, Height = 1, Reach = r + 2, Round = true }; }
            // Round small kith further off than the tread map reaches the grass is low as well, or nobody would see them.
            foreach (ref var k in CollectionsMarshal.AsSpan(f.Kith)) { float tall = k.Radius / 1.1f; if (n == spots.Length) break; if (!(k.Alpha > .3f && tall is > .05f and < 1.5f) || !float.IsFinite(k.Centre.X + k.Centre.Y + k.Centre.Z)) continue; var rel = k.Centre - eye; float d = rel.Length(); if (d is < 24 or > 150) continue; spots[n++] = new() { At = rel, R = .6f + tall * .5f, Height = float.Lerp(1, Math.Clamp(tall * .55f, .16f, .8f), Math.Clamp((d - 24) / 6, 0, 1)), Reach = 4.6f + tall * .5f, From = rel, Round = true }; }
            t0 = Stopwatch.GetTimestamp(); var to = new Span<Vector4>(notes.Open(dev, c, MeadowShaders.Rows), MeadowShaders.Rows); card += Stopwatch.GetTimestamp() - t0; try { MeadowShaders.Looks(to, at, land.Reach, land.From, land.Flat, 1 - MathF.Exp(-passed * MeadowShaders.LightComes)); for (int i = 0; i < n; i++) MeadowShaders.Spot(to[(MeadowShaders.SpotsAt + i * MeadowShaders.SpotRows)..], spots[i]); land.Notes(to[MeadowShaders.TilesAt..], eye, spots.AsSpan(0, n), to.Slice(MeadowShaders.ListsAt, MeadowShaders.MostLists), MeadowShaders.ListsAt, out _); } finally { notes.Close(c); }
            if (press.V == null || tread.Changed) { t0 = Stopwatch.GetTimestamp(); var q = press.Open(dev, c, tread.Map.Length); card += Stopwatch.GetTimestamp() - t0; try { tread.Map.CopyTo(new Span<uint>(q, tread.Map.Length)); } finally { press.Close(c); } }
            uint need = (uint)land.Total; if (need > idRoom) { Gpu.Free(ref ids); idRoom = 0; uint room = BitOperations.RoundUpToPowerOf2(Math.Max(need, 65536)); ids = Gpu.Buffer(dev, room * 4, Gpu.Vertex, null, 0, true); idRoom = room; } D3D11_MAPPED_SUBRESOURCE m; t0 = Stopwatch.GetTimestamp(); Gpu.Check(c->Map((ID3D11Resource*)ids, 0, D3D11_MAP.D3D11_MAP_WRITE_DISCARD, 0, &m), "Map"); card += Stopwatch.GetTimestamp() - t0; try { land.Write((uint*)m.pData); } finally { c->Unmap((ID3D11Resource*)ids, 0); }
            any = true; lo = Vector2.Min(lo, shown0); hi = Vector2.Max(hi, shown1);
        }
        catch (Exception e) { Problem = e.Message; any = false; } finally { now = null; Took = Stopwatch.GetElapsedTime(was).TotalMilliseconds; }
    }
    /// <summary>How far it goes in this frame, or 0 when there is none. Thickets have it as their body then.</summary>
    public float Goes => any ? land.Far : 0; /// <summary>How bright the scene is against what we would make of it, place by place: MeadowShaders.NearSide says how it lies. Null without a meadow.</summary>
    public ID3D11ShaderResourceView* Air => any ? nearV : null;
    /// <summary>Nothing of it in this frame: it isn't drawn at FFXIV's own moment, and would lie over the whole interface.</summary>
    public void Leave() => any = false;
    /// <summary>How high the middle of a thicket lies: the first known height outwards from there.</summary>
    static float Middle(in ThicketDraw t) { if (t.Ground is not { } g || t.Side < 2 || g.Length < t.Side * t.Side) return float.NaN; int m = t.Side * (t.Side / 2) + t.Side / 2; for (int i = 0; i < t.Side * t.Side / 2; i++) { if (float.IsFinite(g[Math.Max(0, m - i)])) return g[Math.Max(0, m - i)]; if (float.IsFinite(g[Math.Min(t.Side * t.Side - 1, m + i)])) return g[Math.Min(t.Side * t.Side - 1, m + i)]; } return float.NaN; }

    /// <summary>Has every plant look at the ground below it, in the picture as FFXIV left it. onto: that picture, before we draw on it, or null when there is none to ask. Changes targets, viewport and scissors.</summary>
    public void Learn(ID3D11DeviceContext* c, ID3D11RenderTargetView* onto, ID3D11ShaderResourceView* depth, ID3D11RasterizerState* flat, ID3D11DepthStencilState* off, uint w, uint h)
    {
        if (!any) return; if (onto == null || depth == null || noPicture) return; ID3D11Resource* r = null; try
        {
            D3D11_RENDER_TARGET_VIEW_DESC vd; onto->GetDesc(&vd); if (vd.ViewDimension != D3D11_RTV_DIMENSION.D3D11_RTV_DIMENSION_TEXTURE2D || vd.Anonymous.Texture2D.MipSlice != 0) { noPicture = true; return; } onto->GetResource(&r); D3D11_TEXTURE2D_DESC d; ((ID3D11Texture2D*)r)->GetDesc(&d); if (d.SampleDesc.Count != 1 || d.Width < w || d.Height < h) { noPicture = true; return; }
            if (picture == null || pw != d.Width || ph != d.Height || pf != vd.Format) { FreePicture(); picture = Gpu.Texture(dev, d.Width, d.Height, vd.Format, Gpu.Shader); pictureV = Gpu.View(dev, picture, vd.Format); pw = d.Width; ph = d.Height; pf = vd.Format; }
            var box = new D3D11_BOX { left = (uint)Math.Clamp((shown0.X * .5f + .5f) * w - 2, 0, w - 1), top = (uint)Math.Clamp((.5f - shown1.Y * .5f) * h - 2, 0, h - 1), back = 1 }; box.right = (uint)Math.Clamp((shown1.X * .5f + .5f) * w + 2, box.left + 1, w); box.bottom = (uint)Math.Clamp((.5f - shown0.Y * .5f) * h + 2, box.top + 1, h); c->CopySubresourceRegion((ID3D11Resource*)picture, 0, box.left, box.top, 0, r, 0, &box);
            Views(c, depth, true); c->IASetInputLayout(learnL); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_POINTLIST); uint step = 4, zero = 0; var b = ids; c->IASetVertexBuffers(0, 1, &b, &step, &zero); c->PSSetShader(onePs, null, 0); c->RSSetState(flat); c->OMSetDepthStencilState(off, 0);
            
            // Everything fades a little, an eighth of the plants in every frame. Then those in view tell what they see.
            const int Strips = 8; int rows = MeadowShaders.LightH / Strips + 1; strip = (strip + 1) % Strips; c->VSSetShader(allVs, null, 0); c->IASetInputLayout(null); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); Aim(c, lightR, MeadowShaders.LightW, MeadowShaders.LightH); var part = new RECT { top = strip * rows, right = MeadowShaders.LightW, bottom = Math.Min(MeadowShaders.LightH, (strip + 1) * rows) }; c->RSSetScissorRects(1, &part); Fade(c, passed * Strips / MeadowShaders.LightLasts); c->Draw(3, 0); Aim(c, footR, MeadowShaders.LightW, MeadowShaders.LightH); c->RSSetScissorRects(1, &part); Fade(c, passed * Strips / MeadowShaders.FootLasts); c->Draw(3, 0); Aim(c, nearR, MeadowShaders.NearW, MeadowShaders.NearH); Fade(c, passed / MeadowShaders.NearLasts); c->Draw(3, 0);
            c->IASetInputLayout(learnL); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_POINTLIST); c->OMSetBlendState(under, null, ~0u); Aim(c, lightR, MeadowShaders.LightW, MeadowShaders.LightH, footR); c->VSSetShader(learnVs, null, 0); c->PSSetShader(learnPs, null, 0); c->Draw((uint)land.Total, 0); c->PSSetShader(onePs, null, 0);
            /* one in so many is enough for the map of cells */ uint skip = (uint)land.Total / 16384 + 1; step = 4 * skip; c->IASetVertexBuffers(0, 1, &b, &step, &zero); Aim(c, nearR, MeadowShaders.NearW, MeadowShaders.NearH); c->VSSetShader(nearVs, null, 0); c->Draw((uint)land.Total / skip, 0); c->OMSetRenderTargets(0, null, null);
        }
        catch { noPicture = true; /* then plants are lit by what we know of the zone alone */ } finally { Gpu.Free(ref r); }
    }
    void Fade(ID3D11DeviceContext* c, float by) { float k = MathF.Exp(-by); var all = stackalloc float[4] { k, k, k, k }; c->OMSetBlendState(fade, all, ~0u); }
    static void Aim(ID3D11DeviceContext* c, ID3D11RenderTargetView* to, int w, int h, ID3D11RenderTargetView* and = null) { ID3D11ShaderResourceView* none = null; c->VSSetShaderResources(4, 1, &none); c->VSSetShaderResources(6, 1, &none); var two = stackalloc ID3D11RenderTargetView*[2]; two[0] = to; two[1] = and; c->OMSetRenderTargets(and == null ? 1u : 2u, two, null); var vp = new D3D11_VIEWPORT { Width = w, Height = h, MaxDepth = 1 }; c->RSSetViewports(1, &vp); var s = new RECT { right = w, bottom = h }; c->RSSetScissorRects(1, &s); }
    void Views(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, bool learning) { var v = stackalloc ID3D11ShaderResourceView*[7]; v[0] = depth; v[1] = notes.V; v[2] = standsV; v[3] = press.V; v[4] = learning ? null : lightV; v[5] = learning ? pictureV : nearV; v[6] = learning ? null : footV; c->VSSetShaderResources(0, 7, v); c->PSSetShaderResources(0, 2, v); }
    /// <summary>The plants, into our own picture and its depth, the nearest first.</summary>
    public void Paint(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, ID3D11RasterizerState* flat, ID3D11DepthStencilState* write, ID3D11BlendState* set)
    {
        if (!any) return; Views(c, depth, false); c->IASetInputLayout(plantL); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->VSSetShader(Stirs ? stirVs : plantVs, null, 0); c->PSSetShader(Stirs ? stirPs : plantPs, null, 0); c->RSSetState(flat); c->OMSetBlendState(set, null, ~0u); c->OMSetDepthStencilState(write, 0); c->IASetIndexBuffer(corners, DXGI_FORMAT.DXGI_FORMAT_R16_UINT, 0);
        var v = stackalloc ID3D11Buffer*[2]; v[0] = leaves; v[1] = ids; var a = stackalloc uint[4]; a[0] = (uint)sizeof(MeadowLeaf); a[1] = 4; a[2] = a[3] = 0; c->IASetVertexBuffers(0, 2, v, a, a + 2); for (int i = 0; i < land.CallCount; i++) { ref var q = ref land.Calls[i]; ref var p = ref shapes.Pieces[q.Piece]; c->DrawIndexedInstanced((uint)p.Count, (uint)q.N, (uint)p.First, p.Base, (uint)q.At); }
        ID3D11ShaderResourceView* none = null; for (uint i = 1; i < 7; i++) c->VSSetShaderResources(i, 1, &none);
    }
    /// <summary>A line for the log and for /kith render.</summary>
    public override string ToString() => Problem is { } p ? $"Meadow: none ({p})" : !Enabled ? "Meadow: off" : source == null ? "Meadow: no ground to grow on" : $"Meadow: {Shown} squares, {Plants:N0} plants, {Triangles:N0} triangles in {Calls} calls, {Took:F2} ms ({TookCard:F2} of it waiting for Direct3D), {Waiting} squares to come, {(Memory + PictureMemory) / 1048576.0:F0} MB";
    void FreePicture() { Gpu.Free(ref pictureV); Gpu.Free(ref picture); pw = ph = 0; pf = default; }
    /// <summary>Lets go of everything as large as the screen.</summary>
    public void ReleaseTargets() { FreePicture(); noPicture = false; }
    public void Dispose()
    {
        FreeStirs(); land.Dispose(); FreePicture(); notes.Free(); press.Free(); Gpu.Free(ref ids); idRoom = 0; Gpu.Free(ref leaves); Gpu.Free(ref corners); Gpu.Free(ref standsV); Gpu.Free(ref stands); Gpu.Free(ref lightR); Gpu.Free(ref lightV); Gpu.Free(ref light); Gpu.Free(ref footR); Gpu.Free(ref footV); Gpu.Free(ref foot); Gpu.Free(ref nearR); Gpu.Free(ref nearV); Gpu.Free(ref near); Gpu.Free(ref plantVs); Gpu.Free(ref learnVs); Gpu.Free(ref nearVs); Gpu.Free(ref plantPs); Gpu.Free(ref learnPs); Gpu.Free(ref onePs); Gpu.Free(ref plantL); Gpu.Free(ref learnL); Gpu.Free(ref under); Gpu.Free(ref fade); Gpu.Free(ref allVs); Gpu.Free(ref dev); any = false;
    }
}
