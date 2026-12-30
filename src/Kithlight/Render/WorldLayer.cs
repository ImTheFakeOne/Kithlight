using System.Numerics; using System.Text; using Dalamud.Bindings.ImGui; using Dalamud.Hooking; using FFXIVClientStructs.FFXIV.Client.Game.Control; using FFXIVClientStructs.FFXIV.Client.Graphics.Kernel; using FFXIVClientStructs.FFXIV.Client.Graphics.Render; using TerraFX.Interop.DirectX;
using SceneCameras = FFXIVClientStructs.FFXIV.Client.Graphics.Scene.CameraManager; using Task = System.Threading.Tasks.Task;
namespace Kithlight.Render;

/// <summary>
/// Puts our WorldFrame into FFXIV's own frame, or as near to it as this computer allows. Three steps, best first:
///  1. inside the frame: drawn onto the game's picture after its scene and before its interface;
///  2. on top: the same drawing, still hidden by walls, laid over the finished frame, interface and all;
///  3. simple: Working is false, and Stage paints as it did before.
/// Any single frame whose moment didn't come is filled with step 2, so kith never flicker.
///
/// The moment. ID3D11DeviceContext::OMSetRenderTargets is hooked and FrameWatch follows what the game sets. That is our only hook.
/// Resizing comes from IUiBuilder.ResizeBuffers, which Dalamud raises before the real ResizeBuffers whichever way it is hooked itself
/// (also under ReShade), and the end of a frame from IUiBuilder.Draw, which runs inside Present. Hooking the swapchain a third time,
/// beside Dalamud's and perhaps ReShade's hooks, would add risk and tell us nothing new.
///
/// The camera. Control.ViewProjectionMatrix is what the game made for this tick. FFXIV normally moves the camera, draws and presents
/// in one tick, so at our moment it is the picture's own. In case drawing trails behind, the matrices of the last two Presents are kept too,
/// and CameraProof finds out which of the three the graphics card really had. It is taken while the scene is drawn, not when WorldFrame was filled.
///
/// Threads. The hook runs wherever the game draws, everything else on the main thread. One lock guards all of it. The hook never waits
/// for it: if it is taken, that call is let through unseen.
/// </summary>
public sealed unsafe class WorldLayer : IWorldLayer, ILooker, IDisposable
{
    public enum Step { Starting, InFrame, OnTop, Simple }
    delegate void SetTargets(ID3D11DeviceContext* c, uint n, ID3D11RenderTargetView** colours, ID3D11DepthStencilView* depth);
    const int Tries = 5; const long Patience = 2000;

    readonly Func<bool> wanted; readonly object gate = new(); readonly FrameSwap swap = new(); readonly FrameWatch watch; readonly Dictionary<nint, Look> looks = new(256); readonly SceneCamera[] choices = new SceneCamera[CameraChoice.Choices];
    WorldRenderer? renderer; CameraProof? proof; Hook<SetTargets>? hook; Task? making; nint hookedAt; int rehooks, inside, drawingThread, hookThread, uiThread; volatile bool ready, closing, momentOff, gaveUp, wasOn;
    // Set by the hook, read and cleared by the main thread.
    int drew, seen; Matrix4x4 last, before; bool haveLast, haveBefore; SceneCamera camera; bool haveCamera; Vector2 drawnSize, nudge; long lookNumber = -1, lastHeard, lastInFrame, lastSeen; int pass; bool sampled;
    int inFrameFails, onTopFails, noDepth, streak, notes; Step step; string trouble = "", sizeFrom = "", pictureText = "none yet", depthText = "none yet", lawFrom = ""; Vector2 size; DepthLaw law; nint depthNow; uint screenW, screenH; StringBuilder? tape; volatile bool wantTape; volatile string? taped;

    public WorldLayer(Func<bool> wanted) { this.wanted = wanted; watch = new(this); Svc.Pi.UiBuilder.Draw += OnUiDraw; Svc.Pi.UiBuilder.ResizeBuffers += OnResize; }

    public bool Working => ready && !gaveUp && !closing && wanted();
    public Step Now => !wanted() || gaveUp ? Step.Simple : !ready ? Step.Starting : step;
    /// <summary>One line for the settings page.</summary>
    public string Status => Now switch { Step.InFrame => "Drawing inside FFXIV's frame", Step.OnTop => "Drawing with depth, on top", Step.Simple => "Simple drawing", _ => "Getting ready" };
    public WorldFrame Begin() => swap.Begin();

