# Kith inside the world

The director's brief (0.5.0): kith must feel like they are **in** FFXIV's world. No seeing them through walls, not even a little. And more of them, so zones feel alive.

## What was wrong
Up to 0.4 kith were turned into flat triangles and painted over the finished picture with ImGui. Three rays per kith guessed whether it could be seen, so one visible ear showed the rest through the wall. They also covered FFXIV's own windows.

## How it works now
1. Each frame the game thread fills a `WorldFrame`: posed kith, soft shadows, rings, motes, the light. No Direct3D here.
2. In the game's own frame, after the scene is finished and before FFXIV draws its interface, `WorldRenderer` draws that `WorldFrame` with Direct3D 11 onto the same picture, testing every pixel against the scene's depth.
3. If that moment can't be found (another tool changed the frame), the same renderer draws into a picture of its own at ImGui time, still tested against the scene's depth, and that is shown. If Direct3D can't be used at all, the old painter is the last resort.

## Facts about the game's frame (patch 7.x, Direct3D 11)
- The immediate context, device, swapchain and sizes hang off `Graphics.Kernel.Device.Instance()`. `Graphics.Render.RenderTargetManager.Instance()` has the scene's `DepthStencil`, `GBuffers`, sizes and the upscaler's scale.
- Depth is reversed: near is 1, far is 0 (`Render.Camera.StandardZ` says otherwise if it ever changes).
- With an upscaler or dynamic resolution the scene covers only part of the depth texture, at fewer texels than the screen has pixels.
- Order in a frame, from a recording in the real game (`tests/FrameTest/tapes`, made with `/kith render frame`): the scene and its depth, then post-processing onto a picture P as large as the screen (P alone, no depth), then a pass that copies depth into another screen-sized depth buffer D with no colour target (for name plates), P alone once more, then P with D: name plates and the interface. Then the backbuffer.
- In the middle of the scene FFXIV uses a second screen-sized depth of its own, and also sets that alone. 0.5.0 took this for the copy and drew on a G-buffer some ninety passes too early: no error, and nothing to see. So a copy only counts right after a single picture without depth, everything found before the scene's own depth is drawn with again is thrown away, and the last one left is it (`FrameWatch`).
- The moment for us: right after the call that first binds P with D. Second choice, if that never reaches the screen: at the copy.
- A moment that has held for ten frames outlives odd ones (a copy more or less, an unseen call): the same picture bound with the same depth is still the interface, and another moment must come twice in a row to replace it. A missed moment means a picture without any meadow, for the whole of it, so count them: `/kith render` and the log tell in how many pictures ours was drawn and the longest gap.
- One `WorldFrame` may be drawn up to six times (`FrameSwap.Uses`) while the next is late.
- The game sets render targets hundreds of times a frame: anything hooked there must be nearly free and must not call itself.
- `ResizeBuffers` fails if anything still holds the backbuffer. Views of the game's textures are let go before it, and on unload.
- The camera used must be the one the picture was drawn with, or kith swim when the camera turns. See "The camera".
- People run ReShade, upscalers, frame generation and other plugins. Never assume. Check formats and sizes, put back every piece of state we touch, and on any surprise switch off quietly and fall back.

## The camera
- What counts is the matrix the scene's own shaders had for this very picture. `CameraProof` reads back the constants bound while the scene is drawn (14 slots of the vertex and pixel stage, 1 KB each, never waiting) and finds where the camera stands in them. The constants hold the last picture's camera too, for motion: the one nearest to now is the picture's, and only looks taken while the camera turns say anything. Two that agree settle the place. A find is thrown away when a plain view matrix beside it looks nearer to now: then only the last picture's camera stood there whole.
- From then on `ExactCamera` copies those 64 bytes on the graphics card each time the scene changes targets (the first twelve times), and when we draw a compute shader takes the copy that fits, and writes the constants of our shaders (`Shaders.Common`, slot 13) anew with it. So ours and the scene share one matrix in the same frame, and nobody waits for a reading back. If no copy makes sense (wrong length, looking elsewhere, more than .6 of half the screen off), the processor's camera stands, in that same frame.
- All positions are relative to the processor's eye. The shader adds the difference between the two matrices, which is small and so exact; where both agree nothing changes.
- The processor still chooses what is in sight, by the nearest of four cameras (`CameraChoice`): the one that stands now, those of the last two Presents, the render camera's own. What the card had is read back some frames later and judged every frame, for good. If it is not at its place for 60 frames it is looked for again. While the two differ, the meadow is chosen with a little more in sight all round.
- The scene, and so its depth, is nudged by part of a texel in each frame; the finished picture isn't. `Scene.zw` holds that nudge in texels, and `Texel()` says where in the depth a pixel of the picture lies. Ask the depth through it.
- `/kith render camera 0` (to `3`) takes one of the processor's cameras and leaves the card's alone, `/kith render camera auto` goes back. `/kith render` and the line in the log once a minute ("Meadow, zone ...") tell which is used, how far each of them was from the picture's at worst while it turned, how evenly pictures come, how many came without ours, and which upscalers and frame generators are loaded.
- `/kith render frame` writes one frame, taken while the camera turns, to the log (`SceneTape`): targets with the game's own names (`RenderTargetManager` knows `Velocity`, the G-buffers, the light), blending, depth, what each pass reads, and fifteen spots of each picture that matters, with the cameras, so that the meaning of motion vectors and G-buffers can be worked out here.

