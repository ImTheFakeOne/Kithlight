using System.Numerics; using System.Reflection; using System.Runtime.CompilerServices; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game; using Kithlight.Render;
namespace Kithlight;

/// <summary>
/// .NET turns a method into machine code when it is first called, on the thread that calls it. Switching Kithlight on calls two thousand for the first time,
/// which held FFXIV up for 100 to 250 ms. So all of that is done beforehand, on a quiet thread, from the moment the plugin is loaded: every method of ours
/// is compiled, every table built, every kith read and measured, and then a pretend Keeper on a pretend field plays a minute of it, because what
/// .NET's own lists and our save need is only found by using them.
/// Nothing waits for it. Whoever is quicker than it does the rest of the work themselves, as before.
/// </summary>
public static class Rehearsal
{
    static int begun; static volatile bool stop; static volatile Thread? thread;
    /// <summary>Everything is ready. For tests and the log.</summary>
    public static bool Done { get; private set; } public static double Seconds { get; private set; } public static int Methods { get; private set; } /// <summary>What kept it from finishing.</summary>
    public static string Trouble { get; private set; } = "";
    public static void Begin()
    {
        if (Interlocked.Exchange(ref begun, 1) != 0) return; thread = new Thread(Run) { IsBackground = true, Priority = ThreadPriority.BelowNormal, Name = "Kithlight rehearses" }; thread.Start();
    }
    /// <summary>The plugin is being unloaded: nothing of ours may go on running.</summary>
    public static void End() { stop = true; if (thread is { } t && t != Thread.CurrentThread) t.Join(3000); }
    static void Run()
    {
        var clock = System.Diagnostics.Stopwatch.StartNew(); try
        {
            // What a player meets first comes first
            Type[] first = [typeof(KithGame), typeof(Stage), typeof(WildLife), typeof(Wilds), typeof(Tale), typeof(Satchel), typeof(Hud)]; var all = new List<Type>(first); foreach (var a in new[] { typeof(GameData).Assembly, typeof(KithGame).Assembly }) foreach (var t in Types(a)) if (!first.Contains(t)) all.Add(t);
            Tables(all); foreach (var t in all) { if (stop) return; Compile(t); } KithModels.Warm(); Compile(typeof(Dalamud.Bindings.ImGui.ImDrawListPtr)); Lists(); Play(); Kith(); Done = !stop;
        }
        catch (Exception e) { Trouble = e.ToString(); } finally { Seconds = clock.Elapsed.TotalSeconds; thread = null; }
    }
    static Type[] Types(Assembly a) { try { return a.GetTypes(); } catch (ReflectionTypeLoadException e) { return e.Types.Where(t => t is not null).ToArray()!; } }
    static void Compile(Type t)
    {
        const BindingFlags Ours = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static; MethodBase[] l; try { if (t.ContainsGenericParameters || t.IsInterface) return; l = [.. t.GetMethods(Ours), .. t.GetConstructors(Ours)]; } catch { return; }
        foreach (var m in l) { if (stop) return; try { if (m.IsAbstract || m.ContainsGenericParameters || (m.Attributes & MethodAttributes.PinvokeImpl) != 0) continue; RuntimeHelpers.PrepareMethod(m.MethodHandle); Methods++; } catch { /* something this version of FFXIV or Dalamud doesn't have: whoever calls it will say so */ } }
    }
    /// <summary>What is worked out once and kept. None of it needs FFXIV.</summary>
    static void Tables(List<Type> all)
    {
        foreach (var t in all) { if (stop) return; try { if (t.Namespace is { } n && (n.StartsWith("Kithlight.Core") || n == "Kithlight.Game") && !t.ContainsGenericParameters && t.TypeInitializer is not null) RuntimeHelpers.RunClassConstructor(t.TypeHandle); } catch { } }
    }
    /// <summary>What only the interface uses, and ImGui lives on one thread: its tables of measured text, and a portrait.</summary>
    static void Lists()
    {
        // The same types as in Ui: whoever changes them there changes them here, and HitchTest tells when it was forgotten
        var a = new Dictionary<(string, float, Letter), (Vector2, int)>(); var b = new Dictionary<(string, float, float), List<string>>(); var c = new Dictionary<string, (float, int)>(); for (int i = 0; i < 40; i++) { a[("a", i, Letter.Text)] = default; b[("a", i, 1)] = []; c["a" + i] = default; } a.TryGetValue(("a", 2, Letter.Title), out _); b.TryGetValue(("a", 2, 1), out _); c.TryGetValue("a2", out _); c.Remove("a2"); foreach (var q in c) _ = q.Value; a.Clear(); b.Clear();
        var box = new List<Box> { new(0, 0, 1, 1) }; box.AddRange(box.ToArray()); var boxes = new List<(Box, int)> { (box[0], 1) }; boxes.AddRange(boxes.ToArray()); foreach (var q in boxes) _ = q.Item2; var (cam, aim) = KithModels.Sitting(KithModels.Get(10)); var v = new RenderView { CameraPos = cam, Size = new(100, 100), ViewProj = Matrix4x4.CreateLookAt(cam, aim, Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.6f, 1, .05f, 100) };
        foreach (int no in new[] { 10, 1 }) KithRenderer.Build(KithModels.Get(no), new KithPose { Time = 1 }, Matrix4x4.Identity, v, new RenderStyle { LightDir = Vector3.UnitY, LightColor = Vector3.One, Ambient = new(.5f), Alpha = 1 }, new MeshFrame());
    }
    static void Kith() { foreach (var s in GameData.AllSpecies) { if (stop) return; try { Body.Of(s.No); } catch { } } foreach (int id in new[] { KithModels.Guide, KithModels.Rival + 1, KithModels.Pickup, KithModels.Lantern }) try { Body.Of(id); } catch { } }