    public void Submit(WorldFrame f)
    {
        long now = Environment.TickCount64; bool fresh = now - swap.LastSubmit > FrameSwap.Lifetime; if (!swap.Submit(f, now) || !Working) return; bool inFrame = Interlocked.Exchange(ref drew, 0) == 1, scene = Interlocked.Exchange(ref seen, 0) == 1;
        if (fresh) { lastInFrame = lastSeen = now; return; } if (scene) lastSeen = now; bool blind = hook is null || momentOff || now - lastSeen > Patience;
        if (inFrame) { lastInFrame = now; streak++; if (step != Step.InFrame && (step == Step.Starting || streak >= 30)) Enter(Step.InFrame, "Kith are drawn inside FFXIV's own frame, before its interface."); return; }
        streak = 0; if (!scene && !blind) return; // No world was drawn: a menu, a loading screen.
        if (step != Step.OnTop && (blind || now - lastInFrame > Patience)) Enter(Step.OnTop, "The moment before FFXIV's interface wasn't found" + (momentOff ? " (" + trouble + ")" : blind ? ": the game's drawing calls aren't reaching us" : "") + ". Kith are drawn with the same depth, but on top of the interface."); DrawOnTop(now);
    }
    void Enter(Step s, string why) { step = s; if (notes++ < 8) Svc.Log.Information(why + " " + Facts()); }

    // --- The main thread, once a frame ---
    void OnUiDraw()
    {
        try
        {
            uiThread = Environment.CurrentManagedThreadId; watch.Presented(); bool on = wanted() && !closing; if (on && !wasOn) { gaveUp = momentOff = false; inFrameFails = onTopFails = noDepth = rehooks = notes = 0; step = Step.Starting; trouble = ""; if (!ready && making is { IsCompleted: true }) making = null; } wasOn = on;
            if (taped is { } text) { taped = null; Svc.Log.Information("One frame of FFXIV, target by target:\n" + text); } if (!on || gaveUp) { if (hook is { IsEnabled: true } h) h.Disable(); return; } if (!ready) { Make(); return; }
            var dev = Device.Instance(); if (dev == null || dev->D3D11DeviceContext == null) return; KeepHooked((ID3D11DeviceContext*)dev->D3D11DeviceContext);
            lock (gate)
            {
                before = last; haveBefore = haveLast; haveLast = ReadCamera(out last);
                // Textures that have been replaced are let go at once, so the old ones can be freed.
                var rt = RenderTargetManager.Instance(); nint d = rt == null || rt->DepthStencil == null ? 0 : (nint)rt->DepthStencil->D3D11Texture2D; if (d != depthNow || dev->Width != screenW || dev->Height != screenH) { if (depthNow != 0) renderer?.ReleaseTargets(); depthNow = d; screenW = dev->Width; screenH = dev->Height; }
            }
        }
        catch (Exception e) { GiveUp("The main step failed", e); }
    }

    /// <summary>Building shaders takes a while, so it is done on a worker, unless the device was made for one thread only.</summary>
    void Make()
    {
        if (making is not null) return; var dev = Device.Instance(); if (dev == null || dev->D3D11DeviceContext == null || dev->SwapChain == null) return; ID3D11Device* d = null; ((ID3D11DeviceContext*)dev->D3D11DeviceContext)->GetDevice(&d); if (d == null) return; nint device = (nint)d;
        void Work()
        {
            WorldRenderer? r = null; CameraProof? p = null; try { r = new WorldRenderer((ID3D11Device*)device); p = new CameraProof((ID3D11Device*)device); } catch (Exception e) { GiveUp("The renderer couldn't be made", e); } finally { ((ID3D11Device*)device)->Release(); }
            if (r is null) return; lock (gate) { if (closing) { p?.Dispose(); r.Dispose(); return; } renderer = r; proof = p; ready = true; }
        }
        if ((d->GetCreationFlags() & (uint)D3D11_CREATE_DEVICE_FLAG.D3D11_CREATE_DEVICE_SINGLETHREADED) != 0) { making = Task.CompletedTask; Work(); } else making = Task.Run(Work);
    }

