using System.Collections.Concurrent; using System.Net; using System.Net.Sockets; using System.Threading.Channels;
namespace Kithlight.Core.Net;

/// <summary>What a duel is waiting for. YourMove: you still have to choose. FoeAway: the other Keeper's connection dropped, and the time is how long they have to come back. FoeChosen: the other Keeper has made their choice, though not what it is.</summary>
public sealed record DuelClock(bool YourMove, bool FoeAway, long EndsAt, string Text, bool FoeChosen = false) { public int SecondsLeft => (int)Math.Max(0, (EndsAt - Environment.TickCount64 + 999) / 1000); }

/// <summary>Connects to a world. Everything is raised from Poll, on the game thread.</summary>
public sealed class WorldClient : IDisposable
{
    /// <summary>One connection. The network side only ever touches this, so an old one can't disturb a new one.</summary>
    sealed class Link
    {
        public readonly ConcurrentQueue<Msg> In = new(); public readonly Channel<Msg> Out = Channel.CreateBounded<Msg>(256); public readonly CancellationTokenSource Cts = new(); public Task Run = Task.CompletedTask; public long Heard; public volatile bool Hurry;
        public void Stop(int within) { Out.Writer.TryComplete(); try { if (within <= 0) Cts.Cancel(); else Cts.CancelAfter(within); } catch (ObjectDisposedException) { } }
    }
    sealed record Target(string Host, int Port, string Password, string Name, string World, Guid Tok);
    sealed class Lost : IOException { public required string Why; public bool Nobody; public override string Message => Why; }

    readonly Dictionary<int, NetPlayer> near = new(); Link? link; Target? target; string lastAt = ""; int revTheirs, revMine, tries; long retryAt, onlineSince, askAt; bool met, told, nobody; Refusal refused;
    bool inDuel; int duelTurn, goTurn; long duelLostAt; Guid offered, here; string said = ""; TradeBook book = new(); SaveData? save; Func<bool>? writeNow; readonly List<Msg> late = new(); readonly List<Task> old = new(); /* trades being settled right now, which will be answered without asking */ readonly HashSet<Guid> live = new(); static long Now => Environment.TickCount64;
    public NetState State { get; private set; } public string LastError { get; private set; } = ""; public int PlayerCount { get; private set; } public IReadOnlyDictionary<int, NetPlayer> Nearby => near;
    public event Action<int, NetPlayer, InviteKind>? InviteReceived; public event Action<int, string>? InviteClosed; public event Action? DuelTeamRequested; public event Action<NetPlayer, List<BattleEvent>>? DuelStarted; public event Action<List<BattleEvent>>? DuelTurn; public event Action<bool>? DuelAwaitingAction; public event Action<int, string>? DuelEnded;
    /// <summary>TradeCompleted is raised only when UseSave hasn't been called, and leaves the swap to you.</summary>
    public event Action<NetPlayer>? TradeOpened; public event Action<Kith?, Kith?, bool, bool>? TradeUpdated; public event Action<Guid, Kith>? TradeCompleted; public event Action<string>? TradeClosed, Notice; public event Action? Disconnected;
    /// <summary>A trade has been carried out in the save: who came, and the team slot they took, or -1 for the den.</summary>
    public event Action<Kith, int>? TradeSaved;

    /// <summary>After having been online, come back by itself when the connection drops: soon at first, then less and less often. Duels always try, for as long as the world waits.</summary>
    public bool AutoReconnect { get; set; }
    /// <summary>False when the last refusal (wrong password, other version) won't get better by trying again.</summary>
    public bool WorthRetrying => refused is not (Refusal.Password or Refusal.Version or Refusal.Name); public Refusal Refused => refused;
    /// <summary>True while finding the way back after a dropped connection.</summary>
    public bool Reconnecting => State == NetState.Connecting && met;
    /// <summary>Turn clock of the current duel, or null.</summary>
    public DuelClock? Clock { get; private set; }
    /// <summary>Asked before a late trade is carried out. Answer false in the middle of a battle, and it waits.</summary>
    public Func<bool>? CanSettle { get; set; }
    /// <summary>First wait before trying again, in seconds. Doubles each time, up to two minutes.</summary>
    public double RetrySeconds { get; init; } = 2; public double DuelRetryFor { get; init; } = 22; public double AskSeconds { get; init; } = 60; public double ConnectSeconds { get; init; } = 8;

