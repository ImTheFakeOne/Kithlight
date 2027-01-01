using System.Numerics; using Kithlight.Core; using Kithlight.Game;
// The meadow's keeper: where it stands and when, what a ray finds in its way, battles in it, the setting and the line in the log.
int fail = 0; void Check(string n, bool ok, string i = "") { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n} {i}"); if (!ok) fail++; }
foreach (var (use, duty, may) in new[] { (0u, false, true), (1u, false, true), (1u, true, false), (13u, false, false), (14u, false, false), (2u, false, false), (3u, false, false), (18u, false, false), (23u, false, false), (uint.MaxValue, false, false) }) if (MeadowRules.Land(use, duty) != may) Check($"land of use {use}, duty {duty}", false); Check("only open fields and towns", fail == 0);

var land = new Made(); var layer = new SoftLayer(); var h = new FakeHost { Territory = 148, World = layer, Meadow = land, MeadowLand = true, PlayerPos = new(16, FakeHost.H(16, 16), 16) }; string dir = Directory.CreateTempSubdirectory().FullName; var g = new KithGame(h, new Settings { AutoJoin = false }, dir, 3) { TimeSource = () => 1790000000 };
void Run(int n) { for (int i = 0; i < n; i++) { g.Update(1 / 30f); if (h.Suspended) g.Draw(); if (h.Grown is { } s) for (int x = -2; x <= 2; x++) for (int z = -2; z <= 2; z++) s.Tile(x, z); } }
Run(5); Check("nothing before it is switched on", h.Grown is null && !g.Greens.Standing); g.Enter(); g.Save.Started = true; g.Save.Journey.Chapters.UnionWith([0, 1, 2, 3, 4, 5, 6, 7, 8]); g.Save.Add(KithFactory.Create(1, 30, 3)); g.RefreshCompanion(); g.Talk = null; Run(3); Check("there once it is", h.Grown is not null && land.Territory == 148);

// FFXIV has you fight: everything of ours steps aside, the land does not
h.Suspended = true; int was = layer.Submitted; Run(10); Check("it stays while FFXIV has you fight or talk", h.Grown is not null && layer.Submitted == was + 10 && layer.Last!.Kith.Count == 0 && layer.Last.Walkers.Count >= 1, $"{layer.Submitted - was} frames, {layer.Last?.Walkers.Count} walkers"); Check("handed over properly", layer.Broken == 0);
h.MeadowLand = false; was = layer.Submitted; Run(10); Check("gone in a cutscene or a duty", h.Grown is null && layer.Submitted == was); h.Suspended = false; h.MeadowLand = true; Run(2); Check("and back", h.Grown is not null);

// What the server puts there, only a ray can find
FakeHost.Course = FakeHost.Bumps = true; var course = FakeHost.Solids.ToList(); FakeHost.Solids.Clear(); /* nothing but one stall */ float y = FakeHost.H(44, 44); FakeHost.Solids.Add((new(42, y - 2, 42), new(50, y + 1.2f, 48))); var ground = g.Greens.Ground!; h.Loaded = 0; h.PlayerPos = new(40, y, 40); ground.Territory = 1; ground.Territory = 148; Run(400); Check("land that isn't loaded tells nothing", ground.Looked == 0 && ground.Found == 0); h.Loaded = 9999; long rays = ground.Rays; int most = 0; for (int i = 0; i < 900; i++) { long r = ground.Rays; Run(1); most = Math.Max(most, (int)(ground.Rays - r)); }
var b = ground.Of(1, 1); byte At(byte[] l, int x, int z) => l[(z - 32) * MeadowTile.Side + x - 32]; Check("bare where something stands", b is not null && Enumerable.Range(42, 9).All(x => Enumerable.Range(42, 7).All(z => At(b.Open, x, z) == 0)), $"{ground.Found} squares of {ground.Looked}"); Check("and only there", b is not null && At(b.Open, 38, 38) == 255 && At(b.Open, 54, 45) == 255 && At(b.Open, 46, 53) == 255 && ground.Found == 1); Check("a few rays a frame, and none once all is known", most <= Greens.RaysPerFrame && ground.Rays == Same(300), $"{most} at most, {ground.Rays - rays} in all");
long Same(int n) { Run(n); return ground.Rays; } var t = ground.Tile(1, 1)!; Check("squares pass out masked, the source's own stay as they were", At(t.Cover, 45, 45) == 0 && At(t.Cover, 60, 60) == 255 && land.Tile(1, 1)!.Cover.All(c => c == 255) && ReferenceEquals(t, ground.Tile(1, 1)) && !t.Plants.Any(p => p.At.X is > 42 and < 50 && p.At.Z is > 42 and < 48) && t.Plants.Length > 50);
FakeHost.Solids.Clear(); FakeHost.Solids.AddRange(course); FakeHost.Course = FakeHost.Bumps = false;

