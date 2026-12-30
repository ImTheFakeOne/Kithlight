using System.Numerics; using System.Runtime.InteropServices; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows; using static TerraFX.Interop.DirectX.DXGI_FORMAT;
namespace Kithlight.Render;

/// <summary>Unsure: nothing in sight to judge by, or not enough looks yet. Arrives: what we draw is in the picture shown. NothingDrawn: our drawing changes nothing, wherever the player goes. Lost: it changes the picture we were given, and the picture shown goes on without it.</summary>
public enum Verdict { Unsure, Arrives, NothingDrawn, Lost }

/// <summary>
/// Sees whether our drawing reaches the screen, because "the call succeeded" proves nothing. A few times a second it copies some sixty single pixels: before we draw, after it, and later of the finished picture.
/// They are read some frames afterwards, never waited for. The finished picture may be encoded in any way (HDR, 10 bits, brighter, darker) but it keeps the order of dark and light, so ranks are compared, not colours.
/// Half of the pixels are where near, solid kith stand, the rest all over the picture: those say whether the finished picture shows this scene at all.
///
/// It is slow to accuse. A kith behind a wall changes nothing and a window of FFXIV's may cover one for hours, and both look like trouble in a single look. So Lost needs pixels that follow what was there before us, one by one, and
/// NothingDrawn needs either the scene's depth to say that they are in plain view, several times over, or many looks from different places over a good while. Once kith are seen to arrive it stops until Reset. Binds nothing and changes no state. One thread at a time, always the real context.
/// Beside that, once a second, the renderer (its Watch) asks for the depth at the same kind of points: what is stored there, how far away that is, and how far away the kith. Tell gives those numbers.
/// </summary>
public sealed unsafe class Arrival : IDisposable
{
    public const int Points = 64, OnKith = 40; const int PlainEnough = 12, DarkEnough = 8, Every = 250, EmptyEvery = 2000, EmptyEnough = 20, LostEnough = 8, ArriveEnough = 3; const float Near = 15;
    /// <summary>What one look said. Dark: kith ought to be there, and not one pixel changed. Unclear: everything else.</summary>
    internal enum Answer { Unclear, Arrives, Lost, Dark }
    struct Shots { public ID3D11Texture2D* T; public DXGI_FORMAT F; public void Free() { Gpu.Free(ref T); F = default; } }

    Shots first, last; readonly Vector2[] at = new Vector2[Points]; readonly float[] was = new float[Points], now = new float[Points], end = new float[Points]; readonly bool[] moved = new bool[Points]; int count, step, age; uint w, h; ID3D11Texture2D* seen; /* only compared, never used */ long next, lastEmpty, firstLost; Vector3 eye, emptyEye, look, emptyLook; bool broken;
    int looks, arrives, losts, darks, unclear, streak, open, tried, changed; long firstOpen;
    // The soundings: what the scene's depth holds where near kith stand. x, y on screen, how far the kith is there, and which kith.
    readonly Vector4[] spots = new Vector4[Points]; readonly Vector4[] heard = new Vector4[Points], said = new Vector4[Points]; readonly Vector2[] tmp = new Vector2[Points]; readonly float[] away = new float[Points]; readonly int[] whose = new int[Points]; int onKith, spotN, heardN, soundAge, plain; bool sounding, deaf; long nextSound, heardAt = long.MinValue / 2; Shots small;

    /// <summary>The clock, in milliseconds. Tests have their own.</summary>
    internal Func<long> Clock = () => Environment.TickCount64;
    public Verdict Now { get; private set; }
    /// <summary>Why measuring doesn't work here. Null when all is well, also when there is just nothing to judge by.</summary>
    public string? Problem { get; private set; }
    /// <summary>For reports.</summary>
    public string Told => $"{Now}: {looks} looks, kith arrived in {arrives}, were lost in {losts}, changed nothing in {darks}, {unclear} said nothing{(Problem is null ? "" : ". " + Problem)}";

