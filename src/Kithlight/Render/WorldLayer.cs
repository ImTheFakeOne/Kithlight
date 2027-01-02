using System.Numerics; using Dalamud.Bindings.ImGui; using Dalamud.Hooking; using FFXIVClientStructs.FFXIV.Client.Game.Control; using FFXIVClientStructs.FFXIV.Client.Graphics.Kernel; using FFXIVClientStructs.FFXIV.Client.Graphics.Render; using TerraFX.Interop.DirectX;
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
/// The camera. What counts is the matrix the scene's own shaders had for this very picture. CameraProof finds out in which constants it stands, and from then on ExactCamera has the
/// graphics card hand it to our shaders in the same frame, whoever else moved the camera meanwhile. The processor needs one too, to choose what is in sight, and in case that fails:
/// Control.ViewProjectionMatrix is what the game made for this tick. In case drawing trails behind, the matrices of the last two Presents are kept too, and what was read back from the card
/// decides, again and again, which of them comes nearest. It is taken while the scene is drawn, not when WorldFrame was filled.
///
/// Threads. The hook runs wherever the game draws, everything else on the main thread. One lock guards all of it. The hook never waits
/// for it: if it is taken, that call is let through unseen.
///
/// The picture. ReShade stands in front of the game's device and context, and its add-ons may put a copy of the game's picture in its place each time
/// it is bound. So we listen on the context the game uses, but make and draw everything with the real one, and draw on whatever is really bound.
/// Then Arrival looks whether kith got there and to the screen, and StepDown leaves a way that nobody sees.
///
/// Crashes. A bad pointer in native code can't be caught, so FirstSteps leaves a mark on disk while a way of drawing is new. And nothing here
/// touches Direct3D or hooks anything until Kithlight is being played.
/// </summary>
public sealed unsafe partial class WorldLayer : IWorldLayer, ILooker, IDisposable
{
    public enum Step { Starting, InFrame, OnTop, Simple }
    delegate void SetTargets(ID3D11DeviceContext* c, uint n, ID3D11RenderTargetView** colours, ID3D11DepthStencilView* depth);
    const int Tries = 5; const long Patience = 2000;

    readonly Func<bool> wanted; readonly FirstSteps steps; readonly object gate = new(); readonly FrameSwap swap = new(); readonly FrameWatch watch; readonly Dictionary<nint, Look> looks = new(256); readonly SceneCamera[] choices = new SceneCamera[CameraChoice.Choices]; readonly Matrix4x4[] raws = new Matrix4x4[CameraChoice.Choices]; readonly CameraDiary diary = new();
    WorldRenderer? renderer; CameraProof? proof; ExactCamera? exact; Arrival? arrival; Saved? aside; ID3D11DeviceContext* real; /* What stands behind context, which is the game's. Ours to release. */ Tap? hook; readonly List<Tap> old = new(); Task? making; nint context; int rehooks, hookThread, uiThread, missedLock; volatile int drawingThread; volatile bool ready, closing, momentOff, gaveUp, warming; bool wasOn, wasOff, resting = true, single; long asked = long.MinValue / 2;
    // Set by the hook, read and cleared by the main thread.
    int drew, seen; Matrix4x4 last, before; bool haveLast, haveBefore; SceneCamera camera; Matrix4x4 cameraRaw; bool haveCamera; long lookNumber = -1, lastHeard, lastInFrame, lastSeen; int pass; bool sampled;
    int inFrameFails, onTopFails, noDepth, streak, notes; Step step; string trouble = "", sizeFrom = "", pictureText = "none yet", depthText = "none yet", lawFrom = ""; Vector2 size; DepthLaw law; nint depthNow, drawnDepth; int shown; uint screenW, screenH; SceneTape? tape, played; volatile bool wantTape; long tapeAsked; volatile string? taped; uint tapeN; bool tapedG; readonly Dictionary<nint, int> tapedLit = new(); float turning;
    readonly StepDown down = new(); int judged = 1, late; bool pending, measured, sameTexture, reboundLast; string reallyText = "not known yet", arrivalTrouble = ""; long arrivedAt; volatile int forced; volatile bool again; WorldFrame? topFrame; SceneCamera topCamera; bool topBegun;

    public WorldLayer(Func<bool> wanted, FirstSteps steps) { this.wanted = wanted; this.steps = steps; watch = new(this); showing = this; Svc.Pi.UiBuilder.Draw += OnUiDraw; Svc.Pi.UiBuilder.ResizeBuffers += OnResize; }

    /// <summary>Asking is what wakes us: Stage does so in every frame it has something to show.</summary>
    public bool Working { get { asked = Environment.TickCount64; return Usable; } }
    bool Usable => ready && !gaveUp && !closing && forced != 3 && wanted();
    public Step Now => !wanted() || gaveUp || forced == 3 ? Step.Simple : !ready ? Step.Starting : step;
    /// <summary>One line for the settings page.</summary>
    public string Status => wanted() && forced == 0 && steps.Banned > 0 && Now != Step.InFrame ? StepDown.Line(steps.Banned, steps.Why) : Now switch { Step.InFrame => "Drawing inside FFXIV's frame", Step.OnTop => "Drawing with depth, on top", Step.Simple => "Simple drawing", _ => "Getting ready" } + (wanted() && forced > 0 ? ", as set by /kith render" : "");
    public WorldFrame Begin() => swap.Begin();
    readonly CardClock card = new(); double drawTook;
    /// <summary>How long the graphics card needs for ours, in milliseconds. Asking is what makes it measure. 0: not known.</summary>
    public double CardTook => card.Took;
    /// <summary>How the meadow runs, for the log.</summary>
    public string MeadowNote { get { double t = card.Took; lock (gate) return renderer is not { } r ? "Nothing is drawn yet." : $"{r.Meadow?.ToString() ?? $"Meadow: none ({r.MeadowTrouble})"}. All our drawing {drawTook:F2} ms a frame, graphics card {(card.Problem is { } p ? $"not measured ({p})" : t > 0 ? $"{t:F2} ms" : "not known")}. {CameraNote(true)}"; } }
    /// <summary>Which camera is used, how sure that is, and how smoothly pictures come. afresh: what was worst is counted anew from here, so that each line in the log tells of its own minute.</summary>
    string CameraNote(bool afresh)
    {
        if (proof is not { } p) return ""; bool own = exact is { Trouble: null } && p.Place is not null && p.Choice.Forced < 0; string o = $"Camera: {(own ? $"the picture's own, from {p.Place}" : CameraChoice.Names[p.Choice.Use])}{(p.Choice.Forced >= 0 ? " (set by hand)" : "")}{(own ? $" (otherwise {CameraChoice.Names[p.Choice.Use]})" : "")}, {p.Found} of {p.Taken} looks found it{(p.Older > 0 ? $", {p.Older} only an older one" : "")}, {p.Choice.Agree} of {p.Choice.Votes} agreed while turning";
        if (exact is { } x) o += $", on the card in {x.Used} frames and not in {x.Unused}{(x.Trouble is { } t ? $", off because: {t}" : "")}"; o += $". {diary.Tell(p.Choice, screenW)} Nudge {p.RealJitter.X * screenW / 2:0.###}, {p.RealJitter.Y * screenH / 2:0.###} pixels, {choices[0].Jitter.X * screenW / 2:0.###}, {choices[0].Jitter.Y * screenH / 2:0.###} in the game's matrix. Drawn on the main thread: {Ask(hookThread == uiThread)}. {missedLock} calls unseen. {(wantInside ? InsideNote() + " " : "")}Around us: {Around.Names}.";
        if (afresh) { diary.Afresh(); p.Choice.Afresh(); } return o;
    }

