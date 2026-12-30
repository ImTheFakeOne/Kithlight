namespace Kithlight.Core;

/// <summary>Two against two. Everyone chooses at once, then Resolve plays the turn out as a list of events. The rules are written down in docs/BATTLE.md.
/// Nothing in a fight is left to luck. Only lanterns, running away and what wild kith feel like doing are.</summary>
public sealed class BattleEngine
{
    /// <summary>The dials that set the pace and weight of battles.</summary>
    public const float SameElement = 1.5f, ScorchedPower = .7f, WearyCost = 1.5f, EagerCost = .5f;
    sealed class Fighter
    {
        public required Kith K; public required int Index; public int Max, Hp, MaxSta, Sta, Streak, Entered = -1; public readonly int[] Steps = new int[7]; public readonly List<Condition> Conds = new(); public readonly Dictionary<string, int> Hold = new(); public bool MustRest, Hit, Gone; public string Last = "";
        public bool Alive => Hp > 0 && !Gone; public Species Sp => GameData.GetSpecies(K.Species); public string Trait => Sp.Trait; public bool Has(Status s) => Conds.Any(c => c.Status == s);
    }
    readonly Fighter[][] teams = new Fighter[2][]; readonly int[][] field = [[-1, -1], [-1, -1]]; readonly bool wild; Rng rng; List<BattleEvent> ev = new(); int arrow, tries;
    public bool Over { get; private set; } public int Result { get; private set; } = -1; public int Turn { get; private set; }
    /// <summary>Set for player duels: no items, and a decision after 25 turns.</summary>
    public bool Duel { get; init; }
    /// <summary>For lanterns: whether it is night, and which species you have befriended.</summary>
    public bool Night { get; init; } public IReadOnlySet<int> Known { get; init; } = new HashSet<int>();
    /// <summary>Wild kith that stepped into a lantern during this battle.</summary>
    public List<Kith> Caught { get; } = new();

    public BattleEngine(IList<Kith> a, IList<Kith> b, bool wild, int seed, bool flatLevel50 = false)
    {
        this.wild = wild; rng = new Rng(seed); teams[0] = Make(a, flatLevel50); teams[1] = Make(b, flatLevel50);
        for (int s = 0; s < 2; s++) for (int i = 0; i < 2; i++) field[s][i] = NextUp(s); if (teams.Any(t => !t.Any(f => f.Alive))) { Over = true; Result = 2; }
    }
    static Fighter[] Make(IList<Kith> l, bool flat) => l.Take(BattleRules.MaxTeam).Select((k, i) =>
    {
        if (flat) { k = KithFactory.Clone(k); k.Level = 50; KithFactory.Heal(k); } if (k.Moves.Count == 0) k.Moves = KithFactory.DefaultMoves(k.Species, k.Level); int m = KithFactory.MaxHp(k), st = KithFactory.GetStat(k, Stat.Stamina); return new Fighter { K = k, Index = i, Max = m, Hp = Math.Clamp(k.Hp, 0, m), MaxSta = st, Sta = st };
    }).ToArray();
    /// <summary>The first kith able to step in, or -1.</summary>
    int NextUp(int s) { foreach (var f in teams[s]) if (f.Alive && !field[s].Contains(f.Index)) return f.Index; return -1; }

    // --- Looking in ---
    Fighter? At(int s, int i) => field[s][i] is >= 0 and var n && teams[s][n].Alive ? teams[s][n] : null;
    public int ActiveIndex(int side, int slot) => field[side][slot]; public Kith? Active(int side, int slot) => field[side][slot] is >= 0 and var n ? teams[side][n].K : null; public bool Standing(int side, int slot) => At(side, slot) is not null;
    public int TeamSize(int side) => teams[side].Length; public Kith Member(int side, int i) => teams[side][i].K; public (int Hp, int Max) MemberHp(int side, int i) => (teams[side][i].Gone ? 0 : teams[side][i].Hp, teams[side][i].Max); public (int Now, int Max) MemberStamina(int side, int i) => (teams[side][i].Sta, teams[side][i].MaxSta);
    /// <summary>An empty spot that somebody on the bench could fill.</summary>
    public bool NeedsSwap(int side, int slot) => !Over && At(side, slot) is null && Bench(side) > (slot == 1 && At(side, 0) is null ? 1 : 0); public bool NeedsSwap(int side) => NeedsSwap(side, 0) || NeedsSwap(side, 1);
    int Bench(int s) => teams[s].Count(f => f.Alive && !field[s].Contains(f.Index));
    public FighterView? View(int s, int slot)
    {
        if (field[s][slot] is not (>= 0 and var n)) return null; var f = teams[s][n];
        return new FighterView { Slot = slot, Species = f.K.Species, Name = KithFactory.DisplayName(f.K), Level = f.K.Level, Prismatic = f.K.Prismatic, Elder = f.K.Elder, Hp = f.Hp, MaxHp = f.Max, Stamina = f.Sta, MaxStamina = f.MaxSta, Holds = f.K.Moves.Select(m => f.Hold.GetValueOrDefault(m)).ToList(), Spent = f.MustRest, Steps = (int[])f.Steps.Clone(), Conditions = f.Conds.Select(c => new Condition { Status = c.Status, Turns = c.Turns }).ToList(), TeamIndex = n, TeamAlive = teams[s].Count(x => x.Alive), TeamSize = teams[s].Length };
    }
    string Name(int s, Fighter f) => s == 1 && wild && !f.K.Elder ? "The wild " + KithFactory.DisplayName(f.K) : KithFactory.DisplayName(f.K);
    int Side(Fighter f) => teams[0].Contains(f) ? 0 : 1; int Slot(Fighter f) => Array.IndexOf(field[Side(f)], f.Index);
    void Emit(EventKind k, int s, int slot, string text = "", int value = 0, string move = "", float mult = 1f, int result = 0, bool crit = false, Status st = Status.None, Stat stat = Stat.Vigor, int ts = -1, int tt = -1) => ev.Add(new BattleEvent { Kind = k, Side = s, Slot = Math.Max(0, slot), Text = text, Value = value, MoveKey = move, Multiplier = mult, Result = result, Critical = crit, Status = st, Stat = stat, TargetSide = ts, TargetSlot = tt, View = View(s, Math.Max(0, slot)) });
    void Emit(EventKind k, Fighter f, string text = "", int value = 0, string move = "", float mult = 1f, Status st = Status.None, Stat stat = Stat.Vigor, int ts = -1, int tt = -1) => Emit(k, Side(f), Slot(f), text, value, move, mult, 0, false, st, stat, ts, tt);
    void Trait(Fighter f, string text) => Emit(EventKind.Trait, f, text, move: f.Trait);

