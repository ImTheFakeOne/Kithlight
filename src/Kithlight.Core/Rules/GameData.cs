namespace Kithlight.Core;

/// <summary>All creatures, moves, elements and temperaments. Add new content here.</summary>
public static class GameData
{
    static readonly Dictionary<int, Expansion> homes = new();
    public static readonly IReadOnlyDictionary<string, Move> Moves = BuildMoves();
    public static readonly IReadOnlyList<Species> AllSpecies = BuildSpecies();
    public static Species GetSpecies(int no) => AllSpecies[Math.Clamp(no, 1, AllSpecies.Count) - 1];
    public static bool SpeciesExists(int no) => no >= 1 && no <= AllSpecies.Count;
    /// <summary>The far land whose zones are the only place this kith is ever met. Realm means anywhere its elements suit.</summary>
    public static Expansion HomeOf(int species) => homes.GetValueOrDefault(species);
    public static Move GetMove(string key) => Moves.TryGetValue(key ?? "", out var m) ? m : Moves["bump"];
    public static (string Name, string Text) GetTrait(Species s) => Traits[s.Trait];

    /// <summary>What each element is strong against. The reverse is a weak hit, as is hitting the same element.</summary>
    static readonly Element[][] Beats =
    [
        [], /* Fire */ [Element.Plant, Element.Ice, Element.Metal], /* Water */ [Element.Fire, Element.Earth], /* Plant */ [Element.Water, Element.Earth, Element.Light], /* Wind */ [Element.Plant, Element.Venom],
        /* Earth */ [Element.Fire, Element.Storm], /* Ice */ [Element.Plant, Element.Wind], /* Shadow */ [Element.Mind, Element.Light], /* Light */ [Element.Shadow, Element.Ice],
        /* Storm */ [Element.Water, Element.Wind, Element.Shadow], /* Metal */ [Element.Ice, Element.Mind], /* Venom */ [Element.Water, Element.Metal], /* Mind */ [Element.Venom, Element.Storm],
    ];
    static float One(Element a, Element d) => a == Element.None || d == Element.None ? 1f
        : Beats[(int)a].Contains(d) ? 2f : a == d || Beats[(int)d].Contains(a) ? .5f : 1f;
    public static float Multiplier(Element attack, Species defender) => One(attack, defender.Primary) * One(attack, defender.Secondary);
    public static IEnumerable<Element> StrongAgainst(Element e) => Beats[(int)e];

    // Temperaments: index = up*4 + n, raising one of five stats and lowering another. 20 in all.
    public static readonly string[] Temperaments =
    [
        "Hearty", "Stolid", "Drowsy", "Cuddly", "Brash", "Headstrong", "Rowdy", "Reckless",
        "Patient", "Guarded", "Stubborn", "Staid", "Dreamy", "Curious", "Wistful", "Solemn",
        "Skittish", "Puckish", "Restless", "Breezy",
    ];
    public static (Stat Up, Stat Down) TemperamentStats(int t)
    {
        t = Math.Clamp(t, 0, 19); int up = t / 4, d = t % 4; if (d >= up) d++;
        return ((Stat)up, (Stat)d);
    }
    public static string TemperamentText(int t) { var (u, d) = TemperamentStats(t); return $"{Temperaments[Math.Clamp(t, 0, 19)]} (+{u} -{d})"; }

    /// <summary>Passive traits: one per family.</summary>
    public static readonly IReadOnlyDictionary<string, (string Name, string Text)> Traits = new Dictionary<string, (string, string)>
    {
        ["hotshell"] = ("Hot Shell", "Once a battle, a foe that hits it with a physical move is Scorched for 2 turns."), ["slipstream"] = ("Slipstream", "Its moves come sooner, by half, on its first full turn after stepping in."),
        ["deeproots"] = ("Deep Roots", "Its own element's moves hit half as hard again below a third of its Vigor."), ["showoff"] = ("Show-off", "Wearing out a foe raises its Might and Spirit."),
        ["immovable"] = ("Immovable", "At full Vigor, no single hit can wear it out."), ["chillair"] = ("Chill Air", "Stepping in lowers the Swift of both foes."),
        ["lampeater"] = ("Lamp Eater", "Recovers a little Vigor each turn while a foe out there has a bad condition."), ["steadylight"] = ("Steady Light", "Can't be given a bad condition."),
        ["thickdown"] = ("Thick Down", "Takes a quarter less from hits on its weak spot."), ["momentum"] = ("Momentum", "Hits a tenth harder for each attack in a row, up to three."),
        ["emberheart"] = ("Fire Heart", "Fire moves can't hurt it. They raise its Might and Spirit instead."), ["shimmer"] = ("Shimmer", "Once a battle, steps in Veiled for 2 turns, so the first attack on it does nothing."), ["threshold"] = ("Threshold", "Foes can't resist its moves."),
        ["snailpace"] = ("In No Hurry", "Resting restores a twelfth of its Vigor too."), ["springy"] = ("Springy", "Takes much less from moves that hit more than one."), ["prickly"] = ("Prickly", "Foes that hit it with a physical move are hurt in return."),
        ["plated"] = ("Plated", "Takes a fifth less from physical moves."), ["sporecoat"] = ("Spore Coat", "Once a battle, a foe that hits it with a physical move is Blighted for 2 turns."), ["foresight"] = ("Foresight", "The first hit it takes after stepping in is halved."),
    };

    // --- Small words for building moves ---
    static Effect Give(Status st, int turns, EffectOn on = EffectOn.Target) => new(EffectKind.Afflict, on, turns, st);
    static Effect Up(Stat s, int by, EffectOn on = EffectOn.User) => new(EffectKind.Shift, on, by, Stat: s);
    static Effect Down(Stat s, int by, EffectOn on = EffectOn.Target) => new(EffectKind.Shift, on, -by, Stat: s);
    static Effect Do(EffectKind k, int value, EffectOn on = EffectOn.User) => new(k, on, value);

