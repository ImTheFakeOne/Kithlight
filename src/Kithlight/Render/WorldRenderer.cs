using System.Diagnostics; using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core.Models; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

/// <summary>
/// Draws a WorldFrame with Direct3D 11, every pixel tested against the scene's depth. Knows nothing about FFXIV or Dalamud. One thread at a time.
/// Kith and motes go into a picture of our own with four samples a pixel and a depth of its own, so they have smooth edges and hide each other properly. Shadows and rings go straight onto the scene, and then ours is laid over it.
/// </summary>
public sealed unsafe partial class WorldRenderer : IDisposable
{
    [StructLayout(LayoutKind.Sequential)] struct FrameData { public Matrix4x4 VP; public Vector4 Size, Scene, Lin, RayX, RayY, Ray0, RayO, Sun, SunC, Amb, FogC, FogD; public Matrix4x4 Was; public Vector4 Then, Motion; }
    [StructLayout(LayoutKind.Sequential)] struct Creature { public float Alpha, Flash, Dim, Time; public Vector3 FlashC; public float InvH, Prismatic, Elder, Push, Pad; public uint Parts, P0, P1, P2; }
    [StructLayout(LayoutKind.Sequential)] struct Patch { public Vector4 Rect; public Vector3 At; public float R; public Vector4 C; public float Inner, Height, Ring, Pad; }
    [StructLayout(LayoutKind.Sequential)] struct Dot { public Vector3 At; public float R; public Vector4 C; public float Turn, Shape, Glows, Pad; }
    [StructLayout(LayoutKind.Sequential)] struct Corner { public Vector3 P; public float Bias; public Vector3 N; public uint Part; public Vector3 C; public float Glow; public Vector3 O; }
    sealed class Shape { public ID3D11Buffer* V, I; public uint Count; public int Id; public long Used; public Vector4[] Balls = []; public void Free() { Gpu.Free(ref V); Gpu.Free(ref I); } }
    struct Held { public void* Key; public uint W, H; public DXGI_FORMAT F; public long Used; public ID3D11ShaderResourceView* Srv; public ID3D11Texture2D* Copy; public void Free() { Gpu.Free(ref Srv); Gpu.Free(ref Copy); Key = null; } }

    ID3D11Device* dev; Saved? saved; ID3D11VertexShader* bodyVs, hullVs, patchVs, darkVs, dotVs, wholeVs; ID3D11PixelShader* bodyPs, hullPs, patchPs, darkPs, layPs, dotPs, joinPs, straightPs, spotPs; ID3D11InputLayout* layout;
    ID3D11RasterizerState* front, back, flat; ID3D11DepthStencilState* write, same, test, off; ID3D11BlendState* set, over, overColour, none, most; ID3D11Texture2D* mask; ID3D11RenderTargetView* maskR; ID3D11ShaderResourceView* maskV; uint mw, mh; int roundCount, ringCount; Vector2 darkLo, darkHi;
    Feed frame = new((uint)sizeof(FrameData), true), kithF = new((uint)sizeof(Creature)), partF = new(48), patchF = new((uint)sizeof(Patch)), dotF = new((uint)sizeof(Dot)), spotF = new(16); ID3D11Texture2D* spots; ID3D11RenderTargetView* spotsR; ID3D11Buffer* numbers; int numberRoom;
    ID3D11Texture2D* ours, oursZ, apart, plain; ID3D11RenderTargetView* oursR, apartR, plainR; ID3D11ShaderResourceView* oursZV; ID3D11ShaderResourceView* oursV, apartV, plainV; ID3D11DepthStencilView* oursD; uint ow, oh, aw, ah; readonly Held[] depths = new Held[4];
    readonly Dictionary<KithMesh, Shape> shapes = new(ReferenceEqualityComparer.Instance); long ticks; int nextId; Shape?[] pick = new Shape?[128]; int[] order = new int[128]; float[] keys = new float[128]; int solid, count, dotCount, patchCount;

    /// <summary>Hands our shaders the camera the picture was really drawn with. Null: the one given to Draw counts.</summary>
    internal ExactCamera? Exact;
    /// <summary>How far the scene was nudged in this frame for the sake of an upscaler or smooth edges, from -1 to 1 across the screen. The finished picture isn't, but its depth still is.</summary>
    public Vector2 Nudge; FrameData given; bool aimed; ID3D11Buffer* Constants => aimed ? Exact!.Frame : frame.B;
    Lens lens; SkinPainter? skin; string? skinTrouble;
    /// <summary>Who draws sculpted kith. Null when that can't be done here; SkinTrouble says why, and they are drawn from stiff parts instead.</summary>
    internal SkinPainter? Skins => skin; public string? SkinTrouble => skinTrouble;
    ThicketPainter? grow; string? growTrouble;
    /// <summary>Who draws thickets. Null when that can't be done here, and then ThicketTrouble says why. Everything else is drawn all the same.</summary>
    internal ThicketPainter? Thickets => grow;
    public string? ThicketTrouble => growTrouble ?? grow?.Problem;
    MeadowPainter? meadow; string? meadowTrouble; bool within; /* drawing into FFXIV's own frame, before its interface */
    /// <summary>Who draws the grass over the whole land. Null when that can't be done here, and then MeadowTrouble says why. Everything else is drawn all the same.</summary>
    internal MeadowPainter? Meadow => meadow; public string? MeadowTrouble => meadowTrouble ?? meadow?.Problem;
    /// <summary>Why nothing could be drawn the last time. Null when all is well.</summary>
    public string? Problem { get; private set; }
    /// <summary>Set when a picture of floating point numbers holds linear light. Without it such a picture is taken to hold colours as they look on screen, like all the others.</summary>
    public bool FloatIsLinear;
    /// <summary>Who wants to know, now and then, what the scene's depth says where near kith stand. May be null.</summary>
    public Arrival? Watch;
    /// <summary>How many kith were on screen the last time.</summary>
    public int Shown => count + (skin?.Shown ?? 0);
    /// <summary>How many kith were left for the next frames, because making too many shapes at once would be felt.</summary>
    public int Waiting { get; private set; }

