using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net;
namespace Kithlight.Game;

public enum Nature { Calm, Curious, Shy, Bold }
public enum Doing { Idle, Stroll, Look, Approach, Retreat, Chase }
public sealed class WildOne { public required WildSpawn Spawn; public required Actor A; /* The other of a pair, never far away */ public Actor? Pal; public Nature Nature; public Doing Doing; public bool Bold => Nature == Nature.Bold; public bool Chasing => Doing == Doing.Chase; public float Think, Since, Cool, Yaw, Lost; public int Shied; public double NextEye; public Vector3 Goal; public string Key => Spawn.Id; }
public sealed class SightActor { public required Sight S; public required Actor A; public bool Hailed; public float Look, Yaw; }
public sealed class FellowKeeper { public required Actor A; public readonly Follower F = new(); public Passerby Body; public NetPlayer? P; public bool Seen; }
public sealed class Dialogue { public string Speaker = ""; public List<string> Pages = new(); public int Page; public float Age; public Action? Done; public Actor? Who; /* Ends by itself if you walk or ride off */ public bool Leash; }
public sealed class TradeState { public required NetPlayer With; public Kith? Mine, Theirs; public bool IReady, TheyReady; }

/// <summary>Kithlight itself: what is around you, what you can do, and what happens next.</summary>
public sealed class KithGame : IDisposable
{
    public readonly IGameHost Host; public readonly Stage Stage; public readonly Settings Cfg; public SaveData Save = new(); public readonly WorldClient Net = new(); public WorldServer? Hosting; public readonly Hud Hud; public readonly Satchel Satchel; /// <summary>What moves and lanterns look like.</summary>
    public readonly BattleFx Fx; public readonly LanternShow Lamp;
    readonly string dir; SaveWriter? writer; /* Why the save could not be opened, for the plugin to tell the player */ public string Trouble { get; private set; } = ""; readonly Random rng, whim = new(11); /* whim: who looks where and wanders when; kept apart so movement never touches battle luck */ double clock, nextScan, nextSave, nextJoin, idleUntil; bool dirty; uint zone; int joinTries;
    public bool Active { get; private set; } public ZoneInfo? Zone { get; private set; } public readonly List<WildOne> Wild = new(); public readonly List<SightActor> Sights = new(); public readonly Dictionary<string, FellowKeeper> Fellows = new(); public Actor? Companion, Guide; public (Actor A, ElderInfo E)? Elder; public readonly List<(Actor A, Kith K)> Starters = new();
    public Battle? Battle; public Dialogue? Talk; public TradeState? Trade; public (int Id, NetPlayer From, InviteKind Kind)? Invitation; public string Prompt = "", PromptWho = ""; Action? promptDo; public readonly List<(string Text, uint Col, float Age)> Toasts = new(); public string Banner = "", BannerSub = ""; public float BannerAge = 99; public bool Hurry, Resting; /// <summary>Moves waiting to be learned, one decision at a time.</summary>
    public readonly List<(Kith K, string Move)> Learning = new(); (int Key, double At) early = (-1, -9); readonly Queue<(string T, string S)> banners = new(); public float Intro = 99, Dt;
    readonly List<WildSpawn> spawnBuf = new(); readonly List<Sight> sightBuf = new(); readonly HashSet<string> gone = new(); readonly Dictionary<string, double> later = new(); readonly List<Actor> all = new(), leaving = new(); readonly Follower heel = new(); Vector3 lastPos; float pace; NetPlayer? duelFoe;
    /// <summary>Too busy for an invitation. Having the satchel open doesn't count.</summary>
    public bool Occupied => Battle is not null || Learning.Count > 0 || Talk is not null || Trade is not null; public bool Free => Battle is null && Learning.Count == 0 && Talk is null && !Satchel.Open; public bool Running => Active && Host.Ready && !Host.Suspended; public double Clock => clock; static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds(); public Func<long>? TimeSource; long Unix => TimeSource?.Invoke() ?? Now;

    public KithGame(IGameHost host, Settings cfg, string dataDir, int? seed = null)
    {
        rng = seed is { } sd ? new Random(sd) : new Random(); Host = host; Cfg = cfg; dir = dataDir; Stage = new Stage(host); Fx = new BattleFx(Stage, host); Lamp = new LanternShow(Stage, host); Fx.PartnerOf = a => Battle?.Spots.FirstOrDefault(s => s.Any(x => x.A == a))?.FirstOrDefault(x => x.A != a && x.On)?.A; Hud = new Hud(this); Satchel = new Satchel(this);
        Net.AutoReconnect = true; Net.CanSettle = () => Battle is null && Learning.Count == 0; Net.TradeSaved += TradeDone; Net.Notice += s => Toast(s); Net.Disconnected += () => { Toast("The shared world went quiet. " + Net.LastError, Ui.Red); Trade = null; Invitation = null; nextJoin = clock + 20; };
        Net.InviteReceived += (id, p, k) => { if (!Active || Occupied || Invitation is not null || !Save.Started || Host.Suspended) { Net.Answer(id, false); return; } Invitation = (id, p, k); Host.Play(Sfx.Alert); }; Net.InviteClosed += (id, why) => { if (Invitation?.Id == id) Invitation = null; if (why != "") Toast(why); };
        Net.DuelTeamRequested += () => { Satchel.Open = false; duelTeam = Save.Team.Take(BattleRules.MaxTeam).Select(KithFactory.Fair).ToList(); Net.SendDuelTeam(duelTeam); }; Net.DuelStarted += StartDuel; Net.DuelTurn += e => Battle?.Push(e); Net.DuelAwaitingAction += swap => { if (Battle is { Kind: BattleKind.Duel }) pendingTurn = swap ? 2 : 1; };
        Net.DuelEnded += (r, why) => { pendingTurn = 0; if (Battle is { Kind: BattleKind.Duel } b) { if (b.Result < 0) { b.Push([new BattleEvent { Kind = EventKind.End, Result = r, Text = why }]); } } else if (why != "") Toast(why); };
        Net.TradeOpened += p => { Trade = new TradeState { With = p }; Satchel.Show(Page.Trade); }; Net.TradeUpdated += (m, t, r1, r2) => { if (Trade is not null) { if (t is not null && Trade.Theirs?.Id != t.Id) Host.Play(Sfx.Open); Trade.Mine = m; Trade.Theirs = t; Trade.IReady = r1; Trade.TheyReady = r2; } }; Net.TradeClosed += w => { if (Trade is not null) { Trade = null; if (Satchel.Page == Page.Trade) Satchel.Show(Page.Keepers); } Toast(w); };
    }
    int pendingTurn;
    public void Toast(string t, uint col = Ui.Cream) { if (t.Length == 0) return; Toasts.RemoveAll(x => x.Text == t); Toasts.Add((t, col, 0)); if (Toasts.Count > 8) Toasts.RemoveAt(0); }
    public void Announce(string t, string sub) { if (BannerAge < 2.4f) { banners.Enqueue((t, sub)); return; } Banner = t; BannerSub = sub; BannerAge = 0; }
    public void Seen(int s, bool prismatic = false) { if (Save.Seen.Add(s)) dirty = true; if (prismatic && Save.PrismaticSeen.Add(s)) dirty = true; }
    public void Touch() => dirty = true;

    public void Toggle() { if (Active) Leave(); else Enter(); }
    public void Enter()
    {
        if (Active || !Host.Ready) return; Trouble = ""; string who = string.Concat($"{Host.Name}@{Host.HomeWorld}".Select(c => char.IsLetterOrDigit(c) || c is '@' or '\'' or '-' ? c : '_')); string path = Path.Combine(dir, "saves", who + ".json"); try { Save = SaveStore.Load(path); } catch (SaveBlockedException e) { Trouble = e.Message; return; }
        Active = true; Save.Keeper = Host.Name; var w = writer = new SaveWriter(path); var mine = Save; Net.UseSave(mine, () => w.Now(mine)); if (Save.Note != "") Toast(Save.Note, Ui.Red);
        Intro = 0; Host.Play(Sfx.Kindle); zone = 0; nextScan = 0; nextJoin = clock + 2; joinTries = 0; Host.Volume(Cfg.SfxVolume, Cfg.MusicVolume, Cfg.MuteGameMusic); Host.Music(Track.Road); if (Save.Team.Count > 0) { Companion = NewActor(Lead()!); heel.Reset(); }
    }
    public void Leave() { if (!Active) return; Abandon(2); Learning.Clear(); Flush(true); writer?.Dispose(); writer = null; Active = false; Battle = null; Talk = null; Trade = null; Invitation = null; Satchel.Open = false; ClearWorld(); Companion = null; Net.Disconnect(); StopHosting(); Host.Music(Track.None); Host.ShowNativeHud(true); Host.Volume(Cfg.SfxVolume, Cfg.MusicVolume, false); Cfg.Save(Path.Combine(dir, "settings.json")); }
    public void Dispose() { Leave(); Net.Dispose(); }
    public void SaveSettings() { Cfg.Save(Path.Combine(dir, "settings.json")); Host.Volume(Cfg.SfxVolume, Cfg.MusicVolume, Active && Cfg.MuteGameMusic); }
    /// <summary>Writes the save if anything changed: in the background while playing, and at once when it matters.</summary>
    void Flush(bool force = false) { if (writer is not { } w) return; if (w.Problem is { } bad) { dirty = true; Toast(bad, Ui.Red); } if (!dirty && !force) return; nextSave = clock + 20; if (!force) { w.Later(Save); dirty = false; } else if (w.Now(Save)) dirty = false; else { dirty = true; Toast(w.Problem ?? "", Ui.Red); } }
    /// <summary>Lets something of ours fade away instead of blinking out.</summary>
    void Retire(Actor a) { a.Hidden = true; if (!leaving.Contains(a)) leaving.Add(a); }
    void ClearWorld() { leaving.Clear(); later.Clear(); Wild.Clear(); Sights.Clear(); Fellows.Clear(); Elder = null; Guide = null; Starters.Clear(); Lamp.Clear(); Fx.Clear(); Stage.Clear(); }
    Actor NewActor(Kith k) => new() { Model = k.Species, Prismatic = k.Prismatic, Elder = k.Elder, Pos = Host.PlayerPos, Seed = (k.Id.GetHashCode() & 1023) / 100f, Fade = 0 };
    public void SetCompanion(int i) { if (i <= 0 || i >= Save.Team.Count) return; (Save.Team[0], Save.Team[i]) = (Save.Team[i], Save.Team[0]); RefreshCompanion(); }
    public void RefreshCompanion() { dirty = true; if (Save.Team.Count == 0) { Companion = null; return; } var pos = Companion?.Pos; Companion = NewActor(Lead()!); if (pos is { } p) Companion.Pos = p; else heel.Reset(); Stage.Burst(Companion.Mid, 0xFFD98A, 14, 1.6f, .06f, .7f, 1, 0); }