    /// <summary>The whole story in numbers, for reports.</summary>
    public string Tell()
    {
        var o = new System.Text.StringBuilder(Told); if (tried > 0) o.Append($". In the last look we changed {changed} of {tried} pixels where near kith stand"); if (heardN == 0) return o.Append(deaf ? ". The depth can't be asked" : ". Nothing known of the depth there").ToString(); o.Append($". {plain} of {heardN} points on them are in plain view by the scene's depth ({(Clock() - heardAt) / 1000} s ago). Kith's distance / depth stored / distance that makes / seen:");
        for (int i = 0, n = 0; i < heardN && n < 6; i++) if (i == 0 || (int)said[i].W != (int)said[i - 1].W) { var h = heard[i]; o.Append(System.Globalization.CultureInfo.InvariantCulture, $" {said[i].Z:0.0} / {h.X:0.00000} / {(h.Y > 9999 ? "endless" : h.Y.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture))} / {h.Z * 100:0}%;"); n++; } return o.ToString().TrimEnd(';');
    }

    /// <summary>Starts again. When the way of drawing changes, and before ResizeBuffers.</summary>
    public void Reset() { small.Free(); sounding = deaf = false; heardN = plain = open = tried = changed = 0; nextSound = 0; heardAt = long.MinValue / 2; first.Free(); last.Free(); step = 0; Now = Verdict.Unsure; Problem = null; broken = false; next = lastEmpty = 0; looks = arrives = losts = darks = unclear = streak = 0; }
    public void Dispose() { small.Free(); deaf = true; first.Free(); last.Free(); broken = true; }

    /// <summary>Just before we draw.</summary>
    public void Before(ID3D11DeviceContext* c, ID3D11RenderTargetView* onto, WorldFrame f, in Matrix4x4 viewProj, Vector3 eye)
    {
        if (broken || Now == Verdict.Arrives || c == null || onto == null) return; if (step == 3) { if (++age > 600) step = 0; return; } step = 0; long t = Clock(); if (t < next) return;
        try
        {
            if (!Choose(f, viewProj, eye, at, out count)) return; onKith = count; Fill(); next = t + Every; var p = Gpu.PictureOf(onto); w = p.W; h = p.H; if (w < 64 || h < 64) return; if (p.Samples != 1) { Fail($"The picture has {p.Samples} samples a pixel"); return; } if (!Take(c, onto, 0)) return; this.eye = eye; look = Forward(viewProj); step = 1;
        }
        catch (Exception e) { Fail(e.Message); }
    }
    /// <summary>Just after we drew.</summary>
    public void After(ID3D11DeviceContext* c, ID3D11RenderTargetView* onto) { if (step != 1) return; step = 0; if (broken || c == null || onto == null) return; try { if (Take(c, onto, 1)) step = 2; } catch (Exception e) { Fail(e.Message); } }
    /// <summary>The finished picture, as late as possible. Call it for every picture shown: it also reads what was copied earlier.</summary>
    public void Final(ID3D11DeviceContext* c, ID3D11Texture2D* backbuffer)
    {
        if (broken || c == null || backbuffer == null) return;
        try
        {
            if (step == 2) { step = 0; D3D11_TEXTURE2D_DESC d; backbuffer->GetDesc(&d); if (d.Width == 0 || d.Height == 0) return; if (d.SampleDesc.Count != 1) { Fail("The finished picture has several samples a pixel"); return; } if (!Room(c, ref last, d.Format, 1)) return; Copy(c, last.T, 0, (ID3D11Resource*)backbuffer, 0, d.Width, d.Height); step = 3; age = 0; return; }
            if (step == 3 && ++age >= 3) Read(c);
        }
        catch (Exception e) { step = 0; Fail(e.Message); }
    }
    void Fail(string why) { Problem = why; broken = true; step = 0; }

