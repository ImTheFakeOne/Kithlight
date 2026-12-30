namespace Kithlight.Core;

/// <summary>All creatures, moves, elements and temperaments. Add new content here.</summary>
public static class GameData
{
    public static readonly IReadOnlyDictionary<string, Move> Moves = BuildMoves();
    public static readonly IReadOnlyList<Species> AllSpecies = BuildSpecies();
    public static Species GetSpecies(int no) => AllSpecies[Math.Clamp(no, 1, AllSpecies.Count) - 1];
    public static bool SpeciesExists(int no) => no >= 1 && no <= AllSpecies.Count;
    public static Move GetMove(string key) => Moves.TryGetValue(key ?? "", out var m) ? m : Moves["bump"];

    static readonly Element[][] Beats =
    [
        [], [Element.Moss, Element.Frost], [Element.Ember, Element.Flint], [Element.Tide, Element.Lumen], [Element.Moss, Element.Gloam],
        [Element.Ember, Element.Gale], [Element.Tide, Element.Gale], [Element.Lumen, Element.Flint], [Element.Gloam, Element.Frost],
    ];
    static float One(Element a, Element d) => a == Element.None || d == Element.None ? 1f
        : Beats[(int)a].Contains(d) ? 1.6f : a == d || Beats[(int)d].Contains(a) ? 0.6f : 1f;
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

    static Dictionary<string, Move> BuildMoves()
    {
        var d = new Dictionary<string, Move>();
        void Add(string key, string name, Element e, MoveKind k, int pow, int cost, string desc, MoveEffect fx = MoveEffect.None, int chance = 100, float val = 0, int acc = 100, int prio = 0)
            => d.Add(key, new Move(key, name, e, k, pow, cost, acc, prio, desc, fx, chance, val));
        const MoveKind P = MoveKind.Physical, M = MoveKind.Mystic, S = MoveKind.Support;
        Add("bump", "Bump", Element.None, P, 26, 0, "A free, friendly shove.");
        Add("hum", "Low Hum", Element.None, M, 26, 0, "A free note that rattles the ribs.");
        Add("dart", "Dart In", Element.None, P, 38, 1, "Always quick off the mark.", prio: 1);
        Add("breather", "Take a Breather", Element.None, S, 0, 0, "Gains 2 extra focus.", MoveEffect.GainFocus, val: 2);
        Add("allin", "All In", Element.None, P, 95, 3, "A huge hit that hurts the user too.", MoveEffect.Recoil, val: .2f);

        void Set(Element e, string id, string lp, string lm, string sup, string supDesc, int supCost, MoveEffect sfx, float sval,
            string mid, MoveKind mk, string midDesc, MoveEffect mfx, int mch, float mval, string hp, string hm)
        {
            Add(id + "1p", lp, e, P, 44, 1, "A quick strike."); Add(id + "1m", lm, e, M, 44, 1, "A quick mystic burst.");
            Add(id + "s", sup, e, S, 0, supCost, supDesc, sfx, 100, sval);
            Add(id + "2", mid, e, mk, 60, 2, midDesc, mfx, mch, mval);
            Add(id + "4p", hp, e, P, 108, 4, "A crushing blow. Costs a lot of focus.", acc: 90);
            Add(id + "4m", hm, e, M, 108, 4, "A great mystic blast. Costs a lot of focus.", acc: 90);
        }
        Set(Element.Ember, "em", "Coal Nip", "Spark Spit", "Stoke the Kiln", "Raises Might and Spirit.", 1, MoveEffect.RaiseOffence, 1,
            "Scorch Trail", M, "40% chance to leave the foe Scorched.", MoveEffect.Scorch, 40, 0, "Kiln Slam", "Furnace Hymn");
        Set(Element.Tide, "ti", "Shell Knock", "Brine Jet", "Ebb and Return", "Restores a third of Vigor.", 2, MoveEffect.HealSelf, .34f,
            "Undertow", P, "50% chance to leave the foe Slowed.", MoveEffect.Slow, 50, 0, "Breaker Charge", "Deepwater Choir");
        Set(Element.Moss, "mo", "Thistle Rake", "Spore Dart", "Take Root", "Restores Vigor for four turns.", 2, MoveEffect.Regen, .10f,
            "Bramble Snare", P, "40% chance to leave the foe Blighted.", MoveEffect.Blight, 40, 0, "Grove Stampede", "Wildbloom");
        Set(Element.Gale, "ga", "Feather Cut", "Whistle Shot", "Tailcurrent", "Greatly raises Swift.", 1, MoveEffect.RaiseSwift, 2,
            "Cross Draft", M, "Steals 1 focus from the foe.", MoveEffect.StealFocus, 100, 1, "Stooping Dive", "Skyrend Aria");
        Set(Element.Flint, "fl", "Pebble Butt", "Grit Spray", "Bedrock Stance", "Greatly raises Ward.", 1, MoveEffect.RaiseWard, 2,
            "Rubble Roll", P, "30% chance to leave the foe Dazed.", MoveEffect.Daze, 30, 0, "Monolith Drop", "Fault Chant");
        Set(Element.Frost, "fr", "Icicle Jab", "Rime Breath", "Snowblind", "Lowers the foe's Might and Spirit.", 1, MoveEffect.LowerOffence, 1,
            "Cold Snap", M, "50% chance to leave the foe Chilled.", MoveEffect.Chill, 50, 0, "Glacier Heave", "Whiteout Verse");
        Set(Element.Gloam, "gl", "Shade Swipe", "Dusk Needle", "Borrowed Night", "Lowers the foe's Ward and Swift.", 1, MoveEffect.LowerWardSwift, 1,
            "Hollow Stare", M, "30% chance to leave the foe Dazed.", MoveEffect.Daze, 30, 0, "Eclipse Maul", "Last Lantern Out");
        Set(Element.Lumen, "lu", "Glint Kick", "Dawn Ray", "Mending Glow", "Restores a quarter of Vigor and cures status.", 2, MoveEffect.Cleanse, .26f,
            "Dazzle Arc", M, "Steals 1 focus from the foe.", MoveEffect.StealFocus, 100, 1, "Sunspoke", "Morning Canticle");
        return d;
    }

