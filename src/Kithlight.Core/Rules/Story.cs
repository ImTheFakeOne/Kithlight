using static Kithlight.Core.StepKind;
namespace Kithlight.Core;

/// <summary>Somebody in the story. Model is a figure the game can already draw (100 is the guide, 110 + element a Keeper). Look is a tint. Idle is what they say when no quest needs them.</summary>
public sealed record StoryPerson(string Id, string Name, int Model, Spot At, uint Look, string[] Idle);
/// <summary>What the story is: its people, chapters, quests and words. Data only, told in docs/STORY.md. A Spot whose place FFXIV doesn't have falls back to the zone's aetheryte, and Spot(0) is wherever the player is.</summary>
public static partial class Story
{
    // Everything said in a quest: the offer, then one entry for each step, then the thanks.
    static readonly Dictionary<string, string[][]> said = new();
    static readonly Dictionary<string, (int, int)[]> teams = new();

    // --- Homes ---
    /// <summary>Which first fields a Keeper sets out from. A quest whose id ends in "@shroud", "@thanalan" or "@noscea" exists only for Keepers from there.</summary>
    public static string HomeOf(uint territory) => territory switch
    {
        130 or 131 or 140 or 141 or 145 or 146 or 147 => "thanalan",
        128 or 129 or 134 or 135 or 137 or 138 or 139 or 180 => "noscea",
        _ => "shroud",
    };

    // --- People ---
    public static readonly IReadOnlyList<StoryPerson> People =
    [
        new("tallow", "Tallow", 100, new(132, "Gridania Aetheryte Plaza"), 0,
            ["Mind the thickets. They don't bite, but the residents have opinions.", "I'm not waiting for anybody. I'm just standing still, in the direction of the door.", "Keep it low, that lantern. Humour me."]),
        new("etta", "Etta Quick", 140, new(129, "The Octant"), 0xF2C14E,
            ["Can't stop. Well, I've stopped. Can't stay stopped.", "Three laps of the harbour before breakfast. Dash did four. Show-off.", "Is that your walking speed? No, it's nice. It's very nice."]),
        new("maud", "Maud Quick", 141, new(129, "Hawkers' Round"), 0x8FA9C4,
            ["If it's dirty, put it there. If it's clean, what do you want?", "Wipe your feet. Yes, I know we're outdoors.", "I've a hook by my door that nothing hangs on. Mind your head on it."]),
        new("pace", "Ambrose Pace", 142, new(130, "Emerald Avenue"), 0xB9C2CC,
            ["You are standing on my line. No, stay, I shall measure around you.", "Boots, string, patience. I have two yards of patience remaining.", "A road isn't finished when it is built. It is finished when it is used."]),
        new("hodge", "Hodge Tolliver", 143, new(132, "Airship Landing"), 0xA9825A,
            ["Morning! And good morning to your friend there. Other side? Good morning to your other side.", "Anything going to Gridania? I'm in Gridania, so that'd be quick.", "I see them all the time. That one's a beauty. Is it a beauty?"]),
    ];

    // --- Chapters ---
    public static readonly IReadOnlyList<Chapter> Chapters =
    [
        new(0, "A Small Light", 10, -1, Travel.None), new(1, "Softly, Now", 16, 0, Travel.None), new(2, "What the Kiln Kept", 23, 1, Travel.None),
        new(3, "A Good Argument", 32, 2, Travel.None), new(4, "What You Carry", 37, 3, Travel.Mount), new(5, "Shine Back", 40, 4, Travel.None),
        new(6, "What the Snow Took", 45, 5, Travel.Teleport), new(7, "Late, or Early", 49, 6, Travel.None), new(8, "May I Have Some", 53, 7, Travel.Fly),
    ];

    // --- Small words for writing quests ---
    static (QuestStep, string[]) S(StepKind kind, Spot at, string target, int count, string tracker, params string[] say) => (new(kind, at, target, count, tracker), say);
    static Quest Q(string id, int chapter, string name, string summary, int glimmer, (string, int)[]? gifts, string[] offer, string[] thanks, params (QuestStep Step, string[] Say)[] steps)
    {
        said[id] = [offer, .. steps.Select(s => s.Say), thanks]; return new(id, chapter, name, summary, steps.Select(s => s.Step).ToArray(), glimmer, gifts);
    }
    static Quest Fight(Quest q, params (int Species, int Level)[] team) { teams[q.Id] = team; return q; }

