namespace Kithlight.Core;

/// <summary>Turn-based battle. Both sides choose at once, then Resolve plays the turn out as a list of events.</summary>
public sealed class BattleEngine
{
    /// <summary>The dials that set the pace and weight of battles.</summary>
    public const float SameElement = 1.35f, CritPower = 1.5f, GuardTaken = .2f; public const int CritPercent = 6, MaxStage = 4;
    sealed class Fighter
    {
        public required Kith K; public int Max, Hp, DazeTurns, BlightStack, Offence, Ward, Swift, Trust, GuardRun, Streak, Mends; public bool Guarding, Fresh, Keen; public Status Status; public bool Alive => Hp > 0;
        public string Trait => GameData.GetSpecies(K.Species).Trait; public Species Sp => GameData.GetSpecies(K.Species);
    }
    readonly Fighter[][] teams = new Fighter[2][]; readonly int[] active = new int[2], lastSwap = [-9, -9]; int lastHit = -1; readonly bool wild; Rng rng; List<BattleEvent> ev = new(); static readonly List<string> Desperate = ["scuffle"];
    public bool Over { get; private set; } public int Result { get; private set; } = -1; public int Turn { get; private set; }
    /// <summary>Set for player duels: nobody may use items.</summary>
    public bool FlatItemsOff { get; init; }

    public BattleEngine(IList<Kith> a, IList<Kith> b, bool wild, int seed, bool flatLevel50 = false)
    {
        this.wild = wild; rng = new Rng(seed); teams[0] = Make(a, flatLevel50); teams[1] = Make(b, flatLevel50);
        for (int s = 0; s < 2; s++) active[s] = Math.Max(0, Array.FindIndex(teams[s], f => f.Alive)); if (teams.Any(t => t.Length == 0 || !t.Any(f => f.Alive))) { Over = true; Result = 2; }
    }
    static Fighter[] Make(IList<Kith> l, bool flat) => l.Take(BattleRules.MaxTeam).Select(k =>
    {
        if (flat) { k = KithFactory.Clone(k); k.Level = 50; KithFactory.Heal(k); } if (k.Moves.Count == 0) k.Moves = KithFactory.DefaultMoves(k.Species, k.Level); int m = KithFactory.MaxHp(k); return new Fighter { K = k, Max = m, Hp = Math.Clamp(k.Hp, 0, m), Status = k.Status == Status.Dazed ? Status.None : k.Status, Fresh = true };
    }).ToArray();

    Fighter A(int s) => teams[s][active[s]];
    public Kith Active(int side) => A(side).K; public int ActiveIndex(int side) => active[side]; public int TeamSize(int side) => teams[side].Length; public Kith Member(int side, int i) => teams[side][i].K; public (int Hp, int Max) MemberHp(int side, int i) => (teams[side][i].Hp, teams[side][i].Max);
    public bool NeedsSwap(int side) => !Over && !A(side).Alive;
    string Name(int s) => s == 1 && wild && !A(s).K.Elder ? "The wild " + KithFactory.DisplayName(A(s).K) : KithFactory.DisplayName(A(s).K);
    /// <summary>What it can use now: its moves, or a last scuffle when every one is spent.</summary>
    static List<string> Usable(Fighter f) => f.K.Moves.Any(m => KithFactory.UsesLeft(f.K, m) > 0) ? f.K.Moves : Desperate;
    public bool IsDesperate(int side) => Usable(A(side)) == Desperate;
    public FighterView View(int s)
    {
        var f = A(s); return new FighterView { Species = f.K.Species, Name = KithFactory.DisplayName(f.K), Level = f.K.Level, Prismatic = f.K.Prismatic, Elder = f.K.Elder, Hp = f.Hp, MaxHp = f.Max, Uses = f.K.Moves.Select(m => KithFactory.UsesLeft(f.K, m)).ToList(), Status = f.Status, Offence = f.Offence, Ward = f.Ward, Swift = f.Swift, Trust = f.Trust, TeamIndex = active[s], TeamAlive = teams[s].Count(x => x.Alive), TeamSize = teams[s].Length };
    }
    void Emit(EventKind k, int s, string text = "", int value = 0, string move = "", float mult = 1f, int result = 0, bool crit = false) => ev.Add(new BattleEvent { Kind = k, Side = s, Text = text, Value = value, MoveKey = move, Multiplier = mult, Result = result, Critical = crit, View = View(s) });
    void Trait(int s, string text) => Emit(EventKind.Trait, s, text, move: A(s).Trait);

