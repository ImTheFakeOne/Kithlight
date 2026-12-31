// Plays the real C# rules with fixed seeds and writes down what came of it, for game/tests/rules.mjs to replay in JavaScript.
//   dotnet run -c Release --project game/tools/proof -m:1              writes game/tests/proof/rules.json.gz
//   dotnet run -c Release --project game/tools/proof -m:1 -- battle 17 prints every event of one battle, to look at beside the same from JavaScript
// Every turn is written as text, every number of it, and kept as a fingerprint of that text: one digit different anywhere, and the fingerprint is another. Floats are written as their bits.
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Kithlight.Core;

const int Battles = 4000; CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; int only = args is ["battle", var one] ? int.Parse(one) : -1; string root = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(root, "game", "tools", "export", "overrides.json"))) root = Path.GetDirectoryName(root)!;
static int Bits(float f) => BitConverter.SingleToInt32Bits(f);
static string Print(string s) { uint a = 0x811C9DC5, b = 0x1234567; foreach (char c in s) { a = (a ^ c) * 0x01000193; b = (b ^ c) * 0x5BD1E995; b ^= b >> 13; } return $"{a:x8}{b:x8}"; }
static string KithText(Kith k) => $"{k.Species},{k.Level},{k.Xp},{k.Hp},{k.Temperament},{(k.Prismatic ? 1 : 0)},{(k.Elder ? 1 : 0)},[{string.Join(' ', k.Talents)}],[{string.Join(' ', k.Training)}],[{string.Join(' ', k.Moves)}],[{string.Join(' ', Enum.GetValues<Stat>().Select(s => KithFactory.GetStat(k, s)))}],{k.Nickname},{k.Lantern}";
static string ViewText(FighterView? v) => v is null ? "-" : $"{v.Slot},{v.Species},{v.Name},{v.Level},{(v.Prismatic ? 1 : 0)},{(v.Elder ? 1 : 0)},{v.Hp}/{v.MaxHp},{v.Stamina}/{v.MaxStamina},[{string.Join(' ', v.Holds!)}],{(v.Spent ? 1 : 0)},[{string.Join(' ', v.Steps)}],[{string.Join(' ', v.Conditions.Select(c => $"{c.Status}{c.Turns}"))}],{v.TeamIndex},{v.TeamAlive}/{v.TeamSize}";
static string EventText(BattleEvent e) => $"{e.Kind}|{e.Side}{e.Slot}|{e.Text}|{e.MoveKey}|{e.Value}|{e.TargetSide},{e.TargetSlot}|{Bits(e.Multiplier)}|{(e.Critical ? 1 : 0)}|{e.Status}|{e.Stat}|{e.Result}|{ViewText(e.View)}";
static string ActText(BattleAction? a) => a is null ? "-" : $"{a.Type}{(a.Type is ActionType.Move or ActionType.Swap ? a.Index : 0)}>{(a.Type == ActionType.Move ? a.Target : 2)}";
static object?[]? Flat(BattleAction? a) => a is null ? null : [(int)a.Type, a.Index, a.Item, a.Target];
var o = new Dictionary<string, object>();

