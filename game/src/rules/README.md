# The rules, for whoever builds the game on them

Plain modules, no dependencies. They are a port of the C# rules in `src/Kithlight.Core/Rules`: same seed, same choices, same result. What the rules *are* is in `docs/BATTLE.md`. Types are in JSDoc, so an editor shows them. Importing any file waits for `game/data/*.json`.

## One battle, start to end
```js
import { Battle, picks } from './battle.js';
import { createElder, createTeam } from './kith.js';
import { meet } from './spawn.js';
import { settle, take } from './shop.js';

// wild: null when nobody lives there at this hour
const m = meet(map, zoneId, { night });          // or { time }, { seed }
const b = new Battle(save.team, m.kith, { wild: true, night, known: save.befriended });
// rival Keeper
new Battle(save.team, createTeam([{ species: 25, level: 3 }, { species: 10, level: 3 }]), {});
// Elder, by index 0 to 7. wild stays true, but nobody can befriend her or run
new Battle(save.team, [createElder(0)], { wild: true, losses: save.elderLosses[0] ?? 0 });

await show(b.start());
while (!b.over) await show(b.resolve(await ask(b), b.choose(1)));
for (const x of settle(save, b, { place: map.name })) await say(x);   // rival: { rival: 'Pip', prize: 60 }, Elder: { elder: 0 }
```
**Team kith are changed in place** (hp during the battle, xp in `settle`). `settle` runs once, whatever the result: it gives xp, takes in whoever came along, pays, charges for a loss, adds the sigil and counts losses to an Elder. It returns what to show, in order. On `MovesFull`, ask which move goes: `x.kith.moves[i] = x.move`, or leave it.

## Asking for choices
One action for each of the player's spots (0 and 1), `null` for an empty one:
```js
{ type: 'Move', index: 0, target: 2 }     // target: 0 and 1 are your own spots, 2 and 3 the foes across
{ type: 'Swap', index: 3 }                // place in the team
{ type: 'Item', item: 'salve', target: 0 } // 'tonic' too; 'starbell' takes index, who to wake
{ type: 'Lantern', item: 'paper', target: 2 }   { type: 'Rest' }   { type: 'Flee' }
```
- `b.whyNot(0, slot, action)` is `""` if it's allowed, or else the reason, fit to show. **Anything not allowed quietly becomes a rest**, so ask first. It doesn't know what is in the satchel, nor that both spots picked the same kith to swap in.
- Only ask for a target if `picks(move)`. `b.targets(0, slot, move)` lists where it can go.
- For the move cards: `b.cost`, `b.strain` (Vigor lost by overexerting), `b.forecast` (exact damage), `b.suits` (0 to 4), `b.teamsUp`, all `(0, slot, moveIndex[, target])`; and `b.view(0, slot).holds[moveIndex]`, turns until it's ready. If spot 0 swaps, set `b.nextIn = index` while asking for spot 1.
- `view.spent`: it can only rest, swap or use an item. `b.choose(0)` lets the team decide.
- Before each round check `b.needsSwap(0)`. If so, somebody fell: only ask for a Swap, and only for spots where `b.needsSwap(0, slot)`. `resolve` then plays no turn.

## Playing events
Show them one after another. Each has `kind`, `side` (0 is the player), `slot`, `text` (may be empty) and `view`, that fighter **after** it; `before` has the `hp` and `stamina` last shown, so bars run from there to the view. Always draw from the event's view, never from `b.view()`, which is already at the end of the turn.
- `Use`: the fighter on side and slot acts, with `moveKey`, towards `targetSide` and `targetSlot`. What follows is what it did: `Damage` (`value`, `multiplier`), `Heal`, `Status`, `StatChange` (`stat`, `value` steps), `Blocked`, `Trait`, `Faint`.
- `Switch`: `view` steps onto the spot. `TeamUp` comes just after `Use`, on the partner. `TurnEnd` carries the stamina everyone got back.
- `NeedSwap`: that spot is empty. `End`: `result` 0 won, 1 lost, 2 got away or a draw, 3 the last wild kith came along.

## Throwing a lantern
`b.chance(key, target)` is the chance, 0 to 1. `take(save, key)` one when the player confirms. The events are `Throw` (`critical`: extra bright), up to three `Flicker`, then `Bonded` or `BreakFree`. If its target left first, a `Text` says you keep it: `give(save, key, 1)`. The others fight on.

## Walking about
`new Footsteps()`, then `step(units, insideThicket)` for every bit walked: true means somebody jumps out. `rest()` after any battle. `roamer(map, zoneId, { night })` is one to stand in the open. A thicket at a level below 8 never gives two.

## Saving
A save, and every kith in it, is plain data. `newSave(name)`; `JSON.stringify(save)`; `openSave(JSON.parse(text))` repairs what it can, and gives `null` if it's no save at all, so keep the old text before starting anew. A kith from anybody else goes through `sanitize(kith)`, which is stricter. Your own fields in a save are left alone. `levelCap(save)` grows with `save.chapters`.

## Changing something
Content and wording: in the C#, then `dotnet run --project game/tools/export -m:1`. Place names: `game/tools/export/overrides.json`, then the same. Rules: change both, then `dotnet run -c Release --project game/tools/proof -m:1` and `node game/tests/rules.mjs`, which must say *same* on every line. `f(...)` is `Math.fround`, the precision C# works in: it isn't decoration.
