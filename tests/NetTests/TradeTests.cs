using Kithlight.Core; using Kithlight.Core.Net; using static Bench;
/// <summary>Breaks a trade in every place it can be broken, and checks that both kith still exist exactly once afterwards.</summary>
static class TradeTests
{
    sealed class Killed : Exception;
    /// <summary>A player with a save on disk, whose game can be killed and started again.</summary>
    sealed class Player : IDisposable
    {
        public readonly string Name, Path, Gives; public SaveData Save = null!; public WorldClient Net = null!; public Relay Way; public int Writes, DieAt = -1; public bool DieAfter, FullDisk, Dead; public Guid Offer; public int Saved, Closed;
        public Player(string name, string gives, int species, string dir, Relay way)
        {
            Name = name; Gives = gives; Way = way; Path = System.IO.Path.Combine(dir, name.Replace(' ', '_') + ".json"); var d = new SaveData { Started = true, Keeper = name }; for (int i = 0; i < 3; i++) { var k = KithFactory.Create(i == 1 ? species : 1 + i, 10 + i, i); k.Nickname = i == 1 ? gives : $"{name[..2]}{i}"; if (i == 1) { k.Training = [10, 20, 30, 40, 50, 60, 70 + species]; k.Lantern = "paper"; } if (i < 2) d.Team.Add(k); else d.Den.Add(k); } SaveStore.Save(Path, d); Boot();
        }
        public void Boot()
        {
            Dead = false; DieAt = -1; Save = SaveStore.Load(Path); Offer = Save.Team.Concat(Save.Den).FirstOrDefault(k => k.Nickname == Gives)?.Id ?? Guid.Empty; Net = new WorldClient { AutoReconnect = true, RetrySeconds = .02, AskSeconds = .3, ConnectSeconds = 3 };
            Net.UseSave(Save, () => { if (FullDisk) return false; int n = Writes++; if (n == DieAt && !DieAfter) throw new Killed(); SaveStore.Save(Path, Save); if (n == DieAt) throw new Killed(); return true; }); Net.TradeSaved += (_, _) => Saved++; Net.TradeClosed += _ => Closed++; Go();
        }
        public void Go() => Net.Connect("127.0.0.1", Way.Port, "x", Name, "Lich");
        /// <summary>Everything in memory is gone, and nobody gets to say goodbye.</summary>
        public void Kill() { Way.CutAll(); Dead = true; Net.Dispose(); }
        public void Poll() { if (Dead) return; try { Net.Poll(); if (Net.State == NetState.Online) Net.SetPresence(148, "Lich", 0, Save.Team[0], false); } catch (Killed) { Kill(); } }
        public Kith Mine => Save.Team.Concat(Save.Den).First(k => k.Id == Offer); public static List<string> Names(SaveData d) => d.Team.Concat(d.Den).Select(k => k.Nickname).Order().ToList(); public void Dispose() { Net.Dispose(); Way.Dispose(); }
    }
    sealed class Stage : IDisposable
    {
        public readonly string Dir = Folder(); public WorldServer World; readonly bool ledger; public readonly Player A, B; public bool Open; int worlds; public readonly List<string> Said = new();
        WorldServer Make() { var s = new WorldServer(0, "x", 10) { PerIp = 100, MessagesPerSecond = 2000, SettleSeconds = 3, LedgerPath = ledger ? Path.Combine(Dir, "trades.log") : null }; s.Log += m => { lock (Said) Said.Add(m); }; s.Start(); worlds++; return s; }
        public Stage(bool ledger) { this.ledger = ledger; World = Make(); A = new Player("Ana Reed", "Xa", 10, Dir, new Relay(World.Port)); B = new Player("Bo Marsh", "Yb", 12, Dir, new Relay(World.Port)); Meet(); }
        public bool Until(Func<bool> f, int ms = 8000) { var t = Environment.TickCount64 + ms; while (Environment.TickCount64 < t) { A.Poll(); B.Poll(); if (f()) return true; Thread.Sleep(1); } return false; }
        void Meet() { if (!Until(() => A.Net.Nearby.Count == 1 && B.Net.Nearby.Count == 1)) throw new Exception("the two never met"); }
        /// <summary>Opens a trade and lets both agree. Stops early if something breaks.</summary>
        public void Deal(Action? opened = null)
        {
            Open = false; bool seenA = false, seenB = false; A.Net.TradeOpened += _ => Open = true; B.Net.InviteReceived += (id, _, _) => B.Net.Answer(id, true); A.Net.TradeUpdated += (m, t, r, _) => { if (m is not null && t is not null && !r) seenA = true; }; B.Net.TradeUpdated += (m, t, r, _) => { if (m is not null && t is not null && !r) seenB = true; };
            A.Net.Invite(A.Net.Nearby.Keys.First(), InviteKind.Trade); if (!Until(() => Open)) throw new Exception("no trade"); opened?.Invoke(); A.Net.OfferTrade(A.Mine); B.Net.OfferTrade(B.Mine); bool ca = false, cb = false; int ends = A.Saved + B.Saved + A.Closed + B.Closed;
            Until(() => { if (seenA && !ca) { ca = true; A.Net.ConfirmTrade(true); } if (seenB && !cb) { cb = true; B.Net.ConfirmTrade(true); } return A.Dead || B.Dead || Broken || A.Saved + B.Saved + A.Closed + B.Closed >= ends + 2; }, 6000);
        }
        public volatile bool Broken;
        public void Crash() { A.Way.Blocked = B.Way.Blocked = true; A.Way.CutAll(); B.Way.CutAll(); World.Dispose(); }
        public void Reopen() { World = Make(); A.Way.Target = B.Way.Target = World.Port; A.Way.Blocked = B.Way.Blocked = false; }
        public string Whole(SaveData a, SaveData b, out bool swapped)
        {
            var na = Player.Names(a); var nb = Player.Names(b); swapped = na.Contains("Yb"); var both = na.Concat(nb).ToList(); if (na.Count != 3 || nb.Count != 3) return $"{na.Count} and {nb.Count} kith"; if (both.Count(n => n == "Xa") != 1 || both.Count(n => n == "Yb") != 1) return string.Join(",", na) + " / " + string.Join(",", nb); if (!na.Contains("An0") || !na.Contains("An2") || !nb.Contains("Bo0") || !nb.Contains("Bo2")) return "somebody else moved"; return a.Team.Count == 2 && b.Team.Count == 2 ? "" : "places changed";
        }
        /// <summary>Lets everything come back, then looks at both saves, in memory and on disk. Returns what is wrong, or nothing.</summary>
        public string Outcome(out bool swapped, bool mayWait = false)
        {
            swapped = false; if (A.Dead) A.Boot(); if (B.Dead) B.Boot(); bool ok = Until(() => A.Net.State == NetState.Online && B.Net.State == NetState.Online && (A.Save.Trades.Open.Count + B.Save.Trades.Open.Count == 0), mayWait ? 1500 : 8000); if (!ok && !mayWait) return $"unsettled: {A.Net.State}/{B.Net.State}, waiting {A.Save.Trades.Open.Count}/{B.Save.Trades.Open.Count}, {A.Net.LastError}";
            string w = Whole(A.Save, B.Save, out swapped); if (w != "") return w; w = Whole(SaveStore.Load(A.Path), SaveStore.Load(B.Path), out bool disk); return w != "" ? "on disk: " + w : disk != swapped ? "disk and memory differ" : "";
        }
        public void Dispose() { A.Dispose(); B.Dispose(); World.Dispose(); try { Directory.Delete(Dir, true); } catch (IOException) { } }
    }

