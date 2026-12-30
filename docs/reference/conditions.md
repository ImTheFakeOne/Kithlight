# Conditions, traits, wild battles, opponents and duels in Temtem, and ours beside them

Researched 30 December 2026, after the game's last big update (1.8). "Ours" is the newer engine in `s4-rules` (commit afc15eb) unless it says otherwise. Page text was read through a summarising tool, so check a number at its link before building anything delicate on it.

**Sources:** [W1] [conditions](https://temtem.wiki.gg/wiki/Asleep) · [W2] [traits](https://temtem.wiki.gg/wiki/Trait) · [W3] [squad and battle](https://temtem.wiki.gg/wiki/Squad) · [W4] [competitive](https://temtem.wiki.gg/wiki/Competitive) · [P1] [patch 0.5.16, April 2020](https://temtem.wiki.gg/wiki/Alpha_0.5.16) · [P2] [patch 1.2, December 2022](https://nintendoeverything.com/temtem-update-version-1-2-available-patch-notes/) · [P3] [patch 1.3.1, 2023](https://temtem.wiki.gg/wiki/Patch_1.3.1) · [G1] [Gamepur](https://www.gamepur.com/guides/all-status-conditions-and-their-effects-in-temtem) · [G2] [Shacknews](https://www.shacknews.com/article/115920/all-temtem-status-conditions-and-effects) · [G3] [player's comparison sheet, early access](https://docs.google.com/spreadsheets/d/12vuI6FkvZP4u7UI11aX3EWeChFbTHSMQcLPDkdku2QY/edit)

**2** = two sources agree, **1** = one source, **?** = not confirmed.

## What to change, most noticeable first

| # | Change in our rules | How much a player notices |
| --- | --- | --- |
| 1 | **Any** loss of Vigor wakes a Dazed kith at once: hits, Scorched, Blighted, recoil, prickles. Remove the "always loses at least one turn" rule (`LostTurn`, `Stirred`, `Doze`), and reword Hollow Stare. | High. Whether to hit the sleeper is the whole decision |
| 2 | After waking it can't be Dazed again until the end of the next turn, however it woke. | High. Without it one kith can be kept out of a fight |
| 3 | Step-in and sting traits that hand out a condition work **once a battle per kith**: Shimmer, Hot Shell, Spore Coat. | High for Shimmer: swapping in and out gives a free block every time |
| 4 | Fading stays when its owner steps out. Ours removes it. Reword "unless it steps out" on Read the Small Print. | Medium. Read the caution under "Swapping" first |
| 5 | Sheltered stops good conditions too, not only bad ones. | Low |
| 6 | Two traits per species, each kith born with one. | High in the long run, but it is new content: a decision for the director, not a fix |

## Conditions

| Ours | What theirs does | Can't get it | Sure? | Ours is |
| --- | --- | --- | --- | --- |
| Dazed | Can't attack. Any damage ends it, burn and poison included. Then safe from it until the end of the next turn (added in P1) | Mind | 2: W1, P1; that burn and poison wake it is W1 only | **Wrong**, see 1 and 2 |
| Scorched | 1/16 of max health a turn, both attacks down 30% | Fire | 2: W1, G1 | Same |
| Blighted | 1/8 of max health a turn | Venom | 2: W1, G3 | Same |
| Chilled | Nothing by itself; a second one freezes | No element listed | 2: W1, G3 | Same, but our Ice kith are immune. Theirs has no ice element: different on purpose |
| Frozen | Can't attack, can rest | As above | 2: W1, G3 | Same effect. Ours always lasts 2 turns; G3 says it takes the length of the chill (1) |
| Weary | Moves cost half as much again | None listed | 2: W1, G2 | Same |
| Eager | Moves cost half | None listed | 2: W1, G2 | Same |
| Alone | No partner bonuses | None listed | 1: W1 | Same |
| Rooted | Can't swap out | None listed | 2: W1, G3 | Same |
| Fading | Falls when the count reaches 0 | None listed | 2: W1, G2 | Effect same, swapping **wrong**, see 4. Elders immune to it: ours on purpose |
| Mending | Gains 1/10 of max health a turn | None listed | 1: W1 | Same (Elders 1/20, on purpose) |
| Veiled | The next attacking move does nothing to it | None listed | 1: W1 | Same |
| Sheltered | No new conditions of any kind | None listed | 2: W1, G2 | **Slightly wrong**, see 5 |
| Unmoored | Strengths and weaknesses ignored; the same-element bonus still counts | None listed | 1: W1 | Same |
| (none) | Held gear stops working | None listed | 1: W1 | Left out: we have no gear |

### How they behave together
- **Two at most**, and a third pushes out the oldest (2: W1, G3 for the limit; the oldest going is W1). Good and bad share the two places, so a good one can be used to push out a bad one. *Same.*
- **The same condition again is ignored** while it lasts: no refresh, no longer count (1: W1). Chilled is the exception. *Same.*
- **Fire and cold** remove each other, both ways (2: W1, G3). *Same.* We then add the new one; the sources don't say whether theirs does (?).
- **Weary and Eager** remove each other (1: W1). In ours they cancel and leave neither. Whether the new one stays in theirs is not stated (?). Leave ours alone.
- **Nothing is random**: every count is fixed by the move that gave it (2: W1, G3). *Same.*

### Usual number of turns
No list by move was found. These are the lengths that traits give (W2), a fair guide to the scale:

| Condition | Turns | Ours |
| --- | --- | --- |
| Dazed | 1 to 2 | 3 (Hollow Stare) |
| Scorched, Blighted | 1 to 4, mostly 2 | 2 to 3 |
| Chilled | 2 | 3 |
| Weary, Eager, Rooted, Veiled | 2 | 2, Eager 3 |
| Mending | 1 to 3 | 3 |
| Fading | 4 when it is an attack | 5 |
| Unmoored | 1 to 3 | 2 |

With change 1 in place, Dazed for 3 is not too strong, because any hit ends it. Without it, 2 is the most.

### When the count drops
At the end of the turn in ours, after the harm or healing. That theirs ticks at the end of the turn is implied by W1's wording on waking, not stated (?).

### Swapping
Stepping out removes nothing (1: W1). **Caution:** W1 states this for all conditions and names no exception for the fading one, but no second source was found. Whether counts go on running on the bench is also unknown (?). Ours pause on the bench. If change 4 goes in, pausing means a Fading kith is safe while it rests, and the choice is when to bring it back. That is a good choice to give a player, so keep the pause.

### After the battle
No source says what happens to conditions (?). Health stays as it was and stamina refills (1: W3). Ours: the same, and conditions end. Keep it.

## Traits
- **How many:** two per species, one per creature, kept through evolution. It can be changed for a price (2: W2, [guide](https://www.magicgameworld.com/temtem-traits-and-conditions-guide/) for one of two). *Ours: one per family.*
- **What sets them off** (1: W2): using a kind of move, being hit by one, stepping in or out, resting, the start of a turn, low or high health, someone falling, gaining a condition, who the partner is.
- **How strong** (1: W2): damage up 10 to 35% with a condition attached; damage taken down 20 to 30%, or 50% against one element; one step in a stat, sometimes two; 5 to 10% of max health each turn; conditions for 1 to 3 turns. The large ones have a catch or work once a battle.

| Ours | Closest strength in theirs | Verdict |
| --- | --- | --- |
| Shimmer: Veiled 2 turns on every step-in | The same, once a battle | **Wrong**, see 3 |
| Hot Shell, Spore Coat: 2 turns on every physical hit | The same, once a battle | **Wrong**, see 3 |
| Chill Air: both foes' Swift down **2** in the newer engine | Down 1 on each step-in | Too strong. Put it back to 1 |
| Deep Roots: own element +50% below a third | +33% below 33%, any element | Fine: narrower, so stronger |
| Momentum: up to +30% after three attacks | 15 to 25% with a condition | Fine |
| Thick Down 25%, Plated 20% less | 30% and 25% less | Fine, a touch weak |
| Lamp Eater 1/14 a turn, In No Hurry 1/12 on rest | 6% a turn; 7% or 20% on rest | Fine |
| Springy 40% less from wide moves | Nothing that close | Fine |
| Foresight: first hit after each step-in halved | Nothing that close | Watch for swapping in and out |
| Steady Light: no bad conditions | The same | Same |

**Held gear (a gap, not a plan).** Each of theirs can hold one piece of gear with a passive effect, one condition exists only to switch gear off, and several traits do too (1: W1, W2). We have nothing like it, so our teams have one less thing to choose. Nothing in our battles breaks without it.

## Wild battles
- **One or two.** Both happen, and nearly every other battle is two against two (2: W3, [GameGrin](https://www.gamegrin.com/reviews/temtem-review/)). No source gave a level, area or share for pairs (?). Ours: none in zones starting below level 8, then 11 to 33 in 100. Keep it.
- **The first battles.** A side with one creature fields one (1: W3). *Same.* How often a beginner with one meets a pair is not confirmed (?). Ours never does it, which is kinder.
- **Running away.** Wild battles only (1: W3). The chance out of 1000 is: 100 if your slowest has no condition, 100 if the fastest foe has one, your slowest's health percent x 2, its element matchup x 50, the level difference x 20, the Swift difference, and 100 for each try. An even match at full health is about 45%, then 55%. Ours: certain if your slowest is at least as fast as their fastest, otherwise 75%, then certain. **Different, and better kept**: a failed escape is only a delay. One [reviewer](https://www.androidcentral.com/temtem-early-access-review) disliked having to order it twice, once for each creature; ours takes one order.
- **Capturing with two present.** Allowed while both stand, and both can be caught in one battle (1: P3). A throw takes the place of one creature's action: strongly suggested by W3, not stated (?). *Same.*
- **How clever wild ones are:** not found (?). Ours choose at random with sensible weights. Keep it.

## Story opponents
- **Clever:** [PC Gamer](https://www.pcgamer.com/uk/temtem-review/) calls the opponents sharp, and their levels and stats are not held back. [Nintendo Life](https://www.nintendolife.com/reviews/nintendo-switch/temtem) lost to the first leader several times. *Ours think ahead over both spots: same idea.*
- **Team size:** often a full six against six (1: PC Gamer). Early sizes not found (?). Ours: 2 at first, 4 to 6 at the end. **Different on purpose**, and see the complaints below before raising it.
- **Turns in a battle:** no count found (?). The 25-turn limit for duels is the only firm number.
- **Healing between battles:** health does not come back by itself; it takes items or a healing place, and some characters heal you. Stamina refills. Losing sends you to the last healing place and costs money (1: W3). *Same.*
- **Items in battle:** allowed against wild ones and story opponents, and usable on the turn spent recovering from overexertion (2: W3, PC Gamer). *Same.*

## Online duels

| Rule | Theirs | Sure? | Ours |
| --- | --- | --- | --- |
| Level | Raised to the cap, then 48, with top inborn values from April 2020 (P1). **Switched off for ranked in December 2022**, when players got ready-made editable teams instead (P2) | 2 | All at 50, own talents and training kept. Different on purpose, and right for us: nobody has to grind to duel |
| Team | Bring 8, all different species | 2: W3, W4 | Up to 6. Different on purpose |
| Picks and bans | In turns: each bans 2 and plays 5 | 1: W4 | None. Fine until there are enough grown kith |
| Clock | 30 seconds a turn, and 3 minutes spare for the match. Once those are gone, 20 a turn | 1: W4 | For the network engineer to compare |
| Limit | 25 turns | 2: W3, W4 | Same |
| Tiebreak | Most standing, then total health percent, then total stamina percent, then whoever holds the arrow | 2: W3, W4 | Same in the newer engine. The older one stopped after health |
| Speed ties | An arrow that changes hands after a tie; one set side starts with it | 1: W4 | Same |

## What experienced players say
They praise the certainty: with no luck in it, a loss is your own mistake. They like stamina in place of a fixed number of uses, because every heavy move is a bargain with the next turn, and they like that two against two makes partners matter. The complaints are mostly about quantity, not rules. Ordinary opponents come in rows, many with strong teams, and each fight takes real thought, so roads become tiring. There was no way to soften the difficulty, healing places are far apart, and the same few creatures keep turning up. PC Gamer wanted a way to speed battles up. **For us:** keep the rules strict, keep roadside teams small, keep healing close, and let players hurry the animations. Sources: [TechRadar](https://techradar.com/features/temtem-does-what-pokemon-should-have-done-years-ago), [GameSkinny](https://gameskinny.com/?p=73938), PC Gamer, Nintendo Life, [CGMagazine](https://www.cgmagonline.com/review/temtem-ps5-review/). These are reviewers; no ranked player's own write-up was read.

## Not confirmed
Turns given by each move; whether counts run on the bench; an exception for the fading condition; what ends with the battle; whether opposites leave the newer one; when wild pairs begin and how common they are; how wild creatures choose; early team sizes; turns in a usual battle; today's level cap in friendly duels.