    // --- Shared world ---
    public void Join(string host, int port, string pw) { if (host.Trim() == "") { Toast("Type a world address first."); return; } Net.Connect(host.Trim(), port, pw, Host.Name, Host.HomeWorld); }
    public void StartHosting() { try { StopHosting(); Hosting = new WorldServer(Cfg.HostPort, Cfg.HostPassword, 64) { LedgerPath = Path.Combine(dir, "world", "trades.log") }; Hosting.Start(); Join("127.0.0.1", Cfg.HostPort, Cfg.HostPassword); Toast($"Your world is open on port {Cfg.HostPort}.", Ui.Green); } catch (System.Net.Sockets.SocketException) { Hosting?.Dispose(); Hosting = null; Toast("That port is already in use.", Ui.Red); } }
    public void StopHosting() { Hosting?.Dispose(); Hosting = null; }

    // --- Every frame ---
    public void Update(float dt)
    {
        dt = Math.Clamp(dt, 0, .1f); Dt = dt; clock += dt; Net.Poll(); if (!Active) return; if (!Host.Ready) { Leave(); return; }
        if (Net.State == NetState.Offline && Net.WorthRetrying && Cfg.AutoJoin && Cfg.Host != "" && Hosting is null && clock > nextJoin && Save.Started) { nextJoin = clock + Math.Min(300, 20 * Math.Pow(2, joinTries++)); Join(Cfg.Host, Cfg.Port, Cfg.Password); } if (Net.State == NetState.Online) joinTries = 0;
        Net.SetPresence(Host.Suspended ? 0 : Host.Territory, Host.CurrentWorld, Host.Instance, Save.Started ? Save.Team.FirstOrDefault() : null, Occupied || !Save.Started); Host.ShowNativeHud(Host.Suspended || !Cfg.HideHud);
        Host.WantKeys(!Host.Suspended && (Battle is not null || Invitation is not null || Learning.Count > 0), !Host.Suspended && (Satchel.Open || Battle is not null)); if (Host.Suspended) { Prompt = ""; if (Satchel.Open) Satchel.Open = false; if (clock > nextSave) Flush(); return; }
        Intro += dt; BannerAge += dt; if (BannerAge > 2.8f && banners.TryDequeue(out var nb)) { Banner = nb.T; BannerSub = nb.S; BannerAge = 0; } for (int i = Toasts.Count - 1; i >= 0; i--) { var t = Toasts[i]; t.Age += dt; if (t.Age > 5) Toasts.RemoveAt(i); else Toasts[i] = t; }
        if (Host.Territory != zone) NewZone(); if (clock > nextSave) Flush(); if (clock > nextScan) { nextScan = clock + .8; Scan(); }
        if (Host.Pressed(GameKey.Satchel) && Battle is null && Talk is null && Learning.Count == 0 && Save.Started) { if (Satchel.Open) Satchel.Close(); else Satchel.Show(Trade is not null ? Page.Trade : Page.Team); } if (Host.Pressed(GameKey.Back)) { if (Satchel.Open) Satchel.Back(); else if (Battle is { Choosing: true } cb && (cb.Menu != BattleMenu.Moves || cb.Slot == 1 && cb.Plan[0] is not null)) Choose(8); /* only ever back, never away */ else TakeBack(); }
        var stepped = Host.PlayerPos - lastPos; stepped.Y = 0; lastPos = Host.PlayerPos; if (dt > 0) pace += (MathF.Min(12, stepped.Length() / dt) - pace) * MathF.Min(1, dt * 6); Stage.Gather(all, Host.PlayerPos);
        TickWild(dt); TickCompanion(dt); TickFellows(dt); foreach (var s in Sights) TickSight(s, dt);
        if (Guide is not null) { Guide.Face(Host.PlayerPos, dt, 4); Stage.Settle(Guide, dt); } if (Elder is { } el) { if (Battle?.Foe != el.A) { el.A.Face(Host.PlayerPos, dt, 1.5f); Stage.Settle(el.A, dt); } } foreach (var s in Starters) { s.A.Face(Host.PlayerPos, dt, 4); Stage.Settle(s.A, dt); }
        if (!Save.Started) Opening(); if (Talk is not null) TickTalk(dt); else if (Battle is not null) TickBattle(dt); else if (Learning.Count > 0) { Prompt = ""; for (int i = 0; i < 5; i++) if (Host.Pressed(GameKey.D1 + i)) { Learn(i); break; } } else FindPrompt();
        if (Invitation is { } iv) { if (Host.Pressed(GameKey.D1)) AnswerInvite(true); else if (Host.Pressed(GameKey.D2)) AnswerInvite(false); }
        all.Clear(); foreach (var w in Wild) { all.Add(w.A); if (w.Pal is { } pal) all.Add(pal); } all.AddRange(Sights.Select(s => s.A)); all.AddRange(Fellows.Values.Select(f => f.A)); all.AddRange(Starters.Select(s => s.A)); if (Companion is not null) all.Add(Companion); if (Guide is not null) all.Add(Guide); if (Elder is { } e2) all.Add(e2.A); leaving.RemoveAll(a => !a.Hidden || a.Fade < .03f); all.AddRange(leaving); if (Battle is not null) { foreach (var s in Battle.All) if (s.V.Species > 0 && !all.Contains(s.A)) all.Add(s.A); } if (Lamp.Prop is { } lit) all.Add(lit); float quick = dt * (Hurry ? Battle.Haste : 1); Fx.Tick(quick); Lamp.Tick(quick); Stage.Tick(all, quick);
    }
    public void AnswerInvite(bool yes) { if (Invitation is not { } i) return; Net.Answer(i.Id, yes); Invitation = null; }
    public void Draw() { if (!Active || !Host.Ready || Host.Suspended) return; Stage.Draw(all); Hud.Draw(); }

    bool Near(Actor a, float r) { var d = a.Pos - Host.PlayerPos; return d.X * d.X + d.Z * d.Z < r * r && MathF.Abs(d.Y) < 6; }
    static float Flat(Vector3 a, Vector3 b) { a -= b; return MathF.Sqrt(a.X * a.X + a.Z * a.Z); }
    void NewZone()
    {
        Abandon(Battle?.Kind == BattleKind.Rival ? 1 : 2); zone = Host.Territory; ClearWorld(); Talk = null; Zone = Zones.Get(zone, Host.FieldZone); idleUntil = clock + 4; heel.Reset(); if (Companion is not null) { Companion.Pos = Host.PlayerPos; Companion.Fade = 0; } string n = Zone is { Name.Length: > 0 } ? Zone.Name : Host.ZoneName;
        if (Save.Started) Announce(n, Zone is null ? "No wild kith here. A good place to rest." : $"Wild kith, levels {Zone.MinLevel}-{Zone.MaxLevel}");
    }
    void Scan()
    {
        Resting = Host.Aetheryte is { } ae && Vector3.Distance(ae, Host.PlayerPos) < 14; if (Zone is null || !Save.Started) return; var p = Host.PlayerPos; bool night = Host.EorzeaHour is < 6 or >= 18; long now = Unix; foreach (var k in Save.Done.Where(x => x.Value < now).Select(x => x.Key).ToList()) { Save.Done.Remove(k); dirty = true; }
        Spawner.SpawnsNear(zone, Host.Instance, p.X, p.Z, now, night, 48, spawnBuf); Wild.RemoveAll(w => { bool out_ = Battle?.Wild != w.Spawn && (gone.Contains(w.Key) || Vector3.Distance(w.A.Pos, p) > 75 || (!spawnBuf.Any(s => s.Id == w.Key) && Flat(w.A.Pos, p) > 20)); if (out_) { Retire(w.A); if (w.Pal is { } pal) Retire(pal); } return out_; });
        int tries = clock < idleUntil + 3 ? 4 : 2; foreach (var s in spawnBuf.OrderBy(s => (s.X - p.X) * (s.X - p.X) + (s.Z - p.Z) * (s.Z - p.Z)).Take(9))
        {
            if (tries == 0) break; if (Wild.Count >= 9 || gone.Contains(s.Id) || later.GetValueOrDefault(s.Id) > clock || Wild.Any(w => w.Key == s.Id) || (s.X - p.X) * (s.X - p.X) + (s.Z - p.Z) * (s.Z - p.Z) < 64) continue; tries--; var a = NewActor(s.Kith); a.Yaw = s.Facing; a.FadeRate = 2.2f;
            // Never inside a wall, on a sliver of ledge or somewhere you couldn't walk to. The view may be different later, so look again then.
            if (!Stage.Place(a, s.X, s.Z, p.Y) || Stage.Crowded(a, a.Pos, .8f, out _) || !Stage.Roomy(a.Pos, a.Radius) || !Stage.Reachable(a.Pos, p)) { later[s.Id] = clock + 20; continue; } Wild.Add(new WildOne { Spawn = s, A = a, Pal = s.Partner is { } two ? PlacePal(two, a) : null, Goal = a.Pos, Yaw = a.Yaw, Think = whim.NextSingle() * 6, Nature = NatureOf(s.Kith, Save.Team.Count > 0 ? Save.Team[0].Level : 5) });
        }
        Spawner.SightsNear(zone, Host.Instance, p.X, p.Z, now, 44, sightBuf); Sights.RemoveAll(s => { bool out_ = Battle?.Rival != s.S && Talk?.Who != s.A && (Save.Done.ContainsKey(s.S.Id) || Vector3.Distance(s.A.Pos, p) > 70); if (out_) Retire(s.A); return out_; }); tries = 2;
        foreach (var s in sightBuf) { if (tries == 0) break; if (Sights.Count >= 8 || Save.Done.ContainsKey(s.Id) || later.GetValueOrDefault(s.Id) > clock || Sights.Any(x => x.S.Id == s.Id)) continue; tries--; var a = new Actor { Model = s.Kind == SightKind.Rival ? KithModels.Rival + (int)s.Element : KithModels.Pickup + s.Item switch { "paper" => 0, "glimmer" => 1, "salve" => 2, "tonic" => 3, "starbell" => 4, _ => 0 }, Yaw = s.Facing, Seed = s.X % 5, Fade = 0, FadeRate = 3 }; if (!Stage.Place(a, s.X, s.Z, p.Y) || !Stage.Roomy(a.Pos, .5f) || !Stage.Reachable(a.Pos, p)) { later[s.Id] = clock + 20; continue; } Sights.Add(new SightActor { S = s, A = a, Yaw = s.Facing }); }
        if (Zones.ElderIn(zone) is { } el && !Save.HasSigil(el.Index)) { if (Elder is null && Host.Aetheryte is { } at && later.GetValueOrDefault("elder") <= clock) { later["elder"] = clock + 6; var a = new Actor { Model = el.Species, Elder = true, Scale = 2.1f, Fade = 0 }; for (int i = 0; i < 12 && Elder is null; i++) { float ang = .8f + i * 1.6f; if (Stage.Place(a, at.X + MathF.Cos(ang) * 17, at.Z + MathF.Sin(ang) * 17, at.Y) && (i > 7 || Stage.Roomy(a.Pos, 1.5f) && Stage.Reachable(a.Pos, at))) Elder = (a, el); } } } else if (Battle?.Elder is null && (Elder is not { } last || Talk?.Who != last.A)) Elder = null;
    }

