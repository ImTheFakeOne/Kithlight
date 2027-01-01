namespace Kithlight.Core;

/// <summary>Ways of travelling that the story opens one by one.</summary>
[Flags] public enum Travel { None = 0, Mount = 1, Teleport = 2, Fly = 4, All = 7 }
/// <summary>What a step of a quest asks for. Target says which: a place, a person, a species, an element, a zone.</summary>
public enum StepKind { Talk, Reach, Win, Befriend, BeatRival, Thicket, Bring, Rest, Watch, Elder }
/// <summary>Where: a territory, and in it a named place of FFXIV's own map, or "" for the aetheryte.</summary>
public readonly record struct Spot(uint Territory, string Place = "");
public sealed record QuestStep(StepKind Kind, Spot At, string Target, int Count, string Tracker);
public sealed record Quest(string Id, int Chapter, string Name, string Summary, QuestStep[] Steps, int Glimmer = 0, (string Item, int Count)[]? Gifts = null, bool Side = false, string After = "");
/// <summary>LevelCap holds until the chapter is finished. Opens is what finishing it adds.</summary>
public sealed record Chapter(int Number, string Name, int LevelCap, int Elder, Travel Opens);
/// <summary>How far a Keeper has come. Saved. Quests are kept by the part of their id before '@', so a chapter told differently in different lands counts once.</summary>
public sealed class JourneyState
{
    /// <summary>Quest id to the step it is at, for quests under way.</summary>
    public Dictionary<string, int> Under { get; set; } = new();
    /// <summary>How much of the current step's count is done, by quest id.</summary>
    public Dictionary<string, int> Counts { get; set; } = new();
    public HashSet<string> Finished { get; set; } = new();
    /// <summary>See SaveData.Copy.</summary>
    public JourneyState Copy() { var c = (JourneyState)MemberwiseClone(); c.Under = new(Under); c.Counts = new(Counts); c.Finished = new(Finished); c.Chapters = new(Chapters); c.Waited = new(Waited); c.Met = new(Met); c.Told = new(Told); c.Checkpoints = new(Checkpoints); c.Areas = new(Areas); c.Extra = Extra is null ? null : new(Extra); return c; }
    /// <summary>Chapters finished. Kept by themselves, so that quests added to one later never take it away again.</summary>
    public HashSet<int> Chapters { get; set; } = new();
    /// <summary>Seconds played at the current step without getting any further, by quest id. -1: it can be done, and needs no other way.</summary>
    public Dictionary<string, int> Waited { get; set; } = new();
    /// <summary>However few chapters are done, kith can grow this far: what a Keeper from before the story already had.</summary>
    public int Floor { get; set; }
    /// <summary>Chapters were skipped because of sigils, so some people of the story are still strangers.</summary>
    public bool Skipped { get; set; }
    /// <summary>People of the story this Keeper has talked to.</summary>
    public HashSet<string> Met { get; set; } = new();
    /// <summary>The land where no airship or ferry would take them, or 0. Until they get away from it, the story comes to them.</summary>
    public uint Ashore { get; set; }
    /// <summary>Side quests Tallow has already mentioned.</summary>
    public HashSet<string> Told { get; set; } = new();
    /// <summary>Where the story began for this Keeper, see Story.HomeOf. Empty until it has.</summary>
    public string Home { get; set; } = "";
    /// <summary>Has stood in the old lands. Until then nobody is kept from teleporting there.</summary>
    public bool Arrived { get; set; }
    /// <summary>Was a Keeper before there was a story, and hasn't been told about it yet.</summary>
    public bool Returning { get; set; }
    /// <summary>Aetherytes rested at, as "territory:name".</summary>
    public HashSet<string> Checkpoints { get; set; } = new();
    /// <summary>Areas walked into, as "territory:name".</summary>
    public HashSet<string> Areas { get; set; } = new();
    public string Tracked { get; set; } = "";
    [System.Text.Json.Serialization.JsonExtensionData] public Dictionary<string, System.Text.Json.JsonElement>? Extra { get; set; }
}