    // --- The prologue: one story on three grounds ---
    /// <summary>Where the prologue happens for Keepers from one home, and the few things that differ there. Hodge stands at Cart and then at Bend, the dead lamp at Lamp, and Etta at Gate.</summary>
    sealed record Ground(string Home, uint Field, string FieldName, string Camp, string Cart, string Bend, string Lamp, string Gate, string GateName, string HodgeLot, string LampLook, string EttaFirst, string Way, string PostKith, string[] PostAsk, string PostGot, string[] PostShown);
    static readonly Ground[] grounds =
    [
        new("shroud", 148, "Central Shroud", "Bentbranch Meadows", "Bentbranch", "The Bannock", "East Vein", "Jadeite Thick", "the Jadeite Thick",
            "Mushrooms for Gridania, and they don't get younger.", "No oil, no wick, and something's been nesting in it.", "I came by airship from Limsa. I ran up and down it the whole way.", "Meet Hodge at Gridania's airship landing",
            "Gillcap", ["There's one that rides with me. I can't see it, exactly, but it follows the mushrooms, and by noon the whole cart smells of old boots.", "Folk say it's my boots. I'd like it settled."],
            "Oh, that's a ripe one. He's going to be so pleased.", ["Wait. Wait, there it is! That's him! That isn't my boots at all!", "Hello, lad. You smell terrible. You've no idea how glad I am."]),
        new("thanalan", 140, "Western Thanalan", "Horizon", "Nophica's Wells", "Hammerlea", "Scorpion Crossing", "The Eighty Sins of Sasamo", "the Eighty Sins of Sasamo",
            "Pots for Gridania. They were whole when I set off.", "No oil, no wick, and half the desert down the inside.", "I came by ferry. Then I ran past the ferry.", "Take the airship to Gridania and find Hodge",
            "Statling", ["There's one that rides with me. I can't see it, exactly, but every time I reach for the brake, crack! And my hair stands up till Tuesday.", "Folk say it's dry weather. I'd like it settled."],
            "Don't stroke it. I said don't. Well, now you know.", ["Which side is it? This si... OW! That's him! That's my lad!", "Would you look at my hair. I've never been so happy to be bitten by a cart."]),
        new("noscea", 134, "Middle La Noscea", "Summerford Farms", "Tiller's Rest", "The Cookpot", "Seasong Grotto", "Zephyr Gate", "Zephyr Gate",
            "Oranges for Gridania. Eleven boxes. I had twelve, and then I had lunch.", "No oil, no wick, and it smells of herring.", "I live just there! I've been out since dawn. Twice.", "Take the airship to Gridania and find Hodge",
            "Puffinch", ["There's one that rides with me. I can't see it, exactly, but every morning I put my hat down, and when I pick it up it's warm.", "Folk say it's the sun. I'd like it settled."],
            "Mostly feathers and opinions, that one. It'll want his hat.", ["Hold on. My hat's gone heavy. My hat's gone heavy, and it's telling me off!", "You sit there as long as you like, sir. I'll buy another hat."]),
    ];
    static IEnumerable<Quest> Prologue(Ground g)
    {
        Spot field = new(g.Field); Spot At(string place) => new(g.Field, place); string H = "@" + g.Home;
        yield return Q("p-light" + H, 0, "You Can See Me", "An old lantern in a hat says you've just become a Keeper.", 60, [("paper", 5)],
            ["Oh, good, you can see me, {name}! Most people walk straight through me, which is rude, but they don't know any better.", "I'm Tallow. I look after the small lights, and you seem to be one."],
            ["Tallow: A new friend, and nobody cried. You're already ahead of my last Keeper.", "Tallow: Off up the road, then. And keep your lantern low, will you? Never mind why."],
            S(Talk, new(0), "tallow", 1, "Talk to the lantern with the hat",
                "This is the Lee, the sheltered side of things. Picture a hill: one side gets the wind, and the other is where everybody has lunch.", "Kith live here, and nobody owns them. Three followed me here, so walk up to the one you like. They're looking at you, too."),
            S(Befriend, new(0), "starter", 1, "Choose a kith to travel with",
                "{kith}! A fine choice. That glow between you is kithlight, and it's the only light the Lee has. No company, no glow, nothing to see: that's why everyone else walks through us.", "A lantern is just somewhere to put it. Here are some paper ones: tire a wild kith, toss one over, and if the light holds, you've made a friend."),
            S(StepKind.Thicket, field, "", 1, $"Walk into a thicket in {g.FieldName}", "Nobody planted these. There are more every year. Keep walking, and somebody will come and see who it is."),
            S(Befriend, field, "", 1, $"Befriend a wild kith in {g.FieldName}", "The light held! {kith} is already telling the new one where you keep the snacks."),
            S(Rest, At(g.Camp), "", 1, $"Rest at the {g.Camp} aetheryte", "Any aetheryte will do. Sit down, breathe out, and everyone's as good as new."));
        yield return Q("p-carter" + H, 0, "Good Morning, Post", "A carter up the road is being very polite to a gatepost.", 80, [("salve", 2)],
            ["There's a man up the road wishing a gatepost good morning. I think he means it for us."],
            ["Tallow: He can't see one of them, you know. He's said good morning every day for thirty years, just in case."],
            S(Talk, At(g.Cart), "hodge", 1, $"Meet the carter at {g.Cart.Replace("The ", "the ")}",
                $"Morning! And good morning to your... tall... Is it tall? Hodge Tolliver, carter. {g.HodgeLot}", "Only the bird won't go past that bend, so there's kith on the track. I can see them, of course. But you tell me what they look like."),
            S(Watch, field, "", 1, "Watch a wild kith and don't disturb it", "Two eyes, no manners, very pleased with itself. He'll love that."),
            S(Win, field, "", 2, "Clear two wild kith from Hodge's road", "Nobody's hurt. Kith battle the way puppies do, to find out who everyone is."),
            S(Talk, At(g.Bend), "hodge", 1, $"Tell Hodge about it at {g.Bend.Replace("The ", "the ")}",
                "Very pleased with itself, ha! That's just how I'd have put it.", "They can have the verge and I'll have the ruts. Here, for your trouble. I'm at Gridania's landing by nightfall, if you're passing."));
        yield return Q("ps-post" + H, 0, "Slightly to the Left", "Hodge is sure that somebody rides with him. He would like to know who.", 70, [("paper", 3), ("salve", 1)],
            ["Hodge would like a word. He's being shy about it, at the top of his voice."],
            ["Tallow: He looked a yard to the left the whole time. I didn't like to say."],
            S(Talk, At(g.Bend), "hodge", 1, $"Talk to Hodge at {g.Bend.Replace("The ", "the ")}", g.PostAsk),
            S(Befriend, field, g.PostKith, 1, $"Befriend a {g.PostKith} in {g.FieldName}", g.PostGot),
            S(Bring, At(g.Bend), g.PostKith + "/hodge", 1, $"Bring the {g.PostKith} to Hodge", g.PostShown)) with { Side = true, After = "p-carter" };
        yield return Fight(Q("p-blink" + H, 0, "Two Short, One Long", "There's a dead lamp by the road. Tallow would rather not discuss it.", 100, [("paper", 5), ("salve", 1)],
            ["There's an old lamp a little further on. It's been out for years. We needn't stop."],
            ["Tallow: The Shroud, then. There's an Elder there who's older than the road, and she might know who's blinking.", "Tallow: I'm sure it's nothing. I say that about most things."],
            S(Reach, At(g.Lamp), "", 1, $"Look at the old lamp at {g.Lamp.Replace("The ", "the ")}", "It blinked. Two short, one long. It hasn't done that in fifty years, and it did it at you."),
            S(Talk, At(g.Lamp), "tallow", 1, "Ask Tallow about the lamp",
                $"That's a lamp of the Wickway. {g.LampLook}", "Forty Keepers used to step from lamp to lamp, right across the land, quick as a sneeze. Then one night they all went dark, and I certainly couldn't say why.", "Two short, one long? It means 'are you there'. Shall we walk?"),
            S(BeatRival, At(g.Gate), "etta", 1, $"Battle the girl at {g.GateName}",
                $"You're a Keeper! I'm a Keeper! {g.EttaFirst}", "Etta Quick. This is Dash. I'm getting all eight sigils before anybody else, and you're anybody else. Go!"),
            S(Talk, new(132, "Airship Landing"), "hodge", 1, g.Way,
                "You made it! And your... yes, there they are. Good evening, all.", "The young lady left word. 'One-nil, but only just, and I'd had no lunch.' She said you'd know who's one.", "She's gone north to look at thickets. Big step, that girl. Leaves a lot on the ground.")), (10, 5), (4, 6));
    }