    // --- The pretend minute ---
    /// <summary>Gentle hills under an empty sky. Nobody hears or sees anything here.</summary>
    internal sealed class Nowhere : IGameHost, IWorldLayer, IMeadowSource
    {
        IMeadowSource? IGameHost.Meadow => this; bool IGameHost.MeadowLand => true; IMeadowSource? grown; public void Grow(IMeadowSource? from, (Vector3 At, float Radius, float Height, Vector3 From)? battle) => grown = from; readonly Dictionary<(int, int), MeadowTile> tiles = new();
        /// <summary>As the painter would.</summary>
        public void Ask() { if (grown is { } g) for (int x = -2; x <= 2; x++) for (int z = -2; z <= 2; z++) g.Tile((int)MathF.Floor(PlayerPos.X / 32) + x, (int)MathF.Floor(PlayerPos.Z / 32) + z); }
        uint IMeadowSource.Territory { get; set; } bool IMeadowSource.Coming(int x, int z) => true; /* one of the lands has no files, so that feeling for the ground with rays is rehearsed as well */ bool? IMeadowSource.Known => Territory != 397;
        MeadowTile? IMeadowSource.Tile(int x, int z) { if (tiles.TryGetValue((x, z), out var t)) return t; const int S = MeadowTile.Side; var high = new float[S * S]; for (int i = 0; i < high.Length; i++) high[i] = High(x * 32 + i % S, z * 32 + i / S) - ((x + z & 1) == 0 ? 0 : .6f); /* as if something stood on every other square */ var cover = new byte[S * S]; Array.Fill(cover, (byte)255); return tiles[(x, z)] = new() { X = x, Z = z, Ground = high, Cover = cover, Tint = new uint[S * S], Kind = new MeadowKind[S * S], Plants = [new(new(x * 32 + 5, 0, z * 32 + 5), Quaternion.Identity, Vector2.One, 0, 0)] }; }
        readonly WorldFrame frame = new(); bool IWorldLayer.Working => true; public WorldFrame Begin() { frame.Clear(); return frame; } public void Submit(WorldFrame f) { } public IWorldLayer? World => this;
        public bool Live => true; public bool Ready => true; public string Name => "Nobody"; public string HomeWorld => "Nowhere"; public string CurrentWorld => "Nowhere"; public uint Territory { get; set; } = 134; public uint Instance => 0; public bool FieldZone => true; public string ZoneName => "Nowhere"; public Vector3 PlayerPos { get; set; } public float PlayerRot => 1.5f; public IReadOnlyList<Limb> Bodies => []; public bool Suspended => false; public bool Mounted => false; public bool Typing => false; public float EorzeaHour => 13; public Vector3? Aetheryte => null; public Vector4 ChatRect => default; public IReadOnlyList<Passerby> Others => []; public GameKey? Press;
        public static float High(float x, float z) => MathF.Sin(x * .06f) * 1.3f + MathF.Cos(z * .05f) * 1.5f; public bool Ground(Vector3 from, float down, out Vector3 p) { p = new(from.X, High(from.X, from.Z), from.Z); return from.Y >= p.Y && from.Y - p.Y <= down; } public bool Blocked(Vector3 a, Vector3 b) => false;
        public RenderView View { get { var to = PlayerPos + new Vector3(0, 1.3f, 0); var c = to + new Vector3(0, 3, -7); return new() { CameraPos = c, Size = new(1920, 1080), ViewProj = Matrix4x4.CreateLookAt(c, to, Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.78f, 16 / 9f, .1f, 500) }; } }
        public bool Pressed(GameKey k) { if (Press != k) return false; Press = null; return true; } public void WantKeys(bool numbers, bool back) { } sealed class None : IDisposable { public void Dispose() { } } public IDisposable Font(int size) => new None(); public void ShowNativeHud(bool show) { } public void Play(Sfx s) { } public void Music(Track t) { } public void Volume(float sfx, float music, bool mute) { }
    }
    static void Play()
    {
        string dir = Path.Combine(Path.GetTempPath(), "kithlight-rehearsal-" + Guid.NewGuid().ToString("N")); var h = new Nowhere(); var g = new KithGame(h, new Settings { AutoJoin = false, OnFoot = false }, dir, 5) { TimeSource = () => 1790000000 }; try
        {
            void Run(int frames, float walk) { for (int i = 0; i < frames && !stop; i++) { h.PlayerPos += new Vector3(walk / 15, 0, 0); h.PlayerPos = h.PlayerPos with { Y = Nowhere.High(h.PlayerPos.X, h.PlayerPos.Z) }; if (g.Battle is not null && i % 3 == 0) h.Press = GameKey.D1; g.Update(1 / 15f); g.DrawWorld(); _ = g.Wilds.News(); _ = g.Greens.News(); h.Ask(); for (int w = 0; w < 1000 && !stop && !g.Settled; w++) { Thread.Sleep(2); g.Update(0); } /* the land is laid out beside us, and without it nothing is rehearsed */ } }
            g.Enter(); for (int w = 0; w < 1000 && !stop && !g.Active; w++) { Thread.Sleep(2); g.Update(0); } if (!g.Active) return; Run(20, 0); g.Save.Started = true; g.Save.Journey.Chapters.UnionWith([0, 1, 2, 3]); g.Save.Add(KithFactory.Create(1, 12, 3)); g.Save.Add(KithFactory.Create(4, 12, 4)); g.RefreshCompanion(); g.Talk = null; Run(60, 0); Run(150, 6);
            foreach (uint z in new uint[] { 148, 397 }) { h.Territory = z; h.PlayerPos = new(100, 0, 100); Run(75, 6); } if (g.Battle is null && g.Wild.Count > 0) g.StartWild(g.Wild[0]); Run(150, 0);
        }
        catch (Exception e) { Trouble = e.ToString(); }
        finally { try { g.Dispose(); } catch { } try { Directory.Delete(dir, true); } catch { } }
    }
}
