# Battle, capture, growth and spawns

The director's brief (0.4.0): **combat works like Temtem; capturing, levelling, spawns and the overall balance work like Pokémon.** We follow how those systems *work*. Every name, creature, move, item, word, picture and sound stays our own.

## Combat
- Two spots a side. You choose for both, then everyone acts. One kith alone fields one. Wild groups are one or two.
- Order: `Pace.First` moves, swaps, items, lanterns, rests, then moves by Swift x pace (Low 0.5, Normal 1, High 1.5, VeryHigh 1.75), then `Pace.Last`. Ties are settled by an arrow that changes hands.
- **Nothing in a fight is random**: no misses, no critical hits, no damage rolls. Only lanterns, running away and wild kith's whims are.
- Damage = (7 + level / 200 x power x attack / defence) x element x same-element 1.5 x traits. Might against Ward, Spirit against Poise.
- Elements: 2x and 0.5x, stacking to 4x and 0.25x.
- **Stamina**: moves cost it. Everyone, benched too, gets 5% + 1 back a turn; resting gives 15% more. It hardly grows with level unless trained, so it matters at every level. It is full again after a battle.
- **Overexertion**: a move you can't afford still works, but each missing point costs Vigor (2 up to level 25, then 3, 4, 5 at most), and that kith must rest next turn. It may swap out, or its turn may go on an item, instead.
- **Hold**: a move with hold N waits N turns after stepping in, the turn of a swap included, and again after each use.
- **Team-up**: a few moves are stronger, and do a little more, when the kith beside their user has the right element. They are occasional by design: about one move in six, hand-picked in `GameData.cs`, never on light, support or heavy moves. Many kith carry none. A good one is a welcome bonus, and a team without any must be able to hold its own.
- **Conditions**: two at most, a third pushes out the oldest. The same one again does nothing. They last set turns, stay through swaps (waiting on the bench), and end with the battle. Chilled twice is Frozen, for 2 turns. Losing any Vigor wakes the Dazed, who are then safe from it until the end of the next turn. Sheltered stops every new condition, good or bad. Weary and Eager cancel out.
- Steps from -8 to 8, a quarter each: up is +25% each, down is 1 / (1 + 0.25n). They stay through swaps, until the battle ends.
- Worn-out kith are replaced at the end of the turn. A side with nobody left loses at once, so order matters.
- Shimmer, Hot Shell and Spore Coat work once a battle for each kith.
- Duels: level 50, no items, decided after 25 turns by who has most kith left, then Vigor percent, then stamina percent, then the arrow.
- What it was measured against, with sources: `docs/reference/turns.md` and `docs/reference/conditions.md`.

### Different on purpose
- **Wild kith hold back** (`WildPower`: 0.56 of their strength at level 1, all of it from 45). Without it a lone first companion loses one fight in three to an equal.
- **Two wild against your last one**: most turns one of them only watches (`LonerMercy`). Losing to numbers isn't a lesson.
- **Hits grow after turn 30**, a tenth more each turn (`LongBattle`), so no battle can go on for ever. Duels end before it starts.
- **Rivals and Elders slip up** now and then; duels don't. With no luck in a fight, a flawless Elder would beat the same team the same way every time. An even team wins about six in ten.
- **Elders** never Fade, and get half as much from healing. There is only one of them, so a short count would settle it, and healing made them last twenty turns.
- **Elders are fair to whoever just follows the story.** Four kith at the levels they arrive with (11, 17, 26, 31, 34, 39, 43, 47), no items: about four first tries in five won, at least half with the least suited starter. `tests/ElderTest` measures it with kith really met on the way, and prints how many wins a level takes nearby.
- **An Elder holds back after beating you** (`Mercy`): she hits 7% softer for each loss to her, 35% at most, and says so (`Zones.Comforts`). With no luck in a fight, a team that loses once would go on losing: before this, 17 in 100 teams with the water starter lost to Oldmother Bramble six times running, and now 2. She stays as hard to wear out. The count is in the save (`ElderLosses`).
- **Ice kith can't be Chilled**, since ours have an element for it. **Frozen always lasts 2 turns**, or one move could shut down a whole side.
- **Running away** always works for the quicker side, and never fails twice. A failed escape is only a delay.
- **One trait per family**, no held gear, and up to six kith in a duel with no bans: enough to choose from for now.
- **Not known, so ours**: replacements come at the end of the turn; a move whose target has gone goes to the one beside it; whoever runs out first loses; the order is swap, item, lantern, rest; Swift is looked at again before each action.