    public List<BattleEvent> Start()
    {
        ev = new(); if (Over) { Emit(EventKind.End, 0, "Nobody here is able to battle.", result: 2); return ev; }
        Emit(EventKind.Switch, 1, wild ? A(1).K.Elder ? $"{Name(1)} rises." : $"A wild {KithFactory.DisplayName(A(1).K)} looks up!" : $"{KithFactory.DisplayName(A(1).K)} steps forward!"); Emit(EventKind.Switch, 0, $"Go on, {KithFactory.DisplayName(A(0).K)}!"); int f = Speed(0) >= Speed(1) ? 0 : 1; Arrive(f); Arrive(1 - f); return ev;
    }
    void Arrive(int s) { if (A(s).Trait == "chillair" && A(1 - s).Alive && A(1 - s).Swift > -MaxStage) { A(1 - s).Swift--; Trait(s, $"{Name(s)}'s Chill Air slows {Name(1 - s)}."); } }

    public bool IsLegal(int s, BattleAction? a, out string reason)
    {
        reason = ""; if (Over) { reason = "The battle is over."; return false; } if (a is null || s is < 0 or > 1) { reason = "Choose something to do."; return false; } var f = A(s); if (!f.Alive && a.Type != ActionType.Swap) { reason = "Choose who steps in next."; return false; }
        switch (a.Type)
        {
            case ActionType.Move: { var u = Usable(f); if (a.Index < 0 || a.Index >= (u == Desperate ? 4 : u.Count)) { reason = "No move there."; return false; } if (u != Desperate && KithFactory.UsesLeft(f.K, u[a.Index]) <= 0) { reason = "That move is spent. Rest to restore it."; return false; } return true; }
            case ActionType.Swap: if (a.Index < 0 || a.Index >= teams[s].Length) { reason = "Nobody there."; return false; } if (a.Index == active[s]) { reason = "Already out here."; return false; } if (!teams[s][a.Index].Alive) { reason = "Too tired to battle."; return false; } return true;
            case ActionType.Kindle: if (!wild || s != 0) { reason = "That kith already has a Keeper."; return false; } if (A(1).K.Elder) { reason = "An Elder belongs to its land."; return false; } return true;
            case ActionType.Item:
                if (FlatItemsOff) { reason = "No items in a duel."; return false; } if (a.Item == "salve") { if (f.Hp >= f.Max) { reason = "Vigor is already full."; return false; } return true; }
                if (a.Item == "tonic") { if (f.Status == Status.None && f.K.Spent.Values.All(v => v <= 0)) { reason = "It doesn't need that."; return false; } return true; } if (a.Item == "starbell") { if (teams[s].All(x => x.Alive)) { reason = "Nobody needs waking."; return false; } return true; } reason = "No such item."; return false;
            case ActionType.Flee: if (!wild) { reason = "You can't walk away from this one."; return false; } return true;
            case ActionType.Guard: return true;
        }
        reason = "Can't do that."; return false;
    }