    // --- Chapter 1: the Shroud ---
    static IEnumerable<Quest> One()
    {
        yield return Q("c1-ring", 1, "What's at the Root", "A man with a long string is counting thickets, and disapproves of every one.", 90, [("paper", 5)],
            ["North out of Old Gridania, there's a man tying string round the scenery. I'd like to know why."],
            ["Tallow: A lantern in every one. Fancy that. I'm not being quiet, this is just how I sound when I'm not talking."],
            S(Talk, new(154, "Treespeak"), "pace", 1, "Find the man with string at Treespeak",
                "Ambrose Pace, surveyor of roads. You are the ninth Keeper I have met, and the second who looked where they were going.", "Item one: the Wickway, forty lamps, none lit. Item two: thickets, two hundred and six, all new since. I dislike item two.", "They are eating my road. Kindly walk into three, and tell me what's at the root."),
            S(StepKind.Thicket, new(154), "", 3, "Look inside 3 North Shroud thickets", "There's a ring in the ground, right at the root. An old, rusty one, just the size of a lantern's foot."),
            S(Talk, new(154, "Eugenia's Spire"), "pace", 1, "Report to Pace at Eugenia's Spire",
                "A lantern's foot. In all three. Then I am right: the light went out of my lamps, and this stuff grew over whatever was left.", "I shall ask Oldmother Bramble for leave to cut them. The light must still be in there. One could fill a lamp with it."));
        yield return Q("c1-hearth", 1, "Round Nothing", "The kith keep gathering round something. Go and see what, and don't make a fuss.", 90, [("salve", 2)],
            ["Before anybody cuts anything, let's ask the residents. Quietly. They're better at it than we are."],
            ["Tallow: Kith grow to fit their light, you know, like a carp in a pond. Yours have grown nicely, so somebody must trust you."],
            S(Talk, new(154, "Fallgourd Float"), "tallow", 1, "Meet Tallow at Fallgourd Float",
                "Here's the trick to watching: walk up as if you'd come to look at something else. A leaf will do.", "Don't throw anything, don't battle anybody. Just see what they do when nobody's winning."),
            S(Watch, new(154), "", 3, "Watch 3 wild kith, without a battle", "Did you see? They come and go, but they all lean the same way. In, towards the thicket."),
            S(Rest, new(154, "Fallgourd Float"), "", 1, "Rest at the Fallgourd Float aetheryte", "They've curled up round the aetheryte, too. Anything with a bit of a glow."),
            S(Talk, new(154, "Fallgourd Float"), "tallow", 1, "Tell Tallow what you saw",
                "Leaning in, like people round a fire. Only there's no fire. There's a rusty ring, and some grass.", "Something in there still keeps them warm. If our Mr Pace cuts it down, somebody's going to be cold."));
        yield return Q("c1s-leak", 1, "The Leak", "It hasn't rained for a week, and Hodge's cart is wet.", 90, [("paper", 4)],
            ["Hodge has stopped at Fallgourd Float to look underneath his cart. He's been under there some time."],
            ["Tallow: He pays it a biscuit a day. It's more than he pays himself."],
            S(Talk, new(154, "Fallgourd Float"), "hodge", 1, "Ask Hodge about his cart",
                "It's not rained since Sunday and there's a puddle in my cart. I've mended the floor twice, and now there's a puddle on the mend.", "It doesn't leak out, you see. That's what gets me. It gets on."),
            S(Watch, new(154), "Puddlop", 2, "Watch 2 Puddlops in the North Shroud", "Each one carries its own puddle, in case there isn't one where it's going. I think we've found our leak."),
            S(Befriend, new(154), "Puddlop", 1, "Befriend a Puddlop in the North Shroud", "It has a splinter of cart in its shell. Case closed."),
            S(Bring, new(154, "Fallgourd Float"), "Puddlop/hodge", 1, "Bring the Puddlop to Hodge",
                "A passenger! All this time! Good afternoon, madam, and I'm sorry about the hammering.", "Tell her she can ride wherever she likes. I'll put the flour up on the other side.")) with { Side = true, After = "c1-hearth" };
        yield return Fight(Q("c1-score", 1, "One-Nil", "Etta wants her point back.", 110, [("salve", 2)],
            ["South again, by the western way. There's a girl on the path, running on the spot."],
            ["Etta Quick: Fine! One-one. Two-nil. Whatever it is, you're winning, and I'm not upset, this is how my face goes.", "Etta Quick: It's for Gran, all right? She had a lantern once, only she says she never did. If I turn up with eight sigils, she'll have to remember. Bye!"],
            S(Reach, new(148, "Amberscale Rock"), "", 1, "Walk south to Amberscale Rock", "There's string on that thicket, look, and a neat little label. 'Two hundred and eleven. Regrettable.'"),
            S(StepKind.Thicket, new(148), "", 2, "Look in 2 thickets in the Central Shroud", "Another ring, and beside it a wick, trimmed and folded in a leaf. Who tidies up before they're eaten?"),
            S(BeatRival, new(148, "Hopeseed Pond"), "etta", 1, "Battle Etta at Hopeseed Pond",
                "There you are! I've been to the Elder and back. She said I was 'loud'. I'd only said hello.", "I've got a point to get back. Dash, you're last. I mean best. Best for last!")), (10, 11), (27, 11), (4, 12));
        yield return Q("c1-elder", 1, "Older Than the Road", "Oldmother Bramble knows what the thickets are for. You'll have to ask nicely, and then not so nicely.", 130, [("salve", 2), ("tonic", 1)],
            ["Oldmother Bramble's at Bentbranch Meadows. Wipe your feet, and don't say 'old'."],
            ["Oldmother Bramble: Tell the man with the string: no. I was asked to grow over those lanterns, and I gave my word. She was crying at the time, and very polite.", "Tallow: A 'she'. How about that. There's a kiln in the desert that remembers fires, so let's go and bother that.", "Tallow: That sigil's her word that you can be trusted. See how far your light reaches now? Your kith will grow into it."],
            S(Talk, new(148, "Sanguine Perch"), "pace", 1, "Hear Pace out at Sanguine Perch",
                "Refused. I presented her with nine pages and a diagram, and she grew through the diagram.", "She says she'll talk to a Keeper who walks softly. I walk at precisely three miles an hour. I don't see what else there is."),
            S(Rest, new(148, "Bentbranch Meadows"), "", 1, "Rest at Bentbranch Meadows", "She hits like a hedge going downhill. If your best three aren't at level 12 yet, the North Shroud's thickets will see to it."),
            S(Elder, new(148), "0", 1, "Battle Oldmother Bramble by the aetheryte",
                "Oldmother Bramble: You've been under my leaves, and you've seen what's there. At least you wiped your feet."));
    }

