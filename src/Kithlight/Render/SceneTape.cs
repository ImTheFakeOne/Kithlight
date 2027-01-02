using System.Globalization; using System.Numerics; using System.Text; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows; using static TerraFX.Interop.DirectX.DXGI_FORMAT;
namespace Kithlight.Render;

/// <summary>
/// One frame of the game's, written down for us to learn from: every change of target with all its pictures, their formats and what the game calls them, how each pass blends, tests depth and what it reads,
/// and what stands in a few spots of the pictures that matter (normals, motion, the lit scene, depth), with the cameras of that frame and the one before. From those the meaning and sign of a picture can be worked out.
/// Nothing of it is a picture to look at: fifteen spots each. It runs for one frame, only when asked for with /kith render frame. Everything it asks the context for is let go at once.
/// </summary>
sealed unsafe class SceneTape : IDisposable
{
    public const int Across = 5, Down = 3, Spots = Across * Down; const int Most = 90000;
    struct Probe { public string Name; public DXGI_FORMAT F; public ID3D11Texture2D* T; public int W, H; public bool Whole; }
    readonly StringBuilder o = new(); readonly Dictionary<nint, string> names = new(); readonly IReadOnlyDictionary<nint, string> known; readonly Vector2 size, screen; readonly List<Probe> probes = new(); ID3D11Buffer* constants; string constantsAt = ""; int age, passes; public bool Closed { get; private set; } public int Passes => passes;
    /// <summary>known: the game's own names for its pictures. size: the part of the scene's pictures in use.</summary>
    public SceneTape(IReadOnlyDictionary<nint, string> known, Vector2 size, Vector2 screen) { this.known = known; this.size = size; this.screen = screen; }
    static string S(float v) => v.ToString("G6", CultureInfo.InvariantCulture); static string Short(DXGI_FORMAT f) => f.ToString().Replace("DXGI_FORMAT_", "");
    public void Say(string line) { if (o.Length < Most) o.Append(line).Append('\n'); }
    public void Say(string name, in Matrix4x4 m) => Say($"{name}: {S(m.M11)} {S(m.M12)} {S(m.M13)} {S(m.M14)} | {S(m.M21)} {S(m.M22)} {S(m.M23)} {S(m.M24)} | {S(m.M31)} {S(m.M32)} {S(m.M33)} {S(m.M34)} | {S(m.M41)} {S(m.M42)} {S(m.M43)} {S(m.M44)}");

    string Name(ID3D11Resource* r)
    {
        if (names.TryGetValue((nint)r, out var n)) return n; D3D11_RESOURCE_DIMENSION kind; r->GetType(&kind); if (kind != D3D11_RESOURCE_DIMENSION.D3D11_RESOURCE_DIMENSION_TEXTURE2D) n = kind == D3D11_RESOURCE_DIMENSION.D3D11_RESOURCE_DIMENSION_BUFFER ? "buffer" : "volume";
        else { D3D11_TEXTURE2D_DESC d; ((ID3D11Texture2D*)r)->GetDesc(&d); n = $"T{names.Count + 1:00}({d.Width}x{d.Height}{(d.ArraySize > 1 ? "x" + d.ArraySize : "")} {Short(d.Format)}{(known.TryGetValue((nint)r, out var k) ? " " + k : "")})"; } return names[(nint)r] = n;
    }
    string Of(ID3D11View* v) { if (v == null) return "-"; ID3D11Resource* r = null; v->GetResource(&r); if (r == null) return "?"; var n = Name(r); r->Release(); return n; }