/// <summary>Something the player did, as the live game saw it. Territory 0 fits every place. Target is a person or an item, Species the kith it was about.</summary>
public readonly record struct Deed(StepKind Kind, uint Territory, string Target = "", int Species = 0, int Count = 1);
public enum NewsKind { Started, Progress, Step, Finished, ChapterDone, ChapterBegun }
/// <summary>What came of it. Step is the step that was just done, for Progress and Step. Gifts are what was really given.</summary>
public sealed record JourneyNews(NewsKind Kind, Quest? Quest, int Step, Chapter? Chapter, int Glimmer = 0, (string Item, int Count)[]? Gifts = null);
/// <summary>What the tracker shows: the step to do now, how much of it is done, and what it belongs to.</summary>
public sealed record NextStep(Chapter? Chapter, Quest Quest, int Step, QuestStep Do, int Done);

// --- For the journal: everything it needs, worked out, to look at and never to change ---
public enum TaleState { Ahead, Now, Done }
public sealed record JournalStep(string Text, string Where, int Done, int Count, TaleState State);
public sealed record JournalQuest(string Id, string Name, string Summary, bool Side, TaleState State, IReadOnlyList<JournalStep> Steps, int Glimmer, IReadOnlyList<(string Item, int Count)> Gifts);
/// <summary>LevelCap is how far kith can grow during it, NextCap once it is finished. More says how many main quests haven't been told of yet. Side quests nobody has offered aren't in here.</summary>
public sealed record JournalChapter(int Number, string Name, TaleState State, int LevelCap, int NextCap, Travel Opens, ElderInfo? Elder, IReadOnlyList<JournalQuest> Quests, int More);

/// <summary>Everything the rules read. The story itself, or something made up by a test.</summary>
public sealed class StoryBook(IReadOnlyList<Chapter> chapters, IReadOnlyList<Quest> quests, Func<uint, string> homeOf)
{
    public readonly Chapter[] Chapters = chapters.OrderBy(c => c.Number).ToArray(); public readonly IReadOnlyList<Quest> Quests = quests; public readonly Func<uint, string> HomeOf = homeOf;
}

/// <summary>How the journey works. Pure rules: the live game reports what happened, and shows what comes back.
/// Chapters come in order, and in each its main quests in the order they are written. They start by themselves. Side quests start when somebody offers them.</summary>
public static class Journey
{
    /// <summary>How far kith can grow once the written story is over: all the way. The far lands go to level 100 and have no chapters yet, and a limit that no quest can lift would be a wall, not a story.
    /// When they get chapters of their own, those bring their own limits and this only moves on.</summary>
    public const int OpenCap = BattleRules.MaxLevel;
    static StoryBook? book; public static StoryBook Book { get => book ??= new(Story.Chapters, Story.Quests, Story.HomeOf); set => book = value; }
    /// <summary>FFXIV's cities, where story people may stand as well.</summary>
    public static readonly IReadOnlyDictionary<uint, string> Cities = new Dictionary<uint, string> { [128] = "Limsa Lominsa Upper Decks", [129] = "Limsa Lominsa Lower Decks", [130] = "Ul'dah - Steps of Nald", [131] = "Ul'dah - Steps of Thal", [132] = "New Gridania", [133] = "Old Gridania", [418] = "Foundation", [419] = "The Pillars", [478] = "Idyllshire", [628] = "Kugane", [635] = "Rhalgr's Reach", [819] = "The Crystarium", [820] = "Eulmore", [962] = "Old Sharlayan", [963] = "Radz-at-Han", [1185] = "Tuliyollal", [1186] = "Solution Nine" };
    public static string ZoneName(uint t) => Cities.TryGetValue(t, out var c) ? c : Zones.All.FirstOrDefault(z => z.Territory == t)?.Name ?? "";
    /// <summary>The lands the written story is told in.</summary>
    public static bool OldLands(uint t) => t is >= 128 and <= 133 || Zones.All.Any(z => z.Territory == t && z.Expansion == Expansion.Realm);

