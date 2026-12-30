using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game;
/// <summary>A pretend FFXIV that knows its real map: every zone and city with its true place names, on gently rolling ground.</summary>
sealed class StoryHost : IGameHost
{
    public bool Ready { get; set; } = true; public string Name => "Ana Reed"; public string HomeWorld => "Lich"; public string CurrentWorld => "Lich"; uint territory; List<MapPlace> places = new();
    /// <summary>No names at all, as when FFXIV's map can't be read. Nowhere: no ground either.</summary>
    public bool Nameless, Nowhere; public Func<Vector3, bool>? Solid;
    public uint Territory { get => territory; set { territory = value; places = Places.All.Where(p => p.Territory == value).Select(p => new MapPlace(p.Name, "~" + p.Name, p.X, p.Z, p.Aetheryte)).ToList(); } }
    public uint Instance => 0; public bool City => Journey.Cities.ContainsKey(territory); public bool FieldZone => !City; public string ZoneName => Journey.ZoneName(territory); public IReadOnlyList<MapPlace> Places_ => places; IReadOnlyList<MapPlace> IGameHost.Places => Nameless ? [] : places; public (string Key, string Name) Area { get; set; } = ("", "");
    public Vector3 PlayerPos { get; set; } public float PlayerRot { get; set; } public IReadOnlyList<Limb> Bodies => []; public bool Suspended { get; set; } public bool Mounted { get; set; } public bool Typing => false; public float EorzeaHour { get; set; } = 13; public Vector4 ChatRect => default; public IReadOnlyList<Passerby> Others => [];
    /// <summary>Only an aetheryte near enough is really there, as in FFXIV.</summary>
    public Vector3? Aetheryte { get { if (Nameless) return null; MapPlace? best = null; foreach (var p in places) if (p.Aetheryte && Flat(p) < 90 && (best is null || Flat(p) < Flat(best.Value))) best = p; return best is { } b ? new(b.X, H(b.X, b.Z), b.Z) : null; } } float Flat(MapPlace p) => Vector2.Distance(new(p.X, p.Z), new(PlayerPos.X, PlayerPos.Z));
    public static float H(float x, float z) => MathF.Sin(x * .03f) * 1.2f + MathF.Cos(z * .025f); public void Go(float x, float z) => PlayerPos = new(x, H(x, z), z);
    public bool Ground(Vector3 f, float d, out Vector3 p) { p = new(f.X, H(f.X, f.Z), f.Z); return !Nowhere && Solid?.Invoke(p) != true && p.Y <= f.Y && f.Y - p.Y <= d; } public bool Blocked(Vector3 a, Vector3 b) => false;
    public RenderView View { get { var t = PlayerPos + new Vector3(0, 1.3f, 0); var c = t + new Vector3(0, 2, -6); return new() { CameraPos = c, Size = new(1920, 1080), ViewProj = Matrix4x4.CreateLookAt(c, t, Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.78f, 16 / 9f, .1f, 500) }; } }
    public HashSet<GameKey> Down = new(); public bool Pressed(GameKey k) => Down.Remove(k); public void WantKeys(bool n, bool b) { } sealed class Pop : IDisposable { public void Dispose() { } } public IDisposable Font(int size) => new Pop(); public void ShowNativeHud(bool show) { } public void Play(Sfx s) { } public void Music(Track t) { } public void Volume(float a, float b, bool c) { }
    public Travel Allowed { get; set; } = Travel.All; public Travel Tried; public Travel Refused() { var t = Tried & ~Allowed; Tried = Travel.None; return t; }
}