    // --- Chapter 2: through the wood to the desert ---
    static IEnumerable<Quest> Two()
    {
        yield return Q("c2-east", 2, "The Long Way Is the Way", "It's a long walk to the desert, and the first half is trees.", 120, [("glass", 3)],
            ["You've a sigil, so Gridania will sell you glass lanterns now. Then it's the desert, and there's a wood in between. There always is."],
            ["Tallow: Why not ride? The Lee keeps to a walk, and so does its light. Airships don't count: you're not moving, the floor is."],
            S(Reach, new(152, "The Honey Yard"), "", 1, "Walk east to the Honey Yard", "Bees! Real ones, on the other side of things. They can't see us either, but they do make you wonder."),
            S(Win, new(152), "", 4, "Win 4 wild battles in the East Shroud", "They're quicker out here, and so is {kith}. You've stopped holding your breath, have you noticed?"),
            S(Talk, new(152, "The Hawthorne Hut"), "etta", 1, "Meet Etta at the Hawthorne Hut",
                "There's a way through the South Shroud. It's quicker, but everything in there is bigger than me.", "I asked Dash if he was scared, and he said no. He said it from inside my hood.", "You do your soft walking thing. I'll do my running thing. Last one to the desert's a turnip!"),
            S(Rest, new(152, "The Hawthorne Hut"), "", 1, "Rest at the Hawthorne Hut aetheryte", "Etta's gone already. Her tea's still warm, and so is Dash's."));
        yield return Q("c2s-candles", 2, "Whoever Is Eating the Candles", "Eleven candles gone in a week, and the crumbs are the wrong shape.", 130, [("moonlit", 2)],
            ["Hodge has parked at the Hawthorne Hut and he's counting his candles. He doesn't like the answer."],
            ["Tallow: He's put one out every night since. He says it's for the light."],
            S(Talk, new(152, "The Hawthorne Hut"), "hodge", 1, "Help Hodge count his candles",
                "Forty candles, I had. Twenty-nine, now. And they're not stolen, they're... sipped.", "I don't mind sharing. I'd just like to be asked."),
            S(BeatRival, new(152), "", 1, "Battle a Keeper in the East Shroud", "They saw it too, they say. Wings like old curtains, round a lamp, very late, with its little feet together."),
            S(Watch, new(152), "Dimmoth", 2, "Watch 2 Dimmoths in the East Shroud", "One sip at a time, and it wipes its mouth. They don't eat light because they're wicked. They're cold."),
            S(Talk, new(152, "The Hawthorne Hut"), "hodge", 1, "Tell Hodge who it was",
                "Cold? Oh. Well, that's different, isn't it? You don't lock the door on somebody who's cold.", "Right. Twenty-nine candles. That's a month, if I go to bed early.")) with { Side = true, After = "c2-east" };
        yield return Q("c2-folded", 2, "Folded Handles", "Everything in this wood is stronger than you. Mind your manners and keep walking.", 130, [("glass", 2)],
            ["Quarrymill next, by the south road. The kith there are too big to argue with, so don't."],
            ["Tallow: Nobody folds the handle down when they're running away. I'd stop and think about that, but it's getting dark, and I'm the lamp."],
            S(Rest, new(153, "Quarrymill"), "", 1, "Walk south and rest at Quarrymill", "Well walked. The thickets here have edges, and edges are free."),
            S(Watch, new(153), "", 1, "Watch a wild kith in the South Shroud", "It's seen you. It's decided that you're a shrub. Softly, now, and go on being a shrub."),
            S(Rest, new(153, "Camp Tranquil"), "", 1, "Rest at Camp Tranquil", "It's quiet past here. Somebody came this way before us, a long time ago, and sat down in a ring."),
            S(Reach, new(153, "Lower Paths"), "", 1, "Look for the old ring at the Lower Paths", "Seven lanterns, in a circle, under the oldest thicket I've seen. Wicks trimmed. Every handle folded down."));
        yield return Q("c2-cairn", 2, "It Used to Be a Signpost", "Pace has lost the road. Something small and round may remember it.", 150, [("salve", 3)],
            ["South, and out of the trees at last. Our Mr Pace is at Highbridge, shouting at a map."],
            ["Tallow: Did you hear? He's never thanked a rock before. He's coming along."],
            S(Talk, new(145, "Highbridge"), "pace", 1, "Talk to Pace at Highbridge",
                "Seven, with folded handles? That is... tidy. I should have preferred it untidy.", "The lamps were all fired in one kiln, somewhere west of here. There were cairns to mark the way, and some fool has moved them."),
            S(Befriend, new(145), "Cobblet", 1, "Befriend a Cobblet in Eastern Thanalan", "A cairn that got tired of marking the path, and went for a walk. It still knows the path, mind."),
            S(Bring, new(145, "Camp Drybone"), "Cobblet/pace", 1, "Bring the Cobblet to Pace at Camp Drybone",
                "You mean to tell me that my milestone has feet? That is absurd. It is also pointing due west, and it's correct to the yard.", "Thank you, um. Thank you, stone."),
            S(Rest, new(145, "Camp Drybone"), "", 1, "Rest at the Camp Drybone aetheryte", "The stone's gone to sleep on his boots. He's pretending that he hasn't noticed."));
        yield return Fight(Q("c2-elder", 2, "What the Kiln Kept", "One old kiln made every lamp on the road. It counted them out, and it counted them home.", 180, [("glass", 3), ("tonic", 1)],
            ["Over the ridge, and can you smell warm bricks? I was made there, you know. Forget I said that."],
            ["Hearthkeep: Forty lights I made, and in one night forty went out. I felt each one, as you feel a stair that isn't there.", "Hearthkeep: A flame that's blown out jumps. These did not jump. They were set down, gently, all at once.", "Tallow: Set down. Not taken. That's worse, isn't it? You can chase a thief."],
            S(BeatRival, new(141, "The Clutch"), "etta", 1, "Battle Etta at the Clutch",
                "Turnip! I've been here since yesterday. I'd have done the Elder already, but it told me to sit down and get warm first.", "Sit down! There are six more after this! Come on, quick one, before my feet notice."),
            S(Rest, new(141, "Black Brush Station"), "", 1, "Rest at Black Brush Station", "That kiln's been warming up for years. If your best three aren't at level 18 yet, try the thickets back in Eastern Thanalan."),
            S(Elder, new(141), "1", 1, "Battle Hearthkeep by the aetheryte",
                "Hearthkeep: You have come a long way on foot. Good. Fires don't trust anyone who arrives in a hurry.")), (10, 17), (27, 17), (4, 18));
    }

