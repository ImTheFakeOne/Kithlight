# Kithlight

An original creature-collecting game that runs inside FFXIV as a Dalamud plugin. You play as your own character, in the real zones. The creatures, characters, rules, art, sound and music were all made for Kithlight.

![A battle between two pairs of kith](images/shot1.png)

| | |
| --- | --- |
| ![The lantern shop](images/shot2.png)<br>Buying lanterns in a city | ![A lantern thrown to a wild kith](images/shot3.png)<br>Will the light hold? |
| ![An Elder by its aetheryte](images/shot4.png)<br>An Elder, waiting for a good challenge | ![The field book](images/shot5.png)<br>The field book, filling up |

*Pictures come from the test harness: the grey figure and plain field stand in for your character and the real zone.*

## Install

1. In FFXIV, type `/xlsettings` and open **Experimental**.
2. Under **Custom Plugin Repositories**, paste this address, press **+**, then save:

       https://raw.githubusercontent.com/ImTheFakeOne/Kithlight/main/repo.json

3. Type `/xlplugins`, search for **Kithlight**, and install it.
4. Type `/kith` to turn it on or off.

Updates appear in the plugin window like any other plugin's. Your progress is kept.

Built for Dalamud 15 (API level 15). After a major FFXIV patch it may need rebuilding.

## Controls

| Key | Does |
| --- | --- |
| Your normal FFXIV controls | Walk and jump. The story opens mounts, teleport and flying later |
| F | Approach, talk, continue |
| Tab | Satchel: team, journal, den, field book, other Keepers, shop, settings |
| 1-4, 5, 6 | In battle: moves, rest, lanterns |
| 7, 8, 9 | In battle: swap, items, leave or go back |
| Esc | Back one step |

If real combat, a duty, a cutscene or an NPC conversation begins, Kithlight steps aside and FFXIV's interface returns.

## The journey

- **Thickets** grow in the fields: patches of strange plants that only Keepers can see. Walk through one and a hidden kith may jump out. Others roam in the open, and you can walk up to them.
- **The story** has eight chapters. Your journal (Tab) and the tracker below the map tell you what to do and where to go. Each chapter ends with an Elder and lets your kith grow further. At the limit they earn no xp until the story moves on.
- **On foot.** Mounts open after chapter 4, teleport after chapter 6 and flying after chapter 8. City aethernet, ferries and airships always work, and so does everything in duties. To switch this off, use "Travel on foot" in the settings.
- **Cities** have the shop and your den. Any other aetheryte is a checkpoint where your team can rest.

## How battles work

- Two of yours stand against up to two of theirs. You give both their orders, then everyone acts, the swiftest first. While you have only one, wild kith come one at a time.
- **Stamina.** Every move costs some. A little comes back each turn, and more if a kith rests.
- **Overexerting.** A kith can use a move it can't afford, but it gets hurt and has to rest the next turn.
- **Hold.** Strong moves need a turn or two to get ready, and again after each use.
- **Teaming up.** A few moves are stronger next to a partner of the right element.
- **No luck.** There are no random misses and no lucky hits. Only lanterns and running away are a gamble.

Tallow, the small light who meets you at the start, explains the basics the first time they matter.

## Finding new friends

Tire out a wild kith, then toss it a lantern. The light flickers up to three times. If it holds, the kith stays with you. If not, the lantern is gone and you can try another next turn. Low Vigor, bad conditions and the right lantern all help, and rare kith are harder to win over. Buy lanterns in any city, or find them lying in the fields.

## Playing with other people

Plugins can't see each other through FFXIV, so players meet through a small shared world.

- **From inside the game:** Satchel > Other Keepers > Open my world. It runs while you play.
- **Always on:** run `dotnet Kithlight.Server.dll --port 47800 --password secret` after unzipping `Kithlight-Server.zip` from the [releases page](https://github.com/ImTheFakeOne/Kithlight/releases), on any machine with the .NET 10 runtime.

People outside your home network need your public address, and the port (TCP 47800) forwarded to the computer running the world.

To make everyone join by themselves, put the address in `src/Kithlight/world.json` and release an update.

The host sees each player's character name, home world, zone, companion, and the kith they duel or trade with. Positions and account details are never sent. The connection is not encrypted, so don't reuse a password that matters. Saves are kept on each player's own computer, so treat this as a game among people you trust.

## Building

Needs the .NET 10 SDK and XIVLauncher's Dalamud files (found automatically on Windows, or set `DALAMUD_HOME`).

    dotnet build src/Kithlight -c Release
    dotnet run --project tests/RulesTests -c Release
    dotnet run --project tests/NetTests -c Release

`tests/PlayTest` plays the whole game against a pretend field and saves pictures. It also needs a `libcimgui.so` built from goatcorp/gc-cimgui, two folders above it.

## Releasing an update

1. Raise `<Version>` in `src/Kithlight/Kithlight.csproj`.
2. Add an entry for that version at the top of `CHANGELOG.md`.
3. Push to `main`.

GitHub builds and tests it, publishes a release, and updates `repo.json`. Dalamud then offers the update to everyone who has Kithlight.

## Where things are

- `src/Kithlight.Core/Rules/GameData.cs`: creatures and moves
- `src/Kithlight.Core/Rules/World.cs`: zones, levels, Elders, spawns, rivals
- `src/Kithlight.Core/Models/KithModels.cs`: 3D sculpts
- `src/Kithlight/Game/KithGame.cs`: story, encounters, rewards
- `src/Kithlight.Core/Rules/Story.cs`: the story, its people and quests
- `src/Kithlight.Core/Rules/Journey.cs`: how quests, chapters and level limits work
- `src/Kithlight.Core/Rules/Thickets.cs`: where thickets grow
- `src/Kithlight/DalamudHost.cs`, `Travel.cs`: everything that touches FFXIV

FFXIV's terms don't allow third-party tools. Kithlight reads from the game, draws into its picture, and stops mount and teleport presses while the story keeps them closed, all on your own PC. It never sends anything to Square Enix's servers, but the usual plugin caution applies: don't talk about it in game chat.