    // --- Where a Keeper stands ---
    /// <summary>The chapter being told: the first that isn't finished. Null when the written story is over.</summary>
    public static Chapter? Current(SaveData d) { foreach (var c in Book.Chapters) if (!d.Journey.Chapters.Contains(c.Number)) return c; return null; }
    /// <summary>How far kith can grow right now. It goes by how many chapters are finished, so that a Keeper who once earned sigils out of order keeps the limit they had.</summary>
    public static int LevelCap(SaveData d) => Math.Max(d.Journey.Floor, CapAfter(Book.Chapters.Count(c => d.Journey.Chapters.Contains(c.Number))));
    /// <summary>The chapter whose end lets kith grow further, or null when nothing holds them back. Nearly always the one being told.</summary>
    public static Chapter? LiftedBy(SaveData d) { int cap = LevelCap(d), done = Book.Chapters.Count(c => d.Journey.Chapters.Contains(c.Number)); foreach (var c in Book.Chapters) if (!d.Journey.Chapters.Contains(c.Number) && CapAfter(++done) > cap) return c; return null; }
    static int CapAfter(int done) => done < Book.Chapters.Length ? Book.Chapters[done].LevelCap : OpenCap;
    public static Travel Opened(SaveData d) { if (Current(d) is null) return Travel.All; var t = Travel.None; foreach (var c in Book.Chapters) if (d.Journey.Chapters.Contains(c.Number)) t |= c.Opens; return t; }
    /// <summary>The chapter whose end opens a way of travelling, or null if none does.</summary>
    public static Chapter? OpenedBy(Travel t) => Book.Chapters.FirstOrDefault(c => (c.Opens & t) != 0);
    /// <summary>What to do now: the quest the player follows, or else the main one. Null when nothing is under way.</summary>
    public static NextStep? Next(SaveData d)
    {
        var j = d.Journey; if (j.Tracked != "" && j.Under.ContainsKey(j.Tracked) && Find(d, j.Tracked) is { } picked) return At(d, picked);
        return Current(d) is { } c && Mains(d, c.Number).FirstOrDefault(q => j.Under.ContainsKey(Id(q))) is { } main ? At(d, main) : Active(d).Select(q => At(d, q)).FirstOrDefault();
    }
    /// <summary>Where a quest under way has got to.</summary>
    public static NextStep At(SaveData d, Quest q) { int s = StepOf(d, q); return new(Book.Chapters.FirstOrDefault(c => c.Number == q.Chapter), q, s, q.Steps[s], Math.Clamp(d.Journey.Counts.GetValueOrDefault(Id(q)), 0, Math.Max(1, q.Steps[s].Count))); }
    public static int StepOf(SaveData d, Quest q) => Math.Clamp(d.Journey.Under.GetValueOrDefault(Id(q)), 0, q.Steps.Length - 1);
    /// <summary>Everything under way, the main quest first.</summary>
    public static IEnumerable<Quest> Active(SaveData d) => Book.Quests.Where(q => Exists(d, q) && d.Journey.Under.ContainsKey(Id(q))).OrderBy(q => q.Side);
    /// <summary>Side quests somebody would offer now. The first step of each is to talk to whoever that is.</summary>
    public static IEnumerable<Quest> Offered(SaveData d) { int now = Current(d)?.Number ?? int.MaxValue; return Book.Quests.Where(q => q.Side && Exists(d, q) && (q.Chapter <= now || d.Journey.Chapters.Contains(q.Chapter)) && !d.Journey.Under.ContainsKey(Id(q)) && !Done(d, q.Id) && (q.After == "" || Done(d, q.After))); }

