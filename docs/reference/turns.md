# A turn in Temtem: flow and numbers

Combat researcher 2. Read 30 Dec 2026. The game's last large patch was 1.8. Where a rule has changed, the date is given.
"Two" = two sources agree. "One" = one source. "Unconfirmed" = I looked and found nothing that settles it.
Ours = the newer engine in progress (`s4-rules`), which matches battle2 here unless said.

Sources: [squad] https://temtem.wiki.gg/wiki/Squad · [moves] https://temtem.wiki.gg/wiki/Priority · [stats] https://temtem.wiki.gg/wiki/Stats · [0.9.3] https://crema.gg/temtem/patch-0-9-3/ (developer, 23 May 2022) · [0.3.8] https://temtem.gamepedia.com/Alpha_0.3.8 · [sheet] https://docs.google.com/spreadsheets/d/12vuI6FkvZP4u7UI11aX3EWeChFbTHSMQcLPDkdku2QY/edit (early access) · [hold] https://gamepur.com/guides/how-do-holds-work-in-temtem-answered (Sep 2022) · [calc] https://west-games.com/temtem-stamina-calculator/ (fan tool, may lean on the wiki) · [combat] https://segmentnext.com/temtem-combat-tips

## What to change, biggest first

| | Theirs | Ours | Change | Would a player notice? |
| --- | --- | --- | --- | --- |
| 1 | Steps stay through a swap, until the battle ends. Two: [stats], [sheet] | **Wrong**: cleared | `Enter` and the Swap case of `Act`: drop `Array.Clear(f.Steps)`. Clear in `Faint` instead (our choice, theirs unconfirmed). In the opponents' `Judge`, drop `- 1.5f * f.Steps.Sum()` from the swap score, as leaving no longer sheds bad steps | A lot. Raising a kith, benching it and bringing it back is a plan, and swapping is no cure for being lowered |
| 2 | Steps run -8 to 8, a quarter each: up (4 + n) / 4, down 4 / (4 - n) with n negative, so 3x to 1/3. Two: [stats], [0.9.3] | **Wrong, out of date**: -5 to 5, a half each, 3.5x to 0.29x. That is exactly their rule from [0.3.8] until May 2022 | `BattleRules.MaxStep = 8`; `Step(n) => n >= 0 ? 1 + .25f * n : 1 / (1 - .25f * n)`; double every `Up`/`Down` value and every `Shift` in traits, which keeps today's strength exactly. Then retune single moves by one step. Check `Value` for the opponents, the screen's arrows and `Clean` in WorldClient | Some. Same strength at first, lower ceiling, finer balance |
| 3 | Stamina hardly grows with level unless trained: about 43 at level 50 and 54 at level 100 for a base of 65, up to 170 fully trained. One: [stats] | **Wrong**: 69 and 118 untrained | `GetStat`, Stamina: `B / 4 + 6 * L^0.35 + talent * L * B / 12400 + training * L * B / 15120` (B = base; the divisors turn their ranges into our 31 and 252) | A lot from level 40. See the test below: rests go from 4 to 9 a battle at level 50, and from 3 to 12 at level 100 |
| 4 | Every hit starts from 7 at every level. Two: [moves], [combat] | **Wrong**: `Floor()` is 3.25 at level 5, reaching 7 at 30 | `Floor` always 7, together with Vigor + 16 in row 5 | A lot in the first hours: fights take about 2.5 turns, not 4 |
| 5 | Health = (1.5 B + talent + training / 5) x L / 80 + talent x B x L / 20000 + L + 15. One: [stats] | Nearly the same, 4 short all the way | `GetStat`, Vigor: `+ k.Level + 16`, was 12 | Below level 10 only. It is why hits of 7 felt too strong |
| 6 | Swapping in seems to use up a hold turn, so hold 1 is ready on the turn after a swap. One, loosely worded: [hold] | Different: the turn of entry doesn't count, so one turn later | `EndTurn`: drop `f.Entered < Turn` from the hold countdown | A little. Swapping costs less tempo |
| 7 | After 25 turns: most left, then health %, then stamina %, then the speed arrow. One: [squad] | Stops at health, then a draw | `EndTurn`, duel score: add stamina %, then `arrow` | Rarely |

## (a) Choosing and order
| Rule | Theirs | Ours |
| --- | --- | --- |
| Speed | x0.5, 1, 1.5, 1.75. Quicker classes don't always go first. Two: [moves], [sheet] | Same |
| Slowest class | After everything else, by speed among themselves. One: [moves] | Same (`Pace.Last`) |
| Earliest class | Before swaps and capture cards. One: [moves]. Added after early access | Same (`Pace.First`) |
| Ties | An arrow decides, then changes hands. One, written for ranked play: [squad] | Same, in every battle |
| Swaps, items, cards, rest | Swaps and cards come after the earliest class; that they come before normal moves is implied. The order among the four is unconfirmed | Swap, item, lantern, rest. Keep |
| Speed changed in mid-turn | Unconfirmed | Looked at again before each action. Keep |
| Target has gone | Unconfirmed | Goes to the one beside it. Keep |
| Replacing the knocked out | Unconfirmed. No source gives the moment, or says if the newcomer may act | End of turn, acts next turn. Keep |
| Both sides out together | Unconfirmed | Whoever empties first loses. Keep |

