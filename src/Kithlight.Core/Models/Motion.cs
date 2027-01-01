using System.Numerics; using System.Runtime.CompilerServices;
namespace Kithlight.Core.Models;

/// <summary>What Stage tells a body each frame: where it stands and what it is about. Everything else it works out for itself.</summary>
public struct Doings
{
    /// <summary>Where its feet belong, with every rush and hop in it, and which way it faces.</summary>
    public Vector3 At; public float Yaw, Scale; /// <summary>The ground below, and its rise for each yalm along x and z.</summary>
    public float Ground; public Vector2 Slope; /// <summary>How far it still wants to turn, in radians: the head goes first.</summary>
    public float Want; /// <summary>Off the ground for a while: wings out, feet tucked up.</summary>
    public bool Flying, Asleep, Grazing; /// <summary>As in KithPose, all from 0 to 1.</summary>
    public float Attack, Hurt, Faint;
}

/// <summary>What there is to know about a model's joints, worked out once from its parts and its rest pose: which legs it has, in what order, how long, and how every chain hangs together.</summary>
public sealed class Rig
{
    public struct Leg { public int Hip, Knee, Foot, Side, Rank; public Vector3 H, K, A, /* where it touches the ground, and the axis the knee folds about */ Sole, Axis; public float La, Lb, Alpha, Bend, Amp, Phase, /* how much of its full length it uses at rest, and ankle to toes */ Full, Long, /* lying down: how far the foot tips over its toes, and where they are then */ Lay; public Vector3 Bed; }
    /// <summary>Whether it is made of the new joints. Older models have parts that swing, and keep their own way of moving.</summary>
    public readonly bool Jointed, Hops, Snake; public readonly Leg[] Legs; /* for each part: its place in its chain, how long that chain is, which side, which leg */ public readonly int[] Link, Of, Side, LegOf; public readonly int Ranks;
    /// <summary>How far the trunk reaches behind its middle: how high somebody lies who falls on his back. Nought for those who fall on their side.</summary>
    public readonly float Back, Slope, Rest;
    /// <summary>Length of the longest leg, the trunk's underside, its half width and middle, and how far feet stand from the middle.</summary>
    public readonly float Length, /* between two of a snake's joints */ Joint, /* the longest way a foot can stay behind while its body goes on */ Stride = 1e6f, Belly, Wide, Middle, Spread, NeckLong, /* found by trying (Settle): how far neck and body bow for the mouth to be in the grass, and how far the neck does for the chin to lie on the ground */ Nod, Bow, Chin; public readonly int Necks, Spines, Arms, /* how it sleeps: 0 on its belly, 1 curled up, 2 hunched like a bird, 3 sitting */ Bedding; /* for each link of a tail, how far it has to bend for the tail to lie along the ground */ public readonly float[] Flat; /// <summary>How fast each ring turns, if there are any.</summary>
    public readonly float[]? Spins; /// <summary>For each arm and each link of a tail, the outermost points of it.</summary>
    public readonly Vector3[]?[] Ends = []; /// <summary>For a snake that lies in rings: each piece's turn and steepness, and how high the first one lies.</summary>
    public readonly float[] Way = [], Steep = []; public readonly float Perch, Dip = 1; public readonly bool /* carries something big on its back, and so falls on its belly */ Laden, Ringed, /* its sculptor says so, with a Phase on the first piece: rings that melted into each other can't */ Unrolls, Crawls;
    static readonly ConditionalWeakTable<KithMesh, Rig> known = new(); public static Rig Of_(KithMesh m) => known.GetValue(m, static k => new Rig(k));

