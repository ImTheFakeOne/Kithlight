using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;
using StorySpot = Kithlight.Core.Spot;

/// <summary>Somebody of the story who is near you. Next: the quest you follow leads to them. Offers: they have a side quest for you.</summary>
public sealed class Folk
{
    public required StoryPerson P; public required Actor A; public bool Next, Offers; internal Quest? For; internal bool Helps; public StorySpot At { get; internal set; } internal Vector3 Home; internal float Yaw;
}
/// <summary>Where the current step is, for a marker in the world and on the compass. Exact is false while only the spot on the map is known, and not its height.</summary>
public readonly record struct TaleMark(Vector3 Pos, string Name, bool Exact, bool Person);
/// <summary>The way to a step in another land. Exit is where you leave this one, Left how many borders lie before you, and Text says it: "Through the White Wolf Gate, to Central Shroud".</summary>
public sealed record TaleWay(Way Exit, int Left, string Text);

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
    public IReadOnlyList<Folk> People => folk; public IEnumerable<Actor> Bodies => folk.Select(f => f.A).Concat(posts.Select(p => p.A));
    /// <summary>Where to go: the current step's place if it is in this zone, or else the next exit on the way there.</summary>
    public TaleMark? Mark { get; private set; }
    /// <summary>The way to the current step while it is in another land. Null when it is here, may be anywhere, or nobody knows a way on foot.</summary>
    public TaleWay? Way { get; private set; }
    /// <summary>The current step has taken so long that there is another way: whoever it is about, or Tallow, waits by any aetheryte.</summary>
    public bool OtherWay => Next is { } n && n.Do.Kind != StepKind.Elder && Out(n.Quest);
    /// <summary>Everybody is nearly worn out: resting comes before anything the story asks.</summary>
    public bool Tired => Save.Started && g.Battle is null && Save.Team.Count > 0 && Save.Team.All(k => k.Hp < KithFactory.MaxHp(k) * .35f);
    /// <summary>Follows a quest in the tracker, or the main one again if it is followed already.</summary>
    public void Follow(string questId) { Save.Journey.Tracked = Save.Journey.Tracked == questId ? "" : questId; Changed(); }

    SaveData Save => g.Save; IGameHost Host => g.Host; List<JournalChapter>? journal; SaveData? journalOf; readonly List<Folk> folk = new(); readonly Queue<string[]> scenes = new(); string[]? speaking; bool pause, lost; float ashore; int turns; double looked, closed; bool talking; double nextLook, nextPlace, nextSpeech, nextRefusal, nextHeld, nextWait, inZone; uint zone; Travel refused; readonly HashSet<string> walked = new(), watched = new(); string watching = ""; float watch; readonly Dictionary<string, (int Try, Vector3 From, double Since)> tries = new(); readonly Dictionary<string, Vector3> stood = new(); (string Quest, Sight S)? battle;
    void Changed() { journal = null; nextLook = 0; /* who stands where, and for what, may be another matter now */ g.Touch(); }
    /// <summary>The save was changed from outside: the journal is made anew.</summary>
    public void Touch() => journal = null;
    /// <summary>Forgets everybody nearby. They are found again when they are wanted.</summary>
    public void Clear() { folk.Clear(); tries.Clear(); stood.Clear(); posts.Clear(); Mark = null; Way = null; lost = false; zone = 0; watching = ""; }
    /// <summary>A Keeper has just been let in or has left: nothing said to the last one matters any more.</summary>
    public void Reset() { Clear(); scenes.Clear(); speaking = null; pause = false; ashore = 0; glow ??= new(g.Stage, Host, 40); g.Stage.Painters[3] = Paint; walked.Clear(); watched.Clear(); battle = null; journal = null; nextLook = nextSpeech = nextHeld = 0; nextWait = g.Clock + 10; Host.Allowed = Travel.All; Host.Refused(); }

    // --- Travelling ---
    int refusals;
    /// <summary>Tells FFXIV's side which ways of travelling are open, and says kindly why one isn't. Called on every frame, also while Kithlight steps aside.</summary>
    public void Roads()
    {
        bool free = !Save.Started || Host.Suspended; if (!free && !Save.Journey.Arrived && Journey.OldLands(Host.Territory)) { Journey.Settle(Save, Host.Territory); Changed(); }
        // Whoever starts in the far lands may still teleport, until they have come to where the story is. So may anybody in a land that no known way leads out of.
        Host.Allowed = free ? Travel.All : Save.Journey.Arrived && !lost ? Opened : Opened | Travel.Teleport; refused |= Host.Refused(); if (refused == Travel.None || free) { refused = Travel.None; return; } var what = refused; refused = Travel.None; if (g.Clock < nextRefusal) return; nextRefusal = g.Clock + 20;
        var way = (what & Travel.Fly) != 0 ? Travel.Fly : (what & Travel.Mount) != 0 ? Travel.Mount : Travel.Teleport; var c = Journey.OpenedBy(way); string name = way switch { Travel.Fly => "The sky", Travel.Mount => "Riding", _ => "Teleporting" };
        string said = Fill(Story.Lines("closed", (int)way)).FirstOrDefault() ?? "On foot for now, Keeper."; g.Toast(c is null ? $"{said} {name} isn't open to you yet." : $"{said} {name} opens at the end of chapter {c.Number}, \"{c.Name}\".", Ui.Gold); if (++refusals % 3 == 0) g.Toast("Stuck somewhere? \"Travel on foot\" in the settings of your satchel opens everything.", Ui.Dim);
    }

    // --- Things that happen ---
    void Tell(StepKind kind, string target = "", int species = 0, uint land = 0) { if (Save.Started) Show(Journey.Report(Save, new Deed(kind, land == 0 ? Host.Territory : land, target, species))); }
    /// <summary>You stepped into a thicket. Each only counts once for a step.</summary>
    public void Walked(string thicketId) { if (Active(StepKind.Thicket) && walked.Add(thicketId)) Tell(StepKind.Thicket); }
    public void Rested() { string name = Host.Places.Count == 0 ? "" : "?"; float by = 60; foreach (var p in Host.Places) if (p.Aetheryte && Flat(new(p.X, 0, p.Z), Host.PlayerPos) is var d && d < by) (name, by) = (p.Key, d); Tell(StepKind.Rest, name); }
    /// <summary>A battle with wild kith is over, whoever won it. Everyone beaten or befriended counts.</summary>
    public void Fought(Battle b, IReadOnlyCollection<Kith> caught) { if (b.Kind != BattleKind.Wild) return; foreach (var f in b.Foes) { bool came = caught.Contains(f); if (came || f.Hp <= 0) Tell(StepKind.Win, "", f.Species, b.Land); if (came) Tell(StepKind.Befriend, "", f.Species, b.Land); } }
    public void RivalBeaten(Sight r)
    {
        if (battle is not { } b || b.S != r) { Tell(StepKind.BeatRival); return; } battle = null; if (Journey.Active(Save).FirstOrDefault(x => Journey.Id(x) == b.Quest) is not { } q) return; string who = Journey.Person(Journey.At(Save, q).Do);
        if (g.Talk is { } t && folk.FirstOrDefault(f => f.P.Id == who) is { } f) { g.Talk = null; if (Last(q) && Fill(Words(q, q.Steps.Length)) is { Length: > 0 } thanks) Play(thanks, f.P.Name, f.A, null); } Show(Journey.Report(Save, new Deed(StepKind.BeatRival, Host.Territory, who), q), q);
    }
    /// <summary>The sigil is already in the save.</summary>
    public void ElderBeaten() => Show(Journey.Sync(Save));
    /// <summary>What the story adds to an Elder's greeting.</summary>
    public string[] Greeting(ElderInfo e) => Journey.Active(Save).Select(q => Journey.At(Save, q)).FirstOrDefault(n => n.Do.Kind == StepKind.Elder && Journey.ElderOf(n.Quest, n.Do) == e) is { } n ? Fill(Words(n.Quest, n.Step)).Select(p => Speaker(p).Text).ToArray() : [];
    /// <summary>An Elder who came to meet you, because the road to its own land seems to be closed. Null as long as you could go there.</summary>
    public ElderInfo? Visitor => Host.FieldZone && Save.Started && Journey.Active(Save).Select(q => Journey.At(Save, q)).FirstOrDefault(n => n.Do.Kind == StepKind.Elder && Out(n.Quest)) is { } n && Journey.ElderOf(n.Quest, n.Do) is { } e && !Save.HasSigil(e.Index) ? e : null;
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
        if (!Save.Started) return; if (zone != Host.Territory) { zone = Host.Territory; inZone = 0; looked = g.Clock; folk.Clear(); posts.Clear(); tries.Clear(); stood.Clear(); watching = ""; nextLook = 0; } inZone += dt;
        if (g.Clock > nextLook)
        {
            float gone = (float)Math.Min(.6, g.Clock - looked); looked = g.Clock; nextLook = g.Clock + .5; Journey.Settle(Save, Host.Territory); if (Save.Journey.Returning) { if (g.Free) Return(); } else { Show(Journey.Sync(Save)); } Strand(gone); if (g.Battle is null) { Reach(); Watch(gone); } Gather(); Posts(); Point();
            if (g.Clock > nextWait) { nextWait = g.Clock + 10; foreach (var q in Journey.Active(Save).ToList()) { var n = Journey.At(Save, q); if (n.Do.Kind == StepKind.Elder && Journey.ElderOf(q, n.Do)?.Territory == Host.Territory) Journey.Within(Save, q); else Journey.Wait(Save, q, 10); } }
        }
        if (talking && g.Talk is null) closed = g.Clock; talking = g.Talk is not null;
        foreach (var f in folk)
        {
            var a = f.A; a.Hidden = false; if (battle is { } s && g.Battle is { KeeperPlace: { } stand } b && b.Rival == s.S && f.For is not null && Journey.Id(f.For) == s.Quest) { if (Flat(a.Pos, stand) > .3f) { g.Stage.Move(a, stand, 3.6f, dt); continue; } a.Face(b.Centre, dt, 4); }
            else if (g.Battle is null && Flat(a.Pos, f.Home) > .6f) { g.Stage.Move(a, f.Home, 2.4f, dt); continue; } else if (Flat(a.Pos, Host.PlayerPos) < 9 || g.Talk?.Who == a) a.Face(Host.PlayerPos, dt, 4); else a.Turn(f.Yaw, dt, 2); g.Stage.Settle(a, dt);
        }
        if ((scenes.Count > 0 || speaking is not null) && g.Free && g.Trade is null && g.Invitation is null && g.Intro > 5 && g.Clock > nextSpeech) Speak(); Shine(dt); if (!g.Free) nextSpeech = g.Clock + 1.2;
    }
    /// <summary>Greets a Keeper from before the story. Without sigils they are told it from the beginning, and this stands for the first two steps, meeting Tallow and choosing a companion.</summary>
    void Return()
    {
        var j = Save.Journey; j.Returning = false; Journey.Settle(Save, Host.Territory); var news = Journey.Sync(Save); var c = Journey.Current(Save); if (c is not null) g.Announce(c.Name, Name(c));
        string[] w = j.Skipped && Story.Lines("returning", 1) is { Length: > 0 } brief ? brief : Story.Lines("returning", 0); if (j.Skipped && c is not null) w = [.. w, .. Story.Lines("sofar", c.Number)]; w = Fill(w);
        if (w.Length > 0) { int at = Math.Max(0, Array.FindLastIndex(w, x => x.Contains("kith grow") || x.Contains("kith will grow"))); w[at] += $" They can reach level {Save.LevelCap} for now."; } Say(w.Length > 0 ? w : ["There you are, Keeper. While you were out walking, the land has begun to tell its story, and you're in it. Nothing of yours has changed. Your kith and your sigils count.", "From now on your kith grow as the story does. Follow the note in the corner, and I'll whisper when it matters."]);
        var q = First(); Show(news, q); if (q is not null) Show(Journey.Report(Save, new Deed(StepKind.Talk, Host.Territory, "tallow"), q), q); Changed();
    }
    static string Name(Chapter c) => c.Number <= 0 ? "Prologue" : $"Chapter {c.Number}";
    bool Active(StepKind k) => Save.Started && Journey.Active(Save).Any(q => Journey.At(Save, q).Do.Kind == k);
    static float Flat(Vector3 a, Vector3 b) { a -= b; return MathF.Sqrt(a.X * a.X + a.Z * a.Z); }

    // --- What changed, for the player ---
    /// <summary>Shows what came of something. For the quest `said`, somebody has already spoken.</summary>
    void Show(List<JourneyNews> news, Quest? said = null)
    {
        if (news.Count == 0) return; Changed(); foreach (var n in news) switch (n.Kind)
        {
            case NewsKind.Started when Save.Started: if (n.Quest != said && !n.Quest!.Side) Whisper(Words(n.Quest, -1)); break;
            case NewsKind.Progress: Host.Play(Sfx.Pickup); break; /* the tracker counts */
            case NewsKind.Step: walked.Clear(); watched.Clear(); if (!Save.Started) break; Host.Play(Sfx.Pickup); if (n.Quest != said && n.Quest!.Steps[n.Step] is var d && d.Kind != StepKind.Elder && Journey.Person(d) == "" && Tells(n.Quest, n.Step)) Whisper(Words(n.Quest, n.Step)); break;
            case NewsKind.Finished: Host.Play(Sfx.LevelUp); if (Reward(n) is { Length: > 0 } pay) g.Toast(pay, Ui.Gold); if (n.Quest != said) Whisper(Words(n.Quest, n.Quest.Steps.Length)); break;
            case NewsKind.ChapterDone: { pause = true; var c = n.Chapter!; Host.Play(Sfx.Evolve); /* the chapter ending in Journal.cs says the rest */ foreach (var way in new[] { Travel.Mount, Travel.Teleport, Travel.Fly }) if ((c.Opens & way) != 0) Whisper(Story.Lines("opens", (int)way)); break; }
            case NewsKind.ChapterBegun: break; // so is this
        }
    }
    static string Reward(JourneyNews n)
    {
        var l = new List<string>(); if (n.Glimmer > 0) l.Add($"{n.Glimmer} glimmer"); foreach (var (item, count) in n.Gifts ?? []) { string name = Lanterns.Is(item) ? Lanterns.Get(item).Name : (Shop.Items.FirstOrDefault(i => i.Key == item)?.Name ?? item).ToLowerInvariant(); l.Add(count == 1 ? $"a {name}" : $"{count} {name}s"); }
        return l.Count == 0 ? "" : $"You get {(l.Count == 1 ? l[0] : string.Join(", ", l.SkipLast(1)) + " and " + l[^1])}.";
    }
    /// <summary>What the tracker says about a step.</summary>
    static string Line(NextStep n) => n.Do.Count > 1 && n.Do.Kind != StepKind.Bring ? $"{n.Do.Tracker}, {n.Done} of {n.Do.Count}" : n.Do.Tracker;
    /// <summary>What to do next, for the corner of the screen. Null when the story has nothing to say.</summary>
    public (string Title, string Detail)? Goal()
    {
        if (Next is not { } n) return null; string who = Journey.Person(n.Do), at = who == "" && n.Do.Kind is not (StepKind.Reach or StepKind.Rest) && n.Do.At.Territory == Host.Territory ? "" : Where(n.Do.At); var elder = n.Do.Kind == StepKind.Elder ? Journey.ElderOf(n.Quest, n.Do) : null; if (elder is not null) at = $"{elder.ZoneName}, level {elder.Level}, by the aetheryte";
        string ask = Stuck(n.Quest) ? "If no ship will take you, " : "", name = Story.People.FirstOrDefault(p => p.Id == who)?.Name ?? "they"; if (OtherWay) at = who == "" ? ask == "" ? "Or ask Tallow, by any aetheryte" : ask + "ask Tallow by any aetheryte" : ask == "" ? $"{name} will meet you by any aetheryte" : $"{ask}{name} will meet you by any aetheryte"; else if (Visitor is { } v && elder == v) at = ask == "" ? $"{v.Name} has come to meet you, by any aetheryte in the fields" : $"{ask}{v.Name} will meet you by any aetheryte in the fields";
        else if (Way is { } w) at = w.Left > 1 ? $"{w.Text}\n{w.Left - 1} more to {Final(n)}" : $"{w.Text}\n{Final(n)}"; else if (Zone(n) is var z && z != 0 && z != Host.Territory) at = lost ? $"By aetheryte\n{Final(n)}" : Final(n); return (Line(n), at == "" ? n.Quest.Name : at);
    }
    /// <summary>The land a step is in, or 0 when it may be anywhere.</summary>
    static uint Zone(NextStep n) => n.Do.Kind == StepKind.Elder && Journey.ElderOf(n.Quest, n.Do) is { } e ? e.Territory : n.Do.At.Territory;
    static string Final(NextStep n) => Journey.Where(new(Zone(n), n.Do.At.Place));
    /// <summary>The words for one exit.</summary>
    string Through(Way w)
    {
        string to = Journey.ZoneName(w.To), by = w.Place == "" ? "" : Find(w.Place) is { } p ? p.Name.Split('\n')[0].Trim() : w.Place;
        return w.By switch { By.Airship => $"By airship to {to}", By.Road => by == "" ? $"On foot to {to}" : w.Place.Contains("Lift") ? $"By {by} to {to}" : $"Through the {by} to {to}", _ => $"By boat to {to}" };
    }

    // --- Somebody no ship will take ---
    /// <summary>New characters of FFXIV can't board airships yet, or the ferry over the sea. Whoever has been by the landing for five minutes is taken to be one: from then on the way goes on foot, or the story comes to them, until they set foot on another shore.</summary>
    void Strand(float gone)
    {
        var j = Save.Journey; uint here = Host.Territory; if (j.Ashore != 0 && Ways.Left(here, j.Ashore) >= 0 && Ways.Left(here, j.Ashore, true) < 0) { j.Ashore = 0; ashore = 0; Changed(); }
        if (j.Ashore != 0 || g.Battle is not null || Next is not { } n || Zone(n) is not (> 0 and var to) || to == here) return; if (Ways.Next(here, Host.PlayerPos.X, Host.PlayerPos.Z, to) is not { Pass: true } || (ashore += gone) < 300) return; j.Ashore = here; ashore = 0; Changed();
    }
    /// <summary>The step is over the water, and no ship will take them.</summary>
    bool Stuck(Quest q) => Save.Journey.Ashore != 0 && Zone(Journey.At(Save, q)) is > 0 and var to && to != Host.Territory && Ways.Left(Host.Territory, to, true) < 0;
    /// <summary>It is time for another way: a step has taken too long, or can't be reached from this shore.</summary>
    bool Out(Quest q) => Journey.OutOfPatience(Save, q) || Stuck(q);
    string Where(StorySpot s) => s.Territory == 0 ? "" : s.Territory == Host.Territory ? s.Place == "" ? "By the aetheryte" : Find(s.Place) is { } p ? p.Name.Split('\n')[0].Trim() : s.Place : Journey.Where(s);

    // --- Words ---
    static string[] Words(Quest q, int step) => Story.Lines(q.Id, step) ?? [];
    /// <summary>Whether Tallow says something when a step without a person is done. Only what was found out: a place, a thicket, or something seen. A fight won or a rest says enough by itself, and so does everything in the first quests, where the tracker leads by the hand.</summary>
    public static bool Tells(Quest q, int step) => q.Steps[step].Kind is StepKind.Reach || q.Steps[step].Kind is StepKind.Thicket or StepKind.Watch && !(q.Chapter == 0 && Journey.Id(q) is "p-light" or "p-carter");
    static bool Last(Quest q, int step) => step == q.Steps.Length - 1; bool Last(Quest q) => Last(q, Journey.StepOf(Save, q));
    string[] Fill(string[] pages) { string kith = Save.Team.Count > 0 ? KithFactory.DisplayName(Save.Team[0]) : "your kith"; return pages.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Replace("{name}", Host.Name.Split(' ')[0]).Replace("{kith}", kith)).ToArray(); }
    void Whisper(string[] pages) { var w = Fill(pages); if (w.Length > 0) Say(w); }
    /// <summary>Tallow whispers as soon as there is a quiet moment. Cut short, by a zone line or a duel, it is said again.</summary>
    void Say(string[] pages) => scenes.Enqueue(pages);
    /// <summary>Everything Tallow has to say, in one go: the thanks for one quest and the offer of the next are one talk.</summary>
    void Speak() { var all = new List<string>(speaking ?? []); while (scenes.TryDequeue(out var s)) all.AddRange(s); speaking = [.. all]; pause = false; Play(speaking, "Tallow", null, () => speaking = null); }
    static readonly string[] names = [.. Story.People.Select(p => p.Name), .. Zones.Elders.Select(e => e.Name)];
    /// <summary>Who a page says it is from, and the page without that. "" when it doesn't say.</summary>
    public static (string Name, string Text) Speaker(string page) { foreach (var n in names) if (page.Length > n.Length + 2 && page.StartsWith(n, StringComparison.Ordinal) && page[n.Length] == ':') return (n, page[(n.Length + 2)..]); return ("", page); }
    /// <summary>Lets pages be said one after another. "Name: " in front of one hands over to somebody else.</summary>
    void Play(string[] pages, string speaker, Actor? who, Action? done, int from = 0, bool joins = false)
    {
        if (from >= pages.Length) { string last = from == 0 ? "" : Speaker(pages[^1]).Name; if (last == "") last = speaker; done?.Invoke(); /* Tallow goes on without closing the box, unless a chapter has just ended */ if (last == "Tallow" && !pause && scenes.Count > 0 && g.Talk is null && g.Battle is null && Speaker(scenes.Peek()[0]).Name is "" or "Tallow") Speak(); return; } (string Name, Actor? Who, string Text) Page(int i) { var (name, text) = Speaker(pages[i]); if (name == "" || name == speaker) return (speaker, who, text); Actor Face(int model) => new() { Model = model, Pos = Host.PlayerPos }; return (name, Story.People.FirstOrDefault(p => p.Name == name) is { } p ? folk.FirstOrDefault(f => f.P.Id == p.Id)?.A ?? Face(p.Model) : g.Elder is { } e && e.E.Name == name ? e.A : Face(Zones.Elders.First(x => x.Name == name).Species), text); }
        var a = Page(from); var said = new List<string> { a.Text }; int to = from + 1; while (to < pages.Length && Page(to) is var b && b.Name == a.Name) { said.Add(b.Text); to++; }
        // Tallow has the last word: what the talk was for happens now, so that whatever he says about that goes on in the same box.
        if (joins && to >= pages.Length && a.Name == "Tallow" && done is not null) { done(); done = null; if (!pause && speaking is null && g.Talk is null && g.Battle is null && scenes.Count > 0 && scenes.All(s => s.All(p => Speaker(p).Name is "" or "Tallow"))) { speaking = [.. scenes.SelectMany(s => s)]; scenes.Clear(); said.AddRange(speaking.Select(p => Speaker(p).Text)); done = () => speaking = null; } if (g.Battle is not null) return; }
        g.Say(a.Name, a.Who, () => Play(pages, speaker, who, done, to, joins), [.. said]); if (who is not null) g.Talk!.Leash = true;
    }

    // --- Talking to people ---
    /// <summary>Offers everyone near enough to talk to. Offer takes: distance, reach, what, who, action, how much they come first.</summary>
    public void Prompts(Action<float, float, string, string, Action, float> offer) { if (g.Clock - closed < .7) return; /* the key that closed a talk, pressed once too often, doesn't open the next */ foreach (var f in folk) if (!f.A.Hidden) offer(Flat(f.A.Pos, Host.PlayerPos), 4, f.For is { } q && !f.Helps && Journey.At(Save, q).Do.Kind == StepKind.BeatRival ? "Battle" : f.Helps ? "Ask for another way" : "Talk", f.P.Name, () => TalkTo(f), 3); }
    void TalkTo(Folk f)
    {
        if (!Look(f)) return; string me = f.P.Name; if (Save.Journey.Met.Add(f.P.Id)) { Changed(); if (Save.Journey.Skipped && Fill(Story.Lines("meet:" + f.P.Id, 0)) is { Length: > 0 } first) { Save.Journey.Met.Remove(f.P.Id); Play(first, me, f.A, () => { Save.Journey.Met.Add(f.P.Id); TalkTo(f); }); return; } }
        var small = Story.Idle(f.P.Id, Journey.Current(Save)?.Number ?? 99) ?? []; string[] idle = small.Length > 0 ? [small[(int)(g.Clock / 7) % small.Length]] : ["Walk softly, Keeper."]; if (f.For is not { } q) { Play(Fill(idle), me, f.A, null); return; }
        if (f.Offers) { var hello = Fill([.. Save.Journey.Told.Add(Journey.Id(q)) ? Words(q, -1).Select(l => "Tallow: " + l) : [], .. Words(q, 0), .. Last(q, 0) ? Words(q, 1) : []]); Play(hello.Length > 0 ? hello : Fill([q.Summary]), me, f.A, () => { if (!Journey.Offered(Save).Contains(q)) return; var news = Journey.Start(Save, q); news.AddRange(Journey.Report(Save, new Deed(StepKind.Talk, Host.Territory, f.P.Id), q)); Show(news, q); }, 0, true); return; }
        int step = Journey.StepOf(Save, q); bool Still() => Save.Journey.Under.ContainsKey(Journey.Id(q)) && Journey.StepOf(Save, q) == step; if (f.Helps) { var w = Fill(Story.Lines("otherway", 0) ?? []); Play(w.Length > 0 ? w : ["That one is being difficult, isn't it? Leave it with me. I know a way round, and nobody will mind."], me, f.A, () => { if (Still()) Show(Journey.SeeTo(Save, q)); }); return; }
        // Only a step that is about this person can be done by talking to them.
        var n = Journey.At(Save, q); if (n.Do.Kind is not (StepKind.Talk or StepKind.Bring or StepKind.BeatRival) || Journey.Person(n.Do) != f.P.Id) { Play(Fill(idle), me, f.A, null); return; }
        var pages = Fill(Words(q, n.Step)); var thanks = Last(q, n.Step) ? Fill(Words(q, q.Steps.Length)) : [];
        if (n.Do.Kind == StepKind.BeatRival) { Fight(f, q, pages.Length > 0 ? pages : Fill(idle)); return; } if (n.Do.Kind == StepKind.Bring && !Journey.Has(Save, n.Do)) { Play(Fill(idle), me, f.A, () => g.Toast($"{me} is still waiting: {n.Do.Tracker}")); return; }
        pages = [.. pages, .. thanks]; Play(pages.Length > 0 ? pages : Fill(idle), me, f.A, () => { if (Still()) Show(Journey.Report(Save, new Deed(n.Do.Kind, Host.Territory, f.P.Id), q), q); }, 0, true);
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
            var n = Journey.At(Save, a); if (Journey.Person(n.Do) != p.Id) continue; q = a; next = a == first; at = n.Do.At; if (Out(a)) at = new(Host.Territory); /* they have come to look for you */ return at.Territory == 0 || at.Territory == Host.Territory;
        }
        if (Journey.Offered(Save).FirstOrDefault(o => o.Steps[0].Target == p.Id) is { } o) { q = o; offers = true; at = o.Steps[0].At; return at.Territory == 0 || at.Territory == Host.Territory; }
        if (p.Id == "tallow" && Journey.Active(Save).OrderBy(x => x != first).FirstOrDefault(x => Journey.At(Save, x).Do is var d && d.Kind != StepKind.Elder && Journey.Person(d) == "" && Out(x)) is { } stuck) { q = stuck; helps = next = true; at = new(Host.Territory); return true; }
        return at.Territory == Host.Territory;
    }
    /// <summary>What they are here for at this very moment. False if they are wanted somewhere else by now, and only about to leave.</summary>
    bool Look(Folk f) { bool here = Wants(f.P, out var at, out var q, out var next, out var offers, out var helps) && at == f.At; (f.For, f.Next, f.Offers, f.Helps) = here ? (q, next, offers, helps) : (null, false, false, false); return here; }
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
    bool Stand(Actor a, StoryPerson p, StorySpot at, string key, bool prop = false)
    {
        var you = Host.PlayerPos; if (at.Territory == 0) { if (g.Pace > 1) return false; g.Beside(a, 3.4f, 1.2f); return true; } if (!tries.TryGetValue(key, out var t)) t = tries[key] = (0, you, g.Clock);
        if (Target(at, out bool by) is not { } spot) { if (prop || inZone < 20 || g.Pace > 1) return false; g.Beside(a, 3.4f, 1.2f); return true; } float far = Flat(spot, you); if (far > 58) { tries.Remove(key); return false; }
        if (stood.TryGetValue(key, out var was) && g.Stage.Place(a, was.X, was.Z, was.Y)) return true; // After a good look round, being there matters more than where exactly.
        if (!prop && g.Clock - t.Since > 25 && far < 40 && g.Pace < 1) { g.Beside(a, 3.4f, 1.2f); return true; }
        int i = t.Try, ring = i == 0 && !by ? 0 : 1 + (i - 1 & 31) / 8; float r = ring == 0 ? 0 : by ? 5 + ring * 2.2f : ring * 3.5f, turn = (uint)p.Id.Aggregate(7, (h, c) => h * 31 + c) % 628 / 100f + i * .785f + ring * .3f; tries[key] = (i + 1, t.From, t.Since);
        if (!g.Stage.Place(a, spot.X + MathF.Sin(turn) * r, spot.Z + MathF.Cos(turn) * r, spot.Y) || folk.Any(o => Flat(o.A.Pos, a.Pos) < 1.8f) || posts.Exists(o => Flat(o.A.Pos, a.Pos) < 2.2f) || g.Elder is { } e && Flat(e.A.Pos, a.Pos) < e.A.Radius + 2 || !g.Stage.Roomy(a.Pos, .4f)) return false; return i > 32 || g.Stage.Reachable(you, a.Pos);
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
        Mark = null; Way = null; lost = false; if (Tired) { if (Target(new(Host.Territory), out _) is { } rest0) Mark = new(rest0, Host.Places.Where(p => p.Aetheryte).OrderBy(p => Flat(new(p.X, 0, p.Z), rest0)).Select(p => p.Name.Split('\n')[0].Trim()).FirstOrDefault() ?? "Aetheryte", Host.Aetheryte is not null, false); return; } if (Next is not { } n) return; string who = Journey.Person(n.Do); uint to = Zone(n); if (folk.FirstOrDefault(f => f.Next) is { } f) { Mark = new(f.A.Pos, f.P.Name, true, true); return; } if (n.Do.Kind == StepKind.Elder && g.Elder is { } e) { Mark = new(e.A.Pos, e.E.Name, true, true); return; }
        if (to != 0 && to != Host.Territory)
        {
            var you = Host.PlayerPos; bool foot = Save.Journey.Ashore != 0 && Ways.Left(Host.Territory, to, true) > 0; if (Ways.Next(Host.Territory, you.X, you.Z, to, foot) is not { } w) { lost = Host.FieldZone || Journey.Cities.ContainsKey(Host.Territory); return; }
            Way = new(w, Ways.Left(Host.Territory, to, foot), Through(w)); if (!Stuck(n.Quest)) Mark = new(new(w.X, you.Y, w.Z), (w.By switch { By.Road => "To ", By.Airship => "Airship to ", _ => "Boat to " }) + Journey.ZoneName(w.To), false, false); else if (Target(new(Host.Territory), out _) is { } rest) Mark = new(rest, "Aetheryte", Host.Aetheryte is not null, false); return;
        }
        if (n.Do is { Kind: StepKind.Reach } && posts.FirstOrDefault(p => p.Light == LampLight.Blinking && p.L.Place == n.Do.At.Place) is { } lamp) { Mark = new(lamp.A.Pos, Find(n.Do.At.Place)?.Name.Split('\n')[0].Trim() ?? "", true, false); return; }
        bool here = to == Host.Territory; if (here && (who != "" || n.Do.Kind is StepKind.Reach or StepKind.Rest or StepKind.Elder) && Target(n.Do.At, out bool by) is { } at) Mark = new(at, who != "" ? Story.People.FirstOrDefault(p => p.Id == who)?.Name ?? "" : by ? "Aetheryte" : Find(n.Do.At.Place)?.Name.Split('\n')[0].Trim() ?? "", by && Host.Aetheryte is not null, false);
    }

    // --- The lamps of the Wickway ---
    sealed class Post { public required RoadLamp L; public required Actor A; public LampLight Light; public float Bright; public double From; }
    readonly List<Post> posts = new(); Motes? glow; double nextPost;
    /// <summary>How brightly the lamp nearest to you burns right now, 0 to 1, or -1 where there is none.</summary>
    public float LampGlow => posts.Count == 0 ? -1 : posts.MinBy(p => Flat(p.A.Pos, Host.PlayerPos))!.Bright;
    void Posts()
    {
        posts.RemoveAll(p => { bool far = Flat(p.A.Pos, Host.PlayerPos) > 110; if (far) g.Retire(p.A); return far; }); foreach (var l in Lamps.All)
        {
            if (l.Territory != Host.Territory) continue; var light = Lamps.Of(Save, l); if (posts.Find(p => p.L == l) is { } had) { if (had.Light != light) { had.Light = light; had.From = g.Clock; } continue; } if (g.Clock < nextPost || g.Battle is not null || Target(new(l.Territory, l.Place), out _) is not { } at || Flat(at, Host.PlayerPos) > 58) continue;
            nextPost = g.Clock + .3; string key = $"lamp|{l.Id}"; var a = new Actor { Model = KithModels.RoadLamp, Fade = 0, FadeRate = 3 }; if (!Stand(a, new StoryPerson(key, "", KithModels.RoadLamp, default, 0, []), new(l.Territory, l.Place), key, true)) continue; stood[key] = a.Pos; tries.Remove(key); a.Yaw = l.Id.Length; posts.Add(new() { L = l, A = a, Light = light, From = g.Clock });
        }
    }
    void Shine(float dt)
    {
        foreach (var p in posts)
        {
            float was = p.Bright; bool near = Flat(p.A.Pos, Host.PlayerPos) < 45; if (p.Light == LampLight.Blinking && !near) p.From = g.Clock; // It begins when you come near, so that nobody misses the first of it.
            p.Bright = p.Light == LampLight.Lit ? MathF.Min(1, p.Bright + dt * .8f) : p.Light == LampLight.Blinking && near ? Lamps.Blink(g.Clock - p.From) : MathF.Max(0, p.Bright - dt * 1.5f); if (p.Light == LampLight.Blinking && was < .1f && p.Bright >= .1f) Host.Play(Sfx.Flicker1);
            p.A.Model = p.Bright > .3f ? KithModels.RoadLampLit : KithModels.RoadLamp; p.A.Hidden = false;
        }
    }
    void Paint(ImDrawListPtr dl, bool front)
    {
        if (glow is null || !posts.Exists(p => p.Bright > .02f)) return; glow.Begin(); foreach (var p in posts)
        {
            float b = p.Bright * p.A.Fade * (p.Light == LampLight.Lit ? .93f + .07f * MathF.Sin((float)g.Clock * 7 + p.A.Yaw) : 1); if (b < .02f) continue; var at = Vector3.Lerp(p.A.Pos, p.A.Top, .84f); Mote M(Shape s, Vector3 q, float size, float a, uint c, uint d) => new() { S = s, P = q, Size = size, Life = .9f, Max = 1, End = 1, C = c, D = d, Alpha = a };
            if (!front) { glow.Paint(M(Shape.Ground, p.A.Pos + new Vector3(0, .05f, 0), 3.2f, .30f * b, 0xFFB84D, 0xFFE2A0)); glow.Paint(M(Shape.Light, at, 1.1f, .55f * b, 0xFFB84D, 0xFFF3C8)); } else glow.Paint(M(Shape.Light, at, .45f, .5f * b, 0xFFE2A0, 0xFFFFFF));
        }
        glow.End(dl);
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