    // --- Numbers ---
    /// <summary>One step up is half as much again, one step down two thirds.</summary>
    public static float Step(int n) => n >= 0 ? 1f + .5f * n : 1f / (1f - .5f * n);
    static float Quick(Pace p) => p switch { Pace.Low => .5f, Pace.High => 1.5f, Pace.VeryHigh => 1.75f, _ => 1f };
    float Speed(Fighter f) => KithFactory.GetStat(f.K, Stat.Swift) * Step(f.Steps[(int)Stat.Swift]);
    public int Cost(int side, int slot, int move) => At(side, slot) is { } f && move >= 0 && move < f.K.Moves.Count ? Cost(f, GameData.GetMove(f.K.Moves[move])) : 0;
    static int Cost(Fighter f, Move m) => Math.Max(1, (int)MathF.Ceiling(m.Stamina * (f.Has(Status.Weary) ? WearyCost : f.Has(Status.Eager) ? EagerCost : 1f)));
    /// <summary>Vigor lost for every point of stamina a move needs beyond what is left.</summary>
    public static int StrainPerPoint(int level) => 1 + (level + 24) / 25;
    public int Strain(int side, int slot, int move) => At(side, slot) is { } f ? Math.Max(0, Cost(side, slot, move) - f.Sta) * StrainPerPoint(f.K.Level) : 0;
    Fighter? Partner(Fighter f) => At(Side(f), 1 - Slot(f));
    /// <summary>The bonus a move gets from the kith beside its user, if any.</summary>
    TeamUp? Joined(Fighter f, Move m) => m.TeamUp is { } t && !f.Has(Status.Alone) && Partner(f) is { } p && !p.Has(Status.Alone) && (p.Sp.Primary == t.With || p.Sp.Secondary == t.With) ? t : null; public bool TeamsUp(int side, int slot, int move) => At(side, slot) is { } f && move >= 0 && move < f.K.Moves.Count && Joined(f, GameData.GetMove(f.K.Moves[move])) is not null;
    float Suit(Fighter f, Fighter d, Move m) { if (d.Has(Status.Unmoored)) return 1; if (d.Trait == "emberheart" && m.Element == Element.Fire) return 0; float x = GameData.Multiplier(m.Element, d.Sp); return f.Trait == "threshold" ? MathF.Max(1, x) : x; }
    /// <summary>What a move would do, exactly. Used by the screen and by the opponents to think ahead.</summary>
    public int Forecast(int side, int slot, int move, int target) => At(side, slot) is { } f && move >= 0 && move < f.K.Moves.Count && Spot(side, target) is { } d ? Hit(f, d, GameData.GetMove(f.K.Moves[move])) : 0; public float Suits(int side, int slot, int move, int target) => At(side, slot) is { } f && move >= 0 && move < f.K.Moves.Count && Spot(side, target) is { } d ? Suit(f, d, GameData.GetMove(f.K.Moves[move])) : 1;
    int Hit(Fighter f, Fighter d, Move m)
    {
        var join = Joined(f, m); int power = m.Power + (join?.Power ?? 0); float suit = Suit(f, d, m); if (power <= 0 || suit <= 0) return 0; bool phys = m.Kind == MoveKind.Physical; Stat a = phys ? Stat.Might : Stat.Spirit, w = phys ? Stat.Ward : Stat.Poise;
        float atk = KithFactory.GetStat(f.K, a) * Step(f.Steps[(int)a]) * (f.Has(Status.Scorched) ? ScorchedPower : 1), def = KithFactory.GetStat(d.K, w) * Step(d.Steps[(int)w]); bool own = m.Element != Element.None && (m.Element == f.Sp.Primary || m.Element == f.Sp.Secondary);
        float x = suit * (own ? SameElement : 1); if (own && f.Trait == "deeproots" && f.Hp * 3 <= f.Max) x *= 1.5f; if (f.Trait == "momentum") x *= 1 + .1f * Math.Min(3, f.Streak); if (d.Trait == "thickdown" && suit > 1.1f) x *= .75f; if (d.Trait == "plated" && phys) x *= .8f; if (d.Trait == "springy" && m.Aim is Aim.BothFoes or Aim.AllOthers or Aim.Everyone) x *= .6f; if (d.Trait == "foresight" && !d.Hit) x *= .5f;
        if (wild && Side(f) == 1 && !f.K.Elder) x *= WildPower(f.K.Level); int n = Math.Max(1, (int)MathF.Round((Floor(f.K.Level) + f.K.Level / 200f * power * atk / def) * x)); return d.Trait == "immovable" && d.Hp == d.Max && n >= d.Hp && d.Max > 1 ? d.Hp - 1 : n;
    }
    /// <summary>The part of every hit that doesn't depend on stats. Smaller for the very young, who would otherwise fall in one.</summary>
    public static float Floor(int level) => MathF.Min(7, 2.5f + level * .15f);
    /// <summary>Wild kith hold back a little, most of all near the start.</summary>
    public static float WildPower(int level) => MathF.Min(1, .75f + level * .006f);

