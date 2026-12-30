using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net;
namespace Kithlight.Game;

public sealed class WildOne { public required WildSpawn Spawn; public required Actor A; public bool Bold, Chasing; public float Think; public Vector3 Goal; public string Key => Spawn.Id; }
public sealed class SightActor { public required Sight S; public required Actor A; public bool Hailed; }
public sealed class FellowKeeper { public required Actor A; public Passerby Body; public NetPlayer? P; public bool Seen; }
public sealed class Dialogue { public string Speaker = ""; public List<string> Pages = new(); public int Page; public float Age; public Action? Done; public Actor? Who; }
public sealed class TradeState { public required NetPlayer With; public Kith? Mine, Theirs; public bool IReady, TheyReady; }

/// <summary>Kithlight itself: what is around you, what you can do, and what happens next.</summary>
public sealed class KithGame : IDisposable
{
    public readonly IGameHost Host; public readonly Stage Stage; public readonly Settings Cfg; public SaveData Save = new(); public readonly WorldClient Net = new(); public WorldServer? Hosting; public readonly Hud Hud; public readonly Satchel Satchel;
    readonly string dir; string savePath = ""; readonly Random rng; double clock, nextScan, nextSave, nextJoin, idleUntil; bool dirty; uint zone; int joinTries;
    public bool Active { get; private set; } public ZoneInfo? Zone { get; private set; } public readonly List<WildOne> Wild = new(); public readonly List<SightActor> Sights = new(); public readonly Dictionary<string, FellowKeeper> Fellows = new(); public Actor? Companion, Guide; public (Actor A, ElderInfo E)? Elder; public readonly List<(Actor A, Kith K)> Starters = new();
    public Battle? Battle; public Dialogue? Talk; public TradeState? Trade; public (int Id, NetPlayer From, InviteKind Kind)? Invitation; public string Prompt = "", PromptWho = ""; Action? promptDo; public readonly List<(string Text, uint Col, float Age)> Toasts = new(); public string Banner = "", BannerSub = ""; public float BannerAge = 99; public bool Hurry, Resting; /// <summary>Moves waiting to be learned, one decision at a time.</summary>
    public readonly List<(Kith K, string Move)> Learning = new(); (int Key, double At) early = (-1, -9); readonly Queue<(string T, string S)> banners = new(); public float Intro = 99, Dt;
    readonly List<WildSpawn> spawnBuf = new(); readonly List<Sight> sightBuf = new(); readonly HashSet<string> gone = new(); readonly List<Actor> all = new(); NetPlayer? duelFoe;
    /// <summary>Too busy for an invitation. Having the satchel open doesn't count.</summary>
    public bool Occupied => Battle is not null || Learning.Count > 0 || Talk is not null || Trade is not null; public bool Free => Battle is null && Learning.Count == 0 && Talk is null && !Satchel.Open; public bool Running => Active && Host.Ready && !Host.Suspended; public double Clock => clock; static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds(); public Func<long>? TimeSource; long Unix => TimeSource?.Invoke() ?? Now;

    public KithGame(IGameHost host, Settings cfg, string dataDir, int? seed = null)
    {
        rng = seed is { } sd ? new Random(sd) : new Random(); Host = host; Cfg = cfg; dir = dataDir; Stage = new Stage(host); Hud = new Hud(this); Satchel = new Satchel(this);
        Net.Notice += s => Toast(s); Net.Disconnected += () => { Toast("The shared world went quiet. " + Net.LastError, Ui.Red); Trade = null; Invitation = null; nextJoin = clock + 20; if (Battle?.Kind == BattleKind.Duel) EndBattle(); };
        Net.InviteReceived += (id, p, k) => { if (!Active || Occupied || Invitation is not null || !Save.Started || Host.Suspended) { Net.Answer(id, false); return; } Invitation = (id, p, k); Host.Play(Sfx.Alert); }; Net.InviteClosed += (id, why) => { if (Invitation?.Id == id) Invitation = null; if (why != "") Toast(why); };
        Net.DuelTeamRequested += () => { Satchel.Open = false; Net.SendDuelTeam(Save.Team); }; Net.DuelStarted += StartDuel; Net.DuelTurn += e => Battle?.Push(e); Net.DuelAwaitingAction += swap => { if (Battle is { Kind: BattleKind.Duel } b) pendingTurn = swap ? 2 : 1; };
        Net.DuelEnded += (r, why) => { pendingTurn = 0; if (Battle is { Kind: BattleKind.Duel } b) { if (b.Result < 0) { b.Push([new BattleEvent { Kind = EventKind.End, Result = r, Text = why }]); } } else if (why != "") Toast(why); };
        Net.TradeOpened += p => { Trade = new TradeState { With = p }; Satchel.Show(Page.Trade); }; Net.TradeUpdated += (m, t, r1, r2) => { if (Trade is not null) { if (t is not null && Trade.Theirs?.Id != t.Id) Host.Play(Sfx.Open); Trade.Mine = m; Trade.Theirs = t; Trade.IReady = r1; Trade.TheyReady = r2; } }; Net.TradeCompleted += CompleteTrade; Net.TradeClosed += w => { if (Trade is not null) { Trade = null; if (Satchel.Page == Page.Trade) Satchel.Show(Page.Keepers); } Toast(w); };
    }
    int pendingTurn;
    public void Toast(string t, uint col = Ui.Cream) { if (t.Length == 0) return; Toasts.RemoveAll(x => x.Text == t); Toasts.Add((t, col, 0)); if (Toasts.Count > 5) Toasts.RemoveAt(0); }
    public void Announce(string t, string sub) { if (BannerAge < 2.4f) { banners.Enqueue((t, sub)); return; } Banner = t; BannerSub = sub; BannerAge = 0; }
    public void Seen(int s, bool prismatic = false) { if (Save.Seen.Add(s)) dirty = true; if (prismatic && Save.PrismaticSeen.Add(s)) dirty = true; }
    public void Touch() => dirty = true;

