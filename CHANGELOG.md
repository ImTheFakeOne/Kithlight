# Changelog

## 0.9.2
- The grass keeps still when you turn the camera or zoom. How fine it is now goes by where you stand, not by where the camera swings; plants come and go over twice the way; and they remember their light when they leave the picture.
- Low grass round small kith no longer swings along with the camera.
- Grass bends under your feet at the same pace at any frame rate.
- To try out, and off unless you ask for it: `/kith render scene` draws grass, thickets and kith inside FFXIV's own scene, before its anti-aliasing, with their own depth and movement, so that they flicker far less and frame generation can follow them. `/kith render inside` goes back. It looks a little softer. It has never run outside our tests before, so please tell us what you see.

## 0.9.1
- Kith and grass are now drawn with the very camera FFXIV drew the picture with, taken on the graphics card in the same frame. They no longer lag behind the world or swim when you turn the camera, whatever other plugins do to it.
- Fixed: after standing still for half a minute, the search for the right camera gave up.
- Fixed: one slightly different frame of FFXIV's could take all grass away for three frames.
- `/kith render` now tells how many frames had no grass, and `/kith render frame` records one frame while the camera turns. Both help us to draw the grass inside FFXIV's own scene next.

## 0.9.0
- Grass as far as you can see. The meadow now reaches 1500 yalms, over the hills and up the far mountains, instead of stopping after 200.
- Twice as many plants, up to the chest in the best meadows, with grass in seed and more flowers. No bare earth between them where grass belongs.
- Lawns and flower beds in cities are full, right up to the kerb. Paving, steps, lamps and roads stay clear.
- The places where wild kith live now grow out of the same tall grass, get thinner towards their edge, and only glow faintly at night. None stand on roads, rock or in water.
- Small kith stay in sight in tall grass.
- At night the grass is as dark as the ground it stands on, and takes light from lamps near by.
- Entering a zone no longer makes the game stop for a moment while the map of its grass is read.
- Fixed: now and then, on entering a zone, the grass could fail and stay away until Kithlight was switched off and on.
- "Detail" and the distance of the meadow in the settings decide how much of this your graphics card has to draw.

## 0.8.1
- No more glowing patches in the middle of cities and housing areas. Thickets, where wild kith live, now only grow in open fields. The lawns and flower beds of cities stay.
- The grass is well over half as tall again, and fuller: up to your waist in a good meadow. It gets lower towards roads, so that you can still see where they go.
- Thick grass reaches further before it gets simpler.
- If this costs you frames, set "Detail" or the distance of the meadow lower in the settings.

## 0.8.0
- Grass over the whole world. Wherever FFXIV's own plants grow, a meadow now grows too, from your feet to about 200 yalms, in the colour of the ground it stands on. Roads, rock, floors, water and the ground under houses and bridges stay bare. It needs nothing but your own game files, and nothing in them is changed.
- The grass parts for you and for kith, stays low round small ones, and lies down in battles. Thickets, where wild kith live, still stand out.
- New settings: "Meadow" on or off, and how far it reaches. Housing areas have none for now.
- New screens: warm dark panels in place of blue boxes, FFXIV's own lettering, and names over heads without boxes.
- The settings page shows how long your graphics card works for Kithlight.
- Saving and the first appearance of things no longer cost a noticeable moment.

## 0.7.1
- Switching Kithlight on and walking into a new zone no longer freeze the game for a moment.
- Where kith stand close together, the ground under them no longer goes nearly black, and their shadows no longer darken the shade of trees and walls.
- Kith and thickets took a step towards FFXIV's own look: greens are olive instead of lime, and shells, scales and leaves shine less.

## 0.7.0
- All 51 kith are new. Each one is sculpted in one piece, with its own fur, feathers, shell, stone, scales or glass, and takes the light and the shade of the place it stands in.
- Fur is real hair when you stand close. In sunlight kith cast the shadow of their own body.
- They move with joints now: knees, necks, tails and wings bend, and each kind walks, hops, glides or crawls in its own way.
- Far kith are simpler, but keep their legs, heads and horns.
- Thickets are fuller in all eight kinds, and ferns are no longer nearly black. In a battle the plants lie down round the fighters instead of fading away.
- In battles wide kith get more room, so that nobody hides the one you are fighting.
- New setting "Detail": low, normal or high. Low draws no fur and is the one to try first if your frame rate drops.
- Fixed: the wind in the thickets jumped once an hour.
- Switching the plugin off while it is still loading no longer makes FFXIV wait.
- People and lanterns still look as before.