    public static string Id(Quest q) => Id(q.Id);
    public static string Id(string id) { int at = id.IndexOf('@'); return at < 0 ? id : id[..at]; }
    public static bool Done(SaveData d, string id) => d.Journey.Finished.Contains(Id(id));
    /// <summary>Whether this quest is part of this Keeper's story. Some are told differently depending on where it began.</summary>
    static bool Exists(SaveData d, Quest q) { int at = q.Id.IndexOf('@'); if (q.Steps.Length == 0) return false; if (at < 0) return true; string home = d.Journey.Home == "" ? Book.HomeOf(0) : d.Journey.Home; return q.Id.AsSpan(at + 1).SequenceEqual(home); }
    static Quest? Find(SaveData d, string id) => Book.Quests.FirstOrDefault(q => Id(q) == Id(id) && Exists(d, q));
    static IEnumerable<Quest> Mains(SaveData d, int chapter) => Book.Quests.Where(q => q.Chapter == chapter && !q.Side && Exists(d, q));

    // --- Getting on with it ---
    /// <summary>Sets where the story begins for this Keeper, the first time only.</summary>
    public static void Settle(SaveData d, uint territory) { if (d.Journey.Home == "") d.Journey.Home = Book.HomeOf(territory); if (OldLands(territory)) d.Journey.Arrived = true; }
    /// <summary>Starts whatever should be under way and passes steps that are already true, such as an Elder beaten early. Safe to call at any time, and does nothing when there is nothing to do.</summary>
    public static List<JourneyNews> Sync(SaveData d) { var news = new List<JourneyNews>(); Sync(d, news); return news; }
    static void Sync(SaveData d, List<JourneyNews> news)
    {
        foreach (var q in Active(d).ToList()) Pass(d, q, news); var j = d.Journey;
        while (Current(d) is { } c)
        {
            var left = Mains(d, c.Number).Where(q => !Done(d, q.Id)).ToList(); bool none = left.Count == 0 && !Mains(d, c.Number).Any();
            if (left.Count == 0) { if (none && c.Elder >= 0 && !d.HasSigil(c.Elder)) return; j.Chapters.Add(c.Number); news.Add(new(NewsKind.ChapterDone, null, 0, c)); if (Current(d) is { } next) news.Add(new(NewsKind.ChapterBegun, null, 0, next)); continue; }
            // A quest waiting for one that doesn't exist, or that waits for it in turn, is told anyway.
            var q = left.FirstOrDefault(x => x.After == "" || Done(d, x.After)) ?? left[0]; if (j.Under.ContainsKey(Id(q))) return;
            j.Under[Id(q)] = 0; Fresh(d, q); news.Add(new(NewsKind.Started, q, 0, c)); Pass(d, q, news); if (j.Under.ContainsKey(Id(q))) return;
        }
    }
    static void Fresh(SaveData d, Quest q) { d.Journey.Counts.Remove(Id(q)); d.Journey.Waited.Remove(Id(q)); }
    static void Pass(SaveData d, Quest q, List<JourneyNews> news) { while (d.Journey.Under.ContainsKey(Id(q)) && True(d, q, q.Steps[StepOf(d, q)])) Advance(d, q, news); }
    static bool True(SaveData d, Quest q, QuestStep s) => s.Kind == StepKind.Elder ? ElderOf(q, s) is not { } e || d.HasSigil(e.Index) : s is { Kind: StepKind.Befriend, Target: "starter" } && d.Started;
    /// <summary>The Elder a step leads to.</summary>
    public static ElderInfo? ElderOf(Quest q, QuestStep s) { int i = int.TryParse(s.Target, out int n) ? n : Book.Chapters.FirstOrDefault(c => c.Number == q.Chapter)?.Elder ?? -1; return Zones.Elders.FirstOrDefault(e => e.Index == i); }
    static void Advance(SaveData d, Quest q, List<JourneyNews> news)
    {
        var j = d.Journey; int s = StepOf(d, q); Fresh(d, q); news.Add(new(NewsKind.Step, q, s, null)); if (s + 1 < q.Steps.Length) { j.Under[Id(q)] = s + 1; return; }
        j.Under.Remove(Id(q)); if (j.Tracked == Id(q)) j.Tracked = ""; if (!j.Finished.Add(Id(q))) return; int glimmer = q.Glimmer; var given = new List<(string, int)>();
        foreach (var (item, n) in q.Gifts ?? []) { int had = d.Items.GetValueOrDefault(item); if (item == "glimmer") glimmer += n; else if (Shop.Give(d, item, n)) given.Add((item, d.Items[item] - had)); else glimmer += 30; /* full up: sold on, as when you find one */ }
        if (glimmer > 0) Shop.Give(d, "glimmer", glimmer); news.Add(new(NewsKind.Finished, q, s, null, glimmer, given.ToArray()));
    }
    /// <summary>Says that something happened, and moves on every quest it counts for, or only the one it was about.</summary>
    public static List<JourneyNews> Report(SaveData d, Deed deed, Quest? only = null)
    {
        var news = new List<JourneyNews>(); Sync(d, news); foreach (var q in Active(d).ToList())
        {
            if (only is not null && q != only || !d.Journey.Under.ContainsKey(Id(q))) continue;
            int i = StepOf(d, q); var s = q.Steps[i]; if (!Fits(s, deed) || s.Kind == StepKind.Elder) continue; if (s.Kind == StepKind.Bring && !Hand(d, s)) continue;
            int need = s.Kind == StepKind.Bring ? 1 : Math.Max(1, s.Count), have = d.Journey.Counts.GetValueOrDefault(Id(q)) + Math.Max(1, deed.Count); d.Journey.Waited.Remove(Id(q));
            if (have < need) { d.Journey.Counts[Id(q)] = have; news.Add(new(NewsKind.Progress, q, i, null)); } else Advance(d, q, news);
        }
        Sync(d, news); return news;
    }
    /// <summary>Starts a side quest, if it is there to be started.</summary>
    public static List<JourneyNews> Start(SaveData d, Quest q) { var news = new List<JourneyNews>(); if (!Offered(d).Contains(q)) return news; d.Journey.Under[Id(q)] = 0; Fresh(d, q); news.Add(new(NewsKind.Started, q, 0, null)); Pass(d, q, news); return news; }
    /// <summary>The other way: somebody sees to a step the player couldn't. Never an Elder.</summary>
    public static List<JourneyNews> SeeTo(SaveData d, Quest q) { var news = new List<JourneyNews>(); if (d.Journey.Under.ContainsKey(Id(q)) && q.Steps[StepOf(d, q)] is { Kind: not StepKind.Elder, Target: not "starter" }) { Advance(d, q, news); Sync(d, news); } return news; }