    Rig(KithMesh m)
    {
        var p = m.Parts; int n = p.Length; Link = new int[n]; Of = new int[n]; Side = new int[n]; LegOf = new int[n]; Flat = new float[n]; Array.Fill(LegOf, -1); Legs = []; foreach (var q in p) Jointed |= q.Anim >= Anim.Spine; if (!Jointed || m.Still) { Jointed = false; return; }
        for (int i = 1; i < n; i++) { Side[i] = p[i].Pivot.X >= 0 ? 1 : -1; int up = Math.Max(0, p[i].Parent); Link[i] = p[up].Anim == p[i].Anim && up > 0 ? Link[up] + 1 : 0; if (Link[i] > 0 && MathF.Abs(p[i].Pivot.X) < .02f * m.Height) Side[i] = Side[up]; }
        for (int i = n - 1; i > 0; i--) { Of[i] = Math.Max(Of[i], Link[i] + 1); int up = Math.Max(0, p[i].Parent); if (Link[i] > 0) Of[up] = Math.Max(Of[up], Of[i]); }
        for (int i = 1; i < n; i++) if (Link[i] > 0) Of[i] = Of[Math.Max(0, p[i].Parent)];
        var lo = new Vector3[n]; var hi = new Vector3[n]; Array.Fill(lo, new(1e6f)); Array.Fill(hi, new(-1e6f)); foreach (ref readonly var v in m.V.AsSpan()) if ((uint)v.Part < (uint)n) { lo[v.Part] = Vector3.Min(lo[v.Part], v.P); hi[v.Part] = Vector3.Max(hi[v.Part], v.P); }
        Belly = 1e6f; float top = -1e6f; int skull = -1, neck = -1; for (int i = 0; i < n; i++) { var a = p[i].Anim; if ((i == 0 || a is Anim.Spine or Anim.Chest) && lo[i].X < 1e5f) { Belly = MathF.Min(Belly, lo[i].Y); top = MathF.Max(top, hi[i].Y); Wide = MathF.Max(Wide, MathF.Max(-lo[i].X, hi[i].X)); } if (a == Anim.Skull && skull < 0) skull = i; if (a == Anim.Neck) { Necks = Math.Max(Necks, Link[i] + 1); if (Link[i] == 0) neck = i; } if (a is Anim.Spine or Anim.Chest) Spines++; if (a == Anim.Coil) { Snake = true; if (Link[i] > 0) Joint = MathF.Max(Joint, Vector3.Distance(p[i].Pivot, p[p[i].Parent].Pivot)); } if (a == Anim.Arm) Arms++; }
        if (Belly > 1e5f || Snake) for (int i = 0; i < n; i++) if ((p[i].Anim == Anim.Coil || p[i].Anim == Anim.Fin && Snake && p[i].Parent == 0) && lo[i].X < 1e5f) { Belly = MathF.Min(Belly, lo[i].Y); top = MathF.Max(top, hi[i].Y); Wide = MathF.Max(Wide, MathF.Max(-lo[i].X, hi[i].X)); }
        if (Belly > 1e5f) { /* no trunk of its own: then it is whatever else is not loose */ for (int i = 0; i < n; i++) if (p[i].Anim is not (Anim.Orbit or Anim.Hang) && lo[i].Y < 1e5f) Belly = MathF.Min(Belly, lo[i].Y); if (Belly > 1e5f) Belly = 0; top = m.Height; Wide = m.Height * .25f; } Middle = (Belly + top) / 2; if (skull > 0 && neck > 0) NeckLong = Vector3.Distance(p[skull].Pivot, p[neck].Pivot);
        var legs = new List<Leg>(); for (int i = 1; i < n; i++) if (p[i].Anim == Anim.Hip)
        {
            int Child(int of, Anim a) { for (int k = of + 1; k < n && of > 0; k++) if (p[k].Parent == of && p[k].Anim == a) return k; return -1; }
            Vector3 Tip(int part) { Vector3 best = p[part].Pivot; foreach (ref readonly var v in m.V.AsSpan()) if (v.Part == part && v.P.Y < best.Y) best = v.P; return best; }
            var l = new Leg { Hip = i, Knee = Child(i, Anim.Knee), Side = Side[i], Amp = p[i].Amp, Phase = p[i].Phase / MathF.Tau, H = p[i].Pivot }; l.Foot = l.Knee > 0 ? Child(l.Knee, Anim.Foot) : -1; if (l.Knee < 0) { l.K = l.A = Tip(i); l.La = Vector3.Distance(l.H, l.A); } else { l.K = p[l.Knee].Pivot; l.A = l.Foot > 0 ? p[l.Foot].Pivot : Tip(l.Knee); l.La = Vector3.Distance(l.H, l.K); l.Lb = Vector3.Distance(l.K, l.A); }
            if (l.La < .001f || l.Knee > 0 && l.Lb < .001f) continue; float far = l.Foot > 0 && hi[l.Foot].Z > -1e5f ? hi[l.Foot].Z - l.A.Z : 0; int toe = l.Foot > 0 ? Child(l.Foot, Anim.Toe) : -1; if (toe > 0) far = MathF.Max(far, p[toe].Pivot.Z - l.A.Z); l.Long = Math.Clamp(far, 0, .6f * (l.La + l.Lb)); l.Sole = l.Foot > 0 ? l.A with { Y = MathF.Min(l.A.Y, MathF.Max(0, lo[l.Foot].Y < 1e5f ? MathF.Min(lo[l.Foot].Y, toe > 0 ? lo[toe].Y : 1e6f) : 0)) } : l.A;
            var u = l.K - l.H; var w = l.A - l.K; var x = Vector3.Cross(u, w); float d = Vector3.Distance(l.H, l.A); if (l.Knee > 0) { l.Axis = x.Length() > .02f * l.La * l.Lb ? Vector3.Normalize(x) : Vector3.UnitX; (l.Alpha, l.Bend) = Joints.Angles(l.La, l.Lb, MathF.Max(d, .001f)); } l.Full = d / (l.La + l.Lb); legs.Add(l);
        }
        if (Array.Exists(p, q => q.Anim == Anim.Orbit)) { Spins = new float[n]; for (int i = 0; i < n; i++) if (p[i].Anim == Anim.Orbit) Spins[i] = p[i].Amp; }
        // A tail's links, each against the one before it
        int tail = 0; float Lift(int i) { int next = -1; for (int k = i + 1; k < n; k++) if (p[k].Parent == i && p[k].Anim == Anim.Link) { next = k; break; } var d = next > 0 ? p[next].Pivot - p[i].Pivot : p[i].Anim == Anim.Link && Link[i] > 0 ? p[i].Pivot - p[p[i].Parent].Pivot : default; return d == default ? 0 : MathF.Atan2(d.Y, new Vector2(d.X, d.Z).Length()); }
        for (int i = 1; i < n; i++) if (p[i].Anim == Anim.Link) { tail = Math.Max(tail, Link[i] + 1); Flat[i] = (Link[i] > 0 ? Lift(p[i].Parent) : -.25f) - Lift(i); }
        // Two links that stand straight up are no tail but something carried on the back, a page or a web: that stays up when its owner lies down
        for (int i = 1; i < n; i++) if (p[i].Anim == Anim.Link && Link[i] == 1 && Lift(p[i].Parent) > .75f && !Array.Exists(p, q => q.Anim == Anim.Link && q.Parent == i)) { Flat[i] = Flat[p[i].Parent] = 0; Laden = true; }
        // The outermost points of arms and tails with all that hangs on them, to keep them out of the ground when their owner lies on it
        Ends = new Vector3[]?[n]; for (int i = 1; i < n; i++) if (p[i].Anim is Anim.Arm or Anim.Link || p[i].Anim == Anim.Fin && !Snake && Link[i] == 0 || p[i].Anim == Anim.WingA && m.Hover > 0) { var on = new bool[n]; on[i] = true; for (int k = i + 1; k < n; k++) on[k] = p[k].Parent >= 0 && on[p[k].Parent] && (p[i].Anim != Anim.Link || p[k].Anim != Anim.Link); var e = new Vector3[6]; Array.Fill(e, p[i].Pivot); foreach (ref readonly var v in m.V.AsSpan()) if (on[v.Part]) { var q = v.P; if (q.X > e[0].X) e[0] = q; if (q.X < e[1].X) e[1] = q; if (q.Y > e[2].Y) e[2] = q; if (q.Y < e[3].Y) e[3] = q; if (q.Z > e[4].Z) e[4] = q; if (q.Z < e[5].Z) e[5] = q; } /* a link may be thick, and lie close to the ground: there it is its end that counts */ if (p[i].Anim == Anim.Link) { int next = Array.FindIndex(p, q => q.Anim == Anim.Link && q.Parent == i); var far = e[0]; foreach (var q in e) if (Vector3.DistanceSquared(q, p[i].Pivot) > Vector3.DistanceSquared(far, p[i].Pivot)) far = q; e = [next > 0 ? p[next].Pivot : far]; } Ends[i] = e; }
        // A snake that was sculpted lying in rings: how far each piece is turned against straight back, and how steep it lies, so that it can unroll to go somewhere
        if (Snake) { Way = new float[n]; Steep = new float[n]; float was = 0, all = 0; for (int i = 1; i < n; i++) if (p[i].Anim == Anim.Coil) { int next = -1; for (int k = i + 1; k < n; k++) if (p[k].Parent == i && p[k].Anim == Anim.Coil) { next = k; break; } float a = was, e = 0; if (next > 0) { var d = p[next].Pivot - p[i].Pivot; a = MathF.Atan2(-d.X, -d.Z); a = was + (a - was) - MathF.Tau * MathF.Round((a - was) / MathF.Tau); e = MathF.Atan2(d.Y, new Vector2(d.X, d.Z).Length()); } all += MathF.Abs(a - was); Way[i] = was = a; Steep[i] = e; if (Link[i] == 0) Perch = p[i].Pivot.Y; } Ringed = all > 2.5f; int first = Array.FindIndex(p, q => q.Anim == Anim.Coil); Unrolls = Ringed && first > 0 && p[first].Phase > 0; }
        Crawls = Legs.Length == 0 && legs.Count == 0 && !Snake && m.Hover <= 0;
        // Wings of somebody who floats low must not beat into the ground
        if (m.Hover > 0) { float tip = 0, root = 0; for (int i = 0; i < n; i++) if (p[i].Anim is Anim.WingA or Anim.WingB or Anim.WingC && lo[i].X < 1e5f) { tip = MathF.Max(tip, MathF.Max(-lo[i].X, hi[i].X)); if (p[i].Anim == Anim.WingA) root = p[i].Pivot.Y; } Dip = tip > 0 ? Math.Clamp(MathF.Asin(Math.Clamp(root * .9f / tip, 0, 1)) / 1.15f, .1f, 1) : 1; }
        // Front to back on each side
        foreach (int s in new[] { 1, -1 }) { int r = 0; foreach (int i in Enumerable.Range(0, legs.Count).Where(i => legs[i].Side == s).OrderByDescending(i => legs[i].Sole.Z).ToArray()) { var l = legs[i]; l.Rank = r++; legs[i] = l; Ranks = Math.Max(Ranks, r); } }
        Legs = legs.ToArray(); for (int i = 0; i < Legs.Length; i++) { ref var l = ref Legs[i]; LegOf[l.Hip] = i; if (l.Knee > 0) LegOf[l.Knee] = i; if (l.Foot > 0) LegOf[l.Foot] = i; Length = MathF.Max(Length, MathF.Min(l.La + l.Lb, MathF.Max(.02f, l.H.Y - l.Sole.Y) * 1.6f)); Spread = MathF.Max(Spread, new Vector2(l.Sole.X, l.Sole.Z).Length()); float all = (l.La + l.Lb) * .985f, tall = (l.H.Y - l.A.Y) * .95f, wide = l.A.X - l.H.X; Stride = MathF.Min(Stride, 2 * MathF.Sqrt(MathF.Max(.06f * all * all, all * all - tall * tall - wide * wide))); }
        for (int i = 1; i < n; i++) if (p[i].Anim == Anim.Toe && p[i].Parent > 0) LegOf[i] = LegOf[p[i].Parent]; bool wings = Array.Exists(p, q => q.Anim == Anim.WingA); Bedding = Ranks == 2 && Spines >= 2 && tail >= 3 && Necks > 0 && m.Height < 1.8f ? 1 : Ranks == 1 && Arms > 0 ? 3 : Ranks == 1 ? 2 : 0;
        // Broad shoulders and no tail: it falls on its back, for on its side an arm would be under it
        if (Arms > 0 && Ranks == 1 && tail == 0) for (int i = 0; i < n; i++) if ((i == 0 || p[i].Anim is Anim.Spine or Anim.Chest) && lo[i].X < 1e5f) Back = MathF.Max(Back, -lo[i].Z); /* and it lies along its back, which leans */ if (Back > 0) { var high = p[0].Pivot; var seat = high; foreach (ref readonly var v in m.V.AsSpan()) if (v.Part == 0 || p[v.Part].Anim is Anim.Spine or Anim.Chest) { if (v.P.Y > Middle) { if (v.P.Z < high.Z || high.Y <= Middle) high = v.P; } else if (v.P.Z < seat.Z || seat.Y > Middle) seat = v.P; } Slope = Math.Clamp(MathF.Atan2(seat.Z - high.Z, MathF.Max(.1f * m.Height, high.Y - seat.Y)), -.3f, .4f); }
        for (int i = 0; i < Legs.Length; i++)
        {
            // Lying down, forearms point ahead and hind feet lie along under the body. A long shank in front, as a deer has, is folded back under it instead. Insects draw their feet in.
            ref var l = ref Legs[i]; if (Ranks >= 3 || l.Knee < 0) { l.Bed = l.Sole with { X = float.Lerp(l.Sole.X, l.H.X, .22f), Z = float.Lerp(l.Sole.Z, l.H.Z, .3f) }; continue; } float up = l.A.Y - l.Sole.Y, far = MathF.Sqrt(up * up + l.Long * l.Long), at = MathF.Atan2(-l.Long, up); bool fore = l.Rank == 0 && Ranks == 2, fold = fore && up > .3f * (l.La + l.Lb); float tip = 1.57f - .22f; l.Lay = (fold ? tip : -tip) - at; if (!fold) l.Lay = MathF.Min(0, l.Lay);
            /* an elbow comes to lie on the ground, with the forearm flat ahead of it */ float h = l.H.Y - MathF.Max(0, Belly - .01f * m.Height), knee = l.K.Z - float.Lerp(l.H.Z, l.A.Z, l.H.Y - l.K.Y > 0 ? (l.H.Y - l.K.Y) / MathF.Max(.001f, l.H.Y - l.A.Y) : 0), ground = .03f * (l.La + l.Lb) + up * .2f, drop = MathF.Max(0, h - ground); float elbow = -MathF.Sqrt(MathF.Max(0, l.La * l.La - drop * drop)) * .9f + MathF.Sqrt(MathF.Max(.04f * l.Lb * l.Lb, l.Lb * l.Lb - MathF.Pow(MathF.Max(0, drop - l.La), 2))) * .95f;
            float shin = MathF.Sqrt(MathF.Max(0, l.La * l.La - drop * drop)) * .85f - MathF.Sqrt(MathF.Max(.04f * l.Lb * l.Lb, l.Lb * l.Lb - MathF.Pow(MathF.Max(0, drop - l.La), 2))) * (Ranks == 1 ? .7f : .9f); /* never right under the hip: a leg folded to nothing knows no direction */ float ankle = l.H.Z + (knee < 0 ? MathF.Max(elbow, .4f * (l.La + l.Lb)) : MathF.Min(shin, -.4f * (l.La + l.Lb))), now = at + l.Lay; l.Bed = new(l.Sole.X * (fore ? 1.05f : 1.2f), l.Sole.Y, ankle - far * MathF.Sin(now) - l.Long);
        }
        // Two legs hop when their Phase says so, or when they are a hare's: feet half as long as the whole leg
        bool heavy = false; for (int i = 1; i < n; i++) if (p[i].Anim == Anim.Arm && Legs.Length == 2) foreach (var e in Ends[i]!) heavy |= Vector3.Distance(e, p[i].Pivot) > Legs[0].La + Legs[0].Lb; /* arms longer than its legs: no hare but somebody who strides */ Hops = Legs.Length == 2 && (MathF.Abs(MathF.Abs(Legs[0].Phase - Legs[1].Phase) - .5f) < .1f || !wings && !heavy && Legs[0].Long > .42f * (Legs[0].La + Legs[0].Lb)); if (Hops) Legs[1].Phase = Legs[0].Phase + .5f;
        if (skull > 0) Settle(m, skull, out Nod, out Bow, out Chin); if (!Snake) Rest = Fallen(m);
    }
    /// <summary>The part its mouth is on: the jaw under its skull, if anything was sculpted on it, or else the skull. Other things may open like a jaw too, a gate in a wall for one.</summary>
    public int Jaw(KithMesh m)
    {
        int skull = Array.FindIndex(m.Parts, q => q.Anim == Anim.Skull), jaw = Array.FindIndex(m.Parts, q => q.Anim == Anim.Jaw && q.Parent == skull); /* or a snout that feels about */ if (jaw < 0 && skull > 0) jaw = Array.FindIndex(m.Parts, q => q.Anim == Anim.Feeler && q.Parent == skull && MathF.Abs(q.Pivot.X) < .02f * m.Height && q.Pivot.Y <= m.Parts[skull].Pivot.Y && q.Pivot.Z > m.Parts[skull].Pivot.Z); int on = 0; if (jaw > 0) foreach (ref readonly var v in m.V.AsSpan()) if (v.Part == jaw) on++; return on > 2 ? jaw : skull;
    }
    /// <summary>How much higher or lower its trunk has to lie to touch the ground when it has fallen.</summary>
    float Fallen(KithMesh m)
    {
        var at = new Matrix4x4[m.Parts.Length]; var b = new Motion { Trial = true }; b.Wear(m); b.Try(this, 0, 0, 0, false); b.Graze = 0; b.Faint = 1; Joints.Pose(this, m, new KithPose { Body = b }, Matrix4x4.Identity, at);
        float low = 1e6f; /* thick legs under it bear it up; they give a little */ foreach (ref readonly var v in m.V.AsSpan()) { var a = m.Parts[v.Part].Anim; bool leg = a is Anim.Hip or Anim.Knee; if (leg || v.Part == 0 || a is Anim.Spine or Anim.Chest) low = MathF.Min(low, Vector3.Transform(v.P, at[v.Part]).Y + (leg ? .11f * m.Height : 0)); } if (low > 1e5f) /* all of it is on other joints */ foreach (ref readonly var v in m.V.AsSpan()) if (m.Parts[v.Part].Anim is not (Anim.Orbit or Anim.Hang)) low = MathF.Min(low, Vector3.Transform(v.P, at[v.Part]).Y); return low > 1e5f ? 0 : Math.Clamp(-.015f * m.Height - low, -.2f * m.Height, .2f * m.Height);
    }
    /// <summary>Tries out how far it has to bend to graze and to lie, with the very rules that will pose it. Nobody can tell from the joints alone where a mouth ends up.</summary>
    void Settle(KithMesh m, int skull, out float nod, out float bow, out float chin)
    {
        var mouth = new List<int>(); int jaw = Jaw(m); if (jaw == skull) jaw = -1; for (int pass = 0; pass < 2 && mouth.Count < 3; pass++) { mouth.Clear(); int part = pass == 0 && jaw > 0 ? jaw : skull; float ahead = m.Parts[skull].Pivot.Z; for (int i = 0; i < m.V.Length; i++) if (m.V[i].Part == part && m.V[i].P.Z > ahead && (pass == 0 || MathF.Abs(m.V[i].P.X) < .6f * Wide + .02f)) mouth.Add(i); }
        var at = new Matrix4x4[m.Parts.Length]; var b = new Motion { Trial = true }; b.Wear(m); nod = bow = chin = 0; if (mouth.Count == 0) return;
        float Low(float n, float w, float c, bool lies) { b.Try(this, n, w, c, lies); Joints.Pose(this, m, new KithPose { Body = b }, Matrix4x4.Identity, at); float y = 1e6f; foreach (int i in mouth) y = MathF.Min(y, Vector3.Transform(m.V[i].P, at[m.V[i].Part]).Y); return y; }
        float ground = .012f * m.Height, most = NeckLong > 0 ? 1.35f : .5f; static float Find(Func<float, float> y, float to, float goal) { if (y(to) > goal) return to; float a = 0, z = to; for (int i = 0; i < 9; i++) { float c = (a + z) / 2; if (y(c) > goal) a = c; else z = c; } return z; }
        float full = m.Hover > 0 ? .5f : Ranks == 1 ? 1.2f : .95f; nod = Find(x => Low(x, 0, 0, false), most, ground); if (m.Hover <= 0) { float n = nod; bow = Find(x => Low(n, x, 0, false), full, ground); } chin = Bedding is 2 or 3 ? 0 : Find(x => Low(0, 0, x, true), most, ground);
    }
    /// <summary>When in the cycle a foot comes down, from 0 to 1, for each way of going: 0 walk, 1 trot or run, 2 gallop.</summary>
    public float Turn(in Leg l, int gait)
    {
        bool left = l.Side > 0; if (Ranks <= 1) return left ? 0 : .5f; if (Ranks == 2) return gait switch { 0 => (l.Rank == 1 ? 0 : .25f) + (left ? 0 : .5f), 1 => l.Rank == 1 == left ? 0 : .5f, _ => (l.Rank == 1 ? 0 : .45f) + (left ? 0 : .12f) };
        // Six and eight legs: every other foot on each side, the hind ones a shade earlier, so that there are always three or four to stand on
        return (l.Rank % 2 == 0 == left ? 0 : .5f) + (Ranks - 1 - l.Rank) * (Ranks > 3 ? .045f : .02f);
    }
}