    /// <summary>The first kith able to walk with you.</summary>
    Kith? Lead() => Save.Team.FirstOrDefault(k => k.Hp > 0) ?? Save.Team.FirstOrDefault();
    /// <summary>Decides a waiting move: 0-3 replaces that move, 4 keeps things as they are.</summary>
    public void Learn(int slot)
    {
        if (Learning.Count == 0) return; var (k, key) = Learning[0]; Learning.RemoveAt(0); string n = KithFactory.DisplayName(k), m = GameData.GetMove(key).Name;
        if (slot is >= 0 and < 4 && slot < k.Moves.Count) { string old = GameData.GetMove(k.Moves[slot]).Name; k.Moves[slot] = key; Toast($"{n} forgot {old} and learned {m}!", Ui.Gold); Host.Play(Sfx.LevelUp); } else { Toast($"{n} did not learn {m}. You can still teach it from the satchel."); Host.Play(Sfx.Click); } dirty = true;
    }
    /// <summary>How a wild kith behaves around people: its temperament first, coloured by its element and by how it measures up to yours.</summary>
    public static Nature NatureOf(Kith k, int lead)
    {
        var up = GameData.TemperamentStats(k.Temperament).Up; var sp = GameData.GetSpecies(k.Species); bool fierce = sp.Primary is Element.Fire or Element.Shadow or Element.Venom or Element.Storm, gentle = sp.Primary is Element.Water or Element.Plant or Element.Ice or Element.Wind, small = k.Level <= lead - 6;
        int bold = (up == Stat.Might ? 3 : up == Stat.Swift ? 1 : up == Stat.Ward ? -1 : 0) + (fierce ? 2 : 0) - (small ? 3 : 0), shy = (up == Stat.Ward ? 3 : up == Stat.Swift ? 2 : 0) + (gentle ? 1 : 0) + (small ? 2 : 0) + (sp.Rarity == Rarity.Rare ? 1 : 0);
        return bold >= 3 ? Nature.Bold : shy >= 3 ? Nature.Shy : up == Stat.Spirit || sp.Primary is Element.Mind or Element.Light ? Nature.Curious : Nature.Calm;
    }
    void Do(WildOne w, Doing d) { w.Doing = d; w.Since = 0; w.Lost = 0; if (d == Doing.Idle) { w.Yaw = w.A.Yaw; w.Think = 2 + whim.NextSingle() * 6; } }
    void TickWild(float dt)
    {
        foreach (var w in Wild) { if (Battle?.Wild != w.Spawn) w.A.Hidden = Battle is not null && Flat(w.A.Pos, Battle.Centre) < 11; if (Battle is null || !Battle.All.Any(x => x.A == w.Pal)) TickPal(w, dt); } int strolling = Wild.Count(w => w.Doing == Doing.Stroll); var you = Host.PlayerPos; bool peace = !Free || Invitation is not null || clock < idleUntil || Host.Mounted;
        foreach (var w in Wild)
        {
            if (Battle?.Wild == w.Spawn) continue; var a = w.A; float d = Flat(a.Pos, you), near = d - a.Radius; bool level = MathF.Abs(a.Pos.Y - you.Y) < 4; w.Since += dt; w.Cool -= dt;
            // Noticing you takes a clear line of sight, and only once it has finished with the last surprise.
            if (w.Doing is Doing.Idle or Doing.Stroll && !peace && w.Cool <= 0 && near < 9 && level && a.Fade > .6f && clock >= w.NextEye) { w.NextEye = clock + .6; if (Stage.Clear(a.Mid, you + new Vector3(0, 1.3f, 0))) { Do(w, Doing.Look); if (w.Bold && Cfg.BoldKith) { Host.Play(Sfx.Alert); Stage.Float(a.Top, "!", Ui.Gold, 46, a); } } }
            if (peace && w.Doing is Doing.Look or Doing.Approach or Doing.Retreat or Doing.Chase) { if (peace) { Do(w, Doing.Idle); w.Cool = MathF.Max(w.Cool, 2); } }
            switch (w.Doing)
            {
                case Doing.Look:
                    a.Face(you, dt, 5); Stage.Settle(a, dt); if (w.Since < .85f) break; if (near > 12) { Do(w, Doing.Idle); break; }
                    if (w.Bold && Cfg.BoldKith && level) Do(w, Doing.Chase); else if (w.Nature == Nature.Curious && near > 2.6f) Do(w, Doing.Approach); else if (w.Nature == Nature.Shy && w.Shied < 2 && near < 7 && (pace > 2 || near < 2.5f)) { if (Backstep(w, you)) { w.Shied++; Do(w, Doing.Retreat); } else w.Shied = 9; } else if (w.Since > 4.5f) { if (near < 5) break; Do(w, Doing.Idle); w.Cool = 5; w.Shied = 0; } break;
                case Doing.Approach:
                    a.Face(you, dt, 4); if (near > 2.3f && w.Since < 7) { if (!Stage.Move(a, you, 1.7f + a.Radius * .4f, dt, false) || Walled(w, you, dt)) w.Since = 7; } else { Stage.Settle(a, dt); if (w.Since > 11) { Do(w, Doing.Idle); w.Cool = 14; } } if (near > 13) { Do(w, Doing.Idle); w.Cool = 6; } break;
                case Doing.Retreat:
                    if (w.Since > 2.4f || Flat(a.Pos, w.Goal) < .3f || !Stage.Move(a, w.Goal, 3.1f, dt, false)) Do(w, Doing.Look); break;
                case Doing.Chase:
                    // A fair chase: slower than your run, never over a cliff or through a wall, and it tires.
                    if (!Cfg.BoldKith || near > 13 || !level || w.Since > 8 || Flat(a.Pos, a.Home) > 22 || !Stage.Move(a, you, 4.1f, dt, false) || Walled(w, you, dt)) { Do(w, Doing.Idle); w.Cool = 14; w.Think = 2.5f; break; } if (near < 1.4f && a.Speed >= 0) { StartWild(w); return; } break;
                case Doing.Stroll:
                    if (w.Since > 9 || Flat(a.Pos, w.Goal) < .25f || !Stage.Move(a, w.Goal, 1 + MathF.Min(.8f, a.Radius * .5f), dt, false)) Do(w, Doing.Idle); break;
                default:
                    if (Battle is { } b && Flat(a.Pos, b.Centre) < 18) a.Face(b.Centre, dt, 3); else if (near < 5 && level) a.Face(you, dt, 3); else a.Turn(w.Yaw, dt, 2.2f); Stage.Settle(a, dt); if ((w.Think -= dt) > 0 || a.Hidden) break;
                    if (Stage.Crowded(a, a.Pos, .25f, out var away)) { w.Goal = a.Pos + Vector3.Normalize(away + new Vector3(.001f, 0, 0)) * (1.2f + a.Radius); if (Stage.Stroll(a, w.Goal, out w.Goal)) Do(w, Doing.Stroll); else w.Think = 1; break; }
                    // Far from you nobody would notice more than a glance; close by, only a few wander at once.
                    if (whim.NextSingle() < .35f || d > 45) { w.Yaw = a.Yaw + (whim.NextSingle() - .5f) * 2.6f; w.Think = 2 + whim.NextSingle() * 4; break; } if (strolling >= 1 + Wild.Count / 4) { w.Think = .8f + whim.NextSingle() * 2; break; }
                    float ang = whim.NextSingle() * MathF.Tau, r = 1 + whim.NextSingle() * 4; var to = a.Home + new Vector3(MathF.Cos(ang) * r, 0, MathF.Sin(ang) * r); var gap = to - a.Pos; gap.Y = 0; float len = gap.Length(); if (len > 6) to = a.Pos + gap * (6 / len);
                    if (len > .8f && !Stage.Crowded(a, to, .7f, out _) && !Wild.Any(o => o != w && Flat(o.Goal, to) < o.A.Radius + a.Radius + .7f) && Stage.Stroll(a, to, out w.Goal)) { Do(w, Doing.Stroll); strolling++; } else w.Think = 1 + whim.NextSingle() * 1.5f; break;
            }
        }
    }
    /// <summary>Stands the second of a pair beside the first, or nowhere if there is no room. It will still turn up when a battle begins.</summary>
    Actor? PlacePal(Kith k, Actor by)
    {
        var a = NewActor(k); a.FadeRate = by.FadeRate; Stage.Warp(a, by.Pos); foreach (float turn in new[] { 1.6f, -1.6f, 2.6f, -2.6f }) { float t = by.Yaw + turn, d = by.Radius + a.Radius + .7f; var q = by.Pos + new Vector3(MathF.Sin(t) * d, 0, MathF.Cos(t) * d); if (Stage.Crowded(a, q, .2f, out _) || !Stage.Stroll(a, q, out var at)) continue; Stage.Warp(a, at); a.Yaw = by.Yaw; a.Home = at; return a; } return null;
    }
    /// <summary>The second of a pair keeps near the first and looks where it looks.</summary>
    void TickPal(WildOne w, float dt)
    {
        if (w.Pal is not { } a) return; var o = w.A; a.Hidden = o.Hidden || Battle?.Wild == w.Spawn; if (a.Hidden) { Stage.Settle(a, dt); return; } float gap = a.Radius + o.Radius + .7f, d = Flat(a.Pos, o.Pos); bool go = d > gap + (a.Speed > .3f ? .25f : 1.3f);
        if (go) { var to = o.Pos + (a.Pos - o.Pos) * (gap / d); if (Stage.Move(a, to, MathF.Max(1.3f, o.Speed * 1.15f), dt, false)) return; } else a.Turn(o.Yaw, dt, 2); Stage.Settle(a, dt); if (d > 16) { a.Hidden = true; if (a.Fade < .05f && PlacePal(w.Spawn.Partner!, o) is { } again) w.Pal = again; }
    }
    /// <summary>Has something solid come between them for a while?</summary>
    bool Walled(WildOne w, Vector3 you, float dt) { if (clock >= w.NextEye) { w.NextEye = clock + .4; w.Lost = Stage.Clear(w.A.Mid, you + new Vector3(0, 1, 0)) ? 0 : w.Lost + 1; } return w.Lost >= 2; }
    bool Backstep(WildOne w, Vector3 you)
    {
        var a = w.A; var back = a.Pos - you; back.Y = 0; back = back.LengthSquared() < .01f ? new(0, 0, 1) : Vector3.Normalize(back); foreach (float turn in new[] { .25f, -.45f, 1f, -1.2f }) { var to = a.Pos + Vector3.Transform(back, Quaternion.CreateFromAxisAngle(Vector3.UnitY, turn)) * 3.6f; if (Flat(to, a.Home) < 12 && !Stage.Crowded(a, to, .4f, out _) && Stage.Stroll(a, to, out w.Goal)) return true; } return false;
    }
    void TickSight(SightActor s, float dt)
    {
        var a = s.A; if (Battle is { KeeperPlace: { } stand } b && b.Rival == s.S) { if (Flat(a.Pos, stand) > .3f) { Stage.Move(a, stand, 3.6f, dt); return; } a.Face(b.Centre, dt, 4); Stage.Settle(a, dt); return; }
        if (s.S.Kind == SightKind.Rival) { if (Near(a, 9) || Talk?.Who == a) { a.Face(Host.PlayerPos, dt, 4); if (!s.Hailed && !a.Hidden && Free) { s.Hailed = true; Host.Play(Sfx.Alert); } } else { if ((s.Look -= dt) <= 0) { s.Look = 3 + whim.NextSingle() * 5; s.Yaw = s.S.Facing + (whim.NextSingle() - .5f) * 1.8f; } a.Turn(s.Yaw, dt, 2); } } Stage.Settle(a, dt);
    }