    static Dictionary<string, Move> BuildMoves()
    {
        var d = new Dictionary<string, Move>(); const MoveKind P = MoveKind.Physical, M = MoveKind.Mystic, S = MoveKind.Support; const Element N = Element.None;
        void Add(string key, string name, Element e, MoveKind k, int pow, int sta, int hold, string desc, Effect[]? fx = null, Pace pace = Pace.Normal, Aim aim = Aim.Foe, TeamUp? team = null) => d.Add(key, new Move(key, name, e, k, pow, sta, hold, pace, aim, desc, fx ?? [], team));
        Add("bump", "Bump", N, P, 38, 5, 0, "A dependable shove."); Add("hum", "Low Hum", N, M, 38, 5, 0, "A note that rattles the ribs.");
        Add("dart", "Dart In", N, P, 36, 6, 0, "Very quick. Over before they turn round.", pace: Pace.VeryHigh); Add("allin", "All In", N, P, 140, 18, 1, "A huge hit. The user is hurt by a quarter of it.", [Do(EffectKind.Recoil, 25)]);
        Add("cutin", "Cut In", N, P, 36, 8, 1, "Comes sooner than anything, even swaps and items.", pace: Pace.First); Add("share", "Pass the Flask", N, S, 0, 7, 1, "Gives the partner 25% of its stamina back.", [Do(EffectKind.Stamina, 25, EffectOn.Ally)], aim: Aim.Ally);
        Add("glower", "Glower", N, S, 0, 8, 1, "Lowers the Ward and Poise of both foes by 2 steps.", [Down(Stat.Ward, 2), Down(Stat.Poise, 2)], aim: Aim.BothFoes); Add("trip", "Trip Up", N, S, 0, 6, 0, "Lowers a foe's Swift by a lot, 4 steps, and Ward by 2.", [Down(Stat.Swift, 4), Down(Stat.Ward, 2)]);
        Add("breather", "Take a Breather", N, S, 0, 13, 2, "Restores 35% of the user's Vigor.", [Do(EffectKind.Heal, 35)], aim: Aim.Self); Add("breathe", "Slow Breaths", N, S, 0, 5, 2, "Gives back 40% of the user's stamina.", [Do(EffectKind.Stamina, 40)], aim: Aim.Self);
        Add("rally", "All Together Now", N, S, 0, 12, 2, "Raises the Might and Spirit of you both by 2 steps.", [Up(Stat.Might, 2, EffectOn.OwnSide), Up(Stat.Spirit, 2, EffectOn.OwnSide)], aim: Aim.OwnSide); Add("brace", "Dig Your Heels In", N, S, 0, 8, 1, "Comes sooner than anything. Raises Ward and Poise by 2 steps.", [Up(Stat.Ward, 2), Up(Stat.Poise, 2)], Pace.First, Aim.Self);

        // Every element has a light move, a middle one, a heavy one and a way to help. What they cost, how long they take and what they do is where each element's character shows.
        const EffectOn All = EffectOn.OwnSide; const Aim Wide = Aim.BothFoes, Wild = Aim.AllOthers;
        void Two(string id, Element e, string p, string m, int pow, int sta, int hold, string desc, Effect[]? fx = null, Pace pace = Pace.Normal, Aim aim = Aim.Foe) { Add(id + "p", p, e, P, pow, sta, hold, desc, fx, pace, aim); Add(id + "m", m, e, M, pow, sta, hold, desc, fx, pace, aim); }
        void Help(Element e, string id, string name, int sta, int hold, Aim aim, string desc, params Effect[] fx) => Add(id, name, e, S, 0, sta, hold, desc, fx, aim: aim);

        // Fire: hot, and it burns through stamina.
        Two("em1", Element.Fire, "Coal Nip", "Spark Spit", 52, 9, 0, "Hot and hasty. Costs more than most."); Two("em2", Element.Fire, "Cinder Heel", "Scorch Trail", 72, 15, 0, "Scorches for 2 turns.", [Give(Status.Scorched, 2)]);
        Add("em4p", "Kiln Slam", Element.Fire, P, 130, 29, 2, "Crushing, and very costly."); Add("em4m", "Furnace Hymn", Element.Fire, M, 104, 26, 1, "Hits everyone else out there, the user's partner too.", aim: Wild);
        Help(Element.Fire, "ems", "Stoke the Kiln", 9, 1, Aim.Self, "Raises Might and Spirit by a lot: 4 steps each.", Up(Stat.Might, 4), Up(Stat.Spirit, 4)); Help(Element.Fire, "emh", "Share the Embers", 8, 1, Aim.Ally, "Raises the partner's Might and Spirit by 2 steps.", Up(Stat.Might, 2, EffectOn.Ally), Up(Stat.Spirit, 2, EffectOn.Ally));
        // Water: steady, and its great waves reach both foes.
        Two("ti1", Element.Water, "Shell Knock", "Brine Jet", 47, 6, 0, "Steady and easy to keep up."); Two("ti2", Element.Water, "Undertow", "Riptide Reel", 70, 14, 0, "Lowers the foe's Swift by 2 steps.", [Down(Stat.Swift, 2)]);
        Add("ti4p", "Breaker Charge", Element.Water, P, 84, 25, 1, "A great wave. Hits both foes.", aim: Wide); Add("ti4m", "Deepwater Choir", Element.Water, M, 84, 25, 1, "Many voices. Hits both foes.", aim: Wide);
        Help(Element.Water, "tis", "Ebb and Return", 14, 2, Aim.OwnSide, "Restores a quarter of the Vigor of you both.", Do(EffectKind.Heal, 25, All)); Help(Element.Water, "tih", "Rinse Off", 12, 1, Aim.Ally, "Clears bad conditions from the partner, and restores 30% of its Vigor.", Do(EffectKind.Cleanse, 0, EffectOn.Ally), Do(EffectKind.Heal, 30, EffectOn.Ally));
        // Plant: drinks what it needs, and tramples whatever is in the way.
        Two("mo1", Element.Plant, "Thistle Rake", "Spore Dart", 46, 6, 0, "Scratchy. Easy to keep up."); Two("mo2", Element.Plant, "Sapdrinker", "Wilting Sigh", 64, 14, 0, "Heals the user by a third of the damage.", [Do(EffectKind.Drain, 33)]);
        Add("mo4p", "Grove Stampede", Element.Plant, P, 106, 24, 1, "Hits everyone else out there, the user's partner too.", aim: Wild); Add("mo4m", "Wildbloom", Element.Plant, M, 80, 25, 1, "Flowers everywhere. Hits both foes.", aim: Wide);
        Help(Element.Plant, "mos", "Blightseed", 10, 0, Aim.Foe, "Blights a foe for 3 turns.", Give(Status.Blighted, 3)); Help(Element.Plant, "moh", "Bramble Hedge", 9, 1, Wide, "Roots both foes for 2 turns, and lowers their Swift by 2 steps.", Give(Status.Rooted, 2), Down(Stat.Swift, 2));
        // Wind: quick and cheap. It never waits long and never hits hardest.
        Two("ga1", Element.Wind, "Feather Cut", "Whistle Shot", 42, 5, 0, "Light. Comes sooner than most.", pace: Pace.High); Two("ga2", Element.Wind, "Slipwing", "Cross Draft", 62, 12, 0, "Comes sooner than most.", pace: Pace.High);
        Add("ga4p", "Stooping Dive", Element.Wind, P, 102, 23, 0, "A great hit that needs no readying."); Add("ga4m", "Skyrend Aria", Element.Wind, M, 74, 21, 1, "Takes little readying. Hits both foes.", aim: Wide);
        Help(Element.Wind, "gas", "Kite Day", 7, 1, Aim.OwnSide, "Raises the Swift of you both by 2 steps, and gives back 10% of your stamina.", Up(Stat.Swift, 2, All), Do(EffectKind.Stamina, 10, All)); Help(Element.Wind, "gah", "Loose Feathers", 8, 1, Aim.Self, "Leaves the user Veiled for 2 turns: the next attack on it does nothing.", Give(Status.Veiled, 2, EffectOn.User));
        // Earth: slow, and crushing when it arrives.
        Two("fl1", Element.Earth, "Pebble Butt", "Grit Spray", 54, 8, 0, "Plain, heavy and honest."); Two("fl2", Element.Earth, "Rubble Roll", "Tremor Verse", 80, 14, 1, "Comes later than most. Lowers the foe's Ward by 2 steps.", [Down(Stat.Ward, 2)], Pace.Low);
        Add("fl4p", "Monolith Drop", Element.Earth, P, 150, 27, 2, "Nothing hits harder. Always comes last.", pace: Pace.Last); Add("fl4m", "Fault Chant", Element.Earth, M, 96, 25, 2, "Hits both foes. Comes later than most.", pace: Pace.Low, aim: Wide);
        Help(Element.Earth, "fls", "Bedrock Stance", 8, 0, Aim.Self, "Raises Ward by a lot, 4 steps, and Poise by 2.", Up(Stat.Ward, 4), Up(Stat.Poise, 2)); Help(Element.Earth, "flh", "Loose Ground", 8, 1, Wide, "Lowers the Might of both foes by 2 steps.", Down(Stat.Might, 2));
        // Ice: softer hits, and a grip on what the foe may do next.
        Two("fr1", Element.Ice, "Cold Nose", "Rime Breath", 46, 7, 0, "Cold and sharp."); Two("fr2", Element.Ice, "Floe Kick", "Cold Snap", 68, 14, 1, "Chills for 3 turns. A second chill freezes.", [Give(Status.Chilled, 3)]);
        Add("fr4p", "Glacier Heave", Element.Ice, P, 116, 26, 1, "Lowers the foe's Swift by 2 steps.", [Down(Stat.Swift, 2)]); Add("fr4m", "Whiteout Verse", Element.Ice, M, 84, 25, 2, "Hits both foes, and lowers their Swift by 2 steps.", [Down(Stat.Swift, 2)], aim: Wide);
        Help(Element.Ice, "frs", "Killing Frost", 12, 1, Wide, "Chills both foes for 3 turns, and lowers their Swift by 2 steps.", Give(Status.Chilled, 3), Down(Stat.Swift, 2)); Help(Element.Ice, "frh", "Cold Shoulder", 7, 0, Aim.Foe, "Lowers a foe's Might and Spirit by 2 steps.", Down(Stat.Might, 2), Down(Stat.Spirit, 2));
        // Shadow: one foe at a time, and something taken home.
        Two("gl1", Element.Shadow, "Shade Swipe", "Dusk Needle", 47, 7, 0, "Out of nowhere."); Two("gl2", Element.Shadow, "Creeping Dark", "Lightdrinker", 66, 14, 0, "Heals the user by a third of the damage.", [Do(EffectKind.Drain, 33)]);
        Add("gl4p", "Eclipse Maul", Element.Shadow, P, 106, 26, 1, "Heals the user by a third of the damage.", [Do(EffectKind.Drain, 33)]); Add("gl4m", "Last Lantern Out", Element.Shadow, M, 126, 26, 2, "Everything it has, at one foe.");
        Help(Element.Shadow, "gls", "Hollow Stare", 13, 2, Aim.Foe, "Dazes a foe for 3 turns, or until it loses any Vigor.", Give(Status.Dazed, 3)); Help(Element.Shadow, "glh", "Snuffed Candle", 9, 1, Aim.Foe, "Leaves a foe Alone and Weary for 2 turns.", Give(Status.Alone, 2), Give(Status.Weary, 2));
        // Light: takes the edge off others, and looks after its own.
        Two("lu1", Element.Light, "Glint Kick", "Dawn Ray", 48, 7, 0, "Bright and simple."); Two("lu2", Element.Light, "Sunwheel", "Dazzle Arc", 70, 14, 0, "Lowers the foe's Might and Spirit by 2 steps.", [Down(Stat.Might, 2), Down(Stat.Spirit, 2)]);
        Add("lu4p", "Sunspoke", Element.Light, P, 112, 25, 1, "The user mends for 2 turns.", [Give(Status.Mending, 2, EffectOn.User)]); Add("lu4m", "Morning Canticle", Element.Light, M, 72, 24, 1, "Hits both foes, and the user mends for 2 turns.", [Give(Status.Mending, 2, EffectOn.User)], aim: Wide);
        Help(Element.Light, "lus", "Mending Glow", 13, 2, Aim.OwnSide, "Clears bad conditions from you both, and mends for 3 turns.", Do(EffectKind.Cleanse, 0, All), Give(Status.Mending, 3, All)); Help(Element.Light, "luh", "Lend a Glow", 9, 1, Aim.Ally, "Leaves the partner Veiled for 2 turns: the next attack on it does nothing.", Give(Status.Veiled, 2, EffectOn.Ally));
        // Storm: cheap to keep going, dear to stand near.
        Two("st1", Element.Storm, "Static Slap", "Spark Hop", 44, 6, 0, "Costs next to nothing."); Two("st2", Element.Storm, "Thunderheel", "Forked Light", 66, 13, 0, "Leaves the foe Weary for 2 turns.", [Give(Status.Weary, 2)]);
        Add("st4p", "Skyhammer", Element.Storm, P, 110, 24, 0, "A great hit that needs no readying."); Add("st4m", "Thunderhead", Element.Storm, M, 100, 22, 1, "Hits everyone else out there, the user's partner too.", aim: Wild);
        Help(Element.Storm, "sts", "Hair on End", 7, 2, Aim.OwnSide, "Leaves you both Eager for 3 turns, and gives back 10% of your stamina.", Give(Status.Eager, 3, All), Do(EffectKind.Stamina, 10, All)); Help(Element.Storm, "sth", "Blown Fuse", 8, 1, Aim.Foe, "The foe loses some stamina: 30% of its most.", Do(EffectKind.Stamina, -30, EffectOn.Target));
        // Metal: heavy and patient. It opens others up and shuts its own door.
        Two("me1", Element.Metal, "Rivet Rap", "Tin Chime", 54, 8, 0, "Solid. Comes later than most.", pace: Pace.Low); Two("me2", Element.Metal, "Hinge Snap", "Tuning Fork", 80, 15, 1, "Comes later than most. Lowers the foe's Ward and Poise by 2 steps.", [Down(Stat.Ward, 2), Down(Stat.Poise, 2)], Pace.Low);
        Add("me4p", "Anvil Drop", Element.Metal, P, 136, 28, 2, "Crushing. Comes later than most.", pace: Pace.Low); Add("me4m", "Cathedral Bell", Element.Metal, M, 92, 27, 2, "Hits both foes. Comes later than most.", aim: Wide, pace: Pace.Low);
        Help(Element.Metal, "mes", "Bolt the Door", 12, 2, Aim.OwnSide, "Raises the Ward and Poise of you both by 2 steps, and leaves you Sheltered for 2 turns.", Up(Stat.Ward, 2, All), Up(Stat.Poise, 2, All), Give(Status.Sheltered, 2, All)); Help(Element.Metal, "meh", "Tighten Every Bolt", 8, 0, Aim.Self, "Raises Might and Ward by 2 steps.", Up(Stat.Might, 2), Up(Stat.Ward, 2));
        // Venom: soft blows. What comes after them is the trouble.
        Two("ve1", Element.Venom, "Sting Tap", "Bitter Mist", 47, 7, 0, "Unpleasant."); Two("ve2", Element.Venom, "Rot Hook", "Fume Coil", 58, 14, 0, "Blights for 3 turns.", [Give(Status.Blighted, 3)]);
        Add("ve4p", "Bog Swallow", Element.Venom, P, 112, 26, 1, "Roots the foe for 2 turns.", [Give(Status.Rooted, 2)]); Add("ve4m", "Black Kettle", Element.Venom, M, 64, 25, 2, "Hits both foes, and blights them for 2 turns.", [Give(Status.Blighted, 2)], aim: Wide);
        Help(Element.Venom, "ves", "Bad Tea", 12, 1, Aim.Foe, "Leaves a foe Blighted and Weary for 2 turns.", Give(Status.Blighted, 2), Give(Status.Weary, 2)); Help(Element.Venom, "veh", "Lift the Lid", 14, 2, Wide, "Blights both foes for 3 turns.", Give(Status.Blighted, 3));
        // Mind: wins by leaving the foe too tired to answer.
        Two("mi1", Element.Mind, "Nudge Aside", "Stray Thought", 47, 6, 0, "Barely any effort."); Two("mi2", Element.Mind, "Second Guess", "Echo Within", 68, 14, 0, "The foe loses some stamina: 16% of its most.", [Do(EffectKind.Stamina, -16, EffectOn.Target)]);
        Add("mi4p", "Heavy Idea", Element.Mind, P, 114, 26, 1, "The foe loses some stamina: 12% of its most.", [Do(EffectKind.Stamina, -12, EffectOn.Target)]); Add("mi4m", "The Long Pause", Element.Mind, M, 72, 25, 1, "Hits both foes. Each loses some stamina: 10% of its most.", [Do(EffectKind.Stamina, -10, EffectOn.Target)], aim: Wide);
        Help(Element.Mind, "mis", "Clear Head", 8, 0, Aim.OwnSide, "Takes a turn off the holds of you both, and raises Spirit by 2 steps.", Do(EffectKind.Ready, 1, All), Up(Stat.Spirit, 2, All)); Help(Element.Mind, "mih", "Lost Thread", 8, 0, Aim.Foe, "Leaves a foe Unmoored for 2 turns, and lowers its Ward and Poise by 2 steps.", Give(Status.Unmoored, 2), Down(Stat.Ward, 2), Down(Stat.Poise, 2));

        // Signatures, one per family
        void Sig(int n, string name, Element e, MoveKind k, int pow, int sta, int hold, string desc, Effect[]? fx = null, Pace pace = Pace.Normal, Aim aim = Aim.Foe) => Add("x" + n, name, e, k, pow, sta, hold, desc, fx, pace, aim);
        Sig(1, "Open the Vents", Element.Fire, P, 82, 17, 0, "Scorches for 2 turns.", [Give(Status.Scorched, 2)]); Sig(2, "Ribbon Gyre", Element.Water, M, 78, 16, 0, "Raises the user's Swift by 2 steps.", [Up(Stat.Swift, 2)]); Sig(3, "Antler Tangle", Element.Plant, P, 88, 18, 1, "Roots the foe for 2 turns.", [Give(Status.Rooted, 2)]);
        Sig(4, "Squabble", Element.Wind, P, 76, 15, 0, "Comes sooner than most.", pace: Pace.High); Sig(5, "Slow Collapse", Element.Earth, P, 124, 20, 1, "Always comes last.", pace: Pace.Last); Sig(6, "Upward Snow", Element.Ice, M, 86, 18, 1, "Chills for 3 turns.", [Give(Status.Chilled, 3)]);
        Sig(7, "Half Moon", Element.Shadow, M, 80, 16, 0, "Leaves the foe Alone for 2 turns.", [Give(Status.Alone, 2)]); Sig(8, "Ring of Hours", Element.Light, M, 74, 17, 0, "Raises the user's Ward and Poise by 2 steps.", [Up(Stat.Ward, 2), Up(Stat.Poise, 2)]); Sig(9, "Marsh Boom", Element.Water, M, 68, 20, 1, "Heard for miles. Hits both foes.", aim: Aim.BothFoes);
        Sig(10, "Settle the Matter", Element.Earth, P, 98, 20, 0, "No more discussion."); Sig(11, "Campfire Coil", Element.Fire, M, 74, 17, 0, "Heals the user by a third of the damage.", [Do(EffectKind.Drain, 33)]); Sig(12, "Long Night Green", Element.Ice, M, 84, 18, 1, "Lowers the foe's Poise by 2 steps.", [Down(Stat.Poise, 2)]); Sig(13, "Between Two Lights", Element.Light, M, 94, 20, 1, "Raises the user's Spirit by 2 steps.", [Up(Stat.Spirit, 2)]);
        Sig(14, "Harbour Roll", Element.Water, P, 76, 18, 0, "Raises the user's Ward by 2 steps.", [Up(Stat.Ward, 2)]); Sig(15, "Matchstick Leap", Element.Fire, P, 70, 15, 0, "Comes sooner than most.", pace: Pace.High); Sig(16, "Needle Weather", Element.Storm, M, 60, 20, 1, "Hits both foes.", aim: Aim.BothFoes);
        Sig(17, "Shut the Gate", Element.Metal, P, 96, 19, 1, "Comes later than most. Roots the foe for 2 turns.", [Give(Status.Rooted, 2)], pace: Pace.Low); Sig(18, "Midnight Supper", Element.Venom, M, 80, 18, 1, "Blights for 3 turns.", [Give(Status.Blighted, 3)]); Sig(19, "Knowing Look", Element.Mind, M, 78, 17, 0, "Lowers the foe's Might and Spirit by 2 steps.", [Down(Stat.Might, 2), Down(Stat.Spirit, 2)]);
        // Signatures of the far lands
        Sig(20, "Early Spring", Element.Plant, P, 82, 18, 1, "Heals the user by a third of the damage.", [Do(EffectKind.Drain, 33)]); Sig(21, "Noon Through Glass", Element.Light, M, 86, 18, 1, "Scorches for 2 turns.", [Give(Status.Scorched, 2)]); Sig(22, "Sky on the Horns", Element.Storm, P, 90, 19, 1, "Raises the user's Might by 2 steps.", [Up(Stat.Might, 2)]);
        Sig(23, "Eight Handshakes", Element.Water, P, 62, 19, 1, "Hits both foes.", aim: Aim.BothFoes); Sig(24, "Look Both Ways", Element.Mind, M, 62, 19, 1, "Hits both foes, and leaves them Unmoored for 2 turns.", [Give(Status.Unmoored, 2)], aim: Aim.BothFoes); Sig(25, "Ivy Over Iron", Element.Metal, M, 94, 19, 1, "Comes later than most. Lowers the foe's Swift by a lot: 4 steps.", [Down(Stat.Swift, 4)], pace: Pace.Low);
        Sig(26, "Read the Small Print", Element.Venom, M, 66, 19, 2, "Leaves the foe Fading: worn out in 5 turns. Stepping out only pauses it.", [Give(Status.Fading, 5)]); Sig(27, "One Slow Step", Element.Light, P, 124, 20, 1, "Always comes last.", pace: Pace.Last); Sig(28, "The Cold Below", Element.Water, M, 86, 18, 1, "Chills for 3 turns.", [Give(Status.Chilled, 3)]); Sig(29, "Well Met", Element.Ice, M, 86, 18, 1, "Raises the partner's Spirit and Might by 2 steps.", [Up(Stat.Spirit, 2, EffectOn.Ally), Up(Stat.Might, 2, EffectOn.Ally)]);

        // Team-ups are a treat, not the plan: about one move in six, each because the two of them would really do that together. No kith learns more than two, and never two of them close together. The move is a shade weaker alone.
        void Join(string key, Element with, string text, params Effect[] extra) { var m = d[key]; bool wide = m.Aim == Wide; d[key] = m with { Power = m.Power - (wide ? 2 : 4), TeamUp = new(with, wide ? 16 : 30, extra, text) }; }
        Join("em2m", Element.Wind, "The wind fans it. Lowers Ward by 2 steps.", Down(Stat.Ward, 2)); Join("ti2m", Element.Storm, "The water carries a charge. Leaves the foe Weary for 2 turns.", Give(Status.Weary, 2)); Join("mo2m", Element.Water, "Well watered, it takes hold. Roots the foe for 2 turns.", Give(Status.Rooted, 2));
        Join("ga2m", Element.Ice, "A freezing gale. Chills for 2 turns.", Give(Status.Chilled, 2)); Join("fl2p", Element.Fire, "Molten rock. Scorches for 2 turns.", Give(Status.Scorched, 2)); Join("fr2m", Element.Water, "Drenched, then frosted. Lowers Swift by 2 steps.", Down(Stat.Swift, 2));
        Join("lu2m", Element.Metal, "Bright metal throws it back. Lowers Poise by 2 steps.", Down(Stat.Poise, 2)); Join("st2m", Element.Metal, "Metal draws the lightning. Lowers Swift by 2 steps.", Down(Stat.Swift, 2)); Join("me2p", Element.Fire, "Red hot. Scorches for 2 turns.", Give(Status.Scorched, 2));
        Join("ve2m", Element.Fire, "The fumes catch light. Scorches for 2 turns.", Give(Status.Scorched, 2)); Join("mi2m", Element.Mind, "Two minds, one thought. Leaves the foe Weary for 2 turns.", Give(Status.Weary, 2));
        Join("x4", Element.Wind, "Two against one! Lowers Ward by 2 steps.", Down(Stat.Ward, 2)); Join("x6", Element.Light, "It glitters, and nobody can look. Lowers Might and Spirit by 2 steps.", Down(Stat.Might, 2), Down(Stat.Spirit, 2)); Join("x9", Element.Earth, "The ground booms with it. Lowers Ward by 2 steps.", Down(Stat.Ward, 2));
        Join("x10", Element.Storm, "The thunder agrees. Lowers Poise by 2 steps.", Down(Stat.Poise, 2)); Join("x11", Element.Plant, "Plenty to burn. Scorches for 2 turns.", Give(Status.Scorched, 2)); Join("x13", Element.Shadow, "Both lights at once. Raises Swift by 2 steps too.", Up(Stat.Swift, 2));
        Join("x14", Element.Water, "Two waves make a bigger one. Lowers Swift by 2 steps.", Down(Stat.Swift, 2)); Join("x15", Element.Plant, "Dry grass, one spark. Scorches for 2 turns.", Give(Status.Scorched, 2)); Join("x20", Element.Ice, "First the frost, then the thaw. Raises Swift by 2 steps.", Up(Stat.Swift, 2));
        Join("x22", Element.Wind, "The wind brings the storm in. Leaves the foe Weary for 2 turns.", Give(Status.Weary, 2));
        return d;
    }