    public List<BattleEvent> Resolve(BattleAction? a, BattleAction? b)
    {
        ev = new(); if (Over) return ev; var act = new[] { a, b };
        if (NeedsSwap(0) || NeedsSwap(1))
        {
            var came = new List<int>(); for (int s = 0; s < 2; s++) if (NeedsSwap(s)) { SwapTo(s, act[s] is { Type: ActionType.Swap } x && IsLegal(s, x, out _) ? x.Index : Array.FindIndex(teams[s], f => f.Alive)); came.Add(s); } foreach (int s in came) Arrive(s); return Finish();
        }
        Turn++; lastHit = -1; for (int s = 0; s < 2; s++) { if (!IsLegal(s, act[s], out _)) act[s] = new BattleAction { Type = ActionType.Guard }; A(s).Guarding = false; }
        int Prio(BattleAction x, int s) => x.Type switch { ActionType.Flee => 9, ActionType.Swap => 8, ActionType.Item => 7, ActionType.Kindle => 6, ActionType.Guard => 5, _ => Chosen(s, x.Index).Priority * 2 + (A(s).Trait == "slipstream" && A(s).Fresh && Turn > 0 ? 1 : 0) };
        int p0 = Prio(act[0]!, 0), p1 = Prio(act[1]!, 1), v0 = Speed(0), v1 = Speed(1), first = p0 != p1 ? (p0 > p1 ? 0 : 1) : v0 != v1 ? (v0 > v1 ? 0 : 1) : rng.Int(2);
        bool[] stay = [act[0]!.Type != ActionType.Swap, act[1]!.Type != ActionType.Swap];
        foreach (int s in new[] { first, 1 - first }) { if (Over) break; if (A(s).Alive && (s == first || A(1 - s).Alive || act[s]!.Type != ActionType.Move)) Act(s, act[s]!); }
        if (!Over) foreach (int s in new[] { first, 1 - first }) EndTurn(s); for (int s = 0; s < 2; s++) if (stay[s]) A(s).Fresh = false; return Finish();
    }
    Move Chosen(int s, int i) { var u = Usable(A(s)); return GameData.GetMove(u[Math.Min(i, u.Count - 1)]); }
    int Speed(int s) => (int)(KithFactory.GetStat(A(s).K, Stat.Swift) * Stage(A(s).Swift) * (A(s).Status == Status.Slowed ? .5f : 1f)); static float Stage(int n) => n >= 0 ? 1f + .35f * n : 1f / (1f - .35f * n);

    void SwapTo(int s, int to)
    {
        if (to < 0) return; var old = A(s); old.Offence = old.Ward = old.Swift = old.BlightStack = old.GuardRun = old.Streak = 0; old.Guarding = old.Keen = false; if (old.Status == Status.Dazed) old.Status = Status.None; active[s] = to; A(s).Fresh = true; lastSwap[s] = Turn; Emit(EventKind.Switch, s, s == 0 ? $"Your turn, {KithFactory.DisplayName(A(s).K)}!" : $"{KithFactory.DisplayName(A(s).K)} steps in.");
    }

