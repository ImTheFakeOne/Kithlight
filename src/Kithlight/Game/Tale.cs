using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;
using StorySpot = Kithlight.Core.Spot;

/// <summary>Somebody of the story who is near you. Next: the quest you follow leads to them. Offers: they have a side quest for you.</summary>
public sealed class Folk
{
    public required StoryPerson P; public required Actor A; public bool Next, Offers; internal Quest? For; internal bool Helps; internal StorySpot At; internal Vector3 Home; internal float Yaw;
}
/// <summary>Where the current step is, for a marker in the world and on the compass. Exact is false while only the spot on the map is known, and not its height.</summary>
public readonly record struct TaleMark(Vector3 Pos, string Name, bool Exact, bool Person);

/// <summary>The story in the live game: who stands where, what they say, and what your doings mean for it. The rules are in Journey, the words in Story.
/// To look at: Journal, Next, Mark, People, Capped, Opened. Everything here is safe to read at any time.</summary>
public sealed class Tale(KithGame g)
{
    // --- To look at ---
    /// <summary>The whole journey for the journal: chapters, their quests and steps, limits, and what each opens. Made anew only when something has changed.</summary>
    public IReadOnlyList<JournalChapter> Journal { get { if (journal is null || journalOf != Save) { journal = Journey.Journal(Save); journalOf = Save; } return journal; } }
    /// <summary>The step to do now, for a tracker. Null when nothing is under way.</summary>
    public NextStep? Next => Save.Started ? Journey.Next(Save) : null;
    public int LevelCap => Save.LevelCap; public Travel Opened => Journey.Opened(Save);
    /// <summary>Everyone of the story who stands near you.</summary>
    public IReadOnlyList<Folk> People => folk; public IEnumerable<Actor> Bodies => folk.Select(f => f.A);
    /// <summary>Where to go, if the current step has a place in this zone.</summary>
    public TaleMark? Mark { get; private set; }
    /// <summary>The current step has taken so long that there is another way: whoever it is about, or Tallow, waits by any aetheryte.</summary>
    public bool OtherWay => Next is { } n && n.Do.Kind != StepKind.Elder && Journey.OutOfPatience(Save, n.Quest);
    /// <summary>Follows a quest in the tracker, or the main one again if it is followed already.</summary>
    public void Follow(string questId) { Save.Journey.Tracked = Save.Journey.Tracked == questId ? "" : questId; Changed(); }

    SaveData Save => g.Save; IGameHost Host => g.Host; List<JournalChapter>? journal; SaveData? journalOf; readonly List<Folk> folk = new(); readonly Queue<Action> scenes = new(); Action? speaking; int turns; double nextLook, nextPlace, nextSpeech, nextRefusal, nextHeld, nextWait, inZone; uint zone; Travel refused; readonly HashSet<string> walked = new(), watched = new(); string watching = ""; float watch; readonly Dictionary<string, (int Try, Vector3 From, double Since)> tries = new(); readonly Dictionary<string, Vector3> stood = new(); (string Quest, Sight S)? battle;
    void Changed() { journal = null; g.Touch(); }
    /// <summary>The save was changed from outside: the journal is made anew.</summary>
    public void Touch() => journal = null;
    /// <summary>Forgets everybody nearby. They are found again when they are wanted.</summary>
    public void Clear() { folk.Clear(); tries.Clear(); stood.Clear(); Mark = null; zone = 0; watching = ""; }
    /// <summary>A Keeper has just been let in or has left: nothing said to the last one matters any more.</summary>
    public void Reset() { Clear(); scenes.Clear(); speaking = null; walked.Clear(); watched.Clear(); battle = null; journal = null; nextLook = nextSpeech = nextHeld = 0; nextWait = g.Clock + 10; Host.Allowed = Travel.All; Host.Refused(); }