    // --- Chapter 3: the southern desert ---
    static IEnumerable<Quest> Three()
    {
        yield return Q("c3-dash", 3, "Nobody Behind Her", "Etta has found a faster way to travel. It has one thing wrong with it.", 200, [("patient", 3)],
            ["South, then, to the Standing Judge. It's been waiting for a good argument since before there were chairs."],
            ["Tallow: The light keeps to a walk. Ride, and it trails out behind you, and they drop out of it one by one.", "Tallow: He never thought she'd left him. He thought that he was minding the spot."],
            S(Talk, new(141, "Sagolii Gate"), "hodge", 1, "Meet Hodge at the Sagolii Gate",
                "Your friend went by on a hired bird, going like the clappers! I said good morning to her, and good morning to hers.", "It's a funny thing. You get a feeling, when there's somebody there to say it to. I didn't get the feeling."),
            S(Talk, new(146, "Little Ala Mhigo"), "etta", 1, "Find Etta at Little Ala Mhigo",
                "I was winning. I was so far ahead that I looked round to say so, and there was nobody there.", "There's been nobody there since the gate. I don't know what the score is. Please will you help me look?"),
            S(StepKind.Thicket, new(146), "", 3, "Look for Dash in 3 thickets", "There. In the last bit of light, sat up straight, facing the way she went. Hello, Dash."),
            S(Talk, new(146, "Burnt Lizard Creek"), "etta", 1, "Take Dash to Etta at Burnt Lizard Creek",
                "You waited! You daft fish, you've got sand in everything! I'm sorry. I'm sorry, I'm sorry.", "I counted all of it, you know. Every single thing except him.", "Can we walk with you a bit? At your speed. It's a nice speed."));
        yield return Q("c3-elder", 3, "A Good Argument", "Pace versus the thickets. The Standing Judge will hear both sides, however long they take.", 230, [("silver", 2), ("salve", 2)],
            ["Our Mr Pace has dressed up. He's got a folder. Oh dear, he's got a second folder."],
            ["The Standing Judge: Handles folded. Wicks trimmed. A thing that's stolen isn't left so neatly. I find that these lanterns were given.", "Ambrose Pace: Given? To whom? Nobody gives away a road.", "The Standing Judge: Ask the one who carried them home that night. He lives in the sea. He's very wide.", "Tallow: Limsa, then. Back up to Ul'dah and over the water."],
            S(Talk, new(146, "Broken Water"), "pace", 1, "Hear Pace's case at Broken Water",
                "Exhibit one: a dark road. Exhibit two: a thicket on every lantern. Exhibit three: people who can't get home by nightfall.", "My sister lives in Coerthas, four days off. With the lamps lit, she'd be a sneeze away. I should just like to know who did it."),
            S(BeatRival, new(146), "", 1, "Battle a Keeper: Pace's expert witness", "A strong witness, that. Went to pieces under questioning, mind."),
            S(Watch, new(146), "", 2, "Watch 2 wild kith for the other side", "Fat, warm, and fast asleep. If the thickets are eating anybody, they're doing it very badly."),
            S(Rest, new(146, "Little Ala Mhigo"), "", 1, "Rest at the Little Ala Mhigo aetheryte", "Etta's counting Dash's fins. Twice, to be sure."),
            S(Elder, new(146, "Little Ala Mhigo"), "2", 1, "Battle the Standing Judge",
                "The Standing Judge: I have read both folders. One of them was a sandwich. Let us hear from the Keeper."));
    }

    // --- Chapter 4: over the water ---
    static IEnumerable<Quest> Four()
    {
        yield return Q("c4-maud", 4, "I Never Had a Lantern", "Etta's gran is a laundress, and has never been anything else. Just ask her.", 240, [("silver", 2)],
            ["The airship goes to Limsa. Etta's gone on ahead, on foot, to the ramp, which I call progress."],
            ["Tallow: Did you see how high she reached? That's just where you'd hang one."],
            S(Talk, new(129, "Limsa Lominsa Aetheryte Plaza"), "etta", 1, "Meet Etta at the Limsa aetheryte",
                "So, Gran's lovely, only don't mention lanterns. Or kith. Or the snail.", "What snail? Exactly. Perfect. You're a natural."),
            S(Talk, new(129, "Hawkers' Round"), "maud", 1, "Meet Maud at Hawkers' Round",
                "You're the one who found her fish. Sit down. Not there, that's clean.", "Lantern? I never had a lantern. I've been a laundress for fifty years, and before that I was... before that I was young.", "You've got arms. I do the sheets for Costa del Sol, so you can meet me off the ferry and carry a basket."),
            S(Reach, new(137, "Ferry Docks"), "", 1, "Take the ferry to Costa del Sol", "That rock by the jetty has a rope tied to it. That rock by the jetty just blinked."),
            S(Watch, new(137), "Harbourne", 1, "Watch a Harbourne in Eastern La Noscea", "They like company, and they don't hurry. The one at Maud's jetty has never once left it."),
            S(Talk, new(137, "Ferry Docks"), "maud", 1, "Meet Maud at the ferry docks",
                "That snail? I tell it to shoo every morning. Every evening it walks me to the boat.", "What about my hand? It goes up at dusk, as if there were a hook. It's rheumatism. Pass me that pillowcase."));
        yield return Q("c4s-line", 4, "Standing Up by Themselves", "Something has got into the washing, and the sheets have begun to walk.", 220, [("starbell", 1), ("salve", 1)],
            ["Maud's shouting at a pillowcase. I'd go, if I were you. I'd go myself, but I'm flammable."],
            ["Tallow: It isn't a terrible hat."],
            S(Talk, new(137, "Ferry Docks"), "maud", 1, "Ask Maud about the washing",
                "My sheets have been standing up by themselves since Tuesday. I folded one, and it bit me.", "It'll be weather. Go and tell the weather to stop."),
            S(Win, new(137), "Storm", 2, "Beat 2 wild Storm kith by the washing", "They only wanted somewhere dry to sit. It's hard to be cross with a pillow full of quills."),
            S(Bring, new(137, "Ferry Docks"), "salve/maud", 2, "Bring Maud 2 salves for her hands",
                "What's this for? My hands? Nobody's done that since... Give it here.", "There was somebody. She'd do the backs first, and then the thumbs. She had a terrible hat.", "Well, that's enough of that. These won't fold themselves. Not any more, they won't.")) with { Side = true, After = "c4-maud" };
        yield return Fight(Q("c4-elder", 4, "What You Carry", "Long Tide took forty people home one night, and has never told anyone what they said.", 280, [("silver", 3), ("salve", 2)],
            ["Long Tide's up at Wineport. It's a walk, a ferry, and another walk. The last long one, if you're good."],
            ["Long Tide: Forty of them, one wet night, all on my back. They wept the whole way, and not one asked me to turn round.", "Long Tide: They had given their lights back, they said. I did not ask to whom. One doesn't, when people are crying.", "Long Tide: Now, yours. You drag it behind you like a net. Hold it in front, little one, the way you'd carry soup.", "Tallow: And that's riding, that is! Sit up straight, soup in front, and nobody gets left on the road."],
            S(Talk, new(137, "Costa del Sol"), "pace", 1, "Talk to Pace at Costa del Sol",
                "'Given'. I have thought about 'given'. Given is not the same as gone.", "I have bought some glass, and I'm going up to Bronze Lake. Good day, and please don't follow me."),
            S(BeatRival, new(137, "Hidden Falls Docks"), "etta", 1, "Battle Etta at the Hidden Falls Docks",
                "We walked the whole way! And look at Dash, he's enormous! He just needed somebody to look at him.", "One battle, for Gran's sake. She's watching from the ferry. She says she's not."),
            S(Rest, new(137, "Wineport"), "", 1, "Cross the river and rest at Wineport", "That isn't a wave, over there. It's him. He's having a think."),
            S(Elder, new(137, "Wineport"), "3", 1, "Battle Long Tide",
                "Long Tide: You smell of soap. There was one that night who smelled of soap.")), (11, 31), (28, 32), (6, 33));
    }