    // --- What fits what ---
    static bool Fits(QuestStep s, Deed x)
    {
        if (s.Kind != x.Kind) return false; bool here = s.At.Territory == 0 || x.Territory == 0 || s.At.Territory == x.Territory;
        return s.Kind switch
        {
            // Whoever a step names may have come to meet the player, so it matters who it was and not where.
            StepKind.Talk => s.Target == x.Target, StepKind.Bring => Person(s) == x.Target, StepKind.BeatRival => Person(s) != "" ? Person(s) == x.Target : here,
            StepKind.Befriend when s.Target == "starter" => false, StepKind.Win or StepKind.Befriend or StepKind.Watch => here && Suits(s.Target, x.Species), StepKind.Reach => here && Plain(s.At.Place) == Plain(x.Target),
            StepKind.Rest => here && (s.At.Place == "" || x.Target == "" || Plain(s.At.Place) == Plain(x.Target)), _ => here,
        };
    }
    /// <summary>Who a step is about, or "": the one to talk to, bring something to or beat.</summary>
    public static string Person(QuestStep s) => s.Kind switch { StepKind.Talk => s.Target, StepKind.Bring => s.Target[(s.Target.IndexOf('/') + 1)..], StepKind.BeatRival when !Enum.TryParse<Element>(s.Target, true, out _) => s.Target, _ => "" };
    /// <summary>What has to be brought: an item key, an element or a species.</summary>
    public static string Wanted(QuestStep s) => s.Target.IndexOf('/') is > 0 and var i ? s.Target[..i] : "";
    public static bool IsItem(string key) => Lanterns.Is(key) || Shop.Items.Any(i => i.Key == key);
    /// <summary>Whether a kith is what a step asks for: anyone, one of an element, or one of a family, however far it has grown.</summary>
    public static bool Suits(string target, int species)
    {
        if (target == "") return true; if (!GameData.SpeciesExists(species)) return false; var s = GameData.GetSpecies(species); if (Enum.TryParse<Element>(target, true, out var e) && !char.IsDigit(target[0])) return s.Primary == e || s.Secondary == e;
        if (SpeciesOf(target) is not { } want) return false; return Family(want.No).Contains(species);
    }
    public static Species? SpeciesOf(string target) => int.TryParse(target, out int n) ? GameData.SpeciesExists(n) ? GameData.GetSpecies(n) : null : GameData.AllSpecies.FirstOrDefault(s => s.Name.Equals(target, StringComparison.OrdinalIgnoreCase));
    static HashSet<int> Family(int no) { var f = new HashSet<int> { no }; for (bool more = true; more;) { more = false; foreach (var s in GameData.AllSpecies) if (s.EvolvesTo != 0 && (f.Contains(s.No) != f.Contains(s.EvolvesTo))) { f.Add(s.No); f.Add(s.EvolvesTo); more = true; } } return f; }
    /// <summary>Whether the player has what a Bring step asks for.</summary>
    public static bool Has(SaveData d, QuestStep s) { string w = Wanted(s); return w == "" || (IsItem(w) ? d.Items.GetValueOrDefault(w) >= Math.Max(1, s.Count) : d.Team.Count(k => Suits(w, k.Species)) >= Math.Max(1, s.Count)); }
    static bool Hand(SaveData d, QuestStep s) { if (!Has(d, s)) return false; if (Wanted(s) is var w && IsItem(w)) d.Items[w] -= Math.Max(1, s.Count); return true; /* kith are only ever shown */ }
    /// <summary>Place names on FFXIV's map may run over two lines, the second in brackets. The first is the name.</summary>
    public static string Plain(string place) { int cut = place.AsSpan().IndexOfAny('\r', '\n', '('); return (cut > 0 ? place[..cut] : place).Trim().ToLowerInvariant(); }