## Inside the scene (0.10.0, off by default)
`/kith render scene` draws ours before FFXIV's upscaler in place of on the finished picture; `/kith render inside` goes back. It is never saved: after a crash the next start is the usual way.
- **Why.** On the finished picture nothing smooths ours over time, its depth test wobbles with the nudge, and upscaler, frame generation, fog and glass know nothing of it. Inside, they take it for the game's own.
- **Where.** `SceneWatch` takes for the lit picture the one most often bound alone with the scene's depth after the G-buffer (T15 in the recorded frame). `SceneLaw` compares 144 spots of it after each of its passes with the finished picture: once log(finished / lit) is about the same everywhere, the light is in. Ours goes there, after the first such pass, so before the see-through things. While ours isn't drawn inside yet it is compared before ours is laid on the finished picture, and afterwards with ours in both. `/kith render scene 2` takes the second pass whatever was measured.
- **How bright.** That ratio is the exposure, `Lin.w`. Plants learn from the ground in the lit picture as they do from the finished one, in colours as they will look; `Out` and `Plain` turn linear light with that exposure into those and back. Our own fog is left out: what is in the lit picture is learned from the ground, and what FFXIV lays over it later covers ours by its depth.
- **How.** `WorldRenderer.DrawInside` draws into our own picture with four samples as ever, but with the scene's nudged camera and in the part of the picture that is in use, lays that on the lit picture as linear light, and then `SceneShaders.Deep` writes the scene's depth, and its movement, wherever ours covers half a pixel. The stencil and the alpha of the lit picture stay.
- **Movement.** The camera's share comes from our depth and the picture's own two cameras (`ExactCamera` remembers the last one on the card; `Was` in the constants). Plants and sculpted kith add what they moved by themselves: their vertex shaders run once more with the last picture's time or parts (`SceneShaders.Stirred` makes that out of the same text, so the looks stand in one place only). How FFXIV writes movement down (sign, unit, nudge in it or not) is measured on standing ground: what is written has to be what the two cameras say times a number, plus a number. If it isn't, none of ours is written.
- **Way back.** Until moment and movement are known, in a frame whose pass doesn't come, and for good after three failures, ours is drawn on the finished picture in that same frame. It waits until the usual way has drawn for some seconds in this session, or a crash in here would be held against that on disk. A pass that hasn't come for 120 pictures is looked for again, and when it comes and goes a dozen times the mode goes off, because ours looks a little different in the two places. Once ours is drawn after a pass, only that one and those before it are asked about: later ones have ours in them already. Switched off it lets go of everything but its shaders, and our own depth is only of the kind that can be read while it is on (`LeaveScene`).
- **Order.** `SceneWatch.Leave` before `FrameWatch.Bind`, `SceneWatch.Bind` after `NewFrame`: the pass that ends one frame is the first of the next.
- **Checks.** `tests/RenderTest/Inside.cs` is a made-up game with a 99% scene, a nudge, linear light with an exposure, movement, glass, fog, a temporal filter and tone mapping (commit message with `[scene]` runs only that). FrameTest plays the recorded frame to `SceneWatch` and feeds `SceneLaw`.
- **Not known yet**, and for the tape to tell: whether `RenderTargetManager.Velocity` holds the camera's movement at that moment or is painted later, what else FFXIV has copied out of the scene's depth before (water, its own fog, shading of corners), and whether the stencil says anything that later passes ask for.

