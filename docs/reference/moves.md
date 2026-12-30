# Moves and team-ups: what the reference game does, and what ours should aim for

Counted by us on 30 December 2026 from the community wiki's [table of moves](https://temtem.wiki.gg/wiki/Priority) (stored copy, 20 December 2026): 317 moves. A row or two may be missing where the long page was split. Single moves were looked at on their own pages of the same wiki; we leave their names out. "One source" below means that table unless another is linked. Numbers differ a little between sites, because the game was rebalanced several times.

## a) Team-ups are the exception

| Share of moves with a team-up | |
| --- | --- |
| All moves | **68 of 317, 21%** |
| Attacks | 49 of 221, 22% (physical 21%, special 23%) |
| Support moves | 19 of 96, 20% |
| Weak attacks, under 60 power | 5 of 35, 14% |
| Lower middle, 60-79 | 11 of 41, 27% |
| Upper middle, 80-99 | 14 of 67, 21% |
| Strong, 100-119 | 14 of 43, 33% |
| Heaviest, 120 and up | 3 of 28, 11% |
| Attacks that hit a whole side | 12 of 31, 39% |

(One source. The power rows leave out seven attacks with no fixed or only token power.)

- **What sets it off:** the partner's type, never the class of move. Confirmed by two (wiki, [Gamepur](https://www.gamepur.com/guides/temtem-synergy)). For 14 moves it is the move's own type, for 53 another one (one unread). A type has several different friends across its moves, not one.
- **What it gives**, from 15 attacks we could read (not a random sample): 12 gain power, at least 10 add a condition, 7 do both. Two come sooner, one of those also gets cheaper, one changes type. Power rises by 10 to 35, typically 20 to 25, or about 30%. The condition lasts 1 to 3 turns, mostly 2. Support moves get longer turns, a bigger share restored, or stop affecting the user's own side. Sources: wiki and [Games Lantern](https://temtem.gameslantern.com/types/earth).
- **For one creature:** the two learnsets we read had 3 of 14 and 2 of 18. So a set of four usually holds none or one. (Two creatures only.)
- **How much good players lean on it:** unconfirmed; we found no usage data. Two hints that it is a bonus and not the base of play: one [condition](https://temtem.wiki.gg/wiki/Asleep) switches team-ups off, and one [trait](https://progameguides.com/temtem-traits-list/) adds 25% to them.

## b) Power, cost, hold and order

214 attacks with fixed power, one source:

| Power | Moves | Stamina, middle half | Power per stamina, median (middle half) | Hold 0 / 1 / 2 / 3+ |
| --- | --- | --- | --- | --- |
| under 60 | 35 | 5-13 | 5.3 (3.3-7.9) | 29 / 5 / 0 / 1 |
| 60-79 | 41 | 14-19 | 3.9 (3.5-4.6) | 25 / 14 / 2 / 0 |
| 80-99 | 67 | 20-24 | 4.2 (3.5-4.5) | 46 / 19 / 2 / 0 |
| 100-119 | 43 | 22-28 | 4.1 (3.7-4.6) | 19 / 16 / 7 / 1 |
| 120 and up | 28 | 23-32 | 4.6 (4.3-5.6) | 4 / 13 / 9 / 2 |

- **Good value** is 5 or more power per stamina. 3 is poor and needs a reason: speed, a condition, or two targets. Moves that hit a side sit at 3.3, single-target ones at 4.4.
- **Moves with a team-up cost a bit more before it is active**: 3.9 against 4.3.
- **Hold buys power, not cheapness.** Average power is 77 at hold 0, 93 at hold 1, 113 at hold 2.

| | Attacks (221) | Support (96) |
| --- | --- | --- |
| Hold 0 / 1 / 2 / 3+ | 57 / 32 / 10 / 1% | 27 / 41 / 25 / 7% |
| Order: last / low / normal / high / very high / first | 0 / 12 / 68 / 16 / 3 / 1% | 2 / 19 / 49 / 19 / 8 / 3% |

- **Attacks to support:** 70 to 30. Support costs 14 to 23, median 18.
- **More than one target:** 32 of 221 attacks, 14%. For 30 of them the user picks the *whole other side* or *its own partner*, not both at once. Only 2 hit everyone else, partner included. Another 56 attacks (25%) may be aimed at anybody, partner included, which matters for traits that like being hit.
- **Conditions:** the full list couldn't be counted. In one type's page of 33 moves ([Games Lantern](https://temtem.gameslantern.com/types/earth)), 8 give a condition always and 6 more only as a team-up: 24%, or 42% with a partner. Of 15 durations: 1 turn twice, 2 turns nine times, 3 twice, 4 twice. One source, one type.

## c) Learning moves

- **Four equipped**, changed freely outside battle from everything known. Confirmed by two (wiki, [Magic Game World](https://www.magicgameworld.com/temtem-techniques-guide/)).
- **Three ways to learn**: levels, [courses](https://temtem.wiki.gg/wiki/Training_Course) that never run out, and breeding. Confirmed by two (wiki, [Pro Game Guides](https://progameguides.com/temtem-techniques-list/)). A one-use [course](https://temtem.wiki.gg/wiki/ETC) teaches a breeding move to a tamed creature (one source).
- **How many:** 14 (9 by level, 1 course, 4 bred) and 18 (10, 6 and 3, one of them twice). Levels for the first: 1, 4, 7, 9, 14, 18, 19, 34, 58. Quick at first, long gaps later. Two creatures only.

## Ours beside it

Ours counted from `GameData` on branch `battle2`: 120 moves.

| | Reference | Ours | Verdict | Aim for |
| --- | --- | --- | --- | --- |
| Moves with a team-up | 21% | **64%** (77) | Wrong, matters most | 24-28 of 120 |
| Attacks with one | 22% | **73%**, and every attack from 60 power up but one | Wrong | 20-24 of 105 |
| Support with one | 20% | none | Wrong | 1 in 5 |
| Team-ups in a creature's learnset | 2-3 of 14-18 | 5 of 13, and 2-3 of the last four learned at levels 30 to 50 | Wrong, this is what players feel | 1-2 of 13, never more than 1 in the last four |
| Heaviest attacks with one | 11% | 14 of 15 | Wrong | 1-2 |
| Friend | varies by move, 1 in 5 its own type | one fixed friend per element, 1 own | Wrong | vary by move, about 5 own |
| Bonus | +20 to 25, often a 2-turn condition | +14 to 22, two thirds with an extra | Same | keep; +20 to 30 on strong moves |
| Support moves | 30% | **13%** (15) | Wrong | 25-30%: 25 to 30 more, or fewer attacks |
| Attack hold 0 / 1 / 2 / 3+ | 57 / 32 / 10 / 1% | 28 / 50 / 23 / 0% | Wrong, turns feel forced | 55 / 33 / 11 / 1% |
| Attacks in other than normal order | 32% | 7% | Wrong | 10-12% slow, 15% fast, 3-4% faster still |
| Power 100-119 | 20% of attacks | none | Gap | 15-20% |
| Attacks on a whole side | 14% | 15% | Same | keep at 14-15% |
| Conditions, without / with partner | 24 / 42% (weak evidence) | 19 / 34% | Close | keep 2 turns as the norm |
| Learned / equipped | 14-18 / 4 | 13 / 4 | Close | 14 and up once there is another way to learn |

### Bands to build with

| Tier | Power | Stamina | Hold | Team-ups |
| --- | --- | --- | --- | --- |
| Weak | 30-58 | 4-10 | 0 | about 1 in 7 |
| Middle | 60-79 | 13-18 | 0, a third 1 | about 1 in 4 |
| Upper middle | 80-99 | 18-23 | 0, a third 1 | about 1 in 5 |
| Strong | 100-119 | 22-28 | 0 or 1 equally, a few 2 | about 1 in 3 |
| Heaviest | 120-150 | 25-32 | 1 or 2, rarely 0 | about 1 in 10 |
| Hits a side | 60-100 | 19-28 | 1, a quarter 2 | about 1 in 3 |
| Support | - | 12-23 | 0-2, mostly 1 | about 1 in 5 |

A quick way there: take team-ups off all heavy moves and off one of each pair of middle moves (12 left), keep them on 9 to 12 of the 29 signatures, and give one to 3 support moves. That is 24 to 27. Drop the hold on about 25 middle moves, and move some up to 100-119. Moves that lose a team-up need no repayment: in the reference, plain moves are simply slightly better value.

## Not confirmed

How often strong players use team-ups; conditions across the whole list; learnset sizes beyond two creatures; how our power numbers feel next to theirs, since the damage formulas may not match one to one.
