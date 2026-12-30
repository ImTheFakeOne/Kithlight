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
        "Skittish", "Impish", "Restless", "Breezy",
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
        ["hotshell"] = ("Hot Shell", "Foes that hit it with a physical move are Scorched for 2 turns."), ["slipstream"] = ("Slipstream", "Its moves come sooner, by half, on its first full turn after stepping in."),
        ["deeproots"] = ("Deep Roots", "Its own element's moves hit half as hard again below a third of its Vigor."), ["showoff"] = ("Show-off", "Wearing out a foe raises its Might and Spirit."),
        ["immovable"] = ("Immovable", "At full Vigor, no single hit can wear it out."), ["chillair"] = ("Chill Air", "Stepping in lowers the Swift of both foes."),
        ["lampeater"] = ("Lamp Eater", "Recovers a little Vigor each turn while a foe out there has a bad condition."), ["steadylight"] = ("Steady Light", "Can't be given a bad condition."),
        ["thickdown"] = ("Thick Down", "Takes a quarter less from hits on its weak spot."), ["momentum"] = ("Momentum", "Hits a tenth harder for each attack in a row, up to three."),
        ["emberheart"] = ("Fire Heart", "Fire moves can't hurt it. They raise its Might and Spirit instead."), ["shimmer"] = ("Shimmer", "Steps in Veiled for 2 turns, so the first attack on it does nothing."), ["threshold"] = ("Threshold", "Foes can't resist its moves."),
        ["snailpace"] = ("In No Hurry", "Resting restores a twelfth of its Vigor too."), ["springy"] = ("Springy", "Takes much less from moves that hit more than one."), ["prickly"] = ("Prickly", "Foes that hit it with a physical move are hurt in return."),
        ["plated"] = ("Plated", "Takes a fifth less from physical moves."), ["sporecoat"] = ("Spore Coat", "Foes that hit it with a physical move are Blighted for 2 turns."), ["foresight"] = ("Foresight", "The first hit it takes after stepping in is halved."),
    };

    // --- Small words for building moves ---
    static Effect Give(Status st, int turns, EffectOn on = EffectOn.Target) => new(EffectKind.Afflict, on, turns, st);
    static Effect Up(Stat s, int by = 1, EffectOn on = EffectOn.User) => new(EffectKind.Shift, on, by, Stat: s);
    static Effect Down(Stat s, int by = 1, EffectOn on = EffectOn.Target) => new(EffectKind.Shift, on, -by, Stat: s);
    static Effect Do(EffectKind k, int value, EffectOn on = EffectOn.User) => new(k, on, value);
    /// <summary>Which partner lifts an element's moves.</summary>
    static Element Friend(Element e) => e switch { Element.Fire => Element.Wind, Element.Water => Element.Storm, Element.Plant => Element.Water, Element.Wind => Element.Ice, Element.Earth => Element.Fire, Element.Ice => Element.Water, Element.Shadow => Element.Mind, Element.Light => Element.Metal, Element.Storm => Element.Water, Element.Metal => Element.Fire, Element.Venom => Element.Plant, Element.Mind => Element.Light, _ => Element.None };

    static Dictionary<string, Move> BuildMoves()
    {
        var d = new Dictionary<string, Move>(); const MoveKind P = MoveKind.Physical, M = MoveKind.Mystic, S = MoveKind.Support; const Element N = Element.None;
        void Add(string key, string name, Element e, MoveKind k, int pow, int sta, int hold, string desc, Effect[]? fx = null, Pace pace = Pace.Normal, Aim aim = Aim.Foe, TeamUp? team = null) => d.Add(key, new Move(key, name, e, k, pow, sta, hold, pace, aim, desc, fx ?? [], team));
        Add("bump", "Bump", N, P, 38, 5, 0, "A dependable shove."); Add("hum", "Low Hum", N, M, 38, 5, 0, "A note that rattles the ribs.");
        Add("dart", "Dart In", N, P, 34, 8, 0, "Very quick. Over before they turn round.", pace: Pace.VeryHigh); Add("allin", "All In", N, P, 130, 24, 1, "A huge hit. The user is hurt by a quarter of it.", [Do(EffectKind.Recoil, 25)]);
        Add("glower", "Glower", N, S, 0, 8, 0, "Lowers the Ward and Poise of both foes.", [Down(Stat.Ward), Down(Stat.Poise)], aim: Aim.BothFoes); Add("trip", "Trip Up", N, S, 0, 7, 0, "Lowers a foe's Swift by a lot.", [Down(Stat.Swift, 2)]);
        Add("breather", "Take a Breather", N, S, 0, 16, 2, "Restores 35% of the user's Vigor.", [Do(EffectKind.Heal, 35)], aim: Aim.Self);

        // Every element has a light move, a support move, a middle move with a condition, and a heavy one. The middle and heavy ones team up with a friendly element.
        void Set(Element e, string id, string lp, string lm, string mp, string mm, string midDesc, Effect[] mid, string teamDesc, Effect[] together, string hp, string hm, int midPower = 68, Pace midPace = Pace.Normal)
        {
            var w = Friend(e); Add(id + "1p", lp, e, P, 48, 9, 0, "A quick strike."); Add(id + "1m", lm, e, M, 48, 9, 0, "A quick mystic burst.");
            Add(id + "2p", mp, e, P, midPower, 18, 1, midDesc, mid, midPace, team: new(w, 34, together, teamDesc)); Add(id + "2m", mm, e, M, midPower, 18, 1, midDesc, mid, midPace, team: new(w, 34, together, teamDesc));
            Add(id + "4p", hp, e, P, 125, 34, 2, "Crushing. Needs time to ready.", team: new(w, 32, [], "")); Add(id + "4m", hm, e, M, 80, 33, 2, "Tremendous. Hits both foes.", aim: Aim.BothFoes, team: new(w, 20, [], ""));
        }
        void Help(Element e, string id, string name, int sta, int hold, Aim aim, string desc, params Effect[] fx) => Add(id + "s", name, e, S, 0, sta, hold, desc, fx, aim: aim);
        const EffectOn All = EffectOn.OwnSide;
        Set(Element.Fire, "em", "Coal Nip", "Spark Spit", "Cinder Heel", "Scorch Trail", "Scorches for 2 turns.", [Give(Status.Scorched, 2)], "The wind fans it. Lowers Ward.", [Down(Stat.Ward)], "Kiln Slam", "Furnace Hymn"); Help(Element.Fire, "em", "Stoke the Kiln", 12, 1, Aim.Self, "Raises Might and Spirit by a lot.", Up(Stat.Might, 2), Up(Stat.Spirit, 2));
        Set(Element.Water, "ti", "Shell Knock", "Brine Jet", "Undertow", "Riptide Reel", "Lowers the foe's Swift.", [Down(Stat.Swift)], "The water carries a charge. Leaves the foe Weary for 2 turns.", [Give(Status.Weary, 2)], "Breaker Charge", "Deepwater Choir"); Help(Element.Water, "ti", "Ebb and Return", 17, 2, Aim.OwnSide, "Restores a quarter of the Vigor of you both.", Do(EffectKind.Heal, 25, All));
        Set(Element.Plant, "mo", "Thistle Rake", "Spore Dart", "Sapdrinker", "Wilt Kiss", "Heals the user by a third of the damage.", [Do(EffectKind.Drain, 33)], "Well watered, it takes hold. Roots the foe for 2 turns.", [Give(Status.Rooted, 2)], "Grove Stampede", "Wildbloom", 64); Help(Element.Plant, "mo", "Blightseed", 12, 0, Aim.Foe, "Blights a foe for 3 turns.", Give(Status.Blighted, 3));
        Set(Element.Wind, "ga", "Feather Cut", "Whistle Shot", "Slipwing", "Cross Draft", "Comes sooner than most.", [], "A freezing gale. Chills for 3 turns.", [Give(Status.Chilled, 3)], "Stooping Dive", "Skyrend Aria", 64, Pace.High); Help(Element.Wind, "ga", "Tailcurrent", 9, 1, Aim.OwnSide, "Raises the Swift of you both, and gives back a little stamina.", Up(Stat.Swift, 1, All), Do(EffectKind.Stamina, 10, All));
        Set(Element.Earth, "fl", "Pebble Butt", "Grit Spray", "Rubble Roll", "Tremor Verse", "Lowers the foe's Ward.", [Down(Stat.Ward)], "Molten rock. Scorches for 2 turns.", [Give(Status.Scorched, 2)], "Monolith Drop", "Fault Chant"); Help(Element.Earth, "fl", "Bedrock Stance", 11, 0, Aim.Self, "Greatly raises Ward, and raises Poise.", Up(Stat.Ward, 2), Up(Stat.Poise));
        Set(Element.Ice, "fr", "Icicle Jab", "Rime Breath", "Floe Kick", "Cold Snap", "Chills for 3 turns. A second chill freezes.", [Give(Status.Chilled, 3)], "Drenched and frozen. Lowers Swift.", [Down(Stat.Swift)], "Glacier Heave", "Whiteout Verse"); Help(Element.Ice, "fr", "Killing Frost", 16, 1, Aim.BothFoes, "Chills both foes for 3 turns, and lowers their Swift.", Give(Status.Chilled, 3), Down(Stat.Swift));
        Set(Element.Shadow, "gl", "Shade Swipe", "Dusk Needle", "Creeping Dark", "Lightdrinker", "Heals the user by a third of the damage.", [Do(EffectKind.Drain, 33)], "It gets inside their head. Leaves the foe Alone for 2 turns.", [Give(Status.Alone, 2)], "Eclipse Maul", "Last Lantern Out", 64); Help(Element.Shadow, "gl", "Hollow Stare", 16, 2, Aim.Foe, "Dazes a foe for 3 turns. A hit wakes it, but not before it has lost a turn.", Give(Status.Dazed, 3));
        Set(Element.Light, "lu", "Glint Kick", "Dawn Ray", "Sunwheel", "Dazzle Arc", "Lowers the foe's Might and Spirit.", [Down(Stat.Might), Down(Stat.Spirit)], "Bright metal throws it back. Lowers Poise.", [Down(Stat.Poise)], "Sunspoke", "Morning Canticle"); Help(Element.Light, "lu", "Mending Glow", 16, 2, Aim.OwnSide, "Clears bad conditions from you both, and mends for 3 turns.", Do(EffectKind.Cleanse, 0, All), Give(Status.Mending, 3, All));
        Set(Element.Storm, "st", "Static Slap", "Spark Hop", "Thunderheel", "Forked Light", "Leaves the foe Weary for 2 turns.", [Give(Status.Weary, 2)], "It runs through the water. Lowers Swift.", [Down(Stat.Swift)], "Skyhammer", "Thunderhead"); Help(Element.Storm, "st", "Charge Up", 9, 2, Aim.OwnSide, "Leaves you both Eager for 3 turns, and gives back a little stamina.", Give(Status.Eager, 3, All), Do(EffectKind.Stamina, 10, All));
        Set(Element.Metal, "me", "Rivet Rap", "Tin Chime", "Hinge Snap", "Tuning Fork", "Lowers the foe's Ward and Poise.", [Down(Stat.Ward), Down(Stat.Poise)], "Red hot. Scorches for 2 turns.", [Give(Status.Scorched, 2)], "Anvil Drop", "Cathedral Bell"); Help(Element.Metal, "me", "Bolt the Door", 13, 1, Aim.OwnSide, "Raises the Ward and Poise of you both, and leaves you Sheltered for 2 turns.", Up(Stat.Ward, 1, All), Up(Stat.Poise, 1, All), Give(Status.Sheltered, 2, All));
        Set(Element.Venom, "ve", "Sting Tap", "Bitter Mist", "Rot Hook", "Fume Coil", "Blights for 2 turns.", [Give(Status.Blighted, 2)], "Something was growing in there. Lowers Might and Spirit.", [Down(Stat.Might), Down(Stat.Spirit)], "Bog Swallow", "Black Kettle", 64); Help(Element.Venom, "ve", "Bad Tea", 15, 1, Aim.Foe, "Leaves a foe Blighted and Weary for 2 turns.", Give(Status.Blighted, 2), Give(Status.Weary, 2));
        Set(Element.Mind, "mi", "Nudge Aside", "Stray Thought", "Second Guess", "Echo Within", "The foe loses some stamina.", [Do(EffectKind.Stamina, -12, EffectOn.Target)], "It forgets what it is. Leaves the foe Unmoored for 2 turns.", [Give(Status.Unmoored, 2)], "Heavy Idea", "The Long Pause"); Help(Element.Mind, "mi", "Clear Head", 10, 0, Aim.OwnSide, "Takes a turn off the holds of you both, and raises Spirit.", Do(EffectKind.Ready, 1, All), Up(Stat.Spirit, 1, All));

        // Signatures, one per family
        void Sig(int n, string name, Element e, MoveKind k, int pow, int sta, int hold, string desc, Element with, string teamDesc, Effect[] together, Effect[]? fx = null, Pace pace = Pace.Normal, Aim aim = Aim.Foe) => Add("x" + n, name, e, k, pow, sta + 4, hold, desc, fx, pace, aim, new(with, aim == Aim.BothFoes ? 20 : 30, together, teamDesc));
        Sig(1, "Open the Vents", Element.Fire, P, 84, 18, 1, "Scorches for 2 turns.", Element.Metal, "Hot iron. Lowers Ward.", [Down(Stat.Ward)], [Give(Status.Scorched, 2)]); Sig(2, "Ribbon Gyre", Element.Water, M, 80, 17, 1, "Raises the user's Swift.", Element.Wind, "Raises Spirit too.", [Up(Stat.Spirit)], [Up(Stat.Swift)]); Sig(3, "Antler Tangle", Element.Plant, P, 84, 18, 1, "Roots the foe for 2 turns.", Element.Earth, "Raises Ward.", [Up(Stat.Ward)], [Give(Status.Rooted, 2)]);
        Sig(4, "Squabble", Element.Wind, P, 72, 15, 0, "Comes sooner than most.", Element.Wind, "Two against one! Lowers Ward.", [Down(Stat.Ward)], pace: Pace.High); Sig(5, "Slow Collapse", Element.Earth, P, 120, 20, 1, "Always comes last.", Element.Ice, "Lowers Swift.", [Down(Stat.Swift)], pace: Pace.Last); Sig(6, "Upward Snow", Element.Ice, M, 82, 18, 1, "Chills for 3 turns.", Element.Shadow, "Lowers Poise.", [Down(Stat.Poise)], [Give(Status.Chilled, 3)]);
        Sig(7, "Half Moon", Element.Shadow, M, 82, 17, 1, "Leaves the foe Alone for 2 turns.", Element.Light, "The other half rises. Lowers Might and Spirit.", [Down(Stat.Might), Down(Stat.Spirit)], [Give(Status.Alone, 2)]); Sig(8, "Ring of Hours", Element.Light, M, 78, 17, 1, "Raises the user's Ward and Poise.", Element.Mind, "Takes a turn off the user's holds.", [Do(EffectKind.Ready, 1)], [Up(Stat.Ward), Up(Stat.Poise)]); Sig(9, "Marsh Boom", Element.Water, M, 66, 20, 1, "Heard for miles. Hits both foes.", Element.Plant, "Lowers Swift.", [Down(Stat.Swift)], aim: Aim.BothFoes);
        Sig(10, "Settle the Matter", Element.Earth, P, 92, 19, 1, "No more discussion.", Element.Wind, "Raises Might.", [Up(Stat.Might)]); Sig(11, "Campfire Coil", Element.Fire, M, 76, 18, 1, "Heals the user by a third of the damage.", Element.Plant, "Plenty to burn. Scorches for 2 turns.", [Give(Status.Scorched, 2)], [Do(EffectKind.Drain, 33)]); Sig(12, "Long Night Green", Element.Ice, M, 80, 18, 1, "Lowers the foe's Poise.", Element.Shadow, "Chills for 3 turns.", [Give(Status.Chilled, 3)], [Down(Stat.Poise)]); Sig(13, "Between Two Lights", Element.Light, M, 90, 20, 1, "Raises the user's Spirit.", Element.Shadow, "Raises Swift too.", [Up(Stat.Swift)], [Up(Stat.Spirit)]);
        Sig(14, "Harbour Roll", Element.Water, P, 80, 18, 1, "Raises the user's Ward.", Element.Earth, "Raises Poise too.", [Up(Stat.Poise)], [Up(Stat.Ward)]); Sig(15, "Matchstick Leap", Element.Fire, P, 66, 15, 0, "Comes sooner than most.", Element.Storm, "Raises Swift.", [Up(Stat.Swift)], pace: Pace.High); Sig(16, "Needle Weather", Element.Storm, M, 64, 20, 1, "Hits both foes.", Element.Wind, "Leaves them Weary for 2 turns.", [Give(Status.Weary, 2)], aim: Aim.BothFoes);
        Sig(17, "Shut the Gate", Element.Metal, P, 84, 18, 1, "Roots the foe for 2 turns.", Element.Earth, "Raises Ward.", [Up(Stat.Ward)], [Give(Status.Rooted, 2)]); Sig(18, "Midnight Supper", Element.Venom, M, 76, 18, 1, "Blights for 3 turns.", Element.Shadow, "Heals the user a little.", [Do(EffectKind.Drain, 25)], [Give(Status.Blighted, 3)]); Sig(19, "Knowing Look", Element.Mind, M, 80, 18, 1, "Lowers the foe's Might and Spirit.", Element.Wind, "The foe loses some stamina.", [Do(EffectKind.Stamina, -15, EffectOn.Target)], [Down(Stat.Might), Down(Stat.Spirit)]);
        // Signatures of the far lands
        Sig(20, "Early Spring", Element.Plant, P, 78, 18, 1, "Heals the user by a third of the damage.", Element.Ice, "Raises Swift.", [Up(Stat.Swift)], [Do(EffectKind.Drain, 33)]); Sig(21, "Noon Through Glass", Element.Light, M, 82, 18, 1, "Scorches for 2 turns.", Element.Fire, "Lowers Poise.", [Down(Stat.Poise)], [Give(Status.Scorched, 2)]); Sig(22, "Sky on the Horns", Element.Storm, P, 86, 19, 1, "Raises the user's Might.", Element.Plant, "Leaves the foe Weary for 2 turns.", [Give(Status.Weary, 2)], [Up(Stat.Might)]);
        Sig(23, "Eight Handshakes", Element.Water, P, 60, 19, 1, "Hits both foes.", Element.Metal, "Roots them for 2 turns.", [Give(Status.Rooted, 2)], aim: Aim.BothFoes); Sig(24, "Look Both Ways", Element.Mind, M, 62, 19, 1, "Hits both foes.", Element.Light, "Lowers their Swift.", [Down(Stat.Swift)], aim: Aim.BothFoes); Sig(25, "Ivy Over Iron", Element.Metal, M, 80, 18, 1, "Lowers the foe's Swift by a lot.", Element.Plant, "Heals the user a little.", [Do(EffectKind.Drain, 25)], [Down(Stat.Swift, 2)]);
        Sig(26, "Read the Small Print", Element.Venom, M, 62, 19, 2, "Leaves the foe Fading: worn out in 5 turns, unless it steps out.", Element.Mind, "Leaves the foe Alone for 2 turns.", [Give(Status.Alone, 2)], [Give(Status.Fading, 5)]); Sig(27, "One Slow Step", Element.Light, P, 120, 20, 1, "Always comes last.", Element.Ice, "Chills for 3 turns.", [Give(Status.Chilled, 3)], pace: Pace.Last); Sig(28, "The Cold Below", Element.Water, M, 82, 18, 1, "Chills for 3 turns.", Element.Plant, "Roots the foe for 2 turns.", [Give(Status.Rooted, 2)], [Give(Status.Chilled, 3)]); Sig(29, "Well Met", Element.Ice, M, 82, 18, 1, "Raises the partner's Spirit and Might.", Element.Storm, "The partner gets some stamina back.", [Do(EffectKind.Stamina, 15, EffectOn.Ally)], [Up(Stat.Spirit, 1, EffectOn.Ally), Up(Stat.Might, 1, EffectOn.Ally)]);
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
            int sum = vig + mig + war + spi + swi, sta = Math.Clamp(58 + (vig + war - swi) / 6 - Math.Max(0, Math.Max(mig, spi) - 90) / 3, 40, 95), poise = (int)(war * .58f + spi * .48f);
            int rate = r == Rarity.Mythic ? 3 : r == Rarity.Rare ? 45 : Math.Clamp((int)(255 * MathF.Pow(trust / 26f, 2)), 30, 255), yield = (int)(sum * (evo != 0 ? stage == 1 ? .2f : .37f : stage == 3 ? .5f : .43f)); var grow = r switch { Rarity.Common => Growth.Steady, Rarity.Mythic => Growth.Slow, _ => Growth.Late };
            l.Add(new Species(l.Count + 1, name, a, b, stage, evo, evoLv, vig, mig, war, spi, swi, sta, poise, r, Math.Max(b != Element.None ? 20 : 1, vig + mig + war + spi + swi >= 350 && evo == 0 && stage == 1 ? 24 : r == Rarity.Rare ? 5 : 1), rate, yield, grow, h, trait, lore, set.DistinctBy(s => s.Item2).ToArray()));
        }
        const Element E = Element.Fire, T = Element.Water, M = Element.Plant, G = Element.Wind, F = Element.Earth, I = Element.Ice, D = Element.Shadow, L = Element.Light, N = Element.None, Z = Element.Storm, K = Element.Metal, V = Element.Venom, Y = Element.Mind;
        const Rarity C = Rarity.Common, U = Rarity.Uncommon, R = Rarity.Rare, X = Rarity.Mythic;
        Add("Kilnit", E, N, 1, 2, 16, 66, 70, 64, 49, 52, R, 18, .60f, F, "hotshell", "x1", "Its belly is a working kiln. Potters once left out clay at night and found cups in the morning.");
        Add("Kilnox", E, N, 2, 3, 32, 80, 88, 80, 60, 60, R, 14, 1.05f, F, "hotshell", "x1", "The vents on its back whistle when it is pleased, and roar when it is not.");
        Add("Kilnarch", E, F, 3, 0, 0, 91, 108, 97, 67, 62, R, 10, 1.75f, F, "hotshell", "x1", "Whole villages have wintered in the warm lee of one sleeping Kilnarch.");
        Add("Skatelet", T, N, 1, 5, 16, 60, 48, 54, 65, 60, R, 18, .60f, I, "slipstream", "x2", "It learned to swim in the sea, then forgot to stop at the surface.");
        Add("Skerray", T, N, 2, 6, 32, 78, 58, 72, 88, 74, R, 14, 1.05f, I, "slipstream", "x2", "Fishers follow its shadow, because it only ever casts one over good water.");
        Add("Thalassar", T, G, 3, 0, 0, 84, 63, 78, 102, 80, R, 10, 1.75f, I, "slipstream", "x2", "Its ribbons read the weather a week ahead. Sailors salute when one passes.");
        Add("Burrling", M, N, 1, 8, 16, 63, 60, 54, 48, 46, R, 18, .70f, F, "deeproots", "x3", "Everything sticks to its coat: leaves, seeds, small friends.");
        Add("Brackenbuck", M, N, 2, 9, 32, 86, 86, 76, 60, 62, R, 14, 1.25f, F, "deeproots", "x3", "The brambles on its brow flower on the day it decides to trust you.");
        Add("Thornwold", M, N, 3, 0, 0, 102, 112, 90, 76, 73, R, 10, 2.10f, F, "deeproots", "x3", "A walking wood. Birds nest in its antlers and pay rent in gossip.");
        Add("Puffinch", G, N, 1, 11, 25, 55, 59, 49, 45, 73, C, 24, .55f, I, "showoff", "x4", "It is mostly feathers and opinions.");
        Add("Squallard", G, N, 2, 0, 0, 92, 102, 80, 70, 112, C, 13, 1.50f, I, "showoff", "x4", "It rides the front edge of storms, purely to be the first to complain about them.");
        Add("Cobblet", F, N, 1, 13, 29, 56, 63, 74, 34, 30, C, 24, .65f, E, "immovable", "x5", "A cairn that got tired of marking the path and decided to walk it.");
        Add("Menhirn", F, N, 2, 0, 0, 100, 108, 114, 69, 44, C, 12, 2.10f, E, "immovable", "x5", "The runes on its chest are a shopping list, but nobody has the heart to say so.");
        Add("Rimekit", I, N, 1, 15, 27, 53, 47, 49, 65, 63, C, 23, .60f, D, "chillair", "x6", "It breathes on windows to draw on them. The drawings are always of you.");
        Add("Rimelynx", I, N, 2, 0, 0, 84, 68, 76, 107, 94, C, 12, 1.30f, D, "chillair", "x6", "Snow falls upward around its paws when it runs.");
        Add("Dimmoth", D, N, 1, 17, 27, 54, 40, 52, 68, 60, C, 23, .60f, G, "lampeater", "x7", "It eats lamplight politely, one sip at a time.");
        Add("Umbrimoth", D, N, 2, 0, 0, 84, 53, 79, 106, 88, C, 12, 1.50f, G, "lampeater", "x7", "Each wing carries a different phase of the moon. They never agree.");
        Add("Glintlet", L, N, 1, 19, 30, 60, 35, 61, 69, 50, U, 20, .60f, T, "steadylight", "x8", "A loose thought from the sun. It hums when you are near an answer.");
        Add("Halorbit", L, N, 2, 0, 0, 88, 49, 90, 107, 77, U, 10, 1.60f, T, "steadylight", "x8", "Its rings turn at the speed of the day. In winter it can be caught yawning.");
        Add("Bitterush", T, M, 1, 0, 0, 106, 97, 88, 72, 68, C, 17, 1.15f, D, "thickdown", "x9", "It believes that if it stands very straight, it is a reed.");
        Add("Crageram", F, G, 1, 0, 0, 88, 100, 88, 48, 80, U, 14, 1.35f, I, "momentum", "x10", "It settles arguments between mountains.");
        Add("Ashwyrm", E, D, 1, 0, 0, 86, 78, 80, 107, 84, U, 13, 1.40f, F, "emberheart", "x11", "Curls up in dead campfires so that nobody has to wake to a cold one.");
        Add("Auroreel", I, L, 1, 0, 0, 87, 58, 79, 97, 91, U, 13, 1.30f, G, "shimmer", "x12", "Where it sleeps the sky leaves a mark, green on the longest nights.");
        Add("Vesperine", L, D, 1, 0, 0, 104, 88, 94, 112, 100, X, 7, 2.60f, G, "threshold", "x13", "It walks the line between day and night, and has never once stepped off it.");
        Add("Puddlop", T, N, 1, 26, 24, 69, 56, 65, 49, 41, C, 26, .55f, M, "snailpace", "x14", "Carries its own puddle, in case there isn't one where it is going.");
        Add("Harbourne", T, N, 2, 0, 0, 117, 100, 104, 62, 55, C, 13, 1.45f, M, "snailpace", "x14", "Small boats moor to its shell overnight. It has never complained, or moved.");
        Add("Cindrick", E, N, 1, 28, 24, 50, 62, 46, 44, 72, C, 25, .55f, G, "springy", "x15", "It rubs its legs together to sing, and sometimes sets itself alight.");
        Add("Emberjack", E, N, 2, 0, 0, 81, 105, 70, 65, 108, C, 13, 1.35f, G, "springy", "x15", "One leap clears a barn. Landing is where the trouble starts.");
        Add("Statling", Z, N, 1, 30, 26, 48, 40, 46, 55, 57, C, 24, .55f, I, "prickly", "x16", "Never stroke it on a dry day. Never stroke it on a wet one, either.");
        Add("Thunderquill", Z, N, 2, 0, 0, 79, 59, 73, 105, 97, C, 12, 1.30f, I, "prickly", "x16", "Storms do not follow it. It is simply very good at standing where they will be.");
        Add("Latchling", K, N, 1, 32, 28, 56, 63, 75, 35, 40, C, 23, .55f, F, "plated", "x17", "Rolls into a padlock when startled. Nobody has found the key.");
        Add("Portcullin", K, N, 2, 0, 0, 85, 104, 119, 58, 50, C, 11, 1.50f, F, "plated", "x17", "Old forts leave a gap in the wall for it, out of respect.");
        Add("Gillcap", V, N, 1, 34, 26, 55, 37, 51, 61, 45, C, 24, .60f, M, "sporecoat", "x18", "It isn't rude. That is just how it smells when it likes you.");
        Add("Mirecap", V, N, 2, 0, 0, 91, 55, 83, 105, 71, C, 12, 1.40f, M, "sporecoat", "x18", "Whole marshes are its garden. It weeds them by glaring.");
        Add("Musette", Y, N, 1, 36, 28, 52, 40, 50, 59, 54, U, 22, .55f, L, "foresight", "x19", "It tilts its head before you ask the question.");
        Add("Reverowl", Y, N, 2, 0, 0, 82, 55, 80, 106, 80, U, 11, 1.40f, L, "foresight", "x19", "It remembers tomorrow quite clearly, but finds yesterday vague.");
        // The far lands: three for each expansion, met nowhere else. Their young are already half grown, and finish growing three levels in.
        void Far(Expansion home, string name, Element a, Element b, int stage, int evo, int vig, int mig, int war, int spi, int swi, Rarity r, int trust, float h, Element cover, string trait, string sig, string lore)
        {
            int first = 40 + 10 * (int)home; Add(name, a, b, stage, evo, evo == 0 ? 0 : first + 3, vig, mig, war, spi, swi, r, trust, h, cover, trait, sig, lore); l[^1] = l[^1] with { WildFrom = first }; homes[l.Count] = home;
        }
        const Expansion HW = Expansion.Heavensward, SB = Expansion.Stormblood, SH = Expansion.Shadowbringers, EW = Expansion.Endwalker, DT = Expansion.Dawntrail;
        Far(HW, "Snowpip", I, M, 1, 38, 74, 84, 66, 54, 94, C, 20, .60f, F, "springy", "x20", "It naps through the winter under a single snowdrop, and takes it very personally if you pick it.");
        Far(HW, "Edelhare", I, M, 2, 0, 84, 103, 73, 58, 106, C, 12, 1.45f, F, "springy", "x20", "Climbers risk their necks for the flower at its throat. It would have let them smell it, had they asked.");
        Far(HW, "Orielight", K, L, 1, 0, 78, 54, 86, 104, 98, U, 12, 1.10f, G, "steadylight", "x21", "Someone built a chapel on an island that floated away. The windows learned to fly home without it.");
        Far(SB, "Tussle", M, Z, 1, 41, 78, 82, 70, 56, 68, C, 20, .65f, F, "momentum", "x22", "It goes wherever the wind goes, and argues with it the whole way.");
        Far(SB, "Haybellow", M, Z, 2, 0, 96, 104, 86, 60, 72, C, 11, 2.00f, F, "momentum", "x22", "Herders shelter behind it from the storm, then notice where the storm is coming from.");
        Far(SB, "Bathyscamp", T, K, 1, 0, 87, 101, 104, 62, 66, U, 13, 1.35f, V, "plated", "x23", "The diver came up without the helmet. Both sides agree it was a fair trade.");
        Far(SH, "Peerling", L, Y, 1, 44, 68, 50, 66, 88, 82, C, 20, .55f, I, "shimmer", "x24", "One eye watches you. The other is keeping a lookout for you.");
        Far(SH, "Parallizard", L, Y, 2, 0, 82, 56, 78, 103, 92, C, 11, 1.50f, I, "shimmer", "x24", "It stands exactly where you see it, and also slightly to the left.");
        Far(SH, "Verdigrove", K, M, 1, 0, 92, 58, 91, 93, 48, U, 12, 1.95f, F, "snailpace", "x25", "It was built to keep the garden in. The garden had other ideas, and now they travel.");
        Far(EW, "Footnote", Y, V, 1, 47, 70, 48, 68, 88, 80, C, 20, .50f, D, "lampeater", "x26", "Found at the bottom of old pages, where it is usually the most interesting part.");
        Far(EW, "Arachnotate", Y, V, 2, 0, 87, 54, 82, 102, 84, C, 11, 1.45f, D, "lampeater", "x26", "It has read every book in its web, and left remarks in all of them.");
        Far(EW, "Moonlumber", L, I, 1, 0, 118, 116, 104, 62, 48, U, 12, 1.30f, F, "immovable", "x27", "It has been boiled, frozen, dropped from the sky and left on the moon. It would quite like a biscuit.");
        Far(DT, "Wellsprig", M, T, 1, 50, 82, 52, 74, 82, 58, C, 21, .85f, F, "deeproots", "x28", "Toss a coin down the right well and it comes back up, wearing the coin.");
        Far(DT, "Lilypaddle", M, T, 2, 0, 104, 60, 90, 98, 62, C, 12, 1.60f, F, "deeproots", "x28", "Frogs hold elections on its back. It has been mayor of four ponds, and never once noticed.");
        Far(DT, "Hailfellow", Z, I, 1, 0, 80, 60, 82, 98, 76, U, 12, 2.10f, L, "chillair", "x29", "It greets everyone it passes as warmly as it can, which is to say, with hail.");
        return l;
    }
}
