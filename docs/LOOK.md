# The new look (1 January)

The director, 1 January: "lets scrap the stand alone and lets go back to the ff build. can you improve the graphics of the kiths and the grass and also can you make the grass and the render distance better. also make so the animations are smooth they look like 15 fps".

Kithlight is an FFXIV plugin again. The game of its own is left alone on the branch `game`.

## What was wrong in 0.6.0
- **Movement.** `Stage.Put` posed kith beyond 32 yalms every second frame and beyond 55 every fourth: 15 poses a second at 60. Tails and wings take their angle from `time * (a + b * speed)`, so whenever speed or an attack changes, the whole clock is multiplied anew and they jump. Walkers stop in mid-stride when a frame's rays are spent. Idlers far off are only ticked a few times a second.
- **Kith.** Balls and tubes pushed into each other, each in one flat colour, joined by hard seams, with big cartoon eyes.
- **Grass.** Good near by, but it thins out from some fifteen yalms, its tiles change detail in steps, and everything ends at 90 yalms.

## What it has to become
**Movement:** every kith in sight moves in every frame the game draws, at 30, 60, 144 or 240. Nothing ever jumps: no angle depends on a clock times something that changes. Weight and life: gaits with a real order of feet, a body that answers its steps, tails, ears, wings and hanging things that follow after, easing in and out of everything.

**Kith:** creatures standing in FFXIV's world, not toys laid on top of it.
- The concept art is ours: `/home/claude/concept/NNN.png` shows each kith by number from five sides (south, south-east, east, north-east, north) and its portrait. The director likes this look, above all Kilnox (002). Take anatomy, mood, colours and proportions from there. It is pixel art; do not copy pixels or blockiness, build what it shows in three dimensions.
- One body, not parts: shoulders grow out of the trunk, necks into heads, and joints bend without a seam.
- Real materials with fine detail close up: fur with a direction, feathers in rows, chitin with a sheen, wet skin, cracked stone, bark, horn, metal, crystal, cloth. Calm at a distance, without flicker.
- Small eyes under a brow, a wet highlight, lids. Deep and earthy colours with one strong accent. First stages may be appealing like a real young animal; last ones are powerful.
- Lit by FFXIV's own sun direction and our daylight, darker underneath and where parts meet, a soft edge of light. No black cartoon outline; at most a hint of a darker rim where it helps a kith stand out.

**Grass:** dense, soft and moving like a field in the wind, rooted in the ground, with no visible change of detail. It is there as far as FFXIV shows the land, and thins into the haze instead of ending.

**Distance:** kith can be seen to about 150 yalms, thickets to about 220, as far as the ground there is loaded. Spawns, areas and balance stay exactly as they are: this is about seeing, not about who lives where.

## Limits
- It runs inside somebody's FFXIV. Ours may take about 1.5 ms of processor time a frame and 2.5 ms of graphics card time at 3440x1440 on a good card, less at the lowest setting. Measure before and after; nothing may hitch when a zone is entered. Heavy preparation goes to a worker thread.
- A setting "Detail" (low, normal, high) scales distance, grass and shape detail. Normal is the default.
- docs/RENDERING.md holds the rules about crashes, state and our own code. They all still apply.
- Names, numbers, story, rules, saves and the network do not change.
- Sizes of kith (height in yalms) and where their feet stand do not change.

## Seeing it
Only Windows can run Direct3D, and we have that as a job: push your own branch (`p-something`) to origin and "Draw kith" runs, 4 to 6 minutes. `bash /home/claude/w/pics.sh <run id>` fetches log and pictures to `/home/claude/rt/<run id>/`. Find the run with `gh run list -b p-something`. Never push `main`. Look at every picture yourself, near and far, by day and by night.

## Joints
How a body with real joints is built, so that it moves by itself. `Anim` and `KithRenderer.Pose` belong to the animator; the moving is in `Models/Motion.cs`. Models made of the older parts (Leg, Head, Tail, WingL...) still work, and older parts may sit on a jointed body.

**You give joints and a rest pose, nothing else.** A part's side is the sign of its Pivot.X (+X is the kith's left), legs are ordered by where their feet stand, and links of a chain are counted through their parents. The way of going follows from the number of legs, their length and the speed. Amp is how much of it (1 is normal). Phase is 0 unless the table says otherwise. Only `Jaw`, `Lid` and `Case` use `Part.Axis`; at zero it is the line from side to side.

**Rest pose:** standing easy, facing +Z, soles at y = 0, eyes open, mouth shut, tail in its own curve, wings half open to the sides. Knees and elbows slightly bent, never straight: the bend you sculpt is the way they fold.