    static string Id(Element e) => e switch { Element.Fire => "em", Element.Water => "ti", Element.Plant => "mo", Element.Wind => "ga", Element.Earth => "fl", Element.Ice => "fr", Element.Shadow => "gl", Element.Storm => "st", Element.Metal => "me", Element.Venom => "ve", Element.Mind => "mi", _ => "lu" };

    static List<Species> BuildSpecies()
    {
        var l = new List<Species>();
        void Add(string name, Element a, Element b, int stage, int evo, int evoLv, int vig, int mig, int war, int spi, int swi, Rarity r, int trust, float h, Element cover, string trait, string sig, string lore)
        {
            string x = Id(a), y = Id(b == Element.None ? cover : b), z = Id(cover); char k = mig >= spi ? 'p' : 'm';
            var set = new List<(int, string)> { (1, mig >= spi ? "bump" : "hum"), (1, x + "1" + k), (4, swi >= 60 ? "trip" : "glower"), (9, x + "s"), (13, "dart"), (18, x + "2" + k),
                (24, y + "1" + k), (30, sig), (37, y + "2" + k), (45, x + "4" + k), (53, vig + war >= 170 ? "breather" : "allin"), (62, y + "s"), (72, z + "4" + k) };
            // A second way to help, and a few extras for those they suit, all of them well past the first lands.
            set.Add((34, x + "h")); set.Add((41, mig >= spi ? "brace" : "share")); set.Add((49, r == Rarity.Common ? "breathe" : "rally")); if (swi >= 88) set.Add((33, "cutin")); set.Sort((p, q) => p.Item1.CompareTo(q.Item1));
            int sum = vig + mig + war + spi + swi, sta = Math.Clamp(58 + (vig + war - swi) / 6 - Math.Max(0, Math.Max(mig, spi) - 90) / 3, 40, 95), poise = (int)(war * .58f + spi * .48f);
            int rate = Upbringing.CatchRate(name, r), yield = Upbringing.XpYield(sum, stage, evo != 0), from = l.FirstOrDefault(p => p.EvolvesTo == l.Count + 1)?.EvolveLevel ?? 1; var grow = Upbringing.GrowthOf(name);
            l.Add(new Species(l.Count + 1, name, a, b, stage, evo, evoLv, vig, mig, war, spi, swi, sta, poise, r, Math.Max(Math.Max(from > 1 ? Math.Max(from, 20) : 1, b != Element.None ? 20 : 1), vig + mig + war + spi + swi >= 350 && evo == 0 && stage == 1 ? 24 : r == Rarity.Rare ? 5 : 1), rate, yield, grow, h, trait, lore, set.DistinctBy(s => s.Item2).ToArray()));
        }
        const Element E = Element.Fire, T = Element.Water, M = Element.Plant, G = Element.Wind, F = Element.Earth, I = Element.Ice, D = Element.Shadow, L = Element.Light, N = Element.None, Z = Element.Storm, K = Element.Metal, V = Element.Venom, Y = Element.Mind;
        const Rarity C = Rarity.Common, U = Rarity.Uncommon, R = Rarity.Rare, X = Rarity.Mythic;
        Add("Kilnit", E, N, 1, 2, 16, 66, 70, 64, 49, 52, R, 18, .60f, F, "hotshell", "x1", "Its belly is a working kiln. Potters once left out clay at night and found cups in the morning.");
        Add("Kilnox", E, N, 2, 3, 32, 80, 88, 80, 60, 60, R, 14, 1.05f, F, "hotshell", "x1", "The vents on its back whistle when it is pleased, and roar when it is not.");
        Add("Kilnarch", E, F, 3, 0, 0, 91, 108, 97, 67, 62, R, 10, 1.75f, F, "hotshell", "x1", "Whole villages have wintered in the warm lee of one sleeping Kilnarch.");
        Add("Skatelet", T, N, 1, 5, 16, 60, 48, 54, 65, 60, R, 18, .60f, I, "slipstream", "x2", "It learned to swim in the sea, then forgot to stop at the surface.");
        Add("Skerray", T, N, 2, 6, 32, 78, 58, 72, 88, 74, R, 14, 1.05f, I, "slipstream", "x2", "Fishers follow its shadow, because it only ever casts one over good water.");
        Add("Thalassar", T, G, 3, 0, 0, 84, 63, 78, 102, 80, R, 10, 1.75f, I, "slipstream", "x2", "Its ribbons read the weather a week ahead. Sailors salute when one passes.");
        Add("Burrling", M, N, 1, 8, 16, 66, 61, 54, 48, 48, R, 18, .70f, F, "deeproots", "x3", "Everything sticks to its coat: leaves, seeds, small friends.");
        Add("Brackenbuck", M, N, 2, 9, 32, 86, 86, 76, 60, 62, R, 14, 1.25f, F, "deeproots", "x3", "The brambles on its brow flower on the day it decides to trust you.");
        Add("Thornwold", M, N, 3, 0, 0, 109, 118, 93, 76, 78, R, 10, 2.10f, F, "deeproots", "x3", "A walking wood. Birds nest in its antlers and pay rent in gossip.");
        Add("Puffinch", G, N, 1, 11, 25, 52, 57, 49, 45, 65, C, 24, .55f, I, "showoff", "x4", "It is mostly feathers and opinions.");
        Add("Squallard", G, N, 2, 0, 0, 92, 102, 80, 70, 112, C, 13, 1.50f, I, "showoff", "x4", "It rides the front edge of storms, purely to be the first to complain about them.");
        Add("Cobblet", F, N, 1, 13, 29, 66, 67, 74, 34, 40, C, 24, .65f, E, "immovable", "x5", "A cairn that got tired of marking the path and decided to walk it.");
        Add("Menhirn", F, N, 2, 0, 0, 116, 113, 114, 69, 53, C, 12, 2.10f, E, "immovable", "x5", "The runes on its chest are a shopping list, but nobody has the heart to say so.");
        Add("Rimekit", I, N, 1, 15, 27, 45, 47, 47, 58, 42, C, 23, .60f, D, "chillair", "x6", "It breathes on windows to draw on them. The drawings are always of you.");
        Add("Rimelynx", I, N, 2, 0, 0, 84, 68, 76, 107, 94, C, 12, 1.30f, D, "chillair", "x6", "Snow falls upward around its paws when it runs.");
        Add("Dimmoth", D, N, 1, 17, 27, 54, 40, 52, 67, 58, C, 23, .60f, G, "lampeater", "x7", "It eats lamplight politely, one sip at a time.");
        Add("Umbrimoth", D, N, 2, 0, 0, 92, 53, 82, 109, 90, C, 12, 1.50f, G, "lampeater", "x7", "Each wing carries a different phase of the moon. They never agree.");
        Add("Glintlet", L, N, 1, 19, 30, 60, 35, 61, 69, 50, U, 20, .60f, T, "steadylight", "x8", "A loose thought from the sun. It hums when you are near an answer.");
        Add("Halorbit", L, N, 2, 0, 0, 81, 49, 88, 102, 75, U, 10, 1.60f, T, "steadylight", "x8", "Its rings turn at the speed of the day. In winter it can be caught yawning.");
        Add("Bitterush", T, M, 1, 0, 0, 106, 97, 88, 72, 68, C, 17, 1.15f, D, "thickdown", "x9", "It believes that if it stands very straight, it is a reed.");
        Add("Crageram", F, G, 1, 0, 0, 92, 102, 89, 48, 80, U, 14, 1.35f, I, "momentum", "x10", "It settles arguments between mountains.");
        Add("Ashwyrm", E, D, 1, 0, 0, 91, 78, 83, 110, 84, U, 13, 1.40f, F, "emberheart", "x11", "Curls up in dead campfires so that nobody has to wake to a cold one.");
        Add("Auroreel", I, L, 1, 0, 0, 81, 58, 77, 90, 85, U, 13, 1.30f, G, "shimmer", "x12", "Where it sleeps the sky leaves a mark, green on the longest nights.");
        Add("Vesperine", L, D, 1, 0, 0, 104, 88, 94, 112, 100, X, 7, 2.60f, G, "threshold", "x13", "It walks the line between day and night, and has never once stepped off it.");
        Add("Puddlop", T, N, 1, 26, 24, 71, 57, 65, 49, 43, C, 26, .55f, M, "snailpace", "x14", "Carries its own puddle, in case there isn't one where it is going.");
        Add("Harbourne", T, N, 2, 0, 0, 123, 105, 104, 62, 59, C, 13, 1.45f, M, "snailpace", "x14", "Small boats moor to its shell overnight. It has never complained, or moved.");
        Add("Cindrick", E, N, 1, 28, 24, 50, 62, 46, 44, 72, C, 25, .55f, G, "springy", "x15", "It rubs its legs together to sing, and sometimes sets itself alight.");
        Add("Emberjack", E, N, 2, 0, 0, 77, 101, 69, 65, 106, C, 13, 1.35f, G, "springy", "x15", "One leap clears a barn. Landing is where the trouble starts.");
        Add("Statling", Z, N, 1, 30, 26, 48, 40, 46, 55, 53, C, 24, .55f, I, "prickly", "x16", "Never stroke it on a dry day. Never stroke it on a wet one, either.");
        Add("Thunderquill", Z, N, 2, 0, 0, 87, 59, 79, 104, 91, C, 12, 1.30f, I, "prickly", "x16", "Storms do not follow it. It is simply very good at standing where they will be.");
        Add("Latchling", K, N, 1, 32, 28, 68, 67, 75, 35, 51, C, 23, .55f, F, "plated", "x17", "Rolls into a padlock when startled. Nobody has found the key.");
        Add("Portcullin", K, N, 2, 0, 0, 98, 110, 119, 59, 57, C, 11, 1.50f, F, "plated", "x17", "Old forts leave a gap in the wall for it, out of respect.");
        Add("Gillcap", V, N, 1, 34, 26, 55, 37, 51, 61, 45, C, 24, .60f, M, "sporecoat", "x18", "It isn't rude. That is just how it smells when it likes you.");
        Add("Mirecap", V, N, 2, 0, 0, 91, 55, 83, 105, 71, C, 12, 1.40f, M, "sporecoat", "x18", "Whole marshes are its garden. It weeds them by glaring.");
        Add("Musette", Y, N, 1, 36, 28, 50, 40, 50, 58, 53, U, 22, .55f, L, "foresight", "x19", "It tilts its head before you ask the question.");
        Add("Reverowl", Y, N, 2, 0, 0, 82, 55, 80, 106, 80, U, 11, 1.40f, L, "foresight", "x19", "It remembers tomorrow quite clearly, but finds yesterday vague.");
        // The far lands: three for each expansion, met nowhere else. Their young are already half grown, and finish growing three levels in.
        void Far(Expansion home, string name, Element a, Element b, int stage, int evo, int vig, int mig, int war, int spi, int swi, Rarity r, int trust, float h, Element cover, string trait, string sig, string lore)
        {
            int first = 40 + 10 * (int)home; Add(name, a, b, stage, evo, evo == 0 ? 0 : first + 3, vig, mig, war, spi, swi, r, trust, h, cover, trait, sig, lore); l[^1] = l[^1] with { WildFrom = Math.Max(first, l[^1].WildFrom) }; homes[l.Count] = home;
        }
        const Expansion HW = Expansion.Heavensward, SB = Expansion.Stormblood, SH = Expansion.Shadowbringers, EW = Expansion.Endwalker, DT = Expansion.Dawntrail;
        Far(HW, "Snowpip", I, M, 1, 38, 74, 84, 66, 54, 94, C, 20, .60f, F, "springy", "x20", "It naps through the winter under a single snowdrop, and takes it very personally if you pick it.");
        Far(HW, "Edelhare", I, M, 2, 0, 99, 110, 83, 58, 107, C, 12, 1.45f, F, "springy", "x20", "Climbers risk their necks for the flower at its throat. It would have let them smell it, had they asked.");
        Far(HW, "Orielight", K, L, 1, 0, 77, 54, 85, 103, 98, U, 12, 1.10f, G, "steadylight", "x21", "Someone built a chapel on an island that floated away. The windows learned to fly home without it.");
        Far(SB, "Tussle", M, Z, 1, 41, 78, 82, 70, 56, 68, C, 20, .65f, F, "momentum", "x22", "It goes wherever the wind goes, and argues with it the whole way.");
        Far(SB, "Haybellow", M, Z, 2, 0, 96, 104, 86, 60, 72, C, 11, 2.00f, F, "momentum", "x22", "Herders shelter behind it from the storm, then notice where the storm is coming from.");
        Far(SB, "Bathyscamp", T, K, 1, 0, 87, 101, 104, 62, 66, U, 13, 1.35f, V, "plated", "x23", "The diver came up without the helmet. Both sides agree it was a fair trade.");
        Far(SH, "Peerling", L, Y, 1, 44, 68, 50, 66, 88, 82, C, 20, .55f, I, "shimmer", "x24", "One eye watches you. The other is keeping a lookout for you.");
        Far(SH, "Parallizard", L, Y, 2, 0, 81, 56, 78, 102, 91, C, 11, 1.50f, I, "shimmer", "x24", "It stands exactly where you see it, and also slightly to the left.");
        Far(SH, "Verdigrove", K, M, 1, 0, 97, 58, 93, 96, 50, U, 12, 1.95f, F, "snailpace", "x25", "It was built to keep the garden in. The garden had other ideas, and now they travel.");
        Far(EW, "Footnote", Y, V, 1, 47, 70, 48, 68, 88, 80, C, 20, .50f, D, "lampeater", "x26", "Found at the bottom of old pages, where it is usually the most interesting part.");
        Far(EW, "Arachnotate", Y, V, 2, 0, 84, 54, 81, 100, 83, C, 11, 1.45f, D, "lampeater", "x26", "It has read every book in its web, and left remarks in all of them.");
        Far(EW, "Moonlumber", L, I, 1, 0, 118, 116, 104, 62, 48, U, 12, 1.30f, F, "immovable", "x27", "It has been boiled, frozen, dropped from the sky and left on the moon. It would quite like a biscuit.");
        Far(DT, "Wellsprig", M, T, 1, 50, 82, 52, 74, 82, 58, C, 21, .85f, F, "deeproots", "x28", "Toss a coin down the right well and it comes back up, wearing the coin.");
        Far(DT, "Lilypaddle", M, T, 2, 0, 107, 60, 91, 100, 63, C, 12, 1.60f, F, "deeproots", "x28", "Frogs hold elections on its back. It has been mayor of four ponds, and never once noticed.");
        Far(DT, "Hailfellow", Z, I, 1, 0, 78, 60, 81, 97, 75, U, 12, 2.10f, L, "chillair", "x29", "It greets everyone it passes as warmly as it can, which is to say, with hail.");
        return l;
    }
}