    // --- Travelling ---
    /// <summary>Tells FFXIV's side which ways of travelling are open, and says kindly why one isn't. Called on every frame, also while Kithlight steps aside.</summary>
    public void Roads()
    {
        bool free = !Save.Started || Host.Suspended; if (!free && !Save.Journey.Arrived && Journey.OldLands(Host.Territory)) { Journey.Settle(Save, Host.Territory); Changed(); }
        // Whoever starts in the far lands may still teleport, until they have come to where the story is.
        Host.Allowed = free ? Travel.All : Save.Journey.Arrived ? Opened : Opened | Travel.Teleport; refused |= Host.Refused(); if (refused == Travel.None || free) { refused = Travel.None; return; } var what = refused; refused = Travel.None; if (g.Clock < nextRefusal) return; nextRefusal = g.Clock + 20;
        var way = (what & Travel.Fly) != 0 ? Travel.Fly : (what & Travel.Mount) != 0 ? Travel.Mount : Travel.Teleport; var c = Journey.OpenedBy(way); string name = way switch { Travel.Fly => "The sky", Travel.Mount => "Riding", _ => "Teleporting" };
        string said = Fill(Story.Lines("closed", (int)way)).FirstOrDefault() ?? "On foot for now, Keeper."; g.Toast(c is null ? $"{said} {name} isn't open to you yet." : $"{said} {name} opens at the end of chapter {c.Number}, \"{c.Name}\".", Ui.Gold);
    }

    // --- Things that happen ---
    void Tell(StepKind kind, string target = "", int species = 0) { if (Save.Started) Show(Journey.Report(Save, new Deed(kind, Host.Territory, target, species))); }
    /// <summary>You stepped into a thicket. Each only counts once for a step.</summary>
    public void Walked(string thicketId) { if (Active(StepKind.Thicket) && walked.Add(thicketId)) Tell(StepKind.Thicket); }
    public void Rested() => Tell(StepKind.Rest);
    /// <summary>A battle with wild kith is over, whoever won it. Everyone beaten or befriended counts.</summary>
    public void Fought(Battle b, IReadOnlyCollection<Kith> caught) { if (b.Kind != BattleKind.Wild) return; foreach (var f in b.Foes) { bool came = caught.Contains(f); if (came || f.Hp <= 0) Tell(StepKind.Win, "", f.Species); if (came) Tell(StepKind.Befriend, "", f.Species); } }
    public void RivalBeaten(Sight r)
    {
        if (battle is not { } b || b.S != r) { Tell(StepKind.BeatRival); return; } battle = null; if (Journey.Active(Save).FirstOrDefault(x => Journey.Id(x) == b.Quest) is not { } q) return; string who = Journey.Person(Journey.At(Save, q).Do);
        if (g.Talk is { } t && folk.FirstOrDefault(f => f.P.Id == who) is { } f) { t.Who = f.A; t.Done = null; if (Last(q) && Fill(Words(q, q.Steps.Length)) is { Length: > 0 } thanks) Play(thanks, f.P.Name, f.A, null); } Show(Journey.Report(Save, new Deed(StepKind.BeatRival, Host.Territory, who), q), q);
    }
    /// <summary>The sigil is already in the save.</summary>
    public void ElderBeaten() => Show(Journey.Sync(Save));
    /// <summary>What the story adds to an Elder's greeting.</summary>
    public string[] Greeting(ElderInfo e) => Journey.Active(Save).Select(q => Journey.At(Save, q)).FirstOrDefault(n => n.Do.Kind == StepKind.Elder && Journey.ElderOf(n.Quest, n.Do) == e) is { } n ? Fill(Words(n.Quest, n.Step)).Select(p => Speaker(p).Text).ToArray() : [];
    /// <summary>An Elder who came to meet you, because the road to its own land seems to be closed. Null as long as you could go there.</summary>
    public ElderInfo? Visitor => Host.FieldZone && Save.Started && Journey.Active(Save).Select(q => Journey.At(Save, q)).FirstOrDefault(n => n.Do.Kind == StepKind.Elder && Journey.OutOfPatience(Save, n.Quest)) is { } n && Journey.ElderOf(n.Quest, n.Do) is { } e && !Save.HasSigil(e.Index) ? e : null;
    /// <summary>Kith at the limit learned nothing from a battle. Says so now and then, with what the story asks next.</summary>
    public void Held()
    {
        if (g.Clock < nextHeld) return; nextHeld = g.Clock + 360; string next = Next is { } n ? $" Next: {Line(n)}." : ""; string said = Fill(Story.Lines("capped", 0)).FirstOrDefault() is { } l ? l + " " : ""; g.Toast($"{said}Your kith can't grow past level {Save.LevelCap} until the story moves on.{next}", Ui.Gold);
    }

