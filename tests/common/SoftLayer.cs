using System.Numerics; using Kithlight.Core.Models; using Kithlight.Game; using Kithlight.Render;
/// <summary>Stands in for the real renderer in tests: takes frames the same way, and checks that nobody touches one after handing it over.</summary>
sealed class SoftLayer : IWorldLayer
{
    readonly WorldFrame[] two = [new(), new()]; int turn; WorldFrame? open; (int, int, int, int, int) held; public bool Working { get; set; } = true; public WorldFrame? Last { get; private set; } public int Submitted, Broken;
    static (int, int, int, int, int) Count(WorldFrame f) => (f.Kith.Count, f.Shadows.Count, f.Rings.Count, f.Motes.Count, f.PartCount);
    public WorldFrame Begin() { if (open is not null || Last is not null && Count(Last) != held) Broken++; turn ^= 1; two[turn].Clear(); return open = two[turn]; }
    public void Submit(WorldFrame f) { if (f != open) Broken++; open = null; Last = f; held = Count(f); Submitted++; }
}
/// <summary>A picture with a depth for every pixel: the pretend field with its hills, walls and people, and a WorldFrame drawn into it the way the real renderer does.</summary>
sealed class SoftWorld
{
    public readonly Raster R; /// <summary>1 / distance along the view for every pixel; 0 is the sky.</summary>
    public readonly float[] D; public RenderView V; readonly int W, H; readonly float k; readonly Vector3 fwd, rx, uy; Matrix4x4[] parts = new Matrix4x4[256];
    public SoftWorld(FakeHost h, int w, int hh)
    {
        R = new(w, hh); W = w; H = hh; D = new float[w * hh]; V = h.View; var m = V.ViewProj; fwd = new(m.M14, m.M24, m.M34); var x = new Vector3(m.M11, m.M21, m.M31); var y = new Vector3(m.M12, m.M22, m.M32); rx = x / x.LengthSquared(); uy = y / y.LengthSquared();
        k = h.EorzeaHour is < 6 or > 18 ? .42f : 1; R.Fill((_, j) => Vector3.Lerp(new(.36f, .60f, .82f), new(.86f, .90f, .88f), Math.Clamp(j / (hh * .52f), 0, 1)) * k); Field(h);
    }
    void Field(FakeHost h)
    {
        bool course = FakeHost.Course; const float G = 1.5f; int cx = (int)(h.PlayerPos.X / G), cz = (int)(h.PlayerPos.Z / G); Vector3 At(int i, int j) { float x = i * G, z = j * G; return new(x, FakeHost.H(x, z), z); }
        Vector3 Col(Vector3 p) { float n = MathF.Sin(p.X * .9f) * MathF.Sin(p.Z * 1.1f) * .06f + MathF.Sin(p.X * .23f + p.Z * .31f) * .08f, s = Math.Clamp(1.02f + (FakeHost.H(p.X + .5f, p.Z) - p.Y) * 1.4f, .6f, 1.3f); return Vector3.Lerp(new Vector3(.36f + n, .50f + n, .24f + n * .5f) * s, new(.72f, .82f, .84f), Math.Clamp(Vector3.Distance(p, V.CameraPos) / 160, 0, .85f)) * k; }
        for (int i = cx - 70; i < cx + 70; i++) for (int j = cz - 70; j < cz + 70; j++) { Vector3 a = At(i, j), b = At(i + 1, j), c = At(i + 1, j + 1), d = At(i, j + 1); Vector3 ca = Col(a), cb = Col(b), cc = Col(c), cd = Col(d); Tri(a, b, c, ca, cb, cc); Tri(a, c, d, ca, cc, cd); }
        // Plants are seen from further away than that, so the land goes on, in coarser pieces, or they would hang in the sky.
        const int Wide = 4, Out = 64; int fx = cx / Wide * Wide, fz = cz / Wide * Wide; for (int i = -Out; i < Out; i++) for (int j = -Out; j < Out; j++) { int x0 = fx + i * Wide, z0 = fz + j * Wide; if (x0 >= cx - 70 && x0 + Wide <= cx + 70 && z0 >= cz - 70 && z0 + Wide <= cz + 70) continue; Vector3 a = At(x0, z0), b = At(x0 + Wide, z0), c = At(x0 + Wide, z0 + Wide), d = At(x0, z0 + Wide); Vector3 ca = Col(a), cb = Col(b), cc = Col(c), cd = Col(d); Tri(a, b, c, ca, cb, cc); Tri(a, c, d, ca, cc, cd); }
        if (course) foreach (var (lo, hi) in FakeHost.Solids) for (int f = 0; f < 6; f++)
        {
            int ax = f / 2; Vector3 P(float u, float v) { var q = Vector3.Zero; q[ax] = f % 2 == 0 ? lo[ax] : hi[ax]; int b = (ax + 1) % 3, c = (ax + 2) % 3; q[b] = lo[b] + (hi[b] - lo[b]) * u; q[c] = lo[c] + (hi[c] - lo[c]) * v; return q; } var tone = new Vector3(.62f, .56f, .48f) * (ax == 1 ? 1.1f : ax == 0 ? .82f : .7f) * k; const int N = 8; for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) { var t = tone * ((i + j) % 2 == 0 ? 1 : .93f); Tri(P(i / 8f, j / 8f), P((i + 1) / 8f, j / 8f), P((i + 1) / 8f, (j + 1) / 8f), t, t, t); Tri(P(i / 8f, j / 8f), P((i + 1) / 8f, (j + 1) / 8f), P(i / 8f, (j + 1) / 8f), t, t, t); }
        }
        // Stand-ins for FFXIV's own people, you among them
        person ??= Person(); var light = new SceneLight { SunDir = Vector3.Normalize(new(.4f, 1, .3f)), SunColour = new(.9f * k), Ambient = new(.6f * k) }; foreach (var (pos, rot) in h.Others.Select(o => (o.Pos, o.Rot)).Append((h.PlayerPos, h.PlayerRot))) { KithRenderer.Pose(person, default, Matrix4x4.CreateRotationY(rot) * Matrix4x4.CreateTranslation(pos), parts); Kith(new KithDraw { Mesh = person, Alpha = 1 }, parts, light); }
    }
    static KithMesh? person; static KithMesh Person() { var b = new MeshBuilder(); MeshBuilder.Sides(q => { b.Limb(new(q * .1f, .85f, 0), new(q * .11f, .08f, 0), .09f, .06f, 0x4A4F5C); b.Limb(new(q * .2f, 1.38f, 0), new(q * .3f, .85f, .04f), .06f, .045f, 0x5E6472); }); b.Limb(new(0, .85f, 0), new(0, 1.38f, 0), .15f, .19f, 0x6A7080); b.Ball(new(0, 1.62f, 0), .125f, 0xD9B79A); b.Ball(new(0, 1.66f, -.03f), .135f, 0x54443A); return b.Build(1.7f); }

    Vector3 Screen(Vector3 p) { var c = Vector4.Transform(new Vector4(p, 1), V.ViewProj); return new(.5f * (c.X / c.W + 1) * W, .5f * (1 - c.Y / c.W) * H, 1 / c.W); }
    float Deep(Vector3 p) => Vector4.Transform(new Vector4(p, 1), V.ViewProj).W;
    /// <summary>The spot in the world behind a pixel.</summary>
    Vector3 Spot(int i, float inv) { float x = (i % W + .5f) / W * 2 - 1, y = 1 - (i / W + .5f) / H * 2; return V.CameraPos + (fwd / fwd.LengthSquared() + rx * x + uy * y) / inv; }
    /// <summary>A solid triangle in the world, cut where it passes the camera. `lay` 0: colour and depth, 1: depth only, 2: colour where it is what the depth says.</summary>
    void Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 ca, Vector3 cb, Vector3 cc, int lay = 0, float alpha = 1, float na = 0, float nb = 0, float nc = 0)
    {
        // na, nb, nc: how much nearer each corner counts as being, for eyes and other details that sit on what they decorate
        const float Near = .12f; float wa = Deep(a), wb = Deep(b), wc = Deep(c); int behind = (wa < Near ? 1 : 0) + (wb < Near ? 1 : 0) + (wc < Near ? 1 : 0); if (behind == 3) return;
        if (behind > 0) { Span<Vector3> p = stackalloc Vector3[4], q = stackalloc Vector3[4]; int n = 0; ReadOnlySpan<Vector3> v = [a, b, c], col = [ca, cb, cc]; ReadOnlySpan<float> d = [wa, wb, wc]; for (int i = 0; i < 3; i++) { int j = (i + 1) % 3; if (d[i] >= Near) { p[n] = v[i]; q[n++] = col[i]; } if (d[i] >= Near != d[j] >= Near) { float t = (Near - d[i]) / (d[j] - d[i]); p[n] = Vector3.Lerp(v[i], v[j], t); q[n++] = Vector3.Lerp(col[i], col[j], t); } } for (int i = 2; i < n; i++) Flat(Screen(p[0]), Screen(p[i - 1]), Screen(p[i]), q[0], q[i - 1], q[i], lay, alpha); return; }
        Vector3 A = Screen(a), B = Screen(b), C = Screen(c); if (na != 0) A.Z = 1 / MathF.Max(.1f, wa - na); if (nb != 0) B.Z = 1 / MathF.Max(.1f, wb - nb); if (nc != 0) C.Z = 1 / MathF.Max(.1f, wc - nc); Flat(A, B, C, ca, cb, cc, lay, alpha);
    }
    void Flat(Vector3 a, Vector3 b, Vector3 c, Vector3 ca, Vector3 cb, Vector3 cc, int lay, float alpha)
    {
        float A = (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X); if (MathF.Abs(A) < 1e-7f || !float.IsFinite(A)) return; int x0 = (int)MathF.Max(0, MathF.Floor(MathF.Min(a.X, MathF.Min(b.X, c.X)))), x1 = (int)MathF.Min(W - 1, MathF.Ceiling(MathF.Max(a.X, MathF.Max(b.X, c.X)))), y0 = (int)MathF.Max(0, MathF.Floor(MathF.Min(a.Y, MathF.Min(b.Y, c.Y)))), y1 = (int)MathF.Min(H - 1, MathF.Ceiling(MathF.Max(a.Y, MathF.Max(b.Y, c.Y))));
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
        {
            float px = x + .5f, py = y + .5f, u = ((b.X - px) * (c.Y - py) - (b.Y - py) * (c.X - px)) / A, v = ((c.X - px) * (a.Y - py) - (c.Y - py) * (a.X - px)) / A, w = 1 - u - v; if (u < 0 || v < 0 || w < 0) continue; float z = a.Z * u + b.Z * v + c.Z * w; int i = y * W + x;
            if (lay == 2 ? z < D[i] * .99999f : z <= D[i]) continue; if (lay != 2) D[i] = z; if (lay == 1) continue; var col = Vector3.Clamp(ca * u + cb * v + cc * w, Vector3.Zero, Vector3.One); R.Px[i] = alpha >= 1 ? col : Vector3.Lerp(R.Px[i], col, alpha);
        }
    }
    Vector3[] ps = [], ns = [], cs = [];
    static float Smooth(float a, float b, float x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
    static readonly Dictionary<KithMesh, Vtx[]> flat = new();
    void Kith(in KithDraw d, ReadOnlySpan<Matrix4x4> M, in SceneLight L)
    {
        var m = d.Mesh; var far = m.Skin?.Levels[^1]; /* sculpted ones bend, have no outline, and are drawn from their furthest level */ if (far is not null && !flat.TryGetValue(m, out _)) flat.Add(m, KithSkin.Stiff(far)); var V0 = far is null ? m.V : flat[m]; var I0 = far is null ? m.I : far.I; int n = V0.Length; if (ps.Length < n * 2) { ps = new Vector3[n * 2]; ns = new Vector3[n]; cs = new Vector3[n * 2]; } var flash = d.FlashColor == default ? Vector3.One : d.FlashColor; float t = d.Time + d.Seed * 7.3f, swell = Math.Clamp(Vector3.Distance(V.CameraPos, d.Centre == default ? M[0].Translation : d.Centre) * .0021f, .004f, .03f); var skin = far?.V; if (skin is not null) swell = 0;
        for (int i = 0; i < n; i++)
        {
            ref var x = ref V0[i]; var p = Vector3.Transform(x.P, M[x.Part]); var N = Vector3.Normalize(Vector3.TransformNormal(x.N, M[x.Part])); if (skin is not null) KithSkin.Bend(skin[i], M, out p, out N); ps[i] = p; ns[i] = N; ps[i + n] = p + N * swell; float lit = Smooth(-.12f, .30f, Vector3.Dot(N, L.SunDir)), rim = MathF.Pow(1 - MathF.Max(0, Vector3.Dot(N, Vector3.Normalize(V.CameraPos - p))), 3) * .30f * (.4f + .6f * lit); var b = x.C;
            if (d.Prismatic) { float g = Vector3.Dot(b, new(.3f, .5f, .2f)); b = Vector3.Clamp(Vector3.Lerp(new(g), new(b.Y * .35f + b.Z * .75f, b.X * .55f + b.Z * .45f, b.X * .75f + b.Y * .45f), 1.35f) + new Vector3(.03f), Vector3.Zero, Vector3.One); } if (d.Elder) b = Vector3.Lerp(b, new Vector3(1.05f, .86f, .48f) * (Vector3.Dot(b, new(.3f, .59f, .11f)) * .8f + .22f), .38f);
            var col = b * (L.Ambient * (.82f + .18f * N.Y) + L.SunColour * lit * .62f) + L.SunColour * rim * .55f; b *= 1 - d.Dim * .62f * x.Glow; col = Vector3.Lerp(col, b * 1.12f, x.Glow) + b * x.Glow * .08f * MathF.Sin(t * 3 + x.P.Y * 5); if (d.Elder) col += new Vector3(1, .8f, .4f) * rim * .6f; float fog = L.FogEnd > L.FogStart ? Math.Clamp((Vector3.Distance(p, V.CameraPos) - L.FogStart) / (L.FogEnd - L.FogStart), 0, 1) * L.FogMost : 0; col = Vector3.Lerp(col, L.FogColour, fog); cs[i] = Vector3.Lerp(col, flash, d.Flash); cs[i + n] = Vector3.Lerp(b * .2f * (L.Ambient + L.SunColour * .4f), flash, d.Flash); if (skin is not null) cs[i + n] = cs[i];
        }
        bool thin = d.Alpha < 1; for (int lay = thin ? 1 : 0; lay < 3; lay += thin ? 1 : 3) for (int f = 0; f < I0.Length; f += 3)
        {
            int a = I0[f], b = I0[f + 1], c = I0[f + 2]; if (Vector3.Dot(ns[a] + ns[b] + ns[c], V.CameraPos - ps[a]) < 0) Tri(ps[a + n], ps[b + n], ps[c + n], cs[a + n], cs[b + n], cs[c + n], lay, d.Alpha, V0[a].Bias, V0[b].Bias, V0[c].Bias); else Tri(ps[a], ps[b], ps[c], cs[a], cs[b], cs[c], lay, d.Alpha, V0[a].Bias, V0[b].Bias, V0[c].Bias);
        }
    }
    /// <summary>The box on screen round a ball in the world.</summary>
    bool Box(Vector3 c, float r, out int x0, out int y0, out int x1, out int y1) { x0 = y0 = 0; x1 = W - 1; y1 = H - 1; float w = Deep(c); if (w < -r) return false; if (w < r + .2f) return true; var s = Screen(c); float px = r / (w - r) / rx.Length() * W * .5f, py = r / (w - r) / uy.Length() * H * .5f; x0 = Math.Max(0, (int)(s.X - px)); x1 = Math.Min(W - 1, (int)(s.X + px) + 1); y0 = Math.Max(0, (int)(s.Y - py)); y1 = Math.Min(H - 1, (int)(s.Y + py) + 1); return x1 >= x0 && y1 >= y0; }
    public void Draw(WorldFrame f)
    {
        // Laid onto the ground, before anybody stands on it
        foreach (var s in f.Shadows) if (Box(s.Centre, MathF.Max(s.Radius, s.Height), out int x0, out int y0, out int x1, out int y1)) for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { int i = y * W + x; if (D[i] <= 0) continue; var p = Spot(i, D[i]) - s.Centre; float q = MathF.Sqrt(p.X * p.X + p.Z * p.Z) / s.Radius; if (q < 1 && MathF.Abs(p.Y) < s.Height) R.Px[i] *= 1 - s.Alpha * (1 - Smooth(.35f, 1, q)); }
        foreach (var s in f.Rings) if (Box(s.Centre, MathF.Max(s.Outer, 1.2f), out int x0, out int y0, out int x1, out int y1)) for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { int i = y * W + x; if (D[i] <= 0) continue; var p = Spot(i, D[i]) - s.Centre; float q = MathF.Sqrt(p.X * p.X + p.Z * p.Z), e = MathF.Max(.001f, (s.Outer - s.Inner) * .15f), al = s.Alpha * Math.Clamp((q - s.Inner) / e, 0, 1) * Math.Clamp((s.Outer - q) / e, 0, 1); if (al > 0 && MathF.Abs(p.Y) < 1.2f) R.Px[i] = Vector3.Lerp(R.Px[i], s.Colour, al); }
        foreach (var d in f.Kith) Kith(d, f.Parts.AsSpan(d.PartsAt, d.Mesh.Parts.Length), f.Light);
        foreach (var m in f.Motes)
        {
            float w = Deep(m.Pos); if (w < .15f) continue; var s = Screen(m.Pos); float r = m.Size / w / uy.Length() * H * .5f, inv = 1 / w; var (sn, cs) = MathF.SinCos(m.Turn); int x0 = Math.Max(0, (int)(s.X - r * 1.42f)), x1 = Math.Min(W - 1, (int)(s.X + r * 1.42f) + 1), y0 = Math.Max(0, (int)(s.Y - r * 1.42f)), y1 = Math.Min(H - 1, (int)(s.Y + r * 1.42f) + 1);
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { int i = y * W + x; if (D[i] >= inv) continue; float dx = (x + .5f - s.X) / r, dy = (y + .5f - s.Y) / r, u = dx * cs + dy * sn, v = -(-dx * sn + dy * cs), al = m.Alpha * Mask(m.Shape, u, v, MathF.Max(.02f, 1.2f / r)) * (D[i] <= 0 ? 1 : Math.Clamp((1 / D[i] - w) / MathF.Min(m.Size * .5f, .3f), 0, 1)); if (al <= 0) continue; R.Px[i] = m.Additive ? Vector3.Min(R.Px[i] + m.Colour * al, Vector3.One) : Vector3.Lerp(R.Px[i], m.Colour, al); }
        }
    }
    /// <summary>How much of a mote covers a spot on its square: 0 soft dot, 1 star, 2 petal, 3 ring, 4 puff. Up is plus.</summary>
    static float Mask(int shape, float u, float v, float edge)
    {
        float q = MathF.Sqrt(u * u + v * v); if (q > 1) return 0; switch (shape)
        {
            case 1: { float k = MathF.Sqrt(MathF.Abs(u)) + MathF.Sqrt(MathF.Abs(v)); return Math.Clamp((1 - k) / .12f, 0, 1); }
            case 2: { float half = .44f * MathF.Pow(MathF.Max(0, 1 - v * v), .8f) * (1 - .22f * v); return Math.Clamp((half - MathF.Abs(u)) / edge, 0, 1); }
            case 3: return MathF.Max(Math.Clamp((.13f - MathF.Abs(q - .86f)) / .06f, 0, 1), .10f); case 4: { float a = MathF.Atan2(v, u), rim = .9f + .06f * MathF.Sin(a * 5 + 1) + .03f * MathF.Sin(a * 3); return 1 - Smooth(rim * .35f, rim, q); }
            default: { float k = 1 - q * q; return k * k; }
        }
    }
}