    // --- Choosing ---
    Fighter? Spot(int side, int target) => target switch { 0 or 1 => At(side, target), 2 or 3 => At(1 - side, target - 2), _ => null };
    /// <summary>Whether you have to pick who this move goes to.</summary>
    public static bool Picks(Move m) => m.Aim is Aim.Foe or Aim.Any;
    /// <summary>The spots a move may be sent to, seen from its user's side.</summary>
    public List<int> Targets(int side, int slot, Move m) { var l = new List<int>(); void Try(int t) { if (Spot(side, t) is not null) l.Add(t); } switch (m.Aim) { case Aim.Self: Try(slot); break; case Aim.Ally: Try(1 - slot); break; case Aim.OwnSide: Try(slot); Try(1 - slot); break; case Aim.Foe or Aim.BothFoes: Try(2); Try(3); break; case Aim.Any: Try(2); Try(3); Try(1 - slot); break; case Aim.AllOthers: Try(2); Try(3); Try(1 - slot); break; default: for (int t = 0; t < 4; t++) Try(t); break; } return l; }
    public bool IsLegal(int s, int slot, BattleAction? a, out string reason)
    {
        reason = ""; if (Over) { reason = "The battle is over."; return false; } if (a is null || s is < 0 or > 1 || slot is < 0 or > 1) { reason = "Choose something to do."; return false; } var f = At(s, slot);
        if (f is null) { if (a.Type != ActionType.Swap || !NeedsSwap(s, slot)) { reason = "Choose who steps in next."; return false; } } else if (NeedsSwap(0) || NeedsSwap(1)) { reason = "Someone has to step in first."; return false; }
        switch (a.Type)
        {
            case ActionType.Rest: return true;
            case ActionType.Move:
                if (f!.MustRest) { reason = "It pushed too hard, and has to rest this turn."; return false; } if (a.Index < 0 || a.Index >= f.K.Moves.Count) { reason = "No move there."; return false; } var m = GameData.GetMove(f.K.Moves[a.Index]); int h = f.Hold.GetValueOrDefault(m.Key); if (h > 0) { reason = h == 1 ? "Ready next turn." : $"Ready in {h} turns."; return false; }
                var t = Targets(s, slot, m); if (t.Count == 0) { reason = "There's nobody to use it on."; return false; } if (Picks(m) && !t.Contains(a.Target) && !(a.Target is >= 0 and < 4)) { reason = "Choose who it goes to."; return false; } return true;
            case ActionType.Swap: if (f is not null && f.Has(Status.Rooted)) { reason = "It's Rooted, and can't leave."; return false; } if (a.Index < 0 || a.Index >= teams[s].Length) { reason = "Nobody there."; return false; } if (field[s].Contains(a.Index) && teams[s][a.Index].Alive) { reason = "Already out here."; return false; } if (!teams[s][a.Index].Alive) { reason = "Too tired to battle."; return false; } return true;
            case ActionType.Lantern: if (!wild || s != 0) { reason = "That kith already has a Keeper."; return false; } if (!Lanterns.Is(a.Item)) { reason = "No such lantern."; return false; } var w = Foe(s, a.Target); if (w is null) { reason = "There's nobody there."; return false; } if (w.K.Elder || teams[1].Any(x => x.K.Elder)) { reason = "An Elder belongs to its land."; return false; } return true;
            case ActionType.Item:
                if (Duel) { reason = "No items in a duel."; return false; } var to = At(s, a.Target is 0 or 1 ? a.Target : slot); if (a.Item == "salve") { if (to is null || to.Hp >= to.Max) { reason = "Vigor is already full."; return false; } return true; }
                if (a.Item == "tonic") { if (to is null || to.Conds.Count == 0 && to.Sta >= to.MaxSta) { reason = "It doesn't need that."; return false; } return true; } if (a.Item == "starbell") { if (teams[s].All(x => x.Alive)) { reason = "Nobody needs waking."; return false; } return true; } reason = "No such item."; return false;
            case ActionType.Flee: if (!wild || teams[1].Any(x => x.K.Elder)) { reason = "You can't walk away from this one."; return false; } return true;
        }
        reason = "Can't do that."; return false;
    }
    /// <summary>The foe aimed at, or the other one if that spot is empty.</summary>
    Fighter? Foe(int s, int target) { int i = target is 2 or 3 ? target - 2 : 0; return At(1 - s, i) ?? At(1 - s, 1 - i); }