// A battle presses it low, and it stands up again
var foe = new WildSpawn { Id = "x", Kith = KithFactory.Create(10, 5, 2), X = h.PlayerPos.X + 4, Z = h.PlayerPos.Z }; var a = g.NewActor_(foe.Kith, h.PlayerPos + new Vector3(4, 0, 0)); g.Battle_(new WildOne { Spawn = foe, A = a }); Run(15); float half = h.Low?.Height ?? 9; Run(40); Check("it lies low in a battle, and not at once", g.Battle is not null && half is > .35f and < .95f && h.Low is { } l && MathF.Abs(l.Height - .3f) < .001f, $"{half:0.00} on the way"); g.Battle = null; Run(45); Check("and stands up again", h.Low is null && h.Grown is not null);

// Settings, and the log
Run(2000); string? said = null; for (int i = 0; i < 400 && said is null; i++) { said = g.Greens.News(); Run(1); } Check("one line a minute after coming", said is not null && said.Contains("zone 148") && g.Greens.News() is null, said ?? ""); h.Territory = 135; Run(10); Check("another land, another ground", land.Territory == 135 && g.Greens.News() is null);
g.Cfg.Meadow = false; Run(2); Check("off in the settings", h.Grown is null); g.Cfg.Meadow = true; g.Cfg.InWorld = false; Run(2); Check("nor the simple way", h.Grown is null); g.Cfg.InWorld = true; g.Cfg.MeadowFar = 2; Run(2); Check("how far reaches the painter", Kithlight.Render.Lavish.MeadowFar == 2 && h.Grown is not null);
string file = Path.Combine(dir, "s.json"); g.Cfg.Save(file); var back = Settings.Load(file, null); File.WriteAllText(file, "{\"MeadowFar\":9}"); var odd = Settings.Load(file, null); Check("kept, and on for whoever has never heard of it", back is { Meadow: true, MeadowFar: 2 } && odd is { Meadow: true, MeadowFar: 2 } && new Settings() is { Meadow: true, MeadowFar: 1 }); g.Leave(); Check("gone when Kithlight is switched off", h.Grown is null && !g.Greens.Standing);
Console.WriteLine(fail == 0 ? "ALL PASS" : $"{fail} FAILED"); return fail;

/// <summary>Grass everywhere, on the pretend host's hills.</summary>
sealed class Made : IMeadowSource
{
    readonly Dictionary<(int, int), MeadowTile> kept = new(); public uint Territory { get; set; } public bool Coming(int x, int z) => true;
    public MeadowTile? Tile(int x, int z)
    {
        if (kept.TryGetValue((x, z), out var t)) return t; const int S = MeadowTile.Side; var high = new float[S * S]; for (int i = 0; i < high.Length; i++) high[i] = FakeHost.Hills(x * 32 + i % S, z * 32 + i / S); var cover = new byte[S * S]; Array.Fill(cover, (byte)255); var kind = new MeadowKind[S * S]; Array.Fill(kind, MeadowKind.Lush); var plants = new List<MeadowPlant>(); for (int i = 0; i < 100; i++) { float a = x * 32 + i % 10 * 3.2f + 1, b = z * 32 + i / 10 * 3.2f + 1; plants.Add(new(new(a, FakeHost.Hills(a, b), b), Quaternion.Identity, Vector2.One, 0, 0)); }
        return kept[(x, z)] = new() { X = x, Z = z, Low = high.Min(), High = high.Max(), Ground = high, Cover = cover, Tint = new uint[S * S], Kind = kind, Plants = [.. plants] };
    }
}
static class Inside
{
    const System.Reflection.BindingFlags All = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
    public static Actor NewActor_(this KithGame g, Kith k, Vector3 at) { var a = (Actor)typeof(KithGame).GetMethod("NewActor", All)!.Invoke(g, [k])!; a.Pos = at; a.Fade = 1; return a; }
    public static void Battle_(this KithGame g, WildOne w) { g.Wild.Add(w); typeof(KithGame).GetMethod("StartWild", All)!.Invoke(g, [w]); }
}