    // --- Chapter 5: the turn ---
    static IEnumerable<Quest> Five()
    {
        yield return Q("c5-lamp", 5, "Lamp One, Lit", "There's a light on the hill above Bronze Lake. There hasn't been one since before you were born.", 260, [("moonlit", 3)],
            ["Up the hill from Wineport, at a trot if you like. There's a light up there. There shouldn't be."],
            ["Tallow: That's why nobody hurries your light along, {name}. They did, once, and it came out of the kith."],
            S(Talk, new(139, "Camp Bronze Lake"), "pace", 1, "Find Pace at Camp Bronze Lake",
                "It's lit! Lamp one of forty! I opened a single thicket, just one, and there it all was, like honey.", "I stepped from here to the ferry and back before my tea was cool. People can go home, do you see? On the same day!", "Some of the kith have come to look at it. They seem a little... It's the light. It's the angle of the light."),
            S(Watch, new(139), "Menhirn", 2, "Watch 2 Menhirns in Upper La Noscea", "You can see the hill through that one. It's four tons of rock. That isn't the angle of the light."),
            S(Talk, new(139, "Zelma's Run"), "tallow", 1, "Ask Tallow for the truth at Zelma's Run",
                "I've seen this before. Every lamp on the road burned kithlight, and nobody had asked the kith. They got thinner and thinner, until you could see the fence through them.", "And the road was so useful. So forty Keepers put their lanterns down on the same night, or not one of them would have.", "I should have told you at the first lamp. I told you a joke instead."));
        yield return Q("c5-elder", 5, "Shine Back", "Somebody has to tell Pace. It had better be somebody he can see through.", 320, [("kindred", 3), ("tonic", 1)],
            ["He won't believe it from me. Take him someone solid. He's fond of rocks, since that milestone."],
            ["First Morning: I lit that road, and I was so proud of it that I never once looked down.", "First Morning: They asked the snow to take the memory, or somebody would build it again. I kept mine. Someone ought to.", "Ambrose Pace: Then I'll keep it with you. Item one: what I did. I shan't need an item two.", "Tallow: The snow's in Coerthas. And there's a laundress I know who's owed something."],
            S(Bring, new(139, "Camp Bronze Lake"), "Earth/pace", 1, "Show Pace an Earth kith by his lamp",
                "An Earth kith. You couldn't ask for a more solid... Why can I see my boots through it?", "Item one. Item... I haven't got an item one.", "It's out. I've put it out. Please, will you give them the light back? I don't know how."),
            S(StepKind.Thicket, new(139), "", 1, "Carry the lamp's light into a thicket", "Set it down, gently. Look, it's taken root! These were never graves, {name}. They're gardens."),
            S(Rest, new(139, "Camp Bronze Lake"), "", 1, "Rest at the Camp Bronze Lake aetheryte", "The rocks are back to being rocks. He's gone round and apologised to every one. By number."),
            S(Elder, new(139), "4", 1, "Battle First Morning by the aetheryte",
                "First Morning: You carried a light today, and you gave it away. I had forgotten what that looks like."));
    }

    // --- Chapter 6: the snow ---
    static IEnumerable<Quest> Six()
    {
        yield return Q("c6-coat", 6, "Fetch My Coat", "Maud isn't going to Coerthas. She'll need her thick socks.", 300, [("dawn", 3)],
            ["Limsa first. Let me do the talking. No, on second thoughts, you do the talking, and I'll hold the hat."],
            ["Tallow: She asked how far it was, and never why. I think her feet know."],
            S(Talk, new(129, "Hawkers' Round"), "maud", 1, "Ask Maud to come to Coerthas",
                "Coerthas? I'm not going. It's cold, it's miles, and I never had a lantern. Fetch my coat.", "Every night I've put my hand up to that hook. I'd like to know if I'm daft, or if I've been robbed."),
            S(Talk, new(132, "Airship Landing"), "hodge", 1, "Ask Hodge for a ride at Gridania's landing",
                "One laundress, one granddaughter, and one... is there something sat on my axle? The cart's gone down at the back.", "It's a snail? She's brought the snail? Good evening, madam snail. Mind the step."),
            S(Talk, new(155, "Dragonhead"), "etta", 1, "Meet Etta at Dragonhead in Coerthas",
                "I used to think I'd turn up with eight sigils, and she'd remember, and it'd be the best day ever.", "Only what if it's sad? What if she'd rather not? No. She's got her coat on. We ask her. That's all it is, isn't it? You ask."));
        yield return Q("c6-elder", 6, "What the Snow Took", "Whitewhisker taught them how to forget. Perhaps she'll teach one of them how to stop.", 360, [("kindred", 3), ("starbell", 1)],
            ["Whitewhisker's by Camp Dragonhead. She'll pretend that she hasn't noticed you. It's how she says hello."],
            ["Tallow: And there's your Wickway, the right way up. It'll take you anywhere you've been, because a lamp has to know you before you can ask it.", "Etta Quick: She remembered! She remembered everything, and then she told me off about my boots!"],
            S(Talk, new(155, "Skyfire Locks"), "pace", 1, "Look at Pace's lamp at the Skyfire Locks",
                "A new lamp. It takes nothing from anybody. I have been over it eleven times.", "It also doesn't light. There's something the old Keepers knew, and I've read everything they wrote down. They didn't write it down."),
            S(Watch, new(155), "Rimelynx", 2, "Watch 2 Rimelynxes in the snow", "They'll walk round that one drift all day, and never over it. That'll be where she keeps things."),
            S(Rest, new(155, "Camp Dragonhead"), "", 1, "Rest at the Camp Dragonhead aetheryte", "Maud's hand has gone up again. This time she's looking at it."),
            S(Elder, new(155, "Camp Dragonhead"), "5", 1, "Battle Whitewhisker",
                "Whitewhisker: They came to me and said, make us forget. I have only ever taught snow. They were quicker."),
            S(Talk, new(155, "Camp Dragonhead"), "maud", 1, "Stand with Maud",
                "Whitewhisker: Nothing keeps like snow. Here are your years, laundress, just as you left them. Do you want them?", "Pudding. The snail's called Pudding! Fifty years I've told you to shoo, and you've walked me to the boat.", "And you've got to ask them, you great lump! You say 'do you mind?', and then you wait. That's all it ever was.", "Ambrose Pace: Do you mind? ...Oh. It's lit. It's lit, and I can't see through anyone."));
    }

