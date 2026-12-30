namespace Kithlight.Core;

/// <summary>Turn-based battle. Both players choose at once, then Resolve plays the turn out as a list of events.</summary>
public sealed class BattleEngine
{
    sealed class Fighter
    {
        public required Kith K; public int Max, Hp, Focus = BattleRules.StartFocus, StatusTurns, BlightStack, Regen, Offence, Ward, Swift, Trust; public bool Guarding, Seen;
        public Status Status; public bool Alive => Hp > 0;
    }
    readonly Fighter[][] teams = new Fighter[2][]; readonly int[] active = new int[2]; readonly bool wild; Rng rng; List<BattleEvent> ev = new();
    public bool Over { get; private set; } public int Result { get; private set; } = -1; public int Turn { get; private set; }

    public BattleEngine(IList<Kith> a, IList<Kith> b, bool wild, int seed, bool flatLevel50 = false)
    {
        this.wild = wild; rng = new Rng(seed);
        teams[0] = Make(a, flatLevel50); teams[1] = Make(b, flatLevel50);
        for (int s = 0; s < 2; s++) active[s] = Math.Max(0, Array.FindIndex(teams[s], f => f.Alive));
        if (teams.Any(t => t.Length == 0 || !t.Any(f => f.Alive))) { Over = true; Result = 2; }
    }
    static Fighter[] Make(IList<Kith> l, bool flat) => l.Take(BattleRules.MaxTeam).Select(k =>
    {
        if (flat) { k = KithFactory.Clone(k); k.Level = 50; k.Moves = k.Moves.Count > 0 ? k.Moves : KithFactory.DefaultMoves(k.Species, 50); KithFactory.Heal(k); }
        int m = KithFactory.MaxHp(k); return new Fighter { K = k, Max = m, Hp = Math.Clamp(k.Hp, 0, m), Status = k.Status, StatusTurns = k.Status == Status.None ? 0 : 3 };
    }).ToArray();

    Fighter A(int s) => teams[s][active[s]];
    public Kith Active(int side) => A(side).K; public int ActiveIndex(int side) => active[side]; public int TeamSize(int side) => teams[side].Length;
    public Kith Member(int side, int i) => teams[side][i].K; public (int Hp, int Max) MemberHp(int side, int i) => (teams[side][i].Hp, teams[side][i].Max);
    public bool NeedsSwap(int side) => !Over && !A(side).Alive;
    string Name(int s) => s == 1 && wild ? "The wild " + KithFactory.DisplayName(A(s).K) : KithFactory.DisplayName(A(s).K);
    public FighterView View(int s)
    {
        var f = A(s); return new FighterView { Species = f.K.Species, Name = KithFactory.DisplayName(f.K), Level = f.K.Level, Prismatic = f.K.Prismatic, Elder = f.K.Elder, Hp = f.Hp, MaxHp = f.Max,
            Focus = f.Focus, Status = f.Status, Trust = f.Trust, TeamIndex = active[s], TeamAlive = teams[s].Count(x => x.Alive), TeamSize = teams[s].Length };
    }
    void Emit(EventKind k, int s, string text = "", int value = 0, string move = "", float mult = 1f, int result = 0)
        => ev.Add(new BattleEvent { Kind = k, Side = s, Text = text, Value = value, MoveKey = move, Multiplier = mult, Result = result, View = View(s) });

    public List<BattleEvent> Start()
    {
        ev = new(); if (Over) { Emit(EventKind.End, 0, "Nobody here is able to battle.", result: 2); return ev; }
        A(0).Seen = A(1).Seen = true;
        Emit(EventKind.Switch, 1, wild ? $"A wild {KithFactory.DisplayName(A(1).K)} looks up!" : $"{KithFactory.DisplayName(A(1).K)} steps forward!");
        Emit(EventKind.Switch, 0, $"Go on, {KithFactory.DisplayName(A(0).K)}!"); return ev;
    }