    /// <summary>Hooks the function the context uses now. Direct3D may swap that function for a variant while the game runs, so it is looked at again each frame.</summary>
    void KeepHooked(ID3D11DeviceContext* c)
    {
        if (momentOff) { if (hook is { IsEnabled: true } off) off.Disable(); return; } nint at = (nint)((ID3D11DeviceContext.Vtbl<ID3D11DeviceContext>*)c->lpVtbl)->OMSetRenderTargets; if (at == 0) return; if (hook is not null && at == hookedAt) { if (!hook.IsEnabled) hook.Enable(); return; }
        if (hook is not null && ++rehooks > 3) { MomentOff("Direct3D keeps changing the function we listen to", null); return; } Unhook();
        try { hookedAt = at; hook = Svc.Interop.HookFromAddress<SetTargets>(at, OnSetTargets); hook.Enable(); } catch (Exception e) { MomentOff("The drawing calls couldn't be followed", e); }
    }
    /// <summary>Off first, then wait until no thread is inside, and only then let it go. False if somebody never came out.</summary>
    bool Unhook()
    {
        if (hook is not { } h) return true; h.Disable(); long until = Environment.TickCount64 + 2000; var spin = new SpinWait(); while (Volatile.Read(ref inside) != 0) { if (Environment.TickCount64 > until) return false; spin.SpinOnce(); } h.Dispose(); hook = null; return true;
    }

    // --- The hook ---
    void OnSetTargets(ID3D11DeviceContext* c, uint n, ID3D11RenderTargetView** colours, ID3D11DepthStencilView* depth)
    {
        Interlocked.Increment(ref inside);
        try
        {
            // Whatever happens to us, the game's own call goes through, once.
            try { if (ready && !closing && !momentOff && drawingThread != Environment.CurrentManagedThreadId) Listen(c, n, colours, depth); } catch (Exception e) { MomentOff("Listening failed", e); } hook!.OriginalDisposeSafe(c, n, colours, depth);
        }
        finally { Interlocked.Decrement(ref inside); }
    }
    void Listen(ID3D11DeviceContext* c, uint n, ID3D11RenderTargetView** colours, ID3D11DepthStencilView* depth)
    {
        long now = Environment.TickCount64; if (now - swap.LastSubmit > FrameSwap.Lifetime) return; var dev = Device.Instance(); if (dev == null || c != dev->D3D11DeviceContext || !Monitor.TryEnter(gate)) return;
        try
        {
            if (closing || renderer is null) return; if (now - lastHeard > FrameSwap.Lifetime) { looks.Clear(); watch.Forget(); } lastHeard = now; /* After a pause the old views may be gone and their addresses used again. */ var rt = RenderTargetManager.Instance(); if (rt == null || rt->DepthStencil == null || dev->SwapChain == null) return; hookThread = Environment.CurrentManagedThreadId;
            watch.SceneDepth = (nint)rt->DepthStencil->D3D11Texture2D; watch.BackBuffer = dev->SwapChain->BackBuffer == null ? 0 : (nint)dev->SwapChain->BackBuffer->D3D11Texture2D; watch.ScreenW = (int)dev->Width; watch.ScreenH = (int)dev->Height;
            if (watch.OnScene) LeavePass(c); nint colour = n > 0 && colours != null ? (nint)colours[0] : 0; bool draw = watch.Bind((int)n, colour, (nint)depth);
            if (watch.Number != lookNumber) { NewFrame(c); draw = false; } if (tape is not null) Write(n, colour, (nint)depth, draw); if (draw && dev->RequestResolutionChange == 0) DrawInFrame(c, (ID3D11Texture2D*)watch.Picture, now);
        }
        catch (Exception e) { if (++inFrameFails >= Tries) MomentOff("Following the game's frame kept failing", e); }
        finally { Monitor.Exit(gate); }
    }
    void NewFrame(ID3D11DeviceContext* c)
    {
        lookNumber = watch.Number; looks.Clear(); drawnSize = default; pass = 0; sampled = false; proof?.Read(c); if (tape is not null) { taped = tape.ToString(); tape = null; } else if (wantTape) { wantTape = false; tape = new(); }
    }
    /// <summary>The scene was drawn on until now. This is when its viewport, its camera and its shaders' constants can be read.</summary>
    void LeavePass(ID3D11DeviceContext* c)
    {
        Volatile.Write(ref seen, 1); uint n = 16; var v = stackalloc D3D11_VIEWPORT[16]; c->RSGetViewports(&n, v); if (n > 0 && v[0].TopLeftX == 0 && v[0].TopLeftY == 0 && v[0].Width * v[0].Height > drawnSize.X * drawnSize.Y) drawnSize = new(v[0].Width, v[0].Height);
        if (!ReadCamera(out var m) || !SceneCamera.From(m, out choices[0])) return; if (!haveLast || !SceneCamera.From(last, out choices[1])) choices[1] = choices[0]; if (!haveBefore || !SceneCamera.From(before, out choices[2])) choices[2] = choices[1];
        nudge = choices[0].Jitter; if (nudge == default && MainCamera() is var r && r != null && r->ProjectionMatrix.M34 != 0) { var j = new Vector2(r->ProjectionMatrix.M31, r->ProjectionMatrix.M32) / r->ProjectionMatrix.M34; if (MathF.Abs(j.X) < .02f && MathF.Abs(j.Y) < .02f) nudge = j; }
        camera = choices[proof?.Choice.Use ?? 0]; haveCamera = true; if (!sampled && proof is { Done: false } p) sampled = p.Sample(c, pass, choices, nudge); pass++;
    }
    Look ILooker.At(nint view)
    {
        if (looks.TryGetValue(view, out var l)) return l; ID3D11Resource* r = null; ((ID3D11View*)view)->GetResource(&r); if (r != null) { D3D11_RESOURCE_DIMENSION kind; r->GetType(&kind); if (kind == D3D11_RESOURCE_DIMENSION.D3D11_RESOURCE_DIMENSION_TEXTURE2D) { D3D11_TEXTURE2D_DESC d; ((ID3D11Texture2D*)r)->GetDesc(&d); l = new((nint)r, (int)d.Width, (int)d.Height); } r->Release(); } looks[view] = l; return l;
    }

