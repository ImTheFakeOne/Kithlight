using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game; using Kithlight.Render;

/// <summary>A FakeHost that misbehaves on request: no floor, walls everywhere, numbers that are none.</summary>
sealed class ChaosHost(FakeHost h) : IGameHost
{
    public readonly FakeHost H = h; public IWorldLayer? World { get; set; } public int Floor; /* 0 as it is, 1 none, 2 NaN, 3 now and then, 4 only a tiny ledge, 5 a tiny ledge over a deep drop */ public Vector3 Ledge; public bool Walls, LostPlayer, LostCamera, NoPlaces; public Travel Allowed { get; set; } = Travel.All; public Travel Knock; public Travel Refused() { var k = Knock; Knock = Travel.None; return k; } public IReadOnlyList<MapPlace> Places => NoPlaces ? [] : H.Places; public bool City => H.City; public (string Key, string Name) Area { get; set; } = ("", ""); public bool Wet(Vector3 p) => H.Wet(p); /* ground further off than this isn't loaded yet */ public float Loaded = 1e9f; readonly Random r = new(5); static readonly Vector3 None = new(float.NaN);
    public bool Ready { get; set; } = true; public string Name => H.Name; public string HomeWorld => H.HomeWorld; public string CurrentWorld => H.CurrentWorld; public uint Territory => H.Territory; public uint Instance => H.Instance; public bool FieldZone => H.FieldZone; public string ZoneName => H.ZoneName;
    public Vector3 PlayerPos => LostPlayer ? None : H.PlayerPos; public float PlayerRot => LostPlayer ? float.NaN : H.PlayerRot; public IReadOnlyList<Limb> Bodies => H.Bodies; public bool Suspended => H.Suspended; public bool Mounted => H.Mounted; public bool Typing => false; public float EorzeaHour => H.EorzeaHour; public Vector3? Aetheryte => H.Aetheryte; public Vector4 ChatRect => H.ChatRect; public IReadOnlyList<Passerby> Others => H.Others;
    public RenderView View { get { var v = H.View; if (LostCamera) { v.CameraPos = None; v.ViewProj = new Matrix4x4(float.NaN, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0); } return v; } }
    public bool Ground(Vector3 from, float down, out Vector3 p) { p = default; if (new Vector2(from.X - H.PlayerPos.X, from.Z - H.PlayerPos.Z).Length() > Loaded) return false; if (Floor == 1 || Floor == 3 && r.Next(3) == 0) return false; if (Floor == 2) { p = None; return true; } if (Floor > 3 && new Vector2(from.X - Ledge.X, from.Z - Ledge.Z).Length() > 1.4f) { p = new(from.X, Ledge.Y - 30, from.Z); return Floor == 5 && from.Y - p.Y <= down; } return H.Ground(from, down, out p); }
    public bool Blocked(Vector3 a, Vector3 b) => Walls || H.Blocked(a, b);
    public bool Pressed(GameKey k) => H.Pressed(k); public void WantKeys(bool n, bool b) { } public IDisposable Font(int s) => H.Font(s); public void ShowNativeHud(bool s) => H.ShowNativeHud(s); public void Play(Sfx s) { if (H.Heard.Count > 50) H.Heard.Clear(); H.Play(s); } public void Music(Track t) => H.Music(t); public void Volume(float a, float b, bool c) { }
}

sealed class ChaosException(string s) : Exception(s);

