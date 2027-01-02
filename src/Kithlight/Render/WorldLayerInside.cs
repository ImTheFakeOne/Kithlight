using System.Numerics; using FFXIVClientStructs.FFXIV.Client.Graphics.Kernel; using FFXIVClientStructs.FFXIV.Client.Graphics.Render; using TerraFX.Interop.DirectX; using Task = System.Threading.Tasks.Task;
namespace Kithlight.Render;

// Drawing inside FFXIV's scene: after its opaque things are lit, before its glass, water, effects, fog, upscaler and tone mapping. Only when asked for (/kith render scene), and never remembered: after a crash the next start is the usual way.
// SceneWatch counts the passes on the lit picture, SceneProof and SceneLaw find out after which of them it is lit, how bright it is made and how movement is written. Until that is known, in any frame where that pass doesn't come,
// and for good after three failures, ours is drawn on the finished picture as ever, in the same frame, so nothing is ever missing.
public sealed unsafe partial class WorldLayer
{
    volatile bool wantInside, insideReady; Task? insideMaking; SceneProof? sceneProof; readonly SceneWatch scenes = new(); bool insideDone; int insideFails, insideAsk, insideFrames, insideMissed; string insideTrouble = ""; SceneCamera insideWas; Matrix4x4 insideWasRaw; float insideTime; long insideNumber = -2; const int InsideTries = 3;

    /// <summary>From the chat command. pass: after which pass on the lit picture, counted from 0, or -1 to find out.</summary>
    public void Inside(bool on, int pass)
    {
        lock (gate)
        {
            if (!on) { if (wantInside) { wantInside = false; LeaveInside(); } return; } insideTurns = insideGone = 0; insideCame = false; if (sceneProof is { Trouble: not null } broken) { insideReady = false; sceneProof = null; broken.Dispose(); } /* so that asking once more helps */ insideFails = insideFrames = insideMissed = 0; insideTrouble = ""; scenes.Forget(); wantInside = true; if (sceneProof is { } had) { had.Law.Forced = Math.Clamp(pass, -1, SceneLaw.Most - 1); return; } if (insideMaking is { IsCompleted: false }) return; if (renderer is not { } r || real == null) { wantInside = false; insideTrouble = "nothing was drawn yet, so ask once more"; return; }
            ID3D11Device* d = null; real->GetDevice(&d); if (d == null) return; var own = Gpu.Real(d); d->Release(); nint device = (nint)own;
            void Work() { SceneProof? p = null; try { r.MakeScene(); p = new SceneProof((ID3D11Device*)device); p.Law.Forced = Math.Clamp(pass, -1, SceneLaw.Most - 1); lock (gate) { if (closing) p.Dispose(); else { sceneProof = p; insideReady = true; } } } catch (Exception e) { p?.Dispose(); insideTrouble = e.Message; if (!closing) Svc.Log.Warning(e, "Drawing inside the scene couldn't be prepared"); } finally { ((ID3D11Device*)device)->Release(); } }
            if (single) { insideMaking = Task.CompletedTask; Work(); } else insideMaking = Task.Run(Work);
        }
    }
    /// <summary>Back to the usual way, with nothing left of this one but its shaders.</summary>
    void LeaveInside() { insideDone = false; insideNumber = -2; if (renderer is { } r) { r.Proof = null; r.LeaveScene(); } }
    int insideTurns, insideGone; bool insideCame; /* how often it changed between there and the finished picture, for how many pictures it hasn't come, and whether it came in the last one */
    void InsideOff(string why) { wantInside = false; insideTrouble = why; LeaveInside(); Svc.Log.Warning("Ours isn't drawn inside the scene any more, but on the finished picture as before: " + why); }