## House rules here
- **Our own code.** Other plugins that draw in the world are copyleft (GPL and AGPL). Nobody writing our renderer copies or ports from them. This page holds the facts we need.
- An access violation in native code cannot be caught. `Render/FirstSteps.cs` leaves a mark in the settings while a way of drawing is new; if it is still there at the next start, that way stays off until the player unticks and ticks the setting, or a new version comes. A way whose drawing nobody sees is left and remembered the same way (`Render/StepDown.cs` decides).
- Nothing touches Direct3D until Stage asks `IWorldLayer.Working`. Ask it every frame there is something to show, and not otherwise.
- A hook is switched off first and freed only after no thread has been in it for a while: a thread can stand in it where no counter sees it.
- TerraFX.Interop.Windows comes with Dalamud: compile against it, never ship it.
- A crash here crashes FFXIV. Every pointer is checked, every hook body is caught, and nothing is freed while the game may still use it.

## The seams (so people can work side by side)
- `Render/WorldFrame.cs`: the data. Changing it needs the producer's word.
- `Render/WorldRenderer.cs` (graphics engineer): knows Direct3D and nothing about FFXIV or Dalamud.
```csharp
public sealed unsafe class WorldRenderer : IDisposable
{
    public WorldRenderer(ID3D11Device* device);          // slow, safe on a worker thread, throws on failure
    // sceneSize: the part of the depth texture in use, in texels. depth may be null: then nothing hides and it returns false.
    // viewProj/eye override the frame's, because the picture may be of a newer camera.
    public bool Draw(ID3D11DeviceContext* c, ID3D11RenderTargetView* onto, ID3D11Texture2D* depth, Vector2 sceneSize, bool reversedZ, in Matrix4x4 viewProj, Vector3 eye, WorldFrame f);
    // The same into a see-through picture of our own (straight alpha, as ImGui wants it), for the fallback.
    public ID3D11ShaderResourceView* DrawApart(ID3D11DeviceContext* c, uint width, uint height, ID3D11Texture2D* depth, Vector2 sceneSize, bool reversedZ, in Matrix4x4 viewProj, Vector3 eye, WorldFrame f);
    public void ReleaseTargets();                        // before ResizeBuffers
}
```
- `Render/WorldLayer.cs` (render integrator): `IWorldLayer` for the real game. Owns the hooks and the WorldRenderer.
- `Game/Stage.cs` (world engineer): fills a `WorldFrame` when `Host.World is { Working: true }`, otherwise paints as before.
  In a WorldFrame a mote's Size is its radius, Turn is clockwise on screen with a petal or star pointing up at 0, SunDir points towards the sun, and shadows and rings lie at the height of the ground. Streaks, bolts, crescents and slashes are strings of soft dots; rocks, ice and folded paper are small meshes. `Stage.Words(actor)` says how strongly words over a head may show, and is the only thing that still costs rays. A battle's own plates never ask.
- `tests/common/SoftLayer.cs`: a stand-in for the renderer. PlayTest uses it (`LAYER=0` for the old painter, `ONLY=world` for just the wall checks), FxSheet with `LAYER=1`.
- `Rules/World.cs`, `Game/KithGame.cs` (world engineer, population): who lives where, and how many.