    /// <summary>Walks a companion at its Keeper's side. It keeps to the path they took, a little behind and to one side where there is room, and makes itself at home when they stop.</summary>
    void Follow(Actor a, Follower f, Vector3 lead, float rot, bool hide, bool mine, float dt)
    {
        float r = a.Radius, gap = 1.1f + r * 1.25f, wide = .65f + r; bool walked = f.Trail.Lay(lead); if (!walked) f.Lost = true; if (dt > 0) { float v = f.Known ? MathF.Min(14, Flat(lead, f.Last) / dt) : 0; f.Lead += (v - f.Lead) * MathF.Min(1, dt * 8); } f.Last = lead; f.Known = true;
        if (hide) { a.Hidden = true; f.Lost = true; Stage.Settle(a, dt); return; } if (f.Lost) { if (a.Fade > .06f) { a.Hidden = true; Stage.Settle(a, dt); return; } Rejoin(a, f, lead, rot, gap, wide); return; } a.Hidden = false;
        float flat = Flat(a.Pos, lead), end = f.Trail.End; f.S = Math.Clamp(f.S, f.Trail.Start, end); while (f.S + .25f <= end && Flat(f.Trail.At(f.S + .25f), a.Pos) <= Flat(f.Trail.At(f.S), a.Pos) + .001f) f.S += .25f;
        if (flat > 30 || MathF.Abs(a.Pos.Y - lead.Y) > 16) { f.Lost = true; return; }
        // The leader doubled back or circled: cut across if the way is open.
        if (f.Going && end - f.S > flat * 1.5f + 2 && flat < 9 && MathF.Abs(a.Pos.Y - lead.Y) < .9f && clock >= f.NextCut) { f.NextCut = clock + .5; if (Stage.Clear(a.Pos + new Vector3(0, .8f, 0), lead + new Vector3(0, .8f, 0))) f.S = MathF.Max(f.S, end - gap); }
        bool apart = MathF.Abs(a.Pos.Y - lead.Y) > 2.2f && !a.InAir; if (!f.Going) { if (flat > gap + (f.Lead > 2.5f ? .9f : 1.7f) || apart && f.Lead < 1) { f.Going = true; f.Stepping = false; f.Stuck = 0; f.Probe = 0; } else { Idle(a, f, lead, rot, gap, wide, mine, dt); return; } }
        float left = end - gap - f.S, ahead = MathF.Min(f.S + 1.3f + a.Speed * .28f, MathF.Max(end - gap, f.S)); var at = f.Trail.At(ahead); float on = MathF.Min(f.S + 1.3f, end); var dir = f.Trail.At(MathF.Min(end, on + .5f)) - f.Trail.At(on - .8f); dir.Y = 0; dir = dir.LengthSquared() < .01f ? new(MathF.Sin(rot), 0, MathF.Cos(rot)) : Vector3.Normalize(dir); var beside = new Vector3(dir.Z, 0, -dir.X) * f.Side * wide;
        // Beside the path where there is room; on it through doors and along bridges.
        f.Closed -= a.Speed * dt; if ((f.Probe -= a.Speed * dt) <= 0) { f.Probe = mine ? 1.2f : 2.2f; if (f.Closed <= 0) { var from = a.Pos + new Vector3(0, .75f, 0); var to = at + beside + new Vector3(0, .75f, 0); var on2 = to - from; float l = on2.Length(); if (l > .3f && !Stage.Clear(from, to + on2 / l * (r + .5f))) Narrow(f); else f.OpenTo = 1; } }
        f.Open += Math.Clamp(f.OpenTo - f.Open, -5 * dt, 2.5f * dt); var goal = at + beside * f.Open; float speed = Math.Clamp(f.Lead + left * 1.5f, 1.4f, 13); // On the inside of a sharp corner the nearest bit of path can fall behind; reaching the mark counts as passing it.
        if (Flat(a.Pos, goal) < 1) f.S = MathF.Max(f.S, ahead - .5f); if (!apart && Flat(a.Pos, goal) < .3f && f.Lead < .4f && left < .8f || left < .2f && f.Lead < .4f && flat < gap + wide + .3f && !apart) { f.Going = false; f.Wait = 1.2f + whim.NextSingle() * 2; f.Yaw = rot; f.WatchLead = whim.Next(2) == 0; Stage.Settle(a, dt); return; }
        a.OffPath = false; Stage.Move(a, goal, speed, dt, true, f.Trail.At(f.S + 1).Y, MathF.Min(f.Trail.At(f.S + 3).Y, f.Trail.At(f.S + 6).Y)); if (a.OffPath && f.Open > .15f) { Narrow(f); f.Open *= .3f; }
        if (a.Speed < .35f && (flat > gap + 3 || apart)) { if ((f.Stuck += dt) > 2.5f) f.Lost = true; } else f.Stuck = 0;
    }
    static void Narrow(Follower f) { if (f.OpenTo == 0 || f.Open < .1f) f.Side = -f.Side; f.OpenTo = 0; f.Closed = 2.4f; }
    /// <summary>Left behind for good, or just climbed down from a mount: fade in beside the Keeper.</summary>
    void Rejoin(Actor a, Follower f, Vector3 lead, float rot, float gap, float wide)
    {
        Vector3 back = new(-MathF.Sin(rot), 0, -MathF.Cos(rot)), side = new(-back.Z, 0, back.X), best = lead; foreach (var to in new[] { back * gap + side * wide * f.Side, back * gap - side * wide * f.Side, side * (gap + .3f), -side * (gap + .3f), back * gap }) { var q = lead + to; if (!Stage.Floor(q.X, q.Z, lead.Y, out var y, 3) || MathF.Abs(y - lead.Y) > 1.5f || !Stage.Clear(lead + new Vector3(0, .9f, 0), new(q.X + to.X * .3f, y + .8f, q.Z + to.Z * .3f))) continue; best = new(q.X, y, q.Z); break; }
        if (best == lead && Stage.Floor(lead.X, lead.Z, lead.Y, out var ly, 4)) best.Y = ly; Stage.Warp(a, best); a.Yaw = Actor.Wrap(rot); a.Hidden = false; a.Fade = 0; f.Lost = f.Going = f.Stepping = false; f.Trail.Clear(); f.Trail.Lay(lead); f.S = f.Trail.End; f.Open = f.OpenTo = 1; f.Stuck = f.InWay = 0; f.Wait = 1.5f; f.Yaw = a.Yaw;
    }
    /// <summary>Is it standing between the camera and your character?</summary>
    bool InView(Actor a, Vector3 at, Vector3 lead)
    {
        var cam = Host.View.CameraPos; var line = lead - cam; var to = at - cam; float q = line.X * line.X + line.Z * line.Z; if (q < .5f) return false; float t = (to.X * line.X + to.Z * line.Z) / q; if (t is < 0 or > .97f) return false; float off = MathF.Abs(to.X * line.Z - to.Z * line.X) / MathF.Sqrt(q); return off < a.Radius + .3f && cam.Y + (lead.Y + .1f - cam.Y) * t < at.Y + a.Top.Y - a.Pos.Y;
    }
    void Idle(Actor a, Follower f, Vector3 lead, float rot, float gap, float wide, bool mine, float dt)
    {
        float r = a.Radius, flat = Flat(a.Pos, lead); if (f.Stepping) { f.Step -= dt; if (f.Step <= 0 || Flat(a.Pos, f.Goal) < .15f || !Stage.Move(a, f.Goal, flat < r + .6f ? 2.6f : 1.5f, dt, false)) { f.Stepping = false; f.Wait = 2 + whim.NextSingle() * 4; f.Yaw = a.Yaw; } return; }
        // Don't stand on anyone's toes, or in your view.
        bool toes = flat < r + .55f; if (mine && InView(a, a.Pos, lead)) f.InWay += dt; else f.InWay = 0; if ((toes || f.InWay > 1.1f) && f.Probe <= 0) { f.Probe = .5f; float now = MathF.Atan2(a.Pos.X - lead.X, a.Pos.Z - lead.Z); foreach (float turn in toes ? new[] { 0, .7f, -.7f, 1.5f, -1.5f, 2.3f } : [.9f, -.9f, 1.4f, -1.4f, 2f, -2f]) if (Go(now + turn, gap)) { f.InWay = 0; return; } } f.Probe -= dt;
        bool Go(float ang, float dist) { var to = lead + new Vector3(MathF.Sin(ang), 0, MathF.Cos(ang)) * dist; if (mine && InView(a, to, lead) || Stage.Crowded(a, to, .1f, out _) || !Stage.Stroll(a, to, out f.Goal)) return false; f.Stepping = true; f.Step = 3; return true; }
        if (f.WatchLead) a.Face(lead, dt, 3); else a.Turn(f.Yaw, dt, 2.5f); Stage.Settle(a, dt); if ((f.Wait -= dt) > 0) return; f.Wait = 2.5f + whim.NextSingle() * 4.5f; int pick = whim.Next(11); f.WatchLead = pick < 4; if (pick is >= 4 and < 6) f.Yaw = rot; else if (pick is 6 or 7) f.Yaw = a.Yaw + (whim.NextSingle() - .5f) * 2.6f; else if (pick > 7) { float ang = MathF.Atan2(a.Pos.X - lead.X, a.Pos.Z - lead.Z) + (whim.NextSingle() - .5f) * 1.1f; Go(ang, Math.Clamp(flat + (whim.NextSingle() - .5f) * 1.2f, r + 1, gap + 1)); }
    }
    void TickCompanion(float dt) { if (Companion is null) return; if (Battle is not null) { heel.Trail.Lay(Host.PlayerPos); heel.Last = Host.PlayerPos; heel.Going = heel.Stepping = false; if (Battle.Spots[0].Any(x => x.A == Companion)) return; } Follow(Companion, heel, Host.PlayerPos, Host.PlayerRot, Host.Mounted || Battle is not null || Save.Team.All(k => k.Hp <= 0), true, dt); }
    void TickFellows(float dt)
    {
        foreach (var f in Fellows.Values) f.Seen = false; if (Net.State == NetState.Online && Net.Nearby.Count > 0) foreach (var o in Host.Others) foreach (var p in Net.Nearby.Values) if (p.Name == o.Name && p.HomeWorld == o.World) { string k = p.Name + "@" + p.HomeWorld; if (!Fellows.TryGetValue(k, out var f)) Fellows[k] = f = new FellowKeeper { A = new Actor { Pos = o.Pos, Fade = 0, Seed = p.Id % 9 } }; f.Body = o; f.P = p; f.Seen = true; f.A.Model = Math.Max(1, p.CompanionSpecies); f.A.Prismatic = p.CompanionPrismatic; Follow(f.A, f.F, o.Pos, o.Rot, p.CompanionSpecies == 0 || Battle is { Kind: BattleKind.Duel } && (p.Busy || p.Id == duelFoe?.Id), false, dt); }
        foreach (var k in Fellows.Where(f => !f.Value.Seen).Select(f => f.Key).ToList()) { Retire(Fellows[k].A); Fellows.Remove(k); }
    }