    public bool IsLegal(int s, BattleAction? a, out string reason)
    {
        reason = ""; if (Over) { reason = "The battle is over."; return false; }
        if (a is null || s is < 0 or > 1) { reason = "Choose something to do."; return false; }
        var f = A(s);
        if (!f.Alive && a.Type != ActionType.Swap) { reason = "Choose who steps in next."; return false; }
        switch (a.Type)
        {
            case ActionType.Move:
                if (a.Index < 0 || a.Index >= f.K.Moves.Count) { reason = "No move there."; return false; }
                if (GameData.GetMove(f.K.Moves[a.Index]).Cost > f.Focus) { reason = "Not enough focus."; return false; }
                return true;
            case ActionType.Swap:
                if (a.Index < 0 || a.Index >= teams[s].Length) { reason = "Nobody there."; return false; }
                if (a.Index == active[s]) { reason = "Already out here."; return false; }
                if (!teams[s][a.Index].Alive) { reason = "Too tired to battle."; return false; }
                return true;
            case ActionType.Kindle:
                if (!wild || s != 0) { reason = "That kith already has a Keeper."; return false; }
                if (A(1).K.Elder) { reason = "An Elder belongs to its land."; return false; }
                return true;
            case ActionType.Item:
                if (!wild && FlatItemsOff) { reason = "No items in a duel."; return false; }
                if (a.Item == "salve") { if (f.Hp >= f.Max) { reason = "Vigor is already full."; return false; } return true; }
                if (a.Item == "tonic") return true;
                if (a.Item == "starbell") { if (teams[s].All(x => x.Alive)) { reason = "Nobody needs waking."; return false; } return true; }
                reason = "No such item."; return false;
            case ActionType.Flee: if (!wild) { reason = "You can't walk away from this one."; return false; } return true;
            case ActionType.Guard: return true;
        }
        reason = "Can't do that."; return false;
    }
    /// <summary>Set for player duels: nobody may use items.</summary>
    public bool FlatItemsOff { get; init; }

    public List<BattleEvent> Resolve(BattleAction? a, BattleAction? b)
    {
        ev = new(); if (Over) return ev;
        var act = new[] { a, b };
        if (NeedsSwap(0) || NeedsSwap(1))
        {
            for (int s = 0; s < 2; s++) if (NeedsSwap(s))
                { int to = act[s] is { Type: ActionType.Swap } x && IsLegal(s, x, out _) ? x.Index : Array.FindIndex(teams[s], f => f.Alive); SwapTo(s, to); }
            return Finish();
        }
        Turn++;
        for (int s = 0; s < 2; s++) { if (!IsLegal(s, act[s], out _)) act[s] = new BattleAction { Type = ActionType.Guard }; A(s).Guarding = false; }
        // Moves are paid for as they are chosen, so losing focus mid-turn can never cancel one.
        for (int s = 0; s < 2; s++) if (act[s]!.Type == ActionType.Move) A(s).Focus -= GameData.GetMove(A(s).K.Moves[act[s]!.Index]).Cost;
        int Prio(BattleAction x, int s) => x.Type switch { ActionType.Flee => 9, ActionType.Guard => 8, ActionType.Swap => 7, ActionType.Item => 6, ActionType.Kindle => 5, _ => GameData.GetMove(A(s).K.Moves[x.Index]).Priority };
        int p0 = Prio(act[0]!, 0), p1 = Prio(act[1]!, 1), v0 = Speed(0), v1 = Speed(1);
        int first = p0 != p1 ? (p0 > p1 ? 0 : 1) : v0 != v1 ? (v0 > v1 ? 0 : 1) : rng.Int(2);
        foreach (int s in new[] { first, 1 - first }) { if (Over) break; if (A(s).Alive) Act(s, act[s]!); }
        if (!Over) for (int i = 0; i < 2; i++) EndTurn(i == 0 ? first : 1 - first);
        return Finish();
    }
    int Speed(int s) => (int)(KithFactory.GetStat(A(s).K, Stat.Swift) * Stage(A(s).Swift) * (A(s).Status == Status.Slowed ? .6f : 1f));
    static float Stage(int n) => n >= 0 ? 1f + .25f * n : 1f / (1f - .25f * n);

    void SwapTo(int s, int to)
    {
        if (to < 0) return; var old = A(s); old.Offence = old.Ward = old.Swift = old.Regen = 0; old.Guarding = false;
        active[s] = to; A(s).Focus = Math.Max(A(s).Focus, BattleRules.StartFocus); Emit(EventKind.Switch, s, s == 0 ? $"Your turn, {KithFactory.DisplayName(A(s).K)}!" : $"{KithFactory.DisplayName(A(s).K)} steps in.");
    }