    /// <summary>Lets trades write to the save themselves, so that nothing can be lost or doubled if the game or the connection stops half way.
    /// write must put the save on disk before it returns, and say whether that worked. Call it again whenever another save is opened.</summary>
    public void UseSave(SaveData data, Func<bool> write) { save = data; book = data.Trades; writeNow = write; askAt = 0; }

    // --- Coming and going ---
    /// <summary>The address may also hold a port ("host:port"), which then counts instead of the other one.</summary>
    public void Connect(string host, int port, string password, string name, string homeWorld)
    {
        Disconnect(); LastError = ""; refused = Refusal.None; tries = 0; if (!WorldAddress.TryParse(host, port, out var h, out int p)) { LastError = "That doesn't look like a world address."; return; }
        target = new Target(h, p, password ?? "", KithFactory.CleanName(name, 32), KithFactory.CleanName(homeWorld, 24), Guid.NewGuid()); Open();
    }
    void Open()
    {
        var t = target!; State = NetState.Connecting; retryAt = 0; lastAt = said = ""; refused = Refusal.None; var l = link = new Link { Heard = Now, Hurry = inDuel };
        l.Out.Writer.TryWrite(new Msg { T = "hello", V = Wire.Version, S = t.Name, W = t.World, P = t.Password, Tok = t.Tok, Ok = inDuel, N = inDuel ? duelTurn : 0 }); old.RemoveAll(x => x.IsCompleted); double wait = ConnectSeconds; l.Run = Task.Run(() => Run(l, t, wait)); old.Add(l.Run);
    }
    /// <summary>Leaves on purpose. A duel or trade in progress ends at once.</summary>
    public void Disconnect() { if (link is { } l) { bool on = State == NetState.Online; if (on) l.Out.Writer.TryWrite(new Msg { T = "bye" }); l.Stop(on ? 800 : 0); } link = null; target = null; near.Clear(); PlayerCount = 0; State = NetState.Offline; met = false; inDuel = false; duelTurn = 0; duelLostAt = 0; Clock = null; offered = Guid.Empty; late.Clear(); }
    /// <summary>Leaves, and waits briefly until nothing is running any more, so the plugin can be unloaded.</summary>
    public void Dispose() { Disconnect(); try { Task.WaitAll(old.ToArray(), 1500); } catch (AggregateException) { } old.Clear(); }
    void Send(Msg m) { if (State == NetState.Online && link is { } l && !l.Out.Writer.TryWrite(m)) l.Stop(0); }

