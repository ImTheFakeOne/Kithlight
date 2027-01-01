namespace Kithlight.Render;

/// <summary>What a render target view looks at: which texture, and how large.</summary>
public readonly record struct Look(nint Texture, int W, int H);
public interface ILooker { Look At(nint view); }

/// <summary>
/// Follows the render targets FFXIV sets and says when its scene is finished and its interface not yet begun.
///
/// It knows no game types, only numbers, so tests can play any frame to it, also ones recorded in the real game. The order it looks for (docs/RENDERING.md):
/// the scene on its own depth, effects onto a picture as large as the screen, then a pass with a screen-sized depth and
/// no colour (the "copy", so name plates can hide behind walls), then the interface on that same picture, with that depth.
///
/// FFXIV has a second screen-sized depth in the middle of its scene, which it also sets alone. So a depth-only pass is only a copy when the one thing
/// bound just before it was a single screen-sized picture without any depth. And as soon as the scene is drawn on again, everything found so far was
/// too early and is thrown away. Of what is left at the end of the frame the last counts.
///
/// The best moment is the call that begins the interface: the first one after the copy that binds a picture with the copied depth. Others may still paint the
/// whole picture anew before it. We draw right after that call, on what it bound. If it binds a picture nobody drew on yet, the interface has a
/// layer of its own, and we draw just before, on the finished picture. The copy itself is the moment when nothing follows it with its depth, or when AtCopy says so.
///
/// A frame can only be judged once it is over, and the number of passes changes with weather and menus. So it watches first. Only when two frames in a row
/// had the same moment does it say "now" in the next. A moment is told by which depth was copied to, and how often before in that frame: that stays the
/// same whatever comes and goes elsewhere. The picture has to be one of the last four it went onto, too.
///
/// A moment that has held for a while isn't dropped for one odd frame: another has to come twice in a row before it is believed. And in a frame with a copy more or a copy less the
/// interface still begins where its known picture is bound with its known depth, so that frame is drawn on as well. Without that, one odd frame took the whole meadow away for three.
/// </summary>
public sealed class FrameWatch(ILooker looker)
{
    /// <summary>Copy: at the depth-only pass. Follow: at the first picture bound with the copied depth. Begin: there was no copy, and the picture drawn last is bound with a depth nobody used since the scene.</summary>
    public enum Kind { Copy, Begin, Follow }
    /// <summary>A moment: which depth, how many passes like this there were on it before, and what we wait for.</summary>
    public readonly record struct Place(nint Depth, int Order, Kind Kind);
    struct Candidate { public nint Picture, View, Depth, Shown; public int Order; public bool Copy, Followed; }

    const int Sure = 2, Behind = 3, Held = 10; /* Frames after which a moment outlives odd ones. */ Place other; int otherSeen, blank; bool guessed, hasty; /* Drawn in this frame where the interface usually begins, without waiting for the moment. And: the moment still came after that, so never again while it stays. */
    readonly Candidate[] found = new Candidate[32]; readonly nint[] used = new nint[32]; /* Pictures drawn on since the scene. */ int count, from, uses, due = -1, lastN = -1, trust; nint lastColour, lastDepth, latest, learnedView; readonly nint[] pictures = new nint[4]; int turnOf; /* The last four pictures the interface went onto: some effects take them in turn. */ /* When the interface goes onto another picture than the copy came after, this is that one. */ nint learned; bool scene, over, drawn; Place want; int shown, shownBefore;