    void Act(int s, BattleAction a)
    {
        var f = A(s); int o = 1 - s; if (a.Type != ActionType.Guard) f.GuardRun = 0; if (a.Type != ActionType.Move) f.Streak = 0;
        switch (a.Type)
        {
            case ActionType.Guard: if (f.GuardRun > 0 && !rng.Percent(100 >> (2 * f.GuardRun))) { f.GuardRun = 0; Emit(EventKind.Miss, s, $"{Name(s)} can't keep its guard up!"); return; } f.GuardRun++; f.Guarding = true; Emit(EventKind.Guard, s, $"{Name(s)} braces itself."); return;
            case ActionType.Swap: SwapTo(s, a.Index); Arrive(s); return;
            case ActionType.Item:
                if (a.Item == "salve") Heal(s, f.Max / 2, $"The salve soothes {Name(s)}."); else if (a.Item == "tonic") { f.Status = Status.None; f.BlightStack = 0; foreach (var m in f.K.Spent.Keys.ToList()) f.K.Spent[m] = Math.Max(0, f.K.Spent[m] - 5); Emit(EventKind.Status, s, $"{Name(s)} feels bright and clear."); }
                else { var t = teams[s].First(x => !x.Alive); t.Hp = Math.Max(1, t.Max / 2); t.Status = Status.None; Emit(EventKind.Text, s, $"The starbell rings, and {KithFactory.DisplayName(t.K)} wakes up."); } return;
            case ActionType.Kindle:
                { var w = A(1); int gain = Math.Max(3, (int)(KindlePreview() * (.8f + rng.Float() * .45f))); w.Trust = Math.Min(100, w.Trust + gain); Emit(EventKind.Trust, 1, gain >= 30 ? $"{Name(1)} steps into the lantern light!" : gain >= 15 ? $"{Name(1)} leans closer to the light." : $"{Name(1)} eyes the lantern, unsure.", gain); if (w.Trust >= 100) { Over = true; Result = 3; Emit(EventKind.Bonded, 1, $"{KithFactory.DisplayName(w.K)} wants to travel with you!"); Emit(EventKind.End, 1, "", result: 3); } return; }
            case ActionType.Flee: if (s == 1 || Speed(0) >= Speed(1) || rng.Percent(75)) { Over = true; Result = 2; Emit(EventKind.End, s, s == 0 ? "You slip away." : $"{Name(1)} wanders off.", result: 2); } else Emit(EventKind.Text, 0, "You can't get clear yet!"); return;
        }
        if (f.Status == Status.Dazed) { if (f.DazeTurns-- <= 0) { f.Status = Status.None; Emit(EventKind.Status, s, $"{Name(s)} shakes off the daze."); } else if (rng.Percent(28)) { f.Streak = 0; Emit(EventKind.Miss, s, $"{Name(s)} is too dazed to move."); return; } }
        var mv = Chosen(s, a.Index); if (mv.Key != "scuffle") f.K.Spent[mv.Key] = f.K.Spent.GetValueOrDefault(mv.Key) + 1; Emit(EventKind.Use, s, mv.Key == "scuffle" ? $"{Name(s)} has nothing left but a scuffle!" : $"{Name(s)} uses {mv.Name}!", move: mv.Key); if (mv.Kind == MoveKind.Support) { f.Streak = 0; Effect(s, mv, 0); return; } Strike(s, mv);
    }