    // --- Drawing. The lock is held in both ---
    void DrawInFrame(ID3D11DeviceContext* c, ID3D11Texture2D* picture, long now)
    {
        if (picture == null || !haveCamera || swap.Take(now) is not { } f) return; if (f.Empty) { Volatile.Write(ref drew, 1); return; } if (!Prepare(out var depth, out var cam)) return; D3D11_TEXTURE2D_DESC d; picture->GetDesc(&d); if (d.SampleDesc.Count != 1) { MomentOff("the game's picture has several samples a pixel", null); return; } pictureText = Text(d);
        drawingThread = Environment.CurrentManagedThreadId; try { if (renderer!.Draw(c, picture, depth, size, law.Reversed, cam.ViewProj, cam.Eye, f)) { inFrameFails = 0; Volatile.Write(ref drew, 1); return; } } finally { drawingThread = 0; }
        if (++inFrameFails >= Tries) MomentOff("Drawing in the game's frame kept failing: " + renderer.Problem, null);
    }
    void DrawOnTop(long now)
    {
        lock (gate)
        {
            if (renderer is null || closing) return; var dev = Device.Instance(); if (dev == null || dev->D3D11DeviceContext == null || dev->Width == 0 || dev->Height == 0 || dev->RequestResolutionChange != 0 || swap.Take(now) is not { } f || f.Empty) return;
            if (hook is null || momentOff || !haveCamera || now - lastSeen > Patience) { if (!ReadCamera(out var m) || !SceneCamera.From(m, out camera)) return; haveCamera = true; drawnSize = default; } if (!Prepare(out var depth, out var cam)) { if (++noDepth > 300) GiveUp("FFXIV's depth can't be found", null); return; } noDepth = 0;
            ID3D11ShaderResourceView* view = null; Exception? error = null; drawingThread = Environment.CurrentManagedThreadId; try { view = renderer.DrawApart((ID3D11DeviceContext*)dev->D3D11DeviceContext, dev->Width, dev->Height, depth, size, law.Reversed, cam.ViewProj, cam.Eye, f); } catch (Exception e) { error = e; } finally { drawingThread = 0; }
            if (view == null) { if (++onTopFails >= Tries) GiveUp("Drawing on top kept failing: " + renderer.Problem, error); return; } onTopFails = 0; var vp = ImGui.GetMainViewport(); ImGui.GetBackgroundDrawList().AddImage(new ImTextureID((nint)view), vp.Pos, vp.Pos + vp.Size);
        }
    }