## (b) Stamina
| Rule | Theirs | Ours |
| --- | --- | --- |
| Each turn | 5% + 1, benched too. Two for the amount: [squad], [calc]. One for the bench: [squad] | Same |
| Resting | 15% more, so 20% + 1. Two: [squad], [calc] | Same, within a point of rounding |
| Overexertion | Each missing point costs 1 + level / 25 health, rounded up: 2 to level 25, then 3, 4, 5. [moves], [calc]. [squad] says simply 2 a point | Same (`StrainPerPoint`) |
| The turn after | Must rest. Two: [squad], [calc]. Whether it may swap out instead is unconfirmed | Must rest, or may swap. Keep |
| Health runs out by it | Knocked out. Wild ones avoid doing that. One: [squad] | Knocked out |
| After battle | Full again. Health isn't. One: [squad] | Same |

## (c) Hold
Counted from the turn it enters, and the same wait again after each use. Two: [moves], [hold]. Ours: same after use, and at the start of a battle; for swaps see row 6. That leaving the field starts the count again is unconfirmed; ours does, keep.

## (d) Damage
(7 + level / 200 x power x attack / defence) x everything else, rounded to the nearest. Same type 1.5. Elements 2 and 0.5, up to 4 and 0.25. **No luck at all**: no misses, critical hits or spread; only capture, escape and talents are random ([sheet]). Ours is the same except `Floor`, plus two things of our own: `WildPower`, and `Weariness` from turn 31. I found neither in theirs.

Our other stats match theirs to level 20, and are about 12% higher at 50 and 16% at 100. As both sides rise together, damage doesn't change.

**Hits needed**, worked out from the formulas, not seen in play. Even stats, base 65 theirs and 70 ours, untrained. Each cell: neutral / own element / own element on a weak spot.

| Level | Health: theirs, ours | Power 48, theirs | Power 48, ours now | Power 100, theirs | Power 100, ours now |
| --- | --- | --- | --- | --- | --- |
| 5 | 28, 24 | 4 / 3 / 2 | 6 / 4 / 2 | 3 / 2 / 1 | 4 / 3 / 2 |
| 20 | 67, 63 | 6 / 4 / 2 | 7 / 5 / 3 | 4 / 3 / 2 | 4 / 3 / 2 |
| 50 | 145, 140 | 8 / 6 / 3 | 8 / 5 / 3 | 5 / 4 / 2 | 5 / 3 / 2 |
| 100 | 276, 268 | 9 / 6 / 3 | 9 / 6 / 3 | 5 / 4 / 2 | 5 / 4 / 2 |

## Do we need Floor() and WildPower()?
Tested on a copy of the newer engine with our real kith, 6000 fights a line. One kith alone at level 5 against one wild kith.

| | Won, wild level 3 | Won, wild level 5 | Turns, wild level 5 | Strong hits that knock out in one, level 5 |
| --- | --- | --- | --- | --- |
| Now | 99% | 81% | 3.9 | 0% |
| 7, Vigor + 12 | 91% | 83% | 2.3 | 75% |
| **7, Vigor + 16** | 91% | 82% | 2.7 | 19% |
| 7, Vigor + 16, no `WildPower` | 80% | 65% | 2.5 | |

- **Floor(): not needed.** It was covering for 4 missing Vigor. With + 16 the odds against an equal hold and the pace matches theirs. Level 3 is still rough (68% of strong hits knock out in one), so keep strong match-ups out of the very first zone.
- **WildPower(): not theirs, but keep it, as our choice.** Without it a lone first companion loses one fight in three to an equal. The newer engine starts it at 0.6 (battle2: 0.75). If the director wants no hidden help, lower the first zones' levels instead.

## The stamina test
Four against four, grown kith, both sides played by our opponents, 3000 battles, with rows 4 and 5 in place.

| | Turns | Rests | Overexertions |
| --- | --- | --- | --- |
| Ours, level 50 / 100 | 10.3 / 11.3 | 4.1 / 2.8 | 0.5 / 0.0 |
| Their curve, level 50 / 100 | 12.1 / 14.4 | 8.8 / 11.6 | 2.0 / 1.6 |

Today stamina stops mattering as kith grow. In theirs it is the heart of a fight at every level. Move costs may need another look afterwards.

## Not settled
The moment a replacement comes in, what a move does when its target has gone, both sides falling together, and the order of swap, item, card and rest. Ten minutes of recorded play would settle all four.