    static string Id(Element e) => e switch { Element.Ember => "em", Element.Tide => "ti", Element.Moss => "mo", Element.Gale => "ga", Element.Flint => "fl", Element.Frost => "fr", Element.Gloam => "gl", _ => "lu" };

    static List<Species> BuildSpecies()
    {
        var l = new List<Species>();
        void Add(string name, Element a, Element b, int stage, int evo, int evoLv, int vig, int mig, int war, int spi, int swi, Rarity r, int trust, float h, Element cover, string lore)
        {
            string x = Id(a), y = Id(b == Element.None ? cover : b), z = Id(cover); char k = mig >= spi ? 'p' : 'm';
            var set = new List<(int, string)> { (1, mig >= spi ? "bump" : "hum"), (1, x + "1" + k), (8, x + "s"), (13, "dart"), (17, x + "2"),
                (23, y + "1" + k), (28, "breather"), (33, x + "4" + k), (39, y + "2"), (45, "allin"), (50, z + "4" + k) };
            l.Add(new Species(l.Count + 1, name, a, b, stage, evo, evoLv, vig, mig, war, spi, swi, r, trust, (vig + mig + war + spi + swi) / 4, h, lore, set.DistinctBy(s => s.Item2).ToArray()));
        }
        const Element E = Element.Ember, T = Element.Tide, M = Element.Moss, G = Element.Gale, F = Element.Flint, I = Element.Frost, D = Element.Gloam, L = Element.Lumen, N = Element.None;
        const Rarity C = Rarity.Common, U = Rarity.Uncommon, R = Rarity.Rare, X = Rarity.Mythic;
        Add("Kilnit", E, N, 1, 2, 16, 58, 62, 56, 44, 45, R, 18, .60f, F, "Its belly is a working kiln. Potters once left out clay at night and found cups in the morning.");
        Add("Kilnox", E, N, 2, 3, 34, 72, 80, 74, 56, 53, R, 14, 1.05f, F, "The vents on its back whistle when it is pleased, and roar when it is not.");
        Add("Kilnarch", E, F, 3, 0, 0, 90, 106, 96, 66, 62, R, 10, 1.75f, F, "Whole villages have wintered in the warm lee of one sleeping Kilnarch.");
        Add("Skatelet", T, N, 1, 5, 16, 56, 44, 50, 62, 56, R, 18, .60f, I, "It learned to swim in the sea, then forgot to stop at the surface.");
        Add("Skerray", T, N, 2, 6, 34, 70, 54, 64, 80, 70, R, 14, 1.05f, I, "Fishers follow its shadow, because it only ever casts one over good water.");
        Add("Thalassar", T, G, 3, 0, 0, 88, 66, 82, 106, 84, R, 10, 1.75f, I, "Its ribbons read the weather a week ahead. Sailors salute when one passes.");
        Add("Burrling", M, N, 1, 8, 16, 64, 58, 58, 52, 50, R, 18, .70f, F, "Everything sticks to its coat: leaves, seeds, small friends.");
        Add("Brackenbuck", M, N, 2, 9, 34, 76, 72, 68, 66, 56, R, 14, 1.25f, F, "The brambles on its brow flower on the day it decides to trust you.");
        Add("Thornwold", M, N, 3, 0, 0, 100, 102, 88, 74, 66, R, 10, 2.10f, F, "A walking wood. Birds nest in its antlers and pay rent in gossip.");
        Add("Puffinch", G, N, 1, 11, 20, 54, 58, 48, 44, 72, C, 24, .55f, I, "It is mostly feathers and opinions.");
        Add("Squallard", G, N, 2, 0, 0, 88, 102, 76, 66, 106, C, 13, 1.50f, I, "It rides the front edge of storms, purely to be the first to complain about them.");
        Add("Cobblet", F, N, 1, 13, 24, 60, 60, 78, 36, 28, C, 24, .65f, E, "A cairn that got tired of marking the path and decided to walk it.");
        Add("Menhirn", F, N, 2, 0, 0, 92, 90, 106, 56, 36, C, 12, 2.10f, E, "The runes on its chest are a shopping list, but nobody has the heart to say so.");
        Add("Rimekit", I, N, 1, 15, 22, 52, 46, 48, 64, 62, C, 23, .60f, D, "It breathes on windows to draw on them. The drawings are always of you.");
        Add("Rimelynx", I, N, 2, 0, 0, 82, 66, 74, 104, 92, C, 12, 1.30f, D, "Snow falls upward around its paws when it runs.");
        Add("Dimmoth", D, N, 1, 17, 22, 52, 38, 50, 66, 58, C, 23, .60f, G, "It eats lamplight politely, one sip at a time.");
        Add("Umbrimoth", D, N, 2, 0, 0, 86, 54, 80, 108, 90, C, 12, 1.50f, G, "Each wing carries a different phase of the moon. They never agree.");
        Add("Glintlet", L, N, 1, 19, 26, 62, 36, 64, 72, 52, U, 20, .60f, T, "A loose thought from the sun. It hums when you are near an answer.");
        Add("Halorbit", L, N, 2, 0, 0, 98, 54, 100, 118, 84, U, 10, 1.60f, T, "Its rings turn at the speed of the day. In winter it can be caught yawning.");
        Add("Mirehop", T, M, 1, 0, 0, 108, 92, 90, 74, 62, C, 17, .85f, D, "It is under the impression that the hat is a disguise.");
        Add("Crageram", F, G, 1, 0, 0, 88, 100, 88, 48, 80, U, 14, 1.35f, I, "It settles arguments between mountains.");
        Add("Ashwyrm", E, D, 1, 0, 0, 80, 72, 74, 100, 78, U, 13, 1.40f, F, "Curls up in dead campfires so that nobody has to wake to a cold one.");
        Add("Auroreel", I, L, 1, 0, 0, 84, 56, 76, 98, 88, U, 13, 1.30f, G, "Where it sleeps the sky leaves a mark, green on the longest nights.");
        Add("Vesperine", L, D, 1, 0, 0, 104, 88, 94, 112, 100, X, 4, 2.60f, G, "It walks the line between day and night, and has never once stepped off it.");
        return l;
    }
}