    public void Toggle() { if (Active) Leave(); else Enter(); }
    public void Enter()
    {
        if (Active || !Host.Ready) return; Active = true; string who = string.Concat($"{Host.Name}@{Host.HomeWorld}".Select(c => char.IsLetterOrDigit(c) || c is '@' or '\'' or '-' ? c : '_')); savePath = Path.Combine(dir, "saves", who + ".json"); Save = SaveStore.Load(savePath); Save.Keeper = Host.Name;
        Intro = 0; Host.Play(Sfx.Kindle); zone = 0; nextScan = 0; nextJoin = clock + 2; joinTries = 0; Host.Volume(Cfg.SfxVolume, Cfg.MusicVolume, Cfg.MuteGameMusic); Host.Music(Track.Road); if (Save.Team.Count > 0) Companion = NewActor(Lead()!);
    }
    public void Leave() { if (!Active) return; if (Battle is { Kind: BattleKind.Duel }) Net.ForfeitDuel(); Flush(true); Active = false; Battle = null; Talk = null; Trade = null; Invitation = null; Satchel.Open = false; ClearWorld(); Companion = null; Net.Disconnect(); StopHosting(); Host.Music(Track.None); Host.ShowNativeHud(true); Host.Volume(Cfg.SfxVolume, Cfg.MusicVolume, false); Cfg.Save(Path.Combine(dir, "settings.json")); }
    public void Dispose() { Leave(); Net.Dispose(); }
    public void SaveSettings() { Cfg.Save(Path.Combine(dir, "settings.json")); Host.Volume(Cfg.SfxVolume, Cfg.MusicVolume, Active && Cfg.MuteGameMusic); }
    void Flush(bool force = false) { if (!dirty && !force || savePath == "") return; try { SaveStore.Save(savePath, Save); dirty = false; } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Toast("Couldn't write your save. Trying again soon.", Ui.Red); } nextSave = clock + 20; }
    void ClearWorld() { Wild.Clear(); Sights.Clear(); Fellows.Clear(); Elder = null; Guide = null; Starters.Clear(); Stage.Clear(); }
    Actor NewActor(Kith k) => new() { Model = k.Species, Prismatic = k.Prismatic, Elder = k.Elder, Pos = Host.PlayerPos, Seed = (k.Id.GetHashCode() & 1023) / 100f, Fade = 0 };
    public void SetCompanion(int i) { if (i <= 0 || i >= Save.Team.Count) return; (Save.Team[0], Save.Team[i]) = (Save.Team[i], Save.Team[0]); RefreshCompanion(); }
    public void RefreshCompanion() { dirty = true; if (Save.Team.Count == 0) { Companion = null; return; } var pos = Companion?.Pos; Companion = NewActor(Lead()!); if (pos is { } p) Companion.Pos = p; Stage.Burst(Companion.Mid, 0xFFD98A, 14, 1.6f, .06f, .7f, 1, 0); }

    // --- Shared world ---
    public void Join(string host, int port, string pw) { if (host.Trim() == "") { Toast("Type a world address first."); return; } Net.Connect(host.Trim(), port, pw, Host.Name, Host.HomeWorld); }
    public void StartHosting() { try { StopHosting(); Hosting = new WorldServer(Cfg.HostPort, Cfg.HostPassword, 64); Hosting.Start(); Join("127.0.0.1", Cfg.HostPort, Cfg.HostPassword); Toast($"Your world is open on port {Cfg.HostPort}.", Ui.Green); } catch (System.Net.Sockets.SocketException) { Hosting?.Dispose(); Hosting = null; Toast("That port is already in use.", Ui.Red); } }
    public void StopHosting() { Hosting?.Dispose(); Hosting = null; }

    // --- Every frame ---
    public void Update(float dt)
    {
        dt = Math.Clamp(dt, 0, .1f); Dt = dt; clock += dt; Net.Poll(); if (!Active) return; if (!Host.Ready) { Leave(); return; }
        if (Net.State == NetState.Offline && Cfg.AutoJoin && Cfg.Host != "" && Hosting is null && clock > nextJoin && Save.Started) { nextJoin = clock + Math.Min(300, 20 * Math.Pow(2, joinTries++)); Join(Cfg.Host, Cfg.Port, Cfg.Password); } if (Net.State == NetState.Online) joinTries = 0;
        Net.SetPresence(Host.Suspended ? 0 : Host.Territory, Host.CurrentWorld, Host.Instance, Save.Started ? Save.Team.FirstOrDefault() : null, Occupied || !Save.Started); Host.ShowNativeHud(Host.Suspended || !Cfg.HideHud);
        Host.WantKeys(!Host.Suspended && (Battle is not null || Invitation is not null || Learning.Count > 0), !Host.Suspended && (Satchel.Open || Battle is not null)); if (Host.Suspended) { Prompt = ""; if (Satchel.Open) Satchel.Open = false; if (clock > nextSave) Flush(); return; }
        Intro += dt; BannerAge += dt; if (BannerAge > 2.8f && banners.TryDequeue(out var nb)) { Banner = nb.T; BannerSub = nb.S; BannerAge = 0; } for (int i = Toasts.Count - 1; i >= 0; i--) { var t = Toasts[i]; t.Age += dt; if (t.Age > 5) Toasts.RemoveAt(i); else Toasts[i] = t; }
        if (Host.Territory != zone) NewZone(); if (clock > nextSave) Flush(); if (clock > nextScan) { nextScan = clock + .8; Scan(); }
        if (Host.Pressed(GameKey.Satchel) && Battle is null && Talk is null && Save.Started) { if (Satchel.Open) Satchel.Close(); else Satchel.Show(Trade is not null ? Page.Trade : Page.Team); } if (Host.Pressed(GameKey.Back)) { if (Satchel.Open) Satchel.Close(); else if (Battle is { Menu: > 0, MustSwap: false } b) b.Menu = 0; }
        TickWild(dt); TickCompanion(dt); TickFellows(dt); foreach (var s in Sights) { if (s.S.Kind == SightKind.Rival) { if (Near(s.A, 9)) { s.A.Face(Host.PlayerPos, dt, 4); if (!s.Hailed && !s.A.Hidden && Free) { s.Hailed = true; Host.Play(Sfx.Alert); } } } Stage.Settle(s.A, dt); }
        if (Guide is not null) { Guide.Face(Host.PlayerPos, dt); Stage.Settle(Guide, dt); } if (Elder is { } el) { el.A.Face(Host.PlayerPos, dt, 1.5f); Stage.Settle(el.A, dt); } foreach (var s in Starters) { s.A.Face(Host.PlayerPos, dt); Stage.Settle(s.A, dt); }
        if (!Save.Started) Opening(); if (Talk is not null) TickTalk(dt); else if (Battle is not null) TickBattle(dt); else if (Learning.Count > 0) { Prompt = ""; for (int i = 0; i < 5; i++) if (Host.Pressed(GameKey.D1 + i)) { Learn(i); break; } } else FindPrompt();
        if (Invitation is { } iv) { if (Host.Pressed(GameKey.D1)) AnswerInvite(true); else if (Host.Pressed(GameKey.D2)) AnswerInvite(false); }
        all.Clear(); all.AddRange(Wild.Select(w => w.A)); all.AddRange(Sights.Select(s => s.A)); all.AddRange(Fellows.Values.Select(f => f.A)); all.AddRange(Starters.Select(s => s.A)); if (Companion is not null) all.Add(Companion); if (Guide is not null) all.Add(Guide); if (Elder is { } e2) all.Add(e2.A); if (Battle is not null) { if (!all.Contains(Battle.Ally)) all.Add(Battle.Ally); if (!all.Contains(Battle.Foe)) all.Add(Battle.Foe); } Stage.Tick(all, dt * (Hurry ? 2.4f : 1));
    }
    public void AnswerInvite(bool yes) { if (Invitation is not { } i) return; Net.Answer(i.Id, yes); Invitation = null; }
    public void Draw() { if (!Active || !Host.Ready || Host.Suspended) return; Stage.Draw(all); Hud.Draw(); }

    bool Near(Actor a, float r) { var d = a.Pos - Host.PlayerPos; return d.X * d.X + d.Z * d.Z < r * r && MathF.Abs(d.Y) < 6; }
    static float Flat(Vector3 a, Vector3 b) { a -= b; return MathF.Sqrt(a.X * a.X + a.Z * a.Z); }
    void NewZone()
    {
        zone = Host.Territory; ClearWorld(); if (Battle is not null) { if (Battle.Kind == BattleKind.Duel) Net.ForfeitDuel(); Battle = null; Hurry = false; Companion = Lead() is { } ld ? NewActor(ld) : null; Host.Music(Track.Road); } Talk = null; Zone = Zones.Get(zone, Host.FieldZone); idleUntil = clock + 4; if (Companion is not null) { Companion.Pos = Host.PlayerPos; Companion.Fade = 0; } string n = Zone is { Name.Length: > 0 } ? Zone.Name : Host.ZoneName;
        if (Save.Started) Announce(n, Zone is null ? "No wild kith here. A good place to rest." : $"Wild kith, levels {Zone.MinLevel}-{Zone.MaxLevel}");
    }
    void Scan()
    {
        Resting = Host.Aetheryte is { } ae && Vector3.Distance(ae, Host.PlayerPos) < 14; if (Zone is null || !Save.Started) return; var p = Host.PlayerPos; bool night = Host.EorzeaHour is < 6 or >= 18; long now = Unix; foreach (var k in Save.Done.Where(x => x.Value < now).Select(x => x.Key).ToList()) { Save.Done.Remove(k); dirty = true; }
        Spawner.SpawnsNear(zone, Host.Instance, p.X, p.Z, now, night, 48, spawnBuf); Wild.RemoveAll(w => Battle?.Wild != w.Spawn && (gone.Contains(w.Key) || Vector3.Distance(w.A.Pos, p) > 75 || (!spawnBuf.Any(s => s.Id == w.Key) && Flat(w.A.Pos, p) > 20)));
        foreach (var s in spawnBuf.OrderBy(s => (s.X - p.X) * (s.X - p.X) + (s.Z - p.Z) * (s.Z - p.Z)).Take(9))
        {
            if (Wild.Count >= 9 || gone.Contains(s.Id) || Wild.Any(w => w.Key == s.Id) || (s.X - p.X) * (s.X - p.X) + (s.Z - p.Z) * (s.Z - p.Z) < 36) continue; var a = NewActor(s.Kith); a.Yaw = s.Facing; if (!Stage.Place(a, s.X, s.Z, p.Y)) { gone.Add(s.Id); continue; } Wild.Add(new WildOne { Spawn = s, A = a, Goal = a.Pos, Bold = s.Id.Sum(c => c) % 4 == 0 });
        }
        Spawner.SightsNear(zone, Host.Instance, p.X, p.Z, now, 44, sightBuf); Sights.RemoveAll(s => Battle?.Rival != s.S && (Save.Done.ContainsKey(s.S.Id) || Vector3.Distance(s.A.Pos, p) > 70));
        foreach (var s in sightBuf) { if (Sights.Count >= 8 || Save.Done.ContainsKey(s.Id) || gone.Contains(s.Id) || Sights.Any(x => x.S.Id == s.Id)) continue; var a = new Actor { Model = s.Kind == SightKind.Rival ? KithModels.Rival + (int)s.Element : KithModels.Pickup + s.Item switch { "oil" => 0, "glimmer" => 1, "salve" => 2, "tonic" => 3, _ => 4 }, Yaw = s.Facing, Seed = s.X % 5, Fade = 0 }; if (!Stage.Place(a, s.X, s.Z, p.Y)) { gone.Add(s.Id); continue; } Sights.Add(new SightActor { S = s, A = a }); }
        if (Zones.ElderIn(zone) is { } el && !Save.HasSigil(el.Index)) { if (Elder is null && Host.Aetheryte is { } at) { var a = new Actor { Model = el.Species, Elder = true, Scale = 2.1f, Fade = 0 }; foreach (var ang in new[] { .8f, 2.4f, 4f, 5.4f }) if (Stage.Place(a, at.X + MathF.Cos(ang) * 17, at.Z + MathF.Sin(ang) * 17, at.Y)) { Elder = (a, el); break; } } } else if (Battle?.Elder is null) Elder = null;
    }

    /// <summary>The first kith able to walk with you.</summary>
    Kith? Lead() => Save.Team.FirstOrDefault(k => k.Hp > 0) ?? Save.Team.FirstOrDefault();
    /// <summary>Decides a waiting move: 0-3 replaces that move, 4 keeps things as they are.</summary>
    public void Learn(int slot)
    {
        if (Learning.Count == 0) return; var (k, key) = Learning[0]; Learning.RemoveAt(0); string n = KithFactory.DisplayName(k), m = GameData.GetMove(key).Name;
        if (slot is >= 0 and < 4 && slot < k.Moves.Count) { string old = GameData.GetMove(k.Moves[slot]).Name; k.Spent.Remove(k.Moves[slot]); k.Moves[slot] = key; Toast($"{n} forgot {old} and learned {m}!", Ui.Gold); Host.Play(Sfx.LevelUp); } else { Toast($"{n} did not learn {m}. You can still teach it from the satchel."); Host.Play(Sfx.Click); } dirty = true;
    }
    void TickWild(float dt)
    {
        foreach (var w in Wild) w.A.Hidden = Battle is not null && Battle.Foe != w.A && Flat(w.A.Pos, Battle.Centre) < 11;
        foreach (var w in Wild)
        {
            if (Battle?.Wild == w.Spawn) continue; float d = Flat(w.A.Pos, Host.PlayerPos); bool calm = !Free || clock < idleUntil || Host.Mounted || !Cfg.BoldKith;
            if (w.Bold && !calm && d < (w.Chasing ? 15 : 9) && MathF.Abs(w.A.Pos.Y - Host.PlayerPos.Y) < 4) { if (!w.Chasing) { w.Chasing = true; Host.Play(Sfx.Alert); Stage.Float(w.A.Top, "!", Ui.Gold, 46); } Stage.Move(w.A, Host.PlayerPos, 4.1f, dt); if (d < 1.4f + w.A.Radius) { StartWild(w); return; } continue; } w.Chasing = false;
            if (d < 6) { w.A.Face(Host.PlayerPos, dt, 4); Stage.Move(w.A, w.A.Pos, 0, dt); continue; } if ((w.Think -= dt) <= 0) { w.Think = 2.5f + rng.NextSingle() * 5; float a = rng.NextSingle() * MathF.Tau, r = rng.NextSingle() * 5; w.Goal = w.A.Home + new Vector3(MathF.Cos(a) * r, 0, MathF.Sin(a) * r); } Stage.Move(w.A, w.Goal, 1.1f, dt);
        }
    }
    void Follow(Actor a, Vector3 lead, float rot, bool hide, float dt)
    {
        a.Hidden = hide; var goal = lead - new Vector3(MathF.Sin(rot), 0, MathF.Cos(rot)) * (1.3f + a.Radius) + new Vector3(MathF.Cos(rot), 0, -MathF.Sin(rot)) * .9f; float far = Vector3.Distance(a.Pos, lead); if (far > 24 || hide) { a.Pos = goal; a.Pos.Y = lead.Y; if (!hide) a.Fade = 0; } float d = Flat(a.Pos, goal); if (Flat(a.Pos, lead) > 2.6f + a.Radius || a.Speed > .5f && d > .5f) Stage.Move(a, goal, Math.Clamp(d * 2.6f, 1.5f, 11), dt); else { Stage.Move(a, a.Pos, 0, dt); if (d < 3) a.Yaw += Actor.Wrap(rot - a.Yaw) * MathF.Min(1, dt * 2); }
    }
    void TickCompanion(float dt) { if (Companion is null || Battle?.Ally == Companion) return; Follow(Companion, Host.PlayerPos, Host.PlayerRot, Host.Mounted || Battle is not null || Save.Team.All(k => k.Hp <= 0), dt); }
    void TickFellows(float dt)
    {
        foreach (var f in Fellows.Values) f.Seen = false; if (Net.State == NetState.Online && Net.Nearby.Count > 0) foreach (var o in Host.Others) foreach (var p in Net.Nearby.Values) if (p.Name == o.Name && p.HomeWorld == o.World) { string k = p.Name + "@" + p.HomeWorld; if (!Fellows.TryGetValue(k, out var f)) Fellows[k] = f = new FellowKeeper { A = new Actor { Pos = o.Pos, Fade = 0, Seed = p.Id % 9 } }; f.Body = o; f.P = p; f.Seen = true; f.A.Model = Math.Max(1, p.CompanionSpecies); f.A.Prismatic = p.CompanionPrismatic; Follow(f.A, o.Pos, o.Rot, p.CompanionSpecies == 0 || p.Busy && Battle is { Kind: BattleKind.Duel }, dt); }
        foreach (var k in Fellows.Where(f => !f.Value.Seen).Select(f => f.Key).ToList()) Fellows.Remove(k);
    }

    // --- Things you can walk up to ---
    void FindPrompt()
    {
        Prompt = ""; promptDo = null; if (Satchel.Open || Host.Mounted || Invitation is not null) return; float best = 99; void Offer(float d, float reach, string t, string who, Action a) { if (d < reach && d < best) { best = d; Prompt = t; PromptWho = who; promptDo = a; } }
        foreach (var s in Starters) Offer(Flat(s.A.Pos, Host.PlayerPos), 2.4f, $"Choose {GameData.GetSpecies(s.K.Species).Name}", "", () => ChooseStarter(s.K, s.A)); if (!Save.Started) { DoPrompt(); return; }
        for (int i = Sights.Count - 1; i >= 0; i--) { var s = Sights[i]; float d = Flat(s.A.Pos, Host.PlayerPos); if (s.S.Kind == SightKind.Pickup) { if (d < 1.7f && MathF.Abs(s.A.Pos.Y - Host.PlayerPos.Y) < 3) { Sights.RemoveAt(i); PickUp(s); } } else if (!s.A.Hidden && !Save.Done.ContainsKey(s.S.Id)) Offer(d, 4, "Battle", s.S.Name, () => MeetRival(s)); }
        foreach (var w in Wild) Offer(Flat(w.A.Pos, Host.PlayerPos) - w.A.Radius, 4.2f, "Approach", $"wild {GameData.GetSpecies(w.Spawn.Kith.Species).Name}", () => StartWild(w)); if (Elder is { } e) Offer(Flat(e.A.Pos, Host.PlayerPos) - e.A.Radius, 6, "Challenge the Elder", e.E.Name, () => MeetElder(e.A, e.E));
        foreach (var f in Fellows.Values) if (f.P is { Busy: false } p) Offer(Flat(f.Body.Pos, Host.PlayerPos) + .5f, 4, "Greet", p.Name, () => { Satchel.Greeting = p.Id; Satchel.Show(Page.Keepers); }); if (Resting && Prompt == "") Offer(50, 99, "Rest and trade at the aetheryte", "", Rest); DoPrompt();
    }
    void DoPrompt() { if (promptDo is not null && Host.Pressed(GameKey.Interact)) { var a = promptDo; promptDo = null; Prompt = ""; a(); } }
    public void ClickPrompt() { var a = promptDo; promptDo = null; Prompt = ""; a?.Invoke(); }
    void PickUp(SightActor s)
    {
        var it = s.S.Item; int n = it switch { "oil" => 3, "glimmer" => 25 + rng.Next(30), _ => 1 }; if (!Shop.Give(Save, it, n)) { if (it == "oil") Save.Glimmer += 30; Toast("Full up. You sell it on for 30 glimmer."); } else Toast(it switch { "oil" => "Found 3 lantern oil", "glimmer" => $"Found {n} glimmer", "salve" => "Found a salve", "tonic" => "Found a bright tonic", _ => "Found a starbell" }, Ui.Gold); Save.Done[s.S.Id] = Unix + 7200; Host.Play(Sfx.Pickup); Stage.Burst(s.A.Mid, 0xFFE08A, 18, 1.8f, .06f, .8f, 1, 1); dirty = true;
    }
    void Rest() { Shop.Rest(Save); dirty = true; Host.Play(Sfx.Rest); Stage.Burst(Host.PlayerPos + new Vector3(0, 1, 0), 0x9BD3F0, 30, 2, .07f, 1.2f, 1, -1); Toast("Everyone is rested. Your lantern is topped up.", Ui.Green); Satchel.Show(Page.Shop); }

    // --- Dialogue and the opening ---
    public void Say(string who, Actor? a, Action? done, params string[] pages) { Talk = new Dialogue { Speaker = who, Who = a, Pages = pages.ToList(), Done = done }; Prompt = ""; Host.Play(Sfx.Open); }
    void TickTalk(float dt) { var t = Talk!; t.Age += dt; if (Host.Pressed(GameKey.Interact)) NextPage(); }
    public void NextPage() { if (Talk is not { } t) return; if (t.Age * 55 < t.Pages[t.Page].Length) { t.Age = 99; return; } Host.Play(Sfx.Click); t.Age = 0; if (++t.Page >= t.Pages.Count) { Talk = null; t.Done?.Invoke(); } }
    void Opening()
    {
        if (Intro < 4.5f || Guide is not null) return; var f = Host.PlayerPos; float r = Host.PlayerRot; Guide = new Actor { Model = KithModels.Guide, Fade = 0, Pos = f }; var gp = Ahead(f, r, 3.2f, 1.6f); if (!Stage.Place(Guide, gp.X, gp.Z, f.Y)) Guide.Pos = gp; Guide.GroundY = Guide.Pos.Y; Stage.Burst(Guide.Mid, 0xFFC65A, 40, 2.5f, .08f, 1.2f, 1, 0);
        string me = Host.Name.Split(' ')[0]; Say("Tallow", Guide, ShowStarters, $"Oh! You can see me. Good. That means your lantern is lit, {me}. Most people walk straight through me, which is rude, but they don't know any better.", "The name's Tallow. I look after the small lights. You know this land for its wars and its crystals, but there's another one tucked in beside it, and it's full of kith.", "Kith aren't monsters, and nobody owns them. If you're patient and hold your light steady, one may decide to travel with you. We call people like that Keepers.", "Three youngsters followed me here this morning. Walk up to the one you like. Take your time. They're looking at you, too.");
    }
    static Vector3 Ahead(Vector3 p, float rot, float forward, float right) => p + new Vector3(MathF.Sin(rot) * forward - MathF.Cos(rot) * right, 0, MathF.Cos(rot) * forward + MathF.Sin(rot) * right);
    void ShowStarters()
    {
        var g = Guide!; float r = Host.PlayerRot; int i = 0; foreach (var no in new[] { 1, 4, 7 }) { var k = KithFactory.Create(no, 5, rng.Next()); var a = NewActor(k); var sp = Ahead(Host.PlayerPos, r, i == 1 ? 3.4f : 2.9f, new[] { -3.0f, -1.25f, 3.1f }[i]); if (!Stage.Place(a, sp.X, sp.Z, g.Pos.Y)) a.Pos = a.Home = sp; Stage.Burst(a.Mid, 0xFFE08A, 16, 1.8f, .06f, .9f, 1, 0); Starters.Add((a, k)); i++; } Host.Play(Sfx.Bond);
    }
    void ChooseStarter(Kith k, Actor a)
    {
        k.BondedAt = Host.ZoneName; k.BondedBy = Save.Keeper; Save.Add(k); Save.Started = true; Starters.Clear(); Companion = a; dirty = true; Host.Play(Sfx.Bond); Stage.Burst(a.Mid, 0xFFE08A, 50, 3, .08f, 1.4f, 1, 0); Announce(GameData.GetSpecies(k.Species).Name, "is travelling with you");
        Say("Tallow", Guide, () => { Guide!.Hidden = true; Stage.Burst(Guide.Mid, 0xFFC65A, 30, 2, .07f, 1, 1, 0); Announce(Zone is { Name.Length: > 0 } ? Zone.Name : Host.ZoneName, Zone is null ? "Wild kith live out in the open fields" : $"Wild kith, levels {Zone.MinLevel}-{Zone.MaxLevel}"); }, $"{GameData.GetSpecies(k.Species).Name}! A fine choice, though I'd have said that about any of them.", "Out in the fields, walk up to wild kith to meet them. Tire one out a little, then kindle your lantern. When its trust is full, it's yours, and you're its.", "Rest at any aetheryte. Eight Elders wait beside aetherytes in the old lands, and each will give you a sigil if you prove yourself. Start with Oldmother Bramble in the Central Shroud.", "Begin somewhere gentle: Middle La Noscea, the Central Shroud or Western Thanalan. Go on, then. Mind your wick.");
    }

    // --- Battles ---
    bool CanFight() { if (Save.Team.Any(k => k.Hp > 0)) return true; Toast("Your team is worn out. Rest at an aetheryte.", Ui.Red); return false; }
    void Begin(Battle b, IList<Kith> foes, Actor foe, bool wild, Vector3 foePos)
    {
        Satchel.Open = false; int lead = Save.Team.FindIndex(k => k.Hp > 0); b.Foes = foes.ToList(); b.Engine = new BattleEngine(Save.Team, foes, wild, rng.Next()); b.Foe = foe; Setup(b, foePos, lead); b.Push(b.Engine.Start()); b.You = b.Engine.View(0); b.Them = b.Engine.View(1); Host.Music(b.Kind == BattleKind.Elder ? Track.Elder : Track.Battle); Host.Play(Sfx.Alert);
    }
    void Setup(Battle b, Vector3 foePos, int lead)
    {
        var p = Host.PlayerPos; b.Foe.Pos = foePos; b.Foe.Hidden = false; var dir = p - foePos; dir.Y = 0; dir = dir.LengthSquared() < .1f ? new(0, 0, 1) : Vector3.Normalize(dir); var k = Save.Team[Math.Max(0, lead)]; b.Ally = lead == 0 && Companion is { Hidden: false } ? Companion : NewActor(k); b.Ally.Elder = false; float gap = 2.2f + b.Foe.Radius + b.Ally.Radius, room = gap + b.Ally.Radius + 1.2f, have = Flat(p, foePos); b.FoeSpot = foePos; b.AllySpot = foePos + dir * gap; bool mayMove = b.Kind is BattleKind.Wild or BattleKind.Rival;
        // Look around you for open, fairly level ground where both can be seen.
        foreach (float turn in new[] { 0, .5f, -.5f, 1f, -1f, 1.6f, -1.6f, 2.4f, -2.4f, 3.1f })
        {
            var q = Vector3.Transform(dir, Quaternion.CreateFromAxisAngle(Vector3.UnitY, mayMove ? turn : 0)); var f0 = mayMove && (have < room || turn != 0) ? p - q * MathF.Max(room, MathF.Min(have, room + 3)) : foePos; var a0 = f0 + q * gap + new Vector3(q.Z, 0, -q.X) * -(1.5f + b.Ally.Radius) * (mayMove || turn >= 0 ? 1 : -1);
            if (!Host.Ground(new Vector3(f0.X, p.Y + 2.5f, f0.Z), 5, out var gf) || !Host.Ground(new Vector3(a0.X, p.Y + 2.5f, a0.Z), 5, out var ga)) continue; if (turn == 0) { b.FoeSpot = gf; b.AllySpot = ga; }
            Vector3 eye = p + new Vector3(0, 1.4f, 0), up = new(0, .8f, 0); if (MathF.Abs(gf.Y - ga.Y) > 1.8f || Host.Blocked(gf + up, ga + up) || Host.Blocked(eye, gf + up) || Host.Blocked(eye, ga + up)) continue; b.FoeSpot = gf; b.AllySpot = ga; break;
        }
        if (b.Ally != Companion) b.Ally.Pos = b.AllySpot; else if (Flat(b.Ally.Pos, b.AllySpot) > 9) b.Ally.Pos = b.AllySpot; b.Ally.Pos.Y = p.Y; b.Ally.NextGround = 0; b.Centre = (b.AllySpot + b.FoeSpot) / 2; Battle = b; Prompt = "";
    }
    void StartWild(WildOne w) { if (Battle is not null || !CanFight()) { idleUntil = clock + 8; return; } Begin(new Battle(this) { Kind = BattleKind.Wild, Wild = w.Spawn, FoeName = GameData.GetSpecies(w.Spawn.Kith.Species).Name }, [w.Spawn.Kith], w.A, true, w.A.Pos); }
    void MeetRival(SightActor s) { if (!CanFight()) return; Say(s.S.Name, s.A, () => { var team = s.S.Team; foreach (var k in team) KithFactory.Heal(k); var d = Vector3.Normalize(Host.PlayerPos - s.A.Pos + new Vector3(.001f, 0, 0)); Begin(new Battle(this) { Kind = BattleKind.Rival, Rival = s.S, FoeName = s.S.Name }, team, NewActor(team[0]), false, s.A.Pos + d * 1.7f); }, s.S.Line); }
    void MeetElder(Actor a, ElderInfo e) { if (!CanFight()) return; Say(e.Name, a, () => { var k = KithFactory.Create(e.Species, e.Level, 4242 + e.Index); k.Elder = true; k.Nickname = e.Name; k.Hp = KithFactory.MaxHp(k); Begin(new Battle(this) { Kind = BattleKind.Elder, Elder = e, FoeName = e.Name }, [k], a, true, a.Pos); }, e.Greeting); }
    void StartDuel(NetPlayer foe, List<BattleEvent> open, FighterView you, FighterView them)
    {
        if (Battle is not null) Battle = null; Talk = null; duelFoe = foe; pendingTurn = 0; var b = new Battle(this) { Kind = BattleKind.Duel, FoeName = foe.Name, You = you, Them = them, Foe = new Actor { Model = them.Species, Fade = 0 } }; var body = Fellows.Values.FirstOrDefault(f => f.P?.Id == foe.Id); var p = Host.PlayerPos; var there = body is not null && Flat(body.Body.Pos, p) is > 2 and < 25 ? body.Body.Pos : p + new Vector3(MathF.Sin(Host.PlayerRot), 0, MathF.Cos(Host.PlayerRot)) * 7; var d = there - p; d.Y = 0; float len = d.Length(); d /= len;
        Setup(b, p + d * MathF.Max(4.6f, len - 1.8f), 0); b.Foe.Pos.Y = there.Y; b.Foe.NextGround = 0; b.Push(open); Satchel.Open = false; Host.Music(Track.Battle); Host.Play(Sfx.Alert);
    }
    void TickBattle(float dt)
    {
        var b = Battle!; Hurry = !b.Choosing && Host.Pressed(GameKey.Interact) || Hurry && (b.Queue.Count > 0 || b.Wait > 0); int n = -1; for (int i = 0; i < 9; i++) if (Host.Pressed(GameKey.D1 + i)) { n = i; break; } if (n >= 0 && !b.Choosing) early = (n, clock); b.Tick(dt); if (b.Kind == BattleKind.Duel && pendingTurn > 0 && b.Queue.Count == 0 && b.Wait <= 0 && b.Result < 0) { b.MustSwap = pendingTurn == 2; b.Choosing = true; b.Menu = b.MustSwap ? 1 : 0; pendingTurn = 0; }
        if (b.Finished)
        {
            if (!b.Paid) { b.Paid = true; b.Outro = .25f; if (b.Result is 0 or 3 && b.Kind != BattleKind.Duel) { if (b.Result == 0 && b.Kind != BattleKind.Elder) b.Foe.Hidden = true; b.Line = Reward(b); b.LineAge = 0; b.Outro = 1.7f; } } if ((b.Outro -= dt) > 0 && !Host.Pressed(GameKey.Interact)) return; EndBattle(); return;
        }
        if (Host.Mounted && b.Kind != BattleKind.Duel || Host.PlayerPos.Y - b.Centre.Y > 25) { if (b.Kind == BattleKind.Duel) Net.ForfeitDuel(); Toast("You ride away from the battle."); b.Result = b.Kind == BattleKind.Rival ? 1 : 2; EndBattle(); return; }
        if (!b.Warned && Flat(b.Centre, Host.PlayerPos) > 20) { b.Warned = true; Toast("Go any further and you'll leave the battle.", Ui.Red); } if (Flat(b.Centre, Host.PlayerPos) < 15) b.Warned = false;
        if (Flat(b.Centre, Host.PlayerPos) > 32) { if (b.Kind == BattleKind.Duel) { Net.ForfeitDuel(); Toast("You walked away from the duel."); } else Toast("You leave the battle behind."); b.Result = b.Kind == BattleKind.Rival ? 1 : 2; EndBattle(); return; } if (!b.Choosing) return;
        if (n < 0 && early.Key >= 0 && clock - early.At < .4 && b.Menu == 0) n = early.Key; early = (-1, -9); if (n >= 0) Choose(n);
    }
    /// <summary>Menu 0: 1-4 moves, 5 guard, 6 kindle, 7 team, 8 items, 9 leave. Menu 1: team. Menu 2: items. 9 goes back.</summary>
    public void Choose(int n)
    {
        if (Battle is not { Choosing: true } b) return; BattleAction? a = null; if (b.Menu == 0) { if (n < 4) a = new() { Type = ActionType.Move, Index = n }; else if (n == 4) a = new() { Type = ActionType.Guard }; else if (n == 5) a = new() { Type = ActionType.Kindle }; else if (n is 6 or 7) { b.Menu = n - 5; Host.Play(Sfx.Open); return; } else if (n == 8) { if (b.Kind == BattleKind.Duel) { Net.ForfeitDuel(); return; } a = new() { Type = ActionType.Flee }; } } else if (n == 8 && !b.MustSwap) { b.Menu = 0; return; } else if (b.Menu == 1) a = new() { Type = ActionType.Swap, Index = n }; else if (n < 3) a = new() { Type = ActionType.Item, Item = Items[n] }; if (a is null) return;
        if (b.Kind == BattleKind.Duel) { if (a.Type is ActionType.Item or ActionType.Kindle) { Toast(a.Type == ActionType.Item ? "No items in a duel." : "That kith already has a Keeper."); return; } if (a.Type == ActionType.Swap && (n >= Save.Team.Count || n == b.You.TeamIndex || b.Down.Contains(n))) { Toast(b.Down.Contains(n) ? "Too tired to battle." : "Choose someone else."); return; } if (a.Type == ActionType.Move) { var mv = Save.Team[Math.Clamp(b.You.TeamIndex, 0, Save.Team.Count - 1)].Moves; if (b.You.Uses is { } us && us.Any(u => u > 0) && (n >= mv.Count || n >= us.Count || us[n] <= 0)) { Toast("That move is spent."); return; } } b.Choosing = false; b.Menu = 0; b.Line = $"Waiting for {b.FoeName}..."; Net.SendDuelAction(a); Host.Play(Sfx.Click); return; }
        if (a.Type == ActionType.Kindle && b.Them.Level > Save.LevelCap + 4) { Toast("It's too strong to trust you yet. Earn another sigil first.", Ui.Red); return; } if (a.Type == ActionType.Kindle && Save.Oil <= 0) { Toast("Your lantern is out of oil.", Ui.Red); return; } if (a.Type == ActionType.Item && Save.Items.GetValueOrDefault(a.Item) <= 0) { Toast("You don't have one of those."); return; } if (!b.Engine!.IsLegal(0, a, out var why)) { Toast(why); return; }
        if (a.Type == ActionType.Kindle) Save.Oil--; if (a.Type == ActionType.Item) Save.Items[a.Item]--; dirty = true; Host.Play(Sfx.Click); b.Fought.Add(b.Engine.ActiveIndex(0)); b.Push(b.Engine.Resolve(a, b.Engine.NeedsSwap(0) && !b.Engine.NeedsSwap(1) ? null : b.Engine.ChooseAi(1)));
    }
    public static readonly string[] Items = ["salve", "tonic", "starbell"];

    void EndBattle()
    {
        if (Battle is not { } b) return; Battle = null; Hurry = false; idleUntil = clock + 5; Host.Music(Track.Road); dirty = true; if (b.Kind == BattleKind.Duel) { if (b.Result == 0) { Save.DuelsWon++; Announce("Duel won", $"against {b.FoeName}"); Host.Play(Sfx.Win); } else Announce(b.Result == 1 ? "Duel lost" : "A draw", $"{b.FoeName} was a worthy Keeper"); if (Companion is not null) { Companion.Fainting = false; Companion.Faint = 0; if (Save.Team.Count > 0) { Companion.Model = Save.Team[0].Species; Companion.Prismatic = Save.Team[0].Prismatic; } } return; }
        if (b.Wild is { } w) { if (b.Result is 0 or 3) { gone.Add(w.Id); Wild.RemoveAll(x => x.Spawn == w); } else { KithFactory.Heal(w.Kith); if (Wild.FirstOrDefault(x => x.Spawn == w) is { } back) { back.A.Fainting = false; back.Chasing = false; back.A.Home = back.A.Pos; } } }
        if (b.Result == 3 && b.Wild is { } j) { var k = j.Kith; k.BondedAt = Zone is { Name.Length: > 0 } ? Zone.Name : Host.ZoneName; k.BondedBy = Save.Keeper; bool first = !Save.Befriended.Contains(k.Species), team = Save.Add(k); Announce(k.Prismatic ? $"Prismatic {GameData.GetSpecies(k.Species).Name}!" : GameData.GetSpecies(k.Species).Name, team ? first ? "A new friend for your field book" : "joins your team" : "is waiting in your den"); }
        if (b.Rival is { } r && b.Result == 0) { Save.RivalsBeaten++; Save.Done[r.Id] = Unix + 86400; int g = 30 + r.Team.Sum(k => k.Level) * 4; Save.Glimmer += g; var a = Sights.FirstOrDefault(s => s.S == r)?.A; Say(r.Name, a, () => { if (a is not null) a.Hidden = true; }, r.Defeat); Toast($"{r.Name} gives you {g} glimmer.", Ui.Gold); }
        if (b.Elder is { } e) { if (b.Result == 0) { Save.Sigils |= 1 << e.Index; Save.Glimmer += 400; Host.Play(Sfx.Evolve); Announce(e.SigilName, $"Your kith can now reach level {Save.LevelCap}"); b.Foe.Fainting = false; var a = b.Foe; Say(e.Name, a, () => { a.Hidden = true; Elder = null; }, "Yes. That will do nicely.", Save.SigilCount >= 8 ? "That was the last of us. The whole road is lit now, Keeper. Walk it as slowly as you like." : $"The next to seek is {Zones.Elders.First(x => !Save.HasSigil(x.Index)).Name}, in {Zones.Elders.First(x => !Save.HasSigil(x.Index)).ZoneName}."); } else { b.Foe.Fainting = false; } }
        if (b.Result == 1) { int lost = Save.Glimmer * 6 / 100; Save.Glimmer -= lost; foreach (var k in Save.Team) { k.Status = Status.None; k.Hp = Math.Max(k.Hp, KithFactory.MaxHp(k) / 5); } Host.Play(Sfx.Lose); Announce("Your team needs a rest", lost > 0 ? $"You dropped {lost} glimmer on the way" : "Find an aetheryte"); }
        if (Lead() is { } lead) { bool same = b.Ally == Companion && Companion is not null; if (!same || Companion!.Model != lead.Species || Companion.Prismatic != lead.Prismatic) { var pos = b.Ally.Pos; Companion = NewActor(lead); Companion.Pos = pos; } Companion!.Fainting = false; Companion.Elder = false; } Flush(true);
    }
    /// <summary>Shares out xp and glimmer, and returns the line that says so.</summary>
    string Reward(Battle b)
    {
        int found = 0, last = b.Engine?.ActiveIndex(0) ?? 0;
        int xp = b.Foes.Sum(f => KithFactory.XpReward(f, b.Kind == BattleKind.Rival)); if (b.Result == 0) { Save.BattlesWon++; if (b.Kind == BattleKind.Wild) Save.Glimmer += found = 4 + b.Foes[0].Level * 2; Host.Play(Sfx.Win); } else xp = xp * 2 / 3; bool capped = false;
        for (int i = 0; i < Save.Team.Count; i++)
        {
            var k = Save.Team[i]; bool fought = b.Fought.Contains(i); if (k.Hp <= 0) continue; if (k.Level >= Save.LevelCap && k.Level < BattleRules.MaxLevel) { capped |= fought; continue; } string name = KithFactory.DisplayName(k); var g = KithFactory.AddXp(k, i == last ? xp : fought ? xp * 3 / 5 : xp * 2 / 5, Save.LevelCap); if (g.LevelsGained == 0) continue; if (g.EvolvedTo != 0) { Seen(g.EvolvedTo); Save.Befriended.Add(g.EvolvedTo); Host.Play(Sfx.Evolve); Announce($"{name} has grown", $"into {GameData.GetSpecies(g.EvolvedTo).Name}"); Stage.Burst(b.Ally.Mid, 0xFFE9A8, 60, 3.2f, .09f, 1.6f, 1, 0); } else { Host.Play(Sfx.LevelUp); Toast($"{name} reached level {k.Level}", Ui.Gold); } foreach (var m in g.LearnedMoves) Toast($"{name} learned {GameData.GetMove(m).Name}", Ui.Blue); foreach (var m in g.PendingMoves) Learning.Add((k, m));
        }
        if (capped) Toast($"Level {Save.LevelCap} is the limit until your next sigil."); return b.Result == 3 ? $"Your team gains {xp:N0} xp." : $"{KithFactory.DisplayName(Save.Team[Math.Clamp(last, 0, Save.Team.Count - 1)])} gains {xp:N0} xp.{(found > 0 ? $" You find {found} glimmer." : "")}";
    }
    void CompleteTrade(Guid given, Kith got)
    {
        int i = Save.Team.FindIndex(k => k.Id == given); if (i >= 0) Save.Team[i] = got; else { int d = Save.Den.FindIndex(k => k.Id == given); if (d >= 0) Save.Den[d] = got; else Save.Den.Add(got); } Save.Seen.Add(got.Species); Save.Befriended.Add(got.Species); Trade = null; if (i == 0) RefreshCompanion(); dirty = true; Flush(true); Host.Play(Sfx.Bond); Announce(KithFactory.DisplayName(got), "has come to travel with you"); Satchel.Show(Page.Team);
    }
    public (string Title, string Detail) Goal()
    {
        if (!Save.Started) return Starters.Count > 0 ? ("Choose a companion", "Walk up to one and press F") : ("", ""); if (Save.Team.All(k => k.Hp <= 0)) return ("Rest at an aetheryte", "Your team is worn out"); if (Save.Befriended.Count < 2) return ("Befriend a wild kith", Zone is null ? "Head out into the fields" : "Tire it out, then kindle your lantern"); var e = Zones.Elders.FirstOrDefault(x => !Save.HasSigil(x.Index)); if (e is null) return ($"Fill your field book, {Save.Befriended.Count} of {GameData.AllSpecies.Count}", "Something walks between dusk and dawn..."); return ($"Seek {e.Name}", $"{e.ZoneName}, level {e.Level}, by the aetheryte");
    }
}
