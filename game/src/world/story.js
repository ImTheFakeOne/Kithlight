// What happens in Bidewell and on the Dawdle. Data only: the game reads it, nothing here runs.
//
// PAGE    { who, text, choices? }  who: a person's id, or "" for something you see (no name shown). At most two short sentences.
//         {name} is the player, {kith} the kith in question, {lead} the first of your team.
//         choices: [{ text, reply: PAGE, join? }]  Every answer goes on to the next page. join: true = this answer takes the kith along (step "befriend", target "starter").
// QUEST   id        also the flag that is set when the quest is over
//         name, summary   for the journal
//         side      true = not needed to go on
//         start     { auto } when the game begins | { with: quest } straight after that one | { talk: person } | { reach: mark } on `map`, within about 2 units
//         after     quests that must be over first
//         map       where it starts
//         offer     pages when it starts
//         steps     one after another, see below
//         rewards   { glimmer, items: { key: count } } at the end
// STEP    id        "<quest>.<id>" is set when it is done; maps use those flags for who stands where and which gates are open
//         kind      talk: talk to `target` | reach: come to the mark `target` (thicket: true = step into that thicket) | win: win `count` wild battles | befriend: `count` kith stay
//                   beat: win against the Keeper `target` | bring: talk to `target` with `item`, or with a kith of `species` in your team | watch: stand near a kith, or the mark, for about 3 seconds without disturbing it | light: hold your lantern up to the lamp `target`
//         target, map, zone, count, species   what and where; stand: true = `target` is a kith from the map's `stands`. The pointer goes to the target, else to the zone
//         orBefriend  true = befriending it counts as winning.   has: true = one you already have counts
//         tracker   the line on screen, under 45 characters.   hints: three more, one for each starter still to be found
//         before    pages when you walk up to it.   say: pages when the step is done.   lost: pages when it didn't work out, then try again
//         blink     how the lamp blinks, in lengths: 1 short, 3 long.   pause: seconds of quiet before the answer.   at: the mark to stand at, if not the lamp itself
//         hour      the time of day the game moves on to when this step begins.   card: the title card after it
//         take      an item handed over.   give: an item you get
// LINES   what somebody says when no quest needs them: the LAST entry whose `when` flag is set counts, and each talk takes its next line.
const p = (who, text) => ({ who, text }), see = text => p("", text), ask = (who, text, ...answers) => ({ who, text, choices: answers.map(([t, by, reply]) => ({ text: t, reply: p(by, reply) })) });
const takeAlong = page => { page.choices[0].join = true; return page; };

