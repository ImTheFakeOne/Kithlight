# Where we are

Saved on 2 January 2027.

## Released
- 0.9.0: grass to 1500 yalms, dense and tall, city lawns, thickets grown out of the land.
- 0.9.1: kith and grass drawn with FFXIV's own camera of the same picture.
- 0.9.2 (newest, `main`): the grass keeps still while the camera turns or zooms; drawing inside FFXIV's scene to try out, off by default (`/kith render scene`, back with `/kith render inside`).

## What the director's log has shown (0.9.1)
- The cameras older versions could choose from were up to some 170 to 320 pixels off while turning. The picture's own camera was found (pixel constants 1+96, pass 5) and used in 9848 frames, not in 1.
- NvPresent64.dll (NVIDIA Smooth Motion) and a DLSS 5 add-on are loaded. About 53 pictures a second; our drawing 0.6 to 0.8 ms of the card.
- 0.9.2 was loaded for about an hour but wrote no line of its own: no thickets, no meadow, no error. Either Kithlight was not switched on, or something stops it silently. **Check this first.**

## Next
1. Find out whether 0.9.2 starts and draws on his PC.
2. His comparison: normal way, `/kith render scene`, and Smooth Motion off. Is it calm, is it too soft, do water, effects and name plates still come over the grass?
3. His recording: `/kith render frame` while turning slowly, then `/kith render`. From it: whether `Velocity` is filled before our moment, and what was copied from the depth earlier.
4. If the inside way is good: make it the default, after another safety review.
5. Flicker near the player with the normal way: 7.4 of 255 against 6.6 in 0.9.0 (see MOTION.md).

## Small things still open
- One drawing of about 5 ms now and then (HitchTest).
- Far clumps don't yet stand in for tufts on their way; low detail passes its budget for a moment after zooming out.
- A kith touched a wall for one frame in a crowd; Gillcap's knee; kith overlapping in crowds.
- People and lanterns still have the old look. Housing wards have no meadow.

## Questions to the director
- People of the story as FFXIV characters with a sculpted Tallow, or all newly sculpted?
- Change Gillcap and Mirecap, because they might recall a known creature?

## Branches
- `progress`: this page and the motion lab (tests/MotionLab). `game`: the standalone game, untouched. `save-g-battle`, `save-g-faces`, `save-g-places`: its unfinished pieces.
- `save-p-test`: extra checks a tester wrote for 0.7.0.