    // --- Playing a turn ---
    public List<BattleEvent> Start()
    {
        ev = new(); if (Over) { Emit(EventKind.End, 0, 0, "Nobody here is able to battle.", result: 2); return ev; }
        string foes = string.Join(" and ", new[] { 0, 1 }.Select(i => At(1, i)).Where(f => f is not null).Select(f => KithFactory.DisplayName(f!.K))); bool two = At(1, 1) is not null, elder = teams[1].Any(x => x.K.Elder), said = false;
        foreach (int s in new[] { 1, 0 }) for (int i = 0; i < 2; i++) if (At(s, i) is { } f) { string own = string.Join(" and ", new[] { 0, 1 }.Select(q => At(0, q)).Where(q => q is not null).Select(q => KithFactory.DisplayName(q!.K))); Enter(f, i, i > 0 ? "" : s == 0 ? $"Go on, {own}!" : elder ? $"{KithFactory.DisplayName(At(1, 0)!.K)} rises." : wild ? $"{(two ? "Wild" : "A wild")} {foes} {(two ? "look" : "looks")} up!" : $"{foes} {(two ? "step" : "steps")} forward!"); said = true; }
        _ = said; foreach (var f in Order()) Arrive(f); return ev;
    }
    IEnumerable<Fighter> Out() { for (int s = 0; s < 2; s++) for (int i = 0; i < 2; i++) if (At(s, i) is { } f) yield return f; }
    List<Fighter> Order() => Out().OrderByDescending(Speed).ThenBy(f => Side(f) == arrow ? 0 : 1).ThenBy(Slot).ToList();
    void Enter(Fighter f, int slot, string text) { int s = Side(f); field[s][slot] = f.Index; Array.Clear(f.Steps); f.Hold.Clear(); foreach (var m in f.K.Moves) if (GameData.GetMove(m).Hold is > 0 and var h) f.Hold[m] = h; f.Entered = Turn; f.Streak = 0; f.Last = ""; f.Hit = f.MustRest = false; Emit(EventKind.Switch, f, text); }
    void Arrive(Fighter f)
    {
        if (!f.Alive) return; int s = Side(f); if (f.Trait == "chillair") { bool any = false; for (int i = 0; i < 2; i++) if (At(1 - s, i) is { } d && d.Steps[(int)Stat.Swift] > -BattleRules.MaxStep) { if (!any) Trait(f, $"{Name(s, f)} fills the air with cold."); any = true; Shift(d, Stat.Swift, -1); } }
        if (f.Trait == "shimmer") { Trait(f, $"{Name(s, f)} is hard to look at."); Afflict(f, Status.Veiled, 2, f); }
    }
    /// <summary>Each side gives one action for each of its two spots. An empty spot needs none.</summary>
    public List<BattleEvent> Resolve(BattleAction?[]? a, BattleAction?[]? b)
    {
        ev = new(); if (Over) return ev; var act = new[] { new[] { a?.ElementAtOrDefault(0), a?.ElementAtOrDefault(1) }, new[] { b?.ElementAtOrDefault(0), b?.ElementAtOrDefault(1) } };
        if (NeedsSwap(0) || NeedsSwap(1))
        {
            var came = new List<Fighter>(); for (int s = 0; s < 2; s++) for (int i = 0; i < 2; i++) if (At(s, i) is null && Bench(s) > 0) { int to = act[s][i] is { Type: ActionType.Swap } x && IsLegal(s, i, x, out _) ? x.Index : NextUp(s); if (to < 0) continue; var f = teams[s][to]; Enter(f, i, s == 0 ? $"Your turn, {KithFactory.DisplayName(f.K)}!" : $"{KithFactory.DisplayName(f.K)} steps in."); came.Add(f); }
            foreach (var f in came.OrderByDescending(Speed)) Arrive(f); return Finish();
        }
        Turn++; var plan = new List<(Fighter F, BattleAction A)>();
        for (int s = 0; s < 2; s++) { int going = -1; for (int i = 0; i < 2; i++) if (At(s, i) is { } f) { var x = act[s][i]; if (!IsLegal(s, i, x, out _) || x!.Type == ActionType.Swap && x.Index == going) x = new BattleAction { Type = ActionType.Rest }; if (x.Type == ActionType.Swap) going = x.Index; plan.Add((f, x)); } }
        if (plan.Any(p => p.A.Type == ActionType.Flee) && Flee()) return Finish();
        foreach (var (f, x) in plan) if (x.Type != ActionType.Move) f.Streak = 0;
        static int Phase(BattleAction x, Move? m) => x.Type switch { ActionType.Swap => 1, ActionType.Item => 2, ActionType.Lantern => 3, ActionType.Rest or ActionType.Flee => 4, _ => m!.Pace switch { Pace.First => 0, Pace.Last => 6, _ => 5 } };
        var todo = plan.Select(p => (p.F, p.A, M: p.A.Type == ActionType.Move ? GameData.GetMove(p.F.K.Moves[p.A.Index]) : null)).ToList();
        while (todo.Count > 0 && !Over)
        {
            // Looked at again before every action, since Swift can change during a turn.
            int phase = todo.Min(t => Phase(t.A, t.M)); float Fast((Fighter F, BattleAction A, Move? M) t) => Speed(t.F) * (t.M is null ? 1 : Quick(t.M.Pace)) * (t.F.Trait == "slipstream" && t.M is not null && t.F.Entered >= Turn - 1 ? 1.5f : 1);
            var now = todo.Where(t => Phase(t.A, t.M) == phase).OrderByDescending(Fast).ToList(); var next = now[0]; if (now.Count > 1 && Fast(now[0]) == Fast(now[1])) { var tied = now.Where(t => Fast(t) == Fast(next)).ToList(); if (tied.Any(t => Side(t.F) == 0) && tied.Any(t => Side(t.F) == 1)) { next = tied.Where(t => Side(t.F) == arrow).OrderBy(t => Slot(t.F)).First(); arrow = 1 - arrow; } else next = tied.OrderBy(t => Slot(t.F)).First(); }
            todo.Remove(next); if (next.F.Alive && Slot(next.F) >= 0) Act(next.F, next.A, next.M); Judge();
        }
        if (!Over) EndTurn(); return Finish();
    }
    void Act(Fighter f, BattleAction a, Move? m)
    {
        int s = Side(f), slot = Slot(f);
        switch (a.Type)
        {
            case ActionType.Rest or ActionType.Flee: Rest(f); return;
            case ActionType.Swap: { var to = teams[s][a.Index]; if (!to.Alive || field[s].Contains(a.Index)) { Rest(f); return; } Array.Clear(f.Steps); f.MustRest = false; Enter(to, slot, s == 0 ? $"Come back, {KithFactory.DisplayName(f.K)}. Your turn, {KithFactory.DisplayName(to.K)}!" : $"{KithFactory.DisplayName(f.K)} steps back, and {KithFactory.DisplayName(to.K)} steps in."); Arrive(to); return; }
            case ActionType.Item:
                { var to = At(s, a.Target is 0 or 1 ? a.Target : slot) ?? f; if (a.Item == "salve") Heal(to, to.Max / 2, $"The salve soothes {Name(s, to)}."); else if (a.Item == "tonic") { to.Conds.RemoveAll(c => Harmful(c.Status)); int g = Math.Min(to.MaxSta - to.Sta, to.MaxSta / 2); to.Sta += g; Emit(EventKind.StaminaChange, to, $"{Name(s, to)} feels bright and clear.", g); }
                    else { var t = a.Index >= 0 && a.Index < teams[s].Length && !teams[s][a.Index].Alive ? teams[s][a.Index] : teams[s].FirstOrDefault(x => !x.Alive && !x.Gone); if (t is null) return; t.Hp = Math.Max(1, t.Max / 2); t.Sta = t.MaxSta / 2; t.Conds.Clear(); t.MustRest = false; Emit(EventKind.Text, s, slot, $"The starbell rings, and {KithFactory.DisplayName(t.K)} wakes up."); } return; }
            case ActionType.Lantern: Throw(s, a); return;
        }
        if (f.Has(Status.Dazed) || f.Has(Status.Frozen)) { f.Streak = 0; Emit(EventKind.Blocked, f, $"{Name(s, f)} is {(f.Has(Status.Frozen) ? "frozen solid" : "in a daze")}."); return; } Use(f, m!, a.Target);
    }
    void Rest(Fighter f)
    {
        int g = Math.Min(f.MaxSta - f.Sta, (int)MathF.Ceiling(f.MaxSta * .15f)); f.Sta += g; f.Streak = 0; bool tired = f.MustRest; f.MustRest = false; Emit(EventKind.Rest, f, tired ? $"{Name(Side(f), f)} has to catch its breath." : $"{Name(Side(f), f)} takes a rest.", g); if (f.Trait == "snailpace" && f.Hp < f.Max) { Trait(f, $"{Name(Side(f), f)} is in no hurry."); Heal(f, f.Max / 8, ""); }
    }
    void Use(Fighter f, Move m, int target)
    {
        int s = Side(f), slot = Slot(f), cost = Cost(f, m), strain = Math.Max(0, cost - f.Sta) * StrainPerPoint(f.K.Level); var join = Joined(f, m); var hit = new List<Fighter>();
        // Aimed at someone who has gone: it goes to the one still standing beside them.
        if (Picks(m)) { var d = target is 0 or 1 && m.Aim == Aim.Any && target != slot ? At(s, target) : Foe(s, target); if (d is not null) hit.Add(d); } else hit.AddRange(Targets(s, slot, m).Select(t => Spot(s, t)!));
        f.Sta = Math.Max(0, f.Sta - cost); if (m.Hold > 0) f.Hold[m.Key] = m.Hold + 1; f.Streak = m.Kind == MoveKind.Support ? 0 : f.Streak; f.Last = m.Key; var first = hit.FirstOrDefault(); Emit(EventKind.Use, f, $"{Name(s, f)} uses {m.Name}!", move: m.Key, ts: first is null ? -1 : Side(first), tt: first is null ? -1 : Slot(first));
        if (hit.Count == 0) { Emit(EventKind.Text, f, "There's nobody there."); } else
        {
            if (join is not null) Emit(EventKind.TeamUp, s, 1 - slot, join.Text == "" ? $"{Name(s, Partner(f)!)} joins in!" : $"{Name(s, Partner(f)!)} joins in! {join.Text}", move: m.Key); int total = 0; bool power = m.Power + (join?.Power ?? 0) > 0; var effects = m.Effects.Concat(join?.Extra ?? []).ToList(); var struck = new List<Fighter>();
            foreach (var d in hit) { if (power) { int n = Strike(f, d, m); if (n < 0) continue; total += n; } struck.Add(d); if (d.Alive) foreach (var e in effects) if (e.On == EffectOn.Target) Apply(f, d, e, 0); if (Over) return; }
            if (power && struck.Count > 0) f.Streak++; foreach (var e in effects) if (e.On != EffectOn.Target && f.Alive && (struck.Count > 0 || !power)) { if (e.On == EffectOn.User) Apply(f, f, e, total); else if (e.On == EffectOn.Ally) { if (Partner(f) is { } p) Apply(f, p, e, total); } else { Apply(f, f, e, total); if (Partner(f) is { } p) Apply(f, p, e, total); } }
            foreach (var d in struck) if (power && d.Alive && f.Alive && Side(d) != s && m.Kind == MoveKind.Physical) Sting(f, d);
        }
        if (strain > 0 && f.Alive) { f.Hp = Math.Max(0, f.Hp - strain); f.MustRest = true; Emit(EventKind.Overexert, f, $"{Name(s, f)} overexerts itself!", strain); Faint(f); }
    }
    /// <summary>What a physical blow costs the one who landed it.</summary>
    void Sting(Fighter f, Fighter d)
    {
        string who = Name(Side(d), d); if (d.Trait == "hotshell" && CanAfflict(f, Status.Scorched)) { Trait(d, $"{who}'s Hot Shell burns back!"); Afflict(f, Status.Scorched, 2, d); } else if (d.Trait == "sporecoat" && CanAfflict(f, Status.Blighted)) { Trait(d, $"{who}'s Spore Coat bursts!"); Afflict(f, Status.Blighted, 2, d); } else if (d.Trait == "prickly") { int n = Math.Max(1, f.Max / 12); f.Hp = Math.Max(0, f.Hp - n); Trait(d, $"{Name(Side(f), f)} is pricked!"); Emit(EventKind.Damage, f, "", n); Faint(f); }
    }
    /// <summary>The damage done, or -1 if it never reached them.</summary>
    int Strike(Fighter f, Fighter d, Move m)
    {
        string who = Name(Side(d), d); if (d.Has(Status.Veiled)) { d.Conds.RemoveAll(c => c.Status == Status.Veiled); Emit(EventKind.Blocked, d, $"{who} wasn't where it seemed.", st: Status.Veiled); return -1; }
        if (d.Trait == "emberheart" && m.Element == Element.Fire) { Trait(d, $"{who}'s Fire Heart drinks in the flames."); Shift(d, Stat.Might, 1); Shift(d, Stat.Spirit, 1); return -1; }
        float suit = Suit(f, d, m); int n = Hit(f, d, m), was = d.Hp; bool held = d.Trait == "immovable" && was == d.Max && n == was - 1, eased = d.Trait == "foresight" && !d.Hit; d.Hit = true; d.Hp = Math.Max(0, was - n); if (d.Has(Status.Dazed)) d.Conds.RemoveAll(c => c.Status == Status.Dazed);
        Emit(EventKind.Damage, d, suit > 3 ? "It strikes right at the weak spot!" : suit > 1.1f ? "It strikes a weak spot!" : suit < .3f ? "It hardly does a thing." : suit < .9f ? "It barely gets through." : "", n, m.Key, suit); if (held && d.Hp == 1) Trait(d, $"{who} is Immovable. It holds on!"); if (eased) Trait(d, $"{who} saw that coming."); Faint(d);
        if (!d.Alive && f.Alive && f.Trait == "showoff" && Side(d) != Side(f) && !Over && teams[Side(d)].Any(x => x.Alive)) { Trait(f, $"{Name(Side(f), f)} is Showing off."); Shift(f, Stat.Might, 1); Shift(f, Stat.Spirit, 1); } return was - d.Hp;
    }
    void Apply(Fighter f, Fighter d, Effect e, int dealt)
    {
        if (!d.Alive) return; string who = Name(Side(d), d);
        switch (e.Kind)
        {
            case EffectKind.Afflict: Afflict(d, e.Status, e.Value, f); break; case EffectKind.Shift: Shift(d, e.Stat, e.Value); break;
            case EffectKind.Heal: if (d.Hp >= d.Max) Emit(EventKind.Text, d, $"{who} is already at full Vigor."); else Heal(d, d.Max * e.Value / 100, $"{who} recovers."); break;
            case EffectKind.Drain: if (d.Hp < d.Max && dealt > 0) Heal(d, Math.Max(1, dealt * e.Value / 100), $"{who} drinks in some Vigor."); break; case EffectKind.Recoil: if (dealt > 0) { int n = Math.Max(1, dealt * e.Value / 100); d.Hp = Math.Max(0, d.Hp - n); Emit(EventKind.Damage, d, $"{who} is hurt by the effort.", n); Faint(d); } break;
            case EffectKind.Stamina: { int n = d.MaxSta * e.Value / 100, was = d.Sta; d.Sta = Math.Clamp(d.Sta + n, 0, d.MaxSta); if (d.Sta != was) Emit(EventKind.StaminaChange, d, $"{who} {(n > 0 ? "gets some stamina back" : "loses some stamina")}.", d.Sta - was); break; }
            case EffectKind.Cleanse: if (d.Conds.RemoveAll(c => Harmful(c.Status)) > 0) Emit(EventKind.StatusEnd, d, $"{who} feels clear again."); break; case EffectKind.Ready: { bool any = false; foreach (var k in d.Hold.Keys.ToList()) if (d.Hold[k] > 0) { d.Hold[k] = Math.Max(0, d.Hold[k] - e.Value); any = true; } if (any) Emit(EventKind.Text, d, $"{who}'s moves are ready sooner."); break; }
        }
    }
    public static bool Harmful(Status s) => s is not (Status.None or Status.Mending or Status.Veiled or Status.Sheltered or Status.Eager);
    bool CanAfflict(Fighter d, Status st) { if (!d.Alive || d.Has(st) && st != Status.Chilled || st == Status.Chilled && d.Has(Status.Frozen) || st is Status.None or Status.Slowed) return false; bool harm = Harmful(st); if (harm && (d.Trait == "steadylight" || d.Has(Status.Sheltered))) return false; bool Of(Element e) => d.Sp.Primary == e || d.Sp.Secondary == e; return !(st == Status.Scorched && Of(Element.Fire) || st is Status.Chilled or Status.Frozen && Of(Element.Ice) || st == Status.Blighted && Of(Element.Venom) || st == Status.Dazed && Of(Element.Mind)); }
    void Afflict(Fighter d, Status st, int turns, Fighter by)
    {
        string who = Name(Side(d), d); if (!CanAfflict(d, st)) { if (Harmful(st) && d.Trait == "steadylight") Trait(d, $"{who}'s Steady Light won't dim."); return; }
        if (st == Status.Chilled && d.Has(Status.Chilled)) { d.Conds.RemoveAll(c => c.Status == Status.Chilled); st = Status.Frozen; }
        if (st is Status.Scorched) d.Conds.RemoveAll(c => c.Status is Status.Chilled or Status.Frozen); if (st is Status.Chilled or Status.Frozen) d.Conds.RemoveAll(c => c.Status == Status.Scorched); if (st == Status.Weary && d.Conds.RemoveAll(c => c.Status == Status.Eager) > 0 || st == Status.Eager && d.Conds.RemoveAll(c => c.Status == Status.Weary) > 0) { Emit(EventKind.StatusEnd, d, $"{who} feels like itself again.", st: st); return; }
        while (d.Conds.Count >= BattleRules.MaxConditions) d.Conds.RemoveAt(0); d.Conds.Add(new Condition { Status = st, Turns = turns }); Emit(EventKind.Status, d, st switch { Status.Mending => $"{who} begins to mend.", Status.Veiled => $"{who} slips behind a veil.", Status.Sheltered => $"{who} is sheltered from harm.", Status.Eager => $"{who} is eager to go!", Status.Fading => $"{who} is fading. {turns} turns left!", Status.Frozen => $"{who} is frozen solid!", _ => $"{who} is {st.ToString().ToLowerInvariant()}!" }, turns, st: st);
    }
    void Shift(Fighter d, Stat stat, int by)
    {
        int was = d.Steps[(int)stat], n = Math.Clamp(was + by, -BattleRules.MaxStep, BattleRules.MaxStep); d.Steps[(int)stat] = n; string who = Name(Side(d), d); int got = n - was; Emit(EventKind.StatChange, d, got == 0 ? $"{who}'s {stat} won't go any {(by > 0 ? "higher" : "lower")}." : $"{who}'s {stat} {(by > 0 ? by > 1 ? "rises sharply" : "rises" : by < -1 ? "falls sharply" : "falls")}.", got, stat: stat);
    }
    void Heal(Fighter d, int n, string text) { int b = d.Hp; d.Hp = Math.Min(d.Max, b + Math.Max(1, n)); Emit(EventKind.Heal, d, text, d.Hp - b); }
    void Faint(Fighter d) { if (d.Hp > 0 || d.Gone || Slot(d) < 0) return; d.Conds.Clear(); d.MustRest = false; Emit(EventKind.Faint, d, $"{Name(Side(d), d)} is worn out."); Judge(); }
    bool Flee() { tries++; float mine = Out().Where(f => Side(f) == 0).Min(Speed), theirs = Out().Where(f => Side(f) == 1).Max(Speed); if (mine >= theirs || rng.Percent(50 + 25 * tries)) { End(2, "You slip away."); return true; } Emit(EventKind.Text, 0, 0, "You can't get clear yet!"); return false; }