export const QUESTS = [
  // ------------------------------------------------------------------ the story
  { id: "one-night", name: "Just the One Night", summary: "Hodge's cart has lost a wheel outside Bidewell. You need a bed until it's mended.", start: { auto: true }, map: "bidewell",
    offer: [
      ask("hodge", "That's the wheel gone, then. Bidewell does that. Where was it you were off to?",
        ["Home.", "hodge", "Home keeps. That's the best thing about it."], ["Somewhere new.", "hodge", "Well, you've not been here before, have you?"], ["Nowhere special.", "hodge", "Then we've arrived! And only one wheel down."]),
      p("hodge", "Ask for a bed at the Second Helping, over the bridge. Big house, blue roof, smells of stew."),
      p("hodge", "And good day to your friends. Behind you. Slightly to the left."),
    ],
    steps: [
      { id: "bed", kind: "talk", target: "posy", map: "resthouse", tracker: "Ask for a bed at the Second Helping", say: [
        ask("posy", "Come in, wipe your feet. One night, is it?", ["Just the one.", "posy", "They all say that, love. I said it myself, thirty-one years ago."], ["We'll see.", "posy", "An honest one! I'll find you the good blanket."]),
        p("posy", "Is there anybody with you? Only that's one pair of boots, and four sets of footprints."),
        p("posy", "One's wet, one's scorched my mat, and one's mostly leaves. Go and have a look round while I find a mop."),
      ] },
      { id: "wave", kind: "talk", target: "tallow", map: "bidewell", tracker: "See who's waving under the big tree", say: [
        p("tallow", "Oh, good, you can see me, {name}! Most people walk straight through me, which is rude, but they don't know any better."),
        ask("tallow", "I'm Tallow. I look after the small lights, and you seem to be one.", ["You're a lantern.", "tallow", "I'm a lantern in a hat. It makes all the difference."], ["Since when?", "tallow", "Since about four o'clock. It happens to people, when they stop."]),
      ] },
    ], rewards: { glimmer: 40 } },

  { id: "stowaways", name: "Three Stowaways", summary: "Three kith rode into town on your cart, and each has something of yours. Find out who you'd miss.", start: { with: "one-night" }, map: "bidewell",
    offer: [
      p("tallow", "You're on the Lee now. Picture a hill: one side gets the wind, and the other is where everybody has lunch."),
      p("tallow", "Kith live here, and three of them came in on your cart. They've got your cup, your map and your left glove, so I'd say they've decided."),
    ],
    steps: [
      { id: "choose", kind: "befriend", target: "starter", of: ["kilnit", "skatelet", "burrling"], level: 5, count: 1, map: "bidewell", tracker: "Your cup, map or glove: who has it?",
        hints: ["Something is keeping the baker's oven company.", "Something is swimming round and round by the bridge.", "Something is in Mrs Marsh's beans."],
        // Walk up to one and it shows you what it has. Say no, and it waits. You can look at all three first. The other two stay where they are, for good.
        meet: {
          kilnit: { gift: "cup", pages: [see("A small kiln on legs is sitting by the oven. It has your tin cup in its belly."), takeAlong(ask("", "It takes the cup out, very carefully, and holds it up. The tea is hot.", ["Drink the tea.", "", "It's exactly right. The little kiln watches every sip, and its vents begin to hum."], ["Not just yet.", "", "It puts the cup back in, to keep it warm for you."]))] },
          skatelet: { gift: "map", pages: [see("Something like a kite is swimming round and round, a hand above the water. It has your map, and it has washed it."), takeAlong(ask("", "Everything has come off but one small word in the middle: Bidewell.", ["Take the map.", "", "It loops the loop, soaks you to the knee, and settles at your shoulder as if it had always been there."], ["Not just yet.", "", "It gives the map another rinse, to be sure."]))] },
          burrling: { gift: "glove", pages: [see("A round thing is stuck in the beans, and the beans are stuck to it. So are a clothes peg, a spoon and your left glove."), takeAlong(ask("", "It looks at the glove. It looks at your other hand, hopefully.", ["Offer your hand.", "", "It sticks to that too. You could pull loose, but neither of you tries very hard."], ["Not just yet.", "", "It nods, and a bean falls off."]))] },
        }, say: [] },
      { id: "show", kind: "talk", target: "tallow", map: "bidewell", tracker: "Show Tallow who found you", say: [
        p("tallow", "{kith}! That glow between you is kithlight, and it's the only light the Lee has. No company, no glow, nothing to see."),
        p("tallow", "The other two won't mind. They came for the town as much as for you, and you'll see them about."),
        ask("tallow", "Take these paper lanterns. A lantern's only somewhere to put the glow.", ["Then what?", "tallow", "Then you hold it out, and see who comes. That's the whole of the job."], ["Who had them last?", "tallow", "Forty people. Did I say forty? I meant nobody."]),
        p("tallow", "I've had a word with the north gate. The road's called the Dawdle: it's an hour's walk, and nobody has ever done it in one."),
      ] },
    ], rewards: { glimmer: 60, items: { paper: 5 } } },

  { id: "first-light", name: "Who's in the Grass", summary: "Something has grown right across the north road. Tallow would like you to walk into it.", start: { reach: "foot" }, after: ["stowaways"], map: "dawdle",
    offer: [
      ask("tallow", "See that, right across the road? Nobody planted it, and I'd like you to walk into it.", ["On purpose?", "tallow", "It's only grass. It's who's in the grass that's interesting."], ["{lead} looks keen.", "tallow", "{lead} is standing behind you. But keenly."]),
    ],
    steps: [
      { id: "thicket", kind: "reach", target: "first", thicket: true, map: "dawdle", tracker: "Walk into the thicket on the Dawdle", say: [p("tallow", "They're called thickets, and there are more every year. Keep walking, and somebody will come and see who it is.")] },
      { id: "win", kind: "win", count: 1, orBefriend: true, map: "dawdle", zone: "lane", tracker: "Battle whoever comes out", say: [p("tallow", "Nobody's hurt. Kith battle the way puppies do, to find out who everyone is.")] },
      { id: "friend", kind: "befriend", count: 1, map: "dawdle", zone: "lane", tracker: "Tire a wild kith, then offer a lantern", lost: [p("tallow", "The light didn't hold. Tire it out a little first: nobody makes friends at a sprint.")], say: [
        p("tallow", "The light held! And nobody cried, so you're already ahead of my last Keeper."),
        p("etta", "You're a Keeper! I'm a Keeper! Etta Quick, and this is Dash, and we're in the most tremendous hurry."),
        ask("etta", "I'm getting eight sigils before anybody else. How many have you got?", ["None.", "etta", "Same! So I'm winning on speed."], ["What's a sigil?", "etta", "It's when an Elder says you're all right. Out loud!"]),
        p("etta", "I'll be on the top bridge. Come and lose to me when you've had your lunch!"),
      ] },
    ], rewards: { glimmer: 60, items: { paper: 5, salve: 1 } } },

  { id: "good-morning-post", name: "Civil to a Gatepost", summary: "Hodge is up the road, being very polite to a gatepost. He's lost something small and important.", start: { talk: "hodge" }, after: ["first-light"], map: "dawdle",
    offer: [
      p("hodge", "How do, post. And how do to your friend there! No? The other side, then. How do."),
      ask("hodge", "I'd a new pin for the wheel, and I've dropped it in the meadow. I can see the kith up there, of course.", ["You can't, can you?", "hodge", "Not as such. But I'd hate to tread on one."], ["What are they like?", "hodge", "Oh, you know. Kithy. You tell me, and I'll say if you're right."]),
    ],
    steps: [
      { id: "watch", kind: "watch", count: 1, map: "dawdle", zone: "meadow", tracker: "Watch a wild kith. Go gently, stand still", say: [see("Two eyes, no manners, very pleased with itself. Hodge will want to hear about that.")] },
      { id: "pin", kind: "win", target: "pin-cobblet", stand: true, count: 1, orBefriend: true, map: "dawdle", tracker: "Look for the wheel pin by the fallen log", give: "wheel-pin", before: [see("There's a heap of stones by the log, with a wheel pin on top. The heap has feet."), see("It seems to think that the pin is its hat.")], say: [see("The heap of stones takes its hat off to you. You have the wheel pin.")] },
      { id: "tell", kind: "bring", target: "hodge", item: "wheel-pin", take: "wheel-pin", map: "dawdle", tracker: "Take the wheel pin to Hodge", say: [
        ask("hodge", "Wearing it! As a hat! What was it like?", ["Round. Proud. Stone.", "hodge", "That's my Uncle Bernard. Ha! Did it have his chin?"], ["You'd have liked it.", "hodge", "I did like it. I stood here and liked it the whole time."]),
        p("hodge", "There's a fire halfway up, at the Sit, and it's never out. Have a warm there, and take these for whoever's sore."),
        p("tallow", "He's never seen one of them, you know. He's said how do every day for thirty years, just in case."),
      ] },
    ], rewards: { glimmer: 80, items: { salve: 2 } } },

  { id: "two-short", name: "Two Short, One Long", summary: "There's a dead lamp by the west road. Tallow would rather not discuss it.", start: { reach: "sit" }, after: ["good-morning-post"], map: "dawdle",
    offer: [
      p("tallow", "This is the Sit. Take the weight off, and everybody's as good as new."),
      p("tallow", "East is the Hollow: odd company, but good company. West there's only the road, and an old lamp, and we needn't stop."),
    ],
    steps: [
      { id: "lamp", kind: "reach", target: "lamp", map: "dawdle", tracker: "Look at the old lamp on the west road", say: [see("Taller than you, and cold. No oil, no wick, and something has been nesting in it.")] },
      { id: "light", kind: "light", target: "road-lamp", map: "dawdle", tracker: "Hold your lantern up to the dead lamp", blink: [1, 1, 3], say: [see("The lamp takes one sip of your light. It blinks: two short, one long."), see("Then it's only a lamp again.")] },
      { id: "ask", kind: "talk", target: "tallow", map: "dawdle", tracker: "Ask Tallow about the lamp", say: [
        p("tallow", "That's the Wickway. Forty Keepers used to step from lamp to lamp, right across the Brae, quick as a sneeze."),
        p("tallow", "Then one night they all set their lanterns down and walked home. I certainly couldn't say why."),
        ask("tallow", "Two short, one long. It means 'are you there?'", ["Who's asking?", "tallow", "Nobody. It's a lamp. It's got a loose something."], ["Should I answer?", "tallow", "I think you just did."]),
        p("tallow", "Funny. I've walked past it every day for fifty years, and it never once asked me."),
      ] },
    ], rewards: { glimmer: 100, items: { paper: 3 } } },

  { id: "one-nil", name: "One-Nil", summary: "Etta is on the top bridge, running on the spot.", start: { reach: "bridge" }, after: ["two-short"], map: "dawdle",
    offer: [
      p("etta", "You took ages! I've had a sit, a think and most of an apple."),
      p("etta", "Best of one! Dash, you're last. I mean best. Best for last!"),
    ],
    steps: [
      { id: "beat", kind: "beat", target: "etta", map: "dawdle", tracker: "Battle Etta on the top bridge", lost: [p("etta", "One-nil to me! Have a sit and come back. That's what it's there for.")], say: [
        p("etta", "One-nil! To you. But only just, and I'd had no lunch."),
        ask("etta", "Dash thinks you're all right. He doesn't think that about anybody.", ["Good battle, Dash.", "etta", "He's gone pink! He's blue, and he's gone pink!"], ["What do you think?", "etta", "I think I want my point back."]),
        p("etta", "There's a wood up top with an Elder in it, older than the road. First sigil! Race you. I've started!"),
      ] },
    ], rewards: { glimmer: 120, items: { salve: 2 } } },

  { id: "somebody-home", name: "Somebody's Home", summary: "The road stops at the edge of Softly Wood. It didn't use to.", start: { reach: "brambles" }, after: ["one-nil"], map: "dawdle",
    offer: [
      p("etta", "It's shut! It's a wood. How can it be shut?"),
      p("etta", "I pulled a bramble, and it pulled back."),
      see("Somebody has tied string to it, with a neat little label. 'Thicket 207. New since Tuesday. Regrettable. A.P.'"),
    ],
    steps: [
      { id: "still", kind: "watch", target: "brambles", count: 1, map: "dawdle", tracker: "Stand still, and watch the brambles", say: [see("Nothing happens, for a while, in the way that somebody behind a door is nothing happening."), see("One pale flower opens, a hand away from your lantern.")] },
      { id: "answer", kind: "light", target: "far-lamp", at: "brambles", map: "dawdle", tracker: "Raise your lantern: two short, one long", blink: [1, 1, 3], pause: 2.5, say: [see("You ask it. Are you there?"), see("Far in, past the thorns, where there's no road and nobody to light one, a lamp answers. Two short. One long.")] },
      { id: "home", kind: "talk", target: "tallow", map: "dawdle", tracker: "Talk to Tallow", say: [
        ask("tallow", "Well. Somebody's home.", ["Who?", "tallow", "I'd rather not say. I'd rather not be wrong."], ["Then let's knock.", "tallow", "Tomorrow. It's a big door, and we're all rather small."]),
        p("etta", "Tomorrow! First thing! I'll be here at four!"),
        p("tallow", "Take me back to town, would you? The quick way, by the Sit. I don't feel like talking, and I'd like some company while I don't."),
      ] },
      { id: "silas", kind: "talk", target: "silas", map: "bidewell", hour: 21, tracker: "Go back to Bidewell. Who's by the lamp?", say: [
        p("silas", "Oh! Good evening. I come out for the air, and my hand goes up, and there's nothing in it."),
        ask("silas", "Do you ever feel you've forgotten to hang something up?", ["What was it?", "silas", "If I knew that, I'd have a very different sort of evening."], ["Two short, one long?", "silas", "...Are you there. Now, where did I get that from?"]),
        see("He goes in. Behind him the town lamp, dark for fifty years, blinks once, as if it had been about to say something."),
      ] },
      { id: "bed", kind: "talk", target: "posy", map: "resthouse", tracker: "Go to bed: just the one night", card: { title: "Just the One Night", text: "The road goes on, into Softly Wood." }, say: [
        ask("posy", "There you are. The cart's mended, Hodge says. Off in the morning, are you?", ["One more night.", "posy", "I'll put you in the book. You've got your own page."], ["I should be going.", "posy", "Of course you should. Porridge is at eight, same as the day after."]),
        see("Somebody has got to the good blanket before you. There's room."),
      ] },
    ], rewards: { glimmer: 150, items: { glass: 3 } } },

  // ------------------------------------------------------------------ on the side
  { id: "cat-knows", side: true, name: "What the Cat Sees", summary: "Dot's cat stares at nothing for hours. Dot thinks that it's a something.", start: { talk: "dot" }, after: ["stowaways"], map: "bidewell",
    offer: [
      p("dot", "Tuppence is looking at nothing again. She does it for HOURS."),
      ask("dot", "Gran says cats just do that. I think it's a something. Are you good at somethings?", ["I'm learning.", "dot", "That's all right. I'm only six."], ["The best in town.", "dot", "There's only you in town. So yes."]),
    ],
    steps: [
      { id: "lamp", kind: "reach", target: "lamp", map: "bidewell", tracker: "Find Tuppence by the lamp, up the steps", say: [see("The cat is looking at the dead lamp. She looks at you, and back at the lamp, as if one of you ought to do something."), see("Then she's off, down to the yard behind the lantern shop. It isn't running. It's leaving briskly.")] },
      { id: "yard", kind: "watch", target: "yard-latchling", stand: true, count: 1, map: "bidewell", tracker: "See what she's watching in the yard", say: [see("There's a padlock on Fitch's crate. The padlock has feet, and it's asleep."), see("Tuppence yawns at it, and goes up to the orchard. There's a gap at the far end of the hedge.")] },
      { id: "ring", kind: "watch", target: "ring-a", stand: true, count: 1, map: "bidewell", tracker: "Look behind the hedge above the orchard", say: [see("In the grass there's a ring of rust, just the size of a lantern's foot. Two kith are asleep round it, and now a cat."), see("They lean in, like people at a fire. There isn't any fire.")] },
      { id: "tell", kind: "talk", target: "dot", map: "bidewell", tracker: "Tell Dot about the nothing", say: [
        ask("dot", "What was it? What was the nothing?", ["Friends of hers.", "dot", "I KNEW it. She never said."], ["It's a secret.", "dot", "I'm good at secrets. Everybody tells me theirs, and I tell everybody."]),
        p("dot", "I've unstuck the orchard gate for you, from the top. I had to climb, but don't tell Gran."),
      ] },
    ], rewards: { glimmer: 70, items: { cradle: 1, paper: 3 } } },

  { id: "slightly-left", side: true, name: "Slightly to the Left", summary: "Hodge is sure that somebody rides with him. He would like to know who.", start: { talk: "hodge" }, after: ["good-morning-post"], map: "bidewell",
    offer: [
      p("hodge", "There's one that rides with me. I can't see it, exactly, but every night I put my hat down, and in the morning it's warm."),
      ask("hodge", "Folk say it's the sun. I'd like it settled.", ["I'll find out.", "hodge", "Good. Ask it nicely. It might be shy."], ["Any clues?", "hodge", "Feathers. In my hat, in my tea, and once in a sandwich."]),
    ],
    steps: [
      { id: "find", kind: "befriend", species: 10, has: true, count: 1, map: "dawdle", zone: "lane", tracker: "Befriend a Puffinch on the Dawdle", say: [see("Mostly feathers and opinions, this one. It keeps looking at your head, and sighing.")] },
      { id: "show", kind: "bring", target: "hodge", species: 10, map: "bidewell", tracker: "Bring the Puffinch to Hodge", say: [
        p("hodge", "Hold on. My hat's gone heavy. My hat's gone heavy, and it's telling me off!"),
        ask("hodge", "What does he look like? Is he handsome?", ["Very.", "hodge", "I thought so. You can tell, from the weight."], ["He's cross.", "hodge", "Course he is! Thirty years, and I never said good night!"]),
        p("hodge", "You sit there as long as you like, sir. I'll buy another hat."),
        p("tallow", "He looked a yard to the left the whole time. I didn't like to say."),
      ] },
    ], rewards: { glimmer: 90, items: { paper: 3, salve: 1 } } },
];