    // --- Patience: nothing may block the story for good ---
    /// <summary>How many seconds of play a step may take, without any progress, before there is another way. People and places are the ones that could be out of reach.</summary>
    public static int Patience(StepKind k) => k switch { StepKind.Talk or StepKind.Bring or StepKind.Reach => 15 * 60, StepKind.Elder => 40 * 60, _ => 25 * 60 };
    public static bool OutOfPatience(SaveData d, Quest q) => d.Journey.Waited.GetValueOrDefault(Id(q)) >= Patience(q.Steps[StepOf(d, q)].Kind);
    public static void Wait(SaveData d, Quest q, int seconds) { int w = d.Journey.Waited.GetValueOrDefault(Id(q)); if (w >= 0) d.Journey.Waited[Id(q)] = Math.Min(w + seconds, 100_000); }
    /// <summary>The player has been where the step is, so it can be done and needs no other way.</summary>
    public static void Within(SaveData d, Quest q) => d.Journey.Waited[Id(q)] = -1;

    // --- Saves ---
    /// <summary>For a Keeper from before the story. Nothing they have changes, and their kith can grow as far as before. Every sigil counts as its chapter done, and then the prologue is behind them too.
    /// Without any sigil they are told the story from the beginning, only that they needn't choose a first companion: they have one.</summary>
    public static void Credit(SaveData d)
    {
        if (!d.Started && d.Sigils == 0) return; var j = d.Journey; bool any = d.SigilCount > 0; if (any) foreach (var c in Book.Chapters) if (c.Elder < 0 ? c.Number <= 0 : d.HasSigil(c.Elder)) j.Chapters.Add(c.Number);
        j.Returning = true; j.Skipped = any; j.Floor = Math.Max(j.Floor, CapAfter(d.SigilCount + 1));
    }
    /// <summary>Mends a state that was damaged, or written by another version with other quests. What it doesn't know it leaves alone.</summary>
    public static void Repair(SaveData d)
    {
        var j = d.Journey ??= new(); j.Under ??= new(); j.Counts ??= new(); j.Finished ??= new(); j.Chapters ??= new(); j.Waited ??= new(); j.Told ??= new(); j.Met ??= new(); j.Floor = Math.Clamp(j.Floor, 0, OpenCap); j.Checkpoints ??= new(); j.Areas ??= new(); j.Tracked ??= ""; j.Home ??= "";
        foreach (var k in j.Under.Keys.Where(j.Finished.Contains).ToList()) j.Under.Remove(k); foreach (var q in Book.Quests.Where(q => !q.Side && j.Chapters.Contains(q.Chapter))) j.Under.Remove(Id(q));
        foreach (var k in j.Under.Keys.ToList()) j.Under[k] = Math.Max(0, j.Under[k]); foreach (var k in j.Counts.Keys.ToList()) j.Counts[k] = Math.Max(0, j.Counts[k]);
    }

