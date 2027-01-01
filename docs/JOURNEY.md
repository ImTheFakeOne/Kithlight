# The journey (0.6.0)

The director's brief, 30 December: "wild kith are unlike other games of this kind, we don't have grass patches where you get the chance to capture. I'd like a way for this, set in the world: we turn the FFXIV world into a different one that only people with the plugin can see. Areas like in such a game, the cities as hubs, any other aetheryte just a checkpoint. Disable mounting and teleporting, because I want a progression story the player can follow that eventually unlocks mounting and flying. Meaningful, with a good narrative and quests. And lock xp for the kith, so players must progress the story to progress in levels."

Everything is our own: words, looks, names, people. We follow how the genre works, never another game's things.

## 1. Thickets
- Patches of strange growth that only Keepers see, standing in FFXIV's fields. The look follows the land: tall lantern grass, reeds, glowing fern, ember brush, frost bloom, crystal scrub, mist bells, sea holly. Never plain green tall grass out of another game.
- **Hidden meetings happen only here.** Walking inside makes the growth sway and, by distance walked, gives a chance of a wild battle. Standing still never does. After a meeting there is a breather. The zone's own table decides who, with the thicket's kind leaning it a little.
- Wild kith you can see live in and round the thickets, in smaller numbers in the open. You can still walk up to them. The zone's rare find favours thickets.
- Placed from the zone alone, never the clock or the instance, so everybody sees the same ones, always in the same places: players learn where they are. Never on a road-like slope, in water, inside walls, round an aetheryte, or in cities.
- Only in open fields (TerritoryIntendedUse 1, `MapRules.Field`), and so are wild kith, rivals and finds. `Zones.Get` is the one gate: null means nothing lives there, and `Thickets` has no site for such a land. The meadow goes by its own rule and keeps its lawns in towns.
- Where they stand is laid out along the likely ways between FFXIV's named places (`Land.cs`, made by `tests/WildsTest/land.py`), 45 to 80 yalms apart, with two spares for every one. FFXIV's own files say what fits: two thirds of a thicket have to lie on the meadow, or it moves up to 8 yalms to better ground, or there is none (`Thickets.Settle`). In a land with next to no grass any soft ground will do, but never paving, rock or water. Everybody has the same files and so the same thickets, with the meadow switched off as well. Where the files know nothing, the game looks at the ground from fixed points and drops what doesn't fit: no floor, steep, broken, walled, water, or as level as a pond. A spare stands only where its betters nearby don't. So everybody ends up with the same ones.
- Hidden meetings come from your own steps and are yours alone. Nothing about them is sent.
- A thicket must be avoidable: there is always a way round. No string of forced fights.

## 2. Areas
- FFXIV's own named places are our areas (`Areas.cs`): you are in the one whose middle is nearest. `Wilds.Here` and `Wilds.Entered` tell the rest of Kithlight. Coming into one shows its name, its levels and what may live there. Each zone is a stretch of road between hubs with a level band (`Zones`).
- An area ahead of the story is open to walk in, but says so clearly (kith too strong to follow you). Nothing stops the player's own FFXIV character.

## 3. Hubs and checkpoints
- **Hub** = a city. Rest, shop, den, field-book keeper, story people, rivals' hall later. Its people stand near the city's aetheryte.
- **Checkpoint** = any other aetheryte. Rest your team, and it remembers you were here. No shop and no den. Whoever has no lantern and no way to buy one is still given a few.
- When the team is worn out you walk back to a checkpoint or a hub, as before.

## 4. Travel
- While the journey is on, Kithlight refuses mounts, flying, Teleport and Return, says why in one friendly line, and points to the chapter that opens each.
- Always allowed: everything on foot, sprint, city aethernet, ferries and airships and every other FFXIV passage, Return when you have been knocked out, and anything in duties or while Kithlight steps aside (`Suspended`).
- It only ever stops the player's own button press on their own PC. It sends nothing and changes nothing in FFXIV.
- It ends at once when Kithlight is switched off, and there is a setting, "Travel on foot", so nobody can be stuck.
- Opened by the story: mounts at the end of chapter 4, teleport to places you have been at the end of chapter 6, flying at the end of chapter 8. Numbers in `Journey.cs`.

