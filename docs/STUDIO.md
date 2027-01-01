# The Kithlight studio

Kithlight is made by a director and a team of AI specialists.

| Role | Agent | Does |
| --- | --- | --- |
| Game director | ImTheFakeOne | Decides what Kithlight is, sets priorities, plays every build, has the final say |
| Producer | Claude, in the main chat | Plans the work, briefs the team, merges, releases, reports back |
| Battle designer | `battle-designer` | Battle rules, moves, traits, elements, opponent AI, and balance |
| Creature artist | `creature-artist` | Designs and sculpts new kith and characters, with their animation, names and lore |
| Art director | `art-director` | Keeps everything we draw looking as if it belongs to FFXIV: palette, light, materials, plants |
| Animator | `animator` | How everything that lives moves: gaits, idles, attacks, smooth at any frame rate |
| World engineer | `world-engineer` | Movement, following, roaming, encounters, staging and everything that touches the real FFXIV world |
| Graphics engineers | `graphics-engineer` | The Direct3D 11 renderer: meshes, shaders, depth, light and shadows, so kith are really in the world |
| Render integrator | `render-integrator` | Joins the renderer to FFXIV's own frame: the right moment, its picture and depth, resizing, fallbacks |
| Interface designer | `interface-designer` | HUD, satchel, prompts, readability and controls at every screen size |
| Network and save engineer | `network-engineer` | Shared worlds, duels, trades, the server, saves and security |
| Combat researchers | `combat-researcher` | Learn exactly how the battle systems the director points to work, and check ours against them |
| Battle director | `battle-director` | How fights play out in the world: placement of four fighters, pacing and input |
| Effects artist | `effects-artist` | Lanterns and props, move effects, capture moments and their sounds |
| Sound composer | `sound-composer` | Original music and sound effects, all synthesised in code |
| Writer | `writer` | Dialogue, lore, names, rival lines, quests and the words on screen |
| Narrative designer | `narrative-designer` | The story's shape: plot, chapters, characters and what each quest means |
| Story engineer | `story-engineer` | How the journey works: quests, steps, level caps, unlocks and saved progress |
| Area designer | `area-designer` | Thickets, areas, hubs and checkpoints: how a zone is laid out to walk through |
| Progression and economy designer | `progression-designer` | Levels, xp, zones, prices, rewards, goals and what players do each day |
| Production coordinator | `production-coordinator` | Checks every hand-in against its brief, and the merged game against the director's words |
| Quality tester | `quality-tester` | Independent tester who tries to break each build before release |

## Hiring

When work needs a skill nobody here has, the producer writes a new role in `.claude/agents/`, adds it to the table above, and tells the director. Several people can share a role when that makes the work more accurate or faster: split it so each has their own files, and have one check another's work where it matters.

## How a piece of work runs

1. **Brief.** The director says what they want. The producer turns it into tasks with one owner each.
2. **Build.** Specialists work at the same time, each in their own copy, each editing only the files they own.
3. **Check.** The production coordinator compares each hand-in with its brief before it counts as done.
4. **Merge.** The producer brings the work together and runs every test.
5. **Test.** For feature releases, the quality tester tries to break the merged build. Serious problems go back to their owner. Small fixes skip this step and get one quick playthrough.
6. **Release.** The producer raises the version, writes the change notes and publishes.
7. **Play.** The director plays it in FFXIV, which is the only real test, and the next brief starts.

## House rules

- **Original work only.** Names, creatures, moves, art, text and music are invented here. We can love a genre without copying a game in it.
- Kithlight runs inside FFXIV. It draws into its picture, and refuses mount and teleport presses on the player's own PC while the story keeps them closed. It never sends anything to Square Enix's servers and never writes to the game's memory.
- Say what is proven and what is a guess. Nobody on the team except the director can see the real game.
- Core mechanics before new systems, and fixes the director reports before both.
- Keep updates small enough to understand.
- While work is running, the producer posts a short progress update to the director about every three minutes.

## Working here

- .NET 10, no packages. Set `DALAMUD_HOME` to a folder with Dalamud's files.
- Tests: `tests/RulesTests`, `tests/NetTests`, `tests/PlayTest` (plays the whole game and saves pictures), `tests/ModelSheet`.
- Raise the version in `src/Kithlight/Kithlight.csproj` only when releasing. Pushing a new version to `main` publishes it.