    // --- The opening. KithGame plays it, these are the words. ---
    /// <summary>What Tallow says before the three show themselves, or nothing if the story has no words for it.</summary>
    public string[] Hello() { Journey.Settle(Save, Host.Territory); Journey.Sync(Save); return First() is { } q ? Fill([.. Words(q, -1), .. Words(q, 0)]) : []; }
    /// <summary>A companion was chosen. What Tallow says to that, or nothing.</summary>
    public string[] Chosen()
    {
        var q = First(); if (q is null) { Show(Journey.Sync(Save)); return []; } var said = Words(q, 1).ToList(); var news = Journey.Report(Save, new Deed(StepKind.Talk, Host.Territory, "tallow"), q); if (Journey.Done(Save, q.Id)) said.AddRange(Words(q, q.Steps.Length)); Show(news, q); return Fill([.. said]);
    }
    Quest? First() => Journey.Active(Save).FirstOrDefault(q => q is { Chapter: 0, Side: false } && q.Steps.Any(s => s.Target == "starter"));

    // --- Every frame ---
    public void Tick(float dt)
    {
        if (!Save.Started) return; if (zone != Host.Territory) { zone = Host.Territory; inZone = 0; folk.Clear(); tries.Clear(); stood.Clear(); watching = ""; nextLook = 0; } inZone += dt;
        if (g.Clock > nextLook)
        {
            nextLook = g.Clock + .5; Journey.Settle(Save, Host.Territory); if (Save.Journey.Returning && scenes.Count == 0 && g.Free) Return(); Show(Journey.Sync(Save)); Hint(); if (g.Battle is null) { Reach(); Watch(.5f); } Gather(); Point();
            if (g.Clock > nextWait) { nextWait = g.Clock + 10; foreach (var q in Journey.Active(Save).ToList()) { var n = Journey.At(Save, q); if (n.Do.Kind == StepKind.Elder && Journey.ElderOf(q, n.Do)?.Territory == Host.Territory) Journey.Within(Save, q); else Journey.Wait(Save, q, 10); } }
        }
        foreach (var f in folk)
        {
            var a = f.A; a.Hidden = false; if (battle is { } s && g.Battle is { KeeperPlace: { } stand } b && b.Rival == s.S && f.For is not null && Journey.Id(f.For) == s.Quest) { if (Flat(a.Pos, stand) > .3f) { g.Stage.Move(a, stand, 3.6f, dt); continue; } a.Face(b.Centre, dt, 4); }
            else if (g.Battle is null && Flat(a.Pos, f.Home) > .6f) { g.Stage.Move(a, f.Home, 2.4f, dt); continue; } else if (Flat(a.Pos, Host.PlayerPos) < 9 || g.Talk?.Who == a) a.Face(Host.PlayerPos, dt, 4); else a.Turn(f.Yaw, dt, 2); g.Stage.Settle(a, dt);
        }
        if ((scenes.Count > 0 || speaking is not null) && g.Free && g.Trade is null && g.Invitation is null && g.Intro > 5 && g.Clock > nextSpeech) (speaking ??= scenes.Dequeue())(); if (!g.Free) nextSpeech = g.Clock + 1.2;
    }
    void Return()
    {
        Save.Journey.Returning = false; var c = Journey.Current(Save); if (c is not null) g.Announce(c.Name, Name(c)); var w = Fill(Story.Lines("returning", 0)); if (w.Length == 0) w = ["There you are, Keeper. While you were out walking, the land has begun to tell its story, and you're in it. Nothing of yours has changed. Your kith and your sigils count.", "From now on your kith grow as the story does. Follow the note in the corner, and I'll whisper when it matters."];
        Say(w); Changed();
    }
    /// <summary>Tallow mentions a side quest, once, when you are in the land it begins in. Those of chapters long past are left for you to find.</summary>
    void Hint() { int now = Journey.Current(Save)?.Number ?? 99; if (Journey.Offered(Save).FirstOrDefault(q => q.Chapter == now && q.Steps[0].At.Territory == Host.Territory && !Save.Journey.Told.Contains(Journey.Id(q))) is { } q) { Save.Journey.Told.Add(Journey.Id(q)); Whisper(Words(q, -1)); Changed(); } }
    static string Name(Chapter c) => c.Number <= 0 ? "Prologue" : $"Chapter {c.Number}";
    bool Active(StepKind k) => Save.Started && Journey.Active(Save).Any(q => Journey.At(Save, q).Do.Kind == k);
    static float Flat(Vector3 a, Vector3 b) { a -= b; return MathF.Sqrt(a.X * a.X + a.Z * a.Z); }

