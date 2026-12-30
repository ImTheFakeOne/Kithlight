using System.Diagnostics; using System.Numerics; using System.Text.RegularExpressions; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net; using Kithlight.Game;
// Draws every Kithlight screen at several window sizes and interface sizes, and checks each one for overlaps, clipped words and stray click areas.
//   dotnet run -c Release                      checks only, plus a few pictures
//   SHOT='battle.*3440.*1.0' dotnet run ...    saves the matching pictures to tests/out/ui_*.png  (names look like battle_3440x1440_1.0)
//   FONT=/path/to.ttf                          tries another typeface (the default is a wide one, so it is the hard case)
unsafe
{
    string outDir = Path.GetFullPath("../out"); Directory.CreateDirectory(outDir); int fail = 0, checks = 0; string shotEnv = Environment.GetEnvironmentVariable("SHOT") ?? "^$", only = Environment.GetEnvironmentVariable("ONLY") ?? ""; var shot = new Regex(shotEnv); var seen = new HashSet<string>();
    void Fail(string where, string what) { fail++; if (seen.Add(where.Split('_')[0] + what) && seen.Count < 90) Console.WriteLine($"FAIL {where}: {what}"); }
    void Check(string where, bool ok, string what) { checks++; if (!ok) Fail(where, what); }
    ImGui.CreateContext(); var io = ImGui.GetIO(); io.IniFilename = null; io.DisplaySize = new(1920, 1080); io.BackendFlags |= ImGuiBackendFlags.RendererHasVtxOffset; string ttf = Environment.GetEnvironmentVariable("FONT") ?? "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf";
    var fonts = new[] { io.Fonts.AddFontFromFileTTF(ttf, 20), io.Fonts.AddFontFromFileTTF(ttf, 32), io.Fonts.AddFontFromFileTTF(ttf, 54) }; io.Fonts.Build(); byte* p0 = null; int tw0 = 0, th0 = 0; io.Fonts.GetTexDataAsRGBA32(0, &p0, &tw0, &th0); int tw = tw0, th = th0; var px = new Span<byte>(p0, tw * th * 4).ToArray();
    Vector4 Tex(Vector2 u) { float x = Math.Clamp(u.X * tw - .5f, 0, tw - 1.01f), y = Math.Clamp(u.Y * th - .5f, 0, th - 1.01f); int x0 = (int)x, y0 = (int)y; float fx = x - x0, fy = y - y0; float A(int i, int j) => px[((y0 + j) * tw + x0 + i) * 4 + 3] / 255f; return new(1, 1, 1, (A(0, 0) * (1 - fx) + A(1, 0) * fx) * (1 - fy) + (A(0, 1) * (1 - fx) + A(1, 1) * fx) * fy); }

    FakeHost h = null!; KithGame g = null!; long now = 1790000000; string name = ""; UiTrace trace = null!;
    void Frame(float dt = 1 / 30f) { io.DeltaTime = dt; trace.Items.Clear(); ImGui.NewFrame(); g.Update(dt); h.Down.Clear(); g.Draw(); ImGui.Render(); }
    void Run(float sec, float dt = 1 / 15f) { for (float t = 0; t < sec; t += dt) Frame(dt); }
    void Point(Vector2 p) => io.AddMousePosEvent(p.X, p.Y);
    void ClickAt(Vector2 p) { Point(p); Frame(); Frame(); io.AddMouseButtonEvent(0, true); Frame(); io.AddMouseButtonEvent(0, false); Frame(); }


    void Fresh(Vector2 size, float scale)
    {
        g?.Dispose(); io.DisplaySize = size; Point(new(-9, -9)); h = new FakeHost { Size = size, Fonts = fonts, Territory = 148, PlayerPos = new(10, FakeHost.H(10, 10), 10) }; g = new KithGame(h, new Settings { AutoJoin = false, UiScale = scale, BoldKith = false }, Directory.CreateTempSubdirectory().FullName, 1) { TimeSource = () => now }; g.Hud.Ui.Trace = trace = new UiTrace(); g.Enter();
    }
    string[] longNames = ["Wigglesworth III", "Mmmmmmmmwmwmwmwm", "Grand Old Thimble", "Snowdrop of Dawn", "Bartholomew Jnr.", "Quartermaster Po"];
    void Travel(int team = 6, bool longName = false, int level = 12)
    {
        g.Save.Started = true; g.Save.Sigils = 1; g.Save.Items["tonic"] = 2; for (int i = 0; i < team; i++) { var k = KithFactory.Create(new[] { 2, 24, 13, 6, 23, 17 }[i], level + i, i + 1, i == 4); if (longName) k.Nickname = longNames[i][..Math.Min(16, longNames[i].Length)]; k.Hp = i == 3 ? 0 : KithFactory.MaxHp(k) * (6 - i) / 6; if (i == 0) k.Status = Status.Blighted; if (i == 1) k.Status = Status.Scorched; g.Save.Team.Add(k); g.Seen(k.Species); g.Save.Befriended.Add(k.Species); } g.RefreshCompanion(); g.Intro = 99; Run(.6f); g.Toasts.Clear();
    }
    Vector3 Around(float turn, float far) { var q = h.PlayerPos + new Vector3(MathF.Sin(h.CamYaw + turn), 0, MathF.Cos(h.CamYaw + turn)) * far; q.Y = FakeHost.H(q.X, q.Z); return q; }
    Battle Fight(BattleKind kind, int species, int level, float turn = -.25f, float far = 5.5f, int foes = 1)
    {
        var foe = Enumerable.Range(0, foes).Select(i => KithFactory.Create(species + i, level, 9 + i)).ToList(); g.Wild.Clear(); g.Sights.Clear(); var b = new Battle(g) { Kind = kind, FoeName = "Hinge-oiler Bertrand", Foes = foe, Engine = new BattleEngine(g.Save.Team, foe, kind is BattleKind.Wild or BattleKind.Elder, 5), AllySpot = Around(.12f, 2.6f), FoeSpot = Around(turn, far) };
        b.Ally = new Actor { Model = g.Save.Team[0].Species, Pos = b.AllySpot }; b.Foe = new Actor { Model = species, Pos = b.FoeSpot, Elder = kind == BattleKind.Elder }; if (kind == BattleKind.Elder) foe[0].Elder = true; b.Centre = (b.AllySpot + b.FoeSpot) / 2; if (kind == BattleKind.Wild) b.Wild = new WildSpawn { Kith = foe[0] }; g.Battle = b; b.Push(b.Engine.Start()); b.You = b.Engine.View(0); b.Them = b.Engine.View(1); for (int i = 0; i < 400 && !b.Choosing; i++) Frame(.1f); Run(1.2f, .1f); Check(name, b.Choosing, "battle reaches your turn"); return b;
    }
    void Learning(string move) { var k = g.Save.Team[0]; foreach (var m in GameData.GetSpecies(k.Species).Learnset.Select(m => m.MoveKey)) if (k.Moves.Count < 4 && !k.Moves.Contains(m)) k.Moves.Add(m); g.Learning.Add((k, move)); Run(.4f); }
    void LotsOfToasts() { foreach (var t in new[] { "Wigglesworth III reached level 23", "Snowdrop of Dawn forgot The Long Pause and learned Tremendous Whiteout Verse!", "Full up. You sell it on for 30 glimmer.", "Level 23 is the limit until your next sigil.", "Quartermaster Po did not learn Settle the Matter. You can still teach it from the satchel." }) g.Toast(t, Ui.Gold); }
    void Den(int n) { for (int i = 0; i < n; i++) { var k = KithFactory.Create(1 + i % GameData.AllSpecies.Count, 1 + i * 7 % 60, i, i % 31 == 0); if (i % 5 == 0) k.Nickname = longNames[i / 5 % 6][..Math.Min(16, longNames[i / 5 % 6].Length)]; g.Save.Den.Add(k); } }
    void Bag(Page p) { g.Satchel.Show(p); Run(.7f); }
    void People(int n) { g.Net.GetType(); var near = (Dictionary<int, NetPlayer>)typeof(WorldClient).GetField("near", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(g.Net)!; for (int i = 1; i <= n; i++) near[i] = new() { Id = i, Name = i % 2 == 1 ? "Wwwwwwwwwwwwwww Mwwww" : "Mira Vell", HomeWorld = "Adamantoise", CompanionSpecies = i, CompanionLevel = 100, CompanionName = i % 3 == 1 ? "Mmmmmmmmwmwmwmwm" : "", Busy = i == 3 }; typeof(WorldClient).GetProperty("State")!.SetValue(g.Net, NetState.Online); typeof(WorldClient).GetProperty("PlayerCount")!.SetValue(g.Net, n + 1); }
    var other = new NetPlayer { Id = 4, Name = "Wwwwwwwwwwwwwww Mwwww", HomeWorld = "Adamantoise", CompanionSpecies = 5 };

    var states = new (string Name, Action Set)[]
    {
        ("title", () => Run(2f)),
        ("guide", () => { for (int i = 0; i < 200 && g.Talk is null; i++) Frame(.1f); g.Talk!.Age = 99; Run(.4f); }),
        ("starters", () => { for (int i = 0; i < 200 && g.Talk is null; i++) Frame(.1f); g.Talk = null; g.Guide!.Hidden = false; h.CamPitch = .3f; for (int i = 0; i < 3; i++) { var k = KithFactory.Create(1 + i * 3, 5, i); g.Starters.Add((new Actor { Model = k.Species, Pos = Around((i - 1) * .7f, 2.2f) }, k)); } Run(1); }),
        ("roam", () => { Travel(6, true); Run(.5f); }),
        ("wilds", () => { Travel(); h.PlayerPos += new Vector3(30, 0, 30); for (int i = 0; i < 90 && g.Wild.Count < 3; i++) { h.PlayerPos += new Vector3(1, 0, 0); h.PlayerPos = h.PlayerPos with { Y = FakeHost.H(h.PlayerPos.X, h.PlayerPos.Z) }; Frame(.1f); } int n = 0; foreach (var w in g.Wild.Take(5)) { w.A.Pos = w.A.Home = w.Goal = Around(-.8f + n * .42f, 4 + n * 2.5f); w.A.NextGround = 0; if (n++ % 2 == 0) g.Seen(w.Spawn.Kith.Species); } g.Banner = ""; g.BannerAge = 99; Run(.5f); }),
        ("banner", () => { Travel(); g.BannerAge = 99; g.Announce("Coerthas Central Highlands", "Wild kith, levels 35-42"); Run(1.2f); }),
        ("toasts", () => { Travel(); LotsOfToasts(); Run(.6f); }),
        ("wornout", () => { Travel(); foreach (var k in g.Save.Team) k.Hp = 0; g.Save.Oil = 0; g.BannerAge = 99; Run(.3f); }),
        ("battle", () => { Travel(); Fight(BattleKind.Wild, 34, 13); }),
        ("battlehover", () => { Travel(); Fight(BattleKind.Wild, 34, 13); if (Hot("move 2") is { } m) Point(m.Mid); Run(.2f); }),
        ("battlespent", () => { Travel(); foreach (var m in g.Save.Team[0].Moves.Take(2)) g.Save.Team[0].Spent[m] = 99; Fight(BattleKind.Rival, 2, 13, foes: 3); }),
        ("battleteam", () => { Travel(6, true); Fight(BattleKind.Wild, 9, 13); g.Choose(6); Run(.3f); }),
        ("battleitems", () => { Travel(); Fight(BattleKind.Wild, 9, 13); g.Choose(7); Run(.3f); }),
        ("battleswap", () => { Travel(6, true); var b = Fight(BattleKind.Wild, 9, 13); b.MustSwap = true; b.Menu = 1; b.You.Hp = 0; Run(.3f); }),
        ("battletrait", () => { Travel(); var b = Fight(BattleKind.Elder, 9, 14); b.TraitName = "Immovable"; b.TraitAge = .3f; b.TraitSide = 1; Run(.1f); }),
        ("battletraitown", () => { Travel(); var b = Fight(BattleKind.Wild, 9, 14); b.TraitName = "In No Hurry"; b.TraitAge = .3f; b.TraitSide = 0; Run(.1f); }),
        ("battlestats", () => { Travel(); var b = Fight(BattleKind.Wild, 24, 14); foreach (var v in new[] { b.You, b.Them }) { v.Offence = -4; v.Ward = 3; v.Swift = -2; v.Status = Status.Blighted; } b.Them.Trust = 63; LotsOfToasts(); Run(.3f); }),
        ("battlebusy", () => { Travel(); var b = Fight(BattleKind.Wild, 9, 14); b.Choosing = false; b.Wait = 9; b.Line = "Snowdrop of Dawn uses Tremendous Whiteout Verse, and the wild Thunderquill is hurt by the effort of it!"; b.LineAge = 1; g.Stage.Float(b.Foe.Mid, "148!", Ui.Gold, 46); Run(.3f); }),
        ("battleleft", () => { Travel(); Fight(BattleKind.Wild, 9, 14, 1.0f, 4); }),
        ("battleright", () => { Travel(); Fight(BattleKind.Wild, 9, 14, -1.0f, 4); LotsOfToasts(); Run(.3f); }),
        ("battlebehind", () => { Travel(); Fight(BattleKind.Wild, 9, 14, 3.1f, 12); }),
        ("battlenear", () => { Travel(); h.CamDist = 2.5f; h.CamPitch = .1f; var b = Fight(BattleKind.Elder, 9, 14, 0, 2.6f); b.Foe.Scale = 2.1f; Run(.2f); }),
        ("duel", () => { Travel(6, true); var b = Fight(BattleKind.Rival, 9, 50, foes: 6); b.Kind = BattleKind.Duel; b.Down.Add(2); Run(.2f); }),
        ("learn", () => { Travel(6, true); LotsOfToasts(); Learning("x19"); }),
        ("invite", () => { Travel(); g.Invitation = (1, other, InviteKind.Duel); Run(.3f); }),
        ("invitebag", () => { Travel(); Bag(Page.Team); g.Invitation = (1, other, InviteKind.Trade); Run(.3f); }),
        ("bagteam", () => { Travel(6, true); Bag(Page.Team); }),
        ("bagteach", () => { Travel(6, true, 70); Bag(Page.Team); if (Hot("change move 2") is { } m) ClickAt(m.Mid); Run(.2f); }),
        ("bagname", () => { Travel(6, true); Bag(Page.Team); if (Hot("Rename") is { } m) ClickAt(m.Mid); Run(.2f); }),
        ("bagden", () => { Travel(); Den(130); Bag(Page.Den); }),
        ("bagdenempty", () => { Travel(1); Bag(Page.Den); }),
        ("bagbook", () => { Travel(); for (int i = 1; i <= GameData.AllSpecies.Count; i++) { if (i % 7 != 0) g.Seen(i); if (i % 3 == 0) g.Save.Befriended.Add(i); } Bag(Page.Book); if (Hot("species 6") is { } m) ClickAt(m.Mid); }),
        ("bagroads", () => { Travel(); Bag(Page.Roads); }),
        ("bagkeepers", () => { Travel(); People(9); Bag(Page.Keepers); }),
        ("bagalone", () => { Travel(); Bag(Page.Keepers); }),
        ("bagshop", () => { Travel(); h.Aetheryte = h.PlayerPos + new Vector3(3, 0, 3); Run(1); Bag(Page.Shop); }),
        ("bagitems", () => { Travel(); Bag(Page.Shop); LotsOfToasts(); Run(.3f); }),
        ("bagsettings", () => { Travel(); Bag(Page.Settings); if (Hot("Interface size") is { } m) { Point(m.Mid); Frame(); Frame(); io.AddMouseButtonEvent(0, true); Frame(); for (int i = 0; i < 12; i++) { Point(m.Mid + new Vector2(i * 9, 0)); Frame(); } } }),
        ("trade", () => { Travel(6, true); Den(40); g.Trade = new TradeState { With = other, Mine = g.Save.Team[2], Theirs = KithFactory.Create(23, 100, 3, true), TheyReady = true }; g.Trade.Theirs.Nickname = "Mmmmmmmmwmwmwmwm"; Bag(Page.Trade); }),
        ("tradeempty", () => { Travel(); g.Trade = new TradeState { With = other }; Bag(Page.Trade); }),
    };
    Box? Hot(string label) { foreach (var i in trace.Items) if (i.Kind == "hot" && i.Name == label) return i.B; if (label != "") Fail(name, $"nothing to click called {label}"); return null; }

    void Inspect()
    {
        var scr = new Box(0, 0, h.Size.X, h.Size.Y); bool In(Box b, Box o, float t = 1.5f) => b.X >= o.X - t && b.Y >= o.Y - t && b.Max.X <= o.Max.X + t && b.Max.Y <= o.Max.Y + t; bool Meet(Box a, Box b, float t = 1.5f) => a.X < b.Max.X - t && b.X < a.Max.X - t && a.Y < b.Max.Y - t && b.Y < a.Max.Y - t; string R(Box b) => $"[{b.X:0},{b.Y:0} {b.W:0}x{b.H:0}]";
        var all = trace.Items.Where(i => i.Alpha > .2f).ToList(); if (g.Satchel.Open) all.RemoveAll(i => i.Layer < Ui.Bag); if (all.Any(i => i.Layer == Ui.Cover)) all.RemoveAll(i => i.Layer < Ui.Cover); var solid = all.Where(i => i.Kind is "panel" && i.Layer != Ui.World).ToList(); var hot = all.Where(i => i.Kind == "hot").ToList(); var text = all.Where(i => i.Kind == "text").ToList();
        foreach (var i in hot) Check(name, In(i.B, scr), $"click area {i.Name} is off the screen"); foreach (var i in solid) Check(name, In(i.B, scr), $"panel {i.Name} is off the screen {R(i.B)}"); foreach (var i in text) { Check(name, In(i.B, scr), $"words off the screen: {i.Name}"); Check(name, i.Size >= 13.9f || i.Layer == Ui.World, $"tiny words ({i.Size:0.0}): {i.Name}"); }
        bool Same(int a, int b) => a == b || !g.Satchel.Open && a is not (Ui.World or Ui.Cover) && b is not (Ui.World or Ui.Cover);
        for (int a = 0; a < solid.Count; a++) for (int b = a + 1; b < solid.Count; b++) if (Same(solid[a].Layer, solid[b].Layer) && Meet(solid[a].B, solid[b].B) && !In(solid[a].B, solid[b].B) && !In(solid[b].B, solid[a].B)) Check(name, false, $"panels overlap: {solid[a].Name} {R(solid[a].B)} and {solid[b].Name} {R(solid[b].B)}"); else checks++;
        for (int a = 0; a < hot.Count; a++) for (int b = a + 1; b < hot.Count; b++) if (hot[a].Layer == hot[b].Layer && Meet(hot[a].B, hot[b].B) && !In(hot[a].B, hot[b].B) && !In(hot[b].B, hot[a].B)) Check(name, false, $"click areas overlap: {hot[a].Name} and {hot[b].Name}");
        foreach (var t in text) if (t.Layer != Ui.World) foreach (var s in solid.Concat(hot)) if (Same(t.Layer, s.Layer) && Meet(t.B, s.B, 3) && !In(t.B, s.B, 2.5f)) { bool tall = t.B.X >= s.B.X - 2 && t.B.Max.X <= s.B.Max.X + 2; Check(name, false, $"words cross the edge of {s.Name}{(tall ? " (up or down)" : "")}: {t.Name}"); }
        foreach (var c in solid) if (c.Name.StartsWith("chip ")) foreach (var t in text) if (Same(t.Layer, c.Layer) && "chip " + t.Name != c.Name && Meet(t.B, c.B, 2)) Check(name, false, $"{c.Name} covers {t.Name}");
        Box Core(Box b) => new(b.X + 1, b.Y + b.H * .2f, b.W - 2, b.H * .6f); for (int a = 0; a < text.Count; a++) for (int b = a + 1; b < text.Count; b++) if (text[a].Layer != Ui.World && text[b].Layer != Ui.World && Same(text[a].Layer, text[b].Layer) && Meet(Core(text[a].B), Core(text[b].B), .5f)) Check(name, false, $"words on top of words: {text[a].Name} | {text[b].Name}");
    }
    void Picture()
    {
        var dd = ImGui.GetDrawData(); var r = new Raster((int)h.Size.X, (int)h.Size.Y); int hz = r.H * 45 / 100; r.Fill((x, y) => y < hz ? Vector3.Lerp(new(.55f, .76f, .96f), new(.93f, .96f, 1), y / (float)hz) : Vector3.Lerp(new(.97f, .98f, 1), new(.80f, .86f, .93f), (y - hz) / (float)(r.H - hz)) - new Vector3((x / 60 + y / 60) % 2 * .02f)); // glaring sky over snow: the hardest place to read words
        for (int n = 0; n < dd.CmdListsCount; n++) { var l = new ImDrawListPtr(dd.CmdLists[n]); for (int c = 0; c < l.CmdBuffer.Size; c++) { var cmd = l.CmdBuffer[c]; for (uint i = 0; i < cmd.ElemCount; i += 3) { var p = l.VtxBuffer[(int)(cmd.VtxOffset + l.IdxBuffer[(int)(cmd.IdxOffset + i)])]; var q = l.VtxBuffer[(int)(cmd.VtxOffset + l.IdxBuffer[(int)(cmd.IdxOffset + i + 1)])]; var s = l.VtxBuffer[(int)(cmd.VtxOffset + l.IdxBuffer[(int)(cmd.IdxOffset + i + 2)])]; bool flat = p.Uv == q.Uv && q.Uv == s.Uv; r.Tri(p.Pos, q.Pos, s.Pos, p.Col, q.Col, s.Col, p.Uv, q.Uv, s.Uv, flat ? null : Tex, cmd.ClipRect); } } }
        r.Save(Path.Combine(outDir, $"ui_{name}.png"));
    }

    foreach (var size in new Vector2[] { new(3440, 1440), new(1920, 1080), new(2560, 1440), new(1280, 800) }) foreach (float scale in new[] { 1f, .8f, 1.3f }) foreach (var (n, set) in states)
    {
        if (only != "" && !Regex.IsMatch(n, only)) continue; name = $"{n}_{size.X:0}x{size.Y:0}_{scale:0.0}"; try { Fresh(size, scale); set(); Inspect(); if (shot.IsMatch(name)) Picture(); } catch (Exception e) { Fail(name, e.GetType().Name + " " + e.Message + e.StackTrace?.Split('\n').FirstOrDefault(l => l.Contains("Kithlight") || l.Contains("Program"))); } io.AddMouseButtonEvent(0, false); if (ImGui.GetCurrentContext().IsNull) return 1;
    }

    // --- What happens when you press things ---
    bool Whole(Box b, string what, Action reset, Func<bool> did)
    {
        bool ok = true; float e = 3; foreach (var p in new[] { b.Min + new Vector2(e), b.Max - new Vector2(e), new(b.X + e, b.Max.Y - e), new(b.Max.X - e, b.Y + e), b.Mid }) { reset(); ClickAt(p); if (!did()) ok = false; } foreach (var p in new Vector2[] { new(b.X - 3, b.Mid.Y), new(b.Max.X + 3, b.Mid.Y), new(b.Mid.X, b.Y - 3), new(b.Mid.X, b.Max.Y + 3) }) { reset(); ClickAt(p); if (did()) ok = false; } Check(name, ok, $"{what} reacts exactly where it is drawn"); return ok;
    }
    if (only == "" || only == "press") foreach (var (size, scale) in new[] { (new Vector2(3440, 1440), 1f), (new(1280, 800), 1.3f) })
    {
        name = $"press_{size.X:0}"; Fresh(size, scale); Travel(); var b = Fight(BattleKind.Wild, 9, 13); void Turn(int menu) { foreach (var k in g.Save.Team) KithFactory.Heal(k); foreach (var k in b.Foes) KithFactory.Heal(k); b.Engine = new BattleEngine(g.Save.Team, b.Foes, true, 5); b.Queue.Clear(); b.Wait = 99; b.Choosing = true; b.Menu = menu; b.MustSwap = false; Point(new(-9, -9)); Run(.5f); }
        foreach (var i in new[] { 1, 4 }) { Turn(0); var box = Hot($"move {i}")!.Value; Whole(box, $"move card {i}", () => Turn(0), () => !b.Choosing); } Turn(0); Whole(Hot("Swap kith")!.Value, "the swap button", () => Turn(0), () => b.Menu == 1); Turn(1); Whole(Hot("Back")!.Value, "the back button", () => Turn(1), () => b.Menu == 0);
        Turn(1); h.Down.Add(GameKey.D9); Frame(); Check(name, b.Menu == 0, "9 goes back from the team"); Turn(2); h.Down.Add(GameKey.Back); Frame(); Check(name, b.Menu == 0, "Esc goes back from the items"); Turn(1); b.MustSwap = true; h.Down.Add(GameKey.Back); Frame(); Check(name, b.Menu == 1, "a forced swap can't be dismissed"); Turn(0); b.Choosing = false; Run(.6f); Check(name, !trace.Items.Any(i => i.Kind == "hot"), "nothing takes the mouse while the round plays out"); g.Battle = null; Run(1);

        ClickAt(Hot("Satchel")!.Value.Mid); Run(.5f); Check(name, g.Satchel.Open, "the satchel key opens it"); ClickAt(Hot("Rename")!.Value.Mid); Run(.2f); foreach (var c in "Pip") io.AddInputCharacter(c); Frame(); io.AddKeyEvent(ImGuiKey.Enter, true); Frame(); io.AddKeyEvent(ImGuiKey.Enter, false); Frame(); Check(name, g.Save.Team[0].Nickname == "Pip", $"Enter saves a new name, got [{g.Save.Team[0].Nickname}]"); ClickAt(Hot("Rename")!.Value.Mid); g.Satchel.Back(); Frame(); Check(name, g.Satchel.Open && !trace.Items.Any(i => i.Name == "Save"), "back leaves naming first"); g.Satchel.Back(); Check(name, !g.Satchel.Open, "and then closes the satchel"); Run(.6f);
        Bag(Page.Settings); ClickAt(Hot("Leave Kithlight")!.Value.Mid); Check(name, g.Active, "one press doesn't leave the game"); var sl = Hot("Interface size")!.Value; float before = g.Cfg.UiScale; Point(sl.Mid); Frame(); Frame(); io.AddMouseButtonEvent(0, true); Frame(); Point(new(sl.Max.X + 400, sl.Mid.Y)); Frame(); Frame(); Check(name, g.Cfg.UiScale == before && Hot("Interface size") == sl, "the size slider holds still under the hand"); io.AddMouseButtonEvent(0, false); Frame(); Frame(); Check(name, g.Cfg.UiScale == 1.3f, "and applies when let go"); g.Cfg.UiScale = scale; Frame(); Frame();
        Bag(Page.Settings); g.Invitation = (1, other, InviteKind.Duel); Run(.3f); bool mute = g.Cfg.MuteGameMusic; var ask = Hot("invitation")!.Value; foreach (var t in new[] { new Vector2(.03f, .1f), new(.97f, .1f), new(.5f, .1f) }) ClickAt(ask.Min + (ask.Max - ask.Min) * t); Check(name, g.Satchel.Open && g.Invitation is not null && g.Cfg.MuteGameMusic == mute && g.Satchel.Page == Page.Settings, "a press on an invitation doesn't reach the page beneath"); ClickAt(Hot("Not now")!.Value.Mid); Check(name, g.Invitation is null, "an invitation can be answered over the satchel"); g.Satchel.Close(); Run(.6f);
        g.Trade = new TradeState { With = other }; Bag(Page.Trade); g.Satchel.Close(); g.Trade = null; Run(.6f); Check(name, !g.Satchel.Open && g.Satchel.Page != Page.Trade, "closing a trade closes the satchel for good");
        Learning("x19"); var keep = Hot("forget 1")!.Value; Bag(Page.Team); ClickAt(keep.Mid); Check(name, g.Learning.Count == 1, "an open satchel shields what lies beneath it"); g.Satchel.Open = true; g.Satchel.Close(); Run(.6f); ClickAt(Hot("forget 1")!.Value.Mid); Check(name, g.Learning.Count == 0 && g.Save.Team[0].Moves[0] == "x19", "a press swaps the move");
    }

    if (only == "")
    {
        Console.WriteLine("Cost of the interface alone, 2560x1440:"); foreach (var (n, set) in states.Where(s => s.Name is "roam" or "toasts" or "battle" or "battleteam" or "learn" or "bagteam" or "bagden" or "bagbook" or "bagroads" or "trade"))
        {
            name = n; Fresh(new(2560, 1440), 1); set(); g.Hud.Ui.Trace = null; for (int i = 0; i < 40; i++) { ImGui.NewFrame(); g.Hud.Draw(); ImGui.Render(); } var sw = new Stopwatch(); long mem = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 150; i++) { ImGui.NewFrame(); sw.Start(); g.Hud.Draw(); sw.Stop(); ImGui.Render(); } mem = GC.GetAllocatedBytesForCurrentThread() - mem; double ms = sw.Elapsed.TotalMilliseconds / 150; Console.WriteLine($"  {n,-12} {ms:0.00} ms, {mem / 150 / 1024} KB a frame, {ImGui.GetDrawData().TotalVtxCount} vertices"); Check(n, ms < 4, $"costs {ms:0.00} ms a frame");
        }
    }
    g.Dispose(); Console.WriteLine($"{checks} checks"); Console.WriteLine(fail == 0 ? "ALL PASS" : $"{fail} FAILED"); return fail == 0 ? 0 : 1;
}