    // --- Lanterns ---
    Moment Now(Fighter w) => new(Turn, Night, Known.Contains(w.K.Species), w.Sp, w.K.Level, teams[0].Max(f => f.K.Level));
    float Pull(Fighter w, string key) => Lanterns.Pull(w.Hp, w.Max, key, Now(w), w.Conds.Select(c => c.Status));
    /// <summary>The chance that this lantern, thrown next turn, would win over the wild kith at a spot (2 or 3).</summary>
    public float Chance(string key, int target) { if (Foe(0, target) is not { } w) return 0; Turn++; float p = Lanterns.Chance(Pull(w, key), Known.Count); Turn--; return p; }
    void Throw(int s, BattleAction a)
    {
        var w = Foe(s, a.Target); if (w is null) return; float pull = Pull(w, a.Item), hold = Lanterns.Holds(pull); bool bright = pull < 255 && rng.Float() < Lanterns.Bright(pull, Known.Count); int slot = Slot(w); string who = Name(1, w), light = Lanterns.Get(a.Item).Name;
        Emit(EventKind.Throw, 1, slot, bright ? $"You toss a {light}. It burns extra bright!" : $"You toss {(light[0] is 'E' ? "an" : "a")} {light}.", move: a.Item, crit: bright);
        int need = bright ? 1 : 4, held = 0; while (held < need && (pull >= 255 || rng.Float() < hold)) held++; int shows = Math.Min(3, bright ? 1 : held); for (int i = 1; i <= shows; i++) Emit(EventKind.Flicker, 1, slot, i switch { 1 => "The light flickers...", 2 => "...and flickers...", _ => "...and flickers..." }, i, a.Item);
        if (held < need) { Emit(EventKind.BreakFree, 1, slot, shows switch { 0 => $"{who} won't have it!", 1 => $"{who} steps back out!", 2 => $"{who} almost stayed!", _ => "So close! The light goes out." }, shows, a.Item); return; }
        w.K.Lantern = a.Item; w.K.Status = Status.None; w.K.Hp = w.Hp; Caught.Add(w.K); Emit(EventKind.Bonded, 1, slot, $"{KithFactory.DisplayName(w.K)} wants to travel with you!", move: a.Item); w.Gone = true;
    }

