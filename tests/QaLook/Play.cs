using System.Diagnostics; using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game; using Kithlight.Render;
static unsafe partial class Play
{
    static FakeHost h = null!; static KithGame g = null!; static SoftLayer layer = null!; static Settings cfg = null!; static long now = 1790000000; static readonly List<double> up = new(), dr = new();
    [System.Runtime.InteropServices.DllImport("libc")] static extern int clock_gettime(int id, long* t); static long Cpu() { long* t = stackalloc long[2]; clock_gettime(3, t); return t[0] * 1000000000 + t[1]; } static double Ms(long t) => (Cpu() - t) / 1e6;
    static void Frame(float dt = 1 / 60f) { h.PlayerPos = new(h.PlayerPos.X, FakeHost.H(h.PlayerPos.X, h.PlayerPos.Z), h.PlayerPos.Z); ImGui.GetIO().DeltaTime = dt; ImGui.NewFrame(); var t = Cpu(); g.Update(dt); up.Add(Ms(t)); h.Down.Clear(); t = Cpu(); g.Draw(); dr.Add(Ms(t)); ImGui.Render(); }
    static string Say(List<double> l) { var s = l.Order().ToList(); return $"half under {s[s.Count / 2]:0.00}, 99 in 100 under {s[s.Count * 99 / 100]:0.00}, worst {string.Join(" ", s.TakeLast(5).Reverse().Select(x => x.ToString("0.0")))} (over 4 ms: {s.Count(x => x > 4)} of {s.Count})"; }
    static void Tell(string what) { Console.WriteLine($"{what}: Update {Say(up)}; Draw {Say(dr)}; kith {layer.Last?.Kith.Count}, thickets {layer.Last?.Thickets.Count}, corners by ImGui {g.Stage.Inked}"); up.Clear(); dr.Clear(); }
    static void Start(int seed, bool world = true)
    {
        ImGui.CreateContext(); var io = ImGui.GetIO(); io.IniFilename = null; io.DisplaySize = new(1920, 1080); io.BackendFlags |= ImGuiBackendFlags.RendererHasVtxOffset; layer = new SoftLayer { Working = world }; h = new FakeHost { World = layer }; const string ttf = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"; h.Fonts = [io.Fonts.AddFontFromFileTTF(ttf, 20), io.Fonts.AddFontFromFileTTF(ttf, 32), io.Fonts.AddFontFromFileTTF(ttf, 54)]; io.Fonts.Build(); byte* px = null; int w = 0, hh = 0; io.Fonts.GetTexDataAsRGBA32(0, &px, &w, &hh);
        cfg = new Settings { AutoJoin = false, WildKith = 2 }; g = new KithGame(h, cfg, Directory.CreateTempSubdirectory().FullName, seed) { TimeSource = () => now }; g.Enter(); g.Save.Started = true; g.Save.Journey.Chapters.UnionWith([0, 1, 2, 3, 4, 5, 6, 7, 8]); for (int i = 1; i <= 6; i++) g.Save.Add(KithFactory.Create(i * 7, 30, i)); g.RefreshCompanion();
    }
    public static void Zones()
    {
        // First frames after the plugin starts in a field, then into other zones; who is new there is counted
        Start(1); var met = new HashSet<KithMesh>(); var fresh = new List<(int, int)>(); int n = 0; foreach (uint z in new uint[] { 148, 134, 145, 156, 397, 148 })
        {
            h.Territory = z; h.PlayerPos = new(z % 7 * 40, 0, z % 5 * 30); int had = met.Count, peak = 0; for (int i = 0; i < 600; i++) { Frame(); int nu = 0; foreach (var k in layer.Last!.Kith) if (k.Mesh.Skin is not null && met.Add(k.Mesh)) nu++; if (nu > 1) { fresh.Add((n, nu)); peak = Math.Max(peak, nu); } n++; }
            Tell($"zone {z}, first 10 s, {met.Count - had} bodies never seen before, {peak} at most in one frame");
        }
        if (g.Stage.Rays > 0) Console.WriteLine($"worst rays {g.Life.WorstRays} wild, {g.Wilds.WorstRays} thickets");
    }
    public static void Long()
    {
        // Half an hour of walking at 30 a second, a new zone every three minutes, Detail changed now and then, a battle started and left
        Start(2); GC.Collect(); long before = GC.GetTotalMemory(true); uint[] zs = [148, 134, 145, 156, 397]; int bad = 0; var rnd = new Random(1); for (int s = 0; s < 1800; s++)
        {
            now++; if (s % 180 == 0) { h.Territory = zs[s / 180 % 5]; h.PlayerPos = default; } if (s % 47 == 0) { cfg.Detail = rnd.Next(3); cfg.WildKith = rnd.Next(3); } if (s % 61 == 0) layer.Working = rnd.Next(4) > 0; for (int i = 0; i < 30; i++) { float a = s * .05f; if (g.Battle is null) { h.PlayerPos += new Vector3(MathF.Sin(a), 0, MathF.Cos(a)) * 6 / 30; h.CamYaw = a; } else if (i == 5) h.Down.Add(GameKey.D1); try { Frame(1 / 30f); } catch (Exception e) { if (bad++ < 3) Console.WriteLine(e); } if (layer.Working && layer.Last is { } f) foreach (var k in f.Kith) if (k.PartsAt + k.Mesh.Parts.Length > f.PartCount || !float.IsFinite(k.Centre.X + k.Radius)) bad++; }
            if (s % 300 == 299) { layer.Working = true; Tell($"{(s + 1) / 60} min, {(GC.GetTotalMemory(true) - before) / 1e6:0.0} MB more than at the start, faults {bad}"); }
        }
    }
    public static void Old()
    {
        Start(3, false); g.Life.Unlimited = false; for (int i = 0; i < 900; i++) Frame(); up.Clear(); dr.Clear(); for (int i = 0; i < 200; i++) Frame(); Tell("the simple way in a full field");
        layer.Working = true; for (int i = 0; i < 300; i++) Frame(); up.Clear(); dr.Clear(); for (int i = 0; i < 200; i++) Frame(); Tell("the same with the real renderer"); foreach (var k in Enumerable.Range(1, 51)) { g.Save.Seen.Add(k); g.Save.Befriended.Add(k); } g.Save.Den.AddRange(Enumerable.Range(1, 48).Select(i => KithFactory.Create(i, 20, i)));
        foreach (Page p in Enum.GetValues<Page>()) { try { g.Satchel.Show(p); for (int i = 0; i < 20; i++) Frame(); up.Clear(); dr.Clear(); for (int i = 0; i < 40; i++) Frame(); Tell($"satchel {p}, {ImGui.GetDrawData().TotalVtxCount} corners"); } catch (Exception e) { Console.WriteLine($"satchel {p}: {e.Message}"); } } g.Satchel.Open = false;
    }
}