/// <summary>How one body is moving right now: where its feet stand, what its springs are doing, and what it will do next when left alone. Lives as long as its actor. Time only enters as the length of a frame, so it behaves alike at any frame rate.</summary>
public sealed class Motion
{
    /// <summary>A weight on a spring, solved exactly over a frame of any length, so it can never blow up.</summary>
    public struct Spring { public float X, V; public void To(float goal, in Pull k) { float d = X - goal, v = V; X = goal + k.Xx * d + k.Xv * v; V = k.Vx * d + k.Vv * v; } }
    public readonly struct Pull { public readonly float Xx, Xv, Vx, Vv; /// <summary>How quick it is in radians a second, and how soon it comes to rest: 1 without swinging back, .3 after swinging a while.</summary>
        public Pull(float quick, float calm, float dt) { float s = calm * quick, w = quick * MathF.Sqrt(1 - calm * calm), e = MathF.Exp(-s * dt); var (sn, cs) = MathF.SinCos(w * dt); Xx = e * (cs + s / w * sn); Xv = e * sn / w; Vx = -e * quick * quick / w * sn; Vv = e * (cs - s / w * sn); } }
    public struct Foot { public Vector3 P, From; public float Turn, Lift, Roll, Since; public bool Up, Late; }

    /// <summary>Only for Rig, while it finds out how far a body has to bend.</summary>
    internal bool Trial; internal float TryNod, TryBow, TryChin; /// <summary>What it does where others graze: 0 grazes, 1 sniffs about, 2 stretches, 3 washes. Those that sleep curled up hunt, and hunters don't eat grass.</summary>
    internal int Pastime;
    internal void Try(Rig r, float nod, float bow, float chin, bool lies) { rig = r; Here = true; Swing = new Vector4[r.Link.Length]; Feet = new Foot[r.Legs.Length]; for (int i = 0; i < Feet.Length; i++) Feet[i].P = lies ? r.Legs[i].Bed : r.Legs[i].Sole; Sleep = lies ? 1 : 0; Graze = lies ? 0 : 1; TryNod = nod; TryBow = bow; TryChin = chin; }
    internal Foot[] Feet = []; internal Vector4[] Swing = []; internal bool Here; /* feet in the model's own space: a still picture */
    internal float Size = 1, Cycle, Uncoil, Duty = .65f, Walk, Run, Gallop, Speed, Flap, Wave, Breath, Air, Sleep, Graze, Toil, Yawn, Blink, Glide, Attack, Hurt, Faint; internal Spring LookX, LookY, Lean, Bend, Surge, Shift, Sink, Whip;
    Rig? rig; Vector3 last; float lastYaw, lastUp, travel, gaze, gazeY, was; Vector2 vel; float spin, rise, tread; int gait; bool known, restless; uint luck; float nextGaze, nextBlink, nextEar, nextShift, nextYawn, nextTail, shift, blink = 9, yawn = 9, wag = .5f, wagTo = .5f, soar, nextSoar;
    /// <summary>For tests: whether this foot bears weight, and where it stands.</summary>
    public (bool Stands, Vector3 At) FootAt(int i) => (!Feet[i].Up && Air < .01f && Faint < .01f, Feet[i].P); public float Feet1(int i) => Feet[i].Roll; public (float Cycle, float Duty) At => (Cycle, Duty);
    float Luck() { luck ^= luck << 13; luck ^= luck >> 17; luck ^= luck << 5; return (luck & 0xFFFFFF) / (float)0x1000000; } float Wait(float a, float b) => a + (b - a) * Luck();
    static float Ease(float t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); } static float Near(float dt, float rate) => 1 - MathF.Exp(-dt * rate); static float Part(float x) { x -= MathF.Floor(x); return x; }

    void Begin(Rig r, in Doings d, float seed)
    {
        bool born = rig is null; rig = r; known = true; Feet = new Foot[r.Legs.Length]; Swing = new Vector4[r.Link.Length]; if (born) { luck = (uint)(seed * 7919) * 2654435761u | 1; for (int i = 0; i < 4; i++) Luck(); Cycle = Luck(); Flap = Luck() * MathF.Tau; Wave = Luck() * MathF.Tau; Breath = Luck() * MathF.Tau; nextGaze = Wait(0, 4); nextBlink = Wait(.5f, 5); nextEar = Wait(1, 8); nextShift = Wait(1, 9); nextYawn = Wait(15, 70); nextTail = Wait(0, 7); Sleep = d.Asleep ? 1 : 0; Air = d.Flying ? 1 : 0; }
        for (int i = 0; i < Feet.Length; i++) { Feet[i] = new Foot { P = Home(r.Legs[i], d, 0), Turn = r.Turn(r.Legs[i], 0) }; } last = d.At; lastYaw = d.Yaw; vel = default; spin = rise = 0;
    }
    /// <summary>Where a foot belongs when its body stands easy, turned a little further.</summary>
    Vector3 Home(in Rig.Leg l, in Doings d, float turn) { var (s, c) = MathF.SinCos(d.Yaw + turn); /* getting up, the body rises first and then the feet come under it */ var on = d.Asleep || Sleep > .35f ? l.Bed : l.Sole; float x = on.X * d.Scale, z = on.Z * d.Scale; var o = new Vector3(x * c + z * s, 0, z * c - x * s); o.Y = d.Slope.X * o.X + d.Slope.Y * o.Z + d.Ground - d.At.Y; return d.At + o; }

    /// <summary>One frame of life.</summary>
    public void Step(Rig r, in Doings d, float dt, float seed)
    {
        if (!r.Jointed) return; if (rig != r || !known) Begin(r, d, seed); if (dt <= 0) return; var by = d.At - last; float turned = d.Yaw - lastYaw; turned -= MathF.Tau * MathF.Round(turned / MathF.Tau); last = d.At; lastYaw = d.Yaw; if (by.LengthSquared() > 900 * dt * dt + .25f) { Begin(r, d, seed); by = default; turned = 0; }
        var v = new Vector2(by.X, by.Z) / dt; float soon = Near(dt, 16); var before = vel; vel += (v - vel) * soon; spin += (Math.Clamp(turned / dt, -12, 12) - spin) * soon; float up = by.Y / dt; rise += (Math.Clamp(up, -8, 8) - rise) * soon; var (ys, yc) = MathF.SinCos(d.Yaw); float ahead = vel.X * ys + vel.Y * yc, gain = ((vel.X - before.X) * ys + (vel.Y - before.Y) * yc) / dt, scale = MathF.Max(.01f, d.Scale), length = MathF.Max(.05f, r.Length * scale), pace = vel.Length(), u = pace + MathF.Abs(spin) * r.Spread * scale * .8f;
        Size = scale; Speed = ahead; Air += ((d.Flying && d.Faint <= 0 ? 1 : 0) - Air) * Near(dt, 5); Sleep += Math.Clamp((d.Asleep ? 1 : 0) - Sleep, -dt * 1.6f, dt * .7f); if (d.Grazing && Graze < .01f) Pastime = r.Bedding == 2 && r.Bow > .6f ? /* an owl would have to lie down for it: it preens */ 3 : r.Bedding == 1 ? Luck() is var u1 && u1 < .4f ? 1 : u1 < .65f ? 2 : 3 : 0; Graze += Math.Clamp((d.Grazing ? 1 : 0) - Graze, -dt * 1.8f, dt * 1.2f); Attack = d.Attack; Faint = d.Faint; if (d.Hurt > Hurt && was <= 0) { Whip.V += 9; LookY.V -= 3; for (int i = 0; i < Swing.Length; i++) Swing[i].W += r.Side[i] * 2.5f; } Hurt = d.Hurt; was = d.Hurt;

        // --- Feet ---
        bool moving = u > .07f && !d.Flying; float fr = u / MathF.Sqrt(9.8f * length); gait = r.Ranks == 2 && (fr > 1.75f || gait == 2 && fr > 1.45f) ? 2 : fr > .8f || gait > 0 && fr > .62f ? 1 : 0; float ease = Near(dt, 6), want = r.Ranks >= 3 ? gait > 0 ? .5f : .6f : r.Hops ? .42f : gait switch { 0 => .66f, 1 => r.Ranks == 1 ? .4f : .47f, _ => .33f };
        float go = moving ? Math.Min(1, fr * 2.4f) : 0; Walk += (go - Walk) * ease; Run += ((gait == 1 && moving ? 1 : 0) - Run) * ease; Gallop += ((gait == 2 && moving ? 1 : 0) - Gallop) * ease; Duty += (want - Duty) * ease; float reach = length * (gait switch { 0 => .48f + .42f * MathF.Min(1, fr), 1 => 1.1f, _ => 1.5f }) * (r.Ranks >= 3 ? .7f : 1); reach = MathF.Min(reach, r.Stride * scale) / (1 + .25f * MathF.Max(0, fr - 2.5f)) /* short legs that go too fast for them only dab at the ground */; travel = travel == 0 ? reach : travel + (reach - travel) * ease;
        float quickest = Math.Clamp(1.75f / MathF.Sqrt(length), 1.4f, 4.2f), often = moving ? MathF.Min(quickest, MathF.Max(.5f, u * Duty / travel)) : quickest * .6f, duty = moving ? MathF.Min(Duty, travel * often / u) : Duty; /* what feet reckon with for where to land follows gently, or they would swerve in the air when somebody stops */ tread = tread == 0 ? often : tread + (often - tread) * ease; if (!moving && !restless) often = 0; Cycle = Part(Cycle + often * dt); restless = false;
        for (int i = 0; i < Feet.Length; i++)
        {
            ref var f = ref Feet[i]; ref readonly var l = ref r.Legs[i]; float goal = r.Turn(l, gait) - f.Turn; goal -= MathF.Round(goal); f.Turn = Part(f.Turn + Math.Clamp(goal, -dt * .9f, dt * .9f)); var home = Home(l, d, 0);
            if (d.Flying && d.Faint <= 0 || Air > .5f) { var tuck = home with { Y = d.At.Y + l.Sole.Y * d.Scale } + new Vector3(-ys, .8f, -yc) * (.5f * length); f.P += by; f.P += (tuck - f.P) * Near(dt, 9); f.Up = f.Late = true; f.Lift = 0; f.Roll += (.7f - f.Roll) * ease; restless = true; continue; }
            float at = Part(Cycle + f.Turn + l.Phase), swing = (at - duty) / (1 - duty), stand = often > 0 ? duty / tread : 0, off = new Vector2(f.P.X - home.X, f.P.Z - home.Z).Length(), roll = 0; if (off > length * 3.5f) { f.P = home; f.Up = false; off = 0; }
            Vector3 Land(float wait, in Doings d, in Rig.Leg l) { float t = wait + stand * .5f; var h = Home(l, d, Math.Clamp(spin * t, -1, 1)); float gx = vel.X * t * l.Amp, gz = vel.Y * t * l.Amp; return h + new Vector3(gx, d.Slope.X * gx + d.Slope.Y * gz, gz); }
            // Too late in its turn to begin a stride: then it only hurries to where it will be put down next
            if (swing > .45f && often > 0 && (f.Late || !f.Up && (moving || off > length * .09f))) f.Up = f.Late = true;
            if (swing >= 0 && often > 0 && !(f.Late && swing > .45f))
            {
                if (f.Late || !f.Up && (moving || off > length * .09f)) { f.Late = false; f.Up = true; f.From = f.P - home; f.Since = swing; }
                if (f.Up) { float s = Math.Clamp((swing - f.Since) / (1 - f.Since), 0, 1); /* it swings along with its body, not behind it */ /* and in a run, where the next hold is far out of reach still, it only reaches as far ahead as it will when it comes down */ float over = Ease((u * (1 - duty) / often / length - .9f) / 1.2f); var to = Vector3.Lerp(home + f.From, Land((1 - swing) * (1 - duty) / tread * (1 - over), d, l), Ease(s) * .65f + s * .35f); /* a leg can only be thrown so fast; what is missing it makes up as it comes down */ to -= f.P + by; f.P += by + to * MathF.Min(1, 15 * length * dt / MathF.Max(1e-6f, to.Length())); f.Lift += (MathF.Sin(MathF.PI * MathF.Pow(s, .72f)) * length * (.10f + .09f * Walk + .02f * Gallop) - f.Lift) * Near(dt, 45); roll = (1 - Ease(s * 1.5f)) * Walk; }
            }
            else if (f.Up && often > 0) { /* down it comes; whoever was late, or has just landed from the air, gets there in a moment and not at once */ var on = Land(swing >= 0 ? (1 - swing) * (1 - duty) / tread : -at / tread, d, l); float late = Near(dt, 15), gone = Vector3.Distance(f.P, on); if (gone < length * .05f && swing < 0) { f.P = on; f.Up = f.Late = false; } else { f.Late = true; f.P += (on - f.P) * late; f.Lift -= f.Lift * late; } }
            if (!f.Up && !moving) f.P.Y += (home.Y - f.P.Y) * Near(dt, 7); /* the lie of the land is often felt only after it has come to a stop */ if (!f.Up) f.Lift -= f.Lift * Near(dt, 45); if (!f.Up && moving) roll = Ease((at / duty - .6f) / .4f) * Walk; if (f.Up || off > length * .09f) restless = true; f.Roll += (roll * .75f - f.Roll) * Near(dt, 24);
        }

        if (r.Unrolls) { float want1 = pace > .25f && !d.Asleep ? 1 : 0; Uncoil += Math.Clamp(want1 - Uncoil, -dt * .4f, dt * .45f); }
        // --- Clocks of its own. Each is added to, never multiplied out. ---
        float toil = Math.Clamp(Run * .5f + Gallop + (d.Attack > 0 ? .7f : 0), 0, 1); Toil += (toil - Toil) * Near(dt, toil > Toil ? 1.2f : .25f); Breath = (Breath + dt * (1.9f + 5.5f * Toil - .7f * Sleep)) % MathF.Tau; float beat = Math.Clamp(9 / MathF.Sqrt(MathF.Max(.12f, scale * r.Middle + .2f)), 6, 19); Flap = (Flap + dt * (beat * (.25f + .75f * Air) + (d.Attack > 0 ? 6 * MathF.Sin(d.Attack * MathF.PI) : 0))) % MathF.Tau; Wave = (Wave + dt * (.9f + ahead * 2.6f / MathF.Max(.3f, r.Middle * 6 * scale))) % MathF.Tau;
        if ((nextSoar -= dt) < 0) { soar = soar > .5f || pace < 2.4f ? 0 : 1; nextSoar = soar > .5f ? Wait(.7f, 1.8f) : Wait(1.2f, 3); } Glide += (soar * Air - Glide) * Near(dt, 4);

        // --- Left alone ---
        bool calm = Walk < .15f && d.Attack <= 0 && d.Hurt <= 0 && d.Faint <= 0 && Sleep < .2f; if ((nextGaze -= dt) < 0) { bool away = Luck() < .62f; gaze = away ? (Luck() * 2 - 1) * .85f : 0; gazeY = away ? (Luck() - .6f) * .35f : 0; nextGaze = away ? Wait(.9f, 3.2f) : Wait(1.5f, 5); }
        float awake = 1 - Sleep, leads = Math.Clamp(d.Want, -1, 1); var head = new Pull(7, .95f, dt); LookX.To((MathF.Abs(d.Want) > .12f ? leads : calm ? gaze : gaze * .25f) * awake * (1 - .7f * Graze), head); LookY.To((calm ? gazeY : 0) * awake, head);
        blink += dt; if ((nextBlink -= dt) < 0) { blink = 0; nextBlink = Luck() < .2f ? .28f : Wait(1.6f, 6.5f); } Blink = blink < .2f ? MathF.Sin(blink / .2f * MathF.PI) : 0; yawn += dt; if ((nextYawn -= dt) < 0) { if (calm) yawn = 0; nextYawn = Wait(25, 90); } Yawn = yawn < 1.9f ? Ease(yawn / .7f) * (1 - Ease((yawn - 1.2f) / .7f)) : 0;
        if ((nextShift -= dt) < 0) { shift = calm ? Luck() * 2 - 1 : 0; nextShift = Wait(3, 10); } Shift.To(calm ? shift : 0, new(2.6f, .95f, dt)); if ((nextTail -= dt) < 0) { wagTo = Luck() < .35f ? 1.5f : Wait(.25f, .8f); nextTail = Wait(1.5f, 7); } wag += (wagTo * (1 - .85f * Sleep) - wag) * Near(dt, 1.5f);

        // --- What follows ---
        var body = new Pull(8, .8f, dt); Lean.To(Math.Clamp(-spin * pace * .035f, -.22f, .22f), body); Bend.To(Math.Clamp(spin * .16f, -.55f, .55f), body); Surge.To(Math.Clamp(-gain * .012f, -.14f, .14f), body); float fall = (rise - lastUp) / dt; lastUp = rise; Sink.To(Math.Clamp(fall * .004f, -.1f, .1f), new(11, .5f, dt)); Whip.To(0, new(15, .35f, dt));
        Pull tail = new(9, .55f, dt), ear = new(24, .22f, dt), hang = new(7.5f, .25f, dt), feel = new(17, .3f, dt); int flick = 0; if ((nextEar -= dt) < 0) { nextEar = Luck() < .3f ? .25f : Wait(1.2f, 8); flick = Luck() < .5f ? 1 : -1; } float step = MathF.Sin(Cycle * 4 * MathF.PI) * Walk, sway = MathF.Sin(Wave) * wag; var p = r; 
        if (r.Snake)
        {
            // A snake's body lies where its head has been: a turn bends it behind the head, and the bend runs back along it as it goes. What one joint can't fold, the next ones take.
            float pass = 1 - MathF.Exp(-dt * (.9f + MathF.Abs(ahead) / MathF.Max(.03f, r.Joint * scale))); for (int i = Swing.Length - 1; i > 0; i--) if (kinds![i] == 5) { float flow = Swing[i].X * pass; Swing[i].X -= flow; if (next![i] > 0) Swing[next[i]].X += flow; }
            float push = -turned; for (int i = 1; i < Swing.Length; i++) if (kinds![i] == 5) { float x = Swing[i].X + push, most = .55f; push = x - Math.Clamp(x, -most, most); Swing[i].X = x - push; }
        }
        for (int i = 1; i < Swing.Length; i++)
        {
            int kind = kinds![i]; if (kind is 0 or 5) continue; if (kind == 6) { Swing[i].X = (Swing[i].X + worn!.Parts[i].Amp * dt * (1 - .75f * Sleep) * (1 - d.Faint) * (1 + 1.5f * Toil)) % MathF.Tau; continue; } /* goes round and round, added up so that it may slow down */ ref var s = ref Swing[i]; int k = r.Link[i], before1 = parents![i]; float x, y; var a = new Spring { X = s.X, V = s.Z }; var b = new Spring { X = s.Y, V = s.W };
            switch (kind)
            {
                case 1: // tail: the first link answers the body, each of the others the one before it, a moment late
                    if (k == 0) { x = Math.Clamp(-spin * .11f, -.5f, .5f) + sway * .13f; y = Math.Clamp(rise * -.05f + gain * .006f, -.25f, .25f) + step * .03f + .06f * Run + .09f * Gallop; } else { ref var o = ref Swing[before1]; x = o.X * 1.12f; y = o.Y * .95f; } a.To(x, tail); b.To(y, tail); break;
                case 2: if (flick == r.Side[i] && r.Link[i] == 0) { b.V += 15; a.V += 7 * r.Side[i]; } if (k > 0) { ref var o = ref Swing[before1]; x = o.X; y = o.Y; } else { x = Math.Clamp(-spin * .03f, -.2f, .2f); y = Math.Clamp(ahead * .05f + fall * .004f, -.3f, .4f); } a.To(x, ear); b.To(y, ear); break;
                case 3: x = Math.Clamp(-spin * .06f, -.4f, .4f); y = Math.Clamp(gain * .02f + ahead * .05f, -.5f, .5f) + step * .05f; if (k > 0) { ref var o = ref Swing[before1]; x += o.X * .5f; y += o.Y * .5f; } a.To(x, hang); b.To(y, hang); break;
                default: if (flick == r.Side[i] && k == 0) { a.V += 4; b.V -= 5; } if (k > 0) { ref var o = ref Swing[before1]; x = o.X; y = o.Y; } else { x = Math.Clamp(-spin * .04f, -.25f, .25f) + .10f * MathF.Sin(Wave * 2 + i); y = Math.Clamp(ahead * .05f, -.1f, .35f) + .08f * MathF.Sin(Breath + i * 2); } a.To(x, feel); b.To(y, feel); break;
            }
            s = new(a.X, b.X, a.V, b.V);
        }
    }
    int[]? kinds, parents, next; /// <summary>Has to be told the model before the first Step: which parts follow on springs, and what they hang from.</summary>
    public void Wear(KithMesh m) { if (worn == m) return; worn = m; known = false; kinds = new int[m.Parts.Length]; parents = new int[m.Parts.Length]; next = new int[m.Parts.Length]; for (int i = 0; i < kinds.Length; i++) { kinds[i] = m.Parts[i].Anim switch { Anim.Link => 1, Anim.Coil => 5, Anim.Ear => 2, Anim.Hang => 3, Anim.Feeler => 4, Anim.Orbit => 6, _ => 0 }; parents[i] = Math.Max(0, m.Parts[i].Parent); if (kinds[i] == 5) next[parents[i]] = i; } } KithMesh? worn;

    /// <summary>For a picture without a history: everything as it would be at this moment of a steady walk, or standing.</summary>
    internal void Pretend(Rig r, in KithPose p, float h)
    {
        rig = r; Here = true; if (Feet.Length != r.Legs.Length) Feet = new Foot[r.Legs.Length]; if (Swing.Length != r.Link.Length) Swing = new Vector4[r.Link.Length]; float t = p.Time + p.Seed * 7.3f, v = p.WalkSpeed, length = MathF.Max(.05f, r.Length), fr = v / MathF.Sqrt(9.8f * length); int g = r.Ranks == 2 && fr > 1.75f ? 2 : fr > .8f ? 1 : 0; Walk = Math.Min(1, fr * 2.4f); Run = g == 1 ? 1 : 0; Gallop = g == 2 ? 1 : 0; Duty = r.Ranks >= 3 ? .55f : g switch { 0 => .66f, 1 => .45f, _ => .33f }; float reach = length * (g switch { 0 => .8f, 1 => 1.15f, _ => 1.6f }) * (r.Ranks >= 3 ? .7f : 1); reach = MathF.Min(reach, r.Stride); float often = MathF.Min(Math.Clamp(1.75f / MathF.Sqrt(length), 1.4f, 4.2f), v * Duty / reach), duty = v > 0 ? MathF.Min(Duty, reach * often / v) : Duty;
        Cycle = Part(t * often); Speed = v; Flap = t * 8 % MathF.Tau; Wave = t * .9f % MathF.Tau; Breath = t * 1.9f % MathF.Tau; Air = 0; Attack = p.Attack; Hurt = p.Hurt; Faint = p.Faint; LookX.X = .25f * MathF.Sin(t * .7f); Blink = Sleep = Graze = Yawn = Toil = Glide = 0;
        for (int i = 0; i < Feet.Length; i++) { ref readonly var l = ref r.Legs[i]; float at = Part(Cycle + r.Turn(l, g) + l.Phase), travel = often > 0 ? v * duty / often : 0, s = (at - duty) / (1 - duty); ref var f = ref Feet[i]; f = default; f.P = l.Sole; if (v <= .01f) continue; f.P.Z += s < 0 ? travel * (.5f - at / duty) : travel * (Ease(s) - .5f); if (s > 0) { f.Lift = MathF.Sin(MathF.PI * s) * length * (.10f + .10f * Walk); f.Roll = (1 - Ease(s * 1.5f)) * .75f * Walk; } else f.Roll = Ease((at / duty - .6f) / .4f) * .75f * Walk; }
        for (int i = 1; i < Swing.Length; i++) Swing[i] = r.Spins is { } spins && spins[i] != 0 ? new(t * spins[i] % MathF.Tau, 0, 0, 0) : new(MathF.Sin(Wave - r.Link[i] * .6f) * .07f, 0, 0, 0);
    }
}