    // Told by the owner before each call: the game's scene depth, its backbuffer and the size of the screen.
    public nint SceneDepth, BackBuffer; public int ScreenW, ScreenH;
    /// <summary>The second choice: draw at the copy, not when the interface begins.</summary>
    public bool AtCopy;
    /// <summary>Colour and the scene's depth are bound together right now, so the scene is being drawn.</summary>
    public bool OnScene { get; private set; }
    /// <summary>The scene has been drawn in the frame being watched.</summary>
    public bool SceneSeen => scene;
    /// <summary>The texture to draw on when Bind says true.</summary>
    public nint Picture { get; private set; }
    /// <summary>The game's own view of that picture, as it was bound in this frame. Good only until the frame ends.</summary>
    public nint View { get; private set; }
    /// <summary>At that moment the picture is the first colour target. When false, something else has been bound since, and whoever wants to draw has to bind View again.</summary>
    public bool Bound { get; private set; }
    /// <summary>Draw after the call that Bind was told of, not before it: that call binds the picture.</summary>
    public bool After { get; private set; }
    /// <summary>The backbuffer has been drawn on since the scene, so the picture is on its way to the screen.</summary>
    public bool Finished => over; /// <summary>The backbuffer has been seen at all. Some tools put another in its place.</summary>
    public bool SeesScreen { get; private set; }
    public bool Certain => trust >= Sure; public Place Where => want; public long Frames { get; private set; } public long Unknown { get; private set; } /// <summary>Frames unlike the others, through which the known moment was kept.</summary>
    public long Odd { get; private set; }
    /// <summary>Goes up when a new frame begins, so what was learned about views in the last one can be thrown away.</summary>
    public long Number { get; private set; }

    /// <summary>Call from any thread when a picture has been shown. It is only believed at the next scene, on the thread that draws.</summary>
    public void Presented() => Interlocked.Increment(ref shown);
    /// <summary>How many pictures have been shown.</summary>
    public int Shown => Volatile.Read(ref shown);

    /// <summary>The game is about to set these targets. True: this is the moment to draw on Picture, before the call goes through or, if After says so, right after.</summary>
    public bool Bind(int colours, nint colour, nint depth)
    {
        // The world has stopped being drawn (a loading screen, a menu), and what comes now is no part of its last frame: that one has gone to the screen, or so many have been shown since that no drawing thread is this far behind.
        if (scene && (Shown - shownBefore is var since && since >= Behind || over && since > 0)) End();
        if (colours == lastN && colour == lastColour && depth == lastDepth) return false; int n = lastN; nint c0 = lastN > 0 ? lastColour : 0, d0 = lastDepth; Remember(colours, colour, depth);
        if (SceneDepth == 0 || ScreenW <= 0 || ScreenH <= 0) { OnScene = false; return false; }
        var d = depth == 0 ? default : looker.At(depth); bool any = colours > 0 && colour != 0; bool onScene = d.Texture != 0 && d.Texture == SceneDepth; OnScene = onScene && colours > 0;
        if (onScene)
        {
            // Drawing may run behind on another thread, so a picture shown says nothing as long as the backbuffer tells us where frames end.
            if (scene && (over || !SeesScreen && count > from && Shown != shownBefore)) { End(); Remember(colours, colour, depth); OnScene = colours > 0; }
            if (!scene) { scene = true; shownBefore = Shown; } if (any) TooEarly(); return false;
        }
        if (!scene) return false; bool deep = d.Texture != 0 && d.W == ScreenW && d.H == ScreenH;
        if (!any)
        {
            if (!deep || colours != 0 || over || n != 1 || c0 == 0 || d0 != 0) return false; var p = looker.At(c0); if (p.Texture == 0 || p.W != ScreenW || p.H != ScreenH) return false; int here = Add(true, p.Texture, c0, d.Texture); if (here < 0) return false;
            if (Is(here, Kind.Follow)) due = here; if (!Is(here, Kind.Copy)) return false; bool other = learned != 0 && learnedView != 0; return Draw(other ? learned : p.Texture, other ? learnedView : c0, !other, false);
        }
        var c = looker.At(colour); if (c.Texture == 0) return false; if (c.Texture == BackBuffer) over = SeesScreen = true; if (c.W != ScreenW || c.H != ScreenH) return false; bool now = false, known = used.AsSpan(0, uses).Contains(c.Texture);
        if (deep && !over)
        {
            int at = Newest(d.Texture); if (at < 0) { if (colours == 1 && c.Texture == latest && Add(false, c.Texture, colour, d.Texture) is >= 0 and var begin && Is(begin, Kind.Begin)) now = Draw(c.Texture, colour, true, true); }
            else if (found[at] is { Copy: true, Followed: false }) { ref var f = ref found[at]; f.Followed = true; f.Shown = c.Texture; if (due == at) now = known ? Draw(c.Texture, colour, true, true) : Draw(f.Picture, f.View, c0 != 0 && looker.At(c0).Texture == f.Picture, false); }
        }
        if (!now && !drawn && !over && deep && colours == 1 && known && trust >= Held && !hasty && want.Kind != Kind.Copy && d.Texture == want.Depth && Array.IndexOf(pictures, c.Texture) >= 0) now = guessed = Draw(c.Texture, colour, true, true); // An odd frame, but this is how the interface begins.
        latest = c.Texture; if (!known && uses < used.Length) used[uses++] = latest; if (latest == learned) learnedView = colour; return now;
    }
    void Remember(int colours, nint colour, nint depth) { lastN = colours; lastColour = colour; lastDepth = depth; }
    /// <summary>The scene goes on, so nothing found until now was its end.</summary>
    void TooEarly() { from = count; latest = learnedView = 0; uses = 0; due = -1; }
    int Newest(nint depth) { for (int i = count - 1; i >= from; i--) if (found[i].Depth == depth) return i; return -1; }
    int Add(bool copy, nint onto, nint view, nint depth)
    {
        if (count == found.Length) return -1; int order = 0; for (int i = 0; i < count; i++) if (found[i].Depth == depth && found[i].Copy == copy) order++; found[count] = new() { Picture = onto, View = view, Depth = depth, Order = order, Copy = copy }; return count++;
    }
    /// <summary>Is this the moment we wait for, and are we sure enough of it?</summary>
    bool Is(int i, Kind kind) => !drawn && trust >= Sure && want.Kind == kind && Expected(i);
    bool Expected(int i) { ref var f = ref found[i]; return f.Depth == want.Depth && f.Order == want.Order && f.Copy == want.Kind is not Kind.Begin && Array.IndexOf(pictures, f.Picture) >= 0; }
    bool Draw(nint on, nint view, bool bound, bool after) { drawn = true; due = -1; Picture = on; View = view; Bound = bound; After = after; return true; }

