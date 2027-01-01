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
0.9.0 is 69f1328, n-native 800f06d (0.9.1), n-steady ec6d5e7 (meant for 0.9.2), both is the two merged in a worktree of the lab's (branch n-motion-both, 543b843). The 120 frames and the flicker are of fb75b7a, one commit earlier, which differs only in how fast light comes at the rim. 60 frames a second unless it says 120, normal detail, 1 January 2027. Bold breaks a limit.

### Where it is drawn, and whether
n-steady doesn't touch this.

| | 0.9.0 | n-native | both |
|---|---|---|---|
| place, the picture's camera is one we know | .03 | .03 | .03 |
| place, the same after 40 s standing still, 300 degrees/s | **183** | .03 | .03 |
| place, the picture's camera lies between two of ours, 300 degrees/s | **92** | .03 | .03 |
| moment, frames lost to one odd frame | **3** | 0 or 1 | 0 or 1 |
| moment, the game takes three pictures in turn | **never drawn** | always | always |
| proof | **6 of 12** | 12 of 12 | 12 of 12 |

### What changes in the grass
n-native doesn't touch the meadow's own code. The films of n-steady are of both merged: an earlier pair gave the same numbers merged and alone.

| Film | surface with distance | | plants that jump more than 2 pixels | | brightness of a patch | | lanes round kith | |
|---|---|---|---|---|---|---|---|---|
| | 0.9.0 | n-steady | 0.9.0 | n-steady | 0.9.0 | n-steady | 0.9.0 | n-steady |
| turn | 3% | 2% | 0 | 0 | **1.8** | **1.1** | 1% | 0 |
| flick | **32%** | 14% | 2060 | 50 | **2.4** | **2.0** | 3% | 0 |
| flick, 120 | **32%** | 18% | 1180 | 40 | **3.1** | **1.5** | 3% | 0 |
| look (on the spot) | 0 | 0 | 0 | 7 | **3.4** | **7.2** | 0 | 0 |
| tilt | 3% | 2% | 0 | 10 | **2.3** | .9 | **12%** | 0 |
| zoom | 25% | 13% | 1975 | 199 | **5.9** | **1.5** | 4% | 0 |
| zoom, 120 | 25% | 12% | 1035 | 94 | **6.6** | **1.1** | 4% | 0 |
| walk | 3% | 2% | 0 | 54 | **1.1** | .3 | 2% | 0 |
| run | 6% | 5% | 93 | 139 | **1.1** | 1.0 | 3% | 0 |
| ride | **17%** | **16%** | 945 | 358 | **4.6** | **1.3** | 2% | 0 |
| turnrun | **15%** | 9% | 539 | 116 | **5.5** | **1.4** | 5% | 0 |

Nothing comes or goes through the budget or arriving squares in any film, in either.

| Flicker, 255ths | 0.9.0 | n-steady |
|---|---|---|
| slow turn: near / middle / far | **6.6 / 6.3 / 6.1** | **7.4 / 6.0 / 5.9** |
| walking: near / middle | **6.6 / 6.3** | **7.5 / 6.0** |

With both merged, a camera that the processor knows a frame too late makes n-native choose with more in sight all round. How fine the grass is doesn't move by more than two thousandths a frame for that, at any detail (`ease late=1`).

Triangles at most: 2.6 million in 0.9.0 and 4.2 in n-steady (zoom); in a turn 2.6 and 3.4.

## What the lab can't say
- Whether any of it happens on the director's PC. `/kith render` there tells which camera is used and how many frames go without ours.
- `place` has n-native's compute shader copied into C#, and `proof` its rules for when to look. The shader itself runs in `tests/RenderTest`, on Direct3D.
- What a real generator of frames does. Ours knows either exact vectors or looks for small blocks in the picture. What DLAA does is a rough model as well: with grass drawn inside the scene it gives a flicker of 2.6.
- The lab plants a square in the frame after it is asked for. A busy PC may take longer.
- Times: the machine was shared. None of them count.