    void Strike(int s, Move m)
    {
        var f = A(s); int o = 1 - s; var d = A(o); if (!rng.Percent(m.Accuracy) || d.Trait is "shimmer" or "springy" && rng.Percent(10)) { f.Streak = 0; Emit(EventKind.Miss, o, $"{Name(o)} avoids it!"); return; }
        if (d.Trait == "emberheart" && m.Element == Element.Fire) { Trait(o, $"{Name(o)}'s Ember Heart drinks in the flames."); Shift(o, 'o', 1); return; }
        float mult = GameData.Multiplier(m.Element, d.Sp); if (f.Trait == "threshold") mult = MathF.Max(1, mult); int hits = m.Effect == MoveEffect.HitsTwice ? 2 : 1, total = 0;
        for (int h = 0; h < hits && d.Alive; h++)
        {
            bool crit = d.Trait != "plated" && (f.Keen || rng.Percent(m.Effect == MoveEffect.SureCritical ? m.EffectChance : CritPercent)); f.Keen = false; int n = Math.Max(1, (int)(Hit(f, d, m, mult, crit) * (.88f + rng.Float() * .12f))); if (d.Guarding) n = Math.Max(1, (int)(n * GuardTaken)); bool eased = d.Trait == "foresight" && d.Fresh && h == 0 && lastSwap[o] < Turn; if (eased) { n = Math.Max(1, n / 2); d.Fresh = false; }
            bool held = d.Trait == "immovable" && d.Hp == d.Max && n >= d.Hp && d.Max > 1; if (held) n = d.Hp - 1; total += Math.Min(n, d.Hp); d.Hp = Math.Max(0, d.Hp - n); Emit(EventKind.Damage, o, string.Join(" ", new[] { d.Guarding ? "The guard holds." : crit ? "A brilliant hit!" : "", mult > 1.1f ? "It strikes a weak spot!" : mult < .9f ? "It barely gets through." : "" }.Where(t => t != "")), n, m.Key, mult, crit: crit); if (held) Trait(o, $"{Name(o)} is Immovable. It holds on!"); if (eased) Trait(o, $"{Name(o)} saw that coming.");
        }
        f.Streak++; if (m.Effect == MoveEffect.Recoil) { int r = Math.Max(1, (int)(total * m.EffectValue)); f.Hp = Math.Max(0, f.Hp - r); Emit(EventKind.Damage, s, $"{Name(s)} is hurt by the effort.", r); }
        if (d.Alive) { if (m.Effect is not (MoveEffect.None or MoveEffect.Recoil or MoveEffect.HitsTwice or MoveEffect.SureCritical or MoveEffect.Finisher or MoveEffect.Ambush) && !(d.Guarding && Harms(m.Effect)) && rng.Percent(m.EffectChance)) Effect(s, m, total); if (d.Trait == "hotshell" && m.Kind == MoveKind.Physical && f.Alive && !d.Guarding && rng.Percent(25) && CanAfflict(s, Status.Scorched)) { Trait(o, $"{Name(o)}'s Hot Shell burns back!"); Afflict(s, Status.Scorched); } if (d.Trait == "sporecoat" && m.Kind == MoveKind.Physical && f.Alive && !d.Guarding && rng.Percent(25) && CanAfflict(s, Status.Blighted)) { Trait(o, $"{Name(o)}'s Spore Coat bursts!"); Afflict(s, Status.Blighted); } if (d.Trait == "prickly" && m.Kind == MoveKind.Physical && f.Alive && !d.Guarding) { int r = Math.Max(1, f.Max / 12); f.Hp = Math.Max(0, f.Hp - r); Trait(o, $"{Name(s)} is pricked!"); Emit(EventKind.Damage, s, "", r); } }
        else if (m.Effect == MoveEffect.Drain) Effect(s, m, total);
        if (!d.Alive && !f.Alive) lastHit = s; Faint(o); Faint(s); if (!d.Alive && f.Alive && f.Trait == "showoff" && f.Offence < MaxStage && teams[o].Any(x => x.Alive)) { Trait(s, $"{Name(s)} is Showing off."); Shift(s, 'o', 1); }
    }
    static bool Harms(MoveEffect e) => e is MoveEffect.Scorch or MoveEffect.Blight or MoveEffect.Slow or MoveEffect.Chill or MoveEffect.Daze or MoveEffect.LowerOffence or MoveEffect.LowerSwift or MoveEffect.LowerWard or MoveEffect.LowerWardSwift;
    /// <summary>Damage before luck and guarding. Also used by the AI to think ahead.</summary>
    float Hit(Fighter f, Fighter d, Move m, float mult, bool crit)
    {
        bool phys = m.Kind == MoveKind.Physical; float atk = KithFactory.GetStat(f.K, phys ? Stat.Might : Stat.Spirit) * (crit ? MathF.Max(1, Stage(f.Offence)) : Stage(f.Offence)), ward = KithFactory.GetStat(d.K, Stat.Ward), def = (phys ? ward : ward * .7f + KithFactory.GetStat(d.K, Stat.Spirit) * .3f) * (crit ? MathF.Min(1, Stage(d.Ward)) : Stage(d.Ward));
        float x = ((.36f * f.K.Level + 3.4f) * m.Power * atk / def / 53f + 2f) * mult * (crit ? CritPower : 1); bool own = m.Element != Element.None && (m.Element == f.Sp.Primary || m.Element == f.Sp.Secondary); if (own) x *= SameElement;
        if (f.Status == Status.Scorched && phys || f.Status == Status.Chilled && !phys) x *= .65f; if (own && f.Trait == "deeproots" && f.Hp * 3 <= f.Max) x *= 1.4f; if (f.Trait == "momentum") x *= 1 + .1f * Math.Min(3, f.Streak); if (d.Trait == "thickdown" && mult > 1.1f) x *= .75f;
        if (m.Effect == MoveEffect.Finisher && d.Hp * 2 <= d.Max || m.Effect == MoveEffect.Ambush && d.Status != Status.None) x *= 1.5f; if (wild && f == A(1) && !f.K.Elder) x *= f.K.Level < 10 ? .55f : .70f; return x;
    }
    void Effect(int s, Move m, int dealt)
    {
        var f = A(s); int o = 1 - s; int v = Math.Max(1, (int)m.EffectValue); bool support = m.Kind == MoveKind.Support; if (support && A(o).Guarding && Harms(m.Effect)) { Emit(EventKind.Miss, o, $"{Name(o)} guards against it."); return; }
        Status st = m.Effect switch { MoveEffect.Scorch => Status.Scorched, MoveEffect.Blight => Status.Blighted, MoveEffect.Slow => Status.Slowed, MoveEffect.Chill => Status.Chilled, MoveEffect.Daze => Status.Dazed, _ => Status.None };
        if (st != Status.None) { if (CanAfflict(o, st)) Afflict(o, st); else if (support) { if (A(o).Trait == "steadylight") Trait(o, $"{Name(o)}'s Steady Light won't dim."); else Emit(EventKind.Text, s, "Nothing happens."); } return; }
        switch (m.Effect)
        {
            case MoveEffect.HealSelf: if (f.Hp >= f.Max) Emit(EventKind.Text, s, $"{Name(s)} is already at full Vigor."); else Heal(s, (int)(f.Max * m.EffectValue) >> Math.Min(f.Mends++, 6), $"{Name(s)} recovers{(f.Mends > 1 ? ", but less than before" : "")}."); break;
            case MoveEffect.Cleanse: f.Status = Status.None; f.BlightStack = 0; Heal(s, (int)(f.Max * m.EffectValue) >> Math.Min(f.Mends++, 6), $"{Name(s)} glows with new life."); break; case MoveEffect.Drain: if (f.Hp < f.Max && f.Alive) Heal(s, Math.Max(1, dealt / 2), $"{Name(s)} drinks in some Vigor."); break; case MoveEffect.Keen: f.Keen = true; Emit(EventKind.StatChange, s, $"{Name(s)} narrows its eyes.", 1); break;
            case MoveEffect.RaiseOffence: Shift(s, 'o', v); break; case MoveEffect.RaiseWard: Shift(s, 'w', v); break; case MoveEffect.RaiseSwift: Shift(s, 's', v); break; case MoveEffect.RaiseAll: Shift(s, 'o', 1); Shift(s, 'w', 1); Shift(s, 's', 1); break;
            case MoveEffect.LowerOffence: Shift(o, 'o', -v); break; case MoveEffect.LowerWard: Shift(o, 'w', -v); break; case MoveEffect.LowerSwift: Shift(o, 's', -v); break; case MoveEffect.LowerWardSwift: Shift(o, 'w', -v); Shift(o, 's', -v); break;
        }
    }
    void Shift(int s, char stat, int by)
    {
        var f = A(s); int Do(ref int v) { int n = Math.Clamp(v + by, -MaxStage, MaxStage), was = v; v = n; return n - was; } int got = stat switch { 'o' => Do(ref f.Offence), 'w' => Do(ref f.Ward), _ => Do(ref f.Swift) }; string what = stat switch { 'o' => "Might and Spirit", 'w' => "Ward", _ => "Swift" };
        Emit(EventKind.StatChange, s, got == 0 ? $"{Name(s)}'s {what} won't go any {(by > 0 ? "higher" : "lower")}." : $"{Name(s)}'s {what} {(by > 0 ? by > 1 ? "rises sharply" : "rises" : by < -1 ? "falls sharply" : "falls")}.", by);
    }
    bool CanAfflict(int s, Status st) { var f = A(s); return f.Alive && f.Status == Status.None && f.Trait != "steadylight" && !(st == Status.Scorched && (f.Sp.Primary == Element.Fire || f.Sp.Secondary == Element.Fire)) && !(st == Status.Chilled && (f.Sp.Primary == Element.Ice || f.Sp.Secondary == Element.Ice)); }
    void Afflict(int s, Status st) { var f = A(s); f.Status = st; f.BlightStack = 0; f.DazeTurns = 2 + rng.Int(2); Emit(EventKind.Status, s, $"{Name(s)} is {st.ToString().ToLowerInvariant()}!"); }
    void Heal(int s, int n, string text) { var f = A(s); int b = f.Hp; f.Hp = Math.Min(f.Max, f.Hp + Math.Max(1, n)); Emit(EventKind.Heal, s, text, f.Hp - b); }
    void Faint(int s) { if (A(s).Alive || Over || ev.Any(e => e.Kind == EventKind.Faint && e.Side == s)) return; A(s).Status = Status.None; Emit(EventKind.Faint, s, $"{Name(s)} is worn out."); }
    void EndTurn(int s)
    {
        var f = A(s); if (Over || !f.Alive) return;
        if (f.Status is Status.Scorched or Status.Blighted) { int n = Math.Max(1, f.Status == Status.Scorched ? f.Max / 14 : f.Max * Math.Min(8, 1 + ++f.BlightStack) / 24); f.Hp = Math.Max(0, f.Hp - n); Emit(EventKind.Damage, s, $"{Name(s)} is hurt by the {(f.Status == Status.Scorched ? "scorch" : "blight")}.", n); Faint(s); if (!f.Alive) return; }
        if (f.Trait == "snailpace" && f.Hp < f.Max) { int b = f.Hp; f.Hp = Math.Min(f.Max, f.Hp + Math.Max(1, f.Max / 18)); Emit(EventKind.Heal, s, "", f.Hp - b); }
        if (f.Trait == "lampeater" && f.Hp < f.Max && A(1 - s).Alive && A(1 - s).Status != Status.None) { Trait(s, $"{Name(s)} feeds on the glow."); Heal(s, f.Max / 14, ""); }
    }
    List<BattleEvent> Finish()
    {
        if (!Over)
        {
            bool l0 = teams[0].All(f => !f.Alive), l1 = teams[1].All(f => !f.Alive); if (l0 || l1) { Over = true; Result = l0 && l1 ? Turn > 0 && lastHit >= 0 ? lastHit : 2 : l0 ? 1 : 0; Emit(EventKind.End, Result == 1 ? 1 : 0, "", result: Result); } else if (Turn >= 150) { Over = true; Result = 2; Emit(EventKind.End, 0, "Both sides call it a draw.", result: 2); } else for (int s = 0; s < 2; s++) if (NeedsSwap(s)) Emit(EventKind.NeedSwap, s);
        }
        foreach (var t in teams) foreach (var f in t) { f.K.Hp = f.Hp; f.K.Status = f.Status == Status.Dazed && Over ? Status.None : f.Status; } return ev;
    }

