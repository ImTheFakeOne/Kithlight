# How the meadow behaves while the camera moves

`tests/MotionLab` films the test land with a moving camera and measures what in the grass changes that shouldn't. No graphics card is needed. In FFXIV the eye swings round the player, so turning also moves it: half round at 8 yalms is 16 yalms.

`dotnet run -c Release -- census|ease|moment|proof|place|shimmer|between|swim|film [film=flick,zoom] [fps=60] [slow=2] [all=1]`. Exit code 1 when a limit is broken.
`tests/MotionLab/judge.sh <name> <worktree>` builds it against what is committed in another worktree, from a copy. Notes to the others: `tests/MotionLab/NOTES.md`.

## What is measured, and the limits
The limits are our own judgement of what nobody notices. None comes from a study.

| Check | What | Limit |
|---|---|---|
| place | grass beside its ground, 3440x1440, worst twentieth of all points and frames | 1 pixel |
| moment | frames without a meadow after one odd frame of the game's | 1 |
| proof | the right one of the last cameras is found, also after standing still | always |
| census | of a patch's grass, what comes or goes in a quarter of a second through budget, arriving squares or being left out | 5% |
| census | the same through the lanes round kith | 10% |
| census | surface gained or lost with distance, in a quarter of a second | 10%, flick and zoom 25% |
| census | brightness of a patch, in a quarter of a second | 1/255 |
| shimmer | flicker of each pixel under slow movement, the eye following | 3/255 |
| between | grass more than 24/255 wrong in a made-up frame | 2% |

Surface and not number of plants: where fewer stand, each is wider. By height alone a flick changes 71% of the worst patch in 0.9.0, by surface 32%.

## Before and after
0.9.0 is 69f1328, n-steady ae44dc3, n-native 800f06d, each by itself. n-native doesn't touch the meadow's own code, so it was not filmed for the census and the flicker. 60 frames a second, normal detail, 1 January 2027.

| | 0.9.0 | n-steady | n-native |
|---|---|---|---|
| place, the picture's camera is one we know | 0.03 | not touched | 0.03 |
| place, the same after 40 s standing still, 300 degrees/s | **183** | not touched | 0.03 |
| place, the picture's camera lies between two of ours, 300 degrees/s | **92** | not touched | 0.03 |
| moment, frames lost to one odd frame | **3** | not touched | 0 or 1 |
| moment, the game takes three pictures in turn | **never drawn** | not touched | always drawn |
| proof | **6 of 12** | not touched | 12 of 12 |
| surface with distance: turn / flick / zoom | 3 / **32** / 25% | 0 / 0 / 11% | |
| surface with distance: run / turn and run / ride | 6 / **15** / **17%** | 6 / 5 / **13%** | |
| lanes round kith: flick / tilt | 3 / **12%** | 0 / 0% | |
| budget: zoom | 0% | **23%, 30,970 plants in one frame** | |
| how fine (ease): turn / zoom at the lowest | 1 / 1 | .79 / .67 | |
| brightness of a patch: turn / flick / zoom | **1.7 / 2.1 / 5.3** | .7 / **1.4 / 1.4** | |
| brightness of a patch: run / turn and run / ride | **1.1 / 5.5 / 4.6** | .8 / **1.2 / 2.0** | |
| plants that jump more than 8/255 in the worst frame: turn / tilt | 2 / 23 | 60 / 168 | |
| flicker: near / middle / far | **6.6 / 6.3 / 6.1** | **7.8 / 6.8 / 6.6** | |

Bold breaks a limit. How fine it is and single plants have none.

## What the lab can't say
- Whether any of it happens on the director's PC. `/kith render` there tells which camera is used and how many frames go without ours.
- `place` has n-native's compute shader copied into C#, and `proof` its rules for when to look. The shader itself runs in `tests/RenderTest`, on Direct3D.
- What a real generator of frames does. Ours knows either exact vectors or looks for small blocks in the picture. What DLAA does is a rough model as well: with grass drawn inside the scene it gives a flicker of 2.6.
- The lab plants a square in the frame after it is asked for. A busy PC may take longer.
- Times: the machine was shared. None of them count.