    public void Submit(WorldFrame f) { try { Hand(f); } catch (Exception e) { GiveUp("Handing over a frame failed", e); } }
    void Hand(WorldFrame f)
    {
        long now = Environment.TickCount64; bool fresh = now - swap.LastSubmit > FrameSwap.Lifetime; if (!Usable) return; Mark(now); if (!swap.Submit(f, now)) return; bool inFrame = Interlocked.Exchange(ref drew, 0) == 1, scene = Interlocked.Exchange(ref seen, 0) == 1;
        if (fresh) Warm(f); if (fresh || warming) { lastInFrame = lastSeen = now; return; } if (scene) lastSeen = now; bool blind = hook is null || momentOff || now - lastSeen > Patience;
        if (inFrame) { steps.Drew(1, now); lastInFrame = now; streak++; if (step != Step.InFrame && (step == Step.Starting || streak >= 30)) Enter(Step.InFrame, "Kith are drawn inside FFXIV's own frame, before its interface."); return; }
        if (forced == 1 && !momentOff) return; // Only inside, and only then, or nobody could tell which of the two they see.
        streak = 0; if (!scene && !blind) return; // No world was drawn: a menu, a loading screen.
        if (step != Step.OnTop && (blind || now - lastInFrame > Patience)) Enter(Step.OnTop, (momentOff ? "Not inside FFXIV's frame: " + (trouble == "" ? "set by hand" : trouble) : "The moment before FFXIV's interface wasn't found" + (blind ? ": the game's drawing calls aren't reaching us" : "")) + ". Kith are drawn with the same depth, but on top of the interface."); Mark(now); DrawOnTop(now);
    }
    /// <summary>On disk before the way we draw now is used for the first time.</summary>
    // While on top the moment is still looked for, and may be drawn at, so the way inside the frame stays marked until it is proven or given up.
    void Mark(long now) => steps.Begin(momentOff || step == Step.OnTop && steps.Proven(1) ? 2 : 1, now);
    /// <summary>
    /// Makes the shapes of everybody in sight when kith appear. That takes some tens of milliseconds the first time, so a worker does it, holding the lock,
    /// and until it is done nothing is drawn and the main thread keeps off the lock. It gets a list of its own, because the frame will be filled again.
    /// </summary>
    void Warm(WorldFrame f)
    {
        if (single || f.Kith.Count == 0) return; var w = new WorldFrame(); w.Kith.AddRange(f.Kith); warming = true;
        making = Task.Run(() => { try { lock (gate) if (!closing) renderer?.Ready(w); } catch (Exception e) { if (!closing) Svc.Log.Warning(e, "Shapes couldn't be made ahead"); } finally { warming = false; } });
    }
    void Enter(Step s, string why) { step = s; Judge(s == Step.OnTop ? 2 : 1); if (notes++ < 8) Svc.Log.Information(why + " " + Facts()); }

    /// <summary>From now on this way is the one that has to prove itself.</summary>
    void Judge(int way, bool afresh = false) { lock (gate) { if (judged == way && !afresh) return; judged = way; pending = measured = false; late = 0; arrivalTrouble = ""; down.Start(); arrival?.Reset(); } }
    /// <summary>What Arrival has found out so far.</summary>
    Seen Found() => arrivalTrouble != "" || arrival is null ? Seen.Blind : arrival.Now switch { Verdict.Arrives => Seen.Arrives, Verdict.NothingDrawn => Seen.Nothing, Verdict.Lost => Seen.Lost, _ => arrival.Problem is null ? Seen.Unsure : Seen.Blind };
    /// <summary>After each frame of ours that was looked at. Nobody sees what we draw: one step down, and remember it. A way set by hand is left alone.</summary>
    void Weigh(long now)
    {
        if (!measured) return; measured = false; var v = Found(); if (v == Seen.Arrives && down.Last != v) arrivedAt = now; bool leave = down.Tell(v, now);
        if (v == Seen.Arrives && now - arrivedAt > 30000) { arrivedAt = now; arrival?.Reset(); } // It stops looking once it is sure, and people switch their tools on and off.
        if (!leave) return;
        if (judged == 1 && v == Seen.Lost && !watch.AtCopy) { Svc.Log.Warning($"Kith drawn as the interface begins don't reach the screen, so they are drawn at the depth copy now. {arrival?.Told}. {Facts()}"); watch.AtCopy = true; if (forced == 0) steps.TrySecond(); Judge(1, true); return; }
        if (forced != 0) return; int way = judged; Svc.Log.Warning($"Kith aren't seen: {v}. {arrival?.Told}. {arrivalTrouble} {Facts()}"); steps.Leave(way, (int)v); string why = StepDown.Reason(way, (int)v); if (way == 1) MomentOff(why, null); else GiveUp(why, null);
    }