    /// <summary>The last copy, or without one the last beginning.</summary>
    int Pick() { for (int i = count - 1; i >= from; i--) if (found[i].Copy) return i; return count > from ? count - 1 : -1; }
    /// <summary>The frame is over: judge it and start afresh.</summary>
    public void End()
    {
        if (scene)
        {
            Frames++; int p = Pick(); if (p >= 0)
            {
                ref var f = ref found[p]; var here = new Place(f.Depth, f.Order, !f.Copy ? Kind.Begin : f.Followed && !AtCopy ? Kind.Follow : Kind.Copy); if (here == want && trust > 0) { trust = Math.Min(trust + 1, 1000); otherSeen = 0; hasty |= guessed; } else if (trust < Held) { want = here; trust = 1; otherSeen = 0; hasty = false; } else if (otherSeen > 0 && here == other) { want = here; trust = Sure; otherSeen = 0; hasty = false; } else { other = here; otherSeen = 1; Odd++; Clear(); return; }
                blank = 0; learned = f.Followed && f.Shown != f.Picture ? f.Shown : 0; if (Array.IndexOf(pictures, f.Picture) < 0) { pictures[turnOf] = f.Picture; turnOf = (turnOf + 1) % pictures.Length; }
            }
            else
            {
                // The moment came as expected, and after it a scene again, as for a portrait. That is no reason to forget it.
                bool came = false; if (trust >= Sure) for (int i = 0; i < count && !came; i++) came = Expected(i); if (came) blank = 0; else { Unknown++; if (trust < Held || ++blank > 2) { trust = blank = otherSeen = 0; } else Odd++; }
            }
        }
        Clear();
    }
    void Clear() { Array.Clear(found, 0, count); count = 0; TooEarly(); lastN = -1; scene = over = drawn = guessed = OnScene = false; shownBefore = Shown; Number++; }
    /// <summary>The game is remaking its textures: nothing known so far holds.</summary>
    public void Forget() { Clear(); trust = otherSeen = blank = 0; Array.Clear(pictures); learned = Picture = View = SceneDepth = BackBuffer = 0; Bound = After = SeesScreen = hasty = false; want = default; }
}
