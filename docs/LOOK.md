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