## Thickets
- `ThicketPainter` belongs to `WorldRenderer` and draws `WorldFrame.Thickets`: the soil onto the scene before shadows, the plants into our own picture and depth before the kith (so fading kith show plants behind them), the glow after them. If it fails it stays away, says why in `ThicketTrouble`, and kith go on.
- A thicket is planted once, from its Seed and Ground, by `ThicketGarden` on a worker thread, and put on the card a few a frame, the nearest first. It is known by the Ground array itself: hand over the same array every frame, or it is planted anew each time. At most 96 are kept, and unused ones go after 600 frames.
- **The body of a thicket is the meadow's own grass.** `MeadowShaders.Around_` grows it to 1.2 to 1.6 yalms there (`MeadowStyle.WildLow`, `WildHigh`), so kind, tint and light are the meadow's without trying. `ThicketPainter` adds only the kind's own plants, in drifts, about a quarter of all plants, and grows them out of the grass (`Look.Grow`, `Stretch`; `Part` is how much lower the grass is among them).
- How far the growth reaches stands in `Thicket.Deep`, `Growth` and `Drift`, in `MeadowShaders` and, for the soil, in `ThicketShaders`: change all of them. It thins out over 3.7 yalms.
- `ThicketDraw.Land` holds the squares below it. Nothing stands where Cover is 0, by the same rule as in `MeadowGarden`. Without Land (no files for that country) the heights the rays felt count, as before, and the meadow leaves it alone.
- The thicket's old sward and soil stand in where the meadow doesn't grow: switched off, beyond its reach, or a land of sand and snow (`MeadowPatch.Barren`). Layers 3 and 4 hold what is left out beside a meadow.
- Light: a third of what it was, and none by day. The heads glow, the grass round them hardly. Its plants take the brightness the meadow has learned from the scene (`MeadowPainter.Air`).
- Three layers: what covers the ground, the sward, and the plant that names the kind. They stand in tiles of some 3.5 yalms. From afar a thicket is drawn whole, out of a second, shorter list of those plants that stay longest.
- Nothing may be seen to change with distance. Four levels of detail follow the same lines, and every corner knows where it lies in the next level (`Leaf.D`), so the shader turns one shape into the other before they change over, each plant at its own distance. The fewer plants are left, the wider their leaves, and none gets thinner than a pixel: it gives up contrast instead. RenderTest's `Steady` measures this.
- `Keep` and `Level` stand in the shader and in C#: change both. The larger the number in `Level`, the sooner it gets coarser.
- `ThicketPainter.Detail` (0, 1, 2) sets density, fineness and distance, from the next frame on. Nothing is planted anew.
- `ThicketDraw.Height` presses a whole field low for a battle in it, leaning away from `From`: every plant, the ground cover and the soil stay. `Wilds.Lie` eases it to .3 and back, a second each way. Never use Alpha for that: it takes plants away.
- Soil lies only on what faces upwards, so that it never gets onto feet or the sides of steps.
- The clock starts again every hour. Every speed in the shaders goes through `Beat`, and spores live a whole number of lives in that time.
- Alpha makes plants come up out of the ground, not turn see-through. Over the last quarter of the way to `Seen` (222 yalms) they sink into the haze.
- Where part of the ground is unknown, beside walls and drops, growth gets low, and the shader leaves out plants with no land below them in the scene's depth.
- Walkers leave prints that the painter remembers for 4.5 seconds: what was trodden down lies flat for a moment, then stands up again.
- `Wilds` asks FFXIV's files first (`Thickets.Settle`), and then no ray is cast. Only where they know nothing of a zone it looks for ground itself, from 254 yalms. What it settled from beyond 112 is shown, and asked again from the same points when you come near, because walls may not have been loaded before.
- `ThicketShapes` grows the plants, `ThicketShaders` lights them. `ThicketSketch` gives the old painter a few strokes.

## How the meadow is drawn
- `MeadowGarden` plants squares on workers, `MeadowField` keeps them and chooses what to draw, `MeadowShapes` holds the plants, `MeadowShaders` moves and lights them, `MeadowStyle` is the one table of looks, `MeadowPainter` talks to Direct3D.
- A square of 32 yalms comes in three sets: Base (2 tufts to a square yalm, as far as tufts go), Fine (up to 16) and Thick (up to 32, for the ground round the eye). Beyond 400 yalms stand broad clumps, one for 16 square yalms, planted from the wide squares of `IMeadowSource.Broad` and seen to 1500 yalms. Without wide squares the tufts sink into the land at 400.
- Keep, WideKeep and Level stand in the shader and in `MeadowField`: change both. Keep goes to 2 and a little more: 1 is the grid of Base and Fine.
- How high grass grows hangs on the share of meadow within three yalms (`MeadowGarden.Edges`), so paths stay free. For that a square needs its eight neighbours, and waits until they are there.
- **How a plant looks may hang on its place, the time, and how far it is from the player. Never on where the camera looks.** `tests/MeadowTest only=still` compares every plant with itself from frame to frame while the camera turns, swings, tilts, zooms, walks and rides.
- Detail goes by the distance from the player (`WorldFrame.Hub`, `MeadowField.Stand`), because a turn swings the eye round them by twice its distance. Only right before the eye its own distance counts. Without a Hub, or with one further than 30 yalms off, the eye's distance counts as before.
- Each plant learns how bright its ground is in FFXIV's own picture, against what we would have made of it: that holds the zone's exposure, its real fog, shade and lamps. It remembers that while it is out of view (`LightLasts`), and follows changes over some seconds. Who has never seen their ground ask a map of the world in cells of 8 and 64 yalms (`NearSide`), then the mean at their distance. Thickets ask the same map.
- Each plant also remembers whether the scene shows ground below it (`Foot`, `FootLasts`), or plants at ridges would rise and sink with every step. Far clumps take on the colour of their ground with distance, so they need to know nothing of FFXIV's fog.
- Grass is never darker than its ground: at the foot .9 of it in the dark and .56 by day, at the tips a little brighter. By night the whole meadow is a tenth to a fifth brighter than the ground beside it, by day about a third.
- Where FFXIV draws far land lower than it is in its files, clumps sink with it, and go where no land is drawn at all.
- Detail: low aims at 250,000 triangles, normal at 4.5 million, high at 7.5 million; `ease` coarsens everything together where the worst direction from a place would take more. It is weighed a few squares a frame, moves by .002 a frame at most, and is the same whichever way one looks. Until it has followed there may be more triangles.
- A plant comes and goes over about twice the distance: first it gets lower, then thinner (`Grows`).
- The bowls round small kith (`MeadowTread.Small`) are the same from every side. Feet press the grass down by time, not by frame. Distance: short ends at 150 yalms, normal goes to the horizon, far is thicker on the way there.
- Checks: `tests/MeadowTest` (no card; `only=` runs one of stand, change, budget, travel, tread, steady, road, cover, horizon, dark, still, ease, zoom, crawl; `walk=` picks one of the walks of still; `look <name>` draws), `tests/RenderTest` with real Direct3D.