/// <summary>Puts a jointed body into the pose its Motion asks for. See "Joints" in docs/LOOK.md.</summary>
public static class Joints
{
    /// <summary>Turned by Q, then moved by T.</summary>
    struct Bone { public Quaternion Q; public Vector3 T; public readonly Vector3 At(Vector3 p) => Vector3.Transform(p, Q) + T; }
    static Bone Child(in Bone up, Vector3 pivot, Quaternion q) { var to = up.At(pivot); q = up.Q * q; return new Bone { Q = q, T = to - Vector3.Transform(pivot, q) }; }
    static Quaternion X(float a) { var (s, c) = MathF.SinCos(a * .5f); return new(s, 0, 0, c); } static Quaternion Y(float a) { var (s, c) = MathF.SinCos(a * .5f); return new(0, s, 0, c); } static Quaternion Z(float a) { var (s, c) = MathF.SinCos(a * .5f); return new(0, 0, s, c); } static Quaternion About(Vector3 axis, float a) { var (s, c) = MathF.SinCos(a * .5f); return new(axis * s, c); }
    static float S(float x) => MathF.Sin(x); static float Ease(float t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); }
    /// <summary>The shortest turn that lays one direction onto another.</summary>
    static Quaternion Onto(Vector3 a, Vector3 b) { var c = Vector3.Cross(a, b); float w = MathF.Sqrt(a.LengthSquared() * b.LengthSquared()) + Vector3.Dot(a, b); return w < 1e-6f ? new(1, 0, 0, 0) : Quaternion.Normalize(new(c, w)); }
    /// <summary>Two bones and the distance they span: the angle at the hip, and how far the knee is folded.</summary>
    public static (float Hip, float Knee) Angles(float a, float b, float d) => (MathF.Acos(Math.Clamp((a * a + d * d - b * b) / (2 * a * d), -1, 1)), MathF.PI - MathF.Acos(Math.Clamp((a * a + b * b - d * d) / (2 * a * b), -1, 1)));
    /// <summary>The head's bearing: as it would be on a body that does not rock.</summary>
    static Quaternion Level(Quaternion q) { float l = MathF.Sqrt(q.Y * q.Y + q.W * q.W); return l < 1e-4f ? Quaternion.Identity : new(0, q.Y / l, 0, q.W / l); }
    /// <summary>Before a blow it draws back, then it is all there at once, and then it takes its time to come home.</summary>
    public static (float Back, float Forth) Blow(float a) => (Ease(a / .2f) * (1 - Ease((a - .2f) / .18f)), Ease((a - .2f) / (Lands - .2f)) * (1 - Ease((a - .5f) / .5f)));
    /// <summary>The moment of an attack, from 0 to 1, at which the blow is there.</summary>
    public const float Lands = .47f; /// <summary>How far somebody this tall throws itself, in yalms. The big ones put their weight into it.</summary>
    public static float Reaches(float height) => .36f * MathF.Max(height, .8f) * (1 + .4f * Math.Clamp(height - 1, 0, 1));

    [ThreadStatic] static Motion? still; [ThreadStatic] static Bone[]? room;
    public static void Pose(Rig r, KithMesh m, in KithPose p, in Matrix4x4 world, Span<Matrix4x4> into)
    {
        var o = p.Body; if (o is null || o.Swing.Length != m.Parts.Length) { o = still ??= new(); o.Pretend(r, p, m.Height); } var parts = m.Parts; int n = parts.Length; if (room is null || room.Length < n) room = new Bone[Math.Max(64, n)]; var bones = room; float h = m.Height, c = o.Cycle, tau = MathF.Tau, size = MathF.Max(h, .8f), t = p.Time + p.Seed * 7.3f; var (back, forth) = Blow(o.Attack); float fall = o.Faint, hurt = o.Hurt, awake = 1 - o.Sleep, bed = Ease(o.Sleep) * (1 - Ease(fall * 1.5f)), hover = m.Hover > 0 ? (1 - fall) * (1 - bed) : 0, air = MathF.Max(o.Air * (1 - bed), hover), legs = r.Legs.Length > 0 ? r.Length : 0;

        // --- The whole body ---
        float walk = o.Walk * (1 - air), two = S(tau * 2 * (c - o.Duty * .5f) + MathF.PI / 2), trot = o.Run * walk, gallop = o.Gallop * walk, slow = walk * (1 - o.Run) * (1 - o.Gallop), rock = S(tau * (c - .32f)); float buckle = Ease(fall * 1.7f), tip = Ease((fall - .25f) / .75f);
        float y = -legs * ((.03f * slow + .075f * trot) * (.5f + .5f * two) + .03f * walk + .05f * gallop * (1 + S(tau * (c - .1f)))) - legs * .012f * (1 + S(o.Breath)) * .5f * awake, pitch = o.Surge.X + o.Sink.X - back * .16f + forth * .11f - hurt * .21f + gallop * .11f * rock + trot * .03f + (o.Trial ? o.TryBow : o.Pastime switch { 0 => r.Bow, 1 => r.Bow * .8f, 2 => .44f, _ => 0 }) * Ease(o.Graze), roll = o.Lean.X + slow * .035f * S(tau * c) + o.Shift.X * .03f * awake, side = (o.Shift.X * .05f * awake + slow * .03f * S(tau * c)) * legs, yaw = slow * .05f * S(tau * c);
        if (r.Hops) y += legs * .55f * walk * MathF.Max(0, S(tau * (c - o.Duty) / (1 - o.Duty) * .5f)) * (c >= o.Duty ? 1 : 0) - legs * .14f * walk * (c < o.Duty ? S(MathF.PI * c / o.Duty) : 0);
        // Crouching for the blow, down on its belly to sleep, and the fall: the knees go first, then it tips over
        bool flat = r.Ranks >= 3 || r.Snake || r.Legs.Length == 0; float low = MathF.Max(0, r.Belly - .01f * h); y -= back * .10f * (legs > 0 ? legs : h * .5f) + hurt * .06f * legs + low * .97f * bed + (r.Bedding == 3 ? .22f * legs * Ease(o.Graze) * (1 - bed) : 0); if (air > 0) y += air * (S(t * bob) * .035f * h - .02f * h); float z = -.10f * back * size + Reaches(h) * forth - hurt * .15f * h;
        if (fall > 0) { float over = flat ? r.Ranks < 3 || r.Laden ? .15f : 1.18f : 1.42f, half = r.Middle - r.Belly, side1 = MathF.Min(r.Wide, r.Middle * 1.6f), lie = flat ? float.Lerp(r.Middle - low, MathF.Sqrt(half * half * MathF.Cos(over) * MathF.Cos(over) + side1 * side1 * MathF.Sin(over) * MathF.Sin(over)) * .94f, tip) : float.Lerp(r.Middle - low * .8f * buckle, MathF.Min(r.Middle, r.Wide * .92f), tip); roll = roll * (1 - fall) + over * tip * (p.Seed % .2f < .1f ? 1 : -1); pitch *= 1 - fall * .8f; if (r.Back > 0) { lie = float.Lerp(r.Middle - low * .6f * buckle, r.Back * .92f, tip); roll *= 1 - tip; pitch -= (1.5f - r.Slope) * tip; } y = float.Lerp(y, lie - r.Middle, buckle) + r.Rest * tip; side *= 1 - fall; }
        /* a snake is its own ground: only its neck rears and strikes */ float rear = 0; if (r.Snake || r.Crawls) { rear = pitch; pitch = 0; }
        // It leans and rolls about its own middle
        var q = Y(yaw) * Z(roll) * X(pitch); var mid = new Vector3(0, r.Middle, 0); var root = new Bone { Q = q, T = mid + new Vector3(side, y, z) - Vector3.Transform(mid, q) };
        float walk0 = MathF.Min(1, MathF.Abs(o.Speed)), down0 = MathF.Max(bed, Ease(fall * 1.5f)); 
        float unroll = r.Unrolls ? Ease(o.Uncoil) * (1 - down0) : 0, coil = r.Snake ? (.34f * MathF.Min(1, MathF.Abs(o.Speed)) + .10f) * awake * (1 - fall) : 0, gap = r.Snake ? 1.05f : 0; if (r.Ringed && !r.Unrolls) { /* the whole pile sways along */ coil = .05f * coil; root.Q = root.Q * Y(.16f * S(o.Wave) * walk0) * Z(.05f * S(o.Wave + 1) * walk0); } if (r.Unrolls) { coil *= unroll; root.T.Y -= (r.Perch - r.Wide * .12f) * unroll; } if (r.Snake) root.Q = root.Q * Y(coil * S(o.Wave)); Quaternion behind = Quaternion.Identity; bones[0] = root;

        // --- Feet: where they stand in the model's own space ---
        bool stand = o.Feet.Length > 0 && !o.Here; Matrix4x4 inv = default; if (stand) stand = Matrix4x4.Invert(world, out inv); float limp = Ease(fall * 1.5f), one = stand ? 1 / MathF.Max(.01f, new Vector3(world.M21, world.M22, world.M23).Length()) : 1, /* still growing out of the grass, feet and all */ young = stand ? MathF.Min(1, new Vector3(world.M11, world.M12, world.M13).Length() / o.Size) : 1;
        // Where a foot on the ground is too far off to reach, the body comes down to it
        if (o.Feet.Length > 0 && limp < 1 && air < 1)
        {
            float drop = 0; for (int i = 0; i < o.Feet.Length; i++) { ref readonly var f = ref o.Feet[i]; ref readonly var g = ref r.Legs[i]; float weight = 1 - f.Lift / (.05f * legs); if (weight <= 0) continue; var on = stand ? Vector3.Transform(f.P, inv) * young : f.P; var hip = root.At(g.H); float all = (g.La + g.Lb) * MathF.Max(.965f, g.Full), dx = on.X + g.A.X - g.Sole.X - hip.X, dz = on.Z + g.A.Z - g.Sole.Z - hip.Z; drop = MathF.Max(drop, MathF.Min(1, weight) * (hip.Y - on.Y - (g.A.Y - g.Sole.Y) - MathF.Sqrt(MathF.Max(.3f * all * all, all * all - dx * dx - dz * dz)))); }
            root.T.Y -= MathF.Min(drop, .3f * legs) * (1 - .45f * forth) * (1 - limp) * (1 - air); bones[0] = root;
        }
        int spines = Math.Max(1, r.Spines), necks = Math.Max(1, r.Necks); if (r.Crawls) { roll *= 1 - fall * .5f; } float shy = r.Crawls ? MathF.Max(bed, Ease(fall * 1.5f)) : 0, way = p.Seed % 1 < .5f ? 1 : -1, curl = bed * way, turnBack = curl * (r.Bedding == 1 ? MathF.Min(.9f, .32f * spines) : .10f), turnNeck = curl * (r.Bedding switch { 1 => .85f, 2 => .25f, _ => .35f }) * Math.Clamp(r.NeckLong / MathF.Max(.01f, r.Wide), .3f, 1), down = MathF.Max(bed, Ease(fall * 1.5f)), breath = S(o.Breath) * (.012f + .016f * o.Toil + .008f * o.Sleep);
        // How far the neck tips to reach the grass, or to lie down
        float meal = Ease(o.Graze), sweep = o.Pastime == 1 ? .38f * S(o.Breath) * meal : 0, wash = o.Pastime == 3 ? meal : 0, nod = float.Lerp((o.Trial ? o.TryNod : o.Pastime switch { 0 => r.Nod, 1 => r.Nod * (.9f + .1f * S(o.Breath * 2)), 2 => -.3f, _ => .55f + .10f * S(o.Breath * 2) }) * meal, r.Bedding == 3 ? .6f : r.Crawls ? .1f : o.Trial ? o.TryChin : r.Chin, bed); if (r.Snake) nod = MathF.Max(nod, r.Chin * .95f * limp); float munch = (o.Pastime is 0 or 3 ? o.Graze : 0) * (.5f + .5f * S(o.Breath * 3)) * .25f;
        float open = MathF.Max(MathF.Max(back * .5f + forth * (1 - Ease((o.Attack - .4f) / .2f)), MathF.Max(o.Yawn, o.Pastime == 2 ? .8f * meal : 0)), MathF.Max(hurt * .5f, MathF.Max(munch, o.Toil * .22f * (.6f + .4f * S(o.Breath))))) * (1 - fall * .7f), shut = MathF.Max(MathF.Max(o.Blink, Ease(o.Sleep * 1.5f)), MathF.Max(o.Yawn * .8f, Ease(fall * 1.3f))); shut = MathF.Max(shut, hurt * .8f);

        for (int i = 1; i < n; i++)
        {
            ref readonly var a = ref parts[i]; float w = a.Amp; int k = r.Link[i], of = Math.Max(1, r.Of[i]), sd = r.Side[i]; ref readonly var up = ref bones[Math.Max(0, a.Parent)]; Quaternion l = Quaternion.Identity; var s = o.Swing[i];
            switch (a.Anim)
            {
                case Anim.None: bones[i] = up; continue;
                case Anim.Spine or Anim.Chest: l = Y((o.Bend.X + turnBack + wash * way * .35f) * w / spines - yaw * 1.6f / spines) * X((gallop * .30f * S(tau * (c - .05f)) + back * -.22f + forth * .12f + hurt * .12f + (r.Bedding == 3 ? bed * .45f + Ease(o.Graze) * .35f : 0)) * w / spines + (r.Crawls ? rear * .8f + .04f * S(o.Wave * 2) * walk : 0)) * Z((slow * -.07f * S(tau * c) - o.Lean.X * .4f) * w / spines + (r.Crawls ? .05f * S(o.Wave) * walk + .12f * way * Ease(fall * 1.5f) : 0)); break;
                case Anim.Neck: l = Y((o.LookX.X * .5f + turnNeck + sweep + wash * way * 1.15f - o.Bend.X * .4f - (k == 0 ? coil * S(o.Wave) : 0)) * w / necks) * X((nod - pitch * .7f + rear * 1.4f + o.LookY.X * .4f - back * .35f + forth * .12f + (r.Bedding == 2 ? bed * (k == 0 ? -.7f : .6f) * necks : 0) + o.Whip.X * .35f + limp * .25f - trot * .04f * two) * w / necks); break;
                case Anim.Skull:
                {
                    var look = Y(wash * way * .6f + o.LookX.X * (r.Necks > 0 ? .5f : .9f) * w) * X((o.LookY.X * .6f + o.Whip.X * .4f - o.Yawn * .35f - forth * .10f + (r.Necks == 0 ? MathF.Max(nod, .30f * limp) : .12f * down) + back * .1f) * w + munch * .2f); float still = .72f * (1 - limp) * (1 - o.Sleep * .6f); var own = up.Q * look; var calm = Level(up.Q) * look; if (o.Graze > 0 && o.Pastime != 2) calm = Quaternion.Normalize(calm * X(nod * .55f * Ease(o.Graze))); if (Quaternion.Dot(own, calm) < 0) calm = -calm; var got = Quaternion.Normalize(Quaternion.Lerp(own, calm, still)); bones[i] = new Bone { Q = got, T = up.At(a.Pivot) - Vector3.Transform(a.Pivot, got) }; continue;
                }
                case Anim.Jaw: l = About(Hinge(a), open * (w == 0 ? .5f : w)); break;
                case Anim.Lid: l = About(Hinge(a), shut * w); break;
                case Anim.Ear: l = X(-(s.Y + (k == 0 ? back * .5f + forth * .6f + hurt * .6f + o.Sleep * .25f : 0)) * w) * Z(s.X * w - sd * (k == 0 ? o.Sleep * .2f : 0)); break;
                case Anim.Feeler: l = Y(s.X * w) * X(-s.Y * w - (k == 0 ? hurt * .5f + back * .4f : 0) + (k == 0 ? o.Sleep * .5f : 0)); break;
                case Anim.Hip or Anim.Knee or Anim.Foot when r.LegOf[i] >= 0: { int g = r.LegOf[i]; ref readonly var leg = ref r.Legs[g]; if (a.Anim == Anim.Hip) Reach(leg, o.Feet[g], stand, inv, one * young, young, bed, limp, air, root, up, bones, flat); continue; }
                case Anim.Toe: { float f = r.LegOf[i] >= 0 ? o.Feet[r.LegOf[i]].Roll : 0; l = X(-f * (w == 0 ? .5f : w) * (1 - limp) * (1 - air)); break; }
                case Anim.Arm: { float mine = S(tau * (c + a.Phase / tau + (sd > 0 ? .5f : 0) + .12f)); l = X((-mine * (.35f * slow + .6f * trot) * w + (back * .7f - forth * 1.5f) * (sd > 0 ? 1 : .45f) - hurt * .4f) * (1 - limp) + .05f * S(o.Breath) * (1 - walk)) * Z(sd * (.05f + .25f * hurt + .2f * limp)); /* on a body that bows or sits down, arms hang as they did */ float hang = MathF.Max(Ease(o.Graze), bed) * .9f; if (hang > 0) { var level = Level(up.Q); var own = up.Q; if (Quaternion.Dot(own, level) < 0) level = -level; l = Quaternion.Conjugate(up.Q) * Quaternion.Normalize(Quaternion.Lerp(own, level, hang)) * l; } break; }
                case Anim.Elbow: { float mine = S(tau * (c + a.Phase / tau + (sd > 0 ? .5f : 0) + .02f)); l = X(-(.10f + trot * .9f + slow * .15f + .15f * mine * walk + back * .9f + hurt * .5f) * w * (1 - limp)); break; }
                case Anim.Hand: l = X((.15f * S(tau * (c + a.Phase / tau + (sd > 0 ? .5f : 0) - .1f)) * walk + forth * .4f) * w); break;
                case Anim.WingA or Anim.WingB or Anim.WingC: l = Wing(a, o, sd, air, back, forth, hurt, limp, m.Hover > 0 ? r.Dip * (1 - .85f * down) : 1); break;
                case Anim.Orbit:
                {   // Rings round a body. When it falls they sink and come to lie flat about it.
                    var axis = a.Axis == default ? Vector3.UnitY : Vector3.Normalize(a.Axis); l = About(axis, s.X); if (limp > 0) { if (axis.Y < 0) axis = -axis; l = Quaternion.Slerp(Quaternion.Identity, Onto(axis, Vector3.UnitY), limp) * l; var ring = Child(up, a.Pivot, l); var mine = ring.At(a.Pivot); var lies = Quaternion.Normalize(Quaternion.Slerp(Quaternion.Identity, Onto(Vector3.Transform(Vector3.UnitY, up.Q), Vector3.UnitY), limp)); ring.Q = lies * ring.Q; ring.T = mine with { Y = float.Lerp(mine.Y, .04f * h, limp) } - Vector3.Transform(a.Pivot, ring.Q); bones[i] = ring; continue; }
                    break;
                }
                case Anim.Case: l = About(Hinge(a), w * MathF.Min(1, MathF.Max(MathF.Max(o.Air, back + forth * .6f), hurt * .3f) + .02f * (1 + S(o.Breath)))); break;
                case Anim.Link: l = Y((s.X + -curl * (r.Bedding == 1 ? 1.9f : .6f) / of) * w) * X(s.Y * w + a.Phase / of - forth * .10f * (1 - limp) + (k == 0 ? hurt * -.3f : 0) + down * r.Flat[i]); break;
                case Anim.Hang: { var level = Level(up.Q); var own = up.Q; if (Quaternion.Dot(own, level) < 0) level = -level; l = Quaternion.Conjugate(up.Q) * Quaternion.Normalize(Quaternion.Lerp(own, level, k == 0 ? .8f * (1 - limp) : .3f)) * X(s.Y * w) * Z(-s.X * w); break; }
                case Anim.Coil when r.Unrolls: { float turn = r.Way[i], e = r.Steep[i]; var (st, ct) = MathF.SinCos(turn); var mine = Y(-turn * unroll) * About(new Vector3(ct, 0, -st), -e * unroll); l = Quaternion.Conjugate(k == 0 ? Quaternion.Identity : behind) * mine * Y((s.X + coil * (S(o.Wave - gap * (k + 1)) - S(o.Wave - gap * k))) * w * unroll); behind = mine; break; }
                case Anim.Coil: l = Y(((r.Ringed ? 0 : s.X) + coil * (S(o.Wave - gap * (k + 1)) - S(o.Wave - gap * k))) * w - (r.Ringed ? 0 : curl * 4.4f / of)); break;
                case Anim.Fin: l = Y((.20f * S(o.Wave * 2 - a.Phase) + .08f * S(o.Breath - a.Phase) - o.Bend.X * .5f) * w) * X(.10f * S(o.Wave - a.Phase) * w); break;
                default: { var was = KithRenderer.Old(a, p, t, walk, h, forth, out var shift); l = was; var b = Child(up, a.Pivot, l); b.T += Vector3.Transform(shift, up.Q); bones[i] = b; continue; }
            }
            float held = a.Anim == Anim.Arm ? MathF.Max(down, meal) : a.Anim == Anim.Link && of > 3 && k == of - 1 ? /* the very tip just follows */ 0 : a.Anim == Anim.Link && m.Hover > 0 && r.Ends[i] is [var tip1, ..] && tip1.Y - a.Pivot.Y > -.6f * Vector3.Distance(tip1, a.Pivot) ? /* nor does a tail trail on the ground under somebody who glides */ 1 : down; if (held > 0 && r.Ends[i] is { } ends)
            {   // Straight down is no way to lie: a tail goes on the way it came, an arm goes ahead, or to its side when it has fallen
                var aside = Vector3.Transform(-Vector3.UnitZ, up.Q) * 1.2f; l = Above(up, a.Pivot, l, ends, (a.Anim == Anim.Link ? .03f : .01f) * h, held, a.Anim == Anim.Link ? new(aside.X, aside.Z) : new(.5f * sd * limp, a.Anim == Anim.Arm ? .3f : -.2f));
            }
            bones[i] = Child(up, a.Pivot, l); if (shy > 0 && a.Anim == Anim.Neck && k == 0) bones[i].T += Vector3.Transform(new Vector3(0, -.15f, -.95f) * (r.NeckLong * shy), up.Q); // a snail draws in its head
        }
        for (int i = 0; i < n; i++)
        {
            var mm = Matrix4x4.CreateFromQuaternion(bones[i].Q); mm.Translation = bones[i].T; if (parts[i].Anim is Anim.Chest || i == 0 && r.Spines == 0) { var pv = i == 0 ? new Vector3(0, r.Middle, 0) : parts[i].Pivot; var sc = new Vector3(1 + breath, 1 + breath * .8f, 1 + breath * .4f); mm = Matrix4x4.CreateScale(sc, pv) * mm; } into[i] = mm * world;
        }
    }
    static readonly float bob = KithRenderer.Beat(1.7f);
    /// <summary>Lifts an arm or a tail that would lie in the ground until its lowest point is on it.</summary>
    static Quaternion Above(in Bone up, Vector3 pivot, Quaternion l, Vector3[] ends, float floor, float how, Vector2 aside)
    {
        // All that is too deep counts, the deepest the most, and it goes aside the more the deeper it was: nothing may jump as it touches the ground or leaves it
        for (int pass = 0; pass < 3; pass++)
        {
            var b = Child(up, pivot, l); var from = b.At(pivot); var d = Vector3.Zero; float all = 0, need = 0; foreach (var e in ends) { var at = b.At(e) - from; float deep = floor - from.Y - at.Y; if (deep > 0) { d += at * deep; all += deep; need = MathF.Max(need, deep); } } if (all < 1e-6f) return l; d /= all;
            float long1 = d.Length(), want = Math.Clamp(d.Y + need, -.95f * long1, .9f * long1); if (long1 < 1e-4f || d.Y >= want) return l; var side = new Vector2(d.X, d.Z) + aside * (long1 * Ease((want - d.Y) / (.4f * long1))); float wide = side.Length(); if (wide < 1e-3f * long1) return l; side *= MathF.Sqrt(MathF.Max(0, long1 * long1 - want * want)) / wide;
            var turn = Quaternion.Slerp(Quaternion.Identity, Onto(d, new Vector3(side.X, want, side.Y)), how); l = Quaternion.Normalize(Quaternion.Conjugate(up.Q) * turn * up.Q * l);
        }
        return l;
    }
    static Vector3 Hinge(in Part a) => a.Axis == default ? Vector3.UnitX : Vector3.Normalize(a.Axis);
    /// <summary>Bends hip and knee so that the foot is where it stands, whatever the body does above it.</summary>
    static void Reach(in Rig.Leg l, in Motion.Foot f, bool stand, in Matrix4x4 inv, float one, float young, float bed, float limp, float air, in Bone root, in Bone up, Bone[] bones, bool flat)
    {
        var hip = up.At(l.H); var sole = stand ? Vector3.Transform(f.P, inv) * young : f.P; sole.Y += f.Lift * one; /* the foot tips over its toes, which stay where they are */ float turn = f.Roll + l.Lay * bed; var toes = new Vector3(0, 0, l.Long); var ankle = sole + toes + Vector3.Transform(l.A - l.Sole - toes, X(turn));
        // Fallen, it lies as the body does, a little drawn in; that also holds for whatever hangs in the air and has no feet to speak of
        if (limp > 0) { var loose = l.H + (l.A - l.H) * (flat ? .46f : .86f) * (flat ? new Vector3(.55f, 1, .8f) : Vector3.One) + new Vector3(0, 0, .12f * (l.La + l.Lb) * (l.Rank == 0 ? 1 : -1)); var lies = root.At(loose); lies.Y = MathF.Max(lies.Y, l.A.Y * .5f); ankle = Vector3.Lerp(ankle, lies, limp); }
        var c0 = l.A - l.H; var c = ankle - hip; /* a hip never comes down as far as its own foot, or the leg would flip over */ float under = .22f * -c0.Y * (1 - MathF.Max(MathF.Max(bed, limp), air)); if (under > 0 && -c.Y < 2 * under) c.Y = -under * (1 + MathF.Exp((-c.Y - 2 * under) / under)); float most = l.La + l.Lb, d = c.Length(), full = Math.Clamp(l.Full, .90f, .995f - .05f * MathF.Min(1, f.Lift * one / (.05f * most))) * most, give = most - full; if (d < 1e-4f) { c = new(0, -1e-3f, 0); d = 1e-3f; } var dir = c / d;
        // Nearly straight, a knee would snap: the last bit of reach is given ever more slowly
        if (d > full) d = full + give * (1 - MathF.Exp(-(d - full) / give)) * .98f; float least = MathF.Max(MathF.Abs(l.La - l.Lb) * 1.02f, most * (.36f - .2f * MathF.Max(bed, limp))); if (l.Knee > 0 && d < least * 1.5f) d = least + (least * .5f) * MathF.Exp((d - least * 1.5f) / (least * .5f)); 
        var q = Quaternion.Normalize(Onto(Vector3.Transform(c0, up.Q), dir) * up.Q); if (l.Knee < 0) { bones[l.Hip] = new Bone { Q = q, T = hip - Vector3.Transform(l.H, q) }; return; }
        var (alpha, bend) = Angles(l.La, l.Lb, d); var qh = q * About(l.Axis, l.Alpha - alpha); var hb = bones[l.Hip] = new Bone { Q = qh, T = hip - Vector3.Transform(l.H, qh) }; var kb = bones[l.Knee] = Child(hb, l.K, About(l.Axis, bend - l.Bend)); if (l.Foot < 0) return;
        // The sole lies flat on the ground while it bears weight, and hangs from the shin otherwise
        float free = MathF.Max(limp, air * .7f); var qf = X(turn); if (free > 0) { var hang = kb.Q; if (Quaternion.Dot(hang, qf) < 0) hang = -hang; qf = Quaternion.Normalize(Quaternion.Lerp(qf, hang, free)); } bones[l.Foot] = new Bone { Q = qf, T = kb.At(l.A) - Vector3.Transform(l.A, qf) };
    }
    /// <summary>One joint of a wing. Each beats a little after the one before it, folds on the way up, and on the ground lies back along the flank as far as its Phase says.</summary>
    static Quaternion Wing(in Part a, Motion o, int side, float air, float back, float forth, float hurt, float limp, float dip)
    {
        int j = a.Anim - Anim.WingA; float fold = Math.Clamp(a.Phase, 0, 1), at = o.Flap - j * .75f, beat = S(at + .35f * S(at)); float busy = air * (1 - .9f * o.Glide), rest = (1 - air) * (1 - limp); float flap = beat * busy * (j == 0 ? .62f : .36f) + (j == 0 ? .10f * air + .14f * o.Glide : -.05f * o.Glide) + (fold < .05f ? rest * .16f * S(o.Breath - j * .5f) : rest * .015f * S(o.Breath));
        flap += (back * .70f - forth * .50f + hurt * .35f) * (j == 0 ? 1 : .22f) - limp * .35f * (j == 0 ? 1 : .2f); if (flap < 0) flap *= dip; float shut = fold * MathF.Max(rest, limp * .8f) * (1 - MathF.Min(1, back * 1.2f + forth + hurt * .6f)); float tuck = busy * .22f * MathF.Max(0, S(at + 1.2f)) * (j == 0 ? 0 : 1);
        return Y(side * (shut * (j == 0 ? 1.05f : j == 1 ? .35f : .25f) + tuck) * a.Amp) * Z(side * (flap - shut * (j == 0 ? .55f : .05f)) * a.Amp);
    }
}