    // --- Copying ---
    static Vector3 Forward(in Matrix4x4 m) { var v = new Vector3(m.M14, m.M24, m.M34); return v.LengthSquared() > 1e-9f ? Vector3.Normalize(v) : Vector3.UnitZ; }
    /// <summary>Picks the pixels on near, solid kith. False when there are too few.</summary>
    bool Choose(WorldFrame f, in Matrix4x4 vp, Vector3 from, Vector2[] to, out int n)
    {
        n = 0; int turn = looks + soundings, id = 0; var x = new Vector3(vp.M11, vp.M21, vp.M31); if (!(x.LengthSquared() > 1e-9f)) return false; x = Vector3.Normalize(x);
        foreach (ref var k in CollectionsMarshal.AsSpan(f.Kith))
        {
            id++; if (k.Alpha < .95f || k.Flash > .3f || k.Mesh is null) continue; float far = Vector3.Distance(k.Centre, from); if (!(far < Near) || !(k.Radius > .01f)) continue;
            // The middle, and a loose flower around it. It turns from look to look, so that small ones are found too.
            for (int i = 0; i < 9 && n < OnKith; i++) { float a = i * 2.4f + turn * .7f, r = i == 0 ? 0 : k.Radius * (.12f + .035f * i); if (Place(k.Centre + x * (MathF.Cos(a) * r) + Vector3.UnitY * (MathF.Sin(a) * r), vp, out var s, out float w)) { away[n] = w; whose[n] = id; to[n++] = s; } } if (n >= OnKith) break;
        }
        return n >= 8;
    }
    int soundings;
    /// <summary>The rest of the points, all over the picture.</summary>
    void Fill() { for (int i = 0; count < Points; i++, count++) at[count] = new(.04f + .92f * ((i * .7548777f + looks * .31f + .5f) % 1), .04f + .92f * ((i * .5698403f + looks * .17f + .5f) % 1)); }

    // --- The depth, asked by the renderer in the middle of its drawing, when nothing of the game's is bound ---
    /// <summary>Where to read the depth now: place on screen, and how far away the kith is. Empty most of the time. Also reads the last answers.</summary>
    internal ReadOnlySpan<Vector4> Ask(ID3D11DeviceContext* c, WorldFrame f, in Matrix4x4 vp, Vector3 from)
    {
        if (deaf) return default; long t = Clock(); if (sounding) { if (++soundAge < 3) return default; if (!Hear(c, t)) return default; }
        if (step != 1 && t < nextSound || !Choose(f, vp, from, tmp, out int n)) return default; nextSound = t + 1000; soundings++; spotN = n; for (int i = 0; i < n; i++) spots[i] = new(tmp[i], away[i], whose[i]); return spots.AsSpan(0, n);
    }
    /// <summary>The answers, one pixel each: the depth stored, the distance that makes, how much of a kith there would be seen.</summary>
    internal void Answered(ID3D11DeviceContext* c, ID3D11Texture2D* t) { if (deaf || !Room(c, ref small, DXGI_FORMAT_R32G32B32A32_FLOAT, 1)) { deaf = true; return; } c->CopyResource((ID3D11Resource*)small.T, (ID3D11Resource*)t); sounding = true; soundAge = 0; }
    bool Hear(ID3D11DeviceContext* c, long t)
    {
        D3D11_MAPPED_SUBRESOURCE m; var hr = c->Map((ID3D11Resource*)small.T, 0, D3D11_MAP.D3D11_MAP_READ, (uint)D3D11_MAP_FLAG.D3D11_MAP_FLAG_DO_NOT_WAIT, &m); if (hr.FAILED) { if (hr != DXGI.DXGI_ERROR_WAS_STILL_DRAWING || soundAge > 600) deaf = true; return false; }
        new Span<Vector4>(m.pData, spotN).CopyTo(heard); spots.CopyTo(said, 0); c->Unmap((ID3D11Resource*)small.T, 0); sounding = false; heardN = spotN; heardAt = t; plain = 0; for (int i = 0; i < heardN; i++) if (heard[i].Z > .9f) plain++; return true;
    }
    static bool Place(Vector3 p, in Matrix4x4 vp, out Vector2 s, out float w) { var q = Vector4.Transform(new Vector4(p, 1), vp); s = default; w = q.W; if (!(q.W > .4f)) return false; s = new(q.X / q.W * .5f + .5f, .5f - q.Y / q.W * .5f); return s.X is > .01f and < .99f && s.Y is > .01f and < .99f; }
    bool Take(ID3D11DeviceContext* c, ID3D11RenderTargetView* onto, uint row)
    {
        ID3D11Resource* r = null; onto->GetResource(&r); if (r == null) return false;
        try { D3D11_RENDER_TARGET_VIEW_DESC v; onto->GetDesc(&v); D3D11_TEXTURE2D_DESC d; ((ID3D11Texture2D*)r)->GetDesc(&d); uint mip = v.ViewDimension == D3D11_RTV_DIMENSION.D3D11_RTV_DIMENSION_TEXTURE2D ? v.Anonymous.Texture2D.MipSlice : 0; if (row == 0) { if (!Room(c, ref first, d.Format, 2)) return false; seen = (ID3D11Texture2D*)r; } else if (seen != r) return false; Copy(c, first.T, row, r, mip, w, h); return true; } finally { r->Release(); }
    }
    bool Room(ID3D11DeviceContext* c, ref Shots s, DXGI_FORMAT f, uint rows)
    {
        if (s.T != null && s.F == f) return true; s.Free(); if (Bytes(f) == 0) { Fail($"Can't read pixels of {f}"); return false; } ID3D11Device* dev = null; c->GetDevice(&dev); var d = new D3D11_TEXTURE2D_DESC { Width = Points, Height = rows, MipLevels = 1, ArraySize = 1, Format = f, SampleDesc = new() { Count = 1 }, Usage = D3D11_USAGE.D3D11_USAGE_STAGING, CPUAccessFlags = 0x20000 };
        ID3D11Texture2D* t = null; var hr = dev->CreateTexture2D(&d, null, &t); dev->Release(); if (hr.FAILED) { Fail($"No room for a few pixels (0x{hr.Value:X8})"); return false; } s.T = t; s.F = f; return true;
    }
    void Copy(ID3D11DeviceContext* c, ID3D11Texture2D* to, uint row, ID3D11Resource* from, uint mip, uint tw, uint th) { /* A query of the game's may forbid copies as well as drawing. */ ID3D11Predicate* pred = null; BOOL on; c->GetPredication(&pred, &on); if (pred != null) c->SetPredication(null, false); for (int i = 0; i < count; i++) { uint x = Math.Min(tw - 1, (uint)(at[i].X * tw)), y = Math.Min(th - 1, (uint)(at[i].Y * th)); var box = new D3D11_BOX { left = x, right = x + 1, top = y, bottom = y + 1, front = 0, back = 1 }; c->CopySubresourceRegion((ID3D11Resource*)to, 0, (uint)i, row, 0, from, mip, &box); } if (pred != null) { c->SetPredication(pred, on); pred->Release(); } }