// --- Random numbers ---
if (only < 0)
{
    var nums = new List<string>(); long[] seeds = [0, 1, -1, 7, 4242, int.MaxValue, int.MinValue, 123456789012, -98765432109876, long.MaxValue, long.MinValue];
    foreach (long s in seeds) { var r = new Rng(s); var l = new List<string> { $"{Rng.Hash(s)}", $"{Rng.Hash(s, 3, -5)}", $"{(int)Rng.Hash(1, s)}" }; for (int i = 0; i < 200; i++) l.Add((i % 5) switch { 0 => $"{r.Next()}", 1 => $"{r.Int(i + 1)}", 2 => $"{r.Range(-i, i)}", 3 => $"{Bits(r.Float())}", _ => $"{r.Percent(i % 101)}" }); nums.Add(string.Join(' ', l)); }
    o["seeds"] = seeds.Select(s => s.ToString()); o["numbers"] = nums.Select(Print);

    // --- Kith: every species, at every level, made three times ---
    var kith = new List<string>(); var xp = new List<string>(); int all = GameData.AllSpecies.Count; for (int s = 1; s <= all; s++)
    {
        var b = new StringBuilder(); for (int lv = 1; lv <= 100; lv++) { b.Append(KithFactory.XpForLevel(s, lv)).Append(' '); for (int n = 0; n < 3; n++) { var k = KithFactory.Create(s, lv, s * 7919 + lv * 31 + n * 1_000_003, n == 1); if (n == 2) { k.Elder = true; k.Hp = KithFactory.MaxHp(k); } b.Append(KithText(k)).Append(';'); } } kith.Add(Print(b.ToString()));
        b.Clear(); for (int lv = 1; lv <= 100; lv++) for (int y = 1; y <= 100; y++) for (int q = 0; q < 4; q++) b.Append(KithFactory.XpReward(new Kith { Species = s, Level = lv, Elder = q > 1 }, y, q % 2 == 1)).Append(' '); xp.Add(Print(b.ToString()));
    }
    o["kith"] = kith; o["xp"] = xp;

    // --- Growing up: a thousand kith, each with twenty foes behind them ---
    var grown = new List<string>(); for (int i = 0; i < 1000; i++)
    {
        var r = new Rng(Rng.Hash(i, 501)); var k = KithFactory.Create(r.Range(1, all), r.Range(1, 60), i); if (i % 9 == 0) k.Hp = 0; if (i % 4 == 0) k.Moves.RemoveAt(k.Moves.Count - 1); var b = new StringBuilder(KithText(k)); int cap = r.Range(10, 100);
        for (int n = 0; n < 20; n++) { var foe = KithFactory.Create(r.Range(1, all), Math.Clamp(k.Level + r.Range(-6, 12), 1, 100), i + n * 77); foe.Elder = r.Int(12) == 0; if (r.Int(3) > 0) KithFactory.Train(k, foe); var g = KithFactory.AddXp(k, KithFactory.XpReward(foe, k.Level, r.Int(2) == 0) * r.Range(1, 9), cap); b.Append($"|{g.LevelsGained},{string.Join(' ', g.LearnedMoves)},{string.Join(' ', g.PendingMoves)},{g.EvolvedFrom},{g.EvolvedTo}|{KithText(k)}"); foreach (var m in g.PendingMoves) if (r.Int(2) == 0) k.Moves[r.Int(k.Moves.Count)] = m; k.Moves = k.Moves.Distinct().ToList(); }
        b.Append('|').Append(string.Join(' ', KithFactory.KnowableMoves(k).Order(StringComparer.Ordinal))); grown.Add(Print(b.ToString()));
    }
    o["grown"] = grown;

    // --- Broken kith, put right ---
    var broken = new List<object>(); string[] names = ["", " Bo ", "\u00a0Ada#1\u0007", "A name that is far too long to keep", "\ud83d\udc31cat", "\u3000 \u2003", "Zo\u00eb\u0085"]; string[] odd = ["scuffle", "em2", "ga2", "nonsense", "em2p", "em2m", "x1", "bump", "fl4p", "mis", "", "ti1m", "ti1p"];
    for (int i = 0; i < 1500; i++)
    {
        var r = new Rng(Rng.Hash(i, 502)); var bytes = new byte[16]; for (int n = 0; n < 16; n++) bytes[n] = (byte)r.Int(256); int have = r.Int(3) switch { 0 => 5, 1 => 7, _ => r.Int(9) }; var k = new Kith { Id = new Guid(bytes), Species = r.Range(-1, all + 2), Level = r.Range(-3, 120), Xp = r.Int(2) == 0 ? r.Int(2_000_000) : -5, Hp = r.Range(-10, 500), Temperament = r.Range(-3, 25), Elder = r.Int(5) == 0, Prismatic = r.Int(2) == 0, Nickname = names[r.Int(names.Length)], Lantern = r.Int(3) switch { 0 => "glass", 1 => "torch", _ => "" }, Talents = Enumerable.Range(0, have).Select(_ => r.Range(-4, 40)).ToArray(), Training = Enumerable.Range(0, r.Int(9)).Select(_ => r.Range(-20, 300)).ToArray(), Moves = Enumerable.Range(0, r.Int(6)).Select(_ => odd[r.Int(odd.Length)]).ToList() };
        bool own = r.Int(2) == 0; int max = r.Int(3) == 0 ? 50 : 100; var was = new { id = k.Id.ToString(), species = k.Species, level = k.Level, xp = k.Xp, hp = k.Hp, temperament = k.Temperament, elder = k.Elder, prismatic = k.Prismatic, nickname = k.Nickname, lantern = k.Lantern, talents = k.Talents, training = k.Training, moves = k.Moves.ToArray(), bondedAt = "", bondedBy = "" };
        bool ok = KithFactory.Sanitize(k, max, own); broken.Add(new object[] { was, own ? 1 : 0, max, ok ? Print(KithText(k)) : "" });
    }
    o["broken"] = broken;

    // --- Lanterns. The two floats are given in full: they rest on MathF.Pow, see rules.mjs ---
    var pulls = new List<object>(); for (int i = 0; i < 3000; i++) { var r = new Rng(Rng.Hash(i, 503)); int sp = r.Range(1, all), lv = r.Range(1, 60), max = KithFactory.MaxHp(KithFactory.Create(sp, lv, i)), hp = r.Range(1, max), turn = r.Range(1, 20), known = r.Int(all + 1); bool night = r.Int(2) == 0, met = r.Int(2) == 0; string key = Lanterns.All[r.Int(Lanterns.All.Count)].Key; var st = Enumerable.Range(0, r.Int(3)).Select(_ => (Status)r.Range(1, 15)).ToArray(); float p = Lanterns.Pull(hp, max, key, new Moment(turn, night, met, GameData.GetSpecies(sp), lv, 5), st); pulls.Add(new object[] { hp, max, key, turn, night ? 1 : 0, met ? 1 : 0, sp, lv, st.Select(x => x.ToString()), known, Bits(p), Bits(Lanterns.Bright(p, known)), Bits(Lanterns.Holds(p)), Bits(Lanterns.Chance(p, known)) }); }
    o["pulls"] = pulls;

    // --- Meetings, from the plugin's own tables ---
    var lands = new List<object>(); var into = new List<WildSpawn>(); foreach (var z in Zones.All) foreach (bool night in new[] { false, true })
        {
            // a spot where the mythic may walk if it may anywhere in the zone: the game's own lands have no wider zone round them
            var t = (Thickets.In(z.Territory).FirstOrDefault(x => z.MaxLevel < 40 || Areas.At(z.Territory, x.Thicket.X, x.Thicket.Z) is not { MaxLevel: < 40 }) ?? throw new($"no spot in {z.Name}")).Thicket; var area = Areas.At(t.Territory, t.X, t.Z); var table = Thickets.Table(z, night, t.Kind).Select(e => (E: Areas.Within(e, area), P: e.Percent)).ToList(); var got = new StringBuilder(); int first = 0;
            for (int i = 0; i < 1500; i++) { long luck = Rng.Hash(z.Territory, i, night ? 1 : 0); var w = Spawner.Meet(z, t, night, luck); got.Append(w.Notable ? 1 : 0).Append(KithText(w.Kith)).Append(w.Partner is { } q ? KithText(q) : "").Append(';'); if (w.Kith.Species == 24 || w.Kith.Prismatic) first++; }
            lands.Add(new { land = z.Territory, night, min = area?.MinLevel ?? z.MinLevel, max = area?.MaxLevel ?? z.MaxLevel, lowest = z.MinLevel, highest = z.MaxLevel, pairs = Spawner.PairPercent(z), spawns = table.Select((x, i) => new { species = x.E.Species, weight = x.P, min = x.E.MinLevel, max = x.E.MaxLevel, rare = i == table.Count - 1 }), got = Print(got.ToString()), special = first });
        }
    o["lands"] = lands;

    // --- Steps in a thicket ---
    var walks = new List<string>(); for (int i = 0; i < 50; i++) { var r = new Rng(Rng.Hash(i, 504)); var f = new Footsteps(() => r.Float()); var q = new Rng(Rng.Hash(i, 505)); var l = new List<int>(); for (int n = 0; n < 3000; n++) if (f.Step(q.Float() * (n % 50 == 0 ? 6 : .4f), n % 300 > 20)) { l.Add(n); if (q.Int(4) == 0) f.Rest(); } walks.Add(string.Join(' ', l)); } o["walks"] = walks;

    // --- Glimmer ---
    var shop = new List<string>(); for (int i = 0; i < 2000; i++)
    {
        var r = new Rng(Rng.Hash(i, 506)); var d = new SaveData { Glimmer = r.Int(2) == 0 ? r.Int(300) : r.Int(9000), Sigils = r.Int(256) }; if (r.Int(6) == 0) d.Items.Clear(); if (r.Int(9) == 0) d.Items["paper"] = 998; int many = r.Range(1, 6); for (int n = 0; n < many; n++) d.Team.Add(KithFactory.Create(r.Range(1, all), r.Range(1, 60), i + n)); var l = new List<string>();
        l.Add($"{Shop.LossCost(d)} {Shop.WildPrize(d.Team)} {Shop.RivalPrize(d.Team)} {Shop.SigilPrize(d, r.Range(1, 60))} {d.SigilCount}"); var item = Shop.Items[r.Int(3)]; l.Add($"{Shop.Buy(d, item)}"); var lan = Lanterns.All[r.Int(9)]; int want = r.Range(1, 12); l.Add($"{Shop.Buy(d, lan, want)}"); l.Add($"{Shop.Rest(d, r.Int(2) == 0)}"); l.Add($"{d.Glimmer} {string.Join(' ', d.Items.Where(x => x.Value > 0).OrderBy(x => x.Key, StringComparer.Ordinal).Select(x => $"{x.Key}{x.Value}"))}"); shop.Add(Print(string.Join('|', l)));
    }
    o["shop"] = shop;
}