    /// <summary>The scene's depth as it stands: the texture, the part in use, and how distance is stored in it.</summary>
    bool Prepare(out ID3D11Texture2D* depth, out SceneCamera cam)
    {
        depth = null; cam = camera; var rt = RenderTargetManager.Instance(); var dev = Device.Instance(); if (rt == null || dev == null || rt->DepthStencil == null || rt->DepthStencil->D3D11Texture2D == null) return false; var t = rt->DepthStencil; depth = (ID3D11Texture2D*)t->D3D11Texture2D; D3D11_TEXTURE2D_DESC d; depth->GetDesc(&d); depthText = Text(d); if (d.SampleDesc.Count != 1) return false;
        (size, sizeFrom) = SceneSize.Pick((int)d.Width, (int)d.Height, drawnSize, new(t->ActualWidth, t->ActualHeight), new(rt->Resolution_Width, rt->Resolution_Height), rt->RenderHeight, (int)dev->Width, (int)dev->Height);
        var r = MainCamera(); bool standard = r != null && r->StandardZ; bool Agrees(DepthLaw l) => l.Sane && l.Reversed != standard;
        // The measured one first, then the matrix's own, then what the camera says about itself.
        if (proof?.Law is { } real) { law = real; lawFrom = "measured"; } else if (DepthLaw.Of(cam.ViewProj) is var own && Agrees(own)) { law = own; lawFrom = "the camera matrix"; } else if (r != null && r->ProjectionMatrix.M34 != 0 && DepthLaw.OfProjection(r->ProjectionMatrix) is var lens && Agrees(lens)) { law = lens; lawFrom = "the projection"; } else if (r != null && DepthLaw.OfPlanes(r->NearPlane, r->FarPlane, standard, r->FiniteFarPlane) is var planes && planes.Sane) { law = planes; lawFrom = "the camera's planes"; } else { law = DepthLaw.OfPlanes(.1f, 0, standard, false); lawFrom = "a guess"; }
        cam = cam with { ViewProj = law.PutInto(cam.ViewProj) }; renderer!.Jitter = proof is { NudgeKnown: true } ? new Vector2(nudge.X * .5f * size.X, -nudge.Y * .5f * size.Y) : default; return true;
    }
    static Camera* MainCamera()
    {
        var m = SceneCameras.Instance(); if (m == null) return null; var all = m->Cameras; int i = m->CameraIndex; if (i < 0 || i >= all.Length || all[i].Value == null) return null; return all[i].Value->RenderCamera;
    }
    /// <summary>Another thread may be writing it. Two equal readings mean it is whole.</summary>
    static bool ReadCamera(out Matrix4x4 m) { m = default; var c = Control.Instance(); if (c == null) return false; for (int i = 0; i < 4; i++) { m = c->ViewProjectionMatrix; Thread.MemoryBarrier(); Matrix4x4 again = c->ViewProjectionMatrix; if (m == again) return true; } return false; }

    // --- When things change or go wrong ---
    /// <summary>Dalamud calls this before the real ResizeBuffers, which fails if anybody still holds the backbuffer.</summary>
    void OnResize() { try { lock (gate) { renderer?.ReleaseTargets(); looks.Clear(); watch.Forget(); lookNumber = -1; haveCamera = haveLast = haveBefore = false; drawnSize = default; depthNow = 0; } } catch (Exception e) { GiveUp("Letting go before a resize failed", e); } }
    void MomentOff(string why, Exception? e) { if (momentOff) return; momentOff = true; trouble = why; Svc.Log.Warning(e, "Kith can't be drawn inside FFXIV's frame: " + why); }
    void GiveUp(string why, Exception? e) { if (gaveUp) return; gaveUp = true; trouble = why; Svc.Log.Warning(e, "Kith are painted the simple way: " + why); }

