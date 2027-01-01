using System.Diagnostics; using System.Numerics; using System.Text.RegularExpressions; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net; using Kithlight.Game;
using Spot = Kithlight.Game.Spot;
// Draws every Kithlight screen at several window sizes and interface sizes, and checks each one for overlaps, clipped words and stray click areas.
//   dotnet run -c Release                      checks only, plus a few pictures
//   SHOT='battle.*3440.*1.0' dotnet run ...    saves the matching pictures to tests/out/ui_*.png  (names look like battle_3440x1440_1.0)
//   ONLY=press, ONLY=cost or ONLY='battle|duel' runs just that part
//   FONT=/path/to.ttf                          tries another typeface (the default is a wide one, so it is the hard case)
// Every screen is checked in two kinds of lettering: the plain one, and stand-ins with the build of FFXIV's own (see Made). FACE=plain or FACE=made runs just one.
unsafe
{
    string outDir = Path.GetFullPath("../out"); Directory.CreateDirectory(outDir); int fail = 0, checks = 0; string shotEnv = Environment.GetEnvironmentVariable("SHOT") ?? "^$", only = Environment.GetEnvironmentVariable("ONLY") ?? ""; var shot = new Regex(shotEnv); var seen = new HashSet<string>();
    void Fail(string where, string what) { fail++; if (seen.Add(where.Split('_')[0] + what) && seen.Count < 90) Console.WriteLine($"FAIL {where}: {what}"); }
    void Check(string where, bool ok, string what) { checks++; if (!ok) Fail(where, what); }
    ImGui.CreateContext(); var io = ImGui.GetIO(); io.IniFilename = null; io.DisplaySize = new(1920, 1080); io.BackendFlags |= ImGuiBackendFlags.RendererHasVtxOffset; string ttf = Environment.GetEnvironmentVariable("FONT") ?? "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf";
    var fonts = new[] { io.Fonts.AddFontFromFileTTF(ttf, 20), io.Fonts.AddFontFromFileTTF(ttf, 32), io.Fonts.AddFontFromFileTTF(ttf, 54) };
    // FFXIV's own fonts can't be here. These free ones are as large for their size, as narrow or as wide as such fonts are, and know only plain letters where those do.
    // The widths are our guess: text a little narrower than the plain one, figures very wide, titles narrow, grand names with serifs.
    string[] standIns = ["truetype/fira/FiraSans-Regular.ttf", "truetype/dejavu/DejaVuSans.ttf", "opentype/liberation/LiberationSansNarrow-Bold.ttf", "truetype/cardo/Cardo-Regular.ttf"]; var ascii = new ushort[] { 32, 126, 0 }; var made = new List<ImFontPtr[]>(); var held = System.Runtime.InteropServices.GCHandle.Alloc(ascii, System.Runtime.InteropServices.GCHandleType.Pinned);
    for (int l = 0; l < 4; l++) { string file = Found(standIns[l]) ?? ttf; float line = l switch { 0 => 1.2f, 1 => 1.164f, 2 => 1.15f, _ => 1.35f }; made.Add([.. Theme.Cuts[l].Select(px => l == 0 ? io.Fonts.AddFontFromFileTTF(file, px * line) : io.Fonts.AddFontFromFileTTF(file, px * line, null, (ushort*)held.AddrOfPinnedObject()))]); }
    static string? Found(string tail) { string name = Path.GetFileName(tail); return Directory.Exists("/usr/share/fonts") ? Directory.EnumerateFiles("/usr/share/fonts", name, SearchOption.AllDirectories).FirstOrDefault() : null; }
    io.Fonts.Build(); for (int l = 0; l < 4; l++) for (int i = 0; i < made[l].Length; i++) { made[l][i].Handle->FontSize = Theme.Cuts[l][i]; /* their size is that of the letters, not of the line */ if (l == 1) { var f = made[l][i].Handle; for (int k = 0; k < f->Glyphs.Size; k++) { f->Glyphs.Data[k].AdvanceX *= 1.12f; f->Glyphs.Data[k].X1 *= 1.12f; f->Glyphs.Data[k].X0 *= 1.12f; } made[l][i].BuildLookupTable(); } } bool madeUp = false; byte* p0 = null; int tw0 = 0, th0 = 0; io.Fonts.GetTexDataAsRGBA32(0, &p0, &tw0, &th0); int tw = tw0, th = th0; var px = new Span<byte>(p0, tw * th * 4).ToArray();
    Vector4 Tex(Vector2 u) { float x = Math.Clamp(u.X * tw - .5f, 0, tw - 1.01f), y = Math.Clamp(u.Y * th - .5f, 0, th - 1.01f); int x0 = (int)x, y0 = (int)y; float fx = x - x0, fy = y - y0; float A(int i, int j) => px[((y0 + j) * tw + x0 + i) * 4 + 3] / 255f; return new(1, 1, 1, (A(0, 0) * (1 - fx) + A(1, 0) * fx) * (1 - fy) + (A(0, 1) * (1 - fx) + A(1, 1) * fx) * fy); }

    FakeHost h = null!; KithGame g = null!; long now = 1790000000; string name = ""; UiTrace trace = null!;
    void Frame(float dt = 1 / 30f) { io.DeltaTime = dt; trace.Items.Clear(); ImGui.NewFrame(); g.Update(dt); h.Down.Clear(); g.Draw(); ImGui.Render(); }
    void Run(float sec, float dt = 1 / 15f) { for (float t = 0; t < sec; t += dt) Frame(dt); }
    void Point(Vector2 p) => io.AddMousePosEvent(p.X, p.Y);
    void ClickAt(Vector2 p) { Point(p); Frame(); Frame(); io.AddMouseButtonEvent(0, true); Frame(); io.AddMouseButtonEvent(0, false); Frame(); }


    void Fresh(Vector2 size, float scale)
    {
        g?.Dispose(); io.DisplaySize = size; Point(new(-9, -9)); h = new FakeHost { Size = size, Fonts = fonts, Cut = madeUp ? (l, px) => { var c = Theme.Cuts[(int)l]; int i = Array.IndexOf(c, px); return made[(int)l][i < 0 ? Theme.Cut(l, px) : i]; } : null, Territory = 148, PlayerPos = new(10, FakeHost.H(10, 10), 10) }; g = new KithGame(h, new Settings { AutoJoin = false, UiScale = scale, BoldKith = false }, Directory.CreateTempSubdirectory().FullName, 1) { TimeSource = () => now }; g.Hud.Ui.Trace = trace = new UiTrace(); g.Enter();
    }
    string[] longNames = ["Wigglesworth III", "Mmmmmmmmwmwmwmwm", "Grand Old Thimble", "Snowdrop of Dawn", "Bartholomew Jnr.", "Quartermaster Po"];
    void Travel(int team = 6, bool longName = false, int level = 12)
    {
        g.Save.Started = true; g.Save.Journey.Chapters.UnionWith([0, 1, 2, 3, 4, 5, 6, 7, 8]); /* the story is told already */ g.Save.Sigils = 1; g.Save.Items["tonic"] = 2; for (int i = 0; i < team; i++) { var k = KithFactory.Create(new[] { 2, 24, 13, 6, 23, 17 }[i], level + i, i + 1, i == 4); if (longName) k.Nickname = longNames[i][..Math.Min(16, longNames[i].Length)]; k.Hp = i == 3 ? 0 : KithFactory.MaxHp(k) * (6 - i) / 6; if (i == 0) k.Status = Status.Blighted; if (i == 1) k.Status = Status.Scorched; g.Save.Team.Add(k); g.Seen(k.Species); g.Save.Befriended.Add(k.Species); } g.RefreshCompanion(); g.Intro = 99; Run(.6f); g.Toasts.Clear();
    }
    Vector3 Around(float turn, float far) { var q = h.PlayerPos + new Vector3(MathF.Sin(h.CamYaw + turn), 0, MathF.Cos(h.CamYaw + turn)) * far; q.Y = FakeHost.H(q.X, q.Z); return q; }
    /// Two against two by default: yours nearer, theirs further off, as the camera would see them.
    Battle Fight(BattleKind kind, int species, int level, float turn = -.05f, float far = 6.5f, int foes = 2, int bench = 0, int mine = 2)
    {
        var foe = Enumerable.Range(0, foes + bench).Select(i => KithFactory.Create(1 + (species - 1 + i * 6) % GameData.AllSpecies.Count, level, 9 + i)).ToList(); if (kind == BattleKind.Elder) { foe[0].Elder = true; foe[0].Hp = KithFactory.MaxHp(foe[0]); } g.Wild.Clear(); g.Sights.Clear();
        var b = new Battle(g) { Kind = kind, FoeName = "Hinge-oiler Bertrand", Foes = foe, Engine = new BattleEngine(g.Save.Team, foe, kind is BattleKind.Wild or BattleKind.Elder, 5) { Known = g.Save.Befriended } }; if (kind == BattleKind.Wild) b.Wild = new WildSpawn { Kith = foe[0] };
        for (int i = 0; i < 2; i++) { b.Spots[0][i].Place = Around(.34f - i * 1.05f, 2.9f + i * .3f); b.Spots[1][i].Place = Around(turn - i * .28f, far + i * .4f); } b.Centre = (b.Spots[0][0].Place + b.Spots[1][0].Place) / 2; g.Battle = b; b.Push(b.Engine.Start()); for (int i = 0; i < 400 && !b.Choosing; i++) Frame(.1f); Run(1.2f, .1f); Check(name, b.Choosing, "battle reaches your turn"); return b;
    }
    /// What the server would show in a duel: no engine here, only views.
    Battle Duel() { var b = Fight(BattleKind.Rival, 9, 50, foes: 2, bench: 4); b.Kind = BattleKind.Duel; b.Engine = null; b.Down.Add(4); Run(.3f); return b; }
    void Lights(params string[] keys) { foreach (var l in Lanterns.All) g.Save.Items.Remove(l.Key); foreach (var k in keys.Length > 0 ? keys : Lanterns.All.Select(l => l.Key).ToArray()) g.Save.Items[k] = k == "everlight" ? 1 : 123; }
    void Moves(int who, params string[] m) => g.Save.Team[who].Moves = [.. m];
    void Over(string label) { if (Hot(label) is { } m) Point(m.Mid); Run(.2f); }
    void Views(Battle b, Action<FighterView> f) { foreach (var s in b.All) if (s.On) f(s.V); }
    void Learning(string move) { var k = g.Save.Team[0]; foreach (var m in GameData.GetSpecies(k.Species).Learnset.Select(m => m.MoveKey)) if (k.Moves.Count < 4 && !k.Moves.Contains(m)) k.Moves.Add(m); g.Learning.Add((k, move)); Run(.4f); }
    void Inside(Battle b, Action<object> f) { var e = b.Engine!; var teams = (System.Collections.IEnumerable)typeof(BattleEngine).GetField("teams", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(e)!; foreach (System.Collections.IEnumerable t in teams) { foreach (var o in t) { f(o); break; } break; } b.Spots[0][0].V = e.View(0, 0)!; Run(.6f); }
    void Drain(Battle b, int left) => Inside(b, o => o.GetType().GetField("Sta")!.SetValue(o, left));
    void Ready(Battle b) => Inside(b, o => ((Dictionary<string, int>)o.GetType().GetField("Hold")!.GetValue(o)!).Clear());
    void Knock(Battle b, params int[] who) { foreach (int i in who) { b.Spots[0][i].On = false; b.Spots[0][i].V.Hp = 0; } var e = b.Engine; b.Engine = null; b.Ask(true); b.Engine = e; }
    void LotsOfToasts() { foreach (var t in new[] { "Wigglesworth III reached level 23", "Snowdrop of Dawn forgot The Long Pause and learned Tremendous Whiteout Verse!", "Full up. You sell it on for 30 glimmer.", "Level 23 is the limit until your next sigil.", "Quartermaster Po did not learn Settle the Matter. You can still teach it from the satchel." }) g.Toast(t, Ui.Gold); }
    void Den(int n) { for (int i = 0; i < n; i++) { var k = KithFactory.Create(1 + i % GameData.AllSpecies.Count, 1 + i * 7 % 60, i, i % 31 == 0); if (i % 5 == 0) k.Nickname = longNames[i / 5 % 6][..Math.Min(16, longNames[i / 5 % 6].Length)]; g.Save.Den.Add(k); } }
    void Bag(Page p) { g.Satchel.Show(p); Run(.7f); }
    void People(int n) { g.Net.GetType(); var near = (Dictionary<int, NetPlayer>)typeof(WorldClient).GetField("near", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(g.Net)!; for (int i = 1; i <= n; i++) near[i] = new() { Id = i, Name = i % 2 == 1 ? "Wwwwwwwwwwwwwww Mwwww" : "Mira Vell", HomeWorld = "Adamantoise", CompanionSpecies = i, CompanionLevel = 100, CompanionName = i % 3 == 1 ? "Mmmmmmmmwmwmwmwm" : "", Busy = i == 3 }; typeof(WorldClient).GetProperty("State")!.SetValue(g.Net, NetState.Online); typeof(WorldClient).GetProperty("PlayerCount")!.SetValue(g.Net, n + 1); }
    var other = new NetPlayer { Id = 4, Name = "Wwwwwwwwwwwwwww Mwwww", HomeWorld = "Adamantoise", CompanionSpecies = 5 };

    // The story: every chapter before this one is finished, and one quest has come so far.
    void Tell(int chapter, string quest = "", int step = 0, int count = 0, string side = "", int sideStep = 0)
    {
        var j = g.Save.Journey; j.Chapters.Clear(); j.Finished.Clear(); j.Under.Clear(); j.Counts.Clear(); j.Home = "shroud"; j.Arrived = true; foreach (var c in Story.Chapters) if (c.Number < chapter) j.Chapters.Add(c.Number); g.Save.Sigils = (1 << Math.Max(0, chapter - 1)) - 1;
        foreach (var q in Story.Quests) { if (q.Chapter < chapter) j.Finished.Add(Journey.Id(q)); if (q.Chapter == chapter && !q.Side && quest != "") { if (Journey.Id(q) == quest) break; j.Finished.Add(Journey.Id(q)); } } if (quest != "") { j.Under[quest] = step; if (count > 0) j.Counts[quest] = count; } if (side != "") j.Under[side] = sideStep; g.Tale.Follow("-"); g.Tale.Follow("-"); g.BannerAge = 99; Quiet(.6f);
    }
    void Quiet(float sec) { for (float t = 0; t < sec; t += .1f) { Frame(.1f); g.Talk = null; } g.Toasts.Clear(); g.Banner = ""; g.BannerAge = 99; }
    Area Longest(uint zone) => Areas.In(zone).MaxBy(a => a.Key.Length)!;
    /// Stands in an area that has just been walked into.
    void Walk(uint zone, Area a, bool again) { h.Territory = zone; h.PlayerPos = new(a.X, FakeHost.H(a.X, a.Z), a.Z); if (again) g.Save.Journey.Areas.Add(a.Id); for (int i = 0; i < 120 && !Said(); i++) { Frame(.1f); g.Talk = null; } bool Said() => trace.Items.Any(x => x.Name == "area") && g.Wilds.Here == a && trace.Items.Any(x => x.Kind == "text" && x.Size > 19 && x.Name.StartsWith(a.Key[..6])); Check(name, Said(), "the area says its name"); Run(again ? 1.2f : 2.6f); }
    void City() { h.City = true; h.FieldZone = false; h.Territory = 132; h.Aetheryte = h.PlayerPos + new Vector3(3, 0, 3); Quiet(1.2f); }
    void EndOf(int chapter, bool wait = true) { Tell(chapter); g.Save.Journey.Under.Clear(); foreach (var q in Story.Quests) if (q.Chapter == chapter) g.Save.Journey.Finished.Add(Journey.Id(q)); if (chapter > 0) g.Save.Sigils |= 1 << chapter - 1; for (int i = 0; i < 80 && !trace.Items.Any(x => x.Name == "chapter end"); i++) { if (g.Talk is { Speaker: not "" }) g.NextPage(); Frame(.1f); } Check(name, trace.Items.Any(x => x.Name == "chapter end"), "the end of a chapter is shown"); if (wait) Run(7); }
    void EndTravel(int chapter) { Travel(3); EndOf(chapter); }
    string longQuest = Story.Quests.Where(q => !q.Side && !q.Id.Contains('@')).MaxBy(q => q.Steps.Max(s => s.Tracker.Length))!.Id;

    (string Name, Action Set)[] states =
    [
        ("tracker", () => { Travel(3); h.Places = [new("Treespeak", "Treespeak", 300, -200, false), new("Bentbranch Meadows", "Bentbranch Meadows", 160, 120, true)]; Tell(0, "p-light", 4); h.CamYaw = .7f; Run(.6f); Check(name, trace.Items.Any(i => i.Kind == "text" && i.Name.EndsWith(" yalms")), "the way still to go is shown"); }),
        ("trackercount", () => { Travel(3); Tell(1, "c1-ring", 1, 2); h.Territory = 154; Quiet(1.5f); Run(.3f); Check(name, trace.Items.Any(i => i.Kind == "text" && i.Name == "2 of 3"), "the count is shown"); }),
        ("trackerlong", () => { Travel(6, true); var q = Story.Quests.First(q => q.Id == longQuest); Tell(q.Chapter, longQuest, Array.FindIndex(q.Steps, s => s.Tracker == q.Steps.MaxBy(x => x.Tracker.Length)!.Tracker)); LotsOfToasts(); Run(.6f); }),
        ("trackerchat", () => { Travel(6, true); Tell(1, "c1-ring", 1, 2); h.ChatRect = new(h.Size.X - 520, 20, h.Size.X - 20, 420); LotsOfToasts(); Run(.6f); foreach (var i in trace.Items) if (i.Kind == "panel" && i.Layer != Ui.World && i.Alpha > .2f) Check(name, !(i.B.X < h.ChatRect.Z && h.ChatRect.X < i.B.Max.X && i.B.Y < h.ChatRect.W && h.ChatRect.Y < i.B.Max.Y), $"{i.Name} covers the chat"); }),
        ("talkchat", () => { Travel(6, true); h.ChatRect = new(10, h.Size.Y - 330, 560, h.Size.Y - 20); g.Say("Tallow", null, null, "This is the Lee, the sheltered side of things. Picture a hill: one side gets the wind, and the other is where everybody has lunch."); g.Talk!.Age = 99; Run(.4f); foreach (var i in trace.Items) if (i.Kind == "panel" && i.Layer != Ui.World && h.Size.X > 1300) Check(name, !(i.B.X < h.ChatRect.Z && h.ChatRect.X < i.B.Max.X && i.B.Y < h.ChatRect.W && h.ChatRect.Y < i.B.Max.Y), $"{i.Name} covers the chat"); }),
        ("folk", () => { Travel(3); Tell(1, "c1-hearth", 3); g.Tale.Clear(); Run(.2f); var l = (List<Folk>)g.Tale.People; foreach (var (id, off, far, nx) in new[] { ("hodge", -.45f, 7f, false), ("pace", .4f, 9f, true) }) { var p = Story.People.First(x => x.Id == id); var a = new Actor { Model = p.Model, Pos = Around(off, far) }; l.Add(new Folk { P = p, A = a, Next = nx, Offers = !nx }); } for (int i = 0; i < 3; i++) Frame(); }),
        ("area", () => { Travel(3); Tell(2, "c2-east", 0); Walk(152, Longest(152), false); }),
        ("areafirst", () => { Travel(3); Tell(0, "p-carter", 0); Walk(140, Longest(140), false); }),
        ("areastrong", () => { Travel(3); Tell(0, "p-carter", 0); Walk(155, Longest(155), false); Check(name, trace.Items.Any(i => i.Kind == "text" && i.Name.StartsWith("They're big")), "an area ahead of the story says so"); }),
        ("areaagain", () => { Travel(3); Tell(2, "c2-east", 0); Walk(140, Longest(140), true); }),
        ("chapterend", () => EndTravel(1)),
        ("chapterendfirst", () => EndTravel(0)),
        ("chapterendride", () => EndTravel(4)),
        ("chapterendteleport", () => EndTravel(6)),
        ("chapterendlast", () => EndTravel(8)),
        ("hub", () => { Travel(3); Tell(1, "c1-ring", 1, 2); City(); Run(.5f); Check(name, trace.Items.Any(i => i.Name == "Den") && trace.Items.Any(i => i.Name == "Shop"), "a city offers rest, shop and den"); }),
        ("checkpoint", () => { Travel(3); Tell(1, "c1-ring", 1, 2); h.Aetheryte = h.PlayerPos + new Vector3(3, 0, 3); Quiet(1.2f); Run(.5f); Check(name, trace.Items.Any(i => i.Name == "This place will remember you"), "a new checkpoint says so"); }),
        ("capped", () => { Travel(6, true, 16); foreach (var k in g.Save.Team) { k.Status = Status.None; k.Level = 16; k.Hp = KithFactory.MaxHp(k); } Tell(1, "c1-ring", 1, 2); Run(.4f); }),
        ("bagcapped", () => { Travel(6, true, 16); foreach (var k in g.Save.Team) { k.Status = Status.None; k.Level = 16; } Tell(1, "c1-ring", 1, 2); Bag(Page.Team); Check(name, trace.Items.Any(i => i.Kind == "text" && i.Name == Journal.Waiting), "a kith at the limit says what it waits for"); }),
        ("bagjournal", () => { Travel(); Tell(1, "c1-score", 1, 0, "c1s-leak", 1); Bag(Page.Journal); }),
        ("bagjournalnew", () => { Travel(1); Tell(0, "p-light", 2); Bag(Page.Journal); foreach (var c in Story.Chapters.Where(c => c.Number > 0)) Check(name, !trace.Items.Any(i => i.Kind == "text" && i.Name == c.Name), $"chapter {c.Number} is told too early"); }),
        ("bagjournallong", () => { Travel(6, true); var q = Story.Quests.First(q => q.Id == longQuest); Tell(q.Chapter, longQuest, q.Steps.Length - 1, 0, Story.Quests.FirstOrDefault(x => x.Side && x.Chapter == q.Chapter)?.Id ?? "", 1); Bag(Page.Journal); }),
        ("bagjournalback", () => { Travel(); Tell(5, "c5-elder", 0); Bag(Page.Journal); if (Hot("chapter 4") is { } m) ClickAt(m.Mid); Run(.2f); }),
        ("bagjournalover", () => { Travel(); Tell(9); g.Save.Sigils = 0xFF; Bag(Page.Journal); }),
        ("baghub", () => { Travel(); City(); Bag(Page.Shop); }),

        ("title", () => Run(2f)),
        ("guide", () => { for (int i = 0; i < 200 && g.Talk is null; i++) Frame(.1f); g.Talk!.Age = 99; Run(.4f); }),
        ("starters", () => { for (int i = 0; i < 200 && g.Talk is null; i++) Frame(.1f); g.Talk = null; g.Guide!.Hidden = false; h.CamPitch = .3f; for (int i = 0; i < 3; i++) { var k = KithFactory.Create(1 + i * 3, 5, i); g.Starters.Add((new Actor { Model = k.Species, Pos = Around((i - 1) * .7f, 2.2f) }, k)); } Run(1); }),
        ("roam", () => { Travel(6, true); Run(.5f); }),
        ("wilds", () => { Travel(); h.PlayerPos += new Vector3(30, 0, 30); for (int i = 0; i < 90 && g.Wild.Count < 3; i++) { h.PlayerPos += new Vector3(1, 0, 0); h.PlayerPos = h.PlayerPos with { Y = FakeHost.H(h.PlayerPos.X, h.PlayerPos.Z) }; Frame(.1f); } int n = 0; foreach (var w in g.Wild.Take(5)) { w.A.Pos = w.A.Home = w.Goal = Around(-.8f + n * .42f, 4 + n * 2.5f); w.A.NextGround = 0; if (n++ % 2 == 0) g.Seen(w.Spawn.Kith.Species); } g.Banner = ""; g.BannerAge = 99; Run(.5f); }),
        ("banner", () => { Travel(); g.BannerAge = 99; g.Announce("Coerthas Central Highlands", "Wild kith, levels 35-42"); Run(1.2f); }),
        ("toasts", () => { Travel(); LotsOfToasts(); Run(.6f); }),
        ("wornout", () => { Travel(); foreach (var k in g.Save.Team) k.Hp = 0; g.Save.Items["paper"] = 0; g.BannerAge = 99; Run(.3f); }),
        ("battle", () => { Travel(); Lights("paper", "glass"); Fight(BattleKind.Wild, 34, 13); }),
        ("battleone", () => { Travel(1); Lights("paper"); Fight(BattleKind.Wild, 34, 13, foes: 1); }),
        ("battleonetwo", () => { Travel(); Fight(BattleKind.Wild, 34, 13, foes: 1); }),
        ("battletwoone", () => { Travel(1); Fight(BattleKind.Wild, 34, 13, foes: 2); }),
        ("battlehover", () => { Travel(6, false, 40); Moves(0, "em1p", "em2p", "em4p", "em4m"); Fight(BattleKind.Wild, 34, 30); Over("move 1"); }),
        ("battleboth", () => { Travel(6, false, 40); Moves(0, "x24", "x26", "gl2m", "lu2p"); Fight(BattleKind.Wild, 34, 40); Over("move 1"); }),
        ("battlesecond", () => { Travel(6, true); Fight(BattleKind.Wild, 34, 13); g.Choose(0); if (g.Battle!.Menu == BattleMenu.Aim) g.Choose(1); Run(.3f); Check(name, g.Battle!.Slot == 1, "the second kith is asked next"); }),
        ("battleaim", () => { Travel(6, true, 30); Fight(BattleKind.Wild, 34, 30); g.Choose(0); Run(.3f); Check(name, g.Battle!.Menu == BattleMenu.Aim, "a move at one of two asks who"); }),
        ("battleaimhover", () => { Travel(6, true, 60); Fight(BattleKind.Wild, 34, 13); g.Choose(0); Run(.3f); Over("aim 2"); }),
        ("battleoverexert", () => { Travel(6, false, 40); Moves(0, "em1p", "em2p", "em1m", "ems"); var b = Fight(BattleKind.Wild, 34, 30); Ready(b); Drain(b, 5); Over("move 2"); }),
        ("battleteamup", () =>
        {
            Travel(6, false, 40); var lit = GameData.Moves.Values.First(m => m.TeamUp is not null && m.Power > 0); var idle = GameData.Moves.Values.First(m => m.TeamUp is { } t && t.With != lit.TeamUp!.With); g.Save.Team[1] = KithFactory.Create(GameData.AllSpecies.First(s => s.Primary == lit.TeamUp!.With && s.Secondary == Element.None).No, 40, 3); Moves(0, lit.Key, idle.Key, "bump", "hum"); Ready(Fight(BattleKind.Wild, 34, 30)); Run(.3f);
            Check(name, trace.Items.Count(i => i.Kind == "text" && i.Name.Contains(" joins in, +")) == 1 && trace.Items.Count(i => i.Kind == "text" && Regex.IsMatch(i.Name, @"^\+\d+ beside ")) == 1, "a team-up is lit when it counts, quiet when it doesn't, and missing where there is none");
        }),
        ("battlespent", () => { Travel(6, true, 40); var b = Fight(BattleKind.Rival, 2, 13, bench: 1); b.Spots[0][0].V.Spent = true; b.Spots[0][0].V.Stamina = 3; Run(.6f); }),
        ("battlelocked", () => { Travel(6, true, 60); Moves(0, "x19", "gl4m", "gls", "x26"); var b = Fight(BattleKind.Rival, 2, 13); b.Spots[0][0].V.Holds = [0, 2, 1, 1]; Run(.3f); }),
        ("battleteam", () => { Travel(6, true); Fight(BattleKind.Wild, 9, 13); g.Choose(6); Run(.3f); }),
        ("battleitems", () => { Travel(6, true); g.Save.Items["starbell"] = 2; var b = Fight(BattleKind.Wild, 9, 13); b.Spots[0][0].V.Conditions = [new() { Status = Status.Scorched, Turns = 2 }, new() { Status = Status.Blighted, Turns = 3 }]; b.Spots[0][0].V.Stamina = 9; g.Choose(7); Run(.3f); }),
        ("battleitemaim", () => { Travel(6, true); g.Save.Team[0].Hp /= 2; Fight(BattleKind.Wild, 9, 13); g.Choose(7); g.Choose(0); Run(.3f); }),
        ("battlelanterns", () => { Travel(); Lights(); Fight(BattleKind.Wild, 9, 13); g.Choose(5); Run(.3f); Check(name, Hot("lantern 7") is not null && Hot("more lanterns") is not null, "nine lanterns take two pages"); }),
        ("battlelanterns2", () => { Travel(); Lights(); Fight(BattleKind.Wild, 9, 13); g.Choose(5); g.Choose(7); Run(.3f); Check(name, trace.Items.Any(i => i.Kind == "text" && i.Name == "Everlight"), "the ninth is on the second"); }),
        ("battlelanterns8", () => { Travel(); Lights(Lanterns.All.Take(8).Select(l => l.Key).ToArray()); Fight(BattleKind.Wild, 9, 13); g.Choose(5); Run(.3f); Check(name, Hot("lantern 8") is not null, "eight fit on one page"); }),
        ("battlechip", () => { Travel(6, true); var b = Fight(BattleKind.Wild, 9, 13); b.Spots[1][0].V.Conditions = [new() { Status = Status.Scorched, Turns = 2 }]; b.Spots[1][0].V.Steps[1] = 2; Run(.4f); Over("about Scorched 2"); Check(name, trace.Items.Any(i => i.Kind == "text" && i.Name.StartsWith("Scorched: Loses")), "a mark says what it does"); }),
        ("battlelanternsfew", () => { Travel(); Lights("paper", "glass"); Fight(BattleKind.Wild, 9, 13, foes: 1); g.Choose(5); Run(.3f); }),
        ("battlelanternaim", () => { Travel(); Lights("paper", "glass"); Fight(BattleKind.Wild, 9, 13); g.Choose(5); g.Choose(0); Run(.3f); }),
        ("battlelanternstrong", () => { Travel(); Lights("paper"); Fight(BattleKind.Wild, 9, 60); }),
        ("battleswap", () => { Travel(6, true); var b = Fight(BattleKind.Wild, 9, 13); Knock(b, 0); Run(.3f); }),
        ("battleswaptwo", () => { Travel(6, true); var b = Fight(BattleKind.Wild, 9, 13); Knock(b, 0, 1); Run(.3f); }),
        ("battletrait", () => { Travel(); var b = Fight(BattleKind.Elder, 9, 14, foes: 1); foreach (var s in b.All) if (s.On) { s.TraitName = "Threshold of Dawn"; s.TraitAge = .3f; } Run(.1f); }),
        ("battlestats", () => { Travel(6, true); var b = Fight(BattleKind.Wild, 24, 14); Views(b, v => { v.Steps = [0, -8, 3, 8, -2, 0, 1]; v.Conditions = [new() { Status = Status.Sheltered, Turns = 3 }, new() { Status = Status.Unmoored, Turns = 12 }]; }); LotsOfToasts(); Run(.6f); }),
        .. Enum.GetValues<Status>().Where(s => s is not (Status.None or Status.Slowed)).Chunk(4).Select((c, n) => ($"battlecond{n}", (Action)(() => { Travel(); var b = Fight(BattleKind.Wild, 24, 14); int i = 0; Views(b, v => { v.Conditions = [new() { Status = c[i % c.Length], Turns = 3 }, new() { Status = c[(i + 1) % c.Length], Turns = 1 }]; v.Steps[1 + i++] = 2; }); Run(.5f); }))),
        ("battlebusy", () => { Travel(); var b = Fight(BattleKind.Wild, 9, 14); b.Choosing = false; b.Wait = 9; b.Line = "Snowdrop of Dawn uses Tremendous Whiteout Verse, and the wild Thunderquill is hurt by the effort of it!"; b.LineAge = 1; g.Stage.Float(b.Foe.Mid, "148!", Ui.Gold, 46); Run(.3f); }),
        ("battleleft", () => { Travel(); Fight(BattleKind.Wild, 9, 14, 1.0f, 4); }),
        ("battleright", () => { Travel(); Fight(BattleKind.Wild, 9, 14, -1.0f, 4); LotsOfToasts(); Run(.6f); }),
        ("battlebehind", () => { Travel(); Fight(BattleKind.Wild, 9, 14, 3.1f, 12); }),
        ("battlenear", () => { Travel(); h.CamDist = 2.5f; h.CamPitch = .1f; Fight(BattleKind.Elder, 9, 14, 0, 2.6f, foes: 1); Run(.2f); }),
        ("battlecrowd", () => { Travel(6, true); var b = Fight(BattleKind.Wild, 9, 14); foreach (var s in b.All) { s.Place = Around(0, 5); g.Stage.Warp(s.A, s.Place); } Run(.6f); }),
        ("battleturning", () => { Travel(6, true); var b = Fight(BattleKind.Wild, 9, 14); for (int i = 0; i < 60; i++) { h.CamYaw += .11f; Frame(); if (i % 4 == 0) Inspect(); } }),
        ("duel", () => { Travel(6, true); Duel(); Over("move 1"); }),
        ("duelwait", () => { Travel(6, true); var b = Duel(); b.Choosing = false; b.Waiting = true; b.Line = "Waiting for Hinge-oiler Bertrand..."; b.LineAge = 1; Run(.4f); Check(name, Hot("Change my mind") is not null, "a duel choice can be taken back while waiting"); }),
        ("duelaim", () => { Travel(6, true); Duel(); g.Choose(0); Run(.3f); }),
        ("duelteam", () => { Travel(6, true); Duel(); g.Choose(6); Run(.3f); }),
        ("duelswap", () => { Travel(6, true); var b = Duel(); Knock(b, 0); Run(.3f); }),
        ("learn", () => { Travel(6, true); LotsOfToasts(); Learning("x19"); }),
        ("invite", () => { Travel(); g.Invitation = (1, other, InviteKind.Duel); Run(.3f); }),
        ("invitebag", () => { Travel(); Bag(Page.Team); g.Invitation = (1, other, InviteKind.Trade); Run(.3f); }),
        ("bagteam", () => { Travel(6, true, 60); var k = g.Save.Team[0]; k.Lantern = "kindred"; k.BondedAt = "Coerthas Central Highlands"; k.BondedBy = "Wwwwwwwwwwwwwww Mwwww"; k.Training = [252, 6, 0, 252, 0, 0, 0]; k.Talents = [31, 24, 16, 8, 0, 30, 12]; Bag(Page.Team); }),
        ("bagteach", () => { Travel(6, true, 70); Bag(Page.Team); if (Hot("change move 2") is { } m) ClickAt(m.Mid); Run(.2f); }),
        ("bagname", () => { Travel(6, true); Bag(Page.Team); if (Hot("Rename") is { } m) ClickAt(m.Mid); Run(.2f); }),
        ("bagden", () => { Travel(); Den(130); Bag(Page.Den); }),
        ("bagdenempty", () => { Travel(1); Bag(Page.Den); }),
        ("bagbook", () => { Travel(); for (int i = 1; i <= GameData.AllSpecies.Count; i++) { if (i % 7 != 0) g.Seen(i); if (i % 3 == 0) g.Save.Befriended.Add(i); } Bag(Page.Book); if (Hot("species 6") is { } m) ClickAt(m.Mid); }),
        ("bagbookmany", () => { Travel(); int no = GameData.AllSpecies.First(s => s.Name == "Umbrimoth").No; g.Seen(no); g.Save.Befriended.Add(no); Bag(Page.Book); if (Hot("Next") is { } m) ClickAt(m.Mid); if (Hot($"species {no}") is { } u) ClickAt(u.Mid); Run(.2f); var low = Zones.WhereFound(GameData.GetSpecies(no)).Where(z => z.Name != "").MinBy(z => z.MinLevel)!; Check(name, trace.Items.Any(i => i.Kind == "text" && i.Name == low.Name) && trace.Items.Any(i => i.Kind == "text" && i.Name.StartsWith("and ")), "the lowest zone comes first, and the rest are counted"); }),
        ("bagroads", () => { Travel(); Bag(Page.Roads); }),
        ("bagroadsfar", () => { Travel(6, false, 70); for (int i = 1; i <= GameData.AllSpecies.Count; i++) if (i % 4 != 0) g.Seen(i); g.Save.Sigils = 0x7F; Bag(Page.Roads); if (trace.Items.LastOrDefault(i => i.Kind == "hot" && i.Name.StartsWith("road ")) is { Name.Length: > 0 } z) ClickAt(z.B.Mid); Run(.2f); }),
        ("bagkeepers", () => { Travel(); People(9); Bag(Page.Keepers); }),
        ("bagalone", () => { Travel(); Bag(Page.Keepers); }),
        ("bagpoor", () => { Travel(); Lights("paper"); g.Save.Glimmer = 65; h.City = true; h.Aetheryte = h.PlayerPos + new Vector3(3, 0, 3); Run(1); Bag(Page.Shop); }),
        ("bagfull", () => { Travel(); g.Save.Sigils = 0xFF; g.Save.Glimmer = 9999999; foreach (var l in Lanterns.All) g.Save.Items[l.Key] = Lanterns.All.ToList().IndexOf(l) % 2 == 0 ? 999 : 12; h.City = true; h.Aetheryte = h.PlayerPos + new Vector3(3, 0, 3); Run(1); Bag(Page.Shop); }),
        ("baghelp", () => { Travel(); Bag(Page.Help); }),
        ("bagglossary", () => { Travel(); Bag(Page.Help); if (Hot("Next: conditions and stats") is { } m) ClickAt(m.Mid); Run(.2f); foreach (var c in Enum.GetValues<Status>()) if (c is not (Status.None or Status.Slowed)) Check(name, trace.Items.Any(i => i.Kind == "text" && i.Name == Ui.StatusWord(c)), $"{c} is explained in full"); foreach (var c in Enum.GetValues<Stat>()) Check(name, trace.Items.Any(i => i.Kind == "text" && i.Name == Ui.StatWord(c)), $"{c} is explained in full"); }),
        ("bagshop", () => { Travel(); h.City = true; h.Aetheryte = h.PlayerPos + new Vector3(3, 0, 3); Run(1); Bag(Page.Shop); }),
        ("bagitems", () => { Travel(); Bag(Page.Shop); LotsOfToasts(); Run(.3f); }),
        ("bagsettings", () => { Travel(); Bag(Page.Settings); if (Hot("Interface size") is { } m) { Point(m.Mid); Frame(); Frame(); io.AddMouseButtonEvent(0, true); Frame(); for (int i = 0; i < 12; i++) { Point(m.Mid + new Vector2(i * 9, 0)); Frame(); } } }),
        ("bagmeadow", () => { Travel(); h.Drawing = "Drawing inside FFXIV's frame"; h.Card = 12.6; g.Cfg.InWorld = false; Bag(Page.Settings); Check(name, trace.Items.Any(i => i.Kind == "text" && i.Name.EndsWith("Graphics card: 12.6 ms")), "the card's time is shown"); }),
        ("trade", () => { Travel(6, true); Den(40); g.Trade = new TradeState { With = other, Mine = g.Save.Team[2], Theirs = KithFactory.Create(23, 100, 3, true), TheyReady = true }; g.Trade.Theirs.Nickname = "Mmmmmmmmwmwmwmwm"; Bag(Page.Trade); }),
        ("tradeempty", () => { Travel(); g.Trade = new TradeState { With = other }; Bag(Page.Trade); }),
    ];
    Box? Hot(string label) { foreach (var i in trace.Items) if (i.Kind == "hot" && i.Name == label) return i.B; if (label != "") Fail(name, $"nothing to click called {label}"); return null; }

    void Inspect()
    {
        var scr = new Box(0, 0, h.Size.X, h.Size.Y); bool In(Box b, Box o, float t = 1.5f) => b.X >= o.X - t && b.Y >= o.Y - t && b.Max.X <= o.Max.X + t && b.Max.Y <= o.Max.Y + t; bool Meet(Box a, Box b, float t = 1.5f) => a.X < b.Max.X - t && b.X < a.Max.X - t && a.Y < b.Max.Y - t && b.Y < a.Max.Y - t; string R(Box b) => $"[{b.X:0},{b.Y:0} {b.W:0}x{b.H:0}]";
        var all = trace.Items.Where(i => i.Alpha > .2f).ToList(); if (g.Satchel.Open) all.RemoveAll(i => i.Layer < Ui.Bag); if (all.Any(i => i.Layer == Ui.Cover)) all.RemoveAll(i => i.Layer < Ui.Cover); var solid = all.Where(i => i.Kind is "panel" && i.Layer != Ui.World).ToList(); var hot = all.Where(i => i.Kind == "hot").ToList(); var text = all.Where(i => i.Kind == "text").ToList();
        foreach (var i in text) Check(name, !Regex.IsMatch(i.Name, @"\b(uses left|trust|oil|kindle|critical|guard)\b", RegexOptions.IgnoreCase), $"words from the old rules: {i.Name}"); foreach (var i in hot) Check(name, In(i.B, scr), $"click area {i.Name} is off the screen"); foreach (var i in solid) Check(name, In(i.B, scr), $"panel {i.Name} is off the screen {R(i.B)}"); foreach (var i in text) { Check(name, In(i.B, scr), $"words off the screen: {i.Name}"); Check(name, i.Size >= 13.9f || i.Layer == Ui.World, $"tiny words ({i.Size:0.0}): {i.Name}"); }
        bool Same(int a, int b) => a == b || !g.Satchel.Open && a is not (Ui.World or Ui.Cover) && b is not (Ui.World or Ui.Cover);
        for (int a = 0; a < solid.Count; a++) for (int b = a + 1; b < solid.Count; b++) if (Same(solid[a].Layer, solid[b].Layer) && Meet(solid[a].B, solid[b].B) && !In(solid[a].B, solid[b].B) && !In(solid[b].B, solid[a].B)) Check(name, false, $"panels overlap: {solid[a].Name} {R(solid[a].B)} and {solid[b].Name} {R(solid[b].B)}"); else checks++;
        for (int a = 0; a < hot.Count; a++) for (int b = a + 1; b < hot.Count; b++) if (hot[a].Layer == hot[b].Layer && Meet(hot[a].B, hot[b].B) && !In(hot[a].B, hot[b].B) && !In(hot[b].B, hot[a].B)) Check(name, false, $"click areas overlap: {hot[a].Name} and {hot[b].Name}");
        foreach (var t in text) if (t.Layer != Ui.World) foreach (var s in solid.Concat(hot)) if (Same(t.Layer, s.Layer) && Meet(t.B, s.B, 3) && !In(t.B, s.B, 2.5f)) { bool tall = t.B.X >= s.B.X - 2 && t.B.Max.X <= s.B.Max.X + 2; Check(name, false, $"words cross the edge of {s.Name}{(tall ? " (up or down)" : "")}: {t.Name}"); }
        foreach (var c in solid) if (c.Name.StartsWith("chip ")) foreach (var t in text) if (Same(t.Layer, c.Layer) && "chip " + t.Name != c.Name && Meet(t.B, c.B, 2)) Check(name, false, $"{c.Name} covers {t.Name}");
        Box Core(Box b) => new(b.X + 1, b.Y + b.H * .2f, b.W - 2, b.H * .6f); for (int a = 0; a < text.Count; a++) for (int b = a + 1; b < text.Count; b++) if (text[a].Layer != Ui.World && text[b].Layer != Ui.World && Same(text[a].Layer, text[b].Layer) && Meet(Core(text[a].B), Core(text[b].B), .5f)) Check(name, false, $"words on top of words: {text[a].Name} | {text[b].Name}");
    }
    /// Every plate stands nearer to its own kith than to anyone across, yours never above their heads, and none on the player's head.
    void Owned()
    {
        Box Of(Spot q) => new(q.A.Frame.Min.X, q.A.Frame.Min.Y, q.A.Frame.Max.X - q.A.Frame.Min.X, q.A.Frame.Max.Y - q.A.Frame.Min.Y); float Apart(Box a, Box b) => new Vector2(MathF.Max(0, MathF.Max(a.X - b.Max.X, b.X - a.Max.X)), MathF.Max(0, MathF.Max(a.Y - b.Max.Y, b.Y - a.Max.Y))).Length(); g.Stage.Project(h.PlayerPos + new Vector3(0, 1.7f, 0), out var head);
        for (int side = 0; side < 2; side++) for (int i = 0; i < 2; i++) { var q = g.Battle!.Spots[side][i]; if (!q.On || trace.Items.FirstOrDefault(t => t.Name == $"plate {side}{i}") is not { Kind: "panel" } pl) continue; var own = Of(q); foreach (var o in g.Battle.Spots[1 - side]) if (o.On && Apart(own, Of(o)) > 4) Check(name, Apart(pl.B, own) <= Apart(pl.B, Of(o)) + 6, $"plate {side}{i} stands nearer to somebody else"); if (side == 0) Check(name, pl.B.Max.Y > own.Mid.Y || pl.B.Max.Y > trace.Items.First(t => t.Name == "message").B.Y - 60, $"plate {side}{i} is above its kith"); Check(name, !pl.B.Has(head), $"plate {side}{i} covers the player's head"); }
    }
    void Picture()
    {
        var dd = ImGui.GetDrawData(); var r = new Raster((int)h.Size.X, (int)h.Size.Y); int hz = r.H * 45 / 100; r.Fill((x, y) => y < hz ? Vector3.Lerp(new(.55f, .76f, .96f), new(.93f, .96f, 1), y / (float)hz) : Vector3.Lerp(new(.97f, .98f, 1), new(.80f, .86f, .93f), (y - hz) / (float)(r.H - hz)) - new Vector3((x / 60 + y / 60) % 2 * .02f)); // glaring sky over snow: the hardest place to read words
        // You. Kith are cut away where a character stands in front of them, so without somebody in the gap it looks as if a white ball hid them.
        foreach (var b in h.Bodies) if (g.Stage.Project(b.A, out var p0a) && g.Stage.Project(b.B, out var p1a) && g.Stage.Project(b.A + new Vector3(0, 1, 0), out var upA)) { float unit = Vector2.Distance(p0a, upA); for (int k = 0; k <= 10; k++) { var at = Vector2.Lerp(p0a, p1a, k / 10f); float rad = unit * (b.Ra + (b.Rb - b.Ra) * k / 10f); for (int q = 0; q < 20; q++) { float t0 = q * MathF.Tau / 20, t1 = t0 + MathF.Tau / 20; uint grey = 0xFF6E6660; r.Tri(at, at + new Vector2(MathF.Cos(t0), MathF.Sin(t0)) * rad, at + new Vector2(MathF.Cos(t1), MathF.Sin(t1)) * rad, grey, grey, grey); } } }
        for (int n = 0; n < dd.CmdListsCount; n++) { var l = new ImDrawListPtr(dd.CmdLists[n]); for (int c = 0; c < l.CmdBuffer.Size; c++) { var cmd = l.CmdBuffer[c]; for (uint i = 0; i < cmd.ElemCount; i += 3) { var p = l.VtxBuffer[(int)(cmd.VtxOffset + l.IdxBuffer[(int)(cmd.IdxOffset + i)])]; var q = l.VtxBuffer[(int)(cmd.VtxOffset + l.IdxBuffer[(int)(cmd.IdxOffset + i + 1)])]; var s = l.VtxBuffer[(int)(cmd.VtxOffset + l.IdxBuffer[(int)(cmd.IdxOffset + i + 2)])]; bool flat = p.Uv == q.Uv && q.Uv == s.Uv; r.Tri(p.Pos, q.Pos, s.Pos, p.Col, q.Col, s.Col, p.Uv, q.Uv, s.Uv, flat ? null : Tex, cmd.ClipRect); } } }
        r.Save(Path.Combine(outDir, $"ui_{name}.png"));
    }

    foreach (var size in new Vector2[] { new(3440, 1440), new(1920, 1080), new(2560, 1440), new(1280, 800) }) foreach (float scale in new[] { 1f, .8f, 1.3f }) foreach (bool second in new[] { false, true }) foreach (var (n, set) in states)
    {
        if (only != "" && !Regex.IsMatch(n, only) || Environment.GetEnvironmentVariable("FACE") is { Length: > 0 } face && face != (second ? "made" : "plain")) continue; madeUp = second; name = $"{n}_{size.X:0}x{size.Y:0}_{scale:0.0}{(second ? "_made" : "")}"; try { Fresh(size, scale); set(); Inspect(); if (Regex.IsMatch(n, "^(battle|battlehover|battlesecond|battleaim|battleteam|battleteamup|duel)$")) Owned(); if (shot.IsMatch(name)) Picture(); } catch (Exception e) { Fail(name, e.GetType().Name + " " + e.Message + e.StackTrace?.Split('\n').FirstOrDefault(l => l.Contains("Kithlight") || l.Contains("Program"))); } io.AddMouseButtonEvent(0, false); if (ImGui.GetCurrentContext().IsNull) return 1;
    }

    madeUp = false;
    // --- What happens when you press things ---
    bool Whole(Box b, string what, Action reset, Func<bool> did)
    {
        bool ok = true; float e = 3; foreach (var p in new[] { b.Min + new Vector2(e), b.Max - new Vector2(e), new(b.X + e, b.Max.Y - e), new(b.Max.X - e, b.Y + e), b.Mid }) { reset(); ClickAt(p); if (!did()) ok = false; } foreach (var p in new Vector2[] { new(b.X - 3, b.Mid.Y), new(b.Max.X + 3, b.Mid.Y), new(b.Mid.X, b.Y - 3), new(b.Mid.X, b.Max.Y + 3) }) { reset(); ClickAt(p); if (did()) ok = false; } Check(name, ok, $"{what} reacts exactly where it is drawn"); return ok;
    }
    if (only == "" || only == "press") foreach (var (size, scale) in new[] { (new Vector2(3440, 1440), 1f), (new(1280, 800), 1.3f) })
    {
        name = $"press_{size.X:0}"; Fresh(size, scale); Travel(); Lights("paper", "glass"); foreach (var k in g.Save.Team) KithFactory.Heal(k); var b = Fight(BattleKind.Wild, 9, 13);
        void Turn(BattleMenu menu) { b.Queue.Clear(); b.Wait = 99; b.Ask(false); b.Menu = menu; g.Toasts.Clear(); if (menu == BattleMenu.Aim) { b.Menu = BattleMenu.Moves; g.Choose(0); } Point(new(-9, -9)); Run(.5f); }
        foreach (var i in new[] { 1, 4 }) { Turn(BattleMenu.Moves); var box = Hot($"move {i}")!.Value; Whole(box, $"move card {i}", () => Turn(BattleMenu.Moves), () => b.Menu == BattleMenu.Aim || b.Plan[0] is not null || g.Toasts.Count > 0); }
        Turn(BattleMenu.Moves); Whole(Hot("Swap kith")!.Value, "the swap button", () => Turn(BattleMenu.Moves), () => b.Menu == BattleMenu.Team); Turn(BattleMenu.Team); Whole(Hot("Back")!.Value, "the back button", () => Turn(BattleMenu.Team), () => b.Menu == BattleMenu.Moves);
        Turn(BattleMenu.Aim); Whole(Hot("target 2")!.Value, "a foe's plate while aiming", () => Turn(BattleMenu.Aim), () => b.Plan[0]?.Target == 3); Turn(BattleMenu.Aim); ClickAt(Hot("aim 1")!.Value.Mid); Check(name, b.Plan[0]?.Target == 2 && b.Slot == 1, "aiming from the list settles it and asks the other kith"); Run(.3f);
        foreach (var from in new[] { BattleMenu.Moves, BattleMenu.Lanterns, BattleMenu.Items, BattleMenu.Team }) { Turn(BattleMenu.Aim); g.Choose(0); b.Menu = from; Run(.3f); ClickAt(Hot("change first order")!.Value.Mid); Check(name, b.Slot == 0 && b.Plan[0] is null && b.Menu == BattleMenu.Moves && g.Battle == b, $"the first order can be changed from {from}"); }
        Lights(); g.LanternPage = 0; Turn(BattleMenu.Lanterns); h.Down.Add(GameKey.D8); Frame(); h.Down.Add(GameKey.D2); Frame(); Check(name, b.Menu == BattleMenu.Aim && b.Pending?.Item == "everlight", "the ninth lantern can be picked"); g.Choose(0); Check(name, b.Plan[0] is { Type: ActionType.Lantern, Item: "everlight", Target: 2 }, "and thrown"); g.LanternPage = 0; Turn(BattleMenu.Lanterns); ClickAt(Hot("lantern 2")!.Value.Mid); Check(name, b.Pending?.Item == "glass", "a lantern is what was clicked");
        Turn(BattleMenu.Team); h.Down.Add(GameKey.D9); Frame(); Check(name, b.Menu == BattleMenu.Moves, "9 goes back from the team"); Turn(BattleMenu.Items); h.Down.Add(GameKey.Back); Frame(); Check(name, b.Menu == BattleMenu.Moves, "Esc goes back from the items"); Turn(BattleMenu.Team); b.MustSwap = true; h.Down.Add(GameKey.Back); Frame(); Check(name, b.Menu == BattleMenu.Team, "a forced swap can't be dismissed"); Turn(BattleMenu.Moves); b.Choosing = false; Run(.6f); Check(name, !trace.Items.Any(i => i.Kind == "hot"), "nothing takes the mouse while the round plays out"); g.Battle = null; Run(1);
        h.City = true; h.Aetheryte = h.PlayerPos + new Vector3(3, 0, 3); Run(1); Lights("paper"); g.Save.Items["paper"] = 5; g.Save.Glimmer = 445; Bag(Page.Shop); Box Buy(int i) => trace.Items.First(q => q.Name == $"buy paper {i}").B; int price = Lanterns.Get("paper").Price; foreach (int n in new[] { 0, 1, 2, 0 }) { int had = g.Save.Items["paper"], purse = g.Save.Glimmer, want = Math.Min(purse / price, n == 0 ? 1 : n == 1 ? 10 : 999); ClickAt(Buy(n).Mid); Check(name, g.Save.Items["paper"] == had + want && g.Save.Glimmer == purse - want * price, $"buys {want} with {purse} glimmer"); } g.Satchel.Close(); h.Aetheryte = null; Run(1);

        ClickAt(Hot("Satchel")!.Value.Mid); Run(.5f); Check(name, g.Satchel.Open, "the satchel key opens it"); ClickAt(Hot("Rename")!.Value.Mid); Run(.2f); foreach (var c in "Pip") io.AddInputCharacter(c); Frame(); io.AddKeyEvent(ImGuiKey.Enter, true); Frame(); io.AddKeyEvent(ImGuiKey.Enter, false); Frame(); Check(name, g.Save.Team[0].Nickname == "Pip", $"Enter saves a new name, got [{g.Save.Team[0].Nickname}]"); ClickAt(Hot("Rename")!.Value.Mid); g.Satchel.Back(); Frame(); Check(name, g.Satchel.Open && !trace.Items.Any(i => i.Name == "Save"), "back leaves naming first"); g.Satchel.Back(); Check(name, !g.Satchel.Open, "and then closes the satchel"); Run(.6f);
        Bag(Page.Settings); ClickAt(Hot("Leave Kithlight")!.Value.Mid); Check(name, g.Active, "one press doesn't leave the game"); var sl = Hot("Interface size")!.Value; float before = g.Cfg.UiScale; Point(sl.Mid); Frame(); Frame(); io.AddMouseButtonEvent(0, true); Frame(); Point(new(sl.Max.X + 400, sl.Mid.Y)); Frame(); Frame(); Check(name, g.Cfg.UiScale == before && Hot("Interface size") == sl, "the size slider holds still under the hand"); io.AddMouseButtonEvent(0, false); Frame(); Frame(); Check(name, g.Cfg.UiScale == 1.3f, "and applies when let go"); g.Cfg.UiScale = scale; Frame(); Frame();
        Bag(Page.Settings); foreach (var (t, on, far) in new[] { ("Off", false, 1), ("Far", true, 2), ("Short", true, 0) }) { ClickAt(Hot(t)!.Value.Mid); Check(name, g.Cfg.Meadow == on && g.Cfg.MeadowFar == far, $"the meadow's setting: {t}"); }
        int asked = h.CardAsked; Run(.2f); Check(name, h.CardAsked > asked, "the card is asked while the page is open"); Bag(Page.Team); asked = h.CardAsked; Run(.2f); Check(name, h.CardAsked == asked, "and not on any other page");
        Bag(Page.Settings); g.Invitation = (1, other, InviteKind.Duel); Run(.3f); bool mute = g.Cfg.MuteGameMusic; var ask = Hot("invitation")!.Value; foreach (var t in new[] { new Vector2(.03f, .1f), new(.97f, .1f), new(.5f, .1f) }) ClickAt(ask.Min + (ask.Max - ask.Min) * t); Check(name, g.Satchel.Open && g.Invitation is not null && g.Cfg.MuteGameMusic == mute && g.Satchel.Page == Page.Settings, "a press on an invitation doesn't reach the page beneath"); ClickAt(Hot("Not now")!.Value.Mid); Check(name, g.Invitation is null, "an invitation can be answered over the satchel"); g.Satchel.Close(); Run(.6f);
        g.Trade = new TradeState { With = other }; Bag(Page.Trade); g.Satchel.Close(); g.Trade = null; Run(.6f); Check(name, !g.Satchel.Open && g.Satchel.Page != Page.Trade, "closing a trade closes the satchel for good");
        Told(); Learning("x19"); var keep = Hot("forget 1")!.Value; Bag(Page.Team); ClickAt(keep.Mid); Check(name, g.Learning.Count == 1, "an open satchel shields what lies beneath it"); g.Satchel.Open = true; g.Satchel.Close(); Run(.6f); ClickAt(Hot("forget 1")!.Value.Mid); Check(name, g.Learning.Count == 0 && g.Save.Team[0].Moves[0] == "x19", "a press swaps the move");
    }

    // The story: what its pages and moments do when you press things
    void Told()
    {
        g.Satchel.Open = false; Run(.5f); Tell(1, "c1-score", 1, 0, "c1s-leak", 1); Run(.3f); ClickAt(Hot("tracker")!.Value.Mid); Run(.4f); Check(name, g.Satchel.Open && g.Satchel.Page == Page.Journal, "a press on the tracker opens the journal"); ClickAt(Hot("quest c1s-leak")!.Value.Mid); ClickAt(Hot("Follow")!.Value.Mid); Check(name, g.Tale.Next?.Quest.Id == "c1s-leak", "a side quest can be followed"); ClickAt(Hot("Stop following")!.Value.Mid); Check(name, g.Tale.Next?.Quest.Id == "c1-score", "and let go again");
        ClickAt(Hot("chapter 0")!.Value.Mid); Check(name, trace.Items.Any(i => i.Kind == "hot" && i.Name == "quest p-light"), "a finished chapter can be read again"); Check(name, !trace.Items.Any(i => i.Kind == "hot" && i.Name == "chapter 2"), "a chapter still ahead can't be opened"); g.Satchel.Close(); Run(.6f);
        EndOf(1, false); Run(1); h.Down.Add(GameKey.Interact); Frame(); Frame(); Check(name, Shown(), "the first press only shows all of it"); Run(1); h.Down.Add(GameKey.Interact); Frame(); Frame(); Check(name, !Shown(), "the next one closes it"); bool again = false, twice = false; for (float t = 0; t < 12; t += .1f) { Frame(.1f); g.Talk = null; again |= Shown(); twice |= trace.Items.Any(i => i.Kind == "text" && i.Size > 40 && (i.Name == "Chapter 1 finished" || i.Name == "What the Kiln Kept")); } Check(name, !again, "the end of a chapter comes once"); Check(name, !twice, "and isn't told again by the banners");
        EndOf(4, false); Run(24); Check(name, !Shown(), "it goes by itself"); g.Talk = null; Tell(9); for (int i = 0; i < 400; i++) { if (g.Talk is { Speaker: not "" }) g.Talk = null; Frame(.1f); } foreach (var k in g.Save.Team) KithFactory.Heal(k); g.Toasts.Clear(); bool Shown() => trace.Items.Any(i => i.Name == "chapter end");
    }

    if (only is "" or "cost")
    {
        Console.WriteLine("Cost of the interface alone, 2560x1440:"); foreach (var (n, set) in states.Where(s => s.Name is "roam" or "toasts" or "battle" or "battleaim" or "battlelanterns" or "battleteam" or "bagshop" or "learn" or "bagteam" or "bagden" or "bagbook" or "bagroads" or "trade" or "tracker" or "area" or "bagjournal" or "chapterend"))
        {
            name = n; Fresh(new(2560, 1440), 1); set(); g.Hud.Ui.Trace = null; for (int i = 0; i < 40; i++) { ImGui.NewFrame(); g.Hud.Draw(); ImGui.Render(); } var sw = new Stopwatch(); long mem = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 150; i++) { ImGui.NewFrame(); sw.Start(); g.Hud.Draw(); sw.Stop(); ImGui.Render(); } mem = GC.GetAllocatedBytesForCurrentThread() - mem; double ms = sw.Elapsed.TotalMilliseconds / 150; Console.WriteLine($"  {n,-12} {ms:0.00} ms, {mem / 150 / 1024} KB a frame, {ImGui.GetDrawData().TotalVtxCount} vertices"); Check(n, ms < 4, $"costs {ms:0.00} ms a frame");
        }
    }
    g.Dispose(); Console.WriteLine($"{checks} checks"); Console.WriteLine(fail == 0 ? "ALL PASS" : $"{fail} FAILED"); return fail == 0 ? 0 : 1;
}