## The meadow in the live game
- `Game/Greens.cs` decides when: Kithlight on, the setting on, kith drawn inside the frame, an open field or a town (`MeadowRules.Land`, TerritoryIntendedUse 0 and 1), no duty, PvP, cutscene, loading screen or group pose (`DalamudHost.MeadowLand`). It stays while FFXIV has the player fight, talk or gather: then `Stage.DrawLand` hands over a frame with nothing but the land.
- Housing wards stay without one. Yards and greens lie on the same terrain, so it would take the borders of every plot, from the ward's own files or from FFXIV's housing manager, and a way to bare a whole plot.
- Drawn apart (on top, or for a frame whose moment was missed) it is left out: it would cover the interface.
- `WorldFrame.Bare` holds round spots for what the server places (aetherytes, event objects, chests, gathering points), from the object table five times a second. People and beasts are walkers, who only part the grass.
- Getting files, sheets and squares is work for the map's own thread. The land is opened while FFXIV shows its loading screen.
- `CardClock` asks the graphics card for its time: a disjoint query and two timestamps in a ring of six, read later, never waited for or flushed, off for good at the first failure. Only while the settings page is open, and for some seconds before the line in the log.

## No hitches
- .NET compiles a method on the thread that first calls it. `Rehearsal` does that beforehand on a quiet thread, and plays a pretend minute, because lists and JSON are only found by using them. What only the interface uses stands in `Rehearsal.Lists`: keep its types the same as in `Ui`.
- Loops that run long on the game's thread carry `AggressiveOptimization`, or .NET compiles them a second time while they run.
- Lands are laid out, saves read, packed and written, and FFXIV's sheets opened on workers. `SaveData.Copy` is what the worker writes from: name every new list in it. NetTests finds a forgotten one.
- `tests/HitchTest` fails when a tick or a drawing takes more than 4 ms in a process that has never run Kithlight before.

