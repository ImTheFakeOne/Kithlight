using System.Text.Json; using Kithlight.Core; using static T;
/// <summary>The rules: every quest from every state, with every save written and read on the way.</summary>
static class RuleTests
{
    static readonly string dir = Directory.CreateTempSubdirectory("journey").FullName; static int files;
    /// <summary>Writes a save and opens it again, as if the player had stopped for the day.</summary>
    public static SaveData Again(SaveData d) { string p = Path.Combine(dir, $"{files++}.json"); SaveStore.Save(p, d); var r = SaveStore.Load(p); foreach (var f in Directory.GetFiles(dir)) File.Delete(f); return r; }
    public static SaveData Fresh(uint territory) { var d = new SaveData { Version = SaveData.Current }; Journey.Settle(d, territory); Journey.Sync(d); return d; }
    public static void Choose(SaveData d) { d.Add(KithFactory.Create(4, 5, 3)); d.Started = true; }
    /// <summary>What a player has that nobody may take away.</summary>
    public sealed record Goods(int Kith, int Levels, int Xp, int Sigils, int Glimmer, Dictionary<string, int> Items, int Cap, Travel Open, int Chapters, int Finished) { public static Goods Of(SaveData d) { var all = d.Team.Concat(d.Den).ToList(); return new(all.Count, all.Sum(k => k.Level), all.Sum(k => k.Xp), d.SigilCount, d.Glimmer, new(d.Items), d.LevelCap, Journey.Opened(d), d.Journey.Chapters.Count, d.Journey.Finished.Count); }
        public string Lost(Goods was, string brought = "") => Kith < was.Kith ? "kith" : Levels < was.Levels ? "levels" : Xp < was.Xp ? "xp" : Sigils < was.Sigils ? "sigils" : Glimmer < was.Glimmer ? "glimmer" : Cap < was.Cap ? $"the limit went from {was.Cap} to {Cap}" : (Open & was.Open) != was.Open ? "a way of travelling" : Chapters < was.Chapters ? "a chapter" : Finished < was.Finished ? "a quest" : was.Items.FirstOrDefault(i => i.Key != brought && Items.GetValueOrDefault(i.Key) < i.Value).Key ?? ""; }
    /// <summary>Does what the step asks for, the way the live game reports it.</summary>
    public static List<JourneyNews> Do(SaveData d, NextStep n)
    {
        var s = n.Do; uint t = s.At.Territory == 0 ? 148 : s.At.Territory; string who = Journey.Person(s); int kith = s.Target is "" or "starter" ? 10 : GameData.AllSpecies.FirstOrDefault(x => Journey.Suits(s.Target, x.No))?.No ?? 10; if (s.Kind == StepKind.Befriend && s.Target == "starter") { Choose(d); return Journey.Sync(d); }
        if (s.Kind == StepKind.Elder) { d.Sigils |= 1 << Journey.ElderOf(n.Quest, s)!.Index; return Journey.Sync(d); } if (s.Kind == StepKind.Bring) { string w = Journey.Wanted(s); if (Journey.IsItem(w)) Shop.Give(d, w, s.Count); else if (!Journey.Has(d, s)) { int no = GameData.AllSpecies.First(x => Journey.Suits(w, x.No)).No; if (d.Team.Count >= 6) { d.Den.Add(d.Team[^1]); d.Team.RemoveAt(d.Team.Count - 1); } d.Team.Add(KithFactory.Create(no, 5, 1)); } }
        return Journey.Report(d, new Deed(s.Kind, who != "" ? 9999u : t, who != "" ? who : s.Kind is StepKind.Reach or StepKind.Rest ? s.At.Place : "", kith));
    }
    /// <summary>Plays to the end of the written story. Returns what went wrong, or nothing.</summary>
    public static SaveData End = new();
    public static string Finish(SaveData d, Random? r = null, bool sides = false, bool stop = false, bool other = false, Action<SaveData>? each = null) { End = d; return Go(d, r, sides, stop, other, each); }
    static string Go(SaveData d, Random? r, bool sides, bool stop, bool other, Action<SaveData>? each)
    {
        for (int turn = 0; turn < 2000; turn++)
        {
            Journey.Sync(d); each?.Invoke(d); if (sides) foreach (var q in Journey.Offered(d).ToList()) if (r is null || Journey.Current(d) is null || r.Next(3) == 0) Journey.Start(d, q); var was = Goods.Of(d); var run = Journey.Active(d).ToList(); if (Journey.Current(d) is not { } c) { if (!sides || run.Count == 0) return Journey.Offered(d).Any() && sides ? "side quests are left" : ""; }
            else if (run.Count == 0) { if (Book(c)) return $"nothing to do in chapter {c.Number}"; d.Sigils |= 1 << c.Elder; continue; /* not written yet: its Elder ends it */ }
            var n = Journey.At(d, run[r?.Next(run.Count) ?? 0]); string at = $"{n.Quest.Id} step {n.Step}"; var news = other && n.Do.Kind != StepKind.Elder && !(n.Do.Target == "starter") ? Journey.SeeTo(d, n.Quest) : Do(d, n); if (news.Count == 0) return at + ": nothing happened"; string lost = Goods.Of(d).Lost(was, n.Do.Kind == StepKind.Bring ? Journey.Wanted(n.Do) : ""); if (lost != "") return $"{at}: lost {lost}"; if (stop) End = d = Again(d);
        }
        return "never ends";
    }
    static bool Book(Chapter c) => Journey.Book.Quests.Any(q => q.Chapter == c.Number && !q.Side);
    static SaveData Clone(SaveData d) => JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(d))!;

    public static void Run()
    {
        var bad = new List<string>(); foreach (uint home in new uint[] { 148, 140, 134, 1185, 0 }) { var d = Fresh(home); string w = Finish(d, stop: true); d = End; if (w != "") bad.Add($"from {home}: {w}"); if (w == "" && (d.LevelCap != Journey.OpenCap || Journey.Opened(d) != Travel.All)) bad.Add($"from {home}: limit {d.LevelCap}, open {Journey.Opened(d)} at the end"); } All("the main story from every home, saved and opened again at every step", bad);
        bad.Clear(); for (int i = 0; i < 300; i++) { var r = new Random(i); string w = Finish(Fresh(new uint[] { 148, 140, 134 }[i % 3]), r, true); if (w != "") bad.Add($"seed {i}: {w}"); } All("every quest, side quests too, in 300 orders", bad);

        // Every state the story can be in, and from each both ways on: by playing, and by the other way
        bad.Clear(); int states = 0; foreach (uint home in new uint[] { 148, 140, 134 }) foreach (bool sides in new[] { false, true }) Finish(Fresh(home), sides ? new Random(5) : null, sides, each: s => { states++; string a = Finish(Clone(s)), b = Finish(Clone(s), other: true), c = Finish(Clone(s), new Random(states), true); if (a + b + c != "") bad.Add($"{home}, {Journey.Next(s)?.Quest.Id}: {a} {b} {c}"); }); All("from every state on, also when somebody has to help out", bad, $"{states} states");

        // Elders in any order, before or during the story
        bad.Clear(); for (int mask = 0; mask < 256; mask++) { var d = Fresh(148); Choose(d); d.Sigils = mask; int cap = d.LevelCap; Journey.Sync(d); if (d.LevelCap != cap) bad.Add($"{mask}: sigils alone moved the limit"); string w = Finish(d); if (w != "") bad.Add($"Elders {Convert.ToString(mask, 2)} early: {w}"); } All("Elders beaten early, in every combination", bad);

        // What must not count
        bad.Clear(); int tried = 0; Finish(Fresh(148), new Random(9), true, each: s =>
        {
            foreach (var q in Journey.Active(s).ToList()) { var n = Journey.At(s, q); foreach (var k in Enum.GetValues<StepKind>()) foreach (uint t in new uint[] { 148, 9999 }) { if (k == n.Do.Kind && (t == n.Do.At.Territory || n.Do.At.Territory == 0 || k is StepKind.Talk or StepKind.Bring || Journey.Person(n.Do) != "")) continue; tried++; var c = Clone(s); Journey.Report(c, new Deed(k, t, "nobody", 1), Journey.Active(c).First(x => x.Id == q.Id)); if (Journey.At(c, q).Step != n.Step || c.Journey.Counts.GetValueOrDefault(Journey.Id(q)) != s.Journey.Counts.GetValueOrDefault(Journey.Id(q))) bad.Add($"{q.Id} step {n.Step} ({n.Do.Kind}) took {k} in {t}"); } }
        }); All("nothing else counts", bad, $"{tried} tries");

        // Rewards once only, whatever is called again
        { var d = Fresh(148); var paid = new Dictionary<string, int>(); var chapters = new List<int>(); for (int i = 0; i < 500 && Journey.Next(d) is { } n; i++) foreach (var x in Do(d, n).Concat(Journey.Sync(d)).Concat(Journey.SeeTo(d, Journey.Book.Quests[0])).Concat(Journey.Start(d, Journey.Book.Quests[0]))) { if (x.Kind == NewsKind.Finished) paid[Journey.Id(x.Quest!)] = paid.GetValueOrDefault(Journey.Id(x.Quest!)) + 1; if (x.Kind == NewsKind.ChapterDone) chapters.Add(x.Chapter!.Number); } int g = d.Glimmer; foreach (var q in Journey.Book.Quests.Where(q => Journey.Done(d, q.Id))) { Journey.Start(d, q); Journey.SeeTo(d, q); } Check("rewards are given once", paid.Values.All(v => v == 1) && chapters.Distinct().Count() == chapters.Count && d.Glimmer == g, $"{paid.Count} quests, {chapters.Count} chapters"); }
        { var d = Fresh(148); Choose(d); d.Items["paper"] = Shop.MaxStack; d.Glimmer = 0; while (d.Journey.Finished.Count == 0) Do(d, Journey.Next(d)!); Check("a full bag loses nothing", d.Items["paper"] == Shop.MaxStack && d.Glimmer > 0, $"{d.Glimmer} glimmer"); }

        // The lock
        bad.Clear(); { var caps = new List<int>(); Finish(Fresh(148), each: s => { if (caps.LastOrDefault() != s.LevelCap) caps.Add(s.LevelCap); }); string got = string.Join(",", caps); if (got != "10,16,23,32,37,40,45,49,53,100") bad.Add("limits were " + got); foreach (int cap in caps.SkipLast(1)) { var k = KithFactory.Create(4, cap, 1); int xp = k.Xp; if (KithFactory.AddXp(k, 1_000_000, cap).LevelsGained != 0 || k.Xp != xp) bad.Add($"xp at {cap}"); var up = KithFactory.Create(4, cap - 1, 1); KithFactory.AddXp(up, 1_000_000, cap); if (up.Level != cap || up.Xp != KithFactory.XpForLevel(up.Species, cap)) bad.Add($"xp was stored on the way to {cap}"); var over = KithFactory.Create(4, cap + 5, 1); xp = over.Xp; KithFactory.AddXp(over, 5000, cap); if (over.Xp != xp || over.Level != cap + 5) bad.Add($"above {cap}"); } }
        All("kith at the limit gain nothing, stored or hidden", bad);
        // Other rules that lean on the limit
        bad.Clear(); foreach (var c in Journey.Book.Chapters) { int cap = c.LevelCap; if (!Zones.All.Any(z => z.MinLevel <= cap && z.MaxLevel >= cap - 6)) bad.Add($"nowhere to train up to {cap}"); if (c.Elder >= 0 && Zones.All.First(z => z.Territory == Zones.Elders[c.Elder].Territory).MinLevel > cap + 4) bad.Add($"wild kith by {Zones.Elders[c.Elder].Name} can't be invited"); } var end = new SaveData { Started = true, Sigils = 255 }; Journey.Credit(end); if (Lanterns.All.Any(l => l.Price > 0 && !Shop.Sells(end, l))) bad.Add("a lantern is never sold"); if (!Zones.All.Any(z => z.MinLevel >= 90) || end.LevelCap < 100) bad.Add("the far lands can't be played"); All("somewhere to train, lanterns to buy, and the far lands afterwards", bad);

        // Damaged or from another version: always repaired into something that goes on
        bad.Clear(); for (int i = 0; i < 400; i++) { var r = new Random(i); var d = Fresh(148); if (i % 5 > 0) Choose(d); var j = d.Journey; foreach (var q in Journey.Book.Quests) { if (r.Next(6) == 0) j.Under[Journey.Id(q)] = r.Next(-3, 40); if (r.Next(6) == 0) j.Counts[Journey.Id(q)] = r.Next(-9, 90); if (r.Next(8) == 0) j.Finished.Add(Journey.Id(q)); } for (int c = 0; c < 9; c++) if (r.Next(5) == 0) j.Chapters.Add(c); j.Under["gone"] = 7; j.Finished.Add("older"); j.Tracked = "gone"; j.Home = r.Next(3) == 0 ? "" : "shroud"; d.Sigils = r.Next(256); d = Again(d); string w = Finish(d, new Random(i), true); if (w != "") bad.Add($"seed {i}: {w}"); if (!d.Journey.Finished.Contains("older") || !d.Journey.Under.ContainsKey("gone")) bad.Add($"seed {i}: threw away what it didn't know"); } All("nonsense in the save never stops the story", bad);
        { string p = Path.Combine(dir, "nulls.json"); File.WriteAllText(p, """{"Version":4,"Needs":3,"Started":true,"Journey":{"Under":null,"Counts":null,"Finished":null,"Chapters":null,"Home":null,"Tracked":null,"Later":5}}"""); var d = SaveStore.Load(p); SaveStore.Save(p, d); Check("empty fields are mended, and unknown ones kept", Finish(d) == "" && File.ReadAllText(p).Contains("\"Later\"")); File.Delete(p); }

        // The journal
        bad.Clear(); Finish(Fresh(140), new Random(2), true, each: s => { var j = Journey.Journal(s); if (j.Count != Journey.Book.Chapters.Length || j.Count(c => c.State == TaleState.Now) != (Journey.Current(s) is null ? 0 : 1)) bad.Add("chapters"); foreach (var c in j) { if (c.State == TaleState.Ahead && c.Quests.Count > 0) bad.Add("tells what lies ahead"); foreach (var q in c.Quests) { if (q.State == TaleState.Now && (q.Steps[^1].State != TaleState.Now || q.Steps[^1].Done >= q.Steps[^1].Count)) bad.Add($"{q.Id} has no step now"); if (q.State == TaleState.Done && q.Steps.Any(x => x.State != TaleState.Done || x.Done != x.Count)) bad.Add($"{q.Id} isn't done"); } } if (j.FirstOrDefault(c => c.State == TaleState.Now) is { } now && (now.LevelCap != s.LevelCap || now.NextCap <= now.LevelCap)) bad.Add($"limits {now.LevelCap}, then {now.NextCap}"); }); All("the journal tells what is, and not what comes", bad.Distinct().ToList());
    }
}