## Capture
Lanterns are bought, thrown, and used up. Pull = (3 x max - 2 x now) / (3 x max) x species rate x lantern x condition (2.5 Dazed or Frozen, 1.5 for other bad ones), up to 255. The light must hold four times, each with chance (pull / 255)^0.1875, and flickers up to three times on the way. An extra bright lantern needs to hold once. A failed throw uses that kith's turn. When two are wild, the other fights on. The caught kith remembers its lantern. How wary each species is, is set by hand in `Upbringing`: 255 for the first commons, 25-45 for the first companions' families, 3 for the mythic, and always less for grown forms.

## Growth
Four xp curves by family (0.8n³, n³, 1.2n³ - 15n² + 100n - 140, 1.25n³). Xp scales with the difference in level; everyone on the team learns, those who stayed out half. Talents 0-31, training 252 a stat and 510 in all, temperaments ±10%. A kith more than two levels behind its foe learns 6% more for each further level, up to 60%. Eight wild fights and a rival in each zone keep a team within ten levels of the road; a dozen and two keep it on or a little ahead.

## Where kith live
- `Spawner.Table(zone, night)` is the whole truth: 6 to 9 species, their share out of 100 and their levels. The last is the rare find. Day and night differ. The field book reads the same tables.
- In the far lands 40 in 100 are kith of that land. Nothing with two elements, and nothing grown, below level 20.
- Pairs: none in zones that start below level 8, then 11 to 33 in 100. Prismatic: 1 in 2048. The mythic is in no table: 1 in 700, at night, in zones that reach level 40.
- **Ordinary kith** (`Packs.cs`, `Habits.cs`): common kith only, never prismatic. Since 0.6 about half as many stand in the open as before, 5 to 8 within 40 yalms with the usual setting, and they gather in and round thickets (`Gathered`, `Open`). They live alone, in pairs, in families or flocks of up to four. Neighbours are often of one kind. Each species keeps its share of the table. `LooksTest` checks every zone, day and night.
- **Hidden meetings** happen only inside thickets (`Footsteps` in `Thickets.cs`): one in every 25 to 40 yalms walked inside, never in the first 4 after stepping in, nor in the first 12 after any battle or running from one. Only steps count, never time. First the growth sways and rustles for about a second. Who comes is the zone's table for the hour, with kith at home in that growth about half as common again; the rare find, pairs, prismatic kith and the mythic keep their usual odds. They come from your own steps, so **they are yours alone**: other Keepers don't see them, and two side by side meet different kith. Nobody jumps out while you are worn out, mounted, trading, talking or busy.
- **Levels** follow the area you are in (`Areas.cs`): the zone's lowest where the road comes in, its highest where it goes on.
- **Special kith**, the zone's rare find, the mythic and anything prismatic, are drawn apart from those by the rules of 0.4, so they are a smaller share of all kith but as many **an hour of play**, for whoever battles and whoever walks. They show from 60 yalms (`SpecialFrom`), prefer thickets three to one (`SpecialGathered`, `SpecialOpen`), and each stays five and a half minutes (`SpecialSeconds`). All of these belong together: `tests/WildsTest` measures an hour of play against 0.4, hidden meetings and all. The table's last line is what is drawn there, and the field book calls it "rare" instead of giving a share.
- "How many wild kith" hides whole groups, nest by nest: few shows half of what normal does, many twice as much, up to 16, 32 and 48 at once. Special kith are never hidden. With the old painter it is 14 at most, and the settings page says so.
- Everybody works out the same groups from zone, instance and clock. Changing any of it means raising `Wire.Version`.
- What they do (`Game/WildLife.cs`) is only for the one watching: at most 8 rays a frame, 24 in the first seconds somewhere new.
- Rivals bring 2 kith at first and 4 to 6 at the end, a shade under the zone's level, with their best one last.

## Glimmer
All in `Shop`: `WildPrize` 10 + level / 4 for each kith, `RivalPrize` 40 + 3 x best level + 5 a kith, `SigilPrize` glimmer and five new lanterns (the eighth gives the only Everlight), `LossCost` grows with level and sigils but never touches the last 100. `Shop.Rest` gives 3 paper lanterns to anyone with none and no way to buy one. At a checkpoint nobody can buy any, so there it asks only whether you have none.

## Code
- `Contracts.cs` types, `Rules/BattleEngine.cs` rules and opponents, `Rules/Lanterns.cs` capture, `Rules/GameData.cs` content, `Rules/Kiths.cs` stats and growth.
- `Resolve(a, b)` takes two actions a side, one per spot. `Target` is seen from the actor: 0 and 1 its own spots, 2 and 3 across.
- Every event says which `Side` and `Slot` it happened to and carries the `View` after it.