    // --- Things you can walk up to ---
    void FindPrompt()
    {
        Prompt = ""; promptDo = null; if (Satchel.Open || Host.Mounted || Invitation is not null) return; float best = 99; void Offer(float d, float reach, string t, string who, Action a, float first = 0) { if (d < reach && d - first < best) { best = d - first; Prompt = t; PromptWho = who; promptDo = a; } }
        foreach (var s in Starters) Offer(Flat(s.A.Pos, Host.PlayerPos), 2.4f, $"Choose {GameData.GetSpecies(s.K.Species).Name}", "", () => ChooseStarter(s.K, s.A)); if (!Save.Started)
        {
            if (Starters.Count > 0 && Guide is { } tallow && !Host.Mounted && Starters.All(s => Flat(s.A.Pos, Host.PlayerPos) > 40)) { foreach (var s in Starters) Retire(s.A); Starters.Clear(); Beside(tallow, Ahead(Host.PlayerPos, Host.PlayerRot, 3.2f, 1.6f)); tallow.Fade = 0; ShowStarters(); Toast("Tallow and the youngsters hurry after you."); } else DoPrompt(); return;
        }
        // People come first: a curious kith at your feet shouldn't talk over a rival or an Elder.
        for (int i = Sights.Count - 1; i >= 0; i--) { var s = Sights[i]; float d = Flat(s.A.Pos, Host.PlayerPos); if (s.S.Kind == SightKind.Pickup) { if (d < 1.7f && MathF.Abs(s.A.Pos.Y - Host.PlayerPos.Y) < 3) { Sights.RemoveAt(i); PickUp(s); } } else if (!s.A.Hidden && !Save.Done.ContainsKey(s.S.Id)) Offer(d, 4, "Battle", s.S.Name, () => MeetRival(s), 3); }
        foreach (var w in Wild) Offer(Flat(w.A.Pos, Host.PlayerPos) - w.A.Radius, 4.2f, "Approach", $"wild {GameData.GetSpecies(w.Spawn.Kith.Species).Name}", () => StartWild(w)); if (Elder is { } e) Offer(Flat(e.A.Pos, Host.PlayerPos) - e.A.Radius, 6, "Challenge the Elder", e.E.Name, () => MeetElder(e.A, e.E), 3);
        foreach (var f in Fellows.Values) if (f.P is { Busy: false } p) Offer(Flat(f.Body.Pos, Host.PlayerPos) + .5f, 4, "Greet", p.Name, () => { Satchel.Greeting = p.Id; Satchel.Show(Page.Keepers); }); if (Resting && Prompt == "") Offer(50, 99, "Rest and trade at the aetheryte", "", Rest); DoPrompt();
    }
    void DoPrompt() { if (promptDo is not null && Host.Pressed(GameKey.Interact)) { var a = promptDo; promptDo = null; Prompt = ""; a(); } }
    public void ClickPrompt() { var a = promptDo; promptDo = null; Prompt = ""; a?.Invoke(); }
    void PickUp(SightActor s)
    {
        var it = s.S.Item; int n = Math.Max(1, s.S.Amount), had = it == "glimmer" ? Save.Glimmer : Save.Items.GetValueOrDefault(it); bool took = Shop.Give(Save, it, n); if (took) n = (it == "glimmer" ? Save.Glimmer : Save.Items[it]) - had;
        string what = it == "glimmer" ? $"{n} glimmer" : Shop.Items.FirstOrDefault(q => q.Key == it) is { } i ? n == 1 ? $"a {i.Name.ToLowerInvariant()}" : $"{n} {i.Name.ToLowerInvariant()}s" : n == 1 ? $"a {Lanterns.Get(it).Name}" : $"{n} {Lanterns.Get(it).Name}s"; if (took) Toast("Found " + what, Ui.Gold); else { Save.Glimmer += 30; Toast("Full up. You sell it on for 30 glimmer."); } Save.Done[s.S.Id] = Unix + 7200; Host.Play(Sfx.Pickup); Stage.Burst(s.A.Mid, 0xFFE08A, 18, 1.8f, .06f, .8f, 1, 1); dirty = true;
    }
    void Rest() { int gift = Shop.Rest(Save); if (gift > 0) Toast($"The aetheryte keeper leaves you {gift} paper lanterns.", Ui.Gold); dirty = true; Host.Play(Sfx.Rest); Stage.Burst(Host.PlayerPos + new Vector3(0, 1, 0), 0x9BD3F0, 30, 2, .07f, 1.2f, 1, -1); Toast("Everyone is rested.", Ui.Green); Satchel.Show(Page.Shop); }

    // --- Dialogue and the opening ---
    public void Say(string who, Actor? a, Action? done, params string[] pages) { Talk = new Dialogue { Speaker = who, Who = a, Pages = pages.ToList(), Done = done }; Prompt = ""; Host.Play(Sfx.Open); }
    void TickTalk(float dt) { var t = Talk!; t.Age += dt; if (t.Leash && t.Who is { } who && (Host.Mounted || Vector3.Distance(who.Pos, Host.PlayerPos) > 14)) { Talk = null; Toast($"You leave {t.Speaker} to it."); return; } if (Host.Pressed(GameKey.Interact)) NextPage(); }
    public void NextPage() { if (Talk is not { } t) return; if (t.Age * 55 < t.Pages[t.Page].Length) { t.Age = 99; return; } Host.Play(Sfx.Click); t.Age = 0; if (++t.Page >= t.Pages.Count) { Talk = null; t.Done?.Invoke(); } }
    void Opening()
    {
        if (Intro < 4.5f || Guide is not null) return; var f = Host.PlayerPos; float r = Host.PlayerRot; Guide = new Actor { Model = KithModels.Guide, Fade = 0, Pos = f }; var gp = Ahead(f, r, 3.2f, 1.6f); Beside(Guide, gp); Stage.Burst(Guide.Mid, 0xFFC65A, 40, 2.5f, .08f, 1.2f, 1, 0);
        string me = Host.Name.Split(' ')[0]; Say("Tallow", Guide, ShowStarters, $"Oh! You can see me, {me}. Good. Most people walk straight through me, which is rude, but they don't know any better. The name's Tallow. I look after the small lights.", "You know this land for its wars and its crystals. There's another tucked in beside it, full of kith. Nobody owns them, but three followed me here this morning. Walk up to the one you like. They're looking at you, too.");
    }
    /// <summary>Stands someone near you: at the spot asked for, or the nearest one around you with a floor and nothing in the way.</summary>
    void Beside(Actor a, Vector3 want)
    {
        var p = Host.PlayerPos; foreach (float turn in new[] { 0, .4f, -.4f, .8f, -.8f, 1.3f, -1.3f, 2f, -2f, 2.8f }) { var d = Vector3.Transform(want - p, Quaternion.CreateFromAxisAngle(Vector3.UnitY, turn)); var q = p + d; if (!Stage.Floor(q.X, q.Z, p.Y + .8f, out var y, 4) || MathF.Abs(y - p.Y) > 1.8f || Stage.Crowded(a, q, .2f, out _) || !Stage.Clear(p + new Vector3(0, 1.2f, 0), new(q.X + d.X * .25f, y + .9f, q.Z + d.Z * .25f))) continue; Stage.Warp(a, new(q.X, y, q.Z)); a.Home = a.Pos; a.Yaw = MathF.Atan2(-d.X, -d.Z); return; }
        if (!Stage.Place(a, want.X, want.Z, p.Y)) Stage.Warp(a, want); a.Home = a.Pos;
    }
    static Vector3 Ahead(Vector3 p, float rot, float forward, float right) => p + new Vector3(MathF.Sin(rot) * forward - MathF.Cos(rot) * right, 0, MathF.Cos(rot) * forward + MathF.Sin(rot) * right);
    void ShowStarters()
    {
        var g = Guide!; float r = Host.PlayerRot; int i = 0; foreach (var no in new[] { 1, 4, 7 }) { var k = KithFactory.Create(no, 5, rng.Next()); var a = NewActor(k); var sp = Ahead(Host.PlayerPos, r, i == 1 ? 3.4f : 2.9f, new[] { -3.0f, -1.25f, 3.1f }[i]); Stage.Gather(Starters.Select(s => s.A).Append(g), Host.PlayerPos); Beside(a, sp); Stage.Burst(a.Mid, 0xFFE08A, 16, 1.8f, .06f, .9f, 1, 0); Starters.Add((a, k)); i++; } Host.Play(Sfx.Bond);
    }
    void ChooseStarter(Kith k, Actor a)
    {
        k.BondedAt = Host.ZoneName; k.BondedBy = Save.Keeper; Save.Add(k); Save.Started = true; foreach (var s in Starters) if (s.A != a) Retire(s.A); Starters.Clear(); Companion = a; heel.Join(Host.PlayerPos); dirty = true; Host.Play(Sfx.Bond); Stage.Burst(a.Mid, 0xFFE08A, 50, 3, .08f, 1.4f, 1, 0); Announce(GameData.GetSpecies(k.Species).Name, "is travelling with you");
        Say("Tallow", Guide, () => { Guide!.Hidden = true; Stage.Burst(Guide.Mid, 0xFFC65A, 30, 2, .07f, 1, 1, 0); Announce(Zone is { Name.Length: > 0 } ? Zone.Name : Host.ZoneName, Zone is null ? "Wild kith live out in the open fields" : $"Wild kith, levels {Zone.MinLevel}-{Zone.MaxLevel}"); }, $"{GameData.GetSpecies(k.Species).Name}! A fine choice, though I'd have said that about any of them. That makes you a Keeper. Here, some paper lanterns. Tire out a wild kith, toss one over, and if the light holds, you've made a friend.", "Eight Elders wait by aetherytes in the old lands, each with a sigil for a Keeper who earns it. Start with Oldmother Bramble in the Central Shroud. Rest at any aetheryte, it's free. Off you go, then. I'll whisper if you need me.");
    }

