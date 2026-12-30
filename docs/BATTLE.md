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
Lanterns are bought, thrown, and used up. Pull = (3 x max - 2 x now) / (3 x max) x species rate x lantern x condition (2.5 Dazed or Frozen, 1.5 for other bad ones), up to 255. The light must hold four times, each with chance (pull / 255)^0.1875, and flickers up to three times on the way. An extra bright lantern needs to hold once. A failed throw uses that kith's turn. When two are wild, the other fights on. The caught kith remembers its lantern.

## Growth
Four xp curves by family (0.8n³, n³, 1.2n³ - 15n² + 100n - 140, 1.25n³). Xp scales with the difference in level; everyone on the team learns, those who stayed out half. Talents 0-31, training 252 a stat and 510 in all, temperaments ±10%.

## Code
- `Contracts.cs` types, `Rules/BattleEngine.cs` rules and opponents, `Rules/Lanterns.cs` capture, `Rules/GameData.cs` content, `Rules/Kiths.cs` stats and growth.
- `Resolve(a, b)` takes two actions a side, one per spot. `Target` is seen from the actor: 0 and 1 its own spots, 2 and 3 across.
- Every event says which `Side` and `Slot` it happened to and carries the `View` after it.