// --- Battles ---
// kind 0: wild, one or two. 1: rivals. 2: an Elder. 3: a duel. 4: a duel at level 50. Who chooses: the opponents' own judgement on both sides, or a player who does anything at all, allowed or not.
var fights = new List<object>(); var seen = new HashSet<int>(); long events = 0, turns = 0; int caught = 0, levels = 0, evolved = 0, single = 0; var kinds = new Dictionary<string, int>(); var keys = new HashSet<string>(); var ends = new int[4]; string[] rare = ["Time! The", "call it a draw", "getting tired", "starbell rings", "extra bright", "slip away", "can't get clear", "fades away", "frozen solid!", "wakes up!", "Immovable", "pricked", "Hot Shell", "Spore Coat", "Fire Heart", "Steady Light", "Showing off", "no hurry", "feeds on", "saw that", "hard to look", "with cold", "keep the lantern", "itself again", "ready sooner"]; var times = new Dictionary<string, int>();
for (int i = 0; i < Battles; i++)
{
    if (only >= 0 && i != only) continue; var r = new Rng(Rng.Hash(i, 500)); int kind = (i % 10) switch { < 5 => 0, < 7 => 1, 7 => 2, 8 => 3, _ => 4 }, lv = 2 + r.Int(59), count = GameData.AllSpecies.Count; bool anything = i % 2 == 1, idle = i % 100 is 3 or 5 or 9 /* hardly anybody does anything, to see long battles */, expert = kind == 1 && i % 3 == 0, night = r.Int(2) == 0; int seed = r.Int(int.MaxValue), losses = kind == 2 ? r.Int(7) : 0;
    Kith New(int no, int level) { var k = KithFactory.Create(no, Math.Clamp(level, 2, 60), r.Int(int.MaxValue), r.Int(9) == 0); if (r.Int(4) == 0) k.Nickname = "Pip " + r.Int(90); if (r.Int(3) == 0) for (int n = 0; n < 7; n++) k.Training[n] = r.Int(73); if (r.Int(4) == 0) { var can = GameData.GetSpecies(no).Learnset.Where(m => m.Level <= k.Level).Select(m => m.MoveKey).ToList(); for (int n = 0; n < k.Moves.Count; n++) { var m = can[r.Int(can.Count)]; if (!k.Moves.Contains(m)) k.Moves[n] = m; } } if (r.Int(8) == 0) { var every = GameData.Moves.Keys.ToList(); k.Moves = Enumerable.Range(0, 4).Select(_ => every[r.Int(every.Count)]).Distinct().ToList(); } k.Hp = KithFactory.MaxHp(k); if (r.Int(8) == 0) k.Hp = r.Int(k.Hp); return k; }
    int sizeA = r.Range(1, kind == 0 ? 4 : 6), sizeB = kind switch { 0 => r.Range(1, 2), 2 => 1, _ => r.Range(1, 6) }; if (i % 16 is 0 or 1) sizeA = sizeB = 1; var a = new List<Kith>(); var foes = new List<Kith>(); for (int n = 0; n < sizeA; n++) a.Add(New(n == 0 ? 1 + i % count : r.Range(1, count), lv + r.Range(-2, 2))); if (kind == 2) { var e = Zones.Elders[r.Int(8)]; var k = KithFactory.Create(e.Species, e.Level, 4242 + e.Index); k.Elder = true; k.Nickname = e.Name; k.Hp = KithFactory.MaxHp(k); foes.Add(k); a.Clear(); for (int n = 0; n < sizeA; n++) a.Add(New(r.Range(1, count), e.Level + r.Range(-4, 3))); } else for (int n = 0; n < sizeB; n++) foes.Add(New(n == 0 ? 1 + (i / count + i) % count : r.Range(1, count), lv + r.Range(-3, 2)));
    var known = Enumerable.Range(1, count).Where(_ => r.Int(3) == 0).ToHashSet(); if (r.Int(4) == 0) known = Enumerable.Range(1, count).ToHashSet(); var g = new BattleEngine(a, foes, kind is 0 or 2, seed, kind == 4) { Duel = kind >= 3, Losses = losses, Night = night, Known = known, Expert = expert }; foreach (var k in a.Concat(foes)) seen.Add(k.Species); if (sizeA == 1 && foes.Count == 1) single++;
    var start = new { a = a.Select(Pack).ToList(), b = foes.Select(Pack).ToList() }; var prints = new List<string>(); var acts = new List<object?>(); string cur = ""; var fought = new HashSet<int>();
    void Say(string s) { cur += s + "\n"; if (only >= 0) Console.WriteLine(s); } void Tell(List<BattleEvent> l) { events += l.Count; foreach (var e in l) { Say(EventText(e)); kinds[$"{e.Kind}"] = kinds.GetValueOrDefault($"{e.Kind}") + 1; if (e.Kind == EventKind.Use) keys.Add(e.MoveKey); foreach (var w in rare) if (e.Text.Contains(w)) times[w] = times.GetValueOrDefault(w) + 1; } } void Close() { prints.Add(Print(cur)); cur = ""; }
    Tell(g.Start()); Close(); for (int guard = 0; !g.Over && guard < 700; guard++)
    {
        // Everything a screen asks for before choosing
        var b = new StringBuilder(); for (int s = 0; s < 2; s++) for (int q = 0; q < 2; q++) { if (s == 0 && q == 1) g.NextIn = guard % 4 - 1; b.Append($"{g.NeedsSwap(s, q)} {g.Standing(s, q)} {g.ActiveIndex(s, q)} "); if (!g.Standing(s, q)) continue; for (int m = 0; m < 4; m++) { b.Append($"{g.Cost(s, q, m)} {g.Strain(s, q, m)} {g.TeamsUp(s, q, m)} "); for (int t = 0; t < 4; t++) b.Append($"{g.Forecast(s, q, m, t)} {Bits(g.Suits(s, q, m, t))} "); } }
        Say(b.ToString()); g.NextIn = -1; var x = g.ChooseAi(0); var y = g.ChooseAi(1); Say($"{ActText(x[0])} {ActText(x[1])} {ActText(y[0])} {ActText(y[1])}");
        if (anything)
        {
            BattleAction Any(int s) => r.Int(10) switch { 0 => new() { Type = ActionType.Rest }, 1 or 2 => new() { Type = ActionType.Swap, Index = r.Int(7) }, 3 or 4 when s == 0 => new() { Type = ActionType.Lantern, Item = r.Int(20) == 0 ? "torch" : Lanterns.All[r.Int(9)].Key, Target = r.Int(4) }, 5 => new() { Type = ActionType.Item, Item = r.Int(4) switch { 0 => "salve", 1 => "tonic", 2 => "starbell", _ => "soap" }, Target = r.Int(4), Index = r.Int(7) }, 6 when r.Int(4) == 0 => new() { Type = ActionType.Flee }, _ => new() { Type = ActionType.Move, Index = r.Int(5), Target = r.Int(5) - (r.Int(9) == 0 ? 1 : 0) } };
            for (int s = 0; s < 2; s++) for (int q = 0; q < 2; q++) { if (!idle && r.Int(3) > 0) continue; var n = idle && r.Int(25) > 0 ? new BattleAction { Type = ActionType.Rest } : r.Int(12) == 0 ? null : Any(s); g.IsLegal(s, q, n, out var why); Say(why); (s == 0 ? x : y)[q] = n; acts.Add(new object?[] { guard, s, q, Flat(n) }); }
        }
        if (!g.NeedsSwap(0) && !g.NeedsSwap(1)) for (int q = 0; q < 2; q++) if (g.Standing(0, q)) fought.Add(g.ActiveIndex(0, q)); Tell(g.Resolve(x, y)); Close();
    }
    turns += g.Turn; ends[g.Result]++; caught += g.Caught.Count; Say($"{g.Result} {g.Turn} {g.Caught.Count}"); if (kind != 4)
    {
        // Xp for whoever took part, as the plugin's KithGame.Reward shares it out
        var done = foes.Where(k => k.Hp <= 0 || g.Caught.Contains(k)).ToList(); if (done.Count > 0) for (int n = 0; n < a.Count; n++) { var k = a[n]; bool took = fought.Contains(n), down = k.Hp <= 0; if (down && !took) continue; if (took) foreach (var q in done) KithFactory.Train(k, q); if (k.Level >= 60) continue; var res = KithFactory.AddXp(k, done.Sum(q => KithFactory.XpReward(q, k.Level, took)), 60); if (down) k.Hp = 0; levels += res.LevelsGained; if (res.EvolvedTo > 0) evolved++; }
    }
    foreach (var k in a.Concat(foes)) Say(KithText(k)); Close(); fights.Add(new { kind, seed, night = night ? 1 : 0, losses, expert = expert ? 1 : 0, known, start.a, start.b, acts, prints = string.Concat(prints) });
}
static object[] Pack(Kith k) => [k.Species, k.Level, k.Xp, k.Hp, k.Temperament, k.Prismatic ? 1 : 0, k.Elder ? 1 : 0, k.Nickname, k.Talents.ToArray(), k.Training.ToArray(), string.Join(' ', k.Moves)];
if (only >= 0) return; o["battles"] = fights; o["totals"] = new { battles = fights.Count, events, turns, caught, levels, evolved, single, species = seen.Count, moves = keys.Count, ends, kinds, rare = times };
string file = Path.Combine(root, "game", "tests", "proof", "rules.json.gz"); Directory.CreateDirectory(Path.GetDirectoryName(file)!); using (var z = new GZipStream(File.Create(file), CompressionLevel.SmallestSize)) JsonSerializer.Serialize(z, o); Console.WriteLine($"{JsonSerializer.Serialize(o["totals"])}\n{file}: {new FileInfo(file).Length / 1024} KB");