    // --- The network side ---
    static async Task Run(Link l, Target t, double wait)
    {
        string why = "The world closed the connection."; bool nobody = false; var ct = l.Cts.Token; Task writer = Task.CompletedTask; Socket? s = null;
        try
        {
            s = await Dial(t.Host, t.Port, wait, ct).ConfigureAwait(false); Interlocked.Exchange(ref l.Heard, Now); var stream = new NetworkStream(s, false); writer = Write(l, s, stream, ct);
            await foreach (var m in Wire.Read(stream, () => Wire.MaxFromWorld, ct).ConfigureAwait(false)) { Interlocked.Exchange(ref l.Heard, Now); if (m is null or { T: "pong" }) continue; if (l.In.Count > 2000) break; l.In.Enqueue(m); }
        }
        catch (Lost e) { why = e.Why; nobody = e.Nobody; } catch (Exception e) when (Wire.IsNetworkTrouble(e) || e is InvalidOperationException or ArgumentException) { why = "The connection was lost."; }
        finally { l.Out.Writer.TryComplete(); l.Cts.Cancel(); await writer.ConfigureAwait(false); s?.Dispose(); }
        l.In.Enqueue(new Msg { T = "\0lost", S = why, Ok = nobody }); l.Cts.Dispose();
    }
    /// <summary>Sends what is waiting, and a sign of life when nothing is. Gives up on a world that has gone silent.</summary>
    static async Task Write(Link l, Socket s, NetworkStream stream, CancellationToken ct)
    {
        await Task.Yield(); try
        {
            long pinged = Now; while (true)
            {
                while (l.Out.Reader.TryRead(out var m)) { using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct); limit.CancelAfter(10000); await stream.WriteAsync(Wire.Pack(m), limit.Token).ConfigureAwait(false); pinged = Now; }
                var more = l.Out.Reader.WaitToReadAsync(ct).AsTask(); while (!more.IsCompleted)
                {
                    await Task.WhenAny(more, Task.Delay(500, ct)).ConfigureAwait(false); ct.ThrowIfCancellationRequested(); long quiet = Now - Interlocked.Read(ref l.Heard); if (quiet > (l.Hurry ? 12000 : 40000)) { l.Stop(0); return; }
                    if (!more.IsCompleted && Now - pinged > (l.Hurry ? 4000 : 15000)) { pinged = Now; await stream.WriteAsync(Wire.Pack(new Msg { T = "ping" }), ct).ConfigureAwait(false); }
                }
                if (!await more.ConfigureAwait(false)) { s.Shutdown(SocketShutdown.Send); return; }
            }
        }
        catch (Exception e) when (Wire.IsNetworkTrouble(e)) { }
    }
    /// <summary>Finds the way to a world. A name can stand for several addresses, old style and new, so they are tried a moment apart and the first to answer wins.</summary>
    static async Task<Socket> Dial(string host, int port, double wait, CancellationToken ct)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct); limit.CancelAfter(TimeSpan.FromSeconds(wait)); IPAddress[] at;
        try { at = IPAddress.TryParse(host, out var ip) ? [ip] : await Dns.GetHostAddressesAsync(host, limit.Token).WaitAsync(limit.Token).ConfigureAwait(false); }
        catch (Exception e) when (e is SocketException or ArgumentException) { throw new Lost { Why = "There is no world by that name. Check the address." }; }
        catch (OperationCanceledException) { throw new Lost { Why = "Looking up that address took too long. Check your internet connection." }; }
        var six = at.Where(a => a.AddressFamily == AddressFamily.InterNetworkV6 && Socket.OSSupportsIPv6).ToList(); var four = at.Where(a => a.AddressFamily == AddressFamily.InterNetwork).ToList(); var order = new List<IPAddress>(); for (int i = 0; i < Math.Max(six.Count, four.Count); i++) { if (i < six.Count) order.Add(six[i]); if (i < four.Count) order.Add(four[i]); }
        var going = new List<Task<Socket>>(); int next = 0; bool closed = false; Socket? won = null;
        try
        {
            while (won is null && (next < Math.Min(order.Count, 8) || going.Count > 0))
            {
                if (next < Math.Min(order.Count, 8)) going.Add(Try(order[next++], port, limit.Token)); var pause = next < Math.Min(order.Count, 8) ? Task.Delay(300, limit.Token) : Task.Delay(Timeout.Infinite, limit.Token);
                while (going.Count > 0) { var first = await Task.WhenAny(going.Cast<Task>().Append(pause)).ConfigureAwait(false); if (first == pause) break; going.Remove((Task<Socket>)first); try { won = await ((Task<Socket>)first).ConfigureAwait(false); break; } catch (SocketException e) { closed |= e.SocketErrorCode == SocketError.ConnectionRefused; if (next < Math.Min(order.Count, 8)) break; } }
                if (limit.IsCancellationRequested && won is null) break;
            }
        }
        catch (OperationCanceledException) { }
        finally { foreach (var t in going) _ = t.ContinueWith(x => { if (x.IsCompletedSuccessfully) x.Result.Dispose(); else _ = x.Exception; }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default); }
        if (won is not null) return won; ct.ThrowIfCancellationRequested();
        if (closed) throw new Lost { Why = $"That computer is there, but no world is open on port {port}.", Nobody = true }; if (limit.IsCancellationRequested) throw new Lost { Why = $"Nobody answered at that address. The world may be closed, or port {port} may not be let through." }; throw new Lost { Why = "Couldn't reach that address. Check it, and your internet connection." };
    }
    static async Task<Socket> Try(IPAddress a, int port, CancellationToken ct)
    {
        var s = new Socket(a.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true }; try { await s.ConnectAsync(new IPEndPoint(a, port), ct).ConfigureAwait(false); return s; } catch { s.Dispose(); throw; }
    }

    // --- What the game can ask for ---
    public void SetPresence(uint territory, string currentWorld, uint instance, Kith? c, bool busy)
    {
        if (State != NetState.Online) return; string loc = territory == 0 ? "" : $"{territory}/{currentWorld}/{instance}", key = $"{loc}|{c?.Species}|{c?.Level}|{c?.Nickname}|{c?.Prismatic}|{busy}";
        if (key != lastAt) { lastAt = key; Send(new Msg { T = "at", Key = loc, Who = new NetPlayer { CompanionSpecies = c?.Species ?? 0, CompanionLevel = c?.Level ?? 1, CompanionName = c?.Nickname ?? "", CompanionPrismatic = c?.Prismatic ?? false, Busy = busy } }); }
    }
    public void Invite(int id, InviteKind k) => Send(new Msg { T = "invite", Id = id, Kind = k }); public void Answer(int id, bool ok) => Send(new Msg { T = "answer", Id = id, Ok = ok }); public void CancelInvite() => Send(new Msg { T = "uninvite" });
    public void SendDuelTeam(IList<Kith> team) => Send(new Msg { T = "team", Team = team.Take(BattleRules.MaxTeam).ToList() }); 
    /// <summary>What your kith do this turn, one for each of your two spots, null for a spot that has nothing to choose. Can be sent again to change your mind, for as long as the other side hasn't chosen and your own time isn't up.
    /// If it isn't allowed, Notice says why, and DuelAwaitingAction is raised again unless an earlier choice still stands.</summary>
    public void SendDuelAction(BattleAction?[] a) => Send(new Msg { T = "act", Acts = a, N = goTurn });
    /// <summary>Takes your choice back. DuelAwaitingAction is raised again if there was still time; if the turn has already been played, nothing happens.</summary>
    public void TakeBackDuelAction() => Send(new Msg { T = "rethink", N = goTurn });
    /// <summary>Gives up, also while the connection is down.</summary>
    public void ForfeitDuel() { if (State == NetState.Online) Send(new Msg { T = "forfeit" }); else if (inDuel) { StopDuel(); DuelEnded?.Invoke(1, "You gave up the duel."); } }
    public void OfferTrade(Kith? k) { if (k is not null && book.Holds(k.Id)) { Notice?.Invoke($"{KithFactory.DisplayName(k)} is still part of an earlier trade."); return; } offered = k?.Id ?? Guid.Empty; Send(new Msg { T = "offer", K = k }); }
    public void ConfirmTrade(bool ready) => Send(new Msg { T = "ready", Ok = ready, N = revTheirs, V = revMine }); public void CancelTrade() => Send(new Msg { T = "untrade" });
    /// <summary>True while this kith is part of a trade that isn't settled yet.</summary>
    public bool Holds(Kith k) => book.Holds(k.Id);

    static NetPlayer Clean(NetPlayer? p) => p is null ? new() { Name = "Keeper" } : new() { Id = p.Id, Name = KithFactory.CleanName(p.Name, 32), HomeWorld = KithFactory.CleanName(p.HomeWorld, 24), CompanionSpecies = GameData.SpeciesExists(p.CompanionSpecies) ? p.CompanionSpecies : 0, CompanionLevel = Math.Clamp(p.CompanionLevel, 1, BattleRules.MaxLevel), CompanionName = KithFactory.CleanName(p.CompanionName), CompanionPrismatic = p.CompanionPrismatic, Busy = p.Busy };
    static FighterView Clean(FighterView? v) { v ??= new(); if (!GameData.SpeciesExists(v.Species)) v.Species = 1; v.Name = KithFactory.CleanName(v.Name, 20); v.MaxHp = Math.Clamp(v.MaxHp, 1, 99999); v.Hp = Math.Clamp(v.Hp, 0, v.MaxHp); v.Level = Math.Clamp(v.Level, 1, BattleRules.MaxLevel); v.Holds = v.Holds?.Take(4).Select(u => Math.Clamp(u, 0, 99)).ToList(); v.Slot = Math.Clamp(v.Slot, 0, 1); v.MaxStamina = Math.Clamp(v.MaxStamina, 1, 9999); v.Stamina = Math.Clamp(v.Stamina, 0, v.MaxStamina); v.Steps = Enumerable.Range(0, 7).Select(i => Math.Clamp(v.Steps?.ElementAtOrDefault(i) ?? 0, -BattleRules.MaxStep, BattleRules.MaxStep)).ToArray(); v.Conditions = (v.Conditions ?? new()).Where(c => c is not null && Enum.IsDefined(c.Status)).Take(BattleRules.MaxConditions).ToList(); foreach (var c in v.Conditions) c.Turns = Math.Clamp(c.Turns, 0, 99); v.TeamSize = Math.Clamp(v.TeamSize, 0, 6); v.TeamAlive = Math.Clamp(v.TeamAlive, 0, 6); v.TeamIndex = Math.Clamp(v.TeamIndex, 0, 5); return v; }
    static List<BattleEvent> Clean(List<BattleEvent>? l) => (l ?? new()).Where(e => e is not null && Enum.IsDefined(e.Kind)).Take(600).Select(e => { e.Side = Math.Clamp(e.Side, 0, 1); e.Slot = Math.Clamp(e.Slot, 0, 1); e.TargetSide = Math.Clamp(e.TargetSide, -1, 1); e.TargetSlot = Math.Clamp(e.TargetSlot, -1, 1); e.Text = KithFactory.CleanName(e.Text, 140); e.MoveKey ??= ""; if (!Enum.IsDefined(e.Status)) e.Status = Status.None; if (!Enum.IsDefined(e.Stat)) e.Stat = Stat.Vigor; if (e.View is not null) e.View = Clean(e.View); return e; }).ToList();
    public void Poll()
    {
        if (link is null && target is not null && retryAt > 0 && Now >= retryAt) Open();
        if (link is { } l) for (int n = 0; n < 200 && l == link && l.In.TryDequeue(out var m); n++) Handle(m);
        if (duelLostAt > 0 && State != NetState.Online && Now - duelLostAt > DuelRetryFor * 1000) { bool n = nobody; StopDuel(); DuelEnded?.Invoke(n ? 2 : 1, n ? "The world is gone, so nobody wins this one." : "You couldn't get back in time."); if (State == NetState.Connecting) GiveUpOrWait(); }
        if (State != NetState.Online) return; if (tries > 0 && Now - onlineSince > 60000) tries = 0; if (link is { } k) k.Hurry = inDuel;
        if (late.Count > 0 && (CanSettle?.Invoke() ?? true)) { var todo = late.ToList(); late.Clear(); foreach (var m in todo) Settled(m); }
        if (book.Open.Count > 0 && Now >= askAt) { askAt = Now + (long)(AskSeconds * 1000); foreach (var t in book.Open.Where(t => !live.Contains(t.Id)).Take(20)) Send(new Msg { T = "settle?", Tid = t.Id, Wid = t.World, /* only another world needs to know who else to ask */ Who = t.World == here ? null : new NetPlayer { Name = t.With, HomeWorld = t.WithWorld } }); }
    }
    void StopDuel() { inDuel = false; duelTurn = goTurn = 0; duelLostAt = 0; Clock = null; }
    void OnLost(Msg m)
    {
        link!.Stop(0); link = null; near.Clear(); PlayerCount = 0; offered = Guid.Empty; late.Clear(); askAt = 0; nobody = m.Ok; LastError = said != "" ? said : m.S ?? "";
        if (inDuel && WorthRetrying) { if (duelLostAt == 0) { duelLostAt = Now; tries = 0; } State = NetState.Connecting; retryAt = Now + Math.Min(1500, 200L << Math.Min(tries++, 3)); return; }
        if (inDuel) { StopDuel(); DuelEnded?.Invoke(2, "The duel was called off."); } GiveUpOrWait();
    }
    /// <summary>The connection is gone and nothing is urgent.</summary>
    void GiveUpOrWait()
    {
        if (AutoReconnect && met && WorthRetrying) { State = NetState.Connecting; if (link is null) { retryAt = Now + (long)(Math.Min(120, RetrySeconds * Math.Pow(2, Math.Min(tries++, 10))) * 1000 * (.75 + Random.Shared.NextDouble() * .5)); } }
        else { bool was = met; if (link is { } l) { l.Stop(0); link = null; } State = NetState.Offline; target = null; met = false; retryAt = 0; if (!was) return; }
        if (!told) { told = true; Disconnected?.Invoke(); }
    }
    void Handle(Msg m)
    {
        switch (m.T)
        {
            case "\0lost": OnLost(m); break;
            case "no": refused = m.N != 0 && Enum.IsDefined((Refusal)m.N) ? (Refusal)m.N : m.S?.Contains("different version") == true ? Refusal.Version : Refusal.Other; said = m.N == 0 && refused == Refusal.Version ? "This world runs an older Kithlight than yours. Ask the host to update." : KithFactory.CleanName(m.S, 120); break;
            case "bye": said = KithFactory.CleanName(m.S, 120); if (inDuel) { StopDuel(); DuelEnded?.Invoke(2, "The world closed, so nobody wins this one."); } break;
            case "welcome": State = NetState.Online; onlineSince = Now; met = true; told = false; here = m.Wid; live.Clear(); duelLostAt = 0; askAt = 0; lastAt = ""; LastError = ""; break; case "count": PlayerCount = Math.Max(0, m.N); break;
            case "zone": near.Clear(); foreach (var p in (m.All ?? new()).Where(p => p is not null).Take(200)) near[p.Id] = Clean(p); break;
            case "see": if (m.Who is not null && (near.Count < 300 || near.ContainsKey(m.Who.Id))) near[m.Who.Id] = Clean(m.Who); break; case "gone": near.Remove(m.Id); break; case "note": Notice?.Invoke(KithFactory.CleanName(m.S, 120)); break;
            case "invite": if (Enum.IsDefined(m.Kind)) InviteReceived?.Invoke(m.Id, Clean(m.Who), m.Kind); break; case "uninvite": InviteClosed?.Invoke(m.Id, KithFactory.CleanName(m.S, 120)); break;
            case "team?": StopDuel(); inDuel = true; if (link is { } l) l.Hurry = true; DuelTeamRequested?.Invoke(); break;
            case "duel": if (!inDuel || m.N <= duelTurn) break; duelTurn = m.N; DuelStarted?.Invoke(Clean(m.Who), Clean(m.Ev)); break; case "turn": if (!inDuel || m.N <= duelTurn) break; duelTurn = m.N; DuelTurn?.Invoke(Clean(m.Ev)); break;
            case "go": if (!inDuel) { Send(new Msg { T = "forfeit" }); break; } goTurn = m.N; DuelAwaitingAction?.Invoke(m.Ok); break; case "clock": if (inDuel) Clock = new DuelClock(m.Ok, m.R1, Now + Math.Clamp(m.V, 0, 600000), KithFactory.CleanName(m.S, 120), m.R2); break;
            case "over": if (!inDuel) break; StopDuel(); DuelEnded?.Invoke(m.N is 0 or 1 ? m.N : 2, KithFactory.CleanName(m.S, 120)); break;
            case "trade": revTheirs = revMine = 0; offered = Guid.Empty; TradeOpened?.Invoke(Clean(m.Who)); break; case "offers": revTheirs = m.N; revMine = m.V; TradeUpdated?.Invoke(KithFactory.Sanitize(m.K) ? m.K : null, KithFactory.Sanitize(m.K2) ? m.K2 : null, m.R1, m.R2); break;
            case "untrade": offered = Guid.Empty; TradeClosed?.Invoke(KithFactory.CleanName(m.S, 120)); break;
            case "prep": Prepare(m); break; case "settled": if (m.Ok && book.Find(m.Tid) is not null && !(CanSettle?.Invoke() ?? true)) late.Add(m); else Settled(m); break;
            case "tell?": Send(new Msg { T = "tell", Tid = m.Tid, Id = m.Id, N = book.Past.FirstOrDefault(t => t.Id == m.Tid) is { } r ? r.Ok ? 1 : 2 : book.Find(m.Tid) is not null || save is null ? 3 : 2 }); break;
        }
    }

    // --- Trades: see WorldServer for how they are settled ---
    bool WriteSave() { try { return writeNow?.Invoke() ?? true; } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; } }
    void Prepare(Msg m)
    {
        var who = Clean(m.Who); bool ok = m.Tid != Guid.Empty && m.Gid != Guid.Empty && m.Gid == offered && !book.Holds(m.Gid) && book.Find(m.Tid) is null && KithFactory.Sanitize(m.K) && (save is null || save.Team.Concat(save.Den).Any(k => k.Id == m.Gid) && save.Team.Concat(save.Den).All(k => k.Id != m.K!.Id));
        if (ok) { book.Open.Add(new PendingTrade { Id = m.Tid, World = m.Wid, Given = m.Gid, Got = m.K!, With = who.Name, WithWorld = who.HomeWorld, At = DateTimeOffset.UtcNow.ToUnixTimeSeconds() }); if (!WriteSave()) { book.Open.RemoveAll(t => t.Id == m.Tid); ok = false; } else live.Add(m.Tid); }
        Send(new Msg { T = "held", Tid = m.Tid, Ok = ok });
    }
    void Settled(Msg m)
    {
        string why = KithFactory.CleanName(m.S, 120); offered = Guid.Empty; if (book.Find(m.Tid) is not { } t) { if (!m.Ok && why != "") TradeClosed?.Invoke(why); return; }
        if (!m.Ok) { book.Close(t.Id, false); WriteSave(); TradeClosed?.Invoke(why != "" ? why : $"Your trade with {t.With} didn't go through. Everyone stays where they were."); return; }
        if (save is null) { book.Close(t.Id, true); TradeCompleted?.Invoke(t.Given, t.Got); return; } int slot = TradeBook.Swap(save, t); WriteSave(); TradeSaved?.Invoke(t.Got, slot);
    }
}
