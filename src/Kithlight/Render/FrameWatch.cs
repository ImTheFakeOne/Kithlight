namespace Kithlight.Render;

/// <summary>What a render target view looks at: which texture, and how large.</summary>
public readonly record struct Look(nint Texture, int W, int H);
public interface ILooker { Look At(nint view); }

/// <summary>
/// Follows the render targets FFXIV sets and says when its scene is finished and its interface not yet begun.
///
/// It knows no game types, only numbers, so tests can play any frame to it. The order it looks for (docs/RENDERING.md):
/// the scene on its own depth, effects onto a picture as large as the screen, then a pass with a screen-sized depth and
/// no colour (the "copy", so name plates can hide behind walls), then the interface on that same picture.
///
/// A frame can only be judged once it is over, and other tools add passes of their own. So it watches first: every pass
/// that could be the moment is a candidate, and at the end of the frame the one the interface really followed is picked.
/// Only when two frames in a row pick the same one does it say "now" at that place in the next. If a frame then turns out
/// differently, it goes back to watching.
/// </summary>
public sealed class FrameWatch(ILooker looker)
{
    /// <summary>Where in a frame a candidate stood. Copy: a depth-only pass. Otherwise the interface simply began on a depth of its own.</summary>
    public readonly record struct Place(int Round, int Order, bool Copy);
    struct Candidate { public Place Where; public nint Picture, Depth, Shown; public bool Followed, Reused; }

    const int Sure = 2, Behind = 3;
    readonly Candidate[] found = new Candidate[16]; int count, roundStart, round, copies, starts, lastN = -1, trust; nint lastColour, lastDepth, latest, latestView, learnedView; /* Usually the interface goes onto the picture drawn last. When it went onto another, this is that one. */ nint learned; bool scene, over, learnedSeen, drawn; Place want; int shown, shownBefore;

    // Told by the owner before each call: the game's scene depth, its backbuffer and the size of the screen.
    public nint SceneDepth, BackBuffer; public int ScreenW, ScreenH;
    /// <summary>Colour and the scene's depth are bound together right now, so the scene is being drawn.</summary>
    public bool OnScene { get; private set; }
    /// <summary>The scene has been drawn in the frame being watched.</summary>
    public bool SceneSeen => scene;
    /// <summary>The texture to draw on when Bind says true.</summary>
    public nint Picture { get; private set; }
    /// <summary>The game's own view of that picture, as it was bound in this frame. Good only until the frame ends.</summary>
    public nint View { get; private set; }
    /// <summary>At that moment the picture was still the first colour target. When false, something else has been bound since, and whoever wants to draw has to bind View again.</summary>
    public bool Bound { get; private set; }
    /// <summary>The backbuffer has been drawn on since the scene, so the picture is on its way to the screen.</summary>
    public bool Finished => over; /// <summary>The backbuffer has been seen at all. Some tools put another in its place.</summary>
    public bool SeesScreen { get; private set; }
    public bool Certain => trust >= Sure; public Place Where => want; public long Frames { get; private set; } public long Unknown { get; private set; }
    /// <summary>Goes up when a new frame begins, so what was learned about views in the last one can be thrown away.</summary>
    public long Number { get; private set; }

    /// <summary>Call from any thread when a picture has been shown. It is only believed at the next scene, on the thread that draws.</summary>
    public void Presented() => Interlocked.Increment(ref shown);
    /// <summary>How many pictures have been shown.</summary>
    public int Shown => Volatile.Read(ref shown);

