using System.Text.Json.Nodes; using Kithlight.Core; using static T;
/// <summary>Keepers from before there was a story: they lose nothing, and know what to do.</summary>
static class OldSaves
{
    /// <summary>A save as 0.5.1 wrote it: version 3, and not a word about a journey.</summary>
    static SaveData Old(int sigils, bool started = true, params int[] levels)
    {
        var d = new SaveData { Started = started, Sigils = sigils, Glimmer = 777, Keeper = "Ana Reed" }; for (int i = 0; i < levels.Length; i++) { var k = KithFactory.Create(1 + i * 3, levels[i], i); k.Xp += 7; d.Add(k); } d.Items["glass"] = 4; string p = Path.Combine(Directory.CreateTempSubdirectory("old").FullName, "ana.json"); SaveStore.Save(p, d); var j = JsonNode.Parse(File.ReadAllText(p))!.AsObject(); j.Remove("Journey"); j["Version"] = 3; j["Needs"] = 3; j["Future"] = "kept"; File.WriteAllText(p, j.ToJsonString()); return SaveStore.Load(p);
    }
    static int Before(int count) => new[] { 16, 23, 32, 37, 40, 45, 49, 53, 100 }[count];
    public static void Run()
    {
        var bad = new List<string>(); for (int mask = 0; mask < 256; mask++)
        {
            int[] lv = [16, 60, 12, 99, 5, 33, 100, 1]; var d = Old(mask, true, lv); string n = $"sigils {Convert.ToString(mask, 2)}"; var all = d.Team.Concat(d.Den).ToList(); if (!all.Select(k => k.Level).SequenceEqual(lv) || all.Where(k => k.Level < 100).Any(k => k.Xp != KithFactory.XpForLevel(k.Species, k.Level) + 7)) bad.Add($"{n}: levels or xp changed"); if (d.Sigils != mask || d.Glimmer != 777 || d.Items["glass"] != 4 || d.Items["paper"] != 10) bad.Add($"{n}: something is gone"); if (d.Extra?.ContainsKey("Future") != true) bad.Add($"{n}: unknown fields lost");
            if (d.LevelCap != Before(d.SigilCount)) bad.Add($"{n}: limit {d.LevelCap}, it was {Before(d.SigilCount)}"); if (d.Journey.Chapters.Contains(0) != (mask != 0) || !d.Journey.Returning || d.Journey.Skipped != (mask != 0)) bad.Add($"{n}: the wrong beginning"); foreach (var e in Zones.Elders) if (d.HasSigil(e.Index) != d.Journey.Chapters.Contains(e.Index + 1)) bad.Add($"{n}: chapter {e.Index + 1}");
            Journey.Settle(d, 141); Journey.Sync(d); var c = Journey.Current(d); if (mask != 255 && (c is null || d.HasSigil(c.Elder))) bad.Add($"{n}: no chapter to go on with"); if (c is not null && Journey.Book.Quests.Any(q => q.Chapter == c.Number && !q.Side) && Journey.Next(d) is not { Step: 0 }) bad.Add($"{n}: no first step"); if (mask == 255 && (d.LevelCap != 100 || Journey.Opened(d) != Travel.All || Journey.Next(d) is not null)) bad.Add("all eight sigils: something is still shut");
            var was = RuleTests.Goods.Of(d); d = RuleTests.Again(d); string lost = RuleTests.Goods.Of(d).Lost(was); if (lost != "") bad.Add($"{n}, opened twice: lost {lost}"); string w = RuleTests.Finish(d, stop: mask % 16 == 5); if (w != "") bad.Add($"{n}: {w}"); d = RuleTests.End; if (d.SigilCount != 8) bad.Add($"{n}: {d.SigilCount} sigils at the end");
        }
        All("old saves with any sigils, kith far above the limit too", bad, "256 kinds");
        { var d = Old(0, true, 13, 12, 12); Journey.Settle(d, 148); Journey.Sync(d); var n = Journey.Next(d); bool begins = d.LevelCap == 16 && n is { Step: 0, Chapter.Number: 0 } && Journey.LiftedBy(d)?.Number == 1; var caps = new HashSet<int>(); while (Journey.Current(d)?.Number == 0) { caps.Add(d.LevelCap); RuleTests.Do(d, Journey.Next(d)!); } Check("a Keeper with level 13 kith and no sigil is told the prologue, with room to grow all the way", begins && caps.SetEquals([16]) && d.LevelCap == 16 && d.Team.Count == 3 && d.Team[0].Level == 13 && Journey.Journal(d)[0].NextCap == 16, $"limits {string.Join(",", caps)}, {d.Team.Count} kith"); }
        { var d = Old(0, false); Journey.Settle(d, 148); Journey.Sync(d); Check("a game that was opened but never begun gets the prologue", !d.Journey.Returning && Journey.Current(d)?.Number == 0 && d.LevelCap == 10 && Journey.Next(d)?.Step == 0 && RuleTests.Finish(d) == ""); }
        { var d = Old(0, true); Journey.Sync(d); Check("begun, but with no kith left: still goes on", RuleTests.Finish(d) == ""); }
        { var d = Old(1, true, 20); string p = Path.Combine(Directory.CreateTempSubdirectory("back").FullName, "x.json"); File.WriteAllText(p, "{\"Glimmer\":1}"); SaveStore.Load(p); SaveStore.Save(p, d); var j = JsonNode.Parse(File.ReadAllText(p))!; Check("0.5.1 could still open it", j["Needs"]!.GetValue<int>() == 3 && j["Version"]!.GetValue<int>() == 4 && j["Journey"]!["Chapters"]!.AsArray().Count == 2 && j["Journey"]!["Floor"]!.GetValue<int>() == 23); }
        { var d = RuleTests.Fresh(148); RuleTests.Choose(d); while (Journey.Current(d)?.Number == 0) RuleTests.Do(d, Journey.Next(d)!); var n = Journey.Next(d)!; d = RuleTests.Again(d); Check("a story under way isn't credited again", !d.Journey.Returning && Journey.Next(d)!.Quest == n.Quest && d.LevelCap == 16); }
    }
}