## Sculpted kith
- Made in `src/Kithlight.Sculpt`, baked to `Models/Kith/NNN.kith` (docs/SCULPT.md), read by `KithModels` on a worker thread. A file that is missing, damaged or of another version leaves the kith as it was before it was sculpted, with a line in the log.
- `SkinPainter` belongs to `WorldRenderer` and draws every `KithDraw` whose mesh has a `Skin`. The matrices are the same as ever, one for each part. If it can't start, these kith are drawn from stiff parts, and `SkinTrouble` says why.
- Three levels of detail, chosen by height on screen; round a border both are drawn, each in the pixels the other leaves out. Hair is up to ten layers of the near level (fourteen at high detail, none at low), no closer together than a pixel and only where it is longer than one, tips first, so that what they hide costs nothing. It goes to the nearest until the frame's share is used up.
- The nearest kith are drawn once more as the sun sees them, into a sheet of sixteen squares. Their own shading and their shadow on the ground both come from it. The round patch of `ShadowDraw` stays under them, lighter, as the dark between their feet; a kith without one throws no shadow on the ground.
- All that darkens the ground (sun shadows, and the soft patch under everybody) goes into a mask of its own first, which keeps the darkest, and from there onto the picture once (`PaintDark`, `Shaders.Lay`). So shadows over each other are no darker than one. Before anything is drawn the part of the scene's picture where shadows fall is copied; `SkinShaders.Open` finds how bright the ground round each kith is in the sun, and `Lay` never makes a place darker than our shadow would make that ground. In a tree's shade nothing is left to take. Without a picture (drawing apart, for ImGui) only the first half of this holds.
- The scene's shade: for the same kith the finished picture is asked how bright the ground round their feet is, only where its depth fits. Much darker than such a sun would make it means shade, and then the sun's part goes, and the shadow with it. It can't tell dark soil from shade, so it is careful. Where there is no picture to ask (drawing on top, simple) nobody is in shade.
- `SkinPainter.Quality` (0 to 2, the player's "Detail") sets how far fine levels reach, how many throw shadows and how much hair grows.
- The look itself is `SkinShaders.Surface`. tests/ModelSheet compiles the same text as C++, so keep to what both languages know.
- Saved puts back pixel shader samplers 12 and 13 as well now.

## Why kith were invisible in 0.5.0
- They were drawn at the wrong pass. FFXIV has a second screen-sized depth of its own in the middle of its scene and also sets it alone, which looked just like the depth copy before the interface. We drew on a G-buffer there, and a hundred passes covered it. A recording of the real frame showed it: `tests/FrameTest` and `tests/ShadeTest` play it back.
- The first suspect, an add-on that swaps the picture (below), was not it. The section stays because such tools exist.

## ReShade and its add-ons
- ReShade stands in front of Direct3D: the game's device, context and swapchain are its stand-ins. Textures and views are the real ones. A stand-in gives up the real object when asked (QueryInterface) for ReShade's "unwrapped object" id.
- RenoDX, a ReShade add-on many people use for HDR, replaces the game's 8-bit pictures (R8G8B8A8 and B8G8R8A8, screen-sized) with 16-bit float copies. The game never learns of it: right after each OMSetRenderTargets that goes through the stand-in, RenoDX binds its copy instead. Whoever makes a view of the game's own texture draws on something nobody will see. Our own screen-sized pictures get the same treatment if they are made through the stand-in.
- So: everything of ours is made with, and drawn through, the real device and context. The picture to draw on is never a view of our own: it is whatever is really bound, asked of the real context, while the game's picture is the current target.
- "The call succeeded" proves nothing. Drawing has to be seen to arrive.

### What the layer does about it
- The hook stays on the context the game uses. Behind it `Gpu.Real` finds the real one, and only that and its device go to the renderer, CameraProof and Arrival.
- We draw right after the game's own call that begins the interface, so add-ons have done their swap by then, and ask the real context what is bound. Only when we have to draw before a call can the picture be unbound. Then all state is put aside, the game's view is bound once more through the game's context (so add-ons swap it), the real context is asked, and afterwards everything is put back.
- Arrival looks before and after the drawing, and at the backbuffer just before it is shown. On top, it looks from two ImGui draw callbacks around our picture. There it only asks whether the picture landed where the rest of Dalamud's interface goes: the simple way goes there too.
- Bad news that lasts for a second or two sends us one step down: inside, inside at the second moment, on top, simple.
- `/kith render inside`, `top`, `simple`, `auto` set the way until the plugin is loaded again. A way set by hand is never left because of what is seen.

### The scene's viewport (dropped)
0.5.0 also read the viewport each time the game left the scene, and kept the largest. ReShade passes that call on unchanged, so the stand-in was not at fault. The 0x0 in the report was only our own value after it had been cleared for the next frame. But the size used did come from the texture, so what had been kept while drawing did not fit the scene either. Keeping the largest also keeps any viewport the game had already set for its next pass. The texture's used size agrees with the game's resolution and height, so it is what counts now.

## Measured on the director's PC (0.8.0, 1 January 2027, 3440x1440)
- Summerford, normal detail: 77 squares, 61,994 plants, 483,467 triangles in 16 calls: graphics card 0.65 ms for everything of ours, processor 0.46 ms a frame. Limsa: 59,327 triangles, card 0.28 ms.
- So a modern card takes about a million triangles of grass in little more than a millisecond. Budgets from 0.9.1 on: normal aims at 4.5 million triangles, about 4 ms of the card, high at 7.5 million, low stays where it was. Seldom is so much in view: Lower La Noscea had 1.1 million. The processor's part stays under 1 ms.
- The tick was 13 to 17 ms at worst: garbage collections after the map's large arrays.