export const LINES = {
  hodge: [
    { say: ["That wheel's in the ditch, and I'm not going in after it. We've agreed to give each other time.", "The Second Helping, over the bridge. Say Hodge sent you, and she'll charge you just the same."] },
    { when: "stowaways", say: ["How do, post."] },
    { when: "good-morning-post", say: ["Wheel's on! I could go any time. Tomorrow, say.", "I'm off in the morning. I've been off in the morning eleven times now."] },
    { when: "slightly-left", say: ["Mind the hat, there's somebody in it. Isn't there? Is he still there?", "We've agreed on Tuesdays. He has the hat, and I have a scarf."] },
    { when: "somebody-home", say: ["Off to that wood, are you? Say how do to it from me. All of it, mind."] },
  ],
  posy: [
    { say: ["Supper's at six. It's stew. It has been the same stew since spring, and it's coming along nicely."] },
    { when: "one-night", say: ["That bed's yours, love. For the one night.", "Mr Ambler came for one night. So did the baker, and the baker's oven."] },
    { when: "stowaways", say: ["My mat's stopped smoking. I'm not asking.", "Somebody's been at the stew. They've left a leaf in it, and I'll be honest: it helps."] },
    { when: "two-short", say: ["That old lamp? I had a dream about it once. I was late for something, and I didn't mind."] },
    { when: "somebody-home", say: ["One more night, is it?"] },
  ],
  tallow: [
    { say: ["I'm not waiting for anybody. I'm just standing still, in the direction of the road."] },
    { when: "one-night", say: ["Oven, bridge, beans. Take your time: they've waited since the last hill.", "You don't pick, exactly. It's more that you both stop pretending."] },
    { when: "stowaways", say: ["Mind the thickets. They don't bite, but the residents have opinions.", "Keep it low, that lantern. Humour me."] },
    { when: "first-light", say: ["Water puts out fire, and wears down stone. After that it's mostly manners.", "Kith grow to fit their light, like a carp in a pond. Nobody gets anywhere by shouting at the carp."] },
    { when: "two-short", say: ["It's a loose something. Lamps get them."] },
    { when: "somebody-home", say: ["You go up. I'll stand here a minute, and face that way."] },
  ],
  etta: [
    { say: ["Can't stop! Well, I've stopped. Can't stay stopped!", "Nine laps of the tree before supper. The cat did none, and she's still winning."] },
    { when: "stowaways", say: ["You've got one! Is it fast? It looks thoughtful. Thoughtful's fine!"] },
    { when: "one-nil", say: ["It's not that I mind losing. I just thought there'd be less of it.", "What do you do to a wood? Ring?"] },
  ],
  fitch: [
    { say: ["Lanterns! For the garden, for the porch, for the hat. For decoration, I mean. Nobody lights them.", "I came to sell a lantern to somebody. I forget who. It'll come to me."] },
    { when: "stowaways", say: ["You're the first who's asked for paper ones. Everybody else wants the kind you can put a plant in.", "Fifty years, and not a lamp lit in this town. You'd think that'd be good for business."] },
    { when: "cat-knows.yard", say: ["I bought a padlock for the crate. I don't remember buying a padlock. Good one, though. Can't get it open."] },
    { when: "somebody-home", say: ["I had one light up last night, on the top shelf, all by itself. I've marked it down."] },
  ],
  olwen: [
    { say: ["Bread's at six. It used to be at five, but the oven likes a lie-in."] },
    { when: "one-night", say: ["That oven's gone and lit itself. I'm not complaining. I'm just standing well back.", "I put a bun out for whoever it is. It's never there after, and nor's the plate."] },
    { when: "two-short", say: ["My nan used to leave a light in the window. She'd never say who for. She'd just say, 'manners.'"] },
    { when: "somebody-home", say: ["There's a loaf for you. It came out with a paw print on, so I can't sell it, and I wouldn't."] },
  ],
  silas: [
    { say: ["Lovely tree. I came to look at it for an afternoon, and I must have lost count.", "You haven't seen what I came out here for, have you? No, nor have I."] },
    { when: "stowaways", say: ["It's a nice warm evening. It's only warm just here, by you, isn't it?", "There's a hook by my door, and nothing hangs on it. I dust it. It seems only fair."] },
    { when: "two-short", say: ["Blinked, did it? They do that. No, they don't. Why did I say they do that?"] },
    { when: "somebody-home", say: ["I slept beautifully. I dreamed I was walking somewhere, quick as a sneeze."] },
  ],
  dot: [
    { say: ["I'm drawing the tree, but it won't keep still. Everything else does.", "You talk to nobody a lot. So do I! Is yours nice?"] },
    { when: "cat-knows", say: ["I sat with the nothing after tea. It's warm!", "Don't tell anyone about the ring. I've told everyone already, so you don't have to."] },
    { when: "somebody-home", say: ["Are you staying? Gran's put your name on a hook. You only get a hook if you're staying."] },
  ],
  tam: [
    { say: ["Shh. They're biting. They're not biting. But they're thinking about it.", "That's the Natter. It never stops, so you needn't answer."] },
    { when: "one-night", say: ["Something's washing a map up by the bridge. I'd move, but I've just got this bucket how I like it."] },
    { when: "stowaways", say: ["I had a bite! Then it let go, and I'd swear I heard it say sorry.", "There's a shingle up the Dawdle where puddles sit about on dry days. I don't fish there. It feels like staring."] },
    { when: "somebody-home", say: ["The Natter went quiet last night, just for a breath. It's never done that. I put my rod down."] },
  ],
  marsh: [
    { say: ["You're standing on a bean. You weren't to know. Now you do."] },
    { when: "one-night", say: ["There's something in my beans. It's not eating them. It's wearing them.", "If it's yours, take it. If it isn't, tell it that it's doing the rows very nicely."] },
    { when: "stowaways", say: ["The beans have come up in the shape of a small round bottom. I'm leaving it. It's art."] },
    { when: "two-short", say: ["Those thickets? I never planted them, and I plant everything. Whoever did knows what they're about."] },
  ],
  cat: [{ say: ["She looks just past you, and purrs at it."] }, { when: "cat-knows", say: ["She has nothing to add."] }],
  pip: [{ when: "beat:pip", say: ["Puddles beat fires, and fires beat hedges, and Grandad says I'm not to try hedges.", "That was the best losing I've ever done."] }],
  wenna: [{ when: "beat:wenna", say: ["If you like the odd ones, come back after dark. There's a small owl down here that looks at you as if you'd already asked.", "Eleven pans, four rugs, two kith. Guess which I'd carry twice as far."] }],
};