    // --- Battles ---
    bool CanFight() { if (Save.Team.Any(k => k.Hp > 0)) return true; Toast("Your team is worn out. Rest at an aetheryte.", Ui.Red); return false; }
    void Begin(Battle b, IList<Kith> foes, Actor? foe, bool wild, Vector3 ahead)
    {
        Satchel.Open = false; b.Foes = foes.ToList(); b.Engine = new BattleEngine(Save.Team, foes, wild, rng.Next()) { Night = Host.EorzeaHour is < 6 or >= 18, Known = Save.Befriended }; if (foe is not null) b.Spots[1][0].A = foe;
        Setup(b, Save.Team.Where(k => k.Hp > 0).Take(2).ToList(), foes.Take(2).Select(k => KithModels.Get(k.Species).Height * (k.Elder ? 2.1f : 1) * .45f).ToArray(), ahead); b.Push(b.Engine.Start()); Host.Music(b.Kind == BattleKind.Elder ? Track.Elder : Track.Battle); Host.Play(Sfx.Alert);
    }
    /// <summary>Finds the ground to fight on, and gives everyone a place on it.</summary>
    void Setup(Battle b, List<Kith> mine, float[] theirs, Vector3 ahead)
    {
        var p = Host.PlayerPos; var own = mine.Select(k => KithModels.Get(k.Species).Height * .45f).ToArray(); var avoid = new List<(Vector3, float)>(); if (Guide is { Hidden: false } gd) avoid.Add((gd.Pos, .4f)); if (Elder is { } el && el.A != b.Foe) avoid.Add((el.A.Pos, el.A.Radius)); foreach (var s in Sights) if (s.S != b.Rival && s.S.Kind == SightKind.Rival) avoid.Add((s.A.Pos, .4f)); foreach (var f in Fellows.Values) avoid.Add((f.Body.Pos, .4f));
        var field = b.Field = Stage.Arrange(p, ahead - p, [own, theirs], b.Kind == BattleKind.Elder ? b.Foe.Pos : null, avoid, Cfg.UiScale); b.Measured(own.Max(), theirs.Max()); for (int side = 0; side < 2; side++) for (int i = 0; i < 2; i++) b.Spots[side][i].Place = field.Place[side][i]; b.Centre = (field.Mid[0] + field.Mid[1]) / 2;
        // Whoever walks with you walks into battle too.
        if (Companion is { Hidden: false, Fade: > .3f } c && c.Model == mine[0].Species && c.Prismatic == mine[0].Prismatic && Flat(c.Pos, field.Place[0][0]) < 14) b.Spots[0][0].A = c;
        if (b.Rival is not null)
        {
            // Their Keeper stands back and watches: behind their row, or beside it.
            var right = new Vector3(-field.Axis.Z, 0, field.Axis.X); float r = theirs.Max(), wide = theirs.Length > 1 ? r * 2 + 1.4f : r + 1.2f; foreach (var to in new[] { field.Axis * (r + 1.5f), field.Axis * (r + 1.2f) + right * 1.6f, field.Axis * (r + 1.2f) - right * 1.6f, right * wide, -right * wide, field.Axis * (r * 3 + 1.8f) }) { var q = field.Mid[1] + to; if (!Stage.Floor(q.X, q.Z, field.Mid[1].Y + .9f, out var y, 3) || MathF.Abs(y - field.Mid[1].Y) > 1.8f || field.Place[1].Take(theirs.Length).Any(x => Flat(x, q) < r + .45f) || !Stage.Clear(field.Mid[1] + new Vector3(0, .9f, 0), new(q.X + to.X * .15f, y + .9f, q.Z + to.Z * .15f))) continue; b.KeeperPlace = new(q.X, y, q.Z); break; }
        }
        Battle = b; Prompt = "";
    }
    void StartWild(WildOne w)
    {
        if (Battle is not null || !CanFight()) { idleUntil = clock + 8; return; } var foes = new List<Kith> { w.Spawn.Kith }; if (Save.Team.Count(k => k.Hp > 0) > 1 && w.Spawn.Partner is { } two) foes.Add(two);
        w.A.Hidden = false; var b = new Battle(this) { Kind = BattleKind.Wild, Wild = w.Spawn, FoeName = string.Join(" and ", foes.Select(f => GameData.GetSpecies(f.Species).Name)) }; if (foes.Count > 1 && w.Pal is { } pal) { b.Spots[1][1].A = pal; pal.Hidden = false; } Begin(b, foes, w.A, true, w.A.Pos);
    }
    void MeetRival(SightActor s) { if (!CanFight()) return; Say(s.S.Name, s.A, () => { if (!CanFight()) return; foreach (var k in s.S.Team) KithFactory.Heal(k); Begin(new Battle(this) { Kind = BattleKind.Rival, Rival = s.S, FoeName = s.S.Name }, s.S.Team, null, false, s.A.Pos); }, s.S.Line); Talk!.Leash = true; }
    void MeetElder(Actor a, ElderInfo e) { if (!CanFight()) return; Say(e.Name, a, () => { if (!CanFight()) return; var k = KithFactory.Create(e.Species, e.Level, 4242 + e.Index); k.Elder = true; k.Nickname = e.Name; k.Hp = KithFactory.MaxHp(k); Begin(new Battle(this) { Kind = BattleKind.Elder, Elder = e, FoeName = e.Name }, [k], a, true, a.Pos); }, e.Greeting); Talk!.Leash = true; }
    void StartDuel(NetPlayer foe, List<BattleEvent> open)
    {
        Abandon(2); Talk = null; duelFoe = foe; pendingTurn = 0; giveUp = -9; var b = new Battle(this) { Kind = BattleKind.Duel, FoeName = foe.Name, Sent = duelTeam.Count > 0 ? duelTeam : null }; var body = Fellows.Values.FirstOrDefault(f => f.P?.Id == foe.Id); var p = Host.PlayerPos; var there = body is not null && Flat(body.Body.Pos, p) is > 1 and < 25 ? body.Body.Pos : p + new Vector3(MathF.Sin(Host.PlayerRot), 0, MathF.Cos(Host.PlayerRot)) * 7;
        var come = open.Where(e => e.Kind == EventKind.Switch && e.View is not null).ToList(); float[] theirs = come.Where(e => e.Side == 1).Select(e => KithModels.Get(e.View!.Species).Height * .45f).DefaultIfEmpty(.5f).Take(2).ToArray(); Setup(b, come.Where(e => e.Side == 0 && e.View!.TeamIndex < b.Mine.Count).Select(e => b.Mine[e.View!.TeamIndex]).DefaultIfEmpty(b.Mine[0]).Take(2).ToList(), theirs, there); b.Push(open); Satchel.Open = false; Host.Music(Track.Battle); Host.Play(Sfx.Alert);
    }
    double giveUp = -9; List<Kith> duelTeam = new();
    void TickBattle(float dt)
    {
        var b = Battle!; Hurry = !b.Choosing && Host.Pressed(GameKey.Interact) || Hurry && (b.Queue.Count > 0 || b.Wait > 0); int n = -1; for (int i = 0; i < 9; i++) if (Host.Pressed(GameKey.D1 + i)) { n = i; break; } if (n >= 0 && !b.Choosing) early = (n, clock); bool asked = b.Choosing; b.Tick(dt); if (Battle != b) return;
        if (b.Kind == BattleKind.Duel && pendingTurn > 0 && b.Queue.Count == 0 && b.Wait <= 0 && b.Result < 0) { bool swap = pendingTurn == 2; pendingTurn = 0; if (!b.Choosing || b.MustSwap != swap) b.Ask(swap); }
        if (b.Finished)
        {
            if (!b.Paid) { b.Paid = true; b.Outro = .25f; if (b.Kind != BattleKind.Duel) { string said = Reward(b); if (said != "") { b.Line = said; b.LineAge = 0; b.Outro = 1.7f; } } } if ((b.Outro -= dt) > 0 && !Host.Pressed(GameKey.Interact)) return; EndBattle(); return;
        }
        float far = Flat(b.Centre, Host.PlayerPos); if (Host.Mounted && b.Kind != BattleKind.Duel || far > 32 || Host.PlayerPos.Y - b.Centre.Y > 25)
        {
            if (b.Engine is { Over: true }) { Abandon(b.Engine.Result); return; } Toast(b.Kind == BattleKind.Duel ? "You walked away from the duel." : Host.Mounted ? "You ride away from the battle." : "You leave the battle behind."); Abandon(b.Kind == BattleKind.Rival ? 1 : 2); return;
        }
        if (!b.Warned && far > 20) { b.Warned = true; Toast(b.Kind switch { BattleKind.Duel => "Go any further and you'll give up the duel.", BattleKind.Rival => "Go any further and you'll lose the battle.", _ => "Go any further and you'll leave the battle." }, Ui.Red); } if (far < 15) b.Warned = false; if (!b.Choosing) return;
        Teach(b);
        if (n < 0 && !asked && early.Key >= 0 && clock - early.At < .4 && b.Menu == BattleMenu.Moves) n = early.Key; early = (-1, -9); if (n >= 0) Choose(n);
    }
    (Battle? In, int Turn, string Text) taught;
    /// <summary>Lets Tallow say something useful, once ever for each tip and at most once a turn. It stays up while you choose, so there is time to read it.</summary>
    void Teach(Battle b)
    {
        int turn = b.Engine?.Turn ?? -1; if ((taught.In != b || taught.Turn != turn) && Tips.Next(b, Save, Carried.Count > 0) is { } tip) { Save.Tips.Add(tip.Key); dirty = true; taught = (b, turn, tip.Text); Toast(tip.Text, Ui.Gold); }
        if (taught.In == b && taught.Turn == turn) for (int i = 0; i < Toasts.Count; i++) if (Toasts[i].Text == taught.Text && Toasts[i].Age > 1) Toasts[i] = Toasts[i] with { Age = 1 };
    }
    /// <summary>Moves: 1-4 moves, 5 rest, 6 lanterns, 7 swap, 8 items, 9 leave, or back to the first kith. Team, Items, Lanterns and Aim: a place in the list, 9 goes back.</summary>
    public void Choose(int n)
    {
        if (Battle is not { Choosing: true } b || n is < 0 or > 8) return; bool duel = b.Kind == BattleKind.Duel; void Open(BattleMenu m) { b.Menu = m; b.Pending = null; Host.Play(Sfx.Open); } bool First() { if (b.Slot != 1 || b.Plan[0] is null) return false; b.Plan[0] = null; b.Slot = 0; if (b.Engine is { } en) en.NextIn = -1; Open(b.MustSwap ? BattleMenu.Team : BattleMenu.Moves); return true; }
        switch (b.Menu)
        {
            case BattleMenu.Moves:
                if (n < 4) Give(b, new() { Type = ActionType.Move, Index = n }); else if (n == 4) Give(b, new() { Type = ActionType.Rest });
                else if (n == 5) { string why = "That kith already has a Keeper."; if (b.Engine is null || !b.Engine.IsLegal(0, b.Slot, new() { Type = ActionType.Lantern, Item = "paper", Target = 2 }, out why)) Toast(why); else if (Carried.Count == 0) Toast("You have no lanterns. You can buy some at an aetheryte."); else { LanternPage = 0; Open(BattleMenu.Lanterns); } }
                else if (n == 6) { if (b.At(0, b.Slot).V.Conditions.Any(c => c.Status == Status.Rooted)) Toast("It's Rooted, and can't leave."); else if (!b.Bench().Any()) Toast("Nobody else can step in."); else Open(BattleMenu.Team); } else if (n == 7) { if (duel) Toast("No items in a duel."); else Open(BattleMenu.Items); }
                else if (First()) { } else if (!duel) Give(b, new() { Type = ActionType.Flee }); else if (clock - giveUp < 3) { b.Choosing = false; b.Waiting = true; Net.ForfeitDuel(); } else { giveUp = clock; Toast("Choose that again to give up the duel.", Ui.Red); } return;
            case BattleMenu.Team: if (n == 8) { if (!b.MustSwap) Open(BattleMenu.Moves); else First(); return; } if (n < Save.Team.Count && n < 6) Give(b, new() { Type = ActionType.Swap, Index = n }); return;
            case BattleMenu.Items: if (n == 8) Open(BattleMenu.Moves); else if (n < Items.Length) Give(b, new() { Type = ActionType.Item, Item = Items[n], Target = -1 }); return;
            case BattleMenu.Lanterns: if (n == 8) Open(BattleMenu.Moves); else if (n == 7 && Carried.Count > 8) { LanternPage ^= 1; Host.Play(Sfx.Open); } else if (n < Shown.Count) Give(b, new() { Type = ActionType.Lantern, Item = Shown[n].Key, Target = -1 }); return;
            case BattleMenu.Aim: if (n == 8 || b.Pending is null) { Open(b.Pending?.Type switch { ActionType.Item => BattleMenu.Items, ActionType.Lantern => BattleMenu.Lanterns, _ => BattleMenu.Moves }); return; } var at = AimSpots(b); if (n < at.Count) { b.Pending.Target = at[n]; Settle(b, b.Pending); } return;
        }
    }
    /// <summary>In a duel, asks for your choice back while the other Keeper is still thinking. False when there is nothing to take back.</summary>
    public bool TakeBack() { if (Battle is not { Kind: BattleKind.Duel, Waiting: true, Result: < 0 } || Net.Clock?.FoeChosen == true) return false; Net.TakeBackDuelAction(); return true; }
    /// <summary>Whether anything you carry could be used by the kith on this spot right now.</summary>
    internal bool CanHelp(Battle b, int slot) => b.Engine is { } e && (Carried.Any(l => e.IsLegal(0, slot, new() { Type = ActionType.Lantern, Item = l.Key, Target = 2 }, out _)) || Items.Any(i => Save.Items.GetValueOrDefault(i) > 0 && new[] { 0, 1 }.Any(t => e.IsLegal(0, slot, new() { Type = ActionType.Item, Item = i, Target = t }, out _))));
    /// <summary>Lanterns you have at least one of, in shop order.</summary>
    public List<Lantern> Carried => Lanterns.All.Where(l => Save.Items.GetValueOrDefault(l.Key) > 0).ToList();
    /// <summary>The lanterns on the page being looked at, in the order the keys pick them. Only somebody who carries all nine sees a second page, on key 8.</summary>
    public List<Lantern> Shown => Carried is { Count: > 8 } all ? all.Skip(LanternPage * 7).Take(7).ToList() : Carried; public int LanternPage;
    /// <summary>Target numbers offered while aiming, in the order the keys pick them.</summary>
    public List<int> AimSpots(Battle b) => b.Pending switch { { Type: ActionType.Lantern } => new[] { 2, 3 }.Where(t => b.Target(t).On).ToList(), { Type: ActionType.Item } i => new[] { 0, 1 }.Where(t => b.Target(t).On && b.Plan[t]?.Type != ActionType.Swap && (b.Engine?.IsLegal(0, b.Slot, new() { Type = i.Type, Item = i.Item, Target = t }, out _) ?? false) && Enough(b, i.Item, t) == "").ToList(), { Type: ActionType.Move } a when b.KithAt(b.Slot) is { } k && a.Index < k.Moves.Count => b.Aims(b.Slot, GameData.GetMove(k.Moves[a.Index])), _ => [] };
    /// <summary>Checks what was picked, and asks who it is for if that isn't clear.</summary>
    void Give(Battle b, BattleAction a)
    {
        int slot = b.Slot; bool duel = b.Kind == BattleKind.Duel;
        if (a.Type == ActionType.Lantern) { if (Save.Items.GetValueOrDefault(a.Item) - b.Plan.Count(p => p?.Type == ActionType.Lantern && p.Item == a.Item) <= 0) { Toast("You have none left."); return; } }
        if (a.Type == ActionType.Item && Save.Items.GetValueOrDefault(a.Item) - b.Plan.Count(p => p?.Type == ActionType.Item && p.Item == a.Item) <= 0) { Toast("You don't have one of those."); return; }
        if (a.Type == ActionType.Swap && b.Plan[1 - slot] is { Type: ActionType.Swap } o && o.Index == a.Index) { Toast("Your other kith is already making way for that one."); return; }
        b.Pending = a; if (a.Type == ActionType.Move && b.KithAt(slot) is { } k && a.Index < k.Moves.Count) { var m = GameData.GetMove(k.Moves[a.Index]); if (Refused(b, slot, a)) return; if (!BattleEngine.Picks(m)) { a.Target = b.Aims(slot, m).FirstOrDefault(); Settle(b, a); return; } }
        if (a.Type is ActionType.Move or ActionType.Lantern || a is { Type: ActionType.Item, Item: not "starbell" }) { var at = AimSpots(b); if (at.Count > 1) { b.Menu = BattleMenu.Aim; Host.Play(Sfx.Open); return; } a.Target = at.Count > 0 ? at[0] : a.Type != ActionType.Item ? 2 : b.Plan[1 - slot] is { Type: ActionType.Item } same && same.Item == a.Item ? same.Target : slot; }
        if (a.Type == ActionType.Swap && b.Plan[1 - slot] is { Type: ActionType.Item, Item: not "starbell" } help && help.Target == slot) { Toast("Your other kith is about to help this one. Change that first."); b.Pending = null; return; }
        Settle(b, a);
    }
    /// <summary>Why a second of the same item would be wasted, when your other kith is already using one. Nothing if it would help.</summary>
    static string Enough(Battle b, string item, int target)
    {
        if (b.Engine is not { } e || b.Plan[1 - b.Slot] is not { Type: ActionType.Item } o || o.Item != item) return ""; if (item == "starbell") return Enumerable.Range(0, e.TeamSize(0)).Count(i => e.MemberHp(0, i).Hp <= 0) > 1 ? "" : "Only one is worn out, and one bell is enough."; if (o.Target != target) return "";
        var v = b.At(0, target).V; return item == "salve" ? v.Hp + Math.Max(1, v.MaxHp / 2) >= v.MaxHp ? "One salve is enough for that." : "" : v.Stamina + v.MaxStamina / 2 >= v.MaxStamina ? "One tonic is enough for that." : "";
    }
    bool Refused(Battle b, int slot, BattleAction a)
    {
        string why = ""; if (b.Engine is { } e) { if (e.IsLegal(0, slot, a, out why)) return false; }
        else { var v = b.At(0, slot).V; if (a.Type == ActionType.Move) why = b.KithAt(slot) is not { } k || a.Index >= k.Moves.Count ? "No move there." : v.Spent ? "It pushed too hard, and has to rest this turn." : v.Holds?.ElementAtOrDefault(a.Index) is > 0 and var h ? h == 1 ? "Ready next turn." : $"Ready in {h} turns." : ""; else if (a.Type == ActionType.Swap) why = b.HpOf(a.Index).Hp <= 0 ? "Too tired to battle." : !b.Bench().Contains(a.Index) ? "Already out here." : v.Conditions.Any(c => c.Status == Status.Rooted) && !b.MustSwap ? "It's Rooted, and can't leave." : ""; else if (a.Type is ActionType.Lantern) why = "That kith already has a Keeper."; else if (a.Type == ActionType.Item) why = "No items in a duel."; if (why == "") return false; }
        Toast(why); b.Pending = null; return true;
    }
    void Settle(Battle b, BattleAction a)
    {
        int slot = b.Slot; void Again() { b.Pending = null; if (b.Menu == BattleMenu.Aim) b.Menu = a.Type switch { ActionType.Item => BattleMenu.Items, ActionType.Lantern => BattleMenu.Lanterns, _ => BattleMenu.Moves }; }
        if (a.Type == ActionType.Lantern && b.Target(a.Target).V.Level > Save.LevelCap + 4) { Toast("It's too strong to follow you yet. Earn another sigil first.", Ui.Red); Again(); return; } if (a.Type != ActionType.Move && Refused(b, slot, a)) { Again(); return; } if (a.Type == ActionType.Item && Enough(b, a.Item, a.Target) is { Length: > 0 } enough) { Toast(enough); Again(); return; }
        Host.Play(Sfx.Click); b.Pending = null; b.Plan[slot] = a; if (b.Engine is { } en) en.NextIn = slot == 0 && a.Type == ActionType.Swap ? a.Index : -1; if (a.Type != ActionType.Flee && slot == 0 && b.Wants(1)) { b.Slot = 1; b.Menu = b.MustSwap ? BattleMenu.Team : BattleMenu.Moves; return; } Submit(b);
    }
    /// <summary>Sends off what was chosen. Anyone who had nothing to choose takes a rest.</summary>
    internal void Submit(Battle b)
    {
        if (!b.MustSwap) for (int i = 0; i < 2; i++) if (b.At(0, i).On) { b.Plan[i] ??= new() { Type = ActionType.Rest }; b.Fought.Add(b.At(0, i).V.TeamIndex); } BattleAction?[] act = [b.Plan[0], b.Plan[1]]; b.Choosing = false; b.Menu = BattleMenu.Moves; b.Pending = null; if (b.Engine is not { } e) { b.Waiting = true; b.Line = $"Waiting for {b.FoeName}..."; b.LineAge = 0; Net.SendDuelAction(act); return; }
        var ev = e.Resolve(act, e.NeedsSwap(0) && !e.NeedsSwap(1) ? null : e.ChooseAi(1)); void Spend(string key) { Save.Items[key] = Math.Max(0, Save.Items.GetValueOrDefault(key) - 1); dirty = true; }
        // A lantern or an item only leaves your bag if it was used: whoever was to throw it may have been worn out first.
        foreach (var t in ev) if (t.Kind == EventKind.Throw || Items.Contains(t.MoveKey)) Spend(t.MoveKey); b.Push(ev);
    }
    public static readonly string[] Items = ["salve", "tonic", "starbell"];