    /// <summary>The game is about to set these targets.</summary>
    public void Enter(uint n, ID3D11RenderTargetView** colours, ID3D11DepthStencilView* depth, string note)
    {
        if (Closed || o.Length > Most) return; passes++; var s = new StringBuilder().Append(passes).Append(": ").Append(n).Append(" colours "); for (uint i = 0; i < n && i < 8; i++) s.Append(i > 0 ? " + " : "").Append(Of(colours == null ? null : (ID3D11View*)colours[i])); Say(s.Append("  depth ").Append(Of((ID3D11View*)depth)).Append(note).ToString());
    }
    /// <summary>How the last thing drawn on the targets that are bound now was drawn.</summary>
    public void Leave(ID3D11DeviceContext* c)
    {
        if (Closed || o.Length > Most) return; var s = new StringBuilder("      "); ID3D11BlendState* b = null; float* f = stackalloc float[4]; uint u; c->OMGetBlendState(&b, f, &u); if (b != null) { D3D11_BLEND_DESC d; b->GetDesc(&d); b->Release(); ref var t = ref d.RenderTarget[0]; s.Append(t.BlendEnable ? $"blend {(int)t.SrcBlend}/{(int)t.DestBlend}/{(int)t.BlendOp} alpha {(int)t.SrcBlendAlpha}/{(int)t.DestBlendAlpha}" : "no blend").Append($" mask {t.RenderTargetWriteMask:X}"); if (d.IndependentBlendEnable) for (int i = 1; i < 5; i++) s.Append($",{(d.RenderTarget[i].BlendEnable ? "b" : "")}{d.RenderTarget[i].RenderTargetWriteMask:X}"); }
        ID3D11DepthStencilState* z = null; c->OMGetDepthStencilState(&z, &u); if (z != null) { D3D11_DEPTH_STENCIL_DESC d; z->GetDesc(&d); z->Release(); s.Append(d.DepthEnable ? $"; depth {(int)d.DepthFunc}{(d.DepthWriteMask != 0 ? " writes" : "")}" : "; no depth"); if (d.StencilEnable) s.Append($"; stencil ref {u:X} read {d.StencilReadMask:X} write {d.StencilWriteMask:X} func {(int)d.FrontFace.StencilFunc} pass {(int)d.FrontFace.StencilPassOp}"); }
        uint k = 1; D3D11_VIEWPORT vp; c->RSGetViewports(&k, &vp); if (k > 0) s.Append($"; view {S(vp.TopLeftX)},{S(vp.TopLeftY)} {S(vp.Width)}x{S(vp.Height)}"); var v = stackalloc ID3D11ShaderResourceView*[16]; for (int i = 0; i < 16; i++) v[i] = null; c->PSGetShaderResources(0, 16, v); bool any = false;
        for (int i = 0; i < 16; i++) if (v[i] != null) { ID3D11Resource* r = null; v[i]->GetResource(&r); if (r != null) { if (names.ContainsKey((nint)r) || known.ContainsKey((nint)r)) { s.Append(any ? ", " : "; reads ").Append(i).Append('=').Append(Name(r).Split('(')[0]).Append(known.TryGetValue((nint)r, out var q) ? " " + q : ""); any = true; } r->Release(); } v[i]->Release(); } Say(s.ToString());
    }
    /// <summary>Fifteen spots of a picture as it stands now. The scene's depth can only be copied whole.</summary>
    public void Ask(ID3D11DeviceContext* c, ID3D11Device* dev, ID3D11Texture2D* t, string name)
    {
        if (Closed || t == null || probes.Count >= 48) return; D3D11_TEXTURE2D_DESC d; t->GetDesc(&d); if (d.SampleDesc.Count != 1 || d.ArraySize != 1) return; bool whole = (d.BindFlags & Gpu.Depth) != 0; var e = new D3D11_TEXTURE2D_DESC { Width = whole ? d.Width : Spots, Height = whole ? d.Height : 1, MipLevels = whole ? d.MipLevels : 1, ArraySize = 1, Format = d.Format, SampleDesc = new() { Count = 1 }, Usage = D3D11_USAGE.D3D11_USAGE_STAGING, CPUAccessFlags = 0x20000 }; ID3D11Texture2D* to = null; if (dev->CreateTexture2D(&e, null, &to).FAILED) return;
        if (whole) c->CopyResource((ID3D11Resource*)to, (ID3D11Resource*)t); else for (int i = 0; i < Spots; i++) { var (x, y) = At(i, (int)d.Width, (int)d.Height); var box = new D3D11_BOX { left = (uint)x, top = (uint)y, right = (uint)x + 1, bottom = (uint)y + 1, back = 1 }; c->CopySubresourceRegion((ID3D11Resource*)to, 0, (uint)i, 0, 0, (ID3D11Resource*)t, 0, &box); } probes.Add(new() { Name = name + " " + Name((ID3D11Resource*)t), F = d.Format, T = to, W = (int)d.Width, H = (int)d.Height, Whole = whole });
    }
    public void AskConstants(ID3D11DeviceContext* c, ID3D11Device* dev, in CameraPlace at)
    {
        if (Closed || constants != null) return; ID3D11Buffer* b = null; uint first = 0, num = 0; ID3D11DeviceContext1* c1 = null; if (c->QueryInterface(TerraFX.Interop.Windows.Windows.__uuidof<ID3D11DeviceContext1>(), (void**)&c1).SUCCEEDED && c1 != null) { if (at.Stage == 0) c1->VSGetConstantBuffers1((uint)at.Slot, 1, &b, &first, &num); else c1->PSGetConstantBuffers1((uint)at.Slot, 1, &b, &first, &num); c1->Release(); } if (b == null) return;
        D3D11_BUFFER_DESC d; b->GetDesc(&d); uint from = first * 16, n = from < d.ByteWidth ? Math.Min(1024, d.ByteWidth - from) & ~15u : 0; var e = new D3D11_BUFFER_DESC { ByteWidth = 1024, Usage = D3D11_USAGE.D3D11_USAGE_STAGING, CPUAccessFlags = 0x20000 }; ID3D11Buffer* s = null; if (n > 0 && dev->CreateBuffer(&e, null, &s).SUCCEEDED) { var box = new D3D11_BOX { left = from, right = from + n, bottom = 1, back = 1 }; c->CopySubresourceRegion((ID3D11Resource*)s, 0, 0, 0, 0, (ID3D11Resource*)b, 0, &box); constants = s; constantsAt = $"{at}, buffer of {d.ByteWidth}, {n} bytes"; } b->Release();
    }
    /// <summary>The same spot of the scene in a picture of any size: those as large as the scene's are only used in part.</summary>
    (int X, int Y) At(int i, int w, int h) { float u = (i % Across + .5f) / Across, v = (i / Across + .5f) / Down; var used = w >= (int)size.X && h >= (int)size.Y ? size : new(w, h); return (Math.Clamp((int)(u * used.X), 0, w - 1), Math.Clamp((int)(v * used.Y), 0, h - 1)); }
    /// <summary>The frame is over. What was asked for comes some frames later.</summary>
    public void Close() => Closed = true;
    /// <summary>Once a frame after Close. Not null: all is there, and the tape can go.</summary>
    public string? Read(ID3D11DeviceContext* c)
    {
        if (!Closed || ++age < 6) return null; o.Append($"Spots at {string.Join(" ", Enumerable.Range(0, Spots).Select(i => $"{(i % Across + .5f) / Across:0.0##},{(i / Across + .5f) / Down:0.0##}"))} of {size.X}x{size.Y}, screen {screen.X}x{screen.Y}\n");
        foreach (var p in probes) { o.Append(p.Name).Append(':'); D3D11_MAPPED_SUBRESOURCE m; if (c->Map((ID3D11Resource*)p.T, 0, D3D11_MAP.D3D11_MAP_READ, 0, &m).FAILED) { o.Append(" can't be read\n"); continue; } for (int i = 0; i < Spots; i++) { var (x, y) = p.Whole ? At(i, p.W, p.H) : (i, 0); o.Append("  ").Append(Value((byte*)m.pData + (long)y * m.RowPitch, x, p.F, m.RowPitch)); } c->Unmap((ID3D11Resource*)p.T, 0); o.Append('\n'); }
        if (constants != null) { D3D11_MAPPED_SUBRESOURCE m; if (c->Map((ID3D11Resource*)constants, 0, D3D11_MAP.D3D11_MAP_READ, 0, &m).SUCCEEDED) { o.Append("Constants ").Append(constantsAt).Append(':'); for (int i = 0; i < 256; i++) o.Append(i % 16 == 0 ? "\n  " : " ").Append(S(((float*)m.pData)[i])); o.Append('\n'); c->Unmap((ID3D11Resource*)constants, 0); } } return o.ToString();
    }
    /// <summary>One texel as numbers, or as its bytes when the format is none we know.</summary>
    public static string Value(byte* row, int x, DXGI_FORMAT f, uint pitch = uint.MaxValue)
    {
        uint u = (uint)(f is DXGI_FORMAT_R8_UNORM or DXGI_FORMAT_R8_TYPELESS or DXGI_FORMAT_A8_UNORM ? row[x] : f is DXGI_FORMAT_R16_FLOAT or DXGI_FORMAT_R16_UNORM or DXGI_FORMAT_R16_TYPELESS or DXGI_FORMAT_R8G8_UNORM ? ((ushort*)row)[x] : 0); string J(params float[] v) => string.Join(',', v.Select(S)); float H(ushort h) => (float)BitConverter.UInt16BitsToHalf(h); static float Small(uint v, int bits) { uint e = v >> bits, q = v & (1u << bits) - 1; return e == 0 ? q / (float)(1 << bits) * MathF.Pow(2, -14) : e == 31 ? float.PositiveInfinity : (1 + q / (float)(1 << bits)) * MathF.Pow(2, (int)e - 15); }
        switch (f)
        {
            case DXGI_FORMAT_R8_UNORM or DXGI_FORMAT_R8_TYPELESS or DXGI_FORMAT_A8_UNORM: return S(u / 255f); case DXGI_FORMAT_R16_FLOAT or DXGI_FORMAT_R16_TYPELESS: return S(H((ushort)u)); case DXGI_FORMAT_R16_UNORM: return S(u / 65535f); case DXGI_FORMAT_R8G8_UNORM: return J((u & 255) / 255f, (u >> 8) / 255f);
            case DXGI_FORMAT_R16G16_FLOAT or DXGI_FORMAT_R16G16_TYPELESS: { var p = (ushort*)row + x * 2; return J(H(p[0]), H(p[1])); } case DXGI_FORMAT_R16G16_UNORM: { var p = (ushort*)row + x * 2; return J(p[0] / 65535f, p[1] / 65535f); } case DXGI_FORMAT_R16G16_SNORM: { var p = (short*)row + x * 2; return J(p[0] / 32767f, p[1] / 32767f); }
            case DXGI_FORMAT_R16G16B16A16_FLOAT or DXGI_FORMAT_R16G16B16A16_TYPELESS: { var p = (ushort*)row + x * 4; return J(H(p[0]), H(p[1]), H(p[2]), H(p[3])); } case DXGI_FORMAT_R16G16B16A16_UNORM: { var p = (ushort*)row + x * 4; return J(p[0] / 65535f, p[1] / 65535f, p[2] / 65535f, p[3] / 65535f); }
            case DXGI_FORMAT_R32_FLOAT or DXGI_FORMAT_R32_TYPELESS or DXGI_FORMAT_D32_FLOAT: return S(((float*)row)[x]); case DXGI_FORMAT_R32G32_FLOAT: return J(((float*)row)[x * 2], ((float*)row)[x * 2 + 1]); case DXGI_FORMAT_R32G32B32A32_FLOAT: { var p = (float*)row + x * 4; return J(p[0], p[1], p[2], p[3]); }
            case DXGI_FORMAT_R24G8_TYPELESS or DXGI_FORMAT_D24_UNORM_S8_UINT: { uint v = ((uint*)row)[x]; return $"{((v & 0xFFFFFF) / 16777215.0).ToString("G8", CultureInfo.InvariantCulture)}/{v >> 24:X2}"; } case DXGI_FORMAT_R11G11B10_FLOAT: { uint v = ((uint*)row)[x]; return J(Small(v & 2047, 6), Small(v >> 11 & 2047, 6), Small(v >> 22, 5)); } case DXGI_FORMAT_R10G10B10A2_UNORM or DXGI_FORMAT_R10G10B10A2_TYPELESS: { uint v = ((uint*)row)[x]; return J((v & 1023) / 1023f, (v >> 10 & 1023) / 1023f, (v >> 20 & 1023) / 1023f, (v >> 30) / 3f); }
            case DXGI_FORMAT_R8G8B8A8_UNORM or DXGI_FORMAT_R8G8B8A8_TYPELESS or DXGI_FORMAT_R8G8B8A8_UNORM_SRGB or DXGI_FORMAT_B8G8R8A8_UNORM or DXGI_FORMAT_B8G8R8A8_TYPELESS or DXGI_FORMAT_B8G8R8A8_UNORM_SRGB: { uint v = ((uint*)row)[x]; return (f is DXGI_FORMAT_B8G8R8A8_UNORM or DXGI_FORMAT_B8G8R8A8_TYPELESS or DXGI_FORMAT_B8G8R8A8_UNORM_SRGB ? "bgra " : "") + J((v & 255) / 255f, (v >> 8 & 255) / 255f, (v >> 16 & 255) / 255f, (v >> 24) / 255f); } default: if (x * 4L + 4 > pitch) return "?"; /* a format of fewer bytes than we take it for: never read past the row */ return "0x" + ((uint*)row)[x].ToString("X8");
        }
    }
    public void Dispose() { Closed = true; foreach (var p in probes) { var t = p.T; if (t != null) t->Release(); } probes.Clear(); Gpu.Free(ref constants); }
}