    // --- Reading ---
    void Read(ID3D11DeviceContext* c)
    {
        if (!Fetch(c, last, end, null) || !Fetch(c, first, was, now)) { if (!broken && age > 600) Fail("The graphics card never hands the pixels back"); return; } step = 0; looks++; tried = changed = 0; for (int i = 0; i < count; i++) if (i < onKith) { tried++; if (moved[i]) changed++; } Weigh(Judge(was.AsSpan(0, count), now.AsSpan(0, count), end.AsSpan(0, count), moved.AsSpan(0, count)));
    }
    bool Fetch(ID3D11DeviceContext* c, in Shots s, float[] a, float[]? b)
    {
        D3D11_MAPPED_SUBRESOURCE m; var hr = c->Map((ID3D11Resource*)s.T, 0, D3D11_MAP.D3D11_MAP_READ, (uint)D3D11_MAP_FLAG.D3D11_MAP_FLAG_DO_NOT_WAIT, &m); if (hr.FAILED) { if (hr != DXGI.DXGI_ERROR_WAS_STILL_DRAWING) Fail($"The pixels can't be read (0x{hr.Value:X8})"); return false; }
        try { int size = Bytes(s.F); for (int i = 0; i < count; i++) { var v = Colour((byte*)m.pData + i * size, s.F); a[i] = Light(v); if (b is null) continue; var u = Colour((byte*)m.pData + m.RowPitch + i * size, s.F); b[i] = Light(u); var d = Vector3.Abs(u - v); moved[i] = MathF.Max(d.X, MathF.Max(d.Y, d.Z)) > .006f; } } finally { c->Unmap((ID3D11Resource*)s.T, 0); } return true;
    }
    static float Light(Vector3 v) { float l = Vector3.Dot(v, new(.3f, .59f, .11f)); return float.IsFinite(l) ? l : 0; }
    static int Bytes(DXGI_FORMAT f) => f switch { DXGI_FORMAT_R8G8B8A8_TYPELESS or DXGI_FORMAT_R8G8B8A8_UNORM or DXGI_FORMAT_R8G8B8A8_UNORM_SRGB or DXGI_FORMAT_B8G8R8A8_TYPELESS or DXGI_FORMAT_B8G8R8A8_UNORM or DXGI_FORMAT_B8G8R8A8_UNORM_SRGB or DXGI_FORMAT_B8G8R8X8_TYPELESS or DXGI_FORMAT_B8G8R8X8_UNORM or DXGI_FORMAT_B8G8R8X8_UNORM_SRGB or DXGI_FORMAT_R10G10B10A2_TYPELESS or DXGI_FORMAT_R10G10B10A2_UNORM or DXGI_FORMAT_R11G11B10_FLOAT => 4, DXGI_FORMAT_R16G16B16A16_TYPELESS or DXGI_FORMAT_R16G16B16A16_FLOAT or DXGI_FORMAT_R16G16B16A16_UNORM => 8, DXGI_FORMAT_R32G32B32A32_FLOAT => 16, _ => 0 };
    static Vector3 Colour(byte* p, DXGI_FORMAT f)
    {
        uint u = *(uint*)p; switch (f)
        {
            case DXGI_FORMAT_R10G10B10A2_TYPELESS or DXGI_FORMAT_R10G10B10A2_UNORM: return new Vector3(u & 1023, u >> 10 & 1023, u >> 20 & 1023) / 1023;
            case DXGI_FORMAT_R11G11B10_FLOAT: static float Small(uint v, int bits) { uint e = v >> bits, m = v & (1u << bits) - 1; return e == 0 ? m * MathF.Pow(2, -14 - bits) : e == 31 ? 0 : (1 + m / (float)(1 << bits)) * MathF.Pow(2, (int)e - 15); } return new(Small(u & 2047, 6), Small(u >> 11 & 2047, 6), Small(u >> 22, 5));
            case DXGI_FORMAT_R16G16B16A16_TYPELESS or DXGI_FORMAT_R16G16B16A16_FLOAT: var q = (Half*)p; return new((float)q[0], (float)q[1], (float)q[2]); case DXGI_FORMAT_R16G16B16A16_UNORM: var s = (ushort*)p; return new Vector3(s[0], s[1], s[2]) / 65535; case DXGI_FORMAT_R32G32B32A32_FLOAT: return *(Vector3*)p;
            case DXGI_FORMAT_R8G8B8A8_TYPELESS or DXGI_FORMAT_R8G8B8A8_UNORM or DXGI_FORMAT_R8G8B8A8_UNORM_SRGB: return new Vector3(u & 255, u >> 8 & 255, u >> 16 & 255) / 255; default: return new Vector3(u >> 16 & 255, u >> 8 & 255, u & 255) / 255;
        }
    }