## 0.6.1
- Kithlight is an FFXIV plugin again, and this is where it goes on.
- Fixed: kith moved as if at 15 frames a second. Far kith only changed their pose every second or fourth frame. Now everyone in sight moves in every frame, at any frame rate.
- Fixed: tails and wings jumped whenever a kith changed speed or attacked, and walkers stopped for a moment in mid-step.
- Other Keepers' kith glide instead of hopping from place to place.
- Kith can be seen from 150 yalms away instead of 90, and far more of them at once: up to 28 with "few", 80 with "normal" and 144 with "many".
- Thickets can be seen from about 220 yalms, as far as FFXIV has loaded the land. They no longer thin out or change in steps as you come closer.
- All eight kinds of thicket have been drawn anew: finer, denser and more natural, in deeper colours.
- Kith themselves still look as before. New ones are being sculpted.

## 0.6.0
- The world is Kithlight's own now. Thickets grow in every zone: eight kinds of strange plants that only Keepers can see, always in the same places for everybody. Walk through one and somebody may jump out. There is always a way round.
- Wild kith you can see live mostly in and around the thickets. The zone's rare finds like it there best.
- A story: eight chapters, with people to meet, side quests, and a mystery about who put the lamps out. Follow it in the new journal in your satchel, or by the tracker below the map. It shows the way, also to the next zone.
- Your kith can only grow as far as your light reaches, and each chapter makes it reach further. At the limit they earn no xp until the story moves on.
- You travel on foot. Mounts, teleport and flying open one by one, at the end of chapters 4, 6 and 8. City aethernet, ferries, airships, duties and Return when you are knocked out always work. "Travel on foot" in the settings switches this off.
- Cities are hubs, with the shop and your den. Any other aetheryte is a checkpoint, where your team can rest.
- FFXIV's named places are areas, each with its own levels. Their names appear as you walk in.
- Keepers who already play keep everything: kith, levels, items and sigils. Each sigil counts as a finished chapter. Without any you begin with the opening of the story, but your kith can already grow to level 16.
- Elders are fairer to every first companion. If you lose to one, it holds back a little more each time you come back.
- After chapter 8 kith can grow to level 100. The story of the far lands is still to come.
- For finding out: /kith travel and /kith thickets tell what is going on.
- Everyone in a shared world needs this version.

## 0.5.1
- Fixed: kith were invisible with "Kith in the world" on. They were drawn too early in FFXIV's frame, and everything after that covered them.
- Kithlight now checks that kith really appear on your screen. If they don't, it changes to another way of drawing by itself and says so in the settings.
- Kith are drawn on the picture that is really shown, also when ReShade and its add-ons put another in its place.
- For finding out: /kith render inside, top, simple or auto chooses the way of drawing until you restart.

## 0.5.0
- Kith are now drawn inside FFXIV's own picture. Walls, trees, furniture and people hide exactly the part that is behind them, and nothing more.
- FFXIV's windows and menus now cover kith, instead of the other way round.
- Shadows and rings lie on the real ground, on steps and slopes too. Kith lean with the slope they stand on, grow up out of the grass, and fade in the distance.
- Many more wild kith, in every zone, by day and by night: usually a dozen or more within forty yalms. They live alone, in pairs, in families and in flocks. They graze, look around, sleep, circle in the air, come to look at you or run off together.
- New setting, "How many wild kith": few for a calmer land, normal, or many for a lively one.
- Bold kith only charge if you stop beside them, one at a time, and leave you in peace for a while after a battle.
- The extra kith are ordinary ones. You meet about as many rare and prismatic kith in an hour as before, and can spot them from further away.
- Names hide together with their kith. In battle, your plates always stay.
- Battles make room for wide kith, so nobody starts hidden behind somebody else.
- Kith are lit by the time of day and the weather, and no longer shine at night.
- New setting, "Kith in the world", with a line below it saying how kith are being drawn. If FFXIV closes while kith first appear, Kithlight starts in a safer way next time.
- For bug reports: /kith render writes down how kith are being drawn.
- Everyone in a shared world needs this version.