| Anim | Parent | What it does | Amp | Phase |
| --- | --- | --- | --- | --- |
| part 0 | | Pelvis and belly: carries everything, rises and sinks with the steps | | |
| `Spine` | part 0, Spine | Bends into turns, twists with the walk, arches in a gallop. 1 to 3 | bend | |
| `Chest` | Spine, part 0 | As Spine, and swells as it breathes. What hangs on it does not swell | bend | |
| `Neck` | Chest, Neck | Takes up what the body does, reaches down to graze and sleep. 1 to 3 | bend | |
| `Skull` | Neck | Stays calm, goes first into a turn, looks about | range | |
| `Jaw` | Skull | Opens to strike, yawn, pant and chew. Pivot at the hinge | radians | |
| `Lid` | Skull | Blinks, sleeps. Pivot in the middle of the eye | radians to shut: + for an upper lid, - for a lower | |
| `Ear` | Skull, Ear | Flicks, lags, lies back in a fight. 1 or 2 links | looseness | |
| `Feeler` | Skull, Feeler | Twitches and trails. 1 to 3 links | looseness | |
| `Hip` | Chest, Spine, part 0 | Top joint of any leg, front or hind | length of stride | added to the gait, radians. Pi on one of two legs: both together, a hop |
| `Knee` | Hip | Folds so that the foot is where it should be | | |
| `Foot` | Knee | Pivot is ankle, wrist or hock. Stays flat where it stands and rolls off over its toes | | |
| `Toe` | Foot | Bends as the heel lifts | radians, .5 is usual | |
| `Arm` `Elbow` `Hand` | Chest, Arm, Elbow | Arms of somebody on two legs: swing against the legs, strike | swing | `Arm`, `Elbow`, `Hand`: added to the swing |
| `WingA` `WingB` `WingC` | Chest, WingA, WingB | Beat one after the other, glide, rise and slam to strike | size of the beat | 0 to 1: how far it folds back along the body on the ground. 0 for moths |
| `Case` | part 0, Chest | Wing cover: opens to fly and to strike. Pivot at its front | radians | |
| `Link` | part 0, Spine, Link | Tail: every link follows the one before a moment late. 2 to 8 | looseness | how far the whole tail is raised, radians, - to let it hang |
| `Hang` | anything, Hang | Cloth, moss, barbels: hangs straight down and swings. 1 to 4 | looseness | |
| `Coil` | part 0, Coil | A snake's body, from behind its head backwards: it lies where the head has been. 6 to 12. Part 0 is the piece behind the neck | size of the wave | |
| `Fin` | anything | Fans slowly | size | offset, radians |
| `Orbit` | anything | A ring that turns about Axis (upright if zero) round its Pivot, slower asleep; lies down flat when its kith faints | radians a second | not used on a jointed body |

**Chains.** Four legs: part 0 > Spine > Chest > Neck > Neck > Skull > Jaw, Lid, Ear. Fore legs Hip > Knee > Foot > Toe on Chest, hind legs on part 0, tail on part 0. Bird: the same with wings on Chest and legs on part 0. Insect: six or eight Hip > Knee > Foot on part 0 or Chest, Skull on Chest, Case and wings on part 0. Snake: Neck > Neck > Skull forward from part 0, Coil backward. Flyer without feet: wings on Chest, `Hover` set. A leg without a Foot ends at the lowest point of its Knee part.

**What comes by itself.** Two legs: walk and run, or hop. Four: walk, trot, gallop. Six and eight: every other leg. Feet are planted in the world and do not slide. Breathing, looking round, blinking, flicking an ear, shifting weight and yawning come at odd times of their own. Drawing back, striking and coming home; recoil; knees first and then over; lying down curled; grazing.

**How it lives, by its body.**
- Sleep: curled (four legs, two or more Spines with the Chest, a tail of three links, a neck, under 1.8 yalms), on its belly (other four-legged ones, insects), hunched (two legs), sitting (two legs and Arms), head drawn in (no legs: snails), in its rings (a snake sculpted that way).
- Where others graze, those that sleep curled sniff about, stretch or wash. For the rest the rules try out how far neck and body must bow until the mouth is in the grass, so a short neck needs no help.
- Two legs hop when the foot is as long as .42 of the leg, there are no wings, and the arms are no longer than the legs.
- Fallen, most lie on their side. Arms without a tail: on the back. Two `Link`s that stand straight up on part 0 are a load (a book, a fan of pages), not a tail: they stay up, and their owner falls on its belly.
- Arms, tails and the wings of hoverers never lie in the ground. The mouth is on the `Jaw` under the `Skull`, or a single `Feeler` in front of it, or the skull.
- A snake sculpted in rings keeps them, because rings that touch melt into each other. If its body is one clean tube with a gap between the rings, give its first Coil a Phase of 1: then it unrolls to go somewhere and rolls up again.
- A blow is there at the moment the battle hands out the harm (`Actor.Strikes`, `Joints.Lands`). What is thrown leaves with it.

**Look at a sculpt moving:** `cd tests/ModelSheet && dotnet run -c Release -- strip 14 out=/tmp/me` draws rows of idle, walk, run, turn, attack, hurt, faint, sleep and graze with the real shader. `view=quarter`, `front`, `back`, `high` or `face`; `rows=walk,sleep`; `level=0` for the finest; `n=` frames, `cell=` pixels, `far=` distance. `ONLY=sculpts` in MotionTest measures every sculpt.

**Try it:** `cd tests/MotionTest && ONLY=strips dotnet run -c Release` draws film strips of wooden puppets to `tests/out/motion_*.png`. Without ONLY it measures that nothing jumps, freezes or slides at 30, 60 and 144 frames a second.
