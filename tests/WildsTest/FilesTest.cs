using System.Numerics; using Kithlight.Core; using Kithlight.Game;
/// <summary>Thickets on land that FFXIV's files tell of: on the meadow, off the roads, and the same for everybody, however and whenever their files were read.</summary>
static class FilesTest
{
    /// <summary>Made-up files: a meadow with roads and plazas across it, squares that come late and in an order of their own.</summary>
    sealed class Files(Func<float, float, (float Cover, float Wild)> what, int late = 0, int seed = 1) : IMeadowSource
    {
        uint territory; int asks; public uint Territory { get => territory; set { if (territory == value) return; territory = value; asks = 0; made.Clear(); ready.Clear(); } } public bool None, Hole; public bool? Known => None ? false : asks++ < late ? null : true; readonly Dictionary<(int, int), MeadowTile> made = new(); readonly Dictionary<(int, int), int> ready = new(); readonly Random r = new(seed);
        public bool Coming(int x, int z) => !None && !Hole; public int Asked;
        public MeadowTile? Tile(int x, int z)
        {
            Asked++; if (None || Hole) return null; if (!made.TryGetValue((x, z), out var t)) { if (late > 0) { int left = ready.GetValueOrDefault((x, z), r.Next(late)); ready[(x, z)] = left - 1; if (left > 0) return null; } const int S = MeadowTile.Side; var g = new float[S * S]; var c = new byte[S * S]; var w = new byte[S * S]; var k = new MeadowKind[S * S]; for (int i = 0; i < S * S; i++) { float wx = x * 32 + i % S, wz = z * 32 + i / S; g[i] = FakeHost.H(wx, wz); var (a, b) = what(wx, wz); c[i] = (byte)(a * 255); w[i] = (byte)(b * 255); k[i] = a > 0 ? MeadowKind.Lush : MeadowKind.None; } made[(x, z)] = t = new() { X = x, Z = z, Ground = g, Cover = c, Tint = new uint[S * S], Kind = k, Wild = w, Low = g.Min(), High = g.Max() }; } return t;
        }
    }
    