    // --- The end of a turn ---
    void EndTurn()
    {
        foreach (var f in Order())
        {
            if (Over) return; if (!f.Alive) continue; string who = Name(Side(f), f);
            foreach (var c in f.Conds.ToList())
            {
                if (!f.Alive) break; int n = c.Status switch { Status.Scorched => Math.Max(1, f.Max / 16), Status.Blighted => Math.Max(1, f.Max / 8), _ => 0 }; if (n > 0) { f.Hp = Math.Max(0, f.Hp - n); Emit(EventKind.Damage, f, $"{who} is hurt by the {(c.Status == Status.Scorched ? "scorch" : "blight")}.", n, st: c.Status); Faint(f); }
                if (c.Status == Status.Mending && f.Alive && f.Hp < f.Max) Heal(f, f.Max / 10, $"{who} mends a little."); if (!f.Alive) break;
                if (--c.Turns <= 0) { f.Conds.Remove(c); if (c.Status == Status.Fading) { f.Hp = 0; Emit(EventKind.Damage, f, $"{who} fades away.", 0, st: Status.Fading); Faint(f); } else Emit(EventKind.StatusEnd, f, c.Status is Status.Chilled or Status.Veiled ? "" : $"{who} is no longer {c.Status.ToString().ToLowerInvariant()}.", st: c.Status); }
            }
            if (!f.Alive) continue; if (f.Trait == "lampeater" && f.Hp < f.Max && Out().Any(d => Side(d) != Side(f) && d.Conds.Any(c => Harmful(c.Status)))) { Trait(f, $"{who} feeds on the glow."); Heal(f, f.Max / 14, ""); }
        }
        if (Over) return; foreach (var t in teams) foreach (var f in t) if (f.Alive) { f.Sta = Math.Min(f.MaxSta, f.Sta + (int)MathF.Ceiling(f.MaxSta * .05f) + 1); if (Slot(f) >= 0 && f.Entered < Turn) foreach (var k in f.Hold.Keys.ToList()) if (f.Hold[k] > 0) f.Hold[k]--; }
        for (int s = 0; s < 2; s++) for (int i = 0; i < 2; i++) if (At(s, i) is not null) Emit(EventKind.TurnEnd, s, i);
        if (Duel && Turn >= BattleRules.DuelTurns) { float Score(int s) => teams[s].Count(f => f.Alive) * 1000 + teams[s].Sum(f => 100f * f.Hp / f.Max); float a = Score(0), b = Score(1); End(a > b + .01f ? 0 : b > a + .01f ? 1 : 2, "Time! The stronger team is still standing."); } else if (Turn >= BattleRules.MaxTurns) End(2, "Both sides call it a draw.");
    }
    /// <summary>Whoever is still standing when the other side runs out has won, so the order things happen in matters.</summary>
    void Judge() { if (Over) return; bool l0 = teams[0].All(f => !f.Alive), l1 = teams[1].All(f => !f.Alive); if (l1) End(Caught.Count > 0 ? 3 : 0, ""); else if (l0) End(1, ""); }
    void End(int result, string text) { if (Over) return; Over = true; Result = result; Emit(EventKind.End, result == 1 ? 1 : 0, 0, text, result: result); }
    List<BattleEvent> Finish()
    {
        if (!Over) for (int s = 0; s < 2; s++) for (int i = 0; i < 2; i++) if (NeedsSwap(s, i)) Emit(EventKind.NeedSwap, s, i); foreach (var t in teams) foreach (var f in t) { f.K.Hp = f.Hp; f.K.Status = Status.None; } return ev;
    }

