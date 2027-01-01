using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core.Models; using Kithlight.Game;
/// <summary>A pretend FFXIV field for tests.</summary>
sealed class FakeHost : IGameHost
{
    public Kithlight.Core.IMeadowSource? Meadow { get; set; } public bool MeadowLand { get; set; } public Kithlight.Core.IMeadowSource? Grown; public (Vector3 At, float Radius, float Height, Vector3 From)? Low; public int Grows; public void Grow(Kithlight.Core.IMeadowSource? from, (Vector3 At, float Radius, float Height, Vector3 From)? battle) { Grown = from; Low = battle; Grows++; } public string MeadowNote => "so many squares."; public double CardTook { get; set; } public string Drawing { get; set; } = "";
    public bool Live { get; set; } public Kithlight.Render.IWorldLayer? World { get; set; } public bool Ready { get; set; } = true; public string Name { get; set; } = "Test Keeper"; public string HomeWorld => "Lich"; public string CurrentWorld => "Lich"; public uint Territory { get; set; } = 148; public uint Instance => 0; public bool FieldZone { get; set; } = true; public string ZoneName => "Test Field"; public Vector3 PlayerPos { get; set; } public float PlayerRot { get; set; } public IReadOnlyList<Limb> Bodies { get { var l = new List<Limb>(); foreach (var (p, r) in Others.Select(o => (o.Pos, o.Rot)).Append((PlayerPos, PlayerRot))) { var m = Matrix4x4.CreateRotationY(r) * Matrix4x4.CreateTranslation(p); void A(float ax, float ay, float bx, float by, float ra, float rb, float bz = 0) => l.Add(new(Vector3.Transform(new(ax, ay, 0), m), Vector3.Transform(new(bx, by, bz), m), ra, rb)); foreach (var q in new[] { -1f, 1f }) { A(q * .1f, .83f, q * .11f, .09f, .085f, .06f); A(q * .2f, 1.33f, q * .29f, .86f, .06f, .045f, .04f); } A(0, .83f, 0, 1.33f, .145f, .18f); A(0, 1.6f, 0, 1.62f, .13f, .13f); } return l; } } public bool Suspended { get; set; } public bool Mounted { get; set; } public bool Typing => false;
    public bool City { get; set; } public IReadOnlyList<MapPlace> Places { get; set; } = []; /* a pond, if there is one: anything lower than this is under water */ public static float Pond = float.MinValue; public bool Wet(Vector3 p) => p.Y < Pond;
    public float EorzeaHour { get; set; } = 13; public Vector3? Aetheryte { get; set; } public Vector4 ChatRect { get; set; } public IReadOnlyList<Passerby> Others { get; set; } = []; public HashSet<GameKey> Down = new(); public List<Sfx> Heard = new(); public Track Now; public bool Native = true;
    public int Rays, Grounds, Sights; public static float Hills(float x, float z) => MathF.Sin(x * .06f) * 1.3f + MathF.Cos(z * .05f + 1) * 1.5f + MathF.Sin((x + z) * .13f) * .3f; /* the course on hills instead of on level ground */ public static bool Bumps; public static float H(float x, float z) => Course && !Bumps ? Land(x, z) : Hills(x, z);
    /// <summary>How far round you the land is loaded: beyond it no ray ever hits.</summary>
    public float Loaded = 9999;
    public bool Ground(Vector3 f, float d, out Vector3 p) { Rays++; Grounds++; if (MathF.Abs(f.X - PlayerPos.X) > Loaded || MathF.Abs(f.Z - PlayerPos.Z) > Loaded) { p = default; return false; } float y = H(f.X, f.Z); if (y > f.Y) y = float.MinValue; if (Course) foreach (var (lo, hi) in Solids) if (f.X >= lo.X && f.X <= hi.X && f.Z >= lo.Z && f.Z <= hi.Z && hi.Y <= f.Y && hi.Y > y) y = hi.Y; p = new(f.X, y, f.Z); return y > float.MinValue && f.Y - y <= d; }
    public bool Blocked(Vector3 a, Vector3 b)
    {
        Rays++; Sights++; if (!Course) { for (int i = 1; i < 12; i++) { var q = Vector3.Lerp(a, b, i / 12f); if (q.Y < H(q.X, q.Z) - .05f) return true; } return false; }
        // Like the real one: very short looks never hit, and the last third of a yalm is forgiven.
        var d = b - a; float len = d.Length(); if (len <= .6f) return false; float reach = (len - .35f) / len; for (float t = 0; t < reach; t += .2f / len) { var q = a + d * t; if (q.Y < H(q.X, q.Z) - .05f) return true; } foreach (var (lo, hi) in Solids) if (Hits(a, d, lo, hi, reach)) return true; return false;
    }
    static bool Hits(Vector3 a, Vector3 d, Vector3 lo, Vector3 hi, float reach) { float t0 = 0, t1 = reach; for (int i = 0; i < 3; i++) { if (MathF.Abs(d[i]) < 1e-6f) { if (a[i] < lo[i] || a[i] > hi[i]) return false; continue; } float p = (lo[i] - a[i]) / d[i], q = (hi[i] - a[i]) / d[i]; t0 = MathF.Max(t0, MathF.Min(p, q)); t1 = MathF.Min(t1, MathF.Max(p, q)); } return t0 <= t1; }