    // --- Judging: only numbers from here on ---
    /// <summary>One look: brightness before us, after us and in the finished picture, and which pixels we changed at all.</summary>
    internal static Answer Judge(ReadOnlySpan<float> was, ReadOnlySpan<float> now, ReadOnlySpan<float> end, ReadOnlySpan<bool> moved)
    {
        int n = was.Length, m = 0; foreach (bool b in moved) if (b) m++; if (m == 0) return Answer.Dark; Span<int> strong = stackalloc int[n]; int k = 0; for (int i = 0; i < n; i++) if (MathF.Abs(now[i] - was[i]) > .04f) strong[k++] = i; if (k < 8 || n - m < 12) return Answer.Unclear;
        // Changed pixels, and as many as there are of the others to hold them against.
        Span<float> a = stackalloc float[n], b2 = stackalloc float[n], e = stackalloc float[n]; for (int i = 0; i < k; i++) { a[i] = was[strong[i]]; b2[i] = now[strong[i]]; e[i] = end[strong[i]]; } float oldOnly = Alike(a[..k], e[..k]), newOnly = Alike(b2[..k], e[..k]); int all = k; for (int i = 0; i < n; i++) if (!moved[i]) { a[all] = b2[all] = was[i]; e[all++] = end[i]; }
        float old = Alike(a[..all], e[..all]), fresh = Alike(b2[..all], e[..all]);
        if (fresh > .75f && fresh - old > .07f && newOnly > .4f || fresh > .5f && fresh - old > .12f && newOnly > .45f && newOnly - oldOnly > .3f) return Answer.Arrives; // the second for a screen with many windows on it
        // A window of FFXIV's over the kith is dark as the ground may be. It is the same all over, though, and the ground is not: pixel by pixel the finished picture has to follow what was there before.
        if (old > .92f && old - fresh > .07f && oldOnly > .75f && oldOnly - newOnly > .3f) return Answer.Lost; return Answer.Unclear;
    }
    /// <summary>How well the order of one list, from dark to light, matches that of another: 1 exactly, 0 not at all.</summary>
    static float Alike(ReadOnlySpan<float> x, ReadOnlySpan<float> y)
    {
        int n = x.Length; Span<float> rx = stackalloc float[n], ry = stackalloc float[n]; Ranks(x, rx); Ranks(y, ry); float mid = (n - 1) / 2f, sxy = 0, sx = 0, sy = 0; for (int i = 0; i < n; i++) { float a = rx[i] - mid, b = ry[i] - mid; sxy += a * b; sx += a * a; sy += b * b; } return sx < 1 || sy < 1 ? 0 : sxy / MathF.Sqrt(sx * sy);
    }
    static void Ranks(ReadOnlySpan<float> v, Span<float> r) { for (int i = 0; i < v.Length; i++) { int less = 0, same = 0; foreach (float o in v) { if (MathF.Abs(o - v[i]) < .0015f) same++; else if (o < v[i]) less++; } r[i] = less + (same - 1) / 2f; } }