    // --- The main thread, once a frame ---
    void OnUiDraw()
    {
        try
        {
            uiThread = Environment.CurrentManagedThreadId; watch.Presented(); diary.Shown(System.Diagnostics.Stopwatch.GetTimestamp()); long now = Environment.TickCount64; bool on = wanted() && !closing, idle = now - asked > 2000; if (!on) wasOff = true;
            if (on && (!wasOn || again))
            {
                again = false; if (wasOff) steps.Forgive(); wasOff = false; int by = forced; gaveUp = by == 0 && steps.Banned >= 2; momentOff = by == 0 ? steps.Banned >= 1 : by == 2; trouble = by == 0 && momentOff ? StepDown.Reason(steps.Banned, steps.Why) : ""; if (trouble != "") Svc.Log.Warning(StepDown.Line(steps.Banned, steps.Why)); lock (gate) watch.AtCopy = steps.SecondMoment; Judge(momentOff ? 2 : 1, true);
                inFrameFails = onTopFails = noDepth = rehooks = notes = 0; step = Step.Starting; if (!ready && making is { IsCompleted: true }) making = null;
            }
            wasOn = on; if (taped is { } text) { taped = null; Svc.Log.Information("One frame of FFXIV, target by target:\n" + text); }
            // Nobody is playing: let go of everything of the game's, and after a while leave its drawing calls alone too.
            if (!on || gaveUp || idle || forced == 3) { Rest(); if (!on || gaveUp || forced == 3 || now - asked > 30000) hook?.Off(); return; } resting = false; Mark(now); if (!ready) { Make(); return; }
            var dev = Device.Instance(); if (dev == null || dev->D3D11DeviceContext == null) return; if ((nint)dev->D3D11DeviceContext != context) { GiveUp("FFXIV made itself a new Direct3D device", null); return; } KeepHooked((ID3D11DeviceContext*)dev->D3D11DeviceContext); if (warming) return;
            lock (gate)
            {
                LookAtScreen(dev); Weigh(now); before = last; haveBefore = haveLast; haveLast = ReadCamera(out last);
                // Textures that have been replaced are let go at once, so the old ones can be freed.
                var rt = RenderTargetManager.Instance(); nint d = rt == null || rt->DepthStencil == null ? 0 : (nint)rt->DepthStencil->D3D11Texture2D; if (d != depthNow || dev->Width != screenW || dev->Height != screenH) { if (depthNow != 0) { renderer?.ReleaseTargets(); arrival?.Reset(); pending = false; } depthNow = d; screenW = dev->Width; screenH = dev->Height; }
            }
        }
        catch (Exception e) { GiveUp("The main step failed", e); }
    }

    /// <summary>The finished frame, just before it is shown and before Dalamud draws on it: did kith drawn inside the frame get there?</summary>
    void LookAtScreen(Device* dev)
    {
        if (!pending || arrival is null || real == null || dev->SwapChain == null || dev->SwapChain->DXGISwapChain == null) return; if (watch.SeesScreen && !watch.Finished && ++late < 240) return; /* That frame isn't on it yet. */ pending = false; late = 0;
        var chain = Gpu.Real((IDXGISwapChain*)dev->SwapChain->DXGISwapChain); ID3D11Texture2D* back = null; bool got = chain->GetBuffer(0, TerraFX.Interop.Windows.Windows.__uuidof<ID3D11Texture2D>(), (void**)&back).SUCCEEDED && back != null; chain->Release(); if (!got) { arrivalTrouble = "The screen's picture can't be had."; measured = true; return; }
        drawingThread = Environment.CurrentManagedThreadId; try { arrival.Final(real, back); measured = true; } catch (Exception e) { Unmeasured(e); } finally { drawingThread = 0; back->Release(); }
    }
    void Unmeasured(Exception e) { measured = true; if (arrivalTrouble != "") return; arrivalTrouble = e.Message; Svc.Log.Warning(e, "It can't be seen whether kith arrive"); }

