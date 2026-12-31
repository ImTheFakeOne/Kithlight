using System.Reflection;
using Kithlight.Core;

// Plays every Elder with teams that have followed the story there: a starter and three kith from the tables of the zones on the way, no items unless asked for.
// Arguments: battles for each starter, then any number of "index:level:vigor:strike:rest" to try other Elders without changing the game.
int n = args.Length > 0 ? int.Parse(args[0]) : 300; int[] start = [1, 4, 7]; uint[] home = [140, 134, 148];
uint[][] road = [[148, 154], [152, 153, 145, 141], [146], [137], [139], [155], [180], [147, 156]]; int[] arrive = [11, 17, 26, 31, 34, 39, 43, 47];
var boost = (Dictionary<int, (float Vigor, float Strike, float Others)>)typeof(KithFactory).GetField("elders", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
var level = Zones.Elders.Select(e => e.Level).ToArray(); var only = new HashSet<int>();
foreach (var a in args.Skip(1)) { var p = a.Split(':'); int e = int.Parse(p[0]); only.Add(e); if (p.Length < 5) continue; level[e] = int.Parse(p[1]); boost[Zones.Elders[e].Species] = (float.Parse(p[2]), float.Parse(p[3]), float.Parse(p[4])); }

// A kith raised from a low level by somebody who never swaps a move: the first four it learned are what it has. The hardest case there is.
static Kith Raised(int no, int from, int lv, int seed) { var k = KithFactory.Create(no, Math.Min(from, lv), seed); KithFactory.AddXp(k, KithFactory.XpForLevel(no, lv) - k.Xp, lv); KithFactory.Heal(k); return k; }
static int Grown(int no, int lv) { for (var s = GameData.GetSpecies(no); s.EvolvesTo != 0 && lv >= s.EvolveLevel; s = GameData.GetSpecies(no)) no = s.EvolvesTo; return no; }
List<Kith> Team(int e, int s, int lv, int size, int seed)
{
    var r = new Rng(Rng.Hash(seed, e, s, 71)); bool raised = seed % 2 == 0; var t = new List<Kith> { raised ? Raised(start[s], 5, lv + 1, r.Int(1 << 30)) : KithFactory.Create(Grown(start[s], lv + 1), lv + 1, r.Int(1 << 30)) }; var used = new HashSet<int> { Root(start[s]) };
    // Kith from the last two chapters are likeliest to still be on the team.
    var zones = road.Take(e + 1).TakeLast(2).SelectMany(z => z).ToList(); if (e < 2) zones.Add(home[seed % 3]);
    for (int guard = 0; t.Count < size && guard < 400; guard++)
    {
        uint land = zones[r.Int(zones.Count)]; var table = Spawner.Table(Zones.All.First(z => z.Territory == land), r.Percent(50)); int roll = r.Int(100); SpawnEntry who = table[0]; foreach (var x in table) if ((roll -= x.Percent) < 0) { who = x; break; }
        if (!used.Add(Root(who.Species))) continue; int at = lv - (t.Count == 3 ? 1 : 0); if (who.MinLevel > at + 2) continue; t.Add(raised ? Raised(who.Species, r.Range(who.MinLevel, who.MaxLevel), at, r.Int(1 << 30)) : KithFactory.Create(Grown(who.Species, at), at, r.Int(1 << 30)));
    }
    return t;
}
static int Root(int no) { while (GameData.AllSpecies.FirstOrDefault(p => p.EvolvesTo == no) is { } p) no = p.No; return no; }
(double Win, double Turns) Play(int e, int s, int lv, int size = 4, int salves = 0)
{
    int won = 0; long turns = 0; var el = Zones.Elders[e];
    Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = 2 }, i =>
    {
        var b = KithFactory.Create(el.Species, level[e], 4242 + e); b.Elder = true; KithFactory.Heal(b); var g = new BattleEngine(Team(e, s, lv, size, i), [b], true, i); g.Start(); int left = salves;
        while (!g.Over)
        {
            var a = g.ChooseAi(0); if (left > 0) for (int q = 0; q < 2; q++) if (left > 0 && g.Standing(0, q) && g.View(0, q) is { } v && v.Hp < v.MaxHp * .4f && a[q] is { Type: not ActionType.Swap }) { var u = new BattleAction { Type = ActionType.Item, Item = "salve", Target = q }; if (g.IsLegal(0, q, u, out _)) { a[q] = u; left--; } }
            g.Resolve(a, g.ChooseAi(1));
        }
        if (g.Result == 0) Interlocked.Increment(ref won); Interlocked.Add(ref turns, g.Turn);
    });
    return (100.0 * won / n, (double)turns / n);
}
// Of a hundred teams, how many lose six times running? Nothing in a fight is luck, so a team that loses once tends to lose again.
int Stuck(int e, int s, int lv, bool eased)
{
    int walls = 0; var el = Zones.Elders[e];
    Parallel.For(0, 100, new ParallelOptions { MaxDegreeOfParallelism = 2 }, i => { for (int t = 0; t < 6; t++) { var b = KithFactory.Create(el.Species, level[e], 4242 + e); b.Elder = true; KithFactory.Heal(b); var g = new BattleEngine(Team(e, s, lv, 4, i), [b], true, i * 50 + t) { Losses = eased ? t : 0 }; g.Start(); while (!g.Over) g.Resolve(g.ChooseAi(0), g.ChooseAi(1)); if (g.Result == 0) return; } Interlocked.Increment(ref walls); });
    return walls;
}
// How many wins the next level takes, for everyone who fights.
void Train(uint land, int lv) { var z = Zones.All.First(z => z.Territory == land); double xp = 0, need = 0; foreach (var t in new[] { Spawner.Table(z, false), Spawner.Table(z, true) }) foreach (var w in t) { int at = (w.MinLevel + w.MaxLevel) / 2; xp += w.Percent / 200.0 * KithFactory.XpReward(KithFactory.Create(w.Species, at, 1), lv, true); } foreach (int s in start) need += (KithFactory.XpForLevel(s, lv + 1) - KithFactory.XpForLevel(s, lv)) / 3.0; Console.WriteLine($"level {lv} in {z.Name} ({z.MinLevel}-{z.MaxLevel}): {need / xp:0.0} wins for a level"); }
if (only.Count == 0) { Train(148, 11); Train(154, 11); Train(152, 11); Train(141, 17); Train(152, 17); Train(145, 17); Train(153, 17); }
bool good = true; Console.WriteLine("Elder (level, team)            fire water plant |  avg turns | +2 levels       | -1   three  2 salves | lose six running (without holding back)");
foreach (var e in Zones.Elders)
{
    if (only.Count > 0 && !only.Contains(e.Index)) continue; int i = e.Index, lv = arrive[i]; var x = start.Select((_, s) => Play(i, s, lv)).ToArray(); var up = start.Select((_, s) => Play(i, s, lv + 2).Win).ToArray(); double Avg(Func<int, double> f) => Enumerable.Range(0, 3).Average(f);
    var walls = start.Select((_, s) => Stuck(i, s, lv, true)).ToArray(); double low = x.Min(v => v.Win), avg = x.Average(v => v.Win); bool ok = low >= 42 && avg is >= 57 and <= 92 && up.Average() >= 83 && up.Min() >= 68 && walls.Max() <= 10; good &= ok;
    Console.WriteLine($"{e.Name,-18} ({level[i]}, {lv})  {string.Join(" ", x.Select(v => $"{v.Win,5:0}"))} | {avg,4:0} {x.Average(v => v.Turns),5:0.0} | {string.Join(" ", up.Select(v => $"{v,4:0}"))} | {Avg(s => Play(i, s, lv - 1).Win),3:0}  {Avg(s => Play(i, s, lv, 3).Win),4:0}  {Avg(s => Play(i, s, lv, 4, 2).Win),4:0}     | {string.Join(" ", walls)} ({string.Join(" ", start.Select((_, s) => Stuck(i, s, lv, false)))})  {(ok ? "" : "out of bounds")}");
}
Console.WriteLine(good ? "All Elders are fair" : "FAILED"); return good || only.Count > 0 ? 0 : 1;