    /// <summary>Hook off and empty, then the worker, then what they used.</summary>
    public void Dispose()
    {
        closing = true; Svc.Pi.UiBuilder.Draw -= OnUiDraw; Svc.Pi.UiBuilder.ResizeBuffers -= OnResize; bool clear = Unhook(); try { making?.Wait(15000); } catch (Exception e) { Svc.Log.Warning(e, "The renderer's worker ended badly"); }
        if (!clear) { Svc.Log.Warning("A drawing call never came back, so the renderer is left in memory."); return; } lock (gate) { ready = false; proof?.Dispose(); proof = null; try { renderer?.Dispose(); } catch (Exception e) { Svc.Log.Warning(e, "The renderer didn't close cleanly"); } renderer = null; }
    }

    // --- For bug reports ---
    static string Text(in D3D11_TEXTURE2D_DESC d) => $"{d.Width}x{d.Height} {d.Format.ToString().Replace("DXGI_FORMAT_", "")}"; static string Ask(bool b) => b ? "yes" : "no";
    string Facts() => $"[picture {pictureText}; depth {depthText}, using {size.X:0}x{size.Y:0} from {sizeFrom}]";
    /// <summary>Everything worth knowing, for /kith render.</summary>
    public IReadOnlyList<string> Report()
    {
        lock (gate)
        {
            var o = new List<string> { Status + (trouble == "" ? "" : ". " + trouble) }; var dev = Device.Instance(); var rt = RenderTargetManager.Instance(); if (dev == null || rt == null) return o;
            o.Add($"Screen {dev->Width}x{dev->Height}. Picture {pictureText}. Depth {depthText}, {size.X:0}x{size.Y:0} in use (from {sizeFrom})."); if (rt->DepthStencil != null) o.Add($"Game says: used {rt->DepthStencil->ActualWidth}x{rt->DepthStencil->ActualHeight}, made {rt->DepthStencil->AllocatedWidth}x{rt->DepthStencil->AllocatedHeight}, resolution {rt->Resolution_Width}x{rt->Resolution_Height}, height {rt->RenderHeight} of {rt->MaxRenderHeight}, scale {rt->GraphicsRezoScale:0.###}, upscaler {rt->UpscalerRenderScale:0.###}. Viewport {drawnSize.X:0}x{drawnSize.Y:0}.");
            o.Add($"Moment: known {Ask(watch.Certain)}, {(watch.Where.Copy ? "depth copy" : "interface start")} {watch.Where.Order + 1} of scene {watch.Where.Round + 1}, {watch.Frames} frames watched, {watch.Unknown} without one. Hook on: {Ask(hook is { IsEnabled: true })}. Same thread: {Ask(hookThread == uiThread)}.");
            if (proof is { } p) o.Add($"Camera: {CameraChoice.Names[p.Choice.Use]}{(p.Choice.Forced >= 0 ? " (set by hand)" : "")}, {p.Choice.Agree} of {p.Choice.Votes} votes, {p.Found} of {p.Taken} looks found it. Nudge {p.RealJitter.X:0.#####}, {p.RealJitter.Y:0.#####}, followed: {Ask(p.NudgeKnown)}.");
            o.Add($"Depth: near {law.Near:0.###}, far {(law.Far <= 0 || !float.IsFinite(law.Far) ? "endless" : law.Far.ToString("0"))}, reversed {Ask(law.Reversed)} (from {lawFrom}). Failures: {inFrameFails} inside, {onTopFails} on top. {renderer?.Problem}"); return o;
        }
    }
    /// <summary>Use one of the three cameras whatever was measured. -1 leaves it to us.</summary>
    public void ForceCamera(int which) { lock (gate) if (proof is not null) proof.Choice.Forced = Math.Clamp(which, -1, CameraChoice.Choices - 1); }
    /// <summary>Writes one whole frame of target changes to the log.</summary>
    public void TapeFrame() => wantTape = true;
    void Write(uint n, nint colour, nint depth, bool draw)
    {
        if (tape!.Length > 60000) return; string Name(nint v) { if (v == 0) return "-"; var l = ((ILooker)this).At(v); return (l.Texture == watch.SceneDepth ? "SCENE-DEPTH " : l.Texture == watch.BackBuffer ? "BACKBUFFER " : "") + $"{l.Texture:X}({l.W}x{l.H})"; } tape.Append(n).Append(" colours ").Append(Name(colour)).Append("  depth ").Append(Name(depth)).Append(draw ? "   <- kith drawn before this" : "").Append('\n');
    }
}