    /// <summary>Average trust the next Kindle would add.</summary>
    public float KindlePreview() { var w = A(1); float hurt = 1f - (float)w.Hp / w.Max, diff = Math.Clamp(1f + (A(0).K.Level - w.K.Level) * .02f, .6f, 1.25f); return w.Sp.TrustBase * (1f + 1.9f * hurt) * (w.Status != Status.None ? 1.35f : 1f) * diff; }

    // --- Opponents ---
    float Guess(Fighter f, Fighter d, Move m) { if (m.Kind == MoveKind.Support || d.Trait == "emberheart" && m.Element == Element.Fire) return 0; float mult = GameData.Multiplier(m.Element, d.Sp); if (f.Trait == "threshold") mult = MathF.Max(1, mult); return Hit(f, d, m, mult, false) * .94f * m.Accuracy / 100f * (m.Effect == MoveEffect.HitsTwice ? 2 : 1); }
    float BestHit(Fighter f, Fighter d) => Usable(f).Where(k => k == "scuffle" || KithFactory.UsesLeft(f.K, k) > 0).Max(k => Guess(f, d, GameData.GetMove(k)));
    public BattleAction ChooseAi(int s)
    {
        if (NeedsSwap(s)) return new BattleAction { Type = ActionType.Swap, Index = BestSwap(s) }; var f = A(s); var d = A(1 - s); var u = Usable(f); if (u == Desperate) return new BattleAction { Type = ActionType.Move }; bool smart = !wild || s == 0 || f.K.Elder;
        float mine = BestHit(f, d), theirs = BestHit(d, f); bool faster = Speed(s) > Speed(1 - s);
        // A poor matchup is worth leaving, but not over and over.
        if (smart && teams[s].Length > 1 && Turn - lastSwap[s] >= 3 && !(mine >= d.Hp && faster) && theirs > f.Hp * .55f && mine < d.Hp * .5f && f.Hp > f.Max * .3f && rng.Percent(65)) { int to = BestSwap(s); if (to >= 0 && to != active[s] && Match(s, to) > Match(s, active[s]) * 1.5f) return new BattleAction { Type = ActionType.Swap, Index = to }; }
        int best = -1; float top = -1; for (int i = 0; i < u.Count; i++)
        {
            var m = GameData.GetMove(u[i]); if (KithFactory.UsesLeft(f.K, u[i]) <= 0) continue; float sc = Guess(f, d, m) / Math.Max(1, d.Hp) * 100; if (m.Kind != MoveKind.Support) { if (sc >= 100) sc = 130 + (m.Priority > 0 || faster ? 25 : 0) + m.Accuracy * .2f; if (m.Priority > 0 && !faster && sc >= 100) sc += 20; }
            else sc = m.Effect switch
            {
                MoveEffect.HealSelf or MoveEffect.Cleanse => f.Hp < f.Max * .45f && theirs < f.Max * m.EffectValue / (1 << Math.Min(f.Mends, 6)) ? 90 : 0, MoveEffect.RaiseOffence => f.Offence < 2 && theirs < f.Hp * .4f && mine < d.Hp * .7f ? 58 : 0, MoveEffect.RaiseWard => f.Ward < 2 && theirs is > 0 && theirs < f.Hp * .5f && mine < d.Hp * .6f ? 45 : 0,
                MoveEffect.RaiseSwift => !faster && f.Swift < 2 && theirs < f.Hp * .45f ? 48 : 0, MoveEffect.LowerSwift => !faster && d.Swift > -2 && theirs < f.Hp * .45f ? 42 : 0, MoveEffect.LowerWard or MoveEffect.LowerOffence or MoveEffect.LowerWardSwift => d.Ward > -2 && mine < d.Hp * .6f && theirs < f.Hp * .45f ? 40 : 0,
                MoveEffect.Blight or MoveEffect.Chill or MoveEffect.Daze or MoveEffect.Scorch or MoveEffect.Slow => d.Status == Status.None && d.Trait != "steadylight" && mine < d.Hp * .8f ? 55 : 0, _ => 0,
            };
            sc = smart ? sc * (.9f + rng.Float() * .2f) : MathF.Min(sc, 80) * .5f + rng.Float() * 70 + (m.Kind == MoveKind.Support ? -15 : 5); if (sc > top) { top = sc; best = i; }
        }
        return new BattleAction { Type = ActionType.Move, Index = Math.Max(0, best) };
    }
    float Match(int s, int i) { var me = teams[s][i]; var foe = A(1 - s); return (BestHit(me, foe) / Math.Max(1, foe.Hp) + .15f) / (BestHit(foe, me) / Math.Max(1, me.Hp) + .15f); }
    int BestSwap(int s) { int best = -1; float bs = -1; for (int i = 0; i < teams[s].Length; i++) if (teams[s][i].Alive) { float v = Match(s, i); if (v > bs) { bs = v; best = i; } } return best; }
}