    /// <summary>Roads every 55 yalms, 7 wide, and paved squares.</summary>
    static (float, float) Town(float x, float z) { bool road = MathF.Abs(x / 55 - MathF.Round(x / 55)) * 55 < 3.5f || MathF.Abs(z / 71 - MathF.Round(z / 71)) * 71 < 3.5f || (((int)MathF.Floor(x / 90) * 7 + (int)MathF.Floor(z / 90) * 13) & 7) == 0; return road ? (0, 0) : (.9f, 1); }
    static (float, float) Sand(float x, float z) => (0, Town(x, z).Item2);
    public static void Run(Action<string, bool, string> check)
    {
        void Check(string n, bool ok, string i = "") => check("files: " + n, ok, i);
        {   // By the rules alone, in every land
            int sites = 0, stand = 0, moved = 0, fewest = 999; float far = 0, close = 999, worst = 1; bool same = true, clear = true; var a = new Files(Town); var b = new Files(Town); foreach (var z in Zones.All)
            {
                var all = Thickets.In(z.Territory); Dictionary<string, Thicket> Up(Files f, IEnumerable<ThicketSite> order) { var at = new Dictionary<string, Thicket?>(); Thicket? One(ThicketSite s) { if (at.TryGetValue(s.Thicket.Id, out var t)) return t; if (s.Before.Any(o => One(o) is not null)) return at[s.Thicket.Id] = null; return at[s.Thicket.Id] = Thickets.Settle(f, s, out var q, out _) == Thickets.Ground.Yes ? q : null; } foreach (var s in order) One(s); return at.Where(q => q.Value is not null).ToDictionary(q => q.Key, q => q.Value!); }
                var one = Up(a, all); var two = Up(b, all.Reverse()); same &= one.Count == two.Count && one.All(q => two.TryGetValue(q.Key, out var o) && o == q.Value); sites += all.Count(s => s.Rank == 0); stand += one.Count; fewest = Math.Min(fewest, one.Count); var l = one.Values.ToList(); foreach (var t in l)
                {
                    var was = all.First(s => s.Thicket.Id == t.Id).Thicket; float d = MathF.Sqrt((was.X - t.X) * (was.X - t.X) + (was.Z - t.Z) * (was.Z - t.Z)); if (d > 0) moved++; far = Math.Max(far, d); foreach (var o in l) if (o != t) close = Math.Min(close, MathF.Sqrt((o.X - t.X) * (o.X - t.X) + (o.Z - t.Z) * (o.Z - t.Z))); int n = 0, on = 0; for (float x = -t.Radius; x <= t.Radius; x += .5f) for (float y = -t.Radius; y <= t.Radius; y += .5f) if (t.Holds(t.X + x, t.Z + y)) { n++; if (Town(t.X + x, t.Z + y).Item1 > 0) on++; } worst = Math.Min(worst, on / (float)n);
                    foreach (var p in Areas.In(z.Territory)) if (p.Aetheryte && MathF.Sqrt((p.X - t.X) * (p.X - t.X) + (p.Z - t.Z) * (p.Z - t.Z)) - t.Radius < 25) clear = false;
                }
            }
            Check("the same ones for everybody, whatever is asked first", same); Check("most of each on the meadow", worst > .55f, $"{100 * worst:0}% at worst"); Check("enough left between roads and plazas", fewest >= 30 && stand > sites * .7, $"{stand} of {sites}, {fewest} in the emptiest land, {moved} moved aside by up to {far:0.0} yalms"); Check("still apart, and clear of aetherytes", close > 30 && far <= 8 && clear, $"{close:0.0} yalms at the closest");
            var s0 = Thickets.In(148)[0]; Check("no answer before the files are read, and none from a land without ground", Thickets.Settle(new Files(Town, 5), s0, out _, out _) == Thickets.Ground.Wait && Thickets.Settle(new Files(Town) { None = true }, s0, out _, out _) == Thickets.Ground.Silent && Thickets.Settle(new Files(Town) { Hole = true }, s0, out _, out _) == Thickets.Ground.Silent);
            int plaza = 0, sand = 0, dirt = 0; foreach (var s in Thickets.In(141)) { if (Thickets.Settle(new Files((_, _) => (0, 0)), s, out _, out _) == Thickets.Ground.Yes) plaza++; if (Thickets.Settle(new Files(Sand), s, out _, out bool barren) == Thickets.Ground.Yes && barren) sand++; if (Thickets.Settle(new Files((x, z) => ((int)MathF.Floor(x / 30) & 1) == 0 ? (1, 1) : (0, 1)), s, out var q, out bool b2) == Thickets.Ground.Yes) { if (b2) dirt++; } } Check("none on a plaza without end, some on sand without end, and never on an earthen road through a meadow", plaza == 0 && sand > Thickets.In(141).Count / 2 && dirt == 0, $"{plaza}, {sand} of {Thickets.In(141).Count}, {dirt}");
        }
        {   // In the live game: two Keepers whose files come at different speeds, from different sides
            var a = Areas.In(148)[3]; LiveTest.Walker New(float x, float z, int late, int seed) { var w = new LiveTest.Walker(148, x, z); w.H.Meadow = new Files(Town, late, seed); return w; } var p = New(a.X - 70, a.Z - 40, 3, 5); var q = New(a.X + 60, a.Z + 50, 40, 9); p.Wait(10); q.Wait(25); Dictionary<string, Thicket> Round(LiveTest.Walker w) => w.G.Wilds.Standing.Where(t => MathF.Sqrt((t.X - a.X) * (t.X - a.X) + (t.Z - a.Z) * (t.Z - a.Z)) < 150).ToDictionary(t => t.Id); var one = Round(p); var two = Round(q);
            Check("two Keepers see the same thickets in the same places", one.Count > 4 && one.Count == two.Count && one.All(t => two.TryGetValue(t.Key, out var o) && o == t.Value), $"{one.Count} and {two.Count}"); Check("without a single ray", p.G.Wilds.WorstRays == 0 && q.G.Wilds.WorstRays == 0 && p.G.Wilds.ByFiles > 5, $"{p.G.Wilds.ByFiles} settled by the files, the other {p.G.Wilds.Decided - p.G.Wilds.ByFiles} are spares whose betters stand");
            using (var _ = Fonts.Begin()) if (p.H.World is SoftLayer l) { p.G.Stage.Draw([]); bool bare = true; int n = 0; foreach (var t in l.Last!.Thickets) for (int i = 0; i < t.Ground.Length; i++) { float gap = 2 * t.Shape.Radius / (t.Side - 1), x = t.Shape.X - t.Shape.Radius + i % t.Side * gap, z = t.Shape.Z - t.Shape.Radius + i / t.Side * gap; n++; if (Town(x, z).Item1 == 0 && Town(x + 1, z).Item1 == 0 && Town(x - 1, z).Item1 == 0 && Town(x, z + 1).Item1 == 0 && Town(x, z - 1).Item1 == 0 && float.IsFinite(t.Ground[i])) bare = false; } Check("handed to the renderer with the land below, and no ground where it is paved", bare && l.Last.Thickets.Count > 2 && l.Last.Thickets.All(t => t.Land is { Barren: false }), $"{l.Last.Thickets.Count} thickets, {n} points"); }
            var near = one.Values.OrderBy(t => Flat(p, t)).First(); p.Jump(near.X, near.Z); int met = 0, wild = 0; var r = new Random(3); for (int i = 0; i < 400 && met < 5; i++) { double ang = r.NextDouble() * 6.28; p.Go(near.X + (float)Math.Cos(ang) * near.Radius * .5f, near.Z + (float)Math.Sin(ang) * near.Radius * .5f); if (p.G.Battle is not null) { met++; p.End(2); p.G.Wild.Clear(); p.Wait(3); } wild = Math.Max(wild, p.G.Wild.Count); } Check("kith live and hide in them as ever", met == 5 && p.Said.Count > 0 && wild > 3, $"{met} meetings, {wild} wild kith about");
        }
        {   // Lands the files say nothing of: as before
            var a = Areas.In(148)[3]; var w = new LiveTest.Walker(148, a.X, a.Z); w.H.Meadow = new Files(Town) { None = true }; w.Wait(12); Check("where the files know nothing rays decide, as ever", w.G.Wilds.ByFiles == 0 && w.G.Wilds.Standing.Count() > 3, $"{w.G.Wilds.Standing.Count()} stand");
        }
    }
    static float Flat(LiveTest.Walker w, Thicket t) => MathF.Abs(w.H.PlayerPos.X - t.X) + MathF.Abs(w.H.PlayerPos.Z - t.Z);
}
