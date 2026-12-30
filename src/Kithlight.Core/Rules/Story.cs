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
        new("etta", "Etta Quick", 114, new(129, "The Octant"), 0xF2C14E,
            ["Can't stop. Well, I've stopped. Can't stay stopped.", "Three laps of the harbour before breakfast. Dash did four. Show-off.", "Is that your walking speed? No, it's nice. It's very nice."]),
        new("maud", "Maud Quick", 112, new(129, "Hawkers' Round"), 0x8FA9C4,
            ["If it's dirty, put it there. If it's clean, what do you want?", "Wipe your feet. Yes, I know we're outdoors.", "I've a hook by my door that nothing hangs on. Mind your head on it."]),
        new("pace", "Ambrose Pace", 120, new(130, "Emerald Avenue"), 0xB9C2CC,
            ["Good day. You are standing on my line. No, stay. I shall measure around you.", "Item one: boots. Item two: string. Item three: patience, two yards remaining.", "A road isn't finished when it is built. It is finished when it is used."]),
        new("hodge", "Hodge Tolliver", 115, new(132, "Airship Landing"), 0xA9825A,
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
            "Mushrooms for Gridania, and they don't get younger.", "Ivy all over it, and not a drop of oil in it.", "I ran here from the harbour. Well, I flew. Then I ran.", "Meet Hodge at Gridania's airship landing",
            "Gillcap", ["There's one that rides with me. I can't see it, exactly, but it follows the mushrooms, and by noon the whole cart smells of old boots.", "Folk say it's my boots. I'd like it settled."],
            "Oh, that's a ripe one. He's going to be so pleased.", ["Hodge Tolliver: Wait. Wait, there it is! That's him! That isn't my boots at all!", "Hodge Tolliver: Hello, lad. You smell terrible. You've no idea how glad I am."]),
        new("thanalan", 140, "Western Thanalan", "Horizon", "Nophica's Wells", "Hammerlea", "Scorpion Crossing", "The Eighty Sins of Sasamo", "the Eighty Sins of Sasamo",
            "Pots for Gridania. They were whole when I set off.", "Sand up to its middle, and not a drop of oil in it.", "I came by ferry. Then I ran past the ferry.", "Take the airship to Gridania and find Hodge",
            "Statling", ["There's one that rides with me. I can't see it, exactly, but every time I reach for the brake, crack! And my hair stands up till Tuesday.", "Folk say it's dry weather. I'd like it settled."],
            "Don't stroke it. I said don't. Well, now you know.", ["Hodge Tolliver: Which side is it? This si... OW! That's him! That's my lad!", "Hodge Tolliver: Would you look at my hair. I've never been so happy to be bitten by a cart."]),
        new("noscea", 134, "Middle La Noscea", "Summerford Farms", "Tiller's Rest", "The Cookpot", "Seasong Grotto", "Zephyr Gate", "Zephyr Gate",
            "Oranges for Gridania. Eleven boxes. I had twelve, and then I had lunch.", "Salt all down one side, and not a drop of oil in it.", "I live just there! I've been out since dawn. Twice.", "Take the airship to Gridania and find Hodge",
            "Puffinch", ["There's one that rides with me. I can't see it, exactly, but every morning I put my hat down, and when I pick it up it's warm.", "Folk say it's the sun. I'd like it settled."],
            "Mostly feathers and opinions, that one. It'll want his hat.", ["Hodge Tolliver: Hold on. My hat's gone heavy. My hat's gone heavy, and it's telling me off!", "Hodge Tolliver: You sit there as long as you like, sir. I'll buy another hat."]),
    ];
    static IEnumerable<Quest> Prologue(Ground g)
    {
        Spot field = new(g.Field); Spot At(string place) => new(g.Field, place); string H = "@" + g.Home;
        yield return Q("p-light" + H, 0, "You Can See Me", "An old lantern in a hat says you've just become a Keeper.", 60, [("paper", 5)],
            ["Oh! You can see me, {name}. Good. Most people walk straight through me, which is rude, but they don't know any better.", "I'm Tallow. I look after the small lights, and you seem to be one."],
            ["Tallow: Two kith, and nobody cried. You're already ahead of my last Keeper.", "Tallow: Off up the road, then. And keep your lantern low, will you? Never mind why."],
            S(Talk, new(0), "tallow", 1, "Talk to the lantern with the hat",
                "This is the Lee, the sheltered side of things. Picture a hill: one side gets the wind, and the other is where everybody has lunch.", "Kith live here, and nobody owns them. Three followed me this morning, so walk up to the one you like. They're looking at you, too."),
            S(Befriend, new(0), "starter", 1, "Choose a kith to travel with",
                "{kith}! A fine choice, though I'd have said that about any of them. See that glow between you? That's kithlight.", "It's the only light the Lee has. No company, no glow, and nothing to see. That's why everyone else walks through us.", "A lantern is just somewhere to put it. Here are some paper ones: tire a wild kith, toss one over, and if the light holds, you've made a friend."),
            S(StepKind.Thicket, field, "", 1, $"Walk into a thicket in {g.FieldName}", "Nobody planted these. There are more every year. Keep walking, and somebody will come and see who it is."),
            S(Befriend, field, "", 1, $"Befriend a wild kith in {g.FieldName}", "The light held! {kith} is already telling the new one where you keep the snacks."),
            S(Rest, At(g.Camp), "", 1, $"Rest at the {g.Camp} aetheryte", "Any aetheryte will do. Sit down, breathe out, and everyone's as good as new."));
        yield return Q("p-carter" + H, 0, "Good Morning, Post", "A carter up the road is being very polite to a gatepost.", 80, [("salve", 2)],
            ["There's a man up the road wishing a gatepost good morning. I think he means it for us."],
            ["Tallow: He can't see one of them, you know. He's said good morning every day for thirty years, just in case."],
            S(Talk, At(g.Cart), "hodge", 1, $"Meet the carter at {g.Cart.Replace("The ", "the ")}",
                "Morning! And good morning to your kith! What a fine... tall... Is it tall?", $"Hodge Tolliver, carter. {g.HodgeLot}", "Only the bird won't go past that bend, so there's kith on the track. I can see them, of course. But you tell me what they look like."),
            S(Watch, field, "", 1, "Watch a wild kith and don't disturb it", "Two eyes, no manners, very pleased with itself. He'll love that."),
            S(Win, field, "", 2, "Clear two wild kith from Hodge's road", "Nobody's hurt. Kith battle the way puppies do, to find out who everyone is."),
            S(Talk, At(g.Bend), "hodge", 1, $"Tell Hodge about it at {g.Bend.Replace("The ", "the ")}",
                "Very pleased with itself! Ha! That's just how I'd have put it. If I'd been asked.", "They can have the verge and I'll have the ruts. Here, for your trouble. I'm at Gridania's landing by nightfall, if you're passing."));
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
                $"That's a lamp of the Wickway. {g.LampLook}", "Forty Keepers used to look after it. They went from lamp to lamp, all across the land, quick as a sneeze.", "Then one night the whole lot went dark, and nobody knows why. I certainly couldn't say.", "Two short, one long? It means 'are you there'. Shall we walk?"),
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
            ["Tallow: A lantern in every one. Well. Fancy that.", "Tallow: I'm not being quiet. This is just how I sound when I'm not talking."],
            S(Talk, new(154, "Treespeak"), "pace", 1, "Find the man with string at Treespeak",
                "Ambrose Pace, surveyor of roads. You are the ninth Keeper I have met, and the second who looked where they were going.", "Item one: the Wickway, forty lamps, none lit. Item two: thickets, two hundred and six, all new since. I dislike item two.", "They are eating my road. Kindly walk into three, and tell me what's at the root."),
            S(StepKind.Thicket, new(154), "", 3, "Look inside 3 North Shroud thickets", "There's a ring in the ground, right at the root. An old, rusty one, just the size of a lantern's foot."),
            S(Talk, new(154, "Eugenia's Spire"), "pace", 1, "Report to Pace at Eugenia's Spire",
                "A lantern's foot. In all three. Then I am right: the lamps went out, and this stuff grew over whatever was left.", "I shall ask Oldmother Bramble for leave to cut them. The light must still be in there. One could fill a lamp with it."));
        yield return Q("c1-hearth", 1, "Round Nothing", "At dusk the kith all gather somewhere. Go and see where, and don't make a fuss.", 90, [("salve", 2)],
            ["Before anybody cuts anything, let's ask the residents. Quietly. They're better at it than we are."],
            ["Tallow: Kith grow to fit their light, you know, like a carp in a pond. Yours have grown nicely, so somebody must trust you."],
            S(Talk, new(154, "Fallgourd Float"), "tallow", 1, "Meet Tallow at Fallgourd Float",
                "Here's the trick to watching: walk up as if you'd come to look at something else. A leaf will do.", "Don't throw anything, don't battle anybody. Just see what they do when nobody's winning."),
            S(Watch, new(154), "", 3, "Watch 3 wild kith, without a battle", "Did you see? They come and go, but they all lean the same way. In, towards the thicket."),
            S(Rest, new(154, "Fallgourd Float"), "", 1, "Rest at the Fallgourd Float aetheryte"),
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
            ["Etta Quick: Fine! One-one. Two-nil. Whatever it is, you're winning, and I'm not upset, this is how my face goes.", "Etta Quick: It's for Gran, all right? She had a lantern once. She must have, she still reaches for it. She says she never did.", "Etta Quick: If I turn up with eight sigils, she'll have to remember. That's the plan. It's a good plan. Bye!"],
            S(Reach, new(148, "Amberscale Rock"), "", 1, "Walk south to Amberscale Rock", "There's string on that thicket, look, and a neat little label. 'Two hundred and eleven. Regrettable.'"),
            S(StepKind.Thicket, new(148), "", 2, "Look in 2 thickets in the Central Shroud", "Another ring, and beside it a wick, trimmed and folded in a leaf. Who tidies up before they're eaten?"),
            S(BeatRival, new(148, "Hopeseed Pond"), "etta", 1, "Battle Etta at Hopeseed Pond",
                "There you are! I've been to the Elder and back. She said I was 'loud'. I'd only said hello.", "I've got a point to get back. Dash, you're last. I mean best. Best for last!")), (10, 11), (27, 11), (4, 12));
        yield return Q("c1-elder", 1, "Older Than the Road", "Oldmother Bramble knows what the thickets are for. You'll have to ask nicely, and then not so nicely.", 130, [("salve", 2), ("tonic", 1)],
            ["Oldmother Bramble's at Bentbranch Meadows. Wipe your feet, and don't say 'old'."],
            ["Oldmother Bramble: You may tell the man with the string: no. I was asked to grow over those lamps, and I gave my word.", "Oldmother Bramble: Who asked? Ah. She made me promise not to say. She was crying at the time, and very polite.", "Tallow: Asked. By a 'she'. How about that. There's a kiln in the desert that remembers fires, so let's go and bother that.", "Tallow: And that sigil? It's her word that you can be trusted. See how far your light reaches now? Your kith will grow into it."],
            S(Talk, new(148, "Sanguine Perch"), "pace", 1, "Hear Pace out at Sanguine Perch",
                "Refused. I presented her with nine pages and a diagram, and she grew through the diagram.", "She says she'll talk to a Keeper who walks softly. I walk at precisely three miles an hour. I don't see what else there is."),
            S(Rest, new(148, "Bentbranch Meadows"), "", 1, "Rest at Bentbranch Meadows", "Everybody fed? Good. She hits like a hedge. A hedge going downhill."),
            S(Elder, new(148), "0", 1, "Battle Oldmother Bramble by the aetheryte",
                "Oldmother Bramble: So you've looked under my skirts, and seen the lamps. At least you put the leaves back."));
    }

    // --- Chapter 2: through the wood to the desert ---
    static IEnumerable<Quest> Two()
    {
        yield return Q("c2-east", 2, "The Long Way Is the Way", "It's a long walk to the desert, and the first half is trees.", 120, [("glass", 3)],
            ["The desert's that way. There's a wood in between. There's always a wood in between."],
            ["Tallow: Why not ride? Because the Lee keeps to a walk, and so does its light. Best foot forward. Then the other one."],
            S(Reach, new(152, "The Honey Yard"), "", 1, "Walk east to the Honey Yard", "Bees! Real ones, on the other side of things. They can't see us either, but they do make you wonder."),
            S(Win, new(152), "", 4, "Win 4 wild battles in the East Shroud", "They're quicker out here, and so is {kith}. You've stopped holding your breath, have you noticed?"),
            S(Talk, new(152, "The Hawthorne Hut"), "etta", 1, "Meet Etta at the Hawthorne Hut",
                "There's a way through the South Shroud. It's quicker, but everything in there is bigger than me.", "I asked Dash if he was scared, and he said no. He said it from inside my hood.", "You do your soft walking thing. I'll do my running thing. Last one to the desert's a turnip!"),
            S(Rest, new(152, "The Hawthorne Hut"), "", 1, "Rest at the Hawthorne Hut aetheryte"));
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
            ["Tallow: Nobody folds the handle down when they're running away.", "Tallow: So nothing ate the lamps. Somebody put them there. I'd stop and think about it, but it's getting dark and I'm the lamp."],
            S(Rest, new(153, "Quarrymill"), "", 1, "Walk south and rest at Quarrymill", "Well walked. The thickets here have edges, and edges are free."),
            S(Watch, new(153), "Bitterush", 1, "Watch a Bitterush, from a distance", "It thinks that it's a reed. It has thought so for years, and nobody's had the heart. Softly, now."),
            S(Rest, new(153, "Camp Tranquil"), "", 1, "Rest at Camp Tranquil"),
            S(Reach, new(153, "Lower Paths"), "", 1, "Look for the old ring at the Lower Paths", "Seven lanterns, in a circle, under the oldest thicket I've seen. Wicks trimmed. Every handle folded down."));
        yield return Q("c2-cairn", 2, "It Used to Be a Signpost", "Pace has lost the road. Something small and round may remember it.", 150, [("salve", 3)],
            ["Out of the trees at last! That's Highbridge ahead, and that's our Mr Pace, shouting at a map."],
            ["Tallow: He thanked it. Did you hear? He's never thanked a rock before. He's coming along."],
            S(Talk, new(145, "Highbridge"), "pace", 1, "Talk to Pace at Highbridge",
                "Folded handles. Seven. Hm. That is... tidy. I should have preferred it untidy.", "The lamps were all fired in one kiln, somewhere west of here. There were cairns to mark the way, and some fool has moved them."),
            S(Befriend, new(145), "Cobblet", 1, "Befriend a Cobblet in Eastern Thanalan", "A cairn that got tired of marking the path, and went for a walk. It still knows the path, mind."),
            S(Bring, new(145, "Camp Drybone"), "Cobblet/pace", 1, "Bring the Cobblet to Pace at Camp Drybone",
                "You mean to tell me that my milestone has feet. Item one: that is absurd. Item two: it's pointing west.", "Due west, to the Black Brush, and it is correct to the yard. Thank you, um. Thank you, stone."),
            S(Rest, new(145, "Camp Drybone"), "", 1, "Rest at the Camp Drybone aetheryte"));
        yield return Fight(Q("c2-elder", 2, "What the Kiln Kept", "One old kiln made every lamp on the road. It counted them out, and it counted them home.", 180, [("glass", 3), ("tonic", 1)],
            ["Over the ridge and into Central Thanalan. Can you smell that? Warm bricks. I was made there, you know. Forget I said that."],
            ["Hearthkeep: Forty lights I made, and in one night forty went out. I felt each one, as you feel a stair that isn't there.", "Hearthkeep: A flame that's blown out jumps. These did not jump. They were set down, gently, all at once.", "Tallow: So they did it themselves. All forty. Now, who'd do a thing like that? And don't look at me, I'm a lantern."],
            S(BeatRival, new(141, "The Clutch"), "etta", 1, "Battle Etta at the Clutch",
                "Turnip! I've been here since yesterday. I'd have done the Elder already, but it told me to sit down and get warm first.", "Sit down! There are six more after this! Come on, quick one, before my feet notice."),
            S(Rest, new(141, "Black Brush Station"), "", 1, "Rest at Black Brush Station", "Etta says it's 'three-one, or two-two if you count the one where I tripped'. I've written that down."),
            S(Elder, new(141), "1", 1, "Battle Hearthkeep by the aetheryte",
                "Hearthkeep: You have come a long way on foot. Good. Fires don't trust anyone who arrives in a hurry.")), (10, 17), (27, 17), (4, 18));
    }

    // --- Everything ---
    public static readonly IReadOnlyList<Quest> Quests = [.. grounds.SelectMany(Prologue), .. One(), .. Two()];
    /// <summary>The kith somebody brings to a story battle, or none.</summary>
    public static (int Species, int Level)[] Team(string quest) => teams.GetValueOrDefault(quest) ?? [];
    /// <summary>What is said at a step, page by page. Empty when nothing is. Step -1 is the offer, and step Steps.Length the thanks.</summary>
    public static string[] Lines(string quest, int step) => said.TryGetValue(quest, out var s) && step >= -1 && step + 1 < s.Length ? s[step + 1] : [];
    /// <summary>What somebody says when no quest needs them, in this chapter.</summary>
    public static string[] Idle(string person, int chapter) => People.FirstOrDefault(p => p.Id == person)?.Idle ?? [];
}