    // An obstacle course, used instead of the hills when Course is on:
    //   steps up to a 3-yalm terrace (x -4..4, z 20..34), a bridge from it over open ground (z 34..50) and steps down again (z 56..62),
    //   a wall along x = -20 with a doorway at z = 0, a pit 5 deep (x 20..28, z -4..4) and a hillside (z below -20) that is gentle on the west and far too steep on the east.
    public static bool Course; public static readonly List<(Vector3 Lo, Vector3 Hi)> Solids = Build();
    static List<(Vector3, Vector3)> Build()
    {
        var l = new List<(Vector3, Vector3)>(); void Box(float x0, float x1, float y0, float y1, float z0, float z1) => l.Add((new(x0, y0, z0), new(x1, y1, z1))); for (int i = 0; i < 12; i++) { Box(-4, 4, -1, .25f * (i + 1), 20 + i * .5f, 20.5f + i * .5f); Box(-4, 4, -1, .25f * (12 - i), 56 + i * .5f, 56.5f + i * .5f); }
        Box(-4, 4, -1, 3, 26, 34); Box(-1.6f, 1.6f, 2.6f, 3, 34, 50); Box(-4, 4, -1, 3, 50, 56); Box(-20.2f, -19.8f, -1, 4, -18, -1.1f); Box(-20.2f, -19.8f, -1, 4, 1.1f, 18); Box(-20.2f, -19.8f, 2.5f, 4, -1.1f, 1.1f); return l;
    }
    static float Land(float x, float z) => x is > 20 and < 28 && z is > -4 and < 4 ? -5 : z < -20 ? MathF.Min(-20 - z, 30) * (x < 0 ? .35f : 1.6f) : 0;
    /// <summary>Where your character's feet are: the highest floor they could step onto from here.</summary>
    public float Feet(float x, float z, float y) { float g = H(x, z) <= y + .7f ? H(x, z) : y; foreach (var (lo, hi) in Solids) if (x >= lo.X && x <= hi.X && z >= lo.Z && z <= hi.Z && hi.Y <= y + .7f && hi.Y > g) g = hi.Y; return g; }
    public Vector3? CamAt; public float CamYaw, CamDist = 7.5f, CamPitch = .30f; public Vector2 Size = new(1920, 1080); public RenderView View { get { var t = PlayerPos + new Vector3(0, 1.25f, 0); var c = t - new Vector3(MathF.Sin(CamYaw) * MathF.Cos(CamPitch), -MathF.Sin(CamPitch), MathF.Cos(CamYaw) * MathF.Cos(CamPitch)) * CamDist; c.Y = MathF.Max(c.Y, H(c.X, c.Z) + .4f); if (CamAt is { } fix) c = fix; return new RenderView { CameraPos = c, Origin = default, Size = Size, ViewProj = Matrix4x4.CreateLookAt(c, t, Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.78f, Size.X / Size.Y, .1f, 500) }; } }
    public void WantKeys(bool n, bool b) { } public bool Pressed(GameKey k) => Down.Remove(k); public ImFontPtr[] Fonts = []; sealed class Pop : IDisposable { public void Dispose() => ImGui.PopFont(); } public IDisposable Font(int s) { ImGui.PushFont(Fonts[s == 54 ? 2 : s == 32 ? 1 : 0]); return new Pop(); }
    public void ShowNativeHud(bool s) => Native = s; public void Play(Sfx s) => Heard.Add(s); public void Music(Track t) => Now = t; public void Volume(float a, float b, bool c) { }
}