    // --- Opponents ---
    /// <summary>What this side would do: one action for each spot, null where none is needed.</summary>
    public BattleAction?[] ChooseAi(int s)
    {
        var r = new BattleAction?[2]; if (Over) return r; if (NeedsSwap(0) || NeedsSwap(1)) { var used = new List<int>(); for (int i = 0; i < 2; i++) if (NeedsSwap(s, i)) { int to = BestIn(s, used); if (to >= 0) { used.Add(to); r[i] = new BattleAction { Type = ActionType.Swap, Index = to }; } } return r; }
        bool smart = !wild || s == 0 || teams[s].Any(f => f.K.Elder); var opts = new List<(BattleAction A, Move? M)>[2]; for (int i = 0; i < 2; i++) opts[i] = At(s, i) is { } f ? Options(s, i, f, smart) : [];
        if (!smart) { for (int i = 0; i < 2; i++) if (opts[i].Count > 0) { float total = opts[i].Sum(o => Whim(At(s, i)!, o.M, o.A)); float roll = rng.Float() * total; foreach (var o in opts[i]) { roll -= Whim(At(s, i)!, o.M, o.A); if (roll <= 0) { r[i] = o.A; break; } } r[i] ??= opts[i][^1].A; } return r; }
        float top = float.MinValue; foreach (var x in opts[0].DefaultIfEmpty()) foreach (var y in opts[1].DefaultIfEmpty())
        {
            if (x.A is { Type: ActionType.Swap } p && y.A is { Type: ActionType.Swap } q && p.Index == q.Index) continue; var hurt = new Dictionary<Fighter, float>(); float sc = 0; if (x.A is not null) sc += Worth(s, 0, x.A, x.M, hurt); if (y.A is not null) sc += Worth(s, 1, y.A, y.M, hurt); foreach (var (d, n) in hurt) sc += (Side(d) == s ? -1.2f : 1) * (MathF.Min(n, d.Hp) / d.Max * 100 + (n >= d.Hp ? 55 : 0)); sc *= .93f + rng.Float() * .14f; if (sc > top) { top = sc; r[0] = x.A; r[1] = y.A; }
        }
        return r;
    }
    List<(BattleAction, Move?)> Options(int s, int slot, Fighter f, bool smart)
    {
        var l = new List<(BattleAction, Move?)> { (new BattleAction { Type = ActionType.Rest }, null) }; if (!f.MustRest && !f.Has(Status.Frozen) && !f.Has(Status.Dazed)) for (int i = 0; i < f.K.Moves.Count; i++) { var m = GameData.GetMove(f.K.Moves[i]); if (f.Hold.GetValueOrDefault(m.Key) > 0) continue; var t = Targets(s, slot, m); if (t.Count == 0) continue; if (Picks(m)) { foreach (int x in t) if (x >= 2) l.Add((new BattleAction { Type = ActionType.Move, Index = i, Target = x }, m)); } else l.Add((new BattleAction { Type = ActionType.Move, Index = i, Target = t[0] }, m)); }
        // A poor matchup is worth leaving, but not over and over.
        if (smart && Bench(s) > 0 && !f.Has(Status.Rooted) && Turn - f.Entered >= 2 && f.Hp > f.Max * .3f) { int to = BestIn(s, []); if (to >= 0) l.Add((new BattleAction { Type = ActionType.Swap, Index = to }, null)); } return l;
    }
    /// <summary>Wild kith mostly do what comes naturally.</summary>
    float Whim(Fighter f, Move? m, BattleAction a) { if (m is null) return a.Type != ActionType.Rest ? 0 : f.Sta < f.MaxSta * .25f ? 3 : f.Sta < f.MaxSta * .5f ? .5f : .05f; float w = m.Kind == MoveKind.Support ? .7f : 1.5f; return Cost(f, m) > f.Sta ? w * .12f : w; }
    float Worth(int s, int slot, BattleAction a, Move? m, Dictionary<Fighter, float> hurt)
    {
        var f = At(s, slot)!; if (a.Type == ActionType.Rest) return f.MustRest ? 0 : f.Sta < f.MaxSta * .3f ? 26 : 2; if (a.Type == ActionType.Swap) { float now = Match(s, f), then = Match(s, teams[s][a.Index]); return then > now * 1.6f ? 24 + MathF.Min(20, 8 * then / now) : -30; }
        float sc = 0; int cost = Cost(f, m!); if (cost > f.Sta) { float strain = (cost - f.Sta) * StrainPerPoint(f.K.Level); sc -= 26 + 90 * strain / Math.Max(1, f.Hp); if (strain >= f.Hp) sc -= 80; } else sc -= 5f * cost / f.MaxSta; var join = Joined(f, m!); var at = Picks(m!) ? new List<Fighter> { Foe(s, a.Target)! } : Targets(s, slot, m!).Select(t => Spot(s, t)!).ToList();
        foreach (var d in at) { int n = d.Has(Status.Veiled) ? 0 : Hit(f, d, m!); if (n > 0) hurt[d] = hurt.GetValueOrDefault(d) + n; foreach (var e in m!.Effects.Concat(join?.Extra ?? [])) if (e.On == EffectOn.Target) sc += Value(d, e, Side(d) == s, n); } foreach (var e in m!.Effects.Concat(join?.Extra ?? [])) if (e.On is EffectOn.User or EffectOn.OwnSide) sc += Value(f, e, true, 0); else if (e.On == EffectOn.Ally && Partner(f) is { } p) sc += Value(p, e, true, 0); return sc;
    }
    float Value(Fighter d, Effect e, bool friend, int also)
    {
        float left = Math.Max(0, d.Hp - also) / (float)d.Max; if (left <= 0) return 0; float v = e.Kind switch
        {
            EffectKind.Heal => friend ? MathF.Min(1 - d.Hp / (float)d.Max, e.Value / 100f) * 85 : 0, EffectKind.Cleanse => friend && d.Conds.Any(c => Harmful(c.Status)) ? 18 : 0, EffectKind.Stamina => friend ? MathF.Min(1 - d.Sta / (float)d.MaxSta, e.Value / 100f) * 50 : -e.Value * .4f, EffectKind.Drain => (1 - d.Hp / (float)d.Max) * 14, EffectKind.Recoil => -10, EffectKind.Ready => d.Hold.Values.Any(h => h > 0) ? 10 : 0,
            EffectKind.Shift => (friend ? 1 : -1) * e.Value * (Math.Abs(d.Steps[(int)e.Stat]) >= 2 ? 3 : 11) * left, EffectKind.Afflict => !CanAfflict(d, e.Status) ? 0 : (Harmful(e.Status) != friend ? 1 : -1) * left * e.Status switch { Status.Blighted => 11f * e.Value, Status.Scorched => 9f * e.Value, Status.Dazed => 30, Status.Chilled => d.Has(Status.Chilled) ? 34 : 9, Status.Frozen => 34, Status.Weary => 14, Status.Fading => 30, Status.Mending => (1 - left) * 30 + 5, Status.Eager => 15, Status.Veiled => 20, Status.Sheltered => 8, _ => 7 }, _ => 0,
        }; return v;
    }
    float Best(Fighter f, Fighter d) { float b = 0; foreach (var k in f.K.Moves) b = MathF.Max(b, Slot(f) >= 0 && Slot(d) >= 0 ? Hit(f, d, GameData.GetMove(k)) : Rough(f, d, GameData.GetMove(k))); return b; }
    float Rough(Fighter f, Fighter d, Move m) { bool phys = m.Kind == MoveKind.Physical; float suit = Suit(f, d, m); return m.Power <= 0 ? 0 : (Floor(f.K.Level) + f.K.Level / 200f * m.Power * KithFactory.GetStat(f.K, phys ? Stat.Might : Stat.Spirit) / KithFactory.GetStat(d.K, phys ? Stat.Ward : Stat.Poise)) * suit * (m.Element == f.Sp.Primary || m.Element == f.Sp.Secondary ? SameElement : 1); }
    float Match(int s, Fighter me) { float x = 0, n = 0; for (int i = 0; i < 2; i++) if (At(1 - s, i) is { } d) { x += (MathF.Min(Best(me, d), d.Hp) / d.Max + .15f) / (MathF.Min(Best(d, me), me.Hp * 1.5f) / Math.Max(1, me.Hp) + .15f); n++; } return n == 0 ? 1 : x / n; }
    int BestIn(int s, List<int> not) { int best = -1; float top = -1; foreach (var f in teams[s]) if (f.Alive && !field[s].Contains(f.Index) && !not.Contains(f.Index)) { float v = Match(s, f); if (v > top) { top = v; best = f.Index; } } return best; }
}