    // --- What changed, for the player ---
    /// <summary>Shows what came of something. For the quest `said`, somebody has already spoken.</summary>
    void Show(List<JourneyNews> news, Quest? said = null)
    {
        if (news.Count == 0) return; Changed(); foreach (var n in news) switch (n.Kind)
        {
            case NewsKind.Started when Save.Started: g.Toast($"New {(n.Quest!.Side ? "side " : "")}quest: {n.Quest.Name}", Ui.Gold); if (n.Quest != said && !n.Quest.Side) Whisper(Words(n.Quest, -1)); break;
            case NewsKind.Progress: { var s = n.Quest!.Steps[n.Step]; g.Toast($"{s.Tracker}, {Journey.At(Save, n.Quest).Done} of {s.Count}"); break; }
            case NewsKind.Step: walked.Clear(); watched.Clear(); if (!Save.Started) break; Host.Play(Sfx.Pickup); if (n.Quest != said && n.Quest!.Steps[n.Step] is var d && d.Kind != StepKind.Elder && Journey.Person(d) == "") Whisper(Words(n.Quest, n.Step)); break;
            case NewsKind.Finished: Host.Play(Sfx.LevelUp); g.Toast($"{n.Quest!.Name}: finished.{Reward(n)}", Ui.Gold); if (n.Quest != said) Whisper(Words(n.Quest, n.Quest.Steps.Length)); break;
            case NewsKind.ChapterDone: { var c = n.Chapter!; Host.Play(Sfx.Evolve); g.Announce($"{Name(c)} finished", $"Your kith can now reach level {Save.LevelCap}"); foreach (var (way, what) in new[] { (Travel.Mount, "You may ride again"), (Travel.Teleport, "You may teleport again"), (Travel.Fly, "The sky is open to you") }) if ((c.Opens & way) != 0) { g.Announce(what, $"The end of \"{c.Name}\""); Whisper(Story.Lines("opens", (int)way)); } break; }
            case NewsKind.ChapterBegun: g.Announce(n.Chapter!.Name, Name(n.Chapter)); break;
        }
    }
    static string Reward(JourneyNews n)
    {
        var l = new List<string>(); if (n.Glimmer > 0) l.Add($"{n.Glimmer} glimmer"); foreach (var (item, count) in n.Gifts ?? []) { string name = Lanterns.Is(item) ? Lanterns.Get(item).Name : (Shop.Items.FirstOrDefault(i => i.Key == item)?.Name ?? item).ToLowerInvariant(); l.Add(count == 1 ? $"a {name}" : $"{count} {name}s"); }
        return l.Count == 0 ? "" : $" You get {(l.Count == 1 ? l[0] : string.Join(", ", l.SkipLast(1)) + " and " + l[^1])}.";
    }
    /// <summary>What the tracker says about a step.</summary>
    static string Line(NextStep n) => n.Do.Count > 1 && n.Do.Kind != StepKind.Bring ? $"{n.Do.Tracker}, {n.Done} of {n.Do.Count}" : n.Do.Tracker;
    /// <summary>What to do next, for the corner of the screen. Null when the story has nothing to say.</summary>
    public (string Title, string Detail)? Goal()
    {
        if (Next is not { } n) return null; string who = Journey.Person(n.Do), at = who == "" && n.Do.Kind is not (StepKind.Reach or StepKind.Rest) && n.Do.At.Territory == Host.Territory ? "" : Where(n.Do.At); var elder = n.Do.Kind == StepKind.Elder ? Journey.ElderOf(n.Quest, n.Do) : null; if (elder is not null) at = $"{elder.ZoneName}, level {elder.Level}, by the aetheryte";
        if (OtherWay) at = who == "" ? "Or ask Tallow, by any aetheryte" : $"{Story.People.FirstOrDefault(p => p.Id == who)?.Name ?? "They"} will meet you by any aetheryte"; else if (Visitor is { } v && elder == v) at = $"{v.Name} has come to meet you, by any aetheryte in the fields";
        return (Line(n), at == "" ? n.Quest.Name : at);
    }
    string Where(StorySpot s) => s.Territory == 0 ? "" : s.Territory == Host.Territory ? s.Place == "" ? "By the aetheryte" : Find(s.Place) is { } p ? p.Name.Split('\n')[0].Trim() : s.Place : Journey.Where(s);