    /// <summary>The last soundings, for tests: place on screen and the kith's distance; depth stored, distance, seen.</summary>
    internal (Vector4 Spot, Vector4 Heard)[] Heard => said.Take(heardN).Zip(heard).ToArray();
    internal void Weigh(Answer a)
    {
        long t = Clock(); switch (a)
        {
            case Answer.Arrives: arrives++; open = 0; losts = darks = streak = 0; if (Now is Verdict.Lost or Verdict.NothingDrawn) Now = Verdict.Unsure; if (arrives >= ArriveEnough) Now = Verdict.Arrives; break;
            case Answer.Lost: if (losts++ == 0) firstLost = t; darks = streak = open = 0; if (arrives > 0) arrives--; if (losts >= LostEnough && t - firstLost >= 3000 && arrives == 0) Now = Verdict.Lost; else if (Now == Verdict.NothingDrawn) Now = Verdict.Unsure; break;
            case Answer.Dark:
                // The depth says they stand in plain view, and still nothing: that is proof soon enough.
                if (Now != Verdict.Lost && t - heardAt < 1500 && plain >= PlainEnough) { if (open++ == 0) firstOpen = t; darks++; if (open >= DarkEnough && t - firstOpen >= 3000) Now = Verdict.NothingDrawn; break; }
                // Only one that is looked at from somewhere new, and a while later, counts.
                if (Now == Verdict.Lost || t - lastEmpty < EmptyEvery || streak > 0 && Vector3.Distance(eye, emptyEye) < 2 && Vector3.Dot(look, emptyLook) > .94f) { unclear++; break; } lastEmpty = t; emptyEye = eye; emptyLook = look; darks++; if (++streak >= EmptyEnough) Now = Verdict.NothingDrawn; break;
            default: unclear++; if (changedAny) { streak = darks = open = 0; if (Now == Verdict.NothingDrawn) Now = Verdict.Unsure; } break;
        }
    }
    bool changedAny => Array.IndexOf(moved, true, 0, Math.Min(count, Points)) >= 0;
}