## 0.4.0
- New battles, two against two. Moves cost stamina, strong ones need time to get ready, and a few are stronger beside the right partner.
- No more random misses, critical hits or random damage.
- Tallow gives you five short tips in your first battles, each only once.
- You now throw lanterns to befriend wild kith. Buy them at an aetheryte and toss one to a tired kith. It flickers up to three times, and then your new friend stays or breaks free.
- Nine kinds of lantern, for night, first turns, long fights, young kith and more. Elders give you some along with their sigil.
- Some wild kith now travel in pairs, once you are past the first zones.
- Rivals bring at least two kith, and have a lot more to say.
- Every zone has its own mix of common, uncommon and rare kith, different by day and by night.
- Levelling, xp and training have been rebuilt, so your team keeps pace with FFXIV's zones.
- Your kith keep their species, level, moves and names. Leftover lantern oil becomes paper lanterns.
- Everyone in a shared world needs this version.

## 0.3.0
- Fifteen new kith, making 51. Three live in each expansion's lands, from Heavensward to Dawntrail, and nowhere else.
- Your kith now walks the path you took, so it uses the same stairs, doorways and bridges. It walks beside you where there is room.
- Wild kith have tempers. Some are calm, some curious, some shy. Bold ones give a warning, then chase you, slower than you can run.
- Battles choose flatter, clearer ground, and line up properly in tight places.
- Every screen has been redrawn to be easier to read, including on ultrawide monitors. Interface size can be changed in the settings.
- New satchel page, "Where to go": every zone by level, with the ones that suit your team marked.
- Move cards show power, how well the move works on this foe, uses left and what it does.
- The den can be sorted, and every move a kith can relearn is now listed.
- Esc goes back one step at a time. "Leave Kithlight" asks you to press twice.
- Trades are settled in two steps and written to your save first, so a crash or lost connection can't lose or copy a kith.
- If you drop out of a duel you have 20 seconds to come back. Duels now show how long is left to choose.
- Saves keep backups, and a save that can't be read is never written over.
- Fixed: a kith or sigil you had just won could be lost if you mounted, changed zone or walked off straight away.
- Fixed: a save file in use by another program could be replaced by an empty one.
- Fixed: walking away while a rival was greeting you could cost you the battle.
- Fixed: items you had no room for now really are sold for 30 glimmer, and a kith that falls while winning gets its xp.
- Mirehop has been redesigned and is now Bitterush. Any you have keep their level and stats.
- Everyone in a shared world needs this version.

## 0.2.0
- New battle system. Moves have limited uses instead of focus points, with critical hits, statuses that matter, a trait and a signature move for every family, and smarter rivals that swap.
- When a kith is ready to learn a move, you choose which old one it forgets.
- Twelve plain elements: Fire, Water, Plant, Wind, Earth, Ice, Shadow, Light, Storm, Metal, Venom and Mind.
- Levels now go to 100 and follow FFXIV's own zones, expansion by expansion.
- Early zones hold only simple, one-element kith. Stronger and two-element kith begin around level 20.
- Twelve new kith, making 36.
- Hits, health bars and messages now move together, and battles look for open ground where you can see both sides.
- You see the xp and glimmer you earn. Key presses made a moment early are no longer lost.
- Everyone in a shared world needs this version.

## 0.1.2
- Kith no longer vanish when a character stands near them. Only the part truly behind somebody is hidden, following their actual pose.
- Kith and their shadows now also pass behind other players and NPCs.
- The first Elder is fairer to a young team, and later Elders put up more of a fight.

## 0.1.1
- Install and update from the Dalamud plugin window.
- A shared world added in a later update now reaches players who already have Kithlight.

## 0.1.0
- First version: 24 kith, battles in the field, rival Keepers, eight Elders, duels and trading.