/// <summary>A renderer that steps down, wakes up and fails as it is told, and reads every frame it gets the way the graphics card would.</summary>
sealed class ChaosLayer(Action<string, string> note) : IWorldLayer
{
    readonly FrameSwap swap = new(); readonly HashSet<KithMesh> known = new(ReferenceEqualityComparer.Instance); public bool On = true, ThrowBegin, ThrowSubmit, Lax; public long Now, Frames, Asked; public int Shapes => known.Count; public int MostKith, MostMotes, MostParts, MostRings; public Vector3 You; public bool Working { get { Asked++; return On; } }
    public WorldFrame Begin() { if (ThrowBegin) { ThrowBegin = false; throw new ChaosException("Begin"); } return swap.Begin(); }
    public void Submit(WorldFrame f) { if (ThrowSubmit) { ThrowSubmit = false; throw new ChaosException("Submit"); } if (!swap.Submit(f, Now)) note("not the frame that was given out", ""); if (swap.Take(Now) is { } g) Check(g); else note("no frame to draw", ""); }
    static bool Fine(Vector3 v) => float.IsFinite(v.X + v.Y + v.Z); static bool In(float v, float lo, float hi) => v >= lo && v <= hi;
    static bool Fine(in Matrix4x4 m) => float.IsFinite(m.M11 + m.M12 + m.M13 + m.M14 + m.M21 + m.M22 + m.M23 + m.M24 + m.M31 + m.M32 + m.M33 + m.M34 + m.M41 + m.M42 + m.M43 + m.M44);
    void Check(WorldFrame f)
    {
        Frames++; MostKith = Math.Max(MostKith, f.Kith.Count); MostMotes = Math.Max(MostMotes, f.Motes.Count); MostParts = Math.Max(MostParts, f.PartCount); MostRings = Math.Max(MostRings, f.Rings.Count + f.Shadows.Count); if (!Lax && (!Fine(f.Eye) || !Fine(f.ViewProj))) note("frame: camera", $"{f.Eye}"); if (!float.IsFinite(f.Time)) note("frame: time", ""); if (f.PartCount > f.Parts.Length) note("frame: more parts than room", "");
        var l = f.Light; if (!Fine(l.SunDir) || !Fine(l.SunColour) || !Fine(l.Ambient) || !Fine(l.FogColour) || !float.IsFinite(l.FogStart + l.FogEnd + l.FogMost)) note("frame: light", ""); if (f.Kith.Count > 400) note("frame: far too many kith", $"{f.Kith.Count}"); if (f.Motes.Count > 4000) note("frame: too many motes", $"{f.Motes.Count}"); if (f.Rings.Count + f.Shadows.Count > 600) note("frame: too many rings", "");
        foreach (var k in f.Kith)
        {
            if (k.Mesh is null) { note("kith: no mesh", ""); continue; } if (known.Add(k.Mesh)) { var m = k.Mesh; if (m.V.Length == 0 || m.I.Length == 0 || m.I.Length % 3 != 0) note("mesh: empty", $"{m.V.Length} {m.I.Length}"); foreach (var v in m.V) if (v.Part < 0 || v.Part >= m.Parts.Length || !Fine(v.P) || !Fine(v.N) || !Fine(v.C)) { note("mesh: bad corner", $"part {v.Part} of {m.Parts.Length}, {v.P} {v.N} {v.C}"); break; } foreach (var i in m.I) if (i >= m.V.Length) { note("mesh: bad index", ""); break; } }
            if (k.PartsAt < 0 || k.PartsAt + k.Mesh.Parts.Length > f.PartCount) { note("kith: parts out of range", $"{k.PartsAt}+{k.Mesh.Parts.Length} of {f.PartCount}"); continue; }
            for (int i = 0; i < k.Mesh.Parts.Length; i++) { ref var m = ref f.Parts[k.PartsAt + i]; if (!Fine(m)) { note("kith: matrix not finite", $"part {i}, centre {k.Centre}, mesh height {k.Mesh.Height}"); break; } float s = MathF.Max(MathF.Abs(m.M11) + MathF.Abs(m.M12) + MathF.Abs(m.M13), MathF.Abs(m.M21) + MathF.Abs(m.M22) + MathF.Abs(m.M23)); if (s > 30) { note("kith: enormous", $"{s}"); break; } if (!Lax && Vector3.Distance(m.Translation, f.Eye) > 160) { note("kith: far away", $"{Vector3.Distance(m.Translation, f.Eye):0}"); break; } }
            if (!Fine(k.Centre) || !float.IsFinite(k.Radius + k.Flash + k.Dim + k.Time + k.Seed) || !Fine(k.FlashColor)) note("kith: numbers", $"centre {k.Centre} r {k.Radius} flash {k.Flash} dim {k.Dim} time {k.Time} seed {k.Seed}"); if (!In(k.Alpha, 0, 1)) note("kith: alpha", $"{k.Alpha}"); if (!In(k.Flash, 0, 1.001f)) note("kith: flash", $"{k.Flash}"); if (!In(k.Dim, -4, 1.001f)) note("kith: dim", $"{k.Dim}");
        }
        foreach (var s in f.Shadows) if (!Fine(s.Centre) || !In(s.Radius, 0, 30) || !In(s.Height, 0, 40) || !In(s.Alpha, 0, 1)) note("shadow", $"{s.Centre} r {s.Radius} h {s.Height} a {s.Alpha}");
        foreach (var s in f.Rings) if (!Fine(s.Centre) || !Fine(s.Colour) || !In(s.Outer, 0, 60) || !In(s.Inner, 0, s.Outer) || !In(s.Alpha, 0, 1)) note("ring", $"{s.Centre} {s.Inner}-{s.Outer} a {s.Alpha}");
        foreach (var m in f.Motes) if (!Fine(m.Pos) || !Fine(m.Colour) || !In(m.Size, 0, 30) || !float.IsFinite(m.Turn) || !In(m.Alpha, 0, 1) || m.Shape is < 0 or > 4) note("mote", $"{m.Pos} size {m.Size} turn {m.Turn} a {m.Alpha} shape {m.Shape}");
    }
}
static class ChaosFont { public static ImFontPtr[] Fonts = []; public static void Give(FakeHost h) => h.Fonts = Fonts; }
