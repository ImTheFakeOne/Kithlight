# Battle, capture, growth and spawns

The director's brief (0.4.0): **combat works like Temtem; capturing, levelling, spawns and the overall balance work like Pokémon.** We follow how those systems *work*. Every name, creature, move, item, word, picture and sound stays our own.

## Combat
- Two spots a side. You choose for both, then everyone acts. One kith alone fields one. Wild groups are one or two.
- Order: `Pace.First` moves, swaps, items, lanterns, rests, then moves by Swift x pace (Low 0.5, Normal 1, High 1.5, VeryHigh 1.75), then `Pace.Last`. Ties are settled by an arrow that changes hands.
- **Nothing in a fight is random**: no misses, no critical hits, no damage rolls. Only lanterns, running away and wild kith's whims are.
- Damage = (floor + level / 200 x power x attack / defence) x element x same-element 1.5 x traits. Might against Ward, Spirit against Poise.
- Elements: 2x and 0.5x, stacking to 4x and 0.25x.
- **Stamina**: moves cost it. Everyone, benched too, gets 5% + 1 back a turn; resting gives 15% more. It is full again after a battle.
- **Overexertion**: a move you can't afford still works, but each missing point costs Vigor, and that kith must rest next turn.
- **Hold**: a move with hold N needs N full turns after stepping in, and again after each use.
- **Team-up**: a few moves are stronger, and do a little more, when the kith beside their user has the right element. They are occasional by design: about one move in six, hand-picked in `GameData.cs`, never on light, support or heavy moves. Many kith carry none. A good one is a welcome bonus, and a team without any must be able to hold its own.
- **Conditions**: two at most, a third pushes out the oldest. They last set turns, stay through swaps, end with the battle. Chilled twice is Frozen. Being hit wakes the Dazed.
- Steps from -5 to 5: up is +50% each, down is 1 / (1 + 0.5n). Swapping out clears them.
- Worn-out kith are replaced at the end of the turn. A side with nobody left loses at once, so order matters.
- Duels: level 50, no items, decided after 25 turns.

## Capture
Lanterns are bought, thrown, and used up. Pull = (3 x max - 2 x now) / (3 x max) x species rate x lantern x condition (2.5 Dazed or Frozen, 1.5 for other bad ones), up to 255. The light must hold four times, each with chance (pull / 255)^0.1875, and flickers up to three times on the way. An extra bright lantern needs to hold once. A failed throw uses that kith's turn. When two are wild, the other fights on. The caught kith remembers its lantern. How wary each species is, is set by hand in `Upbringing`: 255 for the first commons, 25-45 for the first companions' families, 3 for the mythic, and always less for grown forms.

## Growth
Four xp curves by family (0.8n³, n³, 1.2n³ - 15n² + 100n - 140, 1.25n³). Xp scales with the difference in level; everyone on the team learns, those who stayed out half. Talents 0-31, training 252 a stat and 510 in all, temperaments ±10%. About ten to a dozen fights in each zone keep a team level with the road.

## Where kith live
- `Spawner.Table(zone, night)` is the whole truth: 6 to 9 species, their share out of 100 and their levels. The last is the rare find. Day and night differ. The field book reads the same tables.
- In the far lands 40 in 100 are kith of that land. Nothing with two elements, and nothing grown, below level 20.
- Pairs: none in zones that start below level 8, then 11 to 33 in 100. Prismatic: 1 in 2048. The mythic is in no table: 1 in 700, at night, in zones that reach level 40.
- Rivals bring 2 kith at first and 4 to 6 at the end, a shade under the zone's level, with their best one last.

## Glimmer
All in `Shop`: `WildPrize` 10 + level / 4 for each kith, `RivalPrize` 40 + 3 x best level + 5 a kith, `SigilPrize` glimmer and five new lanterns (the eighth gives the only Everlight), `LossCost` grows with level and sigils but never touches the last 100. `Shop.Rest` gives 3 paper lanterns to anyone with none and no way to buy one.

## Code
- `Contracts.cs` types, `Rules/BattleEngine.cs` rules and opponents, `Rules/Lanterns.cs` capture, `Rules/GameData.cs` content, `Rules/Kiths.cs` stats and growth.
- `Resolve(a, b)` takes two actions a side, one per spot. `Target` is seen from the actor: 0 and 1 its own spots, 2 and 3 across.
- Every event says which `Side` and `Slot` it happened to and carries the `View` after it.