    // --- The journal ---
    public static string Where(Spot s) => s.Territory == 0 ? "" : s.Place == "" ? ZoneName(s.Territory) : $"{s.Place.Split('\n')[0].Trim()}, {ZoneName(s.Territory)}";
    /// <summary>The whole journey as the journal shows it. What lies ahead is only named, not told.</summary>
    public static List<JournalChapter> Journal(SaveData d)
    {
        var all = new List<JournalChapter>(); var now = Current(d); var j = d.Journey; int done = 0; foreach (var c in Book.Chapters)
        {
            var state = j.Chapters.Contains(c.Number) ? TaleState.Done : c == now ? TaleState.Now : TaleState.Ahead; var quests = new List<JournalQuest>(); int more = 0;
            foreach (var q in Book.Quests.Where(q => q.Chapter == c.Number && Exists(d, q)).OrderBy(q => q.Side))
            {
                bool over = Done(d, q.Id), on = j.Under.ContainsKey(Id(q)); if (!over && !on) { if (!q.Side && state != TaleState.Done) more++; continue; } int at = on ? StepOf(d, q) : q.Steps.Length;
                quests.Add(new(Id(q), q.Name, q.Summary, q.Side, over ? TaleState.Done : TaleState.Now, q.Steps.Take(at + 1).Select((s, i) => new JournalStep(s.Tracker, Where(s.At), i < at ? Need(s) : At(d, q).Done, Need(s), i < at ? TaleState.Done : TaleState.Now)).ToList(), q.Glimmer, q.Gifts ?? []));
            }
            int cap = state == TaleState.Now ? LevelCap(d) : Math.Max(j.Floor, c.LevelCap); all.Add(new(c.Number, c.Name, state, cap, Math.Max(j.Floor, state == TaleState.Now ? CapAfter(Book.Chapters.Count(x => j.Chapters.Contains(x.Number)) + 1) : CapAfter(done + 1)), c.Opens, Zones.Elders.FirstOrDefault(e => e.Index == c.Elder), quests, more)); done++;
        }
        return all;
    }
    static int Need(QuestStep s) => s.Kind == StepKind.Bring ? 1 : Math.Max(1, s.Count);
}