    // --- Words ---
    static string[] Words(Quest q, int step) => Story.Lines(q.Id, step) ?? [];
    static bool Last(Quest q, int step) => step == q.Steps.Length - 1; bool Last(Quest q) => Last(q, Journey.StepOf(Save, q));
    string[] Fill(string[] pages) { string kith = Save.Team.Count > 0 ? KithFactory.DisplayName(Save.Team[0]) : "your kith"; return pages.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Replace("{name}", Host.Name.Split(' ')[0]).Replace("{kith}", kith)).ToArray(); }
    void Whisper(string[] pages) { var w = Fill(pages); if (w.Length > 0) Say(w); }
    /// <summary>Tallow whispers as soon as there is a quiet moment. Cut short, by a zone line or a duel, it is said again.</summary>
    void Say(string[] pages) => scenes.Enqueue(() => Play(pages, "Tallow", null, () => speaking = null));
    static readonly string[] names = [.. Story.People.Select(p => p.Name), .. Zones.Elders.Select(e => e.Name)];
    /// <summary>Who a page says it is from, and the page without that. "" when it doesn't say.</summary>
    public static (string Name, string Text) Speaker(string page) { foreach (var n in names) if (page.Length > n.Length + 2 && page.StartsWith(n, StringComparison.Ordinal) && page[n.Length] == ':') return (n, page[(n.Length + 2)..]); return ("", page); }
    /// <summary>Lets pages be said one after another. "Name: " in front of one hands over to somebody else.</summary>
    void Play(string[] pages, string speaker, Actor? who, Action? done, int from = 0)
    {
        if (from >= pages.Length) { done?.Invoke(); return; } (string Name, Actor? Who, string Text) Page(int i) { var (name, text) = Speaker(pages[i]); if (name == "" || name == speaker) return (speaker, who, text); Actor Face(int model) => new() { Model = model, Pos = Host.PlayerPos }; return (name, Story.People.FirstOrDefault(p => p.Name == name) is { } p ? folk.FirstOrDefault(f => f.P.Id == p.Id)?.A ?? Face(p.Model) : g.Elder is { } e && e.E.Name == name ? e.A : Face(Zones.Elders.First(x => x.Name == name).Species), text); }
        var a = Page(from); var said = new List<string> { a.Text }; int to = from + 1; while (to < pages.Length && Page(to) is var b && b.Name == a.Name) { said.Add(b.Text); to++; } g.Say(a.Name, a.Who, to < pages.Length || done is not null ? () => Play(pages, speaker, who, done, to) : null, [.. said]); if (who is not null) g.Talk!.Leash = true;
    }

    // --- Talking to people ---
    /// <summary>Offers everyone near enough to talk to. Offer takes: distance, reach, what, who, action, how much they come first.</summary>
    public void Prompts(Action<float, float, string, string, Action, float> offer) { foreach (var f in folk) if (!f.A.Hidden) offer(Flat(f.A.Pos, Host.PlayerPos), 4, f.For is { } q && !f.Helps && Journey.At(Save, q).Do.Kind == StepKind.BeatRival ? "Battle" : f.Helps ? "Ask for another way" : "Talk", f.P.Name, () => TalkTo(f), 3); }
    void TalkTo(Folk f)
    {
        Look(f); string me = f.P.Name; var small = Story.Idle(f.P.Id, Journey.Current(Save)?.Number ?? 99) ?? []; string[] idle = small.Length > 0 ? [small[(int)(g.Clock / 7) % small.Length]] : ["Walk softly, Keeper."]; if (f.For is not { } q) { Play(Fill(idle), me, f.A, null); return; }
        if (f.Offers) { var hello = Fill([.. Save.Journey.Told.Add(Journey.Id(q)) ? Words(q, -1).Select(l => "Tallow: " + l) : [], .. Words(q, 0), .. Last(q, 0) ? Words(q, 1) : []]); Play(hello.Length > 0 ? hello : Fill([q.Summary]), me, f.A, () => { var news = Journey.Start(Save, q); news.AddRange(Journey.Report(Save, new Deed(StepKind.Talk, Host.Territory, f.P.Id), q)); Show(news, q); }); return; }
        if (f.Helps) { var w = Fill(Story.Lines("otherway", 0) ?? []); Play(w.Length > 0 ? w : ["That one is being difficult, isn't it? Leave it with me. I know a way round, and nobody will mind."], me, f.A, () => Show(Journey.SeeTo(Save, q))); return; }
        var n = Journey.At(Save, q); var pages = Fill(Words(q, n.Step)); var thanks = Last(q, n.Step) ? Fill(Words(q, q.Steps.Length)) : [];
        if (n.Do.Kind == StepKind.BeatRival) { Fight(f, q, pages.Length > 0 ? pages : Fill(idle)); return; } if (n.Do.Kind == StepKind.Bring && !Journey.Has(Save, n.Do)) { Play(Fill(idle), me, f.A, () => g.Toast($"{me} is still waiting: {n.Do.Tracker}")); return; }
        pages = [.. pages, .. thanks]; Play(pages.Length > 0 ? pages : Fill(idle), me, f.A, () => Show(Journey.Report(Save, new Deed(n.Do.Kind, Host.Territory, f.P.Id), q), q));
    }
    void Fight(Folk f, Quest q, string[] pages)
    {
        var team = (Story.Team(q.Id) ?? []).Where(t => GameData.SpeciesExists(t.Species)).Take(BattleRules.MaxTeam).Select((t, i) => KithFactory.Create(t.Species, t.Level, (int)Rng.Hash(977, t.Species, i))).ToList(); if (team.Count == 0) { Play(pages, f.P.Name, f.A, () => Show(Journey.SeeTo(Save, q), q)); return; }
        Play(pages, f.P.Name, f.A, () => { var s = new Sight { Id = "story:" + Journey.Id(q), Kind = SightKind.Rival, X = f.Home.X, Z = f.Home.Z, Name = f.P.Name, Defeat = "Well fought, both of you. All of you. You know what I mean.", Team = team }; battle = (Journey.Id(q), s); g.Meet(s, f.A); });
    }

    // --- Who stands where ---
    /// <summary>What somebody is here for: the quest they are needed for, one they have to offer, or nothing. False if they aren't in this zone.</summary>
    bool Wants(StoryPerson p, out StorySpot at, out Quest? q, out bool next, out bool offers, out bool helps)
    {
        next = offers = helps = false; q = null; at = p.At; var first = Next?.Quest; foreach (var a in Journey.Active(Save).OrderBy(x => x != first))
        {
            var n = Journey.At(Save, a); if (Journey.Person(n.Do) != p.Id) continue; q = a; next = a == first; at = n.Do.At; if (Journey.OutOfPatience(Save, a)) at = new(Host.Territory); /* they have come to look for you */ return at.Territory == 0 || at.Territory == Host.Territory;
        }
        if (Journey.Offered(Save).FirstOrDefault(o => o.Steps[0].Target == p.Id) is { } o) { q = o; offers = true; at = o.Steps[0].At; return at.Territory == 0 || at.Territory == Host.Territory; }
        if (p.Id == "tallow" && Journey.Active(Save).OrderBy(x => x != first).FirstOrDefault(x => Journey.At(Save, x).Do is var d && d.Kind != StepKind.Elder && Journey.Person(d) == "" && Journey.OutOfPatience(Save, x)) is { } stuck) { q = stuck; helps = next = true; at = new(Host.Territory); return true; }
        return at.Territory == Host.Territory;
    }
    void Look(Folk f) { if (Wants(f.P, out var at, out var q, out var next, out var offers, out var helps)) (f.At, f.For, f.Next, f.Offers, f.Helps) = (at, q, next, offers, helps); }
    void Gather()
    {
        if (g.Battle is not null || g.Talk is not null) return; turns++; int first = turns % 2 == 0 ? -1 : turns / 2; for (int i = 0; i < Story.People.Count; i++) // One try at a time: every other one is for whoever is next in the story, and the rest take turns.
        {
            var p = Story.People[(i + Math.Max(0, first)) % Story.People.Count]; var f = folk.FirstOrDefault(x => x.P.Id == p.Id); bool here = Wants(p, out var at, out var q, out var next, out var offers, out var helps) && !(p.Id == "tallow" && g.Guide is { Hidden: false });
            if (f is not null) { if (here && f.At == at && Flat(f.A.Pos, Host.PlayerPos) < (at.Territory == 0 ? 60 : 95)) { (f.For, f.Next, f.Offers, f.Helps) = (q, next, offers, helps); continue; } g.Retire(f.A); folk.Remove(f); }
            if (!here || g.Clock < nextPlace || first < 0 && !next || at.Territory != 0 && Target(at, out _) is { } to && Flat(to, Host.PlayerPos) > 58) continue; nextPlace = g.Clock + .2; string key = $"{p.Id}|{at.Territory}|{at.Place}"; var a = new Actor { Model = p.Model, Fade = 0, FadeRate = 3, Seed = (uint)p.Id.GetHashCode() % 50 / 10f }; if (!Stand(a, p, at, key)) continue;
            stood[key] = a.Pos; tries.Remove(key); var turn = Host.PlayerPos - a.Pos; folk.Add(new Folk { P = p, A = a, At = at, For = q, Next = next, Offers = offers, Helps = helps, Home = a.Pos, Yaw = a.Yaw = MathF.Atan2(turn.X, turn.Z) });
        }
    }
    /// <summary>Finds somebody a place on real ground: as near their spot as there is room, and beside you if there is none at all or nobody knows where it is.</summary>
    bool Stand(Actor a, StoryPerson p, StorySpot at, string key)
    {
        var you = Host.PlayerPos; if (at.Territory == 0) { if (g.Pace > 1) return false; g.Beside(a, 3.4f, 1.2f); return true; } if (!tries.TryGetValue(key, out var t)) t = tries[key] = (0, you, g.Clock);
        if (Target(at, out bool by) is not { } spot) { if (inZone < 20 || g.Pace > 1) return false; g.Beside(a, 3.4f, 1.2f); return true; } float far = Flat(spot, you); if (far > 58) { tries.Remove(key); return false; }
        if (stood.TryGetValue(key, out var was) && g.Stage.Place(a, was.X, was.Z, was.Y)) return true; // After a good look round, being there matters more than where exactly.
        if (g.Clock - t.Since > 25 && far < 40 && g.Pace < 1) { g.Beside(a, 3.4f, 1.2f); return true; }
        int i = t.Try, ring = i == 0 && !by ? 0 : 1 + (i - 1 & 31) / 8; float r = ring == 0 ? 0 : by ? 5 + ring * 2.2f : ring * 3.5f, turn = (uint)p.Id.Aggregate(7, (h, c) => h * 31 + c) % 628 / 100f + i * .785f + ring * .3f; tries[key] = (i + 1, t.From, t.Since);
        if (!g.Stage.Place(a, spot.X + MathF.Sin(turn) * r, spot.Z + MathF.Cos(turn) * r, spot.Y) || folk.Any(o => Flat(o.A.Pos, a.Pos) < 1.8f) || g.Elder is { } e && Flat(e.A.Pos, a.Pos) < e.A.Radius + 2 || !g.Stage.Roomy(a.Pos, .4f)) return false; return i > 32 || g.Stage.Reachable(you, a.Pos);
    }
    MapPlace? Find(string place) { string key = Journey.Plain(place); MapPlace? best = null; float near = float.MaxValue; foreach (var p in Host.Places) if (Journey.Plain(p.Key) == key) { float d = Flat(new(p.X, 0, p.Z), Host.PlayerPos) + (p.Aetheryte ? 0 : 1e6f); /* a village and its aetheryte may share a name */ if (d < near) (best, near) = (p, d); } return best; }
    /// <summary>Where a spot is in this zone. The height is only sure for an aetheryte you can see. Null while nobody knows.</summary>
    Vector3? Target(StorySpot at, out bool aetheryte)
    {
        aetheryte = false; float y = Host.PlayerPos.Y; if (at.Place != "" && Find(at.Place) is { } p) { aetheryte = p.Aetheryte; return p.Aetheryte && Host.Aetheryte is { } near0 && Flat(near0, new(p.X, 0, p.Z)) < 25 ? near0 : new(p.X, y, p.Z); } aetheryte = true; if (Host.Aetheryte is { } seen) return seen;
        MapPlace? best = null; float near = float.MaxValue; foreach (var q in Host.Places) if (q.Aetheryte) { float d = Flat(new(q.X, 0, q.Z), Host.PlayerPos); if (d < near) (best, near) = (q, d); } return best is { } b ? new(b.X, y, b.Z) : null;
    }
    void Point()
    {
        Mark = null; if (Next is not { } n) return; string who = Journey.Person(n.Do); if (folk.FirstOrDefault(f => f.Next) is { } f) { Mark = new(f.A.Pos, f.P.Name, true, true); return; } if (n.Do.Kind == StepKind.Elder) { if (g.Elder is { } e) Mark = new(e.A.Pos, e.E.Name, true, true); return; }
        bool here = n.Do.At.Territory == Host.Territory; if (here && (who != "" || n.Do.Kind is StepKind.Reach or StepKind.Rest) && Target(n.Do.At, out bool by) is { } at) Mark = new(at, who != "" ? Story.People.FirstOrDefault(p => p.Id == who)?.Name ?? "" : by ? "Aetheryte" : Find(n.Do.At.Place)?.Name.Split('\n')[0].Trim() ?? "", by && Host.Aetheryte is not null, false);
    }

    // --- Going there and looking ---
    void Reach()
    {
        foreach (var q in Journey.Active(Save).ToList())
        {
            var s = Journey.At(Save, q).Do; if (s.Kind != StepKind.Reach || s.At.Territory != 0 && s.At.Territory != Host.Territory) continue; bool there = s.At.Place != "" && Host.Area.Key != "" && Journey.Plain(Host.Area.Key) == Journey.Plain(s.At.Place);
            // Where neither the map nor FFXIV can tell, being in the right land for a minute will do.
            there |= Target(s.At, out bool by) is { } at ? Flat(at, Host.PlayerPos) < (by ? 30 : 38) : inZone > 60; if (there) Show(Journey.Report(Save, new Deed(StepKind.Reach, Host.Territory, s.At.Place), q));
        }
    }
    /// <summary>Staying near a wild kith for a few seconds, without a battle.</summary>
    void Watch(float dt)
    {
        if (!Active(StepKind.Watch)) return; WildOne? near = null; float best = 15; foreach (var w in g.Wild) { if (w.A.Hidden || watched.Contains(w.Spawn.Id) || !Journey.Active(Save).Any(q => Journey.At(Save, q).Do is { Kind: StepKind.Watch } s && (s.At.Territory == 0 || s.At.Territory == Host.Territory) && Journey.Suits(s.Target, w.Spawn.Kith.Species))) continue; float d = Flat(w.A.Pos, Host.PlayerPos) - (w.Spawn.Id == watching ? 3 : 0); if (d < best) (near, best) = (w, d); }
        if (near is null) { watching = ""; watch = 0; return; } if (near.Spawn.Id != watching) { watching = near.Spawn.Id; watch = 0; } if ((watch += dt) < 5) return; watched.Add(watching); watching = ""; watch = 0; g.Seen(near.Spawn.Kith.Species); g.Stage.Burst(near.A.Top, 0xBFE2F6, 12, 1.2f, .05f, .9f, 1, 0); Tell(StepKind.Watch, "", near.Spawn.Kith.Species);
    }
}