### What travelling on foot touches
Five hooks on FFXIV's own functions (`Travel.cs`), and one decision (`TravelRules.cs`, tested by `tests/TravelTest`). A refused call answers "no" and goes no further. Nothing is sent, no game data is written, no key is swallowed.

| Refused | Where |
| --- | --- |
| Mounts and both mount roulettes, from guide, hotbar or macro | `UseAction`, `UseActionLocation` |
| Teleport, Return, items named "... Aetheryte Ticket" | the same two |
| Choosing a place in the Teleport window or on the map | `Telepo.Teleport`, `TeleportWithTickets` |
| Taking off, when mounts are open and flying isn't | `Control.GetFlightAllowedStatus`: FFXIV asks itself whether you may take off, and hears what it hears in lands without flying |

- **Never refused:** jumping, sprint, getting off, landing, aethernet, ferries, airships, lifts, zone borders, a raise, Return when knocked out, and everything in duties, combat, cutscenes, instanced places (island, exploration zones) or while Kithlight steps aside.
- **A party member's offer to teleport** goes through: somebody else is taking you along, and a story shouldn't split a party. Going to a friend's house from the friend list is your own choice of a teleport, so it is refused if FFXIV sends it through the functions above.
- **A second seat** goes through, also in the air: it is the driver's ride. So do chocobo porters.
- **Already riding or flying when the journey starts:** you are told once and may ride on until you get off.
- **Left out:** mounting under water, because Kithlight steps aside while you dive; rings, wedding or event items that teleport; other plugins that talk to FFXIV's server by themselves.
- **When in doubt, FFXIV wins.** A hook that can't be made, a number that isn't found, an error, or five seconds without a word from Kithlight all let everything through. The log says so once.
- `/kith travel` tells what is open, what was refused last and whether each hook listens.
- Named places come from FFXIV's map tables (`Lands.cs`). Labels that point to another zone are left out. Cities are the 18 town maps; inns, houses, the Firmament and the Gold Saucer aren't cities.

## 5. Story and levels
- The story is told in chapters. Each has a main line of quests, ends with an Elder and raises the level cap. Kith at the cap gain no xp and are told what comes next.
- Eight chapters now, so nobody is ever stuck at a cap with nothing to do. The prologue and chapters 1 and 2 are told in full; chapters 3 to 8 have a shorter main line that is filled out in later updates. The far lands come after.
- Quests use what players do anyway: go there, talk, meet, befriend, beat, bring, watch. Three to seven steps, each with a reason in the story.
- Nobody loses anything. Kith above the cap keep their level. Sigils already earned count as chapters done.

## The seams
- `Core/Rules/Journey.cs`: chapters, quests, steps, caps, what is open. Rules. Owner: story engineer. Content: `Core/Rules/Story.cs`, owner: narrative designer.
- `Core/Rules/Thickets.cs`: where thickets stand, what kind, chance of a meeting. Owner: area designer.
- `Game/Wilds.cs`: thickets in the live game: ground, swaying, meetings, areas, hubs and checkpoints. Owner: area designer.
- `Game/Tale.cs`: the story in the live game: people, talk, steps, journal data. Owner: story engineer.
- `Render/Thicket*.cs`, shaders: Owner: graphics engineer.
- `DalamudHost.cs`, `Travel.cs`: travel rules, named places, area names. Owner: render integrator (game side).
- Journal, tracker, area banner, notices: `Game/Journal.cs`. Owner: interface designer, second wave.
- `Journey.cs` holds the rules and the types; `Story.cs` holds every quest, chapter, person and line. The two talk only through the types already there.
- Kithlight runs in every language FFXIV has: quests name places by English key (`MapPlace.Key`), players read `Name`.