    /// <summary>Slow, safe on a worker thread, throws on failure. The device, and the context in every call, have to be the real ones (Gpu.Real): what is made through a stand-in may be swapped behind our back.</summary>
    public WorldRenderer(ID3D11Device* device)
    {
        if (device == null) throw new ArgumentNullException(nameof(device)); dev = device; dev->AddRef(); try { Make(); } catch { Dispose(); throw; }
    }
    void Make()
    {
        if (dev->GetFeatureLevel() < D3D_FEATURE_LEVEL.D3D_FEATURE_LEVEL_11_0) throw new InvalidOperationException("Direct3D 11.0 is needed"); saved = new Saved(dev);
        Gpu.Warm((SkinShaders.Body, "PS", null), (SkinShaders.Body, "PS", "HAIR"), (SkinShaders.Body, "VS", null), (SkinShaders.Body, "VS", "HAIR"), (SkinShaders.Ground, "PS", null), (SkinShaders.Sunward, "VS", null), (SkinShaders.Under, "PS", null), (SkinShaders.Open, "PS", null), (Shaders.Lay, "PS", null), (Shaders.Decal, "PS", "DARK"), (ThicketShaders.Plant, "PS", null), (ThicketShaders.Plant, "VS", null), (ThicketShaders.Soil, "PS", null), (Shaders.Kith, "PS", null), (Shaders.Kith, "PS", "HULL"), (Shaders.Decal, "PS", null), (Shaders.Mote, "PS", null));
        var b = Gpu.Compile(Shaders.Kith, "VS", "vs_5_0"); try { bodyVs = Vs(b); MakeLayout(b); } finally { Gpu.Free(ref b); }
        hullVs = Vs(Shaders.Kith, "HULL"); patchVs = Vs(Shaders.Decal); darkVs = Vs(Shaders.Decal, "DARK"); darkPs = Ps(Shaders.Decal, "DARK"); layPs = Ps(Shaders.Lay); dotVs = Vs(Shaders.Mote); wholeVs = Vs(Shaders.Join); bodyPs = Ps(Shaders.Kith); hullPs = Ps(Shaders.Kith, "HULL"); patchPs = Ps(Shaders.Decal); dotPs = Ps(Shaders.Mote); joinPs = Ps(Shaders.Join); straightPs = Ps(Shaders.Straight); spotPs = Ps(Shaders.Spot);
        front = Raster(D3D11_CULL_MODE.D3D11_CULL_BACK); back = Raster(D3D11_CULL_MODE.D3D11_CULL_FRONT); flat = Raster(D3D11_CULL_MODE.D3D11_CULL_NONE);
        write = DepthState(true, true, D3D11_COMPARISON_FUNC.D3D11_COMPARISON_GREATER_EQUAL); same = DepthState(true, false, D3D11_COMPARISON_FUNC.D3D11_COMPARISON_EQUAL); test = DepthState(true, false, D3D11_COMPARISON_FUNC.D3D11_COMPARISON_GREATER_EQUAL); off = DepthState(false, false, D3D11_COMPARISON_FUNC.D3D11_COMPARISON_ALWAYS);
        // `over` lays premultiplied colour on top. Colour with no alpha adds light, so glows and solid things mix freely. The game's own alpha is left alone by `overColour`.
        // Have our own code compiled here, on the worker, and not in the middle of the first frame.
        foreach (var t in new[] { typeof(WorldRenderer), typeof(Saved), typeof(Lens), typeof(Gpu), typeof(Feed) }) foreach (var m in t.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)) if (!m.ContainsGenericParameters && !m.IsAbstract) System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(m.MethodHandle);
        set = Blend(false, 15); over = Blend(true, 15); overColour = Blend(true, 7); none = Blend(false, 0); most = Blend(true, 15, true); try { grow = new ThicketPainter(dev); } catch (Exception e) { growTrouble = e.Message; } try { meadow = new MeadowPainter(dev); } catch (Exception e) { meadowTrouble = e.Message; } try { skin = new SkinPainter(dev); } catch (Exception e) { skinTrouble = e.Message; }
    }
    ID3D11VertexShader* Vs(ID3DBlob* b) { ID3D11VertexShader* s = null; Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreateVertexShader"); return s; }
    ID3D11VertexShader* Vs(string code, string? def = null) { var b = Gpu.Compile(code, "VS", "vs_5_0", def); try { return Vs(b); } finally { Gpu.Free(ref b); } }
    ID3D11PixelShader* Ps(string code, string? def = null) { var b = Gpu.Compile(code, "PS", "ps_5_0", def); try { ID3D11PixelShader* s = null; Gpu.Check(dev->CreatePixelShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreatePixelShader"); return s; } finally { Gpu.Free(ref b); } }
    void MakeLayout(ID3DBlob* b)
    {
        ReadOnlySpan<byte> names = "P\0B\0N\0I\0C\0O\0K\0"u8; fixed (byte* s = names)
        {
            var e = stackalloc D3D11_INPUT_ELEMENT_DESC[7]; var at0 = (sbyte*)s; void Add(int i, DXGI_FORMAT f, uint at) => e[i] = new() { SemanticName = at0 + i * 2, Format = f, AlignedByteOffset = at }; const DXGI_FORMAT F3 = DXGI_FORMAT.DXGI_FORMAT_R32G32B32_FLOAT;
            Add(0, F3, 0); Add(1, DXGI_FORMAT.DXGI_FORMAT_R32_FLOAT, 12); Add(2, F3, 16); Add(3, DXGI_FORMAT.DXGI_FORMAT_R32_UINT, 28); Add(4, DXGI_FORMAT.DXGI_FORMAT_R32G32B32A32_FLOAT, 32); Add(5, F3, 48); e[6] = new() { SemanticName = (sbyte*)s + 12, Format = DXGI_FORMAT.DXGI_FORMAT_R32_UINT, InputSlot = 1, InputSlotClass = D3D11_INPUT_CLASSIFICATION.D3D11_INPUT_PER_INSTANCE_DATA, InstanceDataStepRate = 1 };
            ID3D11InputLayout* l = null; Gpu.Check(dev->CreateInputLayout(e, 7, b->GetBufferPointer(), b->GetBufferSize(), &l), "CreateInputLayout"); layout = l;
        }
    }
    ID3D11RasterizerState* Raster(D3D11_CULL_MODE cull) { var d = new D3D11_RASTERIZER_DESC { FillMode = D3D11_FILL_MODE.D3D11_FILL_SOLID, CullMode = cull, FrontCounterClockwise = true, DepthClipEnable = true, ScissorEnable = true, MultisampleEnable = true }; ID3D11RasterizerState* s = null; Gpu.Check(dev->CreateRasterizerState(&d, &s), "CreateRasterizerState"); return s; }
    ID3D11DepthStencilState* DepthState(bool on, bool w, D3D11_COMPARISON_FUNC f) { var d = new D3D11_DEPTH_STENCIL_DESC { DepthEnable = on, DepthWriteMask = w ? D3D11_DEPTH_WRITE_MASK.D3D11_DEPTH_WRITE_MASK_ALL : D3D11_DEPTH_WRITE_MASK.D3D11_DEPTH_WRITE_MASK_ZERO, DepthFunc = f }; d.FrontFace = d.BackFace = new() { StencilFailOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilDepthFailOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilPassOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilFunc = D3D11_COMPARISON_FUNC.D3D11_COMPARISON_ALWAYS }; ID3D11DepthStencilState* s = null; Gpu.Check(dev->CreateDepthStencilState(&d, &s), "CreateDepthStencilState"); return s; }
    ID3D11BlendState* Blend(bool on, byte mask, bool max = false) { var d = new D3D11_BLEND_DESC(); d.RenderTarget[0] = new() { BlendEnable = on, SrcBlend = D3D11_BLEND.D3D11_BLEND_ONE, DestBlend = on ? D3D11_BLEND.D3D11_BLEND_INV_SRC_ALPHA : D3D11_BLEND.D3D11_BLEND_ZERO, BlendOp = D3D11_BLEND_OP.D3D11_BLEND_OP_ADD, SrcBlendAlpha = D3D11_BLEND.D3D11_BLEND_ONE, DestBlendAlpha = on ? D3D11_BLEND.D3D11_BLEND_INV_SRC_ALPHA : D3D11_BLEND.D3D11_BLEND_ZERO, BlendOpAlpha = D3D11_BLEND_OP.D3D11_BLEND_OP_ADD, RenderTargetWriteMask = mask }; if (max) { ref var t = ref d.RenderTarget[0]; t.DestBlend = t.DestBlendAlpha = D3D11_BLEND.D3D11_BLEND_ONE; t.BlendOp = t.BlendOpAlpha = D3D11_BLEND_OP.D3D11_BLEND_OP_MAX; } ID3D11BlendState* s = null; Gpu.Check(dev->CreateBlendState(&d, &s), "CreateBlendState"); return s; }

    /// <summary>Draws onto the finished scene, through the view it is given and no other: the one that is really bound. Nothing of it is kept. sceneSize is the part of the depth texture in use, in texels. With no depth everything is drawn but nothing hides, and it returns false. When something goes wrong nothing is drawn, it returns false and Problem says why.</summary>
    public bool Draw(ID3D11DeviceContext* c, ID3D11RenderTargetView* onto, ID3D11Texture2D* depth, Vector2 sceneSize, bool reversedZ, in Matrix4x4 viewProj, Vector3 eye, WorldFrame f)
    {
        Problem = null; if (dev == null || c == null || onto == null) { Problem = "Nothing to draw on"; return false; } if (f.Empty && !(MeadowPainter.Wanted && MeadowTrouble is null)) { grow?.Idle(); return depth != null; } ticks++; bool taken = false;
        try
        {
            Look(onto, out uint w, out uint h, out bool linear); within = true; aimed = false; var z = depth == null ? null : FindDepth(depth, c, ref sceneSize); Fill(c, w, h, z != null, linear, sceneSize, reversedZ, viewProj, eye, f, out var rect); if (count + (skin?.Shown ?? 0) + f.Shadows.Count + f.Rings.Count + f.Motes.Count + (grow?.Shown ?? 0) + (meadow?.Shown ?? 0) == 0) return z != null;
            if (rect.right > rect.left) Room(w, h); saved!.Take(c); taken = true; Aim(c); CopyDepth(c, depth); Sound(c, z, f, viewProj, eye); Paint(c, onto, overColour, z, w, h, rect); return z != null;
        }
        catch (Exception e) { Problem = e.Message; return false; } finally { if (taken) saved!.Restore(c); }
    }
    /// <summary>The same into a see-through picture of our own, for ImGui. Its colour is not multiplied by its alpha, because ImGui does that. Null when something goes wrong. Good until the next call.</summary>
    public ID3D11ShaderResourceView* DrawApart(ID3D11DeviceContext* c, uint width, uint height, ID3D11Texture2D* depth, Vector2 sceneSize, bool reversedZ, in Matrix4x4 viewProj, Vector3 eye, WorldFrame f)
    {
        Problem = null; if (dev == null || c == null || width == 0 || height == 0) { Problem = "Nothing to draw on"; return null; } ticks++; bool taken = false;
        try
        {
            if (aw != width || ah != height || plainV == null)
            {
                FreeApart(); const DXGI_FORMAT F = DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM; apart = Gpu.Texture(dev, width, height, F, Gpu.Target | Gpu.Shader); apartR = Gpu.TargetView(dev, apart, F); apartV = Gpu.View(dev, apart, F); plain = Gpu.Texture(dev, width, height, F, Gpu.Target | Gpu.Shader); plainR = Gpu.TargetView(dev, plain, F); plainV = Gpu.View(dev, plain, F); aw = width; ah = height;
            }
            within = aimed = false; var z = depth == null ? null : FindDepth(depth, c, ref sceneSize); Fill(c, width, height, z != null, false, sceneSize, reversedZ, viewProj, eye, f, out var rect); if (rect.right > rect.left) Room(width, height); saved!.Take(c); taken = true; var clear = stackalloc float[4]; c->ClearRenderTargetView(apartR, clear);
            CopyDepth(c, depth); Sound(c, z, f, viewProj, eye); Paint(c, apartR, over, z, width, height, rect); var r = plainR; c->OMSetRenderTargets(1, &r, null); Views(c, null, apartV, null); Scissor(c, new RECT { right = (int)width, bottom = (int)height }); Whole(c, straightPs, set); return plainV;
        }
        catch (Exception e) { Problem = e.Message; return null; } finally { if (taken) saved!.Restore(c); }
    }

    // --- Working out what to draw. Nothing on the context changes here except our own buffers ---
    void Fill(ID3D11DeviceContext* c, uint w, uint h, bool hides, bool linear, Vector2 scene, bool reversed, in Matrix4x4 vp, Vector3 eye, WorldFrame f, out RECT rect)
    {
        var L = Lens.Of(vp, eye, reversed); if (!L.Fine) throw new InvalidOperationException("The camera makes no sense"); if (within && Exact is { } own) L.Slack = .004f + MathF.Min(.3f, own.Drift * 1.3f); lens = L; ref var s = ref f.Light; float dusk = Dusk(s); var fd = new FrameData
        {
            VP = L.VP, Size = new(w, h, 1f / w, 1f / h), Scene = new(scene, Nudge.X * .5f * scene.X, Nudge.Y * -.5f * scene.Y), Lin = new(L.A, L.InvB, hides ? 1 : 0, inside is { } q ? q.Exposure : linear ? 1 : 0), RayX = new(L.RayX, 0), RayY = new(L.RayY, 0), Ray0 = new(L.Ray0, 0), RayO = new(L.RayO, 0), Sun = new(s.SunDir.LengthSquared() > 1e-6f ? Vector3.Normalize(s.SunDir) : Vector3.UnitY, 0), SunC = new(s.SunColour * dusk, 0), Amb = new(s.Ambient * dusk, dusk),
            FogC = new(s.FogColour, inside is null /* inside the scene the game's own fog comes after us, and what is there already is learned from the ground */ && s.FogEnd > s.FogStart ? Math.Clamp(s.FogMost, 0, 1) : 0), FogD = new(s.FogStart, s.FogEnd > s.FogStart ? 1 / (s.FogEnd - s.FogStart) : 0, f.Time, L.Cy.Length() * h * .5f),
        };
        if (inside is { } how) { fd.Was = how.Was; fd.Then = new(how.TimeWas, how.MotionNudged ? 1 : 0, how.Nudge.X, how.Nudge.Y); fd.Motion = how.Motion; } given = fd; *(FrameData*)frame.Open(dev, c, 1) = fd; frame.Close(c); Vector2 lo = new(9), hi = new(-9); FillKith(c, L, eye, f, ref lo, ref hi); var sun = new Vector3(fd.Sun.X, fd.Sun.Y, fd.Sun.Z); try { skin?.Fill(c, L, eye, f, sun, dusk, fd.FogD.W, ref lo, ref hi); } catch (Exception e) { skinTrouble = e.Message; skin?.Dispose(); skin = null; } FillPatches(c, L, eye, f); if (within) meadow?.Fill(c, Exact is { Drift: > .004f } late ? L.Wider(1 + MathF.Min(.25f, late.Drift * 1.5f)) : L, eye, f, L.Cy.Length() * h * .5f, ref lo, ref hi); else meadow?.Leave(); if (grow != null) { grow.Body = meadow?.Goes ?? 0; grow.Air = meadow == null ? null : meadow.Air; grow.Fill(c, L, eye, f, L.Cy.Length() * h * .5f, ref lo, ref hi); }
        int n = dotCount = f.Motes.Count; patchCount = f.Shadows.Count + f.Rings.Count; if (n > 0)
        {
            var to = (Dot*)dotF.Open(dev, c, n); float least = .8f / (L.Cy.Length() * h * .5f); foreach (ref var m in CollectionsMarshal.AsSpan(f.Motes)) { var at = m.Pos - eye; if (!float.IsFinite(at.LengthSquared() + m.Size + m.Turn + m.Alpha)) { *to++ = default; continue; } *to++ = new Dot { At = at, R = m.Size, C = new(m.Colour, Math.Clamp(m.Alpha, 0, 1)), Turn = m.Turn, Shape = m.Shape, Glows = m.Additive ? 1 : 0 }; L.Bound(at, MathF.Max(m.Size, least * MathF.Max(.1f, L.W(at))) * 1.6f, ref lo, ref hi); } dotF.Close(c);
        }
        lo -= new Vector2(L.Slack); hi += new Vector2(L.Slack); lo = Vector2.Max(lo, new(-1)); hi = Vector2.Min(hi, new(1)); rect = default; if (hi.X <= lo.X || hi.Y <= lo.Y) return; rect.left = Math.Max(0, (int)((lo.X * .5f + .5f) * w) - 3); rect.right = Math.Min((int)w, (int)((hi.X * .5f + .5f) * w) + 4); rect.top = Math.Max(0, (int)((.5f - hi.Y * .5f) * h) - 3); rect.bottom = Math.Min((int)h, (int)((.5f - lo.Y * .5f) * h) + 4);
    }
    /// <summary>1 by day, down to a little over half at night. A zone darkens more than the light we are told of, and pale kith would shine in it as if lit from inside.</summary>
    static float Dusk(in SceneLight s) { var grey = new Vector3(.3f, .59f, .11f); float t = Math.Clamp((Vector3.Dot(s.Ambient + s.SunColour * .62f, grey) - .72f) / .42f, 0, 1); return .58f + .42f * t * t * (3 - 2 * t); }
    void FillKith(ID3D11DeviceContext* c, in Lens L, Vector3 eye, WorldFrame f, ref Vector2 lo, ref Vector2 hi)
    {
        var all = CollectionsMarshal.AsSpan(f.Kith); count = solid = 0; if (pick.Length < all.Length) { int n = Math.Max(all.Length, pick.Length * 2); pick = new Shape?[n]; order = new int[n]; keys = new float[n]; } int parts = 0; Waiting = 0; long late = Stopwatch.GetTimestamp() + Stopwatch.Frequency * 3 / 1000;
        for (int i = 0; i < all.Length; i++)
        {
            ref var k = ref all[i]; if (k.Mesh is null || skin != null && k.Mesh.Skin is not null || k.Mesh.Parts.Length == 0 || k.Mesh.I.Length == 0 || !float.IsFinite(k.Centre.LengthSquared() + k.Radius) || !(k.Alpha > .004f) || k.PartsAt < 0 || k.PartsAt + k.Mesh.Parts.Length > f.PartCount) continue; var s = Find(k.Mesh, ref late); if (s is null) { Waiting++; continue; } Vector2 a = new(9), b = new(-9);
            for (int p = 0; p < s.Balls.Length; p++) { var v = s.Balls[p]; if (v.W <= 0) continue; ref var m = ref f.Parts[k.PartsAt + p]; float big = MathF.Sqrt(MathF.Max(m.M11 * m.M11 + m.M12 * m.M12 + m.M13 * m.M13, MathF.Max(m.M21 * m.M21 + m.M22 * m.M22 + m.M23 * m.M23, m.M31 * m.M31 + m.M32 * m.M32 + m.M33 * m.M33))); L.Bound(Vector3.Transform(new Vector3(v.X, v.Y, v.Z), m) - eye, v.W * big + .03f, ref a, ref b); }
            if (!(b.X > -1 && b.Y > -1 && a.X < 1 && a.Y < 1)) continue; lo = Vector2.Min(lo, a); hi = Vector2.Max(hi, b); pick[i] = s; bool whole = k.Alpha > .996f;
            // Solid ones by shape, so that many are drawn at once. Fading ones after them, the furthest first.
            order[count] = i; keys[count++] = whole ? s.Id : 1e7f - Math.Min(1e6f, Vector3.Distance(k.Centre, eye)); if (whole) solid++; parts += k.Mesh.Parts.Length;
        }
        if (count == 0) return; Array.Sort(keys, order, 0, count); Number(count); var to = (Creature*)kithF.Open(dev, c, count); Vector4* room; try { room = (Vector4*)partF.Open(dev, c, parts); } catch { kithF.Close(c); throw; } uint at = 0;
        for (int n = 0; n < count; n++)
        {
            ref var k = ref all[order[n]]; float h = MathF.Max(.05f, k.Mesh.Height); to[n] = new Creature { Alpha = n < solid ? 1 : Math.Min(1, k.Alpha), Flash = k.Flash, Dim = k.Dim, Time = (k.Time + k.Seed * 7.3f) % 3600, FlashC = k.FlashColor == default ? Vector3.One : k.FlashColor, InvH = 1 / h, Prismatic = k.Prismatic ? 1 : 0, Elder = k.Elder ? 1 : 0, Push = h * .16f, Parts = at };
            for (int p = 0; p < k.Mesh.Parts.Length; p++, at++) { ref var m = ref f.Parts[k.PartsAt + p]; *room++ = new(m.M11, m.M21, m.M31, m.M41 - eye.X); *room++ = new(m.M12, m.M22, m.M32, m.M42 - eye.Y); *room++ = new(m.M13, m.M23, m.M33, m.M43 - eye.Z); }
        }
        kithF.Close(c); partF.Close(c);
    }
    void FillPatches(ID3D11DeviceContext* c, in Lens L, Vector3 eye, WorldFrame f)
    {
        int n = f.Shadows.Count + f.Rings.Count; roundCount = f.Shadows.Count; ringCount = f.Rings.Count; darkLo = new(9); darkHi = new(-9); if (n == 0) return; var to = (Patch*)patchF.Open(dev, c, n);
        int sn = 0; foreach (ref var s in CollectionsMarshal.AsSpan(f.Shadows)) { float h = MathF.Max(.05f, s.Height); var box = L.Box(s.Centre - eye, s.Radius, h); if (box != default) { darkLo = Vector2.Min(darkLo, new(box.X, box.Y)); darkHi = Vector2.Max(darkHi, new(box.Z, box.W)); } *to++ = new Patch { Rect = box, At = s.Centre - eye, R = s.Radius, C = new(0, 0, 0, Math.Clamp(s.Alpha, 0, 1) * (skin?.Patch(sn) ?? 1)), Height = h }; sn++; }
        foreach (ref var r in CollectionsMarshal.AsSpan(f.Rings)) *to++ = new Patch { Rect = L.Box(r.Centre - eye, r.Outer, 1.2f), At = r.Centre - eye, R = r.Outer, C = new(r.Colour, Math.Clamp(r.Alpha, 0, 1)), Inner = r.Inner, Height = 1.2f, Ring = 1 }; patchF.Close(c);
    }
    /// <summary>The numbers 0, 1, 2... one for each kith drawn, because a shader is not told where a batch starts.</summary>
    void Number(int n) { if (n <= numberRoom) return; Gpu.Free(ref numbers); numberRoom = 0; int room = (int)BitOperations.RoundUpToPowerOf2((uint)Math.Max(256, n)); var a = new uint[room]; for (int i = 0; i < room; i++) a[i] = (uint)i; fixed (uint* p = a) numbers = Gpu.Buffer(dev, (uint)room * 4, Gpu.Vertex, p); numberRoom = room; }
    /// <summary>Makes every shape a frame needs right away, for when there is time to spare. Draw makes only a few a frame.</summary>
    public void Ready(WorldFrame f) { long late = long.MaxValue; foreach (var k in f.Kith) if (k.Mesh is not null && (skin is null || k.Mesh.Skin is null)) Find(k.Mesh, ref late); skin?.Ready(f); grow?.Ready(f); }
    Shape? Find(KithMesh m, ref long late)
    {
        if (shapes.TryGetValue(m, out var s)) { s.Used = ticks; return s; } if (late == 0) return null; if (shapes.Count >= 160) foreach (var (k, old) in shapes) if (ticks - old.Used > 1800) { old.Free(); shapes.Remove(k); }
        // Should the painter of sculpted kith have failed, this one draws them, and then their furthest level will do.
        var from = m.Skin is { } whole ? KithSkin.Stiff(whole.Levels[^1]) : m.V; var ix0 = m.Skin is { } w2 ? w2.Levels[^1].I : m.I;
        // The outline needs one direction for each corner, even where faces have their own, or it comes apart there.
        var smooth = new Dictionary<(int, int, int, int), Vector3>(from.Length); static (int, int, int, int) At(in Vtx x) => ((int)MathF.Round(x.P.X * 2000), (int)MathF.Round(x.P.Y * 2000), (int)MathF.Round(x.P.Z * 2000), x.Part); foreach (ref var x in from.AsSpan()) { var q = At(x); smooth[q] = smooth.GetValueOrDefault(q) + x.N; }
        var v = new Corner[from.Length]; var mn = new Vector3[m.Parts.Length]; var mx = new Vector3[m.Parts.Length]; Array.Fill(mn, new(1e9f)); Array.Fill(mx, new(-1e9f)); s = new Shape { Id = ++nextId, Used = ticks, Count = (uint)ix0.Length, Balls = new Vector4[m.Parts.Length] };
        for (int i = 0; i < v.Length; i++) { ref var x = ref from[i]; var o = smooth[At(x)]; v[i] = new Corner { P = x.P, Bias = x.Bias, N = x.N, Part = (uint)x.Part, C = x.C, Glow = x.Glow, O = o.LengthSquared() > .01f ? Vector3.Normalize(o) : x.N }; mn[x.Part] = Vector3.Min(mn[x.Part], x.P); mx[x.Part] = Vector3.Max(mx[x.Part], x.P); }
        for (int i = 0; i < mn.Length; i++) if (mx[i].X >= mn[i].X) s.Balls[i] = new((mn[i] + mx[i]) / 2, Vector3.Distance(mn[i], mx[i]) / 2 + .001f);
        try { fixed (Corner* p = v) s.V = Gpu.Buffer(dev, (uint)(v.Length * sizeof(Corner)), Gpu.Vertex, p); fixed (ushort* p = ix0) s.I = Gpu.Buffer(dev, (uint)ix0.Length * 2, Gpu.Index, p); } catch { s.Free(); throw; } if (Stopwatch.GetTimestamp() > late) late = 0; return shapes[m] = s;
    }

    // --- Drawing ---
    /// <summary>Asks the depth for Watch, the same way our own shaders do. When that fails, only the asking stops.</summary>
    void Sound(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth, WorldFrame f, in Matrix4x4 viewProj, Vector3 eye)
    {
        if (depth == null || Watch is not { } w) return; try
        {
            var ask = w.Ask(c, f, viewProj, eye); if (ask.Length == 0) return; if (spotsR == null) { const DXGI_FORMAT F = DXGI_FORMAT.DXGI_FORMAT_R32G32B32A32_FLOAT; spots = Gpu.Texture(dev, Arrival.Points, 1, F, Gpu.Target); spotsR = Gpu.TargetView(dev, spots, F); }
            var to = new Span<Vector4>(spotF.Open(dev, c, Arrival.Points), Arrival.Points); to.Clear(); ask.CopyTo(to); spotF.Close(c); var vp = new D3D11_VIEWPORT { Width = Arrival.Points, Height = 1, MaxDepth = 1 }; c->RSSetViewports(1, &vp); Scissor(c, new RECT { right = Arrival.Points, bottom = 1 }); var cb = Constants; c->VSSetConstantBuffers(Saved.Slot, 1, &cb); c->PSSetConstantBuffers(Saved.Slot, 1, &cb);
            var r = spotsR; c->OMSetRenderTargets(1, &r, null); Views(c, depth, spotF.V, null); Whole(c, spotPs, set); c->OMSetRenderTargets(0, null, null); w.Answered(c, spots);
        }
        catch { Watch = null; }
    }
    void Paint(ID3D11DeviceContext* c, ID3D11RenderTargetView* onto, ID3D11BlendState* mix, ID3D11ShaderResourceView* depth, uint w, uint h, RECT rect)
    {
        var vp = new D3D11_VIEWPORT { Width = w, Height = h, MaxDepth = 1 }; c->RSSetViewports(1, &vp); var cb = Constants; c->VSSetConstantBuffers(Saved.Slot, 1, &cb); c->PSSetConstantBuffers(Saved.Slot, 1, &cb); if (meadow is { Shown: > 0 }) { meadow.Learn(c, mix == overColour ? onto : null, depth, flat, off, w, h); c->RSSetViewports(1, &vp); } bool any = rect.right > rect.left && rect.bottom > rect.top; if (skin != null) { skin.PaintSun(c, set); skin.PaintUnder(c, mix == overColour ? onto : null, depth, lens, lens.Cy.Length() * h * .5f, w, h); skin.PaintOpen(c, mix == overColour ? onto : null, depth, w, h); c->RSSetViewports(1, &vp); }
        if (any)
        {
            var r = oursR; c->OMSetRenderTargets(1, &r, oursD); var clear = stackalloc float[4]; c->ClearRenderTargetView(oursR, clear); c->ClearDepthStencilView(oursD, 1, 0, 0); Scissor(c, rect); Stirring(c, true); grow?.PaintPlants(c, depth, flat, write, set); meadow?.Paint(c, depth, flat, write, set); Stirring(c, false); if (count > 0) PaintKith(c, depth); if (skin is { CanStir: true }) Stirring(c, true, false); skin?.Paint(c, depth, flat, front, write, same, set, over, none); Stirring(c, false); grow?.PaintGlow(c, depth, flat, test, over);
            if (dotCount > 0) { Views(c, depth, dotF.V, null); Quads(c, dotVs, dotPs, over, test, dotCount); }
        }
        c->OMSetRenderTargets(1, &onto, null); if (grow is { Shown: > 0 }) { Scissor(c, rect); grow.PaintSoil(c, depth, flat, off, mix); } PaintDark(c, onto, mix, depth, w, h); if (ringCount > 0) { Views(c, depth, patchF.V, null); Scissor(c, new RECT { right = (int)w, bottom = (int)h }); Quads(c, patchVs, patchPs, mix, off, patchCount); }
        if (any) { Views(c, null, oursV, null); Scissor(c, rect); Whole(c, joinPs, mix); }
    }
    /// <summary>Everything that darkens the ground, first into a mask that keeps the darkest, so that in a crowd two shadows over each other are one, and then onto the picture at once.</summary>
    void PaintDark(ID3D11DeviceContext* c, ID3D11RenderTargetView* onto, ID3D11BlendState* mix, ID3D11ShaderResourceView* depth, uint w, uint h)
    {
        bool falls = skin is { Falls: true }; if (!falls && roundCount == 0) return; var (lo, hi) = (darkLo, darkHi); if (falls) { var (a, b) = skin!.Reach; lo = Vector2.Min(lo, a); hi = Vector2.Max(hi, b); } if (!(hi.X > lo.X && hi.Y > lo.Y)) return;
        if (mask == null || mw != w || mh != h) { FreeMask(); const DXGI_FORMAT F = DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM; mask = Gpu.Texture(dev, w, h, F, Gpu.Target | Gpu.Shader); maskR = Gpu.TargetView(dev, mask, F); maskV = Gpu.View(dev, mask, F); mw = w; mh = h; }
        var rect = new RECT { left = Math.Max(0, (int)((lo.X * .5f + .5f) * w) - 1), right = Math.Min((int)w, (int)((hi.X * .5f + .5f) * w) + 2), top = Math.Max(0, (int)((.5f - hi.Y * .5f) * h) - 1), bottom = Math.Min((int)h, (int)((.5f - lo.Y * .5f) * h) + 2) };
        Views(c, null, null, null); var r = maskR; c->OMSetRenderTargets(1, &r, null); var clear = stackalloc float[4]; c->ClearRenderTargetView(maskR, clear); Scissor(c, rect); if (falls) skin!.PaintGround(c, depth, flat, off, most); if (roundCount > 0) { Views(c, depth, patchF.V, null); Quads(c, darkVs, darkPs, most, off, patchCount); }
        c->OMSetRenderTargets(1, &onto, null); Views(c, depth, maskV, skin != null ? skin.Before : null); Whole(c, layPs, mix); Views(c, null, null, null);
    }
    void FreeMask() { Gpu.Free(ref maskV); Gpu.Free(ref maskR); Gpu.Free(ref mask); mw = mh = 0; }
    void PaintKith(ID3D11DeviceContext* c, ID3D11ShaderResourceView* depth)
    {
        Views(c, depth, kithF.V, partF.V); c->IASetInputLayout(layout); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->OMSetBlendState(set, null, ~0u); c->OMSetDepthStencilState(write, 0);
        for (int pass = 0; pass < 2 && solid > 0; pass++) { Skin(c, pass == 1, true); for (int i = 0; i < solid;) { var s = pick[order[i]]!; int j = i + 1; while (j < solid && pick[order[j]] == s) j++; Batch(c, s, i, j - i); i = j; } }
        // Fading ones: first only how near they are, then their colour where that is the nearest, so their insides never show.
        for (int i = solid; i < count; i++) { var s = pick[order[i]]!; c->OMSetBlendState(none, null, ~0u); c->OMSetDepthStencilState(write, 0); for (int pass = 0; pass < 2; pass++) { Skin(c, pass == 1, true); Batch(c, s, i, 1); } c->OMSetBlendState(over, null, ~0u); c->OMSetDepthStencilState(same, 0); for (int pass = 0; pass < 2; pass++) { Skin(c, pass == 1, true); Batch(c, s, i, 1); } }
    }
    void Skin(ID3D11DeviceContext* c, bool hull, bool colour) { c->VSSetShader(hull ? hullVs : bodyVs, null, 0); c->PSSetShader(colour ? hull ? hullPs : bodyPs : null, null, 0); c->RSSetState(hull ? back : front); }
    void Batch(ID3D11DeviceContext* c, Shape s, int first, int n) { var v = stackalloc ID3D11Buffer*[2]; v[0] = s.V; v[1] = numbers; var a = stackalloc uint[4]; a[0] = (uint)sizeof(Corner); a[1] = 4; a[2] = a[3] = 0; c->IASetVertexBuffers(0, 2, v, a, a + 2); c->IASetIndexBuffer(s.I, DXGI_FORMAT.DXGI_FORMAT_R16_UINT, 0); c->DrawIndexedInstanced(s.Count, (uint)n, 0, 0, (uint)first); }
    void Quads(ID3D11DeviceContext* c, ID3D11VertexShader* v, ID3D11PixelShader* p, ID3D11BlendState* mix, ID3D11DepthStencilState* z, int n) { c->IASetInputLayout(null); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLESTRIP); c->VSSetShader(v, null, 0); c->PSSetShader(p, null, 0); c->RSSetState(flat); c->OMSetBlendState(mix, null, ~0u); c->OMSetDepthStencilState(z, 0); c->DrawInstanced(4, (uint)n, 0, 0); }
    void Whole(ID3D11DeviceContext* c, ID3D11PixelShader* p, ID3D11BlendState* mix) { c->IASetInputLayout(null); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->VSSetShader(wholeVs, null, 0); c->PSSetShader(p, null, 0); c->RSSetState(flat); c->OMSetBlendState(mix, null, ~0u); c->OMSetDepthStencilState(off, 0); c->Draw(3, 0); }
    static void Views(ID3D11DeviceContext* c, ID3D11ShaderResourceView* a, ID3D11ShaderResourceView* b, ID3D11ShaderResourceView* d) { var v = stackalloc ID3D11ShaderResourceView*[3]; v[0] = a; v[1] = b; v[2] = d; c->VSSetShaderResources(0, 3, v); c->PSSetShaderResources(0, 3, v); }
    static void Scissor(ID3D11DeviceContext* c, RECT r) => c->RSSetScissorRects(1, &r);

    // --- Textures, ours and the game's ---
    /// <summary>How large the picture behind a view is and what it holds. Throws when it can't be drawn on.</summary>
    void Look(ID3D11RenderTargetView* onto, out uint w, out uint h, out bool linear)
    {
        var p = Gpu.PictureOf(onto); if (p.Samples != 1) throw new InvalidOperationException($"Can't draw on this picture ({p.Format}, {p.Samples} samples)"); uint can = 0; if (dev->CheckFormatSupport(p.Format, &can).FAILED || (can & 0x8000) == 0) throw new InvalidOperationException($"Can't blend on {p.Format}");
        w = p.W; h = p.H; linear = Gpu.Srgb(p.Format) || FloatIsLinear && p.Format is (DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_FLOAT or DXGI_FORMAT.DXGI_FORMAT_R32G32B32A32_FLOAT or DXGI_FORMAT.DXGI_FORMAT_R11G11B10_FLOAT);
    }
    ID3D11ShaderResourceView* FindDepth(ID3D11Texture2D* t, ID3D11DeviceContext* c, ref Vector2 scene)
    {
        D3D11_TEXTURE2D_DESC d; t->GetDesc(&d); if (!(scene.X >= 1 && scene.X <= d.Width)) scene.X = d.Width; if (!(scene.Y >= 1 && scene.Y <= d.Height)) scene.Y = d.Height; scene = new(MathF.Floor(scene.X + .01f), MathF.Floor(scene.Y + .01f)); ref var h = ref Slot(depths, t, d, out bool known); if (known) return h.Srv;
        var (read, copy) = Gpu.DepthFormats(d.Format); if (read == DXGI_FORMAT.DXGI_FORMAT_UNKNOWN || d.SampleDesc.Count != 1) throw new InvalidOperationException($"Can't read this depth ({d.Format}, {d.SampleDesc.Count} samples)"); bool typed = d.Format is DXGI_FORMAT.DXGI_FORMAT_D24_UNORM_S8_UINT or DXGI_FORMAT.DXGI_FORMAT_D32_FLOAT or DXGI_FORMAT.DXGI_FORMAT_D32_FLOAT_S8X24_UINT or DXGI_FORMAT.DXGI_FORMAT_D16_UNORM;
        // A depth texture that was not made to be read is copied each frame into one that was.
        if ((d.BindFlags & Gpu.Shader) == 0 || typed) { if (d.ArraySize != 1 || d.MipLevels != 1) throw new InvalidOperationException("Can't copy this depth"); h.Copy = Gpu.Texture(dev, d.Width, d.Height, copy, Gpu.Shader); } try { h.Srv = Gpu.View(dev, h.Copy != null ? h.Copy : t, read); } catch { h.Free(); throw; } h.Key = t; h.W = d.Width; h.H = d.Height; h.F = d.Format; return h.Srv;
    }
    void CopyDepth(ID3D11DeviceContext* c, ID3D11Texture2D* t) { if (t != null) foreach (ref var h in depths.AsSpan()) if (h.Key == t && h.Used == ticks && h.Copy != null) c->CopyResource((ID3D11Resource*)h.Copy, (ID3D11Resource*)t); }
    /// <summary>The place kept for a texture, or the one unused longest, emptied. An address alone proves nothing: it may be a new texture by now.</summary>
    ref Held Slot(Held[] all, void* t, in D3D11_TEXTURE2D_DESC d, out bool known)
    {
        int old = 0; for (int i = 0; i < all.Length; i++) { ref var h = ref all[i]; if (h.Key == t && h.W == d.Width && h.H == d.Height && h.F == d.Format) { h.Used = ticks; known = true; return ref h; } if (h.Key != null && ticks - h.Used > 240) h.Free(); if (all[old].Key != null && (h.Key == null || h.Used < all[old].Used)) old = i; }
        known = false; all[old].Free(); all[old].Used = ticks; return ref all[old];
    }
    void Room(uint w, uint h)
    {
        bool read = inside is not null; /* only then is our own depth read again, and a depth that can be read may cost the card more */ if (oursD != null && (ow == w && oh == h || read && ow >= w && oh >= h) && (!read || oursZV != null)) return; if (read) { w = Math.Max(w, ow); h = Math.Max(h, oh); } FreeOurs(); const DXGI_FORMAT F = DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM; ours = Gpu.Texture(dev, w, h, F, Gpu.Target | Gpu.Shader, 4); oursR = Gpu.TargetView(dev, ours, F, true); oursV = Gpu.View(dev, ours, F, true);
        oursZ = Gpu.Texture(dev, w, h, read ? DXGI_FORMAT.DXGI_FORMAT_R32_TYPELESS : DXGI_FORMAT.DXGI_FORMAT_D32_FLOAT, read ? Gpu.Depth | Gpu.Shader : Gpu.Depth, 4); var zd = new D3D11_DEPTH_STENCIL_VIEW_DESC { Format = DXGI_FORMAT.DXGI_FORMAT_D32_FLOAT, ViewDimension = D3D11_DSV_DIMENSION.D3D11_DSV_DIMENSION_TEXTURE2DMS }; ID3D11DepthStencilView* z = null; Gpu.Check(dev->CreateDepthStencilView((ID3D11Resource*)oursZ, &zd, &z), "CreateDepthStencilView"); oursD = z; if (read) oursZV = Gpu.View(dev, oursZ, DXGI_FORMAT.DXGI_FORMAT_R32_FLOAT, true); ow = w; oh = h;
    }
    void FreeOurs() { FreeStir(); Gpu.Free(ref oursZV); Gpu.Free(ref oursD); Gpu.Free(ref oursV); Gpu.Free(ref oursR); Gpu.Free(ref oursZ); Gpu.Free(ref ours); ow = oh = 0; }
    void FreeApart() { Gpu.Free(ref plainV); Gpu.Free(ref plainR); Gpu.Free(ref plain); Gpu.Free(ref apartV); Gpu.Free(ref apartR); Gpu.Free(ref apart); aw = ah = 0; }
    /// <summary>Lets go of every view of the game's textures, and of everything as large as the screen. Before ResizeBuffers.</summary>
    public void ReleaseTargets() { FreeScene(); foreach (ref var h in depths.AsSpan()) h.Free(); FreeOurs(); FreeApart(); FreeMask(); skin?.ReleaseTargets(); meadow?.ReleaseTargets(); }
    public void Dispose()
    {
        if (dev == null) return; ReleaseTargets(); FreeInside(); grow?.Dispose(); meadow?.Dispose(); meadow = null; skin?.Dispose(); skin = null; grow = null; foreach (var s in shapes.Values) s.Free(); shapes.Clear(); frame.Free(); kithF.Free(); partF.Free(); patchF.Free(); dotF.Free(); spotF.Free(); Gpu.Free(ref spotsR); Gpu.Free(ref spots); Gpu.Free(ref spotPs); Gpu.Free(ref numbers); Gpu.Free(ref bodyVs); Gpu.Free(ref hullVs); Gpu.Free(ref patchVs); Gpu.Free(ref darkVs); Gpu.Free(ref darkPs); Gpu.Free(ref layPs); Gpu.Free(ref most); Gpu.Free(ref dotVs); Gpu.Free(ref wholeVs); Gpu.Free(ref bodyPs); Gpu.Free(ref hullPs); Gpu.Free(ref patchPs); Gpu.Free(ref dotPs); Gpu.Free(ref joinPs); Gpu.Free(ref straightPs);
        Gpu.Free(ref layout); Gpu.Free(ref front); Gpu.Free(ref back); Gpu.Free(ref flat); Gpu.Free(ref write); Gpu.Free(ref same); Gpu.Free(ref test); Gpu.Free(ref off); Gpu.Free(ref set); Gpu.Free(ref over); Gpu.Free(ref overColour); Gpu.Free(ref none); saved?.Dispose(); saved = null; Gpu.Free(ref dev);
    }
}

/// <summary>A camera taken apart, with everything measured from the eye. World coordinates run into the thousands, and a float has too few digits for those and for a whisker.</summary>
struct Lens
{
    public Matrix4x4 VP; public Vector3 Cx, Cy, Cw, RayX, RayY, Ray0, RayO; public float A, InvB, Tx, Ty, Tw, Lw; public bool Fine;
    /// <summary>How far, as a part of half the screen, the picture's own camera may be from this one: every box on screen is that much larger.</summary>
    public float Slack;
    public static Lens Of(in Matrix4x4 m, Vector3 eye, bool reversed)
    {
        var L = new Lens { Cx = new(m.M11, m.M21, m.M31), Cy = new(m.M12, m.M22, m.M32), Cw = new(m.M14, m.M24, m.M34) }; var cz = new Vector3(m.M13, m.M23, m.M33);
        static double Dot(Vector3 c, Vector3 e, float t) => (double)c.X * e.X + (double)c.Y * e.Y + (double)c.Z * e.Z + t; double tx = Dot(L.Cx, eye, m.M41), ty = Dot(L.Cy, eye, m.M42), tz = Dot(cz, eye, m.M43), tw = Dot(L.Cw, eye, m.M44);
        // The eye should come out at exactly nothing. What is left is rounding in the matrix we were given, which would make kith tremble.
        double near = 2e-6 * (eye.Length() + 1) * (1 + L.Cy.Length()); if (Math.Abs(tx) < near && Math.Abs(ty) < near && Math.Abs(tw) < near) tx = ty = tw = 0; L.Tx = (float)tx; L.Ty = (float)ty; L.Tw = (float)tw;
        L.VP = new(m.M11, m.M12, 0, m.M14, m.M21, m.M22, 0, m.M24, m.M31, m.M32, 0, m.M34, L.Tx, L.Ty, 0, L.Tw); L.Lw = L.Cw.Length(); float det = Vector3.Dot(L.Cx, Vector3.Cross(L.Cy, L.Cw)); if (!(MathF.Abs(det) > 1e-9f)) return L;
        L.RayX = Vector3.Cross(L.Cy, L.Cw) / det; L.RayY = Vector3.Cross(L.Cw, L.Cx) / det; L.Ray0 = Vector3.Cross(L.Cx, L.Cy) / det; L.RayO = -(L.RayX * L.Tx + L.RayY * L.Ty + L.Ray0 * L.Tw);
        // Depth is a + b / distance. If the matrix has near and far the other way round from the texture, turn them.
        double a = Vector3.Dot(cz, L.Cw) / (double)L.Cw.LengthSquared(), b = tz - a * tw; if (b > 0 != reversed) { double n, far; if (reversed) { n = -b / a; far = 1 - a > 1e-7 ? b / (1 - a) : 1e9; if (far <= 0) far = 1e9; a = -n / (far - n); b = n * far / (far - n); } else { n = b / (1 - a); far = a < -1e-12 ? -b / a : 1e9; a = far / (far - n); b = -n * far / (far - n); } }
        L.A = (float)a; L.InvB = (float)(1 / b); L.Fine = float.IsFinite(L.A) && float.IsFinite(L.InvB) && L.InvB != 0; return L;
    }
    /// <summary>The same with a little more in sight all round, for choosing what to draw when the picture's own camera is another.</summary>
    public readonly Lens Wider(float by) => this with { Cx = Cx / by, Cy = Cy / by, Tx = Tx / by, Ty = Ty / by };
    public readonly float W(Vector3 p) => Vector3.Dot(p, Cw) + Tw;
    /// <summary>Whether a ball can show on screen, by the four sides of what the camera sees: 0 no, 1 in part, 2 the whole of it. Sharper than Bound for what is large or beside the camera.</summary>
    public readonly int Sees(Vector3 p, float r)
    {
        float w = W(p); if (w < -r * Lw) return 0; float x = Vector3.Dot(p, Cx) + Tx, y = Vector3.Dot(p, Cy) + Ty, a = (w - x) / (Cw - Cx).Length(), b = (w + x) / (Cw + Cx).Length(), c = (w - y) / (Cw - Cy).Length(), d = (w + y) / (Cw + Cy).Length(), least = MathF.Min(MathF.Min(a, b), MathF.Min(c, d)); return least < -r ? 0 : least > r ? 2 : 1;
    }
    /// <summary>Widens lo-hi by where a ball shows on screen, from -1 to 1.</summary>
    public readonly void Bound(Vector3 p, float r, ref Vector2 lo, ref Vector2 hi)
    {
        float w = W(p), e = r * Lw; if (!(w + e > .05f)) return; if (w - e < .06f) { lo = new(-1); hi = new(1); return; } float x = Vector3.Dot(p, Cx) + Tx, y = Vector3.Dot(p, Cy) + Ty, rx = r * Cx.Length(), ry = r * Cy.Length(), n = 1 / (w - e), f = 1 / (w + e);
        lo = Vector2.Min(lo, new(MathF.Min((x - rx) * n, (x - rx) * f), MathF.Min((y - ry) * n, (y - ry) * f))); hi = Vector2.Max(hi, new(MathF.Max((x + rx) * n, (x + rx) * f), MathF.Max((y + ry) * n, (y + ry) * f)));
    }
    /// <summary>The part of the screen that can hold an upright box: left, bottom, right, top.</summary>
    public readonly Vector4 Box(Vector3 p, float r, float h)
    {
        Vector2 lo = new(9), hi = new(-9); for (int i = 0; i < 8; i++) { var q = p + new Vector3((i & 1) == 0 ? -r : r, (i & 2) == 0 ? -h : h, (i & 4) == 0 ? -r : r); float w = W(q); if (w < .05f) { if (W(p) < -(r + h) * 2) return default; return new(-1, -1, 1, 1); } var s = new Vector2(Vector3.Dot(q, Cx) + Tx, Vector3.Dot(q, Cy) + Ty) / w; lo = Vector2.Min(lo, s); hi = Vector2.Max(hi, s); } lo -= new Vector2(Slack); hi += new Vector2(Slack);
        lo = Vector2.Clamp(lo - new Vector2(.004f), new(-1), new(1)); hi = Vector2.Clamp(hi + new Vector2(.004f), new(-1), new(1)); return new(lo, hi.X, hi.Y);
    }
}