    // --- Chapter 7: the wind ---
    static IEnumerable<Quest> Seven()
    {
        yield return Q("c7-dim", 7, "From the Far End", "Nineteen lamps lit, and then sixteen. Somebody is putting them out, and being very neat about it.", 340, [("patient", 4)],
            ["Step over to Bronze Lake, now that you can. Our Mr Pace is counting, and I don't like how it's going."],
            ["Tallow: Not eating it. Carrying it. So who's it for?"],
            S(Talk, new(139, "Camp Bronze Lake"), "pace", 1, "Talk to Pace at Camp Bronze Lake",
                "Nineteen lamps, all asked, all willing. This morning, sixteen. They're going dark from the far end, in order. I'd admire it if I weren't frightened.", "The kith aren't thin. I looked first, this time. Ask the Stormwarden, up where the wind comes from."),
            S(Reach, new(180, "Camp Overlook"), "", 1, "Go up to Camp Overlook", "Windy! Somebody up here's shouting at the weather, and I think the weather's shouting back."),
            S(Watch, new(180), "", 1, "Watch a wild kith in Outer La Noscea", "Nice and solid. But look up! A moth, off inland with its cheeks full of light. It didn't swallow, did you notice?"),
            S(Talk, new(180, "Camp Overlook"), "etta", 1, "Meet Etta at Camp Overlook",
                "I could've had this Elder yesterday. We waited for you. We saved you a rock.", "Gran's teaching me how to ask a lamp. I'm awful at the waiting. I did a whole one yesterday, though."));
        yield return Fight(Q("c7-elder", 7, "Late, or Early", "Stormwarden Keth has been holding a letter for a very long time. It's addressed to a lantern.", 400, [("dawn", 3), ("starbell", 1)],
            ["The Stormwarden, then. It says it's got post. Who'd be writing to anybody up here?"],
            ["Etta Quick: Come on, Hat. Nobody sits this one out.", "Tallow: Right. One more was there that night, down in Mor Dhona, in the dark. I never liked to think about it."],
            S(BeatRival, new(180, "The Floating City of Nym"), "etta", 1, "Battle Etta at the Floating City of Nym",
                "Just for fun! I'm not counting any more. Dash is counting, but that's between you and him.", "I'm still going to try and win, though. Obviously."),
            S(Rest, new(180, "Camp Overlook"), "", 1, "Rest at the Camp Overlook aetheryte", "Dash has scored that one a draw. He's very fair."),
            S(Elder, new(180), "6", 1, "Battle Stormwarden Keth",
                "Stormwarden Keth: I've a letter here for somebody with a hat! But the wind says: battle first, post after."),
            S(Talk, new(180, "Camp Overlook"), "tallow", 1, "Be there when Tallow gets his letter",
                "Stormwarden Keth: 'Gone west over the mountains, before somebody builds one there. Don't wait up. Orla.'", "That's my Keeper. Orla Fenn. She built the road, {name}, all of it, and I lit the way for her.", "She put me down on the step and said she'd be back by supper. I waited so long that I grew legs.", "I was going to tell you. I was always just going to, right after the next joke.")), (11, 43), (28, 43), (30, 44), (6, 45));
    }

    // --- Chapter 8: the dark ---
    static IEnumerable<Quest> Eight()
    {
        yield return Q("c8-walk", 8, "All of Us", "No lamp in Mor Dhona has ever been asked, so it's the old way: by road, together.", 380, [("moonlit", 4)],
            ["Northern Thanalan, and then down into Mor Dhona. Everyone's coming. I said they needn't, and they brought sandwiches."],
            ["Tallow: I've told every Keeper to keep it low. I never said what I was afraid of. I'm trying to do better."],
            S(Talk, new(147, "Camp Bluefog"), "hodge", 1, "Meet Hodge at Camp Bluefog",
                "I'm not stopping at home. Everybody I've never seen is going.", "Good evening, all! Was somebody there? No, don't tell me. I'll say that I got it right."),
            S(Win, new(147), "", 4, "Win 4 wild battles in Northern Thanalan", "Look at {kith}. Do you remember when that one tripped over its own feet?"),
            S(Talk, new(147, "Ceruleum Processing Plant"), "pace", 1, "Meet Pace at the Ceruleum Processing Plant",
                "It's Moonhusk who is taking the light. I once cut open a thicket, so I am in no position to shout.", "I have packed an extra sandwich. I don't know what it likes."),
            S(Reach, new(156, "Rathefrost"), "", 1, "Go down to Rathefrost in Mor Dhona", "Not one lamp lit, only us. Keep it l... No. Hold it up, {name}. Let it see that we're coming."));
        yield return Q("c8-elder", 8, "May I Have Some", "Something great and cold lives in the dark at Mor Dhona. Nobody has ever wished it good evening.", 500, [("silver", 5), ("starbell", 2)],
            ["Nobody's going to beat the dark out of it. We're going to turn up with a light, and share it, and not run away."],
            ["Tallow: Oh, look at that! You can see right over the mountains from here. Somebody's got a lamp lit, away out west.", "Tallow: It's blinking. Two short. One long.", "Etta Quick: There's more land over there? I'll race you, {name}! At a walk!", "Tallow: Answer it for me, would you? My hands are shaking. Tell her supper's gone cold, and we're coming anyway."],
            S(Rest, new(156, "Revenant's Toll"), "", 1, "Rest at the Revenant's Toll aetheryte", "Everybody's here. Hodge has laid a place for Moonhusk."),
            S(StepKind.Thicket, new(156), "", 2, "Ask 2 thickets for a little light", "You asked, you waited, and they gave. Now go and battle it, as brightly as you can. That's how kith share a light."),
            S(Talk, new(156, "Revenant's Toll"), "etta", 1, "Talk to Etta at Revenant's Toll",
                "Gran's lit hers! She says it's only so that she can see the sandwiches.", "You go first. I know, I heard me too! Show it what {kith} can do, and we'll all hold ours up behind you."),
            S(Elder, new(156), "7", 1, "Battle Moonhusk",
                "Moonhusk: You have brought a light, and you are not running. Is this a game? I think I remember games."),
            S(Talk, new(156, "Revenant's Toll"), "tallow", 1, "Stay with Moonhusk a while",
                "Moonhusk: I swallowed the road's last fire, so that it would stop burning them. Then it was dark, and nobody came back to share.", "Hodge Tolliver: {name}. There's a moth. There's a great big moth, and she's right THERE. Good evening, madam! Good evening!", "Moonhusk: ...Good evening. Would you say it again?", "That's the sky clear, then. Fifty years I've said to keep it low, {name}. Go on. Take it up."));
    }