    void Rest()
    {
        if (resting || warming) return; resting = true; steps.Rest(); Forget();
    }
    /// <summary>Building shaders takes a while, so it is done on a worker, unless the device was made for one thread only.</summary>
    void Make()
    {
        if (making is not null) return; var dev = Device.Instance(); if (dev == null || dev->D3D11DeviceContext == null || dev->SwapChain == null) return; var c = Gpu.Real((ID3D11DeviceContext*)dev->D3D11DeviceContext); ID3D11Device* d = null, given = null; c->GetDevice(&given); if (given == null) { c->Release(); return; } d = Gpu.Real(given); given->Release(); nint device = (nint)d; context = (nint)dev->D3D11DeviceContext; lock (gate) { Gpu.Free(ref real); real = c; }
        void Work()
        {
            WorldRenderer? r = null; CameraProof? p = null; ExactCamera? x = null; Saved? s = null; Arrival? a = null; try { r = new WorldRenderer((ID3D11Device*)device); p = new CameraProof((ID3D11Device*)device); Around.Look(); try { x = new ExactCamera((ID3D11Device*)device) { Found = Told }; } catch (Exception e) { Svc.Log.Warning(e, "The picture's own camera can't be handed on, so the one the game tells of is used"); } foreach (var t in new[] { typeof(ExactCamera), typeof(CameraProof), typeof(CameraChoice), typeof(SceneCamera), typeof(DepthLaw), typeof(CameraDiary), typeof(FrameWatch) }) foreach (var m in t.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)) if (!m.ContainsGenericParameters && !m.IsAbstract) try { System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(m.MethodHandle); } catch { } /* then it is compiled when it is first called */ s = new Saved((ID3D11Device*)device); a = new Arrival(); r.Watch = a; } catch (Exception e) { if (!closing) GiveUp("The renderer couldn't be made", e); } finally { ((ID3D11Device*)device)->Release(); }
            if (a is null) { s?.Dispose(); x?.Dispose(); p?.Dispose(); r?.Dispose(); return; } lock (gate) { if (closing) { a.Dispose(); s!.Dispose(); x?.Dispose(); p!.Dispose(); r!.Dispose(); return; } renderer = r; proof = p; exact = x; aside = s; arrival = a; ready = true; }
        }
        single = (d->GetCreationFlags() & (uint)D3D11_CREATE_DEVICE_FLAG.D3D11_CREATE_DEVICE_SINGLETHREADED) != 0; if (single) { making = Task.CompletedTask; Work(); } else making = Task.Run(Work);
    }

    /// <summary>The card's own camera of some frames ago, beside what the processor could choose from then. The lock is held.</summary>
    void Told(SceneCamera real, DepthLaw law, bool atZero, SceneCamera[] then) { if (proof is not { } p) return; p.Choice.Judge(new CameraHit(0, false, atZero, real, law, 0), then); p.Tell(real, law); }

    /// <summary>Hooks the function the context uses now. Direct3D may swap that function for a variant while the game runs, so it is looked at again each frame.</summary>
    void KeepHooked(ID3D11DeviceContext* c)
    {
        if (momentOff) { hook?.Off(); return; } nint at = (nint)((ID3D11DeviceContext.Vtbl<ID3D11DeviceContext>*)c->lpVtbl)->OMSetRenderTargets; if (at == 0) return; if (hook is { } h && h.At == at) { h.On(); return; }
        if (hook is { } was) { was.Off(); old.Add(was); hook = null; if (++rehooks > 3) { MomentOff("Direct3D keeps changing the function we listen to", null); return; } }
        try { var t = old.Find(o => o.At == at); if (t is null) t = new Tap(this, at); else old.Remove(t); hook = t; t.On(); } catch (Exception e) { MomentOff("The drawing calls couldn't be followed", e); }
    }
    /// <summary>
    /// All hooks off, then wait until no thread is in one, and only then let them go. A thread can also stand between the function's first byte and our
    /// counter, or between the counter and the way out, where nobody can see it, so it has to stay quiet for a while. False if somebody never came out.
    /// </summary>
    bool Unhook()
    {
        if (hook is { } h) { old.Add(h); hook = null; } if (old.Count == 0) return true; foreach (var t in old) t.Off(); long now = Environment.TickCount64, until = now + 2000, busy = now;
        while (now - busy < 60) { Thread.Sleep(1); now = Environment.TickCount64; foreach (var t in old) if (t.Inside != 0) busy = now; if (now > until) return false; } foreach (var t in old) t.Let(); old.Clear(); return true;
    }

    // --- The hook ---
    /// <summary>One hooked function. Each has its own, so a thread that comes late always finds the original it belongs to.</summary>
    sealed class Tap
    {
        readonly WorldLayer layer; readonly Hook<SetTargets> hook; int inside; public readonly nint At; public int Inside => Volatile.Read(ref inside); public bool IsEnabled => hook.IsEnabled;
        public Tap(WorldLayer layer, nint at) { this.layer = layer; At = at; hook = Svc.Interop.HookFromAddress<SetTargets>(at, Heard); }
        public void On() { if (!hook.IsEnabled) hook.Enable(); } public void Off() { if (hook.IsEnabled) hook.Disable(); } public void Let() => hook.Dispose();
        void Heard(ID3D11DeviceContext* c, uint n, ID3D11RenderTargetView** colours, ID3D11DepthStencilView* depth)
        {
            Interlocked.Increment(ref inside);
            try { bool after = layer.Hear(c, n, colours, depth); /* Never throws, nor does HearAfter. */ hook.OriginalDisposeSafe(c, n, colours, depth); if (after) layer.HearAfter(c); } finally { Interlocked.Decrement(ref inside); }
        }
    }
    /// <summary>Whatever happens to us in here, the game's own call goes through afterwards, once.</summary>
    bool Hear(ID3D11DeviceContext* c, uint n, ID3D11RenderTargetView** colours, ID3D11DepthStencilView* depth)
    {
        try { if (ready && !closing && !momentOff && !gaveUp && (nint)c == context && drawingThread != Environment.CurrentManagedThreadId) return Listen(c, n, colours, depth); }
        catch (Exception e) { try { MomentOff("Listening failed", e); } catch { } }
        return false;
    }
    /// <summary>The game's call has gone through, and with it whatever other tools do to it. What is bound now is what the interface will be drawn on.</summary>
    void HearAfter(ID3D11DeviceContext* c)
    {
        try
        {
            if (!ready || closing || momentOff || gaveUp || !Monitor.TryEnter(gate)) return;
            try { if (!closing && renderer is not null && real != null && watch is { After: true, Picture: not 0 }) DrawInFrame(c, Environment.TickCount64); } catch (Exception e) { if (++inFrameFails >= Tries) MomentOff("Drawing in the game's frame kept failing", e); } finally { Monitor.Exit(gate); }
        }
        catch (Exception e) { try { MomentOff("Drawing in the game's frame failed", e); } catch { } }
    }
    /// <summary>True: draw once the call has gone through.</summary>
    bool Listen(ID3D11DeviceContext* c, uint n, ID3D11RenderTargetView** colours, ID3D11DepthStencilView* depth)
    {
        long now = Environment.TickCount64; if (now - swap.LastSubmit > FrameSwap.Lifetime) return false; var dev = Device.Instance(); if (dev == null || c != dev->D3D11DeviceContext) return false; if (!Monitor.TryEnter(gate) && !Waited(now)) return false;
        try
        {
            if (closing || renderer is null || real == null) return false; if (now - lastHeard > FrameSwap.Lifetime) { looks.Clear(); watch.Forget(); } lastHeard = now; /* After a pause the old views may be gone and their addresses used again. */ int pictures = watch.Shown; if (pictures != shown) { shown = pictures; looks.Clear(); } /* So is each picture shown: while no world is drawn no frame ends. */ var rt = RenderTargetManager.Instance(); if (rt == null || rt->DepthStencil == null || dev->SwapChain == null) return false; hookThread = Environment.CurrentManagedThreadId;
            watch.SceneDepth = (nint)rt->DepthStencil->D3D11Texture2D; watch.BackBuffer = dev->SwapChain->BackBuffer == null ? 0 : (nint)dev->SwapChain->BackBuffer->D3D11Texture2D; watch.ScreenW = (int)dev->Width; watch.ScreenH = (int)dev->Height;
            if (watch.OnScene) LeavePass(real); if (tape is not null) Taping(() => TapeLeave(real)); nint colour = n > 0 && colours != null ? (nint)colours[0] : 0; if (wantInside) EndPassInside(n, colour, (nint)depth, now); bool draw = watch.Bind((int)n, colour, (nint)depth); if (watch.OnScene) drawnDepth = watch.SceneDepth;
            if (watch.Number != lookNumber) { NewFrame(real); draw = false; } if (wantInside) PassInside(n, colours, colour, (nint)depth); if (tape is not null) { var (n1, c1, z1) = ((nint)n, (nint)colours, (nint)depth); string note = draw ? $"   <- kith drawn {(watch.After ? "after" : "before")} this" : ""; tapeN = n; Taping(() => { tape!.Enter((uint)n1, (ID3D11RenderTargetView**)c1, (ID3D11DepthStencilView*)z1, note); if (note != "") TapeMoment(real); }); } if (!draw || dev->RequestResolutionChange != 0) return false; if (watch.After) return true; DrawInFrame(c, now);
        }
        catch (Exception e) { if (++inFrameFails >= Tries) MomentOff("Following the game's frame kept failing", e); }
        finally { Monitor.Exit(gate); }
        return false;
    }
    /// <summary>Somebody holds the lock. They need it for far less than a thousandth of a second, and a call we don't see can cost a whole picture its meadow, so wait that long, but not for the worker who makes shapes, and not again at once.</summary>
    bool Waited(long now) { if (!warming && now >= waitAgain) { /* Not Monitor's own waiting: on a thread with windows that lets their messages in, in the middle of the game's call, and it may sleep for fifteen milliseconds. */ var spin = new SpinWait(); long from = System.Diagnostics.Stopwatch.GetTimestamp(); do { spin.SpinOnce(-1); if (Monitor.TryEnter(gate)) return true; } while (System.Diagnostics.Stopwatch.GetElapsedTime(from).TotalMilliseconds < 1); waitAgain = now + 100; } missedLock++; return false; }
    long waitAgain; int strays;
    void NewFrame(ID3D11DeviceContext* c)
    {
        lookNumber = watch.Number; looks.Clear(); pass = 0; sampled = false; proof?.Read(c); exact?.Begin(c); if (proof?.Place is not null && exact is not null && exact.Astray()) { if (strays++ < 8) Svc.Log.Information($"The scene's camera isn't at {proof.Place} any more, so it is looked for again."); proof.Again(); } FrameInside(real); diary.Scene(); if (wantTape || tape is not null || played is not null) Taping(() => TapeBegins(real));
    }
    /// <summary>The scene was drawn on until now. This is when its camera and its shaders' constants can be read.</summary>
    void LeavePass(ID3D11DeviceContext* c)
    {
        Volatile.Write(ref seen, 1); if (!ReadCamera(out var m) || !SceneCamera.From(m, out choices[0])) return; raws[0] = m; void Else(int i, bool have, in Matrix4x4 w, int or) { if (have && SceneCamera.From(w, out choices[i])) raws[i] = w; else { choices[i] = choices[or]; raws[i] = raws[or]; } }
        Else(1, haveLast, last, 0); Else(2, haveBefore, before, 1); var rc = MainCamera(); Else(3, rc != null, rc == null ? default : (Matrix4x4)rc->ViewMatrix * (Matrix4x4)rc->ProjectionMatrix, 0); int use = proof?.Choice.Use ?? 0; camera = choices[use]; cameraRaw = raws[use]; haveCamera = true; if (pass == 0) diary.Turned(turning = SceneCamera.Apart(choices[0], choices[1]));
        if (proof?.Place is { } at && exact is { Trouble: null }) exact.Take(c, at, pass); if (proof is not null) proof.Keep = exact is not { Trouble: null }; if (!sampled && proof is { Done: false } p) sampled = p.Sample(c, pass, choices); pass++;
    }
    Look ILooker.At(nint view)
    {
        if (looks.TryGetValue(view, out var l)) return l; ID3D11Resource* r = null; ((ID3D11View*)view)->GetResource(&r); if (r != null) { D3D11_RESOURCE_DIMENSION kind; r->GetType(&kind); if (kind == D3D11_RESOURCE_DIMENSION.D3D11_RESOURCE_DIMENSION_TEXTURE2D) { D3D11_TEXTURE2D_DESC d; ((ID3D11Texture2D*)r)->GetDesc(&d); l = new((nint)r, (int)d.Width, (int)d.Height); } r->Release(); } looks[view] = l; return l;
    }

    // --- Drawing. The lock is held in both ---
    /// <summary>c is the game's own context, and serves only to bind the game's picture again, so that whoever swaps it does so. All else goes through the real one.</summary>
    void DrawInFrame(ID3D11DeviceContext* c, long now)
    {
        if (watch.Picture == 0 || !haveCamera || drawnDepth != watch.SceneDepth /* made anew since the scene was drawn */) return; if (wantInside && EndInside(now)) return; /* before Take: each frame handed over may be taken only so often */ if (swap.Take(now) is not { } f) return; if (f.Empty && !MeadowPainter.Wanted) { Volatile.Write(ref drew, 1); return; } if (!Prepare(out var depth, out var cam)) return;
        ID3D11RenderTargetView* onto = null; bool moved = false, look = judged == 1 && arrival is not null && arrivalTrouble == ""; string? problem = null; drawingThread = Environment.CurrentManagedThreadId; if (judged == 1 && !look) measured = true; // Still counted, as a frame nobody can vouch for.
        try
        {
            if (watch.Bound) onto = ReallyBound(true);
            // Something else is bound by now. The game's coming call replaces what we bind here, but views of the picture that were dropped to bind it have to come back, so all is put aside and restored.
            if (onto == null && !watch.After && watch.View != 0) { aside!.Take(real); moved = true; var v = (ID3D11RenderTargetView*)watch.View; c->OMSetRenderTargets(1, &v, null); onto = ReallyBound(true); }
            reboundLast = moved; if (onto == null) problem = "the picture that is really bound isn't one to draw on (" + reallyText + ")";
            else
            {
                Describe(onto); if (look && !(Own && exact!.Drift > .01f) /* it looks where the processor puts kith, and in a quick turn they are drawn beside that: it would take them for missing and leave this way */) try { arrival!.Before(real, onto, f, cam.ViewProj, cam.Eye); } catch (Exception e) { Unmeasured(e); look = false; } long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); bool ok; card.Begin(real); try { Steer(cam); ok = renderer!.Draw(real, onto, depth, size, law.Reversed, cam.ViewProj, cam.Eye, f) && renderer.Problem is null; } finally { card.End(real); } drawTook += (System.Diagnostics.Stopwatch.GetElapsedTime(t0).TotalMilliseconds - drawTook) * .05;
                if (look) try { arrival!.After(real, onto); pending = true; } catch (Exception e) { Unmeasured(e); } if (ok) { inFrameFails = 0; diary.Drawn(); Volatile.Write(ref drew, 1); return; } problem = renderer.Problem;
            }
        }
        finally { if (onto != null) onto->Release(); if (moved) aside!.Restore(real); drawingThread = 0; }
        if (++inFrameFails >= Tries) MomentOff("Drawing in the game's frame kept failing: " + problem, null);
    }
    /// <summary>Ours is drawn with the picture's own camera.</summary>
    bool Own => exact is { Trouble: null } && proof is { Place: not null } p && p.Choice.Forced < 0;
    /// <summary>Gives the renderer the nudge, and the way to the picture's own camera, unless one was chosen by hand.</summary>
    void Steer(in SceneCamera cam) { renderer!.Nudge = cam.Jitter; bool own = Own; if (own) exact!.Knows(cameraRaw, cam, choices); renderer.Exact = own ? exact : null; }
    /// <summary>The first colour target the graphics card has now, with a reference that is the caller's to release. Null when there is none, or none that can be the game's whole picture.</summary>
    ID3D11RenderTargetView* ReallyBound(bool whole)
    {
        ID3D11RenderTargetView* v = null; real->OMGetRenderTargets(1, &v, null); if (v == null) { reallyText = "nothing"; return null; } if (!whole) return v;
        try { var (w, h, f, n) = Gpu.PictureOf(v); if (w == (uint)watch.ScreenW && h == (uint)watch.ScreenH && n == 1) return v; reallyText = $"{w}x{h} {Short(f)}, {n} samples"; } catch (Exception e) { reallyText = e.Message; } v->Release(); return null;
    }
    /// <summary>For the report: what the game thinks it draws on, and what it is.</summary>
    void Describe(ID3D11RenderTargetView* onto)
    {
        D3D11_TEXTURE2D_DESC d; ((ID3D11Texture2D*)watch.Picture)->GetDesc(&d); pictureText = Text(d); D3D11_RENDER_TARGET_VIEW_DESC v; onto->GetDesc(&v); ID3D11Resource* r = null; onto->GetResource(&r); if (r == null) { reallyText = "a view of nothing"; return; } sameTexture = (nint)r == watch.Picture; ((ID3D11Texture2D*)r)->GetDesc(&d); r->Release(); reallyText = Text(d) + (v.Format == d.Format ? "" : ", seen as " + Short(v.Format));
    }
    void DrawOnTop(long now)
    {
        lock (gate)
        {
            if (renderer is null || real == null || closing) return; var dev = Device.Instance(); if (dev == null || dev->D3D11DeviceContext == null || dev->Width == 0 || dev->Height == 0 || dev->RequestResolutionChange != 0 || swap.Take(now) is not { } f || f.Empty /* the meadow is never laid over the interface */) return;
            if (hook is null || momentOff || !haveCamera || now - lastSeen > Patience) { if (!ReadCamera(out var m) || !SceneCamera.From(m, out camera)) return; cameraRaw = m; haveCamera = true; } if (!Prepare(out var depth, out var cam)) { if (++noDepth > 300) GiveUp("FFXIV's depth can't be found", null); return; } noDepth = 0;
            ID3D11ShaderResourceView* view = null; Exception? error = null; drawingThread = Environment.CurrentManagedThreadId; renderer.Nudge = cam.Jitter; try { view = renderer.DrawApart(real, dev->Width, dev->Height, depth, size, law.Reversed, cam.ViewProj, cam.Eye, f); } catch (Exception e) { error = e; } finally { drawingThread = 0; }
            if (view == null || renderer.Problem is not null) { if (++onTopFails >= Tries) GiveUp("Drawing on top kept failing: " + renderer.Problem, error); return; } onTopFails = 0; steps.Drew(2, now); var vp = ImGui.GetMainViewport(); var list = ImGui.GetBackgroundDrawList(); bool look = judged == 2 && arrival is not null && arrivalTrouble == ""; if (judged == 2 && !look) measured = true; topFrame = look ? f : null; topCamera = cam; topBegun = false;
            if (look) list.AddCallback(AsTopBegins, null); list.AddImage(new ImTextureID((nint)view), vp.Pos, vp.Pos + vp.Size); if (look) list.AddCallback(AsTopEnds, null);
        }
    }
    // Dalamud calls these while it draws the interface, on either side of our picture. Kept for good, because native code holds their addresses.
    static WorldLayer? showing; static readonly ImDrawCallback AsTopBegins = Begins, AsTopEnds = Ends;
    static void Begins(ImDrawList* l, ImDrawCmd* c) => showing?.LookOnTop(false); static void Ends(ImDrawList* l, ImDrawCmd* c) => showing?.LookOnTop(true);
    /// <summary>Did our picture land where all of Dalamud's interface goes? That is all there is to ask: the simple way goes there too, so if that place isn't shown, a step down wouldn't help.</summary>
    void LookOnTop(bool after)
    {
        bool held = false;
        try
        {
            if (closing || !(held = Monitor.TryEnter(gate)) || arrival is null || real == null || topFrame is not { } f || after && !topBegun) return; var v = ReallyBound(false); if (v == null) return; drawingThread = Environment.CurrentManagedThreadId;
            try
            {
                if (!after) { arrival.Before(real, v, f, topCamera.ViewProj, topCamera.Eye); topBegun = true; return; }
                arrival.After(real, v); topFrame = null; ID3D11Resource* r = null; v->GetResource(&r); if (r == null) return; try { arrival.Final(real, (ID3D11Texture2D*)r); measured = true; } finally { r->Release(); }
            }
            finally { drawingThread = 0; v->Release(); }
        }
        catch (Exception e) { topFrame = null; Unmeasured(e); } finally { if (held) Monitor.Exit(gate); }
    }

    /// <summary>The scene's depth as it stands: the texture, the part in use, and how distance is stored in it. False without one, and then nothing may be drawn, because nothing would hide kith.</summary>
    bool Prepare(out ID3D11Texture2D* depth, out SceneCamera cam)
    {
        depth = null; cam = camera; var rt = RenderTargetManager.Instance(); var dev = Device.Instance(); if (rt == null || dev == null || rt->DepthStencil == null || rt->DepthStencil->D3D11Texture2D == null) return false; var t = rt->DepthStencil; depth = (ID3D11Texture2D*)t->D3D11Texture2D; D3D11_TEXTURE2D_DESC d; depth->GetDesc(&d); depthText = Text(d); if (d.SampleDesc.Count != 1) return false;
        (size, sizeFrom) = SceneSize.Pick((int)d.Width, (int)d.Height, new(t->ActualWidth, t->ActualHeight), new(rt->Resolution_Width, rt->Resolution_Height), rt->RenderHeight, (int)dev->Width, (int)dev->Height);
        var r = MainCamera(); bool standard = r != null && r->StandardZ; bool Agrees(DepthLaw l) => l.Sane && l.Reversed != standard;
        // The measured one first, then the matrix's own, then what the camera says about itself.
        if (proof?.Law is { } real) { law = real; lawFrom = "measured"; } else if (DepthLaw.Of(cam.ViewProj) is var own && Agrees(own)) { law = own; lawFrom = "the camera matrix"; } else if (r != null && r->ProjectionMatrix.M34 != 0 && DepthLaw.OfProjection(r->ProjectionMatrix) is var lens && Agrees(lens)) { law = lens; lawFrom = "the projection"; } else if (r != null && DepthLaw.OfPlanes(r->NearPlane, r->FarPlane, standard, r->FiniteFarPlane) is var planes && planes.Sane) { law = planes; lawFrom = "the camera's planes"; } else { law = DepthLaw.OfPlanes(.1f, 0, standard, false); lawFrom = "a guess"; }
        cam = cam with { ViewProj = law.PutInto(cam.ViewProj) }; return true;
    }
    static Camera* MainCamera()
    {
        var m = SceneCameras.Instance(); if (m == null) return null; var all = m->Cameras; int i = m->CameraIndex; if (i < 0 || i >= all.Length || all[i].Value == null) return null; return all[i].Value->RenderCamera;
    }
    /// <summary>Another thread may be writing it. Two equal readings mean it is whole.</summary>
    static bool ReadCamera(out Matrix4x4 m) { m = default; var c = Control.Instance(); if (c == null) return false; for (int i = 0; i < 4; i++) { m = c->ViewProjectionMatrix; Thread.MemoryBarrier(); Matrix4x4 again = c->ViewProjectionMatrix; if (m == again) return true; } return false; }

    // --- When things change or go wrong ---
    /// <summary>Dalamud calls this before the real ResizeBuffers, which fails if anybody still holds the backbuffer.</summary>
    void OnResize() { try { Forget(); } catch (Exception e) { GiveUp("Letting go before a resize failed", e); } }
    void Forget() { lock (gate) { renderer?.ReleaseTargets(); arrival?.Reset(); pending = measured = topBegun = false; topFrame = null; looks.Clear(); watch.Forget(); scenes.Forget(); sceneProof?.Forget(); insideDone = false; insideNumber = -2; lookNumber = -1; haveCamera = haveLast = haveBefore = false; depthNow = drawnDepth = 0; } }
    void MomentOff(string why, Exception? e) { if (momentOff) return; momentOff = true; trouble = why; Svc.Log.Warning(e, "Kith can't be drawn inside FFXIV's frame: " + why); }
    void GiveUp(string why, Exception? e) { if (gaveUp) return; gaveUp = true; trouble = why; Svc.Log.Warning(e, "Kith are painted the simple way: " + why); }

    /// <summary>Hook off and empty, then what they used. Nobody waits for the worker, who may be building shaders for seconds: it sees that we are closing and lets go of its own. Should it hold the lock, somebody else waits for that.</summary>
    public void Dispose()
    {
        closing = true; if (showing == this) showing = null; Svc.Pi.UiBuilder.Draw -= OnUiDraw; Svc.Pi.UiBuilder.ResizeBuffers -= OnResize; bool clear = false; try { clear = Unhook(); } catch (Exception e) { Svc.Log.Warning(e, "The hook couldn't be taken off"); }
        if (!clear) Svc.Log.Warning("A drawing call never came back, so the renderer is left in memory.");
        else if (insideMaking is { IsCompleted: false } busy) Task.Run(() => { try { busy.Wait(); } catch { } try { lock (gate) LetGo(); } catch { } }); else if (Monitor.TryEnter(gate, 20)) try { LetGo(); } finally { Monitor.Exit(gate); } else Task.Run(() => { try { lock (gate) LetGo(); } catch { } }); steps.Rest();
        void LetGo() { ready = false; card.Dispose(); try { arrival?.Dispose(); } catch (Exception e) { Svc.Log.Warning(e, "The looks didn't close cleanly"); } arrival = null; topFrame = null; proof?.Dispose(); proof = null; exact?.Dispose(); exact = null; tape?.Dispose(); played?.Dispose(); tape = played = null; insideReady = false; sceneProof?.Dispose(); sceneProof = null; aside?.Dispose(); aside = null; try { renderer?.Dispose(); } catch (Exception e) { Svc.Log.Warning(e, "The renderer didn't close cleanly"); } renderer = null; Gpu.Free(ref real); }
    }

    // --- For bug reports ---
    static string Short(DXGI_FORMAT f) => f.ToString().Replace("DXGI_FORMAT_", ""); static string Text(in D3D11_TEXTURE2D_DESC d) => $"{d.Width}x{d.Height} {Short(d.Format)}"; static string Ask(bool b) => b ? "yes" : "no";
    string Facts() => $"[picture {pictureText}, really {reallyText}; depth {depthText}, using {size.X:0}x{size.Y:0} from {sizeFrom}]";
    /// <summary>Everything worth knowing, for /kith render.</summary>
    public IReadOnlyList<string> Report()
    {
        lock (gate)
        {
            var o = new List<string> { Status + (trouble == "" ? "" : ". " + trouble) }; var dev = Device.Instance(); var rt = RenderTargetManager.Instance(); if (dev == null || rt == null) return o;
            o.Add($"Screen {dev->Width}x{dev->Height}. Picture {pictureText}, really {reallyText} ({(sameTexture ? "the same texture" : "another texture")}{(reboundLast ? ", bound again for us" : "")}). Depth {depthText}, {size.X:0}x{size.Y:0} in use (from {sizeFrom})."); if (rt->DepthStencil != null) o.Add($"Game says: used {rt->DepthStencil->ActualWidth}x{rt->DepthStencil->ActualHeight}, made {rt->DepthStencil->AllocatedWidth}x{rt->DepthStencil->AllocatedHeight}, resolution {rt->Resolution_Width}x{rt->Resolution_Height}, height {rt->RenderHeight} of {rt->MaxRenderHeight}, scale {rt->GraphicsRezoScale:0.###}, upscaler {rt->UpscalerRenderScale:0.###}.");
            o.Add($"Moment: known {Ask(watch.Certain)}, {watch.Where.Kind switch { FrameWatch.Kind.Follow => "interface start with the copied depth,", FrameWatch.Kind.Begin => "interface start on its own depth,", _ => "depth copy" }} {watch.Where.Order + 1}, {watch.Frames} frames watched, {watch.Unknown} without one, {watch.Odd} odd ones it was kept through. Hook on: {Ask(hook is { IsEnabled: true })}. Same thread: {Ask(hookThread == uiThread)}.");
            o.Add($"Seen {(judged == 1 ? "inside" : "on top")}: {Found() switch { Seen.Arrives => "kith arrive on screen", Seen.Nothing => "nothing appears", Seen.Lost => "kith are drawn, but don't reach the screen", Seen.Blind => "can't be checked", _ => "not sure yet" }}{(down.Proven ? ", and did before" : "")}. {down.Looks} looks. {arrival?.Tell()} {arrivalTrouble}".TrimEnd()); o.Add($"Another tool in front of Direct3D: {Ask(real != null && (nint)real != context)}. Way set by hand: {forced switch { 1 => "inside", 2 => "on top", 3 => "simple", _ => "no" }}. Given up before: {(steps.Banned == 0 ? "nothing" : (steps.Banned == 1 ? "inside" : "inside and on top") + ", because " + StepDown.Reason(steps.Banned, steps.Why))}.");
            if (proof is not null) o.Add(CameraNote(false)); o.Add(InsideNote());
            o.Add($"Depth: near {law.Near:0.###}, far {(law.Far <= 0 || !float.IsFinite(law.Far) ? "endless" : law.Far.ToString("0"))}, reversed {Ask(law.Reversed)} (from {lawFrom}). Failures: {inFrameFails} inside, {onTopFails} on top. {renderer?.Problem}"); return o;
        }
    }
    /// <summary>Use one of the cameras the processor knows, whatever was measured, and not the picture's own. -1 leaves it to us.</summary>
    public void ForceCamera(int which) { lock (gate) if (proof is not null) proof.Choice.Forced = Math.Clamp(which, -1, CameraChoice.Choices - 1); }
    /// <summary>For this session, only for finding out: 1 inside the frame, 2 on top, 3 simple, whatever was seen or given up. 0 leaves it to us.</summary>
    public void Force(int way) { forced = Math.Clamp(way, 0, 3); again = true; }
    /// <summary>Writes one whole frame of target changes to the log.</summary>
    public void TapeFrame() { tapeAsked = Environment.TickCount64; wantTape = true; }
    /// <summary>Nothing that goes wrong with the tape may touch the drawing.</summary>
    void Taping(Action what) { try { what(); } catch (Exception e) { taped = "The tape broke: " + e.Message; tape?.Dispose(); played?.Dispose(); tape = played = null; wantTape = false; } }
    /// <summary>The game's own names for its pictures. Where they stand is asked of FFXIVClientStructs as it is installed, never written down here: after a patch a wrong place would be a crash.</summary>
    static Dictionary<nint, string> Names(RenderTargetManager* rt)
    {
        var o = new Dictionary<nint, string>(); void Put(int at, string name) { var t = *(Texture**)((byte*)rt + at); if (t != null && t->D3D11Texture2D != null) { nint k = (nint)t->D3D11Texture2D; o[k] = o.TryGetValue(k, out var had) ? had + "=" + name : name; } }
        foreach (var f in typeof(RenderTargetManager).GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
        {
            if (System.Reflection.CustomAttributeExtensions.GetCustomAttribute<System.Runtime.InteropServices.FieldOffsetAttribute>(f) is not { } at || at.Value <= 0) continue; var type = f.FieldType; string name = f.Name.TrimStart('_'); if (type.IsPointer && type.GetElementType() == typeof(Texture)) { Put(at.Value, name); continue; }
            if (type is { IsGenericType: true, IsValueType: true } && type.Name.StartsWith("FixedSizeArray") && type.GetGenericArguments() is [var one] && one == typeof(FFXIVClientStructs.Interop.Pointer<Texture>) && int.TryParse(type.Name.AsSpan(14, type.Name.IndexOf('`') - 14), out int n) && n is > 0 and <= 32) for (int i = 0; i < n; i++) Put(at.Value + i * sizeof(nint), $"{name}[{i}]");
        }
        return o;
    }
    /// <summary>Starts the tape when it was asked for and the camera turns, so that there is motion to learn from, or after ten seconds anyway.</summary>
    void TapeBegins(ID3D11DeviceContext* c)
    {
        if (tape is not null) { tape.Close(); played = tape; tape = null; } if (played is not null) { try { if (played.Read(c) is { } text) { taped = text; played.Dispose(); played = null; } } catch (Exception e) { taped = "The tape broke: " + e.Message; played?.Dispose(); played = null; } }
        long now = Environment.TickCount64; if (!wantTape || played is not null || now - tapeAsked < 10000 && turning * screenW / 2 < 6) return; wantTape = false; var rt = RenderTargetManager.Instance(); if (rt == null) return; tape = new(Names(rt), new(rt->DepthStencil->ActualWidth, rt->DepthStencil->ActualHeight), new(screenW, screenH)); tapeN = 0; tapedG = false; tapedLit.Clear();
        tape.Say($"Used {rt->DepthStencil->ActualWidth}x{rt->DepthStencil->ActualHeight} of {rt->DepthStencil->AllocatedWidth}x{rt->DepthStencil->AllocatedHeight}, scale {rt->GraphicsRezoScale:0.###}, upscaler {rt->UpscalerRenderScale:0.###}, turning {turning * screenW / 2:0.0} pixels a picture. {CameraNote(false)}");
    }
    /// <summary>A pass of the frame being taped is over: how it drew, and what stands in the scene's pictures now.</summary>
    void TapeLeave(ID3D11DeviceContext* c)
    {
        if (tape is not { } t) return; t.Leave(c); ID3D11Device* dev = null; if (!watch.OnScene) return; c->GetDevice(&dev); if (dev == null) return; try
        {
            if (pass == 1) { t.Say("Camera now", raws[0]); t.Say("last", raws[1]); t.Say("before", raws[2]); t.Say("render camera", raws[3]); } if (proof?.Place is { } at && pass - 1 == at.Pass) t.AskConstants(c, dev, at);
            var v = stackalloc ID3D11RenderTargetView*[8]; for (int i = 0; i < 8; i++) v[i] = null; c->OMGetRenderTargets(8, v, null); bool g = tapeN >= 4 && !tapedG; if (g) tapedG = true; for (int i = 0; i < 8; i++) if (v[i] != null) { ID3D11Resource* r = null; v[i]->GetResource(&r); v[i]->Release(); if (r == null) continue; int had = tapedLit.GetValueOrDefault((nint)r); if (g || tapeN <= 2 && had < 5) { if (!g) tapedLit[(nint)r] = had + 1; D3D11_RESOURCE_DIMENSION kind; r->GetType(&kind); if (kind == D3D11_RESOURCE_DIMENSION.D3D11_RESOURCE_DIMENSION_TEXTURE2D) t.Ask(c, dev, (ID3D11Texture2D*)r, $"after {t.Passes}, target {i}"); } r->Release(); }
        }
        finally { dev->Release(); }
    }
    /// <summary>At our moment: motion, depth and the finished picture.</summary>
    void TapeMoment(ID3D11DeviceContext* c)
    {
        if (tape is not { } t) return; var rt = RenderTargetManager.Instance(); if (rt == null) return; ID3D11Device* given = null; c->GetDevice(&given); if (given == null) return; var dev = given; try { void Put(Texture* x, string name) { if (x != null && x->D3D11Texture2D != null) t.Ask(c, dev, (ID3D11Texture2D*)x->D3D11Texture2D, name); } Put(rt->Velocity, "at the end, motion"); Put(rt->DepthStencil, "at the end, depth"); if (watch.Picture != 0) t.Ask(c, dev, (ID3D11Texture2D*)watch.Picture, "at the end, picture"); } finally { dev->Release(); }
    }
}