    /// <summary>Ends whatever battle is going on, at once. If the rules have already decided it, that stands. Kith that said yes and xp that was earned are always kept.</summary>
    void Abandon(int result)
    {
        if (Battle is not { } b) return; if (b.Kind == BattleKind.Duel) { if (b.Result < 0) { /* The last moments may still be playing, but it has been decided. */ if (b.Queue.LastOrDefault(e => e.Kind == EventKind.End) is { } end) b.Result = end.Result; else { Battle = null; Net.ForfeitDuel(); Battle = b; b.Result = 1; } } } else { b.Result = b.Engine is { Over: true } e ? e.Result : result; if (!b.Paid) { b.Paid = true; Reward(b); } } EndBattle();
    }
    /// <summary>Lets a fighter leave the field. Your companion is only out of sight; it comes back to you afterwards.</summary>
    internal void Depart(Actor a) { a.Lean = default; if (a == Companion) a.Hidden = true; else Retire(a); }
    /// <summary>Clears the field, and sends the kith at the front of your team back to your side.</summary>
    void GoHome(Battle b)
    {
        Lamp.Clear(); Fx.Clear(); Stage.Rings.Clear(); foreach (var s in b.All) s.A.Lean = default; var lead = Lead(); var stay = lead is null ? null : b.Spots[0].FirstOrDefault(s => s.On && !s.A.Hidden && s.V.TeamIndex < Save.Team.Count && Save.Team[s.V.TeamIndex] == lead)?.A;
        foreach (var s in b.Spots[0]) if (s.V.Species > 0 && s.A != stay && s.A != Companion) Retire(s.A); foreach (var s in b.Spots[1]) if (s.V.Species > 0 && s.A != Elder?.A && !Wild.Any(w => w.A == s.A || w.Pal == s.A)) Retire(s.A); if (lead is null) { Companion = null; return; }
        if (Companion is { } old && old != stay && (stay is not null || old.Model != lead.Species || old.Prismatic != lead.Prismatic)) { Retire(old); Companion = null; } if (stay is not null) { Companion = stay; if (heel.Lost) heel.Join(Host.PlayerPos); } if (Companion is null) { Companion = NewActor(lead); heel.Reset(); }
        var c = Companion; if (c.Model != lead.Species) { c.Model = lead.Species; Stage.Burst(c.Mid, 0xFFE9A8, 40, 2.8f, .08f, 1.4f, 1, 0); } c.Fainting = c.Elder = c.Hidden = false; c.Scale = 1; leaving.Remove(c);
    }
    /// <summary>Puts kith that said yes into your save and writes it down at once, up to `n` that aren't there yet.</summary>
    internal void Keep(Battle b, int n)
    {
        if (b.Engine is not { } e) return; bool any = false; foreach (var k in e.Caught.ToList())
        {
            if (n <= 0) break; if (b.Kept.Contains(k)) continue; n--; any = true; b.Kept.Add(k); k.BondedAt = Zone is { Name.Length: > 0 } ? Zone.Name : Host.ZoneName; k.BondedBy = Save.Keeper; bool first = !Save.Befriended.Contains(k.Species), team = Save.Add(k); string name = GameData.GetSpecies(k.Species).Name; b.News.Add((k.Prismatic ? $"Prismatic {name}!" : name, team ? first ? "A new friend for your field book" : "joins your team" : "is waiting in your den"));
        }
        if (any) { dirty = true; Flush(true); }
    }
    /// <summary>The second of a pair took no part. It stays in the world, on its own from now on.</summary>
    void StayBehind(WildOne met, Kith k)
    {
        var a = met.Pal ?? PlacePal(k, met.A); if (a is null) { a = NewActor(k); Stage.Warp(a, met.A.Pos); } met.Pal = null; a.Hidden = false; a.Home = a.Pos; KithFactory.Heal(k); Wild.Add(new WildOne { Spawn = new WildSpawn { Id = met.Spawn.Id + "+", X = a.Pos.X, Z = a.Pos.Z, Facing = a.Yaw, Kith = k }, A = a, Goal = a.Pos, Yaw = a.Yaw, Think = 2, Cool = 12, Nature = NatureOf(k, Save.Team[0].Level) });
    }
    void EndBattle()
    {
        if (Battle is not { } b) return; Battle = null; Hurry = false; idleUntil = clock + 5; Host.Music(Track.Road); dirty = true; var caught = b.Engine?.Caught ?? []; Keep(b, 9);
        if (b.Wild is { } w && Wild.FirstOrDefault(x => x.Spawn == w) is { } met) { if (b.Result is 0 or 3 || b.Foes.Any(f => f.Hp <= 0 || caught.Contains(f))) { gone.Add(w.Id); if (b.Foes.Count == 1 && w.Partner is { } other) StayBehind(met, other); Wild.Remove(met); Retire(met.A); if (met.Pal is { } pal) Retire(pal); } else { foreach (var f in b.Foes) KithFactory.Heal(f); met.A.Fainting = met.A.Hidden = false; met.Doing = Doing.Idle; met.Think = 2; met.Cool = 12; met.A.Home = met.A.Pos; } } if (b.Elder is not null) b.Foe.Fainting = b.Foe.Hidden = false;
        if (b.Result == 1 && b.Kind != BattleKind.Duel) { int lost = Shop.LossCost(Save); Save.Glimmer -= lost; foreach (var k in Save.Team) { k.Status = Status.None; k.Hp = Math.Max(k.Hp, KithFactory.MaxHp(k) / 5); } Host.Play(Sfx.Lose); Announce("Your team needs a rest", lost > 0 ? $"You dropped {lost} glimmer on the way" : "Find an aetheryte"); }
        GoHome(b); if (b.Kind == BattleKind.Duel) { if (b.Result == 0) { Save.DuelsWon++; Announce("Duel won", $"against {b.FoeName}"); Host.Play(Sfx.Win); } else Announce(b.Result == 1 ? "Duel lost" : "A draw", $"{b.FoeName} was a worthy Keeper"); Flush(true); return; }
        foreach (var k in caught) if (Save.Den.Contains(k)) KithFactory.Heal(k); foreach (var (t, sub) in b.News) Announce(t, sub);
        if (b.Rival is { } r && b.Result == 0) { Save.RivalsBeaten++; Save.Done[r.Id] = Unix + 86400; int g = Shop.RivalPrize(r.Team); Save.Glimmer += g; var a = Sights.FirstOrDefault(s => s.S == r)?.A; Say(r.Name, a, () => { if (a is not null) a.Hidden = true; }, r.Defeat); Toast($"{r.Name} gives you {g} glimmer.", Ui.Gold); }
        if (b.Elder is { } e && b.Result == 0)
        {
            Save.Sigils |= 1 << e.Index; var (g, light, n) = Shop.SigilPrize(Save, e.Level); Save.Glimmer += g; Shop.Give(Save, light, n); Toast($"{e.Name} gives you {g} glimmer and {(n > 1 ? $"{n} {Lanterns.Get(light).Name}s" : $"the {Lanterns.Get(light).Name}")}.", Ui.Gold); Host.Play(Sfx.Evolve); Announce(e.SigilName, $"Your kith can now reach level {Save.LevelCap}"); var a = b.Foe;
            Say(e.Name, a, () => { a.Hidden = true; Elder = null; }, Zones.Yields[e.Index], Save.SigilCount >= 8 ? "That was the last of us. The whole road is lit now, Keeper. Walk it as slowly as you like." : $"The next to seek is {Zones.Elders.First(x => !Save.HasSigil(x.Index)).Name}, in {Zones.Elders.First(x => !Save.HasSigil(x.Index)).ZoneName}.");
        }
        Flush(true);
    }
    /// <summary>Shares out xp for everyone beaten or befriended, however the battle ended, and glimmer for a win. Returns the line that says so, or nothing.</summary>
    string Reward(Battle b)
    {
        var caught = b.Engine?.Caught ?? []; var done = b.Foes.Where(f => f.Hp <= 0 || caught.Contains(f)).ToList(); int found = 0; if (b.Result == 0) { Save.BattlesWon++; Host.Play(Sfx.Win); } if (b.Kind == BattleKind.Wild && b.Result is 0 or 3) Save.Glimmer += found = Shop.WildPrize(done); if (done.Count == 0) return ""; bool capped = false; var gains = new List<(string Name, int Xp, bool Fought)>();
        for (int i = 0; i < Save.Team.Count; i++)
        {
            var k = Save.Team[i]; if (caught.Contains(k)) continue; bool fought = b.Fought.Contains(i), down = k.Hp <= 0; if (down && !fought) continue; if (fought) foreach (var f in done) KithFactory.Train(k, f); if (k.Level >= Save.LevelCap) { capped |= fought && k.Level < BattleRules.MaxLevel; continue; } int xp = done.Sum(f => KithFactory.XpReward(f, k.Level, fought));
            string name = KithFactory.DisplayName(k); int had = k.Xp; var g = KithFactory.AddXp(k, xp, Save.LevelCap); gains.Add((name, k.Xp - had, fought)); if (down) k.Hp = 0; if (g.LevelsGained == 0) continue; if (g.EvolvedTo != 0) { Seen(g.EvolvedTo); Save.Befriended.Add(g.EvolvedTo); Host.Play(Sfx.Evolve); Announce($"{name} has grown", $"into {GameData.GetSpecies(g.EvolvedTo).Name}"); if (b.Spots[0].FirstOrDefault(s => s.On && s.V.TeamIndex == i) is { } on) Stage.Burst(on.A.Mid, 0xFFE9A8, 60, 3.2f, .09f, 1.6f, 1, 0); } else Host.Play(Sfx.LevelUp); Toast($"{name} reached level {k.Level}{(g.LearnedMoves.Count > 0 ? $" and learned {string.Join(", ", g.LearnedMoves.Select(m => GameData.GetMove(m).Name))}" : "")}", Ui.Gold); foreach (var m in g.PendingMoves) Learning.Add((k, m));
        }
        dirty = true; if (capped) Toast($"Level {Save.LevelCap} is the limit until your next sigil."); gains = gains.Where(q => q.Xp > 0).OrderByDescending(q => q.Fought).ToList(); string said = gains.Count == 0 ? "" : gains.Count == 1 ? $"{gains[0].Name} gains {gains[0].Xp:N0} xp." : $"Your team gains xp: {string.Join(", ", gains.Take(3).Select(q => $"{q.Name} {q.Xp:N0}"))}{(gains.Count > 3 ? $" and {gains.Count - 3} more kith" : "")}.";
        return $"{said}{(found > 0 ? $" You find {found} glimmer." : "")}".Trim();
    }
    /// <summary>The trade is already in the save by now. This is only the welcome.</summary>
    void TradeDone(Kith got, int slot) { Trade = null; dirty = true; if (slot == 0) RefreshCompanion(); Host.Play(Sfx.Bond); Announce(KithFactory.DisplayName(got), "has come to travel with you"); if (Satchel.Open && Satchel.Page == Page.Trade) Satchel.Show(slot >= 0 ? Page.Team : Page.Den); }
    public (string Title, string Detail) Goal()
    {
        if (!Save.Started) return Starters.Count > 0 ? ("Choose a companion", "Walk up to one and press F") : ("", ""); if (Save.Team.All(k => k.Hp <= 0)) return ("Rest at an aetheryte", "Your team is worn out"); if (Save.Befriended.Count < 2) return ("Befriend a wild kith", Zone is null ? "Head out into the fields" : Carried.Count == 0 ? "Pick up some lanterns at an aetheryte" : "Tire it out, then toss a lantern"); var e = Zones.Elders.FirstOrDefault(x => !Save.HasSigil(x.Index)); if (e is null) return ($"Fill your field book, {Save.Befriended.Count} of {GameData.AllSpecies.Count}", "Something walks between dusk and dawn..."); return ($"Seek {e.Name}", $"{e.ZoneName}, level {e.Level}, by the aetheryte");
    }
}