    // --- Between quests ---
    /// <summary>What people say when no quest needs them, from a chapter on. They learn things, and it shows.</summary>
    static readonly (string Person, int From, string[] Say)[] later =
    [
        ("etta", 4, ["We walk now. It takes ages! There's so much stuff in between places, did you know?", "Dash goes in front. That's the rule. I can't lose him if I'm behind him.", "I've stopped keeping score. It was quite close, though."]),
        ("etta", 7, ["Gran did four lamps today. I did one! I waited so hard I got a cramp.", "She says I ask too loudly. I said Dash is a bit deaf. He isn't.", "You're walking fast today. Slow down. I'm serious!"]),
        ("maud", 7, ["This is Pudding. Pudding, say hello. That was hello.", "Third hook along. It's where my lantern goes. Mind your head on it.", "I remember all of it now. I'd forgotten how much of it was washing."]),
        ("pace", 6, ["Item one: listen. I'm still on item one.", "I've unpicked all my string. A Puffinch has it now. It's building something, and I'm not going to measure it.", "I asked a lamp this morning, and it said no. So I sat with it. It was a very good morning."]),
        ("tallow", 8, ["No jokes today. Well, one. I'm lighter than I was.", "She'd have liked you. She'd have been far too busy to say so, so I'm saying it.", "It's her hat, if you were wondering."]),
        ("tallow", 9, ["Two short, one long. I do it every evening. So does she, or somebody with very good manners.", "I've put supper on. No hurry.", "Keep it high, that lantern. Humour me."]),
        ("hodge", 9, ["Morning! And morning to YOU. Would you look at those ears!", "I'd got the size all wrong, you know. I'd got everything wrong. They're so much better.", "I still do the gateposts. It seems rude to stop."]),
        ("etta", 9, ["Eight sigils! Gran's got me hanging out sheets, so nothing's changed.", "I've packed for out west. I've packed twice. Can we go? Is it time yet? I'm being so patient.", "Race you to that wall. At a walk!"]),
    ];
    /// <summary>What somebody says when no quest needs them, by the chapter the player is in. Any number past the last chapter means that the story is over.</summary>
    public static string[] Idle(string person, int chapter) => later.LastOrDefault(l => l.Person == person && l.From <= chapter).Say ?? People.FirstOrDefault(p => p.Id == person)?.Idle ?? [];

    // Things Tallow says outside of quests. The number after "closed" and "opens" is the way of travel. "closed" and "capped" are corner notes: one page, under 60 letters.
    static readonly Dictionary<(string, int), string[]> aside = new()
    {
        // To somebody who had kith before the story began: 0 without a sigil, in place of the first steps, and 1 with some.
        [("returning", 0)] = ["There you are, {name}! Don't get up. I'm Tallow, the lantern with the hat, and there's a thing or two I never got round to telling you.", "This is the Lee, the sheltered side of things. Kith live here, and nobody owns them, but {kith} seems to have picked you.", "That glow between you is the only light the Lee has. A lantern's just somewhere to put it, and as yours grows, your kith grow with it.", "There was a road through here once, all lit up. Come for a walk, and I'll show you where it went."],
        [("returning", 1)] = ["There you are, {name}, sigils and all! Everything you had is still yours, and now it comes with a story.", "That glow between you and {kith} lit a whole road once. Your kith will grow as we find out what became of it, so shall we walk?"],
        // The first word from somebody whose own first scene was skipped.
        [("meet:hodge", 0)] = ["Hodge Tolliver, carter. I say good morning to your kith whenever I'm passing. I can't quite see them, but don't let on."],
        [("meet:etta", 0)] = ["Etta Quick! And this is Dash! I'm getting all eight sigils, so don't tell me how many you've got. ...How many?"],
        [("meet:pace", 0)] = ["Ambrose Pace, surveyor of roads. There was one here, with forty lamps, and it went dark. I have been looking into it. With string."],
        [("meet:maud", 0)] = ["Maud Quick, laundress. Yes, Etta's gran. Whatever she's told you about a lantern, I never."],
        // What Tallow could tell somebody whose sigils let them begin at that chapter.
        [("sofar", 2)] = ["What you've missed: there's an old lantern under every thicket, and Bramble was asked to hide them. By somebody in tears."],
        [("sofar", 3)] = ["What you've missed: forty Keepers' lanterns lie under the thickets, all from one night. The old kiln says they were set down, gently."],
        [("sofar", 4)] = ["What you've missed: the old lanterns weren't stolen, they were given. And Etta went riding, lost Dash, found Dash, and walks now."],
        [("sofar", 5)] = ["What you've missed: forty Keepers gave their light away one night, and wept all the way home. And you can ride. Soup in front."],
        [("sofar", 6)] = ["What you've missed: the old lamps burned kithlight, and the kith went thin. So the Keepers stopped. The thickets are that light, growing back."],
        [("sofar", 7)] = ["What you've missed: the forty had the snow take their memories. Etta's gran has hers back, and the lamps burn again, because now we ask."],
        [("sofar", 8)] = ["What you've missed: my Keeper built the road. Orla. She went west, and I've been waiting. There, I said it without a joke."],
        [("otherway", 0)] = ["That one's being difficult, isn't it? Leave it with me. I'm a lamp, and we see round corners."],
        [("closed", (int)Travel.Mount)] = ["Not on that. The light walks, and {kith} walks with it."],
        [("closed", (int)Travel.Teleport)] = ["The lamps are dark. You'd come out where you went in."],
        [("closed", (int)Travel.Fly)] = ["Keep it low. There's something cold up there, looking."],
        [("opens", (int)Travel.Mount)] = ["You can ride now. Sit up straight, soup in front."],
        [("opens", (int)Travel.Teleport)] = ["The Wickway is lit. It'll take you anywhere you've been, as long as you say 'do you mind'."],
        [("opens", (int)Travel.Fly)] = ["The sky's yours, {name}. Wave to the moth."],
        [("capped", 0)] = ["{kith} has filled your light right to the edges."],
        [("ahead", 0)] = ["They're big out here. Walk, look, enjoy yourself, but not one of them will follow a light this small yet."],
    };

    // --- Everything ---
    public static readonly IReadOnlyList<Quest> Quests = [.. grounds.SelectMany(Prologue), .. One(), .. Two(), .. Three(), .. Four(), .. Five(), .. Six(), .. Seven(), .. Eight()];
    /// <summary>The kith somebody brings to a story battle, or none.</summary>
    public static (int Species, int Level)[] Team(string quest) => teams.GetValueOrDefault(quest) ?? [];
    /// <summary>What is said at a step, page by page. Empty when nothing is. Step -1 is the offer, and step Steps.Length the thanks. "Name: " in front of a page means somebody else speaks it.
    /// Also "returning" with 0 or 1, "otherway", "capped", "ahead" and "meet:" + person with 0, "closed" and "opens" with a way of travel, and "sofar" with a chapter.</summary>
    public static string[] Lines(string quest, int step) => aside.TryGetValue((quest, step), out var a) ? a : said.TryGetValue(quest, out var s) && step >= -1 && step + 1 < s.Length ? s[step + 1] : [];
}