    void Act(int s, BattleAction a)
    {
        var f = A(s); int o = 1 - s;
        switch (a.Type)
        {
            case ActionType.Guard: f.Guarding = true; f.Focus = Math.Min(BattleRules.MaxFocus, f.Focus + 1); Emit(EventKind.Guard, s, $"{Name(s)} braces and gathers focus."); return;
            case ActionType.Swap: SwapTo(s, a.Index); return;
            case ActionType.Item:
                if (a.Item == "salve") Heal(s, f.Max / 2, $"The salve soothes {Name(s)}.");
                else if (a.Item == "tonic") { f.Status = Status.None; f.Focus = Math.Min(BattleRules.MaxFocus, f.Focus + 2); Emit(EventKind.Status, s, $"{Name(s)} feels bright and clear."); }
                else { var t = teams[s].First(x => !x.Alive); t.Hp = Math.Max(1, t.Max / 2); t.Status = Status.None; Emit(EventKind.Text, s, $"The starbell rings, and {KithFactory.DisplayName(t.K)} wakes up."); }
                return;
            case ActionType.Kindle:
                {
                    var w = A(1); int gain = Math.Max(3, (int)(KindlePreview() * (.8f + rng.Float() * .45f))); w.Trust = Math.Min(100, w.Trust + gain);
                    Emit(EventKind.Trust, 1, gain >= 30 ? $"{Name(1)} steps into the lantern light!" : gain >= 15 ? $"{Name(1)} leans closer to the light." : $"{Name(1)} eyes the lantern, unsure.", gain);
                    if (w.Trust >= 100) { Over = true; Result = 3; Emit(EventKind.Bonded, 1, $"{KithFactory.DisplayName(w.K)} wants to travel with you!"); Emit(EventKind.End, 1, "", result: 3); }
                    return;
                }
            case ActionType.Flee:
                if (s == 1 || Speed(0) >= Speed(1) || rng.Percent(70)) { Over = true; Result = 2; Emit(EventKind.End, s, s == 0 ? "You slip away." : $"{Name(1)} wanders off.", result: 2); }
                else Emit(EventKind.Text, 0, "You can't get clear yet!"); return;
        }
        if (f.Status == Status.Dazed && rng.Percent(25)) { Emit(EventKind.Miss, s, $"{Name(s)} is too dazed to move."); return; }
        var m = GameData.GetMove(f.K.Moves[a.Index]); Emit(EventKind.Use, s, $"{Name(s)} uses {m.Name}!", move: m.Key);
        var d = A(o);
        if (m.Kind != MoveKind.Support)
        {
            if (!rng.Percent(m.Accuracy)) { Emit(EventKind.Miss, o, "It misses!"); return; }
            var sp = GameData.GetSpecies(f.K.Species); float mult = GameData.Multiplier(m.Element, GameData.GetSpecies(d.K.Species));
            float atk = KithFactory.GetStat(f.K, m.Kind == MoveKind.Physical ? Stat.Might : Stat.Spirit) * Stage(f.Offence);
            float ward = KithFactory.GetStat(d.K, Stat.Ward), def = (m.Kind == MoveKind.Physical ? ward : (ward + KithFactory.GetStat(d.K, Stat.Spirit)) * .5f) * Stage(d.Ward);
            float dmg = ((.4f * f.K.Level + 2) * m.Power * atk / def / 50f + 2.8f) * mult * (m.Element != Element.None && (m.Element == sp.Primary || m.Element == sp.Secondary) ? 1.25f : 1f) * (.9f + rng.Float() * .2f);
            if (f.Status == Status.Scorched && m.Kind == MoveKind.Physical) dmg *= .85f;
            if (d.Guarding) dmg *= .5f;
            if (wild && s == 1 && !f.K.Elder) dmg *= .8f; // wild kith hold back a little
            int n = Math.Max(1, (int)dmg); d.Hp = Math.Max(0, d.Hp - n);
            Emit(EventKind.Damage, o, mult > 1.1f ? "It hits a weak spot!" : mult < .9f ? "It barely shows." : "", n, m.Key, mult);
            if (m.Effect == MoveEffect.Recoil) { int r = Math.Max(1, (int)(Math.Min(n, d.Max) * m.EffectValue)); f.Hp = Math.Max(0, f.Hp - r); Emit(EventKind.Damage, s, $"{Name(s)} is hurt by the effort.", r); }
            CheckFaint(o); CheckFaint(s); if (Over || !d.Alive) return;
        }
        if (m.Effect is MoveEffect.None or MoveEffect.Recoil || !rng.Percent(m.EffectChance)) return;
        switch (m.Effect)
        {
            case MoveEffect.Scorch: Afflict(o, Status.Scorched, "is scorched!"); break;
            case MoveEffect.Blight: Afflict(o, Status.Blighted, "is blighted!"); break;
            case MoveEffect.Slow: Afflict(o, Status.Slowed, "is slowed!"); break;
            case MoveEffect.Chill: Afflict(o, Status.Chilled, "is chilled!"); break;
            case MoveEffect.Daze: Afflict(o, Status.Dazed, "is dazed!"); break;
            case MoveEffect.HealSelf: Heal(s, (int)(f.Max * m.EffectValue), $"{Name(s)} recovers."); break;
            case MoveEffect.Cleanse: f.Status = Status.None; Heal(s, (int)(f.Max * m.EffectValue), $"{Name(s)} glows with new life."); break;
            case MoveEffect.Regen: f.Regen = 4; Emit(EventKind.Text, s, $"{Name(s)} puts down roots."); break;
            case MoveEffect.StealFocus: if (d.Focus > 0) { d.Focus--; f.Focus = Math.Min(BattleRules.MaxFocus, f.Focus + 1); Emit(EventKind.Focus, o, $"{Name(o)} loses focus.", -1); Emit(EventKind.Focus, s, "", 1); } break;
            case MoveEffect.GainFocus: f.Focus = Math.Min(BattleRules.MaxFocus, f.Focus + (int)m.EffectValue); Emit(EventKind.Focus, s, $"{Name(s)} gathers focus.", (int)m.EffectValue); break;
            case MoveEffect.RaiseOffence: Shift(ref f.Offence, (int)m.EffectValue, s, "Might and Spirit"); break;
            case MoveEffect.RaiseWard: Shift(ref f.Ward, (int)m.EffectValue, s, "Ward"); break;
            case MoveEffect.RaiseSwift: Shift(ref f.Swift, (int)m.EffectValue, s, "Swift"); break;
            case MoveEffect.LowerOffence: Shift(ref d.Offence, -(int)m.EffectValue, o, "Might and Spirit"); break;
            case MoveEffect.LowerWardSwift: Shift(ref d.Ward, -(int)m.EffectValue, o, "Ward and Swift"); d.Swift = Math.Clamp(d.Swift - (int)m.EffectValue, -3, 3); break;
        }
    }
    void Shift(ref int v, int by, int s, string what)
    {
        int n = Math.Clamp(v + by, -3, 3); bool same = n == v; v = n;
        Emit(EventKind.StatChange, s, same ? $"{Name(s)}'s {what} won't change any further." : $"{Name(s)}'s {what} {(by > 0 ? by > 1 ? "rises sharply" : "rises" : "falls")}.", by);
    }
    void Afflict(int s, Status st, string text) { var f = A(s); if (f.Status != Status.None) return; f.Status = st; f.StatusTurns = 4; f.BlightStack = 0; Emit(EventKind.Status, s, $"{Name(s)} {text}"); }
    void Heal(int s, int n, string text) { var f = A(s); int b = f.Hp; f.Hp = Math.Min(f.Max, f.Hp + Math.Max(1, n)); Emit(EventKind.Heal, s, text, f.Hp - b); }
    void CheckFaint(int s)
    {
        if (A(s).Alive || Over || (ev.Count > 0 && ev[^1].Kind == EventKind.Faint && ev[^1].Side == s)) return;
        A(s).Status = Status.None; Emit(EventKind.Faint, s, $"{Name(s)} is worn out.");
    }
    void EndTurn(int s)
    {
        var f = A(s); if (Over || !f.Alive) return;
        if (f.Status is Status.Scorched or Status.Blighted)
        {
            int n = Math.Max(1, f.Status == Status.Scorched ? f.Max * 6 / 100 : f.Max * (3 + 2 * f.BlightStack++) / 100); f.Hp = Math.Max(0, f.Hp - n);
            Emit(EventKind.Damage, s, $"{Name(s)} is hurt by the {(f.Status == Status.Scorched ? "scorch" : "blight")}.", n); CheckFaint(s); if (!f.Alive) return;
        }
        if (f.Regen > 0) { f.Regen--; if (f.Hp < f.Max) Heal(s, f.Max / 10, ""); }
        f.Focus = Math.Min(BattleRules.MaxFocus, f.Focus + BattleRules.FocusPerTurn - (f.Status == Status.Chilled ? 1 : 0)); Emit(EventKind.Focus, s);
        if (f.Status != Status.None && --f.StatusTurns <= 0) { f.Status = Status.None; Emit(EventKind.Status, s, $"{Name(s)} shakes it off."); }
    }
    List<BattleEvent> Finish()
    {
        if (!Over)
        {
            bool l0 = teams[0].All(f => !f.Alive), l1 = teams[1].All(f => !f.Alive);
            if (!l0 && !l1 && Turn >= 200) { Over = true; Result = 2; Emit(EventKind.End, 0, "Both sides call it a draw.", result: 2); }
            else if (l0 || l1) { Over = true; Result = l0 && l1 ? 2 : l0 ? 1 : 0; Emit(EventKind.End, Result == 1 ? 1 : 0, "", result: Result); }
            else for (int s = 0; s < 2; s++) if (NeedsSwap(s)) Emit(EventKind.NeedSwap, s);
        }
        foreach (var t in teams) foreach (var f in t) { f.K.Hp = f.Hp; f.K.Status = f.Status; }
        return ev;
    }