    /// <summary>A new frame of the game's. The lock is held here and below.</summary>
    void FrameInside(ID3D11DeviceContext* c)
    {
        if (!wantInside || !MayInside || sceneProof is not { } p) { insideDone = false; return; } scenes.End(); if (p.Law.Use >= 0)
        {   // Ours looks a little different in the two places, so going to and fro would flicker. And a pass that doesn't come for two seconds won't.
            if (insideDone) { insideFrames++; insideGone = 0; } else if (insideNumber >= 0) { insideMissed++; } if (!insideDone && ++insideGone >= 120) { insideGone = 0; insideCame = false; p.Law.Lost(); } else if (insideDone != insideCame) { insideCame = insideDone; if (++insideTurns > 12) { InsideOff("the pass it is drawn after comes and goes"); return; } } if (insideFrames % 300 == 299) insideTurns = 0;
        }
        insideDone = false; if (p.Trouble is { } t) { InsideOff("the scene can't be measured: " + t); return; } bool known = p.Law.Moment >= 0 && p.Law.Motion is not null; p.Begin(c, !known && watch.Number % 2 == 0 || watch.Number % 8 == 0); insideAsk = p.Law.Next(scenes.Passes);
    }
    /// <summary>The usual way has shown in this session that it doesn't crash. Before that a crash in here would be held against it, on disk.</summary>
    bool MayInside => insideReady && steps.Proven(1);
    /// <summary>The game is about to set new targets: was that a pass on the lit picture, and the one we wait for?</summary>
    void EndPassInside(uint n, nint colour, nint depth, long now)
    {
        if (!MayInside || sceneProof is not { } p || watch.SceneDepth == 0) return; try { int k = scenes.Leave((int)n, colour, depth); if (k >= 0 && !insideDone && haveCamera) { bool ask = p.Open && k == insideAsk, here = k == p.Law.Use; if (ask || here) AtLit(p, k, ask, here, now); } } catch (Exception e) { if (++insideFails >= InsideTries) InsideOff(e.Message); }
    }
    /// <summary>And what it sets now. After NewFrame, or the first pass of a frame would be counted to the one before.</summary>
    void PassInside(uint n, ID3D11RenderTargetView** colours, nint colour, nint depth)
    {
        if (!MayInside || watch.SceneDepth == 0) return; try
        {
            var rt = RenderTargetManager.Instance(); nint motion = rt == null || rt->Velocity == null ? 0 : (nint)rt->Velocity->D3D11Texture2D; bool moves = false; if (motion != 0) for (uint i = 0; i < n && i < 8 && !moves; i++) moves = colours != null && colours[i] != null && ((ILooker)this).At((nint)colours[i]).Texture == motion;
            var l = colour == 0 ? default : ((ILooker)this).At(colour); var z = depth == 0 ? default : ((ILooker)this).At(depth); scenes.Bind((int)n, colour, depth, l.Texture, z.Texture != 0 && z.Texture == watch.SceneDepth, l.Texture != 0 && l.W == z.W && l.H == z.H, moves, insideDone);
        }
        catch (Exception e) { if (++insideFails >= InsideTries) InsideOff(e.Message); }
    }
    void AtLit(SceneProof p, int k, bool ask, bool here, long now)
    {
        var dev = Device.Instance(); if (dev == null || dev->RequestResolutionChange != 0 || !Prepare(out var depth, out var cam)) return; var rt = RenderTargetManager.Instance(); var motion = rt->Velocity == null ? null : (ID3D11Texture2D*)rt->Velocity->D3D11Texture2D; var onto = ReallyBound(false); if (onto == null) return; drawingThread = Environment.CurrentManagedThreadId; try
        {
            // The game can change its targets in ways we don't hear of. Only a picture that goes with the scene's depth is the lit one.
            { var (w, h, _, n) = Gpu.PictureOf(onto); D3D11_TEXTURE2D_DESC d; depth->GetDesc(&d); if (w != d.Width || h != d.Height || n != 1) return; }
            if (ask) { ID3D11Resource* r = null; onto->GetResource(&r); if (r != null) { aside!.Take(real); try { if (motion != null) p.Moves(real, motion, size); if (!here) p.Lit(real, (ID3D11Texture2D*)r, size, k); } finally { aside.Restore(real); r->Release(); } } } if (!here) return; if (swap.Take(now) is { } f) Draw(f); if (ask) Look(); // with ours in it, as the finished picture will have it
            void Look() { ID3D11Resource* r = null; onto->GetResource(&r); if (r == null) return; aside!.Take(real); try { p.Lit(real, (ID3D11Texture2D*)r, size, k); } finally { aside.Restore(real); r->Release(); } }
            void Draw(WorldFrame f)
            {
            // The camera with its nudge: ours stands where the scene does, to a part of a texel.
            var nudged = new SceneCamera(law.PutInto(cameraRaw), cam.Eye, cam.Jitter); bool own = Own, follows = insideNumber == watch.Number - 1; if (own) exact!.KnowsInside(cameraRaw, nudged, choices); renderer!.Exact = own ? exact : null; renderer.Nudge = default; renderer.Proof = p; p.Nudges = follows ? insideWas.Jitter - cam.Jitter : default; var was = follows ? p.Law.Nudged ? insideWasRaw : insideWas.ViewProj : p.Law.Nudged ? cameraRaw : cam.ViewProj;
            var how = new SceneHow(p.Law.Exposure, cam.Jitter, Relative(was, cam.Eye), follows ? insideTime : f.Time, p.Law.Motion ?? default, p.Law.Nudged); long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); bool ok; card.Begin(real); try { ok = renderer.DrawInside(real, onto, depth, p.Law.Motion is null || scenes.MotionLater ? null : motion, size, law.Reversed, nudged.ViewProj, cam.Eye, f, how); } finally { card.End(real); } drawTook += (System.Diagnostics.Stopwatch.GetElapsedTime(t0).TotalMilliseconds - drawTook) * .05;
            if (!ok) { if (++insideFails >= InsideTries) InsideOff("drawing there kept failing: " + renderer.Problem); return; } insideFails = 0; insideDone = true; insideWas = cam; insideWasRaw = cameraRaw; insideTime = f.Time; insideNumber = watch.Number; diary.Drawn(); Volatile.Write(ref drew, 1);
            }
        }
        finally { drawingThread = 0; onto->Release(); }
    }
    /// <summary>The interface begins. Looks at the finished picture, if this frame is being asked about. True: ours is in it already.</summary>
    bool EndInside(long now)
    {
        if (!MayInside || sceneProof is not { } p) return false; if (p.Open && watch.Bound) { var v = ReallyBound(true); if (v != null) { ID3D11Resource* r = null; v->GetResource(&r); v->Release(); if (r != null) { drawingThread = Environment.CurrentManagedThreadId; try { aside!.Take(real); try { p.Shown(real, (ID3D11Texture2D*)r, scenes.Passes); } finally { aside.Restore(real); } } finally { drawingThread = 0; r->Release(); } } } } if (!insideDone) return false; inFrameFails = 0; Volatile.Write(ref drew, 1); return true;
    }
    /// <summary>A matrix for places relative to the eye, worked out with enough digits for a place far from the middle of a zone.</summary>
    static Matrix4x4 Relative(in Matrix4x4 m, Vector3 e)
    {
        static float S(float a, float b, float c, float t, Vector3 e) => (float)((double)a * e.X + (double)b * e.Y + (double)c * e.Z + t); return new(m.M11, m.M12, 0, m.M14, m.M21, m.M22, 0, m.M24, m.M31, m.M32, 0, m.M34, S(m.M11, m.M21, m.M31, m.M41, e), S(m.M12, m.M22, m.M32, m.M42, e), 0, S(m.M14, m.M24, m.M34, m.M44, e));
    }
    string InsideNote() => $"Inside the scene: {(wantInside ? MayInside && sceneProof is { } p ? $"{(p.Law.Use < 0 ? "finding out where" : $"drawn there in {insideFrames} frames and not in {insideMissed}, movement {(renderer?.Moved == true ? "written" : "not written")}")}; {p.Law}; {scenes.Passes} passes on the lit picture{(scenes.MotionLater ? ", movement is painted after us" : "")}{(p.Trouble is { } t ? $"; measuring stopped: {t}" : "")}" : insideReady ? "waiting until the usual way has drawn for some seconds" : "getting ready" : "no")}{(insideTrouble == "" ? "" : $" ({insideTrouble})")}.";
}