    /// <summary>The game is about to set these targets. True: draw on Picture first.</summary>
    public bool Bind(int colours, nint colour, nint depth)
    {
        // The world has stopped being drawn (a loading screen, a menu), and what comes now is no part of its last frame: that one has gone to the screen, or so many have been shown since that no drawing thread is this far behind.
        if (scene && (Shown - shownBefore is var since && since >= Behind || over && since > 0)) End();
        if (colours == lastN && colour == lastColour && depth == lastDepth) return false; nint before = lastN > 0 ? lastColour : 0; lastN = colours; lastColour = colour; lastDepth = depth;
        if (SceneDepth == 0 || ScreenW <= 0 || ScreenH <= 0) { OnScene = false; return false; }
        var d = depth == 0 ? default : looker.At(depth); bool any = colours > 0 && colour != 0; bool onScene = d.Texture != 0 && d.Texture == SceneDepth; OnScene = onScene && colours > 0;
        if (onScene)
        {
            if (scene && (over || Shown != shownBefore && latest != 0)) { End(); lastN = colours; lastColour = colour; lastDepth = depth; OnScene = colours > 0; } if (!scene) { scene = true; shownBefore = Shown; }
            if (colours >= 2 && count > roundStart) { round++; roundStart = count; copies = starts = 0; latest = 0; learnedSeen = false; } return false;
        }
        if (!scene) return false; bool deep = d.Texture != 0 && d.W == ScreenW && d.H == ScreenH;
        if (!any) return deep && colours == 0 && latest != 0 && Add(true, latest, d.Texture, before);
        var c = looker.At(colour); if (c.Texture == 0) return false; if (c.Texture == BackBuffer) over = SeesScreen = true; if (c.W != ScreenW || c.H != ScreenH) return false;
        bool now = deep && c.Texture == latest && Newest(d.Texture) < 0 && Add(false, c.Texture, d.Texture, before);
        if (deep && Newest(d.Texture) is >= 0 and var at) { ref var f = ref found[at]; if (!f.Followed) { f.Followed = true; f.Shown = c.Texture; } }
        for (int i = roundStart; i < count; i++) if (found[i].Picture == c.Texture) found[i].Reused = true;
        latest = c.Texture; latestView = colour; if (c.Texture == learned) { learnedSeen = true; learnedView = colour; } return now;
    }
    int Newest(nint depth) { for (int i = count - 1; i >= roundStart; i--) if (found[i].Depth == depth) return i; return -1; }
    bool Add(bool copy, nint picture, nint depth, nint before)
    {
        var here = new Place(round, copy ? copies++ : starts++, copy); if (count < found.Length) found[count++] = new() { Where = here, Picture = picture, Depth = depth };
        if (drawn || trust < Sure || here != want) return false; drawn = true; Picture = learnedSeen ? learned : picture; View = learnedSeen ? learnedView : latestView; Bound = before != 0 && looker.At(before).Texture == Picture; return true;
    }

    /// <summary>Best first: a copy whose depth the interface then used; the interface beginning on a depth of its own; the last copy after which the picture was drawn on again.</summary>
    int Pick()
    {
        for (int i = roundStart; i < count; i++) if (found[i].Where.Copy && found[i].Followed) return i; for (int i = count - 1; i >= roundStart; i--) if (!found[i].Where.Copy) return i;
        for (int i = count - 1; i >= roundStart; i--) if (found[i].Reused) return i; return -1;
    }
    /// <summary>The frame is over: judge it and start afresh.</summary>
    public void End()
    {
        if (scene) { Frames++; if (Pick() is >= 0 and var p) { ref var f = ref found[p]; if (f.Where == want && trust > 0) trust = Math.Min(trust + 1, 1000); else { want = f.Where; trust = 1; } learned = f.Followed && f.Shown != f.Picture ? f.Shown : 0; } else { trust = 0; Unknown++; } }
        Clear();
    }
    void Clear() { Array.Clear(found, 0, count); count = roundStart = round = copies = starts = 0; latest = latestView = learnedView = 0; lastN = -1; scene = over = learnedSeen = drawn = OnScene = false; shownBefore = Shown; Number++; }
    /// <summary>The game is remaking its textures: nothing known so far holds.</summary>
    public void Forget() { Clear(); trust = 0; learned = Picture = View = SceneDepth = BackBuffer = 0; Bound = SeesScreen = false; want = default; }
}