// The two travellers. Neither has to be battled, and either will battle again once somebody has won or lost.
export const KEEPERS = {
  pip: { before: [p("pip", "Is that a real lantern? Mine's real. It's my grandad's, so it's extra real."), p("pip", "Me and Puddlop and Puffinch against you! I've practised on a hen.")], win: [p("pip", "You're GOOD. Can I tell people that I nearly won?")], lose: [p("pip", "I won? I WON! Do you want to go again? I'd be sad, if it was me.")] },
  wenna: { before: [p("wenna", "I sell pans, and I keep kith. The pans are noisier."), p("wenna", "Whoever loses carries the rugs as far as the bridge.")], win: [p("wenna", "Well. I'll carry my own rugs, then, same as always.")], lose: [p("wenna", "Leave the rugs. You look as though you need a sit more than I do.")] },
};

// What a sign or a shut gate says: props and gates with `text`.
export const SIGNS = {
  "sign-square": "BIDEWELL. Please don't rush.", "sign-south": "THE COAST, 9 miles. Somebody has added: 'It'll keep.'", "sign-north": "THE DAWDLE. An hour's walk. (Two.) (Bring lunch.)",
  "sign-view": "THE LOOKOUT. On a clear day you can see where you were going.", "sign-dawdle": "SOFTLY WOOD, one hour. Bidewell, one minute. Think it over.", "sign-stairs": "THE SIT, up these steps. You're nearly halfway, or you're nearly home.",
  "sign-fork": "LEFT: the road. RIGHT: the Hollow, not the road. Both get there.", "sign-hollow": "THE HOLLOW. Strong company. Mind the mushrooms, they were here first.", "sign-wood": "SOFTLY WOOD. Knock.",
  "notice-board": "LOST: one hat, warm. FOUND: one hat, warm. ROOM TO LET, one night, since spring. CHOIR, Thursdays: we could do with somebody who knows the words.",
  "gate-south": "Hodge's cart is across it, and nobody's in a hurry.", "gate-north": "Latched. There's a note: 'Not on your own.'", "gate-orchard": "Stuck. It would open from the other side, if somebody small climbed over.", "gate-round": "Latched on the far side. The path behind it goes a long way up.",
  "gate-brambles": "Thorns as thick as your wrist, and flowers as pale as breath. It isn't locked. It's listening.",
};
// What you see when you look at a thing: props with `id`.
export const OBJECTS = {
  "your-bed": "It's a very good bed. That's how it starts.", "locked-crate": "Fitch's crate. The padlock looks pleased with itself.", "bare-hook": "A hook by the door, just the height for a lantern. It has been dusted.", "sit-fire": "It's never out, and nobody will admit to feeding it.",
  "town-lamp": "Older than the houses. The steps were built to go round it.", ring: "A ring of rust in the grass, just the size of a lantern's foot.", "hodge-cart": "Three wheels, one opinion.", stones: "Flat, and wet, and a little too far apart. Somebody your size did this for fun.",
  stall: "Beans, honey, one lantern with a fern in it. There's a tin for the money, and a bun for whoever counts it.",
};
export const KEEPSAKES = {
  cup: ["Tin Cup", "Whatever you put in it stays warm. Kilnit won't say how."], map: ["Rinsed Map", "It used to show everywhere. Now it only shows Bidewell."], glove: ["Left Glove", "Slightly sticky. You wouldn't wash it for anything."], "wheel-pin": ["Wheel Pin", "It has been a hat, and it was happy."],
};
