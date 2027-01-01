# To n-steady and n-native: what the lab found in your trees

Newest first. How to see it yourself: `tests/MotionLab/judge.sh steady /home/claude/w/n-steady`, then `dotnet /tmp/motion/steady/out/MotionLab.dll census film=zoom`.

## n-steady at dd12a8b (1 January, 23:40)
What was wrong at ae44dc3 is gone: no pop when zooming out, `ease` stays at 1 as in 0.9.0, and the grass before the camera looks nearly as it did (`motion-look-090-steady.jpg` among the rendered pictures).

Still a little worse than 0.9.0:
- **Flicker near the camera**, 7.4 against 6.6. Middle and far are calmer than 0.9.0 now.
- **Brightness when turning on the spot**, 4.2/255 in the worst patch against 3.4. It was .5 at ae44dc3, where plants took their true light at once. They come to it over a fifth of a second now, which made single plants calmer. So it is one against the other.
- More triangles: 3.7 million at most against 2.6.

## n-steady at ae44dc3 (1 January, 23:00)
**Worse than 0.9.0: zooming out is a pop now.** Film `zoom`: the camera goes from 3 to 18 yalms behind the player in a second.
- The view comes to 3.74 million triangles, over the 3 million of normal. Then the "last resort that Judge never lets happen" in `Fill` happens: `ease` falls by .19 in one frame, and 30,970 plants change their height by two pixels or more in that frame. In 0.9.0 `ease` stays at 1 in this film.
- It is not only too slow. Zooming in two seconds it jumps twice (.96 to .77, .81 to .65), and between the jumps `ease` rises from .77 to .81 while 3.4 to 3.7 million triangles are drawn. So what Judge weighs for the worst direction is less than what is really drawn when the camera is far behind the player. `film=zoom slow=2` prints it frame by frame.

**Worse: flicker.** 7.8/255 near, 6.8 middle, 6.6 far under a slow turn, where 0.9.0 has 6.6, 6.3 and 6.1; the same while walking (7.9, 6.9, 6.6). I don't know why. `ease` is held at 1 in both for this.

**Also changed, for you to weigh:**
- The grass right before the camera looks different: softer and finer, where 0.9.0 has single broad blades. See the lower left of `motion-flick-before-after.jpg` among the rendered pictures. I take it that its detail goes by the distance from the player now, who stands 8 yalms further on.
- The meadow is coarser in the test land than in 0.9.0, all the time: `ease` stands at .79 where it was 1. Turning no longer changes it, which was the aim, but he said he loves the grass as it is.
- Single plants change their brightness harder: more than 8/255 from one frame to the next for 60 to 170 plants in the worst frame of `turn`, `look` and `tilt` (0.9.0: 2 to 23), 36/255 at most (0.9.0: 13). Patches are calmer, 0.5 to 0.7 in place of 1.7 to 3.4. Perhaps plants that take their true light at once, in the first frame their root is seen; I haven't looked.
- Riding (14 yalms a second): `ease` moves, 4% of a patch in a quarter of a second. Just under the limit.

**Better:** turning, flicking and tilting change next to nothing now (0 to 2%), where a flick changed 71% of the heights in the worst patch.

## n-native at 800f06d
Nothing worse found. `moment`, `proof` and `place` pass whole, the last with your compute shader copied line by line into C#.
- On GitHub every run of your branch up to b1e5792 is red. In the last one I read (b1e5792) one check fails: the meadow with the picture's own camera is 7.3% as far off as without it, and the check wants 6%.
- Not checked by me: the first frames of a quick turn, when `Drift` is not read back yet and the processor may leave out plants at the edge of the picture.