    public static void Run()
    {
        using (var s = new Stage(true)) { s.Deal(); string w = s.Outcome(out bool sw); Check("trade: swap written to both saves", w == "" && sw && s.A.Saved == 1 && s.B.Saved == 1 && s.A.Save.Befriended.Contains(12), w); bool Kept(Player p, string kin, int sp) => SaveStore.Load(p.Path).Team.Single(k => k.Nickname == kin) is { Lantern: "paper", Talents.Length: 7 } k && k.Training.SequenceEqual([10, 20, 30, 40, 50, 60, 70 + sp]); Check("trade: training and lantern come along", Kept(s.A, "Yb", 12) && Kept(s.B, "Xa", 10)); Check("trade: log says who, and nothing else", s.Said.Contains("Ana Reed and Bo Marsh traded.") && s.Said.All(l => !l.Contains("127.0.0.1") && !l.Contains("::1")), string.Join(" | ", s.Said)); }
        // Break the line at every message, on either side, just before and just after it; then the same with the game killed
        foreach (bool kill in new[] { false, true }) foreach (bool left in new[] { true, false })
        {
            int runs = 0, swaps = 0; var wrong = new List<string>(); var seen = new HashSet<string>(); for (int at = 0; at < 60; at++) { bool hit = false; foreach (var how in new[] { Fault.Before, Fault.After })
            {
                using var s = new Stage(true); var p = left ? s.A : s.B; int n = 0; string what = ""; p.Way.Broke = () => s.Broken = true;
                s.Deal(() => p.Way.Look = (up, line) => { if (line.Contains("\"T\":\"ping\"") || line.Contains("\"T\":\"count\"") || line.Contains("\"T\":\"see\"")) return Fault.None; if (Interlocked.Increment(ref n) - 1 != at) return Fault.None; what = $"{(up ? "sends" : "hears")} {line[6..Math.Min(line.Length, 13)]}"; p.Way.Look = null; return how; });
                if (what == "") continue; hit = true; if (kill && !p.Dead) p.Kill(); string w = s.Outcome(out bool sw); runs++; if (sw) swaps++; seen.Add(what); if (w != "") wrong.Add($"[{what} {how}: {w}]");
            } if (!hit) break; }
            Check($"trade: {(left ? "first" : "second")} player's {(kill ? "game killed" : "connection cut")} at every message", wrong.Count == 0 && runs >= 12 && swaps > 0 && swaps < runs && seen.Any(x => x.Contains("prep")) && seen.Any(x => x.Contains("held")) && seen.Any(x => x.Contains("settled")), $"{runs} breaks, {swaps} went through {string.Join(" ", wrong)}");
        }
        // Killed in the middle of writing the save, before or after it reached the disk
        { var wrong = new List<string>(); int runs = 0; foreach (bool left in new[] { true, false }) for (int at = 0; at < 2; at++) foreach (bool after in new[] { false, true }) { using var s = new Stage(true); var p = left ? s.A : s.B; p.Writes = 0; p.DieAt = at; p.DieAfter = after; s.Deal(); if (!s.Until(() => p.Dead, 3000)) { wrong.Add($"write {at} never came"); continue; } string w = s.Outcome(out _); runs++; if (w != "") wrong.Add($"[write {at} {(after ? "after" : "before")}: {w}]"); } Check("trade: game killed while saving", wrong.Count == 0, $"{runs} kills {string.Join(" ", wrong)}"); }
        // Both games killed at once
        { var wrong = new List<string>(); int runs = 0, swaps = 0; for (int at = 0; at < 60; at++) { using var s = new Stage(true); int n = 0; bool hit = false; void Watch(Player p) => p.Way.Look = (_, line) => { if (line.Contains("\"T\":\"count\"") || line.Contains("\"T\":\"see\"")) return Fault.None; if (Interlocked.Increment(ref n) - 1 != at) return Fault.None; hit = true; return Fault.Before; }; s.A.Way.Broke = s.B.Way.Broke = () => s.Broken = true; s.Deal(() => { Watch(s.A); Watch(s.B); }); s.A.Way.Look = s.B.Way.Look = null; if (!hit) break; if (!s.A.Dead) s.A.Kill(); if (!s.B.Dead) s.B.Kill(); string w = s.Outcome(out bool sw); runs++; if (sw) swaps++; if (w != "") wrong.Add($"[{at}: {w}]"); } Check("trade: both games killed at every message", wrong.Count == 0 && runs > 12 && swaps > 0, $"{runs} kills, {swaps} went through {string.Join(" ", wrong)}"); }
        // The world itself crashes. With its ledger every trade is settled; without one, a player who knows tells the other, and otherwise everyone keeps what they have
        foreach (bool ledger in new[] { true, false })
        {
            var wrong = new List<string>(); int runs = 0, swaps = 0, open = 0; for (int at = 0; at < 60; at++) { using var s = new Stage(ledger); int n = 0; bool hit = false; void Watch(Player p) => p.Way.Look = (_, line) => { if (line.Contains("\"T\":\"count\"") || line.Contains("\"T\":\"see\"")) return Fault.None; int m = Interlocked.Increment(ref n) - 1; if (m < at) return Fault.None; if (m == at) hit = true; s.A.Way.Blocked = s.B.Way.Blocked = true; return Fault.Before; }; s.A.Way.Broke = s.B.Way.Broke = () => s.Broken = true; s.Deal(() => { Watch(s.A); Watch(s.B); }); if (!hit) break; s.Crash(); s.A.Way.Look = s.B.Way.Look = null; s.Reopen(); string w = s.Outcome(out bool sw, !ledger); runs++; if (sw) swaps++; if (s.A.Save.Trades.Open.Count + s.B.Save.Trades.Open.Count > 0) open++; if (w != "") wrong.Add($"[{at}: {w}]"); }
            Check($"trade: world crashes at every message, {(ledger ? "with" : "without")} its ledger", wrong.Count == 0 && runs > 12 && (!ledger || open == 0), $"{runs} crashes, {swaps} went through, {open} left waiting {string.Join(" ", wrong)}");
        }
        // Nowhere to write: the trade is called off, and both sides hear about it
        using (var s = new Stage(true)) { s.B.FullDisk = true; s.Deal(); s.Until(() => s.A.Closed > 0 && s.B.Closed > 0); s.B.FullDisk = false; SaveStore.Save(s.B.Path, s.B.Save); string w = s.Outcome(out bool sw); Check("trade: called off when a save can't be written", w == "" && !sw && s.A.Closed == 1 && s.B.Closed == 1, w); }
        // While a trade is unsettled its kith can't be promised to anyone else, and late news waits for the end of a battle
        using (var s = new Stage(true))
        {
            bool busy = true; s.A.Way.Broke = () => s.Broken = true; s.Deal(() => s.A.Way.Look = (up, l) => { if (up || !l.Contains("\"T\":\"settled\"")) return Fault.None; s.A.Way.Look = null; s.A.Way.Blocked = true; return Fault.Before; }); s.A.Net.CanSettle = () => !busy; s.Until(() => s.A.Net.State != NetState.Online); string note = ""; s.A.Net.Notice += m => note = m; var x = s.A.Mine; bool held = s.A.Net.Holds(x); s.A.Net.OfferTrade(x); s.A.Way.Blocked = false; s.Until(() => s.A.Net.State == NetState.Online); s.Until(() => false, 400); bool waited = s.A.Save.Trades.Open.Count == 1 && s.A.Saved == 0; busy = false; string w = s.Outcome(out bool sw); Check("trade: an unsettled kith is held, and late news waits for the battle to end", held && note.Contains("earlier trade") && waited && w == "" && sw, $"{held} {note} {waited} {w}");
        }
        // The ledger survives a torn last line, and a damaged one is set aside
        {
            string d = Folder(), p = Path.Combine(d, "trades.log"); using (var s = new WorldServer(0, "", 2) { LedgerPath = p }) s.Start(); string head = File.ReadAllText(p); var id = Guid.NewGuid(); File.AppendAllText(p, $"{id} {DateTimeOffset.UtcNow.ToUnixTimeSeconds()}\n{Guid.NewGuid()} 17"); string Ask() { using var s = new WorldServer(0, "x", 2) { LedgerPath = p }; s.Start(); using var r = new Raw(s.Port); r.Hello("Ana Reed"); r.Say($"{{\"T\":\"settle?\",\"Tid\":\"{id}\"}}"); r.Say($"{{\"T\":\"settle?\",\"Tid\":\"{Guid.NewGuid()}\",\"Wid\":\"{head.Trim().Split(' ')[2]}\"}}"); var a = r.Next("settled"); var b = r.Next("settled"); return $"{a?.TryGetProperty("Ok", out _)} {b?.TryGetProperty("Ok", out _)}"; }
            string first = Ask(), second = Ask(); File.WriteAllText(p, "\0\0\0\0"); string third; using (var s = new WorldServer(0, "", 2) { LedgerPath = p }) { s.Start(); third = File.ReadAllText(p).Split('\n')[0]; } Check("ledger: remembers, forgives a torn line, keeps a damaged file", first == "True False" && second == first && third.StartsWith("kithlight-trades 1") && Directory.GetFiles(d, "*.unreadable-*").Length == 1, $"{first} / {second}"); Directory.Delete(d, true);
        }
    }
}