    /// <summary>Average trust the next Kindle would add.</summary>
    public float KindlePreview()
    {
        var w = A(1); var sp = GameData.GetSpecies(w.K.Species); float hurt = 1f - (float)w.Hp / w.Max, diff = Math.Clamp(1f + (A(0).K.Level - w.K.Level) * .02f, .6f, 1.25f);
        return sp.TrustBase * (1f + 1.9f * hurt) * (w.Status != Status.None ? 1.3f : 1f) * diff;
    }

    public BattleAction ChooseAi(int s)
    {
        if (NeedsSwap(s)) return new BattleAction { Type = ActionType.Swap, Index = BestSwap(s) };
        var f = A(s); var d = A(1 - s); bool smart = !wild || f.K.Elder; var best = new BattleAction { Type = ActionType.Guard }; float bestScore = f.Focus <= 1 ? 22 : 6;
        for (int i = 0; i < f.K.Moves.Count; i++)
        {
            var m = GameData.GetMove(f.K.Moves[i]); if (m.Cost > f.Focus) continue; float sc;
            if (m.Kind == MoveKind.Support)
                sc = m.Effect switch
                {
                    MoveEffect.HealSelf or MoveEffect.Cleanse or MoveEffect.Regen => f.Regen > 0 ? 0 : f.Hp < f.Max * .5f ? 85 : f.Hp < f.Max * .75f ? 30 : 0,
                    MoveEffect.GainFocus => f.Focus <= 2 ? 34 : 0, MoveEffect.RaiseOffence => f.Offence < 2 && f.Hp > f.Max * .6f ? 48 : 0,
                    MoveEffect.RaiseWard => f.Ward < 2 && f.Hp > f.Max * .6f ? 40 : 0, MoveEffect.RaiseSwift => f.Swift < 2 && Speed(s) < Speed(1 - s) ? 40 : 0, _ => d.Offence > -1 && d.Ward > -1 ? 38 : 0,
                };
            else sc = m.Power * m.Accuracy / 100f * GameData.Multiplier(m.Element, GameData.GetSpecies(d.K.Species)) * (GameData.GetSpecies(f.K.Species).Primary == m.Element ? 1.25f : 1f);
            sc *= smart ? .85f + rng.Float() * .3f : .4f + rng.Float() * .9f;
            if (sc > bestScore) { bestScore = sc; best = new BattleAction { Type = ActionType.Move, Index = i }; }
        }
        return best;
    }
    int BestSwap(int s)
    {
        int best = -1; float bs = -1; var foe = GameData.GetSpecies(A(1 - s).K.Species);
        for (int i = 0; i < teams[s].Length; i++) if (teams[s][i].Alive) { var sp = GameData.GetSpecies(teams[s][i].K.Species); float v = GameData.Multiplier(sp.Primary, foe) / GameData.Multiplier(foe.Primary, sp); if (v > bs) { bs = v; best = i; } }
        return best;
    }
}
