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
        : Beats[(int)a].Contains(d) ? 1.6f : a == d || Beats[(int)d].Contains(a) ? 0.75f : 1f;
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
        ["hotshell"] = ("Hot Shell", "Foes that hit it with a physical move may end up Scorched."), ["slipstream"] = ("Slipstream", "Acts first on its first full turn after stepping in."),
        ["deeproots"] = ("Deep Roots", "Its own element's moves hit much harder when it is badly hurt."), ["showoff"] = ("Show-off", "Wearing out a foe raises its Might and Spirit."),
        ["immovable"] = ("Immovable", "At full Vigor, no single hit can wear it out."), ["chillair"] = ("Chill Air", "Stepping in lowers the foe's Swift."),
        ["lampeater"] = ("Lamp Eater", "Recovers a little Vigor each turn while the foe has a status."), ["steadylight"] = ("Steady Light", "Can't be given a status."),
        ["thickdown"] = ("Thick Down", "Takes less damage from hits on its weak spot."), ["momentum"] = ("Momentum", "Hits harder every time it attacks in a row."),
        ["emberheart"] = ("Fire Heart", "Fire moves can't hurt it. They raise its Might and Spirit instead."), ["shimmer"] = ("Shimmer", "Attacks sometimes miss it."), ["threshold"] = ("Threshold", "Foes can't resist its moves."),
        ["snailpace"] = ("In No Hurry", "Recovers a little Vigor every turn."), ["springy"] = ("Springy", "Attacks sometimes miss it."), ["prickly"] = ("Prickly", "Foes that hit it with a physical move are hurt in return."),
        ["plated"] = ("Plated", "Critical hits don't work on it."), ["sporecoat"] = ("Spore Coat", "Foes that hit it with a physical move may end up Blighted."), ["foresight"] = ("Foresight", "The first hit it takes after stepping in is halved."),
    };

    static Dictionary<string, Move> BuildMoves()
    {
        var d = new Dictionary<string, Move>();
        void Add(string key, string name, Element e, MoveKind k, int pow, int uses, string desc, MoveEffect fx = MoveEffect.None, int chance = 100, float val = 0, int acc = 100, int prio = 0)
            => d.Add(key, new Move(key, name, e, k, pow, uses, acc, prio, desc, fx, chance, val));
        const MoveKind P = MoveKind.Physical, M = MoveKind.Mystic, S = MoveKind.Support; const Element N = Element.None;
        Add("bump", "Bump", N, P, 42, 35, "A dependable shove."); Add("hum", "Low Hum", N, M, 42, 35, "A note that rattles the ribs.");
        Add("dart", "Dart In", N, P, 40, 20, "Nearly always strikes first.", prio: 1); Add("allin", "All In", N, P, 110, 8, "A huge hit. The user is hurt by a quarter of it.", MoveEffect.Recoil, val: .25f);
        Add("glower", "Glower", N, S, 0, 25, "Lowers the foe's Ward.", MoveEffect.LowerWard, val: 1); Add("trip", "Trip Up", N, S, 0, 25, "Lowers the foe's Swift by a lot.", MoveEffect.LowerSwift, val: 2);
        Add("breather", "Take a Breather", N, S, 0, 8, "Restores 40% of Vigor.", MoveEffect.HealSelf, val: .40f); Add("scuffle", "Scuffle", N, P, 38, 99, "All it has left. Hurts the user too.", MoveEffect.Recoil, val: .5f);

        void Set(Element e, string id, string lp, string lm, string sup, string supDesc, int supUses, MoveEffect sfx, float sval, string mp, string mm, string midDesc, MoveEffect mfx, int mch, string hp, string hm, string hd = "", MoveEffect hfx = MoveEffect.None, int hch = 0)
        {
            Add(id + "1p", lp, e, P, 50, 28, "A quick strike."); Add(id + "1m", lm, e, M, 50, 28, "A quick mystic burst."); Add(id + "s", sup, e, S, 0, supUses, supDesc, sfx, 100, sval);
            Add(id + "2p", mp, e, P, 72, 16, midDesc, mfx, mch); Add(id + "2m", mm, e, M, 72, 16, midDesc, mfx, mch);
            Add(id + "4p", hp, e, P, 105, 7, "Crushing, but can miss. " + hd, hfx, hch, acc: 85); Add(id + "4m", hm, e, M, 105, 7, "Tremendous, but can miss. " + hd, hfx, hch, acc: 85);
        }
        Set(Element.Fire, "em", "Coal Nip", "Spark Spit", "Stoke the Kiln", "Raises Might and Spirit.", 15, MoveEffect.RaiseOffence, 1, "Cinder Heel", "Scorch Trail", "20% chance to Scorch.", MoveEffect.Scorch, 20, "Kiln Slam", "Furnace Hymn", "20% chance to Scorch.", MoveEffect.Scorch, 20);
        Set(Element.Water, "ti", "Shell Knock", "Brine Jet", "Ebb and Return", "Restores half of Vigor.", 8, MoveEffect.HealSelf, .50f, "Undertow", "Riptide Reel", "20% chance to lower the foe's Swift.", MoveEffect.LowerSwift, 20, "Breaker Charge", "Deepwater Choir");
        Set(Element.Plant, "mo", "Thistle Rake", "Spore Dart", "Blightseed", "Leaves the foe Blighted.", 12, MoveEffect.Blight, 0, "Sapdrinker", "Wilt Kiss", "Heals the user by half the damage.", MoveEffect.Drain, 100, "Grove Stampede", "Wildbloom");
        Set(Element.Wind, "ga", "Feather Cut", "Whistle Shot", "Tailcurrent", "Greatly raises Swift.", 15, MoveEffect.RaiseSwift, 2, "Slipwing", "Cross Draft", "Often lands a critical hit.", MoveEffect.SureCritical, 30, "Stooping Dive", "Skyrend Aria");
        Set(Element.Earth, "fl", "Pebble Butt", "Grit Spray", "Bedrock Stance", "Greatly raises Ward.", 15, MoveEffect.RaiseWard, 2, "Rubble Roll", "Tremor Verse", "20% chance to Daze.", MoveEffect.Daze, 20, "Monolith Drop", "Fault Chant");
        Set(Element.Ice, "fr", "Icicle Jab", "Rime Breath", "Killing Frost", "Leaves the foe Chilled.", 14, MoveEffect.Chill, 0, "Floe Kick", "Cold Snap", "20% chance to Chill.", MoveEffect.Chill, 20, "Glacier Heave", "Whiteout Verse", "20% chance to Chill.", MoveEffect.Chill, 20);
        Set(Element.Shadow, "gl", "Shade Swipe", "Dusk Needle", "Hollow Stare", "Leaves the foe Dazed.", 12, MoveEffect.Daze, 0, "Creeping Dark", "Lightdrinker", "Heals the user by half the damage.", MoveEffect.Drain, 100, "Eclipse Maul", "Last Lantern Out");
        Set(Element.Light, "lu", "Glint Kick", "Dawn Ray", "Mending Glow", "Restores a third of Vigor and cures status.", 10, MoveEffect.Cleanse, .34f, "Sunwheel", "Dazzle Arc", "20% chance to lower the foe's Might and Spirit.", MoveEffect.LowerOffence, 20, "Sunspoke", "Morning Canticle");
        Set(Element.Storm, "st", "Static Slap", "Spark Hop", "Charge Up", "Raises Might and Spirit.", 15, MoveEffect.RaiseOffence, 1, "Thunderheel", "Forked Light", "20% chance to Daze.", MoveEffect.Daze, 20, "Skyhammer", "Thunderhead");
        Set(Element.Metal, "me", "Rivet Rap", "Tin Chime", "Bolt the Door", "Greatly raises Ward.", 15, MoveEffect.RaiseWard, 2, "Hinge Snap", "Tuning Fork", "20% chance to lower the foe's Ward.", MoveEffect.LowerWard, 20, "Anvil Drop", "Cathedral Bell");
        Set(Element.Venom, "ve", "Sting Tap", "Bitter Mist", "Bad Tea", "Leaves the foe Blighted.", 12, MoveEffect.Blight, 0, "Rot Hook", "Fume Coil", "30% chance to Blight.", MoveEffect.Blight, 30, "Bog Swallow", "Black Kettle", "30% chance to Blight.", MoveEffect.Blight, 30);
        Set(Element.Mind, "mi", "Nudge Aside", "Stray Thought", "Clear Head", "Raises Might and Spirit.", 15, MoveEffect.RaiseOffence, 1, "Second Guess", "Echo Within", "20% chance to lower the foe's Might and Spirit.", MoveEffect.LowerOffence, 20, "Heavy Idea", "The Long Pause");
        // Signatures, one per family
        Add("x1", "Open the Vents", Element.Fire, P, 80, 10, "30% chance to Scorch.", MoveEffect.Scorch, 30); Add("x2", "Ribbon Gyre", Element.Water, M, 80, 10, "Raises Swift every time.", MoveEffect.RaiseSwift, 100, 1); Add("x3", "Antler Tangle", Element.Plant, P, 80, 10, "Lowers the foe's Swift every time.", MoveEffect.LowerSwift, 100, 1);
        Add("x4", "Squabble", Element.Wind, P, 42, 12, "Hits twice.", MoveEffect.HitsTwice); Add("x5", "Slow Collapse", Element.Earth, P, 95, 8, "Always strikes last.", prio: -1); Add("x6", "Upward Snow", Element.Ice, M, 80, 10, "30% chance to Chill.", MoveEffect.Chill, 30);
        Add("x7", "Half Moon", Element.Shadow, M, 70, 10, "Half as strong again if the foe has a status.", MoveEffect.Ambush); Add("x8", "Ring of Hours", Element.Light, M, 75, 10, "Raises Ward every time.", MoveEffect.RaiseWard, 100, 1); Add("x9", "Marsh Boom", Element.Water, M, 75, 10, "30% chance to Daze.", MoveEffect.Daze, 30);
        Add("x10", "Settle the Matter", Element.Earth, P, 70, 10, "Half as strong again if the foe is below half Vigor.", MoveEffect.Finisher); Add("x11", "Campfire Coil", Element.Fire, M, 75, 10, "Heals the user by half the damage.", MoveEffect.Drain); Add("x12", "Long Night Green", Element.Ice, M, 80, 10, "Lowers the foe's Ward every time.", MoveEffect.LowerWard, 100, 1); Add("x13", "Between Two Lights", Element.Light, M, 85, 8, "30% chance to raise every stat.", MoveEffect.RaiseAll, 30, 1);
        Add("x14", "Harbour Roll", Element.Water, P, 75, 10, "Raises Ward every time.", MoveEffect.RaiseWard, 100, 1); Add("x15", "Matchstick Leap", Element.Fire, P, 60, 12, "Nearly always strikes first.", prio: 1); Add("x16", "Needle Weather", Element.Storm, M, 80, 10, "30% chance to Daze.", MoveEffect.Daze, 30);
        Add("x17", "Shut the Gate", Element.Metal, P, 80, 10, "30% chance to lower the foe's Ward.", MoveEffect.LowerWard, 30, 1); Add("x18", "Midnight Supper", Element.Venom, M, 70, 10, "Half as strong again if the foe has a status.", MoveEffect.Ambush); Add("x19", "Knowing Look", Element.Mind, M, 80, 10, "Lowers the foe's Might and Spirit every time.", MoveEffect.LowerOffence, 100, 1);
        // Signatures of the far lands
        Add("x20", "Early Spring", Element.Plant, P, 75, 10, "Heals the user by half the damage.", MoveEffect.Drain); Add("x21", "Noon Through Glass", Element.Light, M, 80, 10, "30% chance to Scorch.", MoveEffect.Scorch, 30); Add("x22", "Sky on the Horns", Element.Storm, P, 80, 10, "30% chance to raise Might and Spirit.", MoveEffect.RaiseOffence, 30, 1);
        Add("x23", "Eight Handshakes", Element.Water, P, 42, 12, "Hits twice.", MoveEffect.HitsTwice); Add("x24", "Look Both Ways", Element.Mind, M, 78, 10, "50% chance to lower the foe's Ward and Swift.", MoveEffect.LowerWardSwift, 50, 1); Add("x25", "Ivy Over Iron", Element.Metal, M, 78, 10, "30% chance to leave the foe Slowed.", MoveEffect.Slow, 30);
        Add("x26", "Read the Small Print", Element.Venom, M, 75, 10, "50% chance to Blight.", MoveEffect.Blight, 50); Add("x27", "One Slow Step", Element.Light, P, 95, 8, "Always strikes last.", prio: -1); Add("x28", "The Cold Below", Element.Water, M, 80, 10, "30% chance to Chill.", MoveEffect.Chill, 30); Add("x29", "Well Met", Element.Ice, M, 78, 10, "Often lands a critical hit.", MoveEffect.SureCritical, 30);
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
            l.Add(new Species(l.Count + 1, name, a, b, stage, evo, evoLv, vig, mig, war, spi, swi, r, Math.Max(b != Element.None ? 20 : 1, vig + mig + war + spi + swi >= 350 && evo == 0 && stage == 1 ? 24 : r == Rarity.Rare ? 5 : 1), trust, (vig + mig + war + spi + swi) / 4, h, trait, lore, set.DistinctBy(s => s.Item2).ToArray()));
        }
        const Element E = Element.Fire, T = Element.Water, M = Element.Plant, G = Element.Wind, F = Element.Earth, I = Element.Ice, D = Element.Shadow, L = Element.Light, N = Element.None, Z = Element.Storm, K = Element.Metal, V = Element.Venom, Y = Element.Mind;
        const Rarity C = Rarity.Common, U = Rarity.Uncommon, R = Rarity.Rare, X = Rarity.Mythic;
        Add("Kilnit", E, N, 1, 2, 16, 66, 70, 64, 49, 52, R, 18, .60f, F, "hotshell", "x1", "Its belly is a working kiln. Potters once left out clay at night and found cups in the morning.");
        Add("Kilnox", E, N, 2, 3, 32, 80, 88, 80, 60, 60, R, 14, 1.05f, F, "hotshell", "x1", "The vents on its back whistle when it is pleased, and roar when it is not.");
        Add("Kilnarch", E, F, 3, 0, 0, 91, 108, 97, 67, 62, R, 10, 1.75f, F, "hotshell", "x1", "Whole villages have wintered in the warm lee of one sleeping Kilnarch.");
        Add("Skatelet", T, N, 1, 5, 16, 60, 48, 54, 65, 60, R, 18, .60f, I, "slipstream", "x2", "It learned to swim in the sea, then forgot to stop at the surface.");
        Add("Skerray", T, N, 2, 6, 32, 78, 58, 72, 88, 74, R, 14, 1.05f, I, "slipstream", "x2", "Fishers follow its shadow, because it only ever casts one over good water.");
        Add("Thalassar", T, G, 3, 0, 0, 84, 63, 78, 102, 80, R, 10, 1.75f, I, "slipstream", "x2", "Its ribbons read the weather a week ahead. Sailors salute when one passes.");
        Add("Burrling", M, N, 1, 8, 16, 60, 54, 54, 48, 46, R, 18, .70f, F, "deeproots", "x3", "Everything sticks to its coat: leaves, seeds, small friends.");
        Add("Brackenbuck", M, N, 2, 9, 32, 86, 86, 76, 60, 62, R, 14, 1.25f, F, "deeproots", "x3", "The brambles on its brow flower on the day it decides to trust you.");
        Add("Thornwold", M, N, 3, 0, 0, 102, 104, 90, 76, 68, R, 10, 2.10f, F, "deeproots", "x3", "A walking wood. Birds nest in its antlers and pay rent in gossip.");
        Add("Puffinch", G, N, 1, 11, 25, 55, 59, 49, 45, 73, C, 24, .55f, I, "showoff", "x4", "It is mostly feathers and opinions.");
        Add("Squallard", G, N, 2, 0, 0, 92, 107, 80, 70, 112, C, 13, 1.50f, I, "showoff", "x4", "It rides the front edge of storms, purely to be the first to complain about them.");
        Add("Cobblet", F, N, 1, 13, 29, 56, 56, 74, 34, 30, C, 24, .65f, E, "immovable", "x5", "A cairn that got tired of marking the path and decided to walk it.");
        Add("Menhirn", F, N, 2, 0, 0, 100, 98, 114, 61, 38, C, 12, 2.10f, E, "immovable", "x5", "The runes on its chest are a shopping list, but nobody has the heart to say so.");
        Add("Rimekit", I, N, 1, 15, 27, 53, 47, 49, 65, 63, C, 23, .60f, D, "chillair", "x6", "It breathes on windows to draw on them. The drawings are always of you.");
        Add("Rimelynx", I, N, 2, 0, 0, 84, 68, 76, 107, 94, C, 12, 1.30f, D, "chillair", "x6", "Snow falls upward around its paws when it runs.");
        Add("Dimmoth", D, N, 1, 17, 27, 54, 40, 52, 68, 60, C, 23, .60f, G, "lampeater", "x7", "It eats lamplight politely, one sip at a time.");
        Add("Umbrimoth", D, N, 2, 0, 0, 84, 53, 79, 106, 88, C, 12, 1.50f, G, "lampeater", "x7", "Each wing carries a different phase of the moon. They never agree.");
        Add("Glintlet", L, N, 1, 19, 30, 60, 35, 61, 69, 50, U, 20, .60f, T, "steadylight", "x8", "A loose thought from the sun. It hums when you are near an answer.");
        Add("Halorbit", L, N, 2, 0, 0, 88, 49, 90, 107, 77, U, 10, 1.60f, T, "steadylight", "x8", "Its rings turn at the speed of the day. In winter it can be caught yawning.");
        Add("Bitterush", T, M, 1, 0, 0, 106, 90, 88, 72, 61, C, 17, 1.15f, D, "thickdown", "x9", "It believes that if it stands very straight, it is a reed.");
        Add("Crageram", F, G, 1, 0, 0, 88, 100, 88, 48, 80, U, 14, 1.35f, I, "momentum", "x10", "It settles arguments between mountains.");
        Add("Ashwyrm", E, D, 1, 0, 0, 86, 78, 80, 107, 84, U, 13, 1.40f, F, "emberheart", "x11", "Curls up in dead campfires so that nobody has to wake to a cold one.");
        Add("Auroreel", I, L, 1, 0, 0, 87, 58, 79, 101, 91, U, 13, 1.30f, G, "shimmer", "x12", "Where it sleeps the sky leaves a mark, green on the longest nights.");
        Add("Vesperine", L, D, 1, 0, 0, 104, 88, 94, 112, 100, X, 7, 2.60f, G, "threshold", "x13", "It walks the line between day and night, and has never once stepped off it.");
        Add("Puddlop", T, N, 1, 26, 24, 69, 56, 65, 49, 41, C, 26, .55f, M, "snailpace", "x14", "Carries its own puddle, in case there isn't one where it is going.");
        Add("Harbourne", T, N, 2, 0, 0, 98, 87, 98, 62, 44, C, 13, 1.45f, M, "snailpace", "x14", "Small boats moor to its shell overnight. It has never complained, or moved.");
        Add("Cindrick", E, N, 1, 28, 24, 50, 62, 46, 44, 72, C, 25, .55f, G, "springy", "x15", "It rubs its legs together to sing, and sometimes sets itself alight.");
        Add("Emberjack", E, N, 2, 0, 0, 81, 110, 70, 65, 114, C, 13, 1.35f, G, "springy", "x15", "One leap clears a barn. Landing is where the trouble starts.");
        Add("Statling", Z, N, 1, 30, 26, 48, 40, 46, 62, 62, C, 24, .55f, I, "prickly", "x16", "Never stroke it on a dry day. Never stroke it on a wet one, either.");
        Add("Thunderquill", Z, N, 2, 0, 0, 79, 59, 73, 105, 97, C, 12, 1.30f, I, "prickly", "x16", "Storms do not follow it. It is simply very good at standing where they will be.");
        Add("Latchling", K, N, 1, 32, 28, 52, 54, 75, 35, 34, C, 23, .55f, F, "plated", "x17", "Rolls into a padlock when startled. Nobody has found the key.");
        Add("Portcullin", K, N, 2, 0, 0, 85, 93, 119, 58, 50, C, 11, 1.50f, F, "plated", "x17", "Old forts leave a gap in the wall for it, out of respect.");
        Add("Gillcap", V, N, 1, 34, 26, 55, 37, 51, 61, 45, C, 24, .60f, M, "sporecoat", "x18", "It isn't rude. That is just how it smells when it likes you.");
        Add("Mirecap", V, N, 2, 0, 0, 91, 55, 83, 105, 71, C, 12, 1.40f, M, "sporecoat", "x18", "Whole marshes are its garden. It weeds them by glaring.");
        Add("Musette", Y, N, 1, 36, 28, 52, 40, 50, 69, 61, U, 22, .55f, L, "foresight", "x19", "It tilts its head before you ask the question.");
        Add("Reverowl", Y, N, 2, 0, 0, 82, 55, 80, 111, 86, U, 11, 1.40f, L, "foresight", "x19", "It remembers tomorrow quite clearly, but finds yesterday vague.");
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
        Far(SH, "Parallizard", L, Y, 2, 0, 82, 56, 78, 106, 92, C, 11, 1.50f, I, "shimmer", "x24", "It stands exactly where you see it, and also slightly to the left.");
        Far(SH, "Verdigrove", K, M, 1, 0, 92, 58, 91, 88, 48, U, 12, 1.95f, F, "snailpace", "x25", "It was built to keep the garden in. The garden had other ideas, and now they travel.");
        Far(EW, "Footnote", Y, V, 1, 47, 70, 48, 68, 88, 80, C, 20, .50f, D, "lampeater", "x26", "Found at the bottom of old pages, where it is usually the most interesting part.");
        Far(EW, "Arachnotate", Y, V, 2, 0, 87, 54, 82, 111, 90, C, 11, 1.45f, D, "lampeater", "x26", "It has read every book in its web, and left remarks in all of them.");
        Far(EW, "Moonlumber", L, I, 1, 0, 118, 113, 104, 62, 48, U, 12, 1.30f, F, "immovable", "x27", "It has been boiled, frozen, dropped from the sky and left on the moon. It would quite like a biscuit.");
        Far(DT, "Wellsprig", M, T, 1, 50, 82, 52, 74, 82, 58, C, 21, .85f, F, "deeproots", "x28", "Toss a coin down the right well and it comes back up, wearing the coin.");
        Far(DT, "Lilypaddle", M, T, 2, 0, 104, 60, 90, 98, 62, C, 12, 1.60f, F, "deeproots", "x28", "Frogs hold elections on its back. It has been mayor of four ponds, and never once noticed.");
        Far(DT, "Hailfellow", Z, I, 1, 0, 85, 60, 82, 103, 82, U, 12, 2.10f, L, "chillair", "x29", "It greets everyone it passes as warmly as it can, which is to say, with hail.");
        return l;
    }
}
