using System.Net; using System.Net.Sockets; using System.Security.Cryptography; using System.Text; using System.Threading.Channels;
namespace Kithlight.Core.Net;

/// <summary>The meeting point where Keepers see, duel and trade with each other. It knows names and zones, never positions or account details.</summary>
public sealed class WorldServer : IDisposable
{
    sealed class Client
    {
        public int Id; public required TcpClient Tcp; public required string Net; public bool In; public NetPlayer P = new(); public Guid Tok; public string Loc = ""; public Duel? Duel; public Trade? Trade;
        public double Tokens = 60; public long Last = Environment.TickCount64, Refill = Environment.TickCount64, CloseAt = long.MaxValue; public volatile bool Closing; public int Queued; public required int MaxQueued; public Task Run = Task.CompletedTask;
        public readonly Channel<byte[]> Out = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(512) { FullMode = BoundedChannelFullMode.Wait, SingleReader = true });
        public void Send(Msg m) => Send(Wire.Pack(m));
        /// <summary>Never waits. Someone who can't keep up is let go, so they can't slow down or fill up the world.</summary>
        public void Send(byte[] b) { if (Closing) return; if (Interlocked.Add(ref Queued, b.Length) > MaxQueued || !Out.Writer.TryWrite(b)) Kill(); }
        /// <summary>Sends what is waiting, then closes.</summary>
        public void Finish() { if (Closing) return; Closing = true; CloseAt = Environment.TickCount64 + 1500; Out.Writer.TryComplete(); }
        public void Kill() { Closing = true; Out.Writer.TryComplete(); try { Tcp.Close(); } catch (SocketException) { } }
    }
    sealed class Invite { public int Id; public required Client From, To; public InviteKind Kind; public long Until; }
    /// <summary>A place in a duel. It stays taken for a while when its Keeper's connection drops.</summary>
    sealed class Seat { public Client? C; public required NetPlayer P; public required Guid Tok; public List<Kith>? Team; public BattleAction?[]? Act; /* chosen in time, rather than for them */ public bool Own; public int MissedInARow, Missed; public long Until, Left, AwaySince, AwayUntil, Patience; public readonly List<(int N, byte[] Line)> Sent = new(); }
    sealed class Duel { public required Seat[] S; public BattleEngine? E; /* who was last seen on each spot */ public readonly FighterView?[,] Out = new FighterView?[2, 2]; public int Turn; public long Until; public bool Away => S[0].C is null || S[1].C is null; }
    sealed class Trade { public required Client[] C; public Kith?[] Offer = new Kith?[2]; public bool[] Ready = new bool[2], Held = new bool[2]; public int[] Rev = new int[2]; public Guid Id; public long Until; }

    readonly object gate = new(); readonly int port, max; readonly byte[] pass; readonly Dictionary<int, Client> clients = new(); readonly Dictionary<int, Invite> invites = new(); readonly List<Duel> duels = new(); readonly List<Trade> settling = new();
    readonly Dictionary<Guid, (int Result, string Why, long Until)> ended = new(); readonly Dictionary<string, (int N, long Until)> guesses = new(); int refusing; bool countChanged;
    TcpListener? listener; CancellationTokenSource? cts; Timer? timer; TradeLedger? ledger; Task accepting = Task.CompletedTask; int next = 1, nextInvite = 1;
    public int TurnSeconds { get; init; } = 45; public int IdleSeconds { get; init; } = 45; /// <summary>How long a new connection may take to introduce itself.</summary>
    public double HelloSeconds { get; init; } = 8; public int PerIp { get; init; } = 8; public double MessagesPerSecond { get; init; } = 20;
    /// <summary>How long a duel waits for someone whose connection dropped, each time and in all.</summary>
    public double GraceSeconds { get; init; } = 20; public double GraceInAll { get; init; } = 60;
    /// <summary>How long both sides get to write a trade down.</summary>
    public double SettleSeconds { get; init; } = 15; public int MaxQueuedBytes { get; init; } = 1 << 20;
    /// <summary>A file that remembers which trades went through, so they can still be settled after the world was closed or crashed.</summary>
    public string? LedgerPath { get; init; } /// <summary>The address to listen on. Every one the computer has, if left out.</summary>
    public IPAddress? Bind { get; init; }
    public bool Running { get; private set; } public int Port { get; private set; } public event Action<string>? Log; public int PlayerCount { get { lock (gate) return clients.Values.Count(c => c.In); } }
    public WorldServer(int port, string password, int maxPlayers) { this.port = port; max = Math.Clamp(maxPlayers, 2, 1000); pass = SHA256.HashData(Encoding.UTF8.GetBytes(password ?? "")); }
    static long Now => Environment.TickCount64;

    /// <summary>Opens the world. Throws SocketException if the port can't be used.</summary>
    public void Start()
    {
        if (Running) return; TcpListener l; bool all = Bind is null && Socket.OSSupportsIPv6;
        l = null!; try { l = new TcpListener(Bind ?? (all ? IPAddress.IPv6Any : IPAddress.Any), port); if (all) l.Server.DualMode = true; l.Start(128); }
        catch (SocketException e) when (all && e.SocketErrorCode is SocketError.AddressFamilyNotSupported or SocketError.AddressNotAvailable or SocketError.OperationNotSupported or SocketError.ProtocolOption) { l = new TcpListener(IPAddress.Any, port); l.Start(128); all = false; }
        listener = l; Port = ((IPEndPoint)l.LocalEndpoint).Port; ledger = new TradeLedger(LedgerPath, Say); cts = new(); Running = true; accepting = Accept(l, cts.Token); timer = new Timer(_ => Tick(), null, 100, 100); Say($"World open on port {Port}.");
    }
    /// <summary>Tells everyone, then closes. Waits a moment for that to be done, never longer than about a second.</summary>
    public void Stop()
    {
        if (!Running) return; Task[] left; lock (gate)
        {
            Running = false; foreach (var d in duels.ToList()) EndDuel(d, 2, "The world closed, so nobody wins this one."); foreach (var t in settling.ToList()) EndTrade(t, "The world closed."); left = clients.Values.Select(c => c.Run).Append(accepting).ToArray();
            foreach (var c in clients.Values) { c.Send(new Msg { T = "bye", S = "The host closed the world." }); c.Finish(); }
        }
        timer!.Dispose(); listener!.Stop(); bool quiet = Quiet(left, 500); lock (gate) { foreach (var c in clients.Values) c.Kill(); clients.Clear(); invites.Clear(); duels.Clear(); settling.Clear(); ended.Clear(); guesses.Clear(); } cts!.Cancel(); if (!quiet) Quiet(left, 500); cts.Dispose(); ledger?.Dispose(); Say("World closed.");
    }
    static bool Quiet(Task[] t, int ms) { try { return Task.WaitAll(t, ms); } catch (AggregateException) { return true; } }
    public void Dispose() => Stop();
    void Say(string s) { try { Log?.Invoke(s); } catch (Exception e) when (e is IOException or ObjectDisposedException) { } }

    // --- Connections ---
    /// <summary>One home counts as one address, which for IPv6 means a whole /64.</summary>
    static string NetOf(IPAddress a) { if (a.IsIPv4MappedToIPv6) a = a.MapToIPv4(); return a.AddressFamily == AddressFamily.InterNetworkV6 ? Convert.ToHexString(a.GetAddressBytes(), 0, 8) : a.ToString(); }
    async Task Accept(TcpListener l, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            TcpClient t; try { t = await l.AcceptTcpClientAsync(ct).ConfigureAwait(false); } catch (OperationCanceledException) { return; } catch (Exception e) when (e is ObjectDisposedException or InvalidOperationException) { return; } catch (SocketException) { if (!Running) return; await Task.Delay(50, CancellationToken.None).ConfigureAwait(false); continue; }
            Client c; try { t.NoDelay = true; t.SendBufferSize = 65536; c = new Client { Tcp = t, MaxQueued = MaxQueuedBytes, Net = t.Client.RemoteEndPoint is IPEndPoint r ? NetOf(r.Address) : "" }; } catch (Exception e) when (Wire.IsNetworkTrouble(e)) { t.Dispose(); continue; }
            lock (gate)
            {
                if (!Running) { t.Dispose(); return; } bool full = clients.Count >= max + 16;
                if (full || clients.Values.Count(x => x.Net == c.Net) >= PerIp) { if (refusing < 32) { refusing++; _ = TurnAway(c, full ? "This world is full." : "Too many connections from your address."); } else t.Dispose(); continue; }
                c.Id = next++; clients[c.Id] = c; c.Run = Task.Run(() => Serve(c, ct), CancellationToken.None);
            }
        }
    }
    /// <summary>Says why, and gives the other side a moment to hear it.</summary>
    async Task TurnAway(Client c, string why)
    {
        try { using var limit = new CancellationTokenSource(1000); var s = c.Tcp.GetStream(); await s.WriteAsync(Wire.Pack(new Msg { T = "no", S = why, N = (int)Refusal.Full }), limit.Token).ConfigureAwait(false); c.Tcp.Client.Shutdown(SocketShutdown.Send); var b = new byte[4096]; while (await s.ReadAsync(b, limit.Token).ConfigureAwait(false) > 0) { } }
        catch (Exception e) when (Wire.IsNetworkTrouble(e)) { } finally { c.Tcp.Dispose(); lock (gate) refusing--; }
    }
    async Task Serve(Client c, CancellationToken ct)
    {
        Task writer = Task.CompletedTask; try
        {
            var s = c.Tcp.GetStream(); writer = Write(c, s, ct); int junk = 0;
            await foreach (var m in Wire.Read(s, () => c.In ? Wire.MaxLine : Wire.MaxHello, ct).ConfigureAwait(false))
            {
                if (m is null) { if (++junk > 5) break; continue; }
                lock (gate)
                {
                    if (!clients.ContainsKey(c.Id)) break; long now = Now; c.Tokens = Math.Min(60, c.Tokens + (now - c.Refill) * MessagesPerSecond / 1000); c.Refill = c.Last = now; if (--c.Tokens < 0) break; if (c.Closing) continue;
                    try { Handle(c, m); } catch (Exception e) when (e is not OutOfMemoryException) { Say($"Ignored a bad message{(c.In ? " from " + c.P.Name : "")}: {e.GetType().Name}"); if (++junk > 5) break; }
                }
            }
        }
        catch (Exception e) when (Wire.IsNetworkTrouble(e) || e is InvalidOperationException) { }
        finally { lock (gate) { Drop(c, false); c.Finish(); } await writer.ConfigureAwait(false); c.Kill(); c.Tcp.Dispose(); }
    }
    static async Task Write(Client c, NetworkStream s, CancellationToken ct)
    {
        await Task.Yield(); try
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
            await foreach (var b in c.Out.Reader.ReadAllAsync(ct).ConfigureAwait(false)) { limit.CancelAfter(10000); await s.WriteAsync(b, limit.Token).ConfigureAwait(false); limit.CancelAfter(Timeout.Infinite); Interlocked.Add(ref c.Queued, -b.Length); }
            c.Tcp.Client.Shutdown(SocketShutdown.Send);
        }
        catch (Exception e) when (Wire.IsNetworkTrouble(e) || e is NullReferenceException) { c.Kill(); }
    }
    /// <summary>Takes someone out of the world. If they didn't mean to go, their place in a duel is kept for a while.</summary>
    void Drop(Client c, bool meant)
    {
        if (!clients.Remove(c.Id)) return; if (c.Duel is { } d) { c.Duel = null; var seat = d.S[Side(d, c)]; seat.C = null; if (meant || !Running || seat.Patience <= 0) EndDuel(d, 1 - Array.IndexOf(d.S, seat), "The other Keeper left."); else WaitFor(d, seat); }
        if (c.Trade is { } t) EndTrade(t, "The other Keeper left."); foreach (var i in invites.Values.Where(i => i.From == c || i.To == c).ToList()) CloseInvite(i, "They left.");
        string loc = c.Loc; c.Loc = ""; if (c.In) { c.In = false; Around(loc, new Msg { T = "gone", Id = c.Id }); countChanged = true; Say($"{c.P.Name} left."); }
    }
    void Around(string loc, Msg m, Client? not = null) { if (loc == "") return; byte[]? b = null; foreach (var o in clients.Values) if (o != not && o.In && o.Loc == loc) o.Send(b ??= Wire.Pack(m)); }
    static int Side(Duel d, Client c) => d.S[0].C == c ? 0 : 1; static int Side(Trade t, Client c) => t.C[0] == c ? 0 : 1;
    static bool Free(Client c) => c.Duel is null && c.Trade is null && !c.P.Busy;
    /// <summary>A zone, a world and an instance, and nothing else.</summary>
    static string Zone(string? key)
    {
        if (string.IsNullOrEmpty(key) || key.Length > 64) return ""; var p = key.Split('/');
        return p.Length == 3 && p[0].Length is > 0 and <= 6 && p[0].All(char.IsAsciiDigit) && p[1].Length <= 24 && p[1].All(x => char.IsLetterOrDigit(x) || x is '\'' or '-' or ' ') && p[2].Length is > 0 and <= 3 && p[2].All(char.IsAsciiDigit) ? key : "";
    }

    void Hello(Client c, Msg m)
    {
        void No(Refusal r, string why) { c.Send(new Msg { T = "no", S = why, N = (int)r }); c.Finish(); }
        if (m.T != "hello") { No(Refusal.Other, "Say hello first."); return; }
        if (m.V != Wire.Version) { No(Refusal.Version, m.V < Wire.Version ? "This world runs a newer Kithlight than yours. Update the plugin to join." : "This world runs an older Kithlight than yours. Ask the host to update."); return; }
        if (guesses.TryGetValue(c.Net, out var g) && g.N >= 10 && g.Until > Now) { No(Refusal.TooManyTries, "Too many wrong passwords. Try again in a minute."); return; }
        if (!CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(m.P ?? "")), pass)) { if (guesses.Count < 10000) guesses[c.Net] = (g.Until > Now ? g.N + 1 : 1, Now + 60000); No(Refusal.Password, "Wrong password."); return; }
        string name = KithFactory.CleanName(m.S, 32), home = KithFactory.CleanName(m.W, 24); if (name.Length < 2) { No(Refusal.Name, "A name is needed."); return; }
        // The same visit again: its old connection just hasn't been missed yet
        if (m.Tok != Guid.Empty && clients.Values.FirstOrDefault(x => x.In && x.Tok == m.Tok) is { } twin) { Drop(twin, false); twin.Kill(); }
        Seat? seat = null; Duel? duel = null; if (m.Tok != Guid.Empty) foreach (var d in duels) foreach (var s in d.S) if (s.C is null && s.Tok == m.Tok) { seat = s; duel = d; }
        if (seat is not null && !m.Ok) { EndDuel(duel!, 1 - Array.IndexOf(duel!.S, seat), "The other Keeper left."); seat = null; }
        if (seat is null && clients.Values.Count(x => x.In) >= max) { No(Refusal.Full, "This world is full."); return; }
        // The same Keeper from the same place, but starting afresh: whatever they were doing before is over
        foreach (var old in clients.Values.Where(x => x.In && x.P.Name == name && x.P.HomeWorld == home && x.Net == c.Net).ToList()) { Drop(old, true); old.Kill(); }
        c.P = new NetPlayer { Id = c.Id, Name = name, HomeWorld = home }; c.Tok = m.Tok; c.In = true; c.Send(new Msg { T = "welcome", Id = c.Id, Wid = ledger!.World }); countChanged = true; Say($"{name} arrived.");
        if (seat is not null) Resume(duel!, seat, c, m.N); else if (m.Ok) { ended.TryGetValue(m.Tok, out var e); bool known = e.Until > Now; c.Send(new Msg { T = "over", N = known ? e.Result : 2, S = known ? e.Why : "The duel was called off." }); }
    }

    void Handle(Client c, Msg m)
    {
        if (!c.In) { Hello(c, m); return; }
        switch (m.T)
        {
            case "ping": c.Send(new Msg { T = "pong" }); return;
            case "bye": Drop(c, true); c.Finish(); return;
            case "at":
                {
                    string loc = Zone(m.Key); var w = m.Who; if (w is not null) { c.P.CompanionSpecies = GameData.SpeciesExists(w.CompanionSpecies) ? w.CompanionSpecies : 0; c.P.CompanionLevel = Math.Clamp(w.CompanionLevel, 1, BattleRules.MaxLevel); c.P.CompanionName = KithFactory.CleanName(w.CompanionName); c.P.CompanionPrismatic = w.CompanionPrismatic; c.P.Busy = w.Busy; }
                    if (loc != c.Loc) { Around(c.Loc, new Msg { T = "gone", Id = c.Id }, c); c.Loc = loc; c.Send(new Msg { T = "zone", All = clients.Values.Where(o => o != c && o.In && loc != "" && o.Loc == loc).Take(200).Select(o => o.P).ToList() }); }
                    Around(loc, new Msg { T = "see", Who = c.P }, c); return;
                }
            case "invite":
                {
                    if (!Enum.IsDefined(m.Kind) || !clients.TryGetValue(m.Id, out var to) || to == c || !to.In || to.Loc != c.Loc || c.Loc == "") { c.Send(new Msg { T = "note", S = "They're not here any more." }); return; }
                    if (c.Duel is not null || c.Trade is not null || !Free(to)) { c.Send(new Msg { T = "note", S = $"{to.P.Name} is busy right now." }); return; } if (invites.Values.Any(i => i.From == c)) { c.Send(new Msg { T = "note", S = "You already have an invitation out." }); return; }
                    var v = new Invite { Id = nextInvite++, From = c, To = to, Kind = m.Kind, Until = Now + 30000 }; invites[v.Id] = v; to.Send(new Msg { T = "invite", Id = v.Id, Who = c.P, Kind = v.Kind }); c.Send(new Msg { T = "note", S = $"Waiting for {to.P.Name}..." }); return;
                }
            case "uninvite": foreach (var i in invites.Values.Where(i => i.From == c).ToList()) CloseInvite(i, "Invitation withdrawn."); return;
            case "answer":
                {
                    if (!invites.TryGetValue(m.Id, out var i) || i.To != c) return; if (!m.Ok) { CloseInvite(i, $"{c.P.Name} declined."); return; } invites.Remove(i.Id);
                    if (i.From.Duel is not null || i.From.Trade is not null || c.Duel is not null || c.Trade is not null) { i.From.Send(new Msg { T = "uninvite", Id = i.Id, S = "Too late, someone is busy." }); c.Send(new Msg { T = "uninvite", Id = i.Id, S = "Too late, someone is busy." }); return; }
                    if (i.Kind == InviteKind.Duel) { Seat Sit(Client x) => new() { C = x, P = x.P, Tok = x.Tok, Patience = (long)(GraceInAll * 1000) }; var d = new Duel { S = [Sit(i.From), Sit(c)], Until = Now + 20000 }; i.From.Duel = c.Duel = d; duels.Add(d); foreach (var x in d.S) x.C!.Send(new Msg { T = "team?" }); }
                    else { var t = new Trade { C = [i.From, c] }; i.From.Trade = c.Trade = t; i.From.Send(new Msg { T = "trade", Who = c.P }); c.Send(new Msg { T = "trade", Who = i.From.P }); }
                    return;
                }
            case "team":
                {
                    if (c.Duel is not { E: null } d) return; int s = Side(d, c); if (d.S[s].Team is not null) return; var team = (m.Team ?? new()).Take(BattleRules.MaxTeam).Where(k => KithFactory.Sanitize(k)).ToList(); if (team.Count == 0) { EndDuel(d, 1 - s, "No kith to battle with."); return; } d.S[s].Team = team;
                    if (d.S[0].Team is null || d.S[1].Team is null) return; List<BattleEvent>[] open; try { d.E = new BattleEngine(d.S[0].Team!, d.S[1].Team!, false, RandomNumberGenerator.GetInt32(int.MaxValue), true) { Duel = true }; open = Told(d, d.E.Start()); } catch (Exception e) when (e is not OutOfMemoryException) { CallOff(d, e); return; } d.Turn = 1; Say($"{d.S[0].P.Name} and {d.S[1].P.Name} begin a duel.");
                    for (int k = 0; k < 2; k++) Tell(d, k, new Msg { T = "duel", Who = d.S[1 - k].P, Ev = open[k], N = d.Turn }); if (d.E.Over) EndDuel(d, d.E.Result, ""); else Await(d); return;
                }
            case "act":
                {
                    // The number says which turn they were looking at. Anything else came too late, and must not count for the next one.
                    if (c.Duel is not { E: not null } d || m.Acts is null || m.N != d.Turn) return; int s = Side(d, c); var seat = d.S[s]; if (!Wanted(d, s)) return;
                    // Until the other side is in too, a new choice takes the place of the old one, but only within their own time
                    bool again = seat.Act is not null; if (again && !InTime(d, seat)) { c.Send(new Msg { T = "note", S = "Too late to change your mind." }); return; }
                    if (!Legal(d.E, s, m.Acts, out var acts, out string why)) { c.Send(new Msg { T = "note", S = why }); if (!again) c.Send(new Msg { T = "go", Ok = d.E.NeedsSwap(s), N = d.Turn }); return; }
                    seat.Act = acts; seat.Own = true; if (!TryTurn(d) && !again) Clock(d); return;
                }
            case "rethink":
                {
                    if (c.Duel is not { E: not null } d || m.N != d.Turn) return; int s = Side(d, c); var seat = d.S[s]; if (seat.Act is null) return; if (!InTime(d, seat)) { c.Send(new Msg { T = "note", S = "Too late to change your mind." }); return; }
                    seat.Act = null; seat.Own = false; c.Send(new Msg { T = "go", Ok = d.E.NeedsSwap(s), N = d.Turn }); Clock(d); return;
                }
            case "forfeit": if (c.Duel is { } fd) EndDuel(fd, 1 - Side(fd, c), $"{c.P.Name} gave up the duel."); return;
            case "offer":
                {
                    if (c.Trade is not { } t || t.Id != Guid.Empty) return; int s = Side(t, c); var k = m.K; if (k is not null && !KithFactory.Sanitize(k)) k = null; t.Offer[s] = k; t.Rev[s]++; t.Ready[0] = t.Ready[1] = false; ShowTrade(t); return;
                }
            case "ready":
                {
                    if (c.Trade is not { } t || t.Id != Guid.Empty) return; int s = Side(t, c); if (m.Ok && (t.Offer[0] is null || t.Offer[1] is null || m.N != t.Rev[1 - s] || m.V != t.Rev[s])) { ShowTrade(t); return; } t.Ready[s] = m.Ok; ShowTrade(t); if (t.Ready[0] && t.Ready[1]) Prepare(t); return;
                }
            case "untrade": if (c.Trade is { } ut) EndTrade(ut, $"{c.P.Name} ended the trade."); return;
            case "held": if (c.Trade is { } ht && ht.Id != Guid.Empty && ht.Id == m.Tid) { if (!m.Ok) EndTrade(ht, "One of you couldn't write the trade down, so nothing changed hands."); else { ht.Held[Side(ht, c)] = true; if (ht.Held[0] && ht.Held[1]) Settle(ht); } } return;
            case "settle?": Remind(c, m); return;
            case "tell": if (m.N is 1 or 2 && clients.TryGetValue(m.Id, out var asker) && asker.In) asker.Send(new Msg { T = "settled", Tid = m.Tid, Ok = m.N == 1 }); return;
        }
    }

    // --- Trades ---
    // 1. Both are ready: each is told exactly what changes hands (prep), writes that in their save, and says so (held). The kith hasn't moved yet.
    // 2. Once both have, the world writes the trade in its ledger. From here on it has happened. Before here, any trouble at all calls it off.
    // 3. Both are told (settled) and swap. Whoever missed it finds the note in their save, and asks when they are next here (settle?).
    void Prepare(Trade t)
    {
        t.Id = Guid.NewGuid(); t.Until = Now + (long)(SettleSeconds * 1000); settling.Add(t);
        for (int k = 0; k < 2; k++) { var got = KithFactory.Clone(t.Offer[1 - k]!); got.Id = Guid.NewGuid(); t.C[k].Send(new Msg { T = "prep", Tid = t.Id, Wid = ledger!.World, Gid = t.Offer[k]!.Id, K = got, Who = new NetPlayer { Name = t.C[1 - k].P.Name, HomeWorld = t.C[1 - k].P.HomeWorld } }); }
    }
    void Settle(Trade t)
    {
        if (!ledger!.Commit(t.Id)) { EndTrade(t, "The world couldn't write the trade down, so nothing changed hands."); return; }
        settling.Remove(t); foreach (var c in t.C) { c.Trade = null; c.Send(new Msg { T = "settled", Tid = t.Id, Ok = true }); } Say($"{t.C[0].P.Name} and {t.C[1].P.Name} traded.");
    }
    /// <summary>Someone never heard how a trade ended.</summary>
    void Remind(Client c, Msg m)
    {
        if (m.Tid == Guid.Empty) return; if (settling.FirstOrDefault(t => t.Id == m.Tid) is { } live) EndTrade(live, "The trade was interrupted, so nothing changed hands.");
        if (ledger!.Has(m.Tid)) c.Send(new Msg { T = "settled", Tid = m.Tid, Ok = true }); else if (m.Wid == ledger.World) c.Send(new Msg { T = "settled", Tid = m.Tid });
        // Agreed in another world. The other Keeper may know, if they happen to be here.
        else if (m.Who is { } w && clients.Values.FirstOrDefault(o => o != c && o.In && o.P.Name == w.Name && o.P.HomeWorld == w.HomeWorld) is { } other) other.Send(new Msg { T = "tell?", Tid = m.Tid, Id = c.Id });
    }
    void ShowTrade(Trade t) { for (int k = 0; k < 2; k++) t.C[k].Send(new Msg { T = "offers", K = t.Offer[k], K2 = t.Offer[1 - k], R1 = t.Ready[k], R2 = t.Ready[1 - k], N = t.Rev[1 - k], V = t.Rev[k] }); }
    void EndTrade(Trade t, string why) { settling.Remove(t); foreach (var c in t.C) if (c.Trade == t) { c.Trade = null; c.Send(t.Id != Guid.Empty ? new Msg { T = "settled", Tid = t.Id, S = why } : new Msg { T = "untrade", S = why }); } }
    void CloseInvite(Invite i, string why) { invites.Remove(i.Id); foreach (var c in new[] { i.From, i.To }) c.Send(new Msg { T = "uninvite", Id = i.Id, S = c == i.From ? why : "" }); }

    // --- Duels ---
    static FighterView? Hide(FighterView? v) => v is null ? null : new FighterView { Slot = v.Slot, Species = v.Species, Name = v.Name, Level = v.Level, Prismatic = v.Prismatic, Hp = v.Hp, MaxHp = v.MaxHp, Stamina = v.Stamina, MaxStamina = v.MaxStamina, Spent = v.Spent, Steps = v.Steps, Conditions = v.Conditions, TeamIndex = v.TeamIndex, TeamAlive = v.TeamAlive, TeamSize = v.TeamSize };
    static BattleEvent Seen(BattleEvent e, int side, string text) => new() { Kind = e.Kind, Side = side == 0 ? e.Side : 1 - e.Side, Slot = e.Slot, TargetSide = e.TargetSide < 0 ? -1 : side == 0 ? e.TargetSide : 1 - e.TargetSide, TargetSlot = e.TargetSlot, Status = e.Status, Stat = e.Stat, Text = text, MoveKey = e.MoveKey, Value = e.Value, Multiplier = e.Multiplier, Critical = e.Critical, View = e.Side == side ? e.View : Hide(e.View), Result = side == 1 && (e.Result is 0 or 1) && e.Kind == EventKind.End ? 1 - e.Result : e.Result };
    /// <summary>The same story as each side sees it. The engine words it for the first player, so whoever steps in is announced anew for the second.</summary>
    static List<BattleEvent>[] Told(Duel d, List<BattleEvent> ev)
    {
        var l = new[] { new List<BattleEvent>(ev.Count), new List<BattleEvent>(ev.Count) }; foreach (var e in ev)
        {
            string text = e.Text; if (e.Kind == EventKind.Switch && text != "" && e.View is { } v)
            {
                bool own = e.Side == 1; if (d.Turn == 0) { var all = ev.Where(x => x.Kind == EventKind.Switch && x.Side == e.Side && x.View is not null).Select(x => x.View!.Name).ToList(); string who = string.Join(" and ", all); text = own ? $"Go on, {who}!" : $"{who} {(all.Count > 1 ? "step" : "steps")} forward!"; }
                else if (d.Out[e.Side, e.Slot] is { Hp: > 0 } was) text = own ? $"Come back, {was.Name}. Your turn, {v.Name}!" : $"{was.Name} steps back, and {v.Name} steps in."; else text = own ? $"Your turn, {v.Name}!" : $"{v.Name} steps in.";
            }
            l[0].Add(Seen(e, 0, e.Text)); l[1].Add(Seen(e, 1, text)); if (e.View is not null) d.Out[e.Side, e.Slot] = e.View;
        }
        return l;
    }
    /// <summary>Checks what one side wants to do, both spots together. Spots that have nothing to choose come out empty, whatever was sent for them.</summary>
    static bool Legal(BattleEngine e, int s, BattleAction?[] sent, out BattleAction?[] acts, out string why)
    {
        acts = new BattleAction?[BattleRules.Spots]; why = ""; bool filling = e.NeedsSwap(0) || e.NeedsSwap(1); for (int i = 0; i < acts.Length; i++)
        {
            if (!(filling ? e.NeedsSwap(s, i) : e.Standing(s, i))) continue; var a = i < sent.Length ? sent[i] : null; if (!e.IsLegal(s, i, a, out why)) return false; acts[i] = a;
        }
        if (acts[0] is { Type: ActionType.Swap } x && acts[1] is { Type: ActionType.Swap } y && x.Index == y.Index) { why = "They can't both be the same kith."; return false; } return true;
    }
    static bool InTime(Duel d, Seat s) => d.Away || s.Until > Now;
    void CallOff(Duel d, Exception e) { Say($"A duel was called off: {e.GetType().Name}"); EndDuel(d, 2, "The duel was called off."); }
    /// <summary>Sends part of the story, and keeps it in case their connection drops before it arrives.</summary>
    static void Tell(Duel d, int k, Msg m) { var b = Wire.Pack(m); var s = d.S[k]; s.Sent.Add((m.N, b)); if (s.Sent.Count > 24) s.Sent.RemoveAt(0); s.C?.Send(b); }
    static bool Wanted(Duel d, int s) => d.E is not null && (!(d.E.NeedsSwap(0) || d.E.NeedsSwap(1)) || d.E.NeedsSwap(s));
    /// <summary>Everyone gets the full time for a turn, and half after letting one slip by, so nobody can be kept waiting on purpose for long.</summary>
    void Await(Duel d)
    {
        foreach (var s in d.S) { s.Act = null; s.Own = false; s.Left = TurnSeconds * 1000L / (s.MissedInARow > 0 ? 2 : 1); s.Until = Now + s.Left; } for (int k = 0; k < 2; k++) if (Wanted(d, k)) d.S[k].C?.Send(new Msg { T = "go", Ok = d.E!.NeedsSwap(k), N = d.Turn }); Clock(d);
    }
    /// <summary>Tells both sides how long is left, whose turn it is, whether the other has chosen (never what), and whether someone is being waited for.</summary>
    void Clock(Duel d)
    {
        for (int k = 0; k < 2; k++) if (d.S[k].C is { } c) { var foe = d.S[1 - k]; bool away = foe.C is null, mine = Wanted(d, k) && d.S[k].Act is null; long ms = (away ? foe.AwayUntil : d.E is null ? d.Until : mine ? d.S[k].Until : foe.Until) - Now; c.Send(new Msg { T = "clock", V = (int)Math.Max(0, ms), Ok = mine, R1 = away, R2 = foe.Act is not null, S = away ? $"{foe.P.Name} lost their connection. Waiting for them to come back." : null }); }
    }
    bool TryTurn(Duel d)
    {
        for (int k = 0; k < 2; k++) if (d.S[k].Act is null && Wanted(d, k)) return false;
        foreach (var s in d.S) if (s.Own) s.MissedInARow = 0; List<BattleEvent>[] ev; try { ev = Told(d, d.E!.Resolve(d.S[0].Act, d.S[1].Act)); } catch (Exception e) when (e is not OutOfMemoryException) { CallOff(d, e); return true; }
        d.Turn++; for (int k = 0; k < 2; k++) Tell(d, k, new Msg { T = "turn", Ev = ev[k], N = d.Turn }); if (d.E.Over) EndDuel(d, d.E.Result, ""); else Await(d); return true;
    }
    void WaitFor(Duel d, Seat s) { if (!d.S.Any(x => x != s && x.C is null)) foreach (var x in d.S) x.Left = Math.Max(0, x.Until - Now); s.AwaySince = Now; s.AwayUntil = Now + Math.Min((long)(GraceSeconds * 1000), s.Patience); Clock(d); }
    void Resume(Duel d, Seat s, Client c, int seen)
    {
        s.C = c; c.Duel = d; s.P = c.P; s.Patience -= Now - s.AwaySince; int k = Array.IndexOf(d.S, s); if (!d.Away) { d.Until = Now + 20000; foreach (var x in d.S) x.Until = Now + Math.Max(x.Left, Math.Min(15000, TurnSeconds * 1000L)); }
        if (d.E is null) { if (s.Team is null) c.Send(new Msg { T = "team?" }); } else { foreach (var (n, line) in s.Sent) if (n > seen) c.Send(line); if (s.Act is null && Wanted(d, k)) c.Send(new Msg { T = "go", Ok = d.E.NeedsSwap(k), N = d.Turn }); } Clock(d);
    }
    void EndDuel(Duel d, int winner, string why)
    {
        if (!duels.Remove(d)) return; for (int k = 0; k < 2; k++) { int r = winner is 0 or 1 ? winner == k ? 0 : 1 : 2; var s = d.S[k]; if (s.Tok != Guid.Empty && ended.Count < 5000) ended[s.Tok] = (r, why, Now + 600000); if (s.C is { } c) { c.Duel = null; c.Send(new Msg { T = "over", N = r, S = why }); } }
        if (d.E is not null) Say($"{d.S[0].P.Name} and {d.S[1].P.Name} finish their duel: {(winner is 0 or 1 ? d.S[winner].P.Name + " wins" : "nobody wins")}.");
    }
    void TickDuel(Duel d, long now)
    {
        if (d.Away) { foreach (var s in d.S) if (s.C is null && s.AwayUntil < now) { int k = Array.IndexOf(d.S, s); EndDuel(d, d.S[1 - k].C is null ? 2 : 1 - k, d.S[1 - k].C is null ? "Both connections dropped." : $"{s.P.Name} didn't come back in time."); return; } return; }
        if (d.E is null) { if (d.Until >= now) return; EndDuel(d, d.S[0].Team is null == d.S[1].Team is null ? 2 : d.S[0].Team is null ? 1 : 0, "The duel never got started."); return; }
        // Out of time: the kith rest. Three in a row, or six in all, and the duel is over.
        int quit = -1; bool late = false; for (int k = 0; k < 2; k++) if (d.S[k].Act is null && d.S[k].Until < now && Wanted(d, k)) { late = true; var s = d.S[k]; s.Missed++; if (++s.MissedInARow >= 3 || s.Missed >= 6) quit = quit == -1 ? k : 2; s.Act = d.E.NeedsSwap(k) ? d.E.ChooseAi(k) : [new BattleAction { Type = ActionType.Rest }, new BattleAction { Type = ActionType.Rest }]; }
        if (quit >= 0) EndDuel(d, quit == 2 ? 2 : 1 - quit, quit == 2 ? "You both ran out of time." : $"{d.S[quit].P.Name} ran out of time."); else if (late && !TryTurn(d)) Clock(d);
    }

    void Tick()
    {
        lock (gate)
        {
            if (!Running) return; long now = Now; foreach (var i in invites.Values.Where(i => i.Until < now).ToList()) CloseInvite(i, "No answer.");
            // Nothing that goes wrong in one duel may reach the others, or the game this may be running in
            foreach (var d in duels.ToList()) try { TickDuel(d, now); } catch (Exception e) when (e is not OutOfMemoryException) { CallOff(d, e); }
            foreach (var t in settling.Where(t => t.Until < now).ToList()) EndTrade(t, "That took too long, so nothing changed hands.");
            foreach (var c in clients.Values.Where(c => c.CloseAt < now || now - c.Last > (c.In ? IdleSeconds * 1000.0 : HelloSeconds * 1000)).ToList()) { Drop(c, false); c.Kill(); }
            foreach (var c in clients.Values.Where(c => c.Duel is not null && now - c.Last > 15000).ToList()) { Drop(c, false); c.Kill(); }
            if (countChanged) { countChanged = false; var b = Wire.Pack(new Msg { T = "count", N = clients.Values.Count(x => x.In) }); foreach (var o in clients.Values) if (o.In) o.Send(b); }
            foreach (var k in ended.Where(e => e.Value.Until < now).Select(e => e.Key).ToList()) ended.Remove(k); foreach (var k in guesses.Where(e => e.Value.Until < now).Select(e => e.Key).ToList()) guesses.Remove(k);
        }
    }
}
