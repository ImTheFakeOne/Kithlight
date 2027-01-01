using System.Numerics; using System.Runtime.CompilerServices;
namespace Kithlight.Core;

// From ground to squares: what MeadowLand makes of the plates, plants and things it has read.
public sealed partial class MeadowLand
{
    const int Nearby = 14; const float Grown = 4.5f;

    /// <summary>Makes a tile. Null if there is no ground there, or if it was told to stop.</summary>
    public MeadowTile? Make(int tx, int tz)
    {
        if (!Has(tx, tz)) return null; var s = desk.Fine; s.X = tx * 32 - MeadowSheet.Margin; s.Z = tz * 32 - MeadowSheet.Margin; if (!Look(s)) return null; const int side = MeadowTile.Side; var tile = new MeadowTile { X = tx, Z = tz, Ground = new float[side * side], Cover = new byte[side * side], Wild = new byte[side * side], Tint = new uint[side * side], Kind = new MeadowKind[side * side], Plants = plantsToo ? Own(s, tx, tz) : [], Low = Lowest(s, out float high), High = high }; bool any = false;
        for (int z = 0; z < side; z++) for (int x = 0; x < side; x++) { int i = (z + MeadowSheet.Margin) * s.Wide + x + MeadowSheet.Margin, o = z * side + x; float y = tile.Ground[o] = s.Y[i]; if (float.IsNaN(y)) continue; any = true; tile.Tint[o] = s.Tint[i].X < 0 ? 0 : GroundColour.Pack(s.Tint[i]); byte c = tile.Cover[o] = (byte)(s.Free[o] * 255 + .5f); tile.Wild[o] = (byte)(s.Land[o] * 255 + .5f); if (c > 0) tile.Kind[o] = KindOf(Around(s, i), s.Sand[i], s.Snow[i], s.Earth[i]); }
        return any ? tile : null;
    }
    /// <summary>Makes a wide square, straight from the plates and by the same rules as a tile. Cover is the share of the four by four yalms round a point that is grown over. Height is that of the ground at the point itself, or, over a hole, of the ground beside it.</summary>
    public MeadowBroad? MakeBroad(int bx, int bz)
    {
        if (!HasBroad(bx, bz)) return null; var s = desk.Broad; const int side = MeadowBroad.Side, gap = (int)MeadowBroad.Gap; s.X = bx * (int)MeadowBroad.Size - MeadowSheet.Margin; s.Z = bz * (int)MeadowBroad.Size - MeadowSheet.Margin; if (!Look(s)) return null; var ground = new float[side * side]; var cover = new byte[side * side]; var tint = new uint[side * side]; var kind = new MeadowKind[side * side]; float low = float.MaxValue, high = float.MinValue;
        for (int z = 0; z < side; z++) for (int x = 0; x < side; x++)
            {
                int o = z * side + x, i = (z * gap + MeadowSheet.Margin) * s.Wide + x * gap + MeadowSheet.Margin, f = (z * gap + 2) * s.Done + x * gap + 2; float share = 0, y = s.Y[i], beside = 0, most = 0, known = 0, sand = 0, snow = 0, earth = 0; int near = 0; var colour = Vector3.Zero;
                for (int k = -2; k <= 2; k++) for (int n = -2; n <= 2; n++)
                    {
                        float w = (k is -2 or 2 ? .5f : 1) * (n is -2 or 2 ? .5f : 1) / 16; int q = i + k * s.Wide + n; if (float.IsNaN(s.Y[q])) continue; float c = s.Free[f + k * s.Done + n]; share += w * c; if (k * k + n * n <= 2) { beside += s.Y[q]; near++; }
                        w *= c + .02f; most += w; sand += w * s.Sand[q]; snow += w * s.Snow[q]; earth += w * s.Earth[q]; if (s.Tint[q].X >= 0) { colour += w * s.Tint[q]; known += w; }
                    }
                if (float.IsNaN(y)) { if (near == 0) { ground[o] = float.NaN; continue; } y = beside / near; } ground[o] = y; low = MathF.Min(low, y); high = MathF.Max(high, y); if (known > 0) tint[o] = GroundColour.Pack(colour / known); byte v = cover[o] = (byte)(share * 255 + .5f); if (v > 0) kind[o] = KindOf(Around(s, i), sand / most, snow / most, earth / most);
            }
        return low > high ? null : new() { X = bx, Z = bz, Ground = ground, Cover = cover, Tint = tint, Kind = kind, Low = low, High = high };
    }

    /// <summary>Fills a sheet. Afterwards Y, Tint, Sand, Snow and Earth stand for every point, and Free holds the finished cover, 0 to 1, for Inner and Beyond. False if there is no ground at all, or if it was told to stop.</summary>
    bool Look(MeadowSheet s)
    {
        Layers(s); Lawns(s); if (s.Floors.Count == 0) return false; if (!Planted(s)) return false; Choose(s); things!.Steps(s.X, s.Z, s.Wide, s.Y, s.Steps); bool any = Rooted(s); Flood(s); Belong(s, any); Cover(s); s.Soften(s.Cover); s.Soften(s.Sand, 3); s.Soften(s.Snow); Colours(s); if (stop()) return false;
        int edge = MeadowSheet.Margin - s.Beyond; things!.Free(s.X + edge, s.Z + edge, s.Done, s.Y, s.Wide, edge * s.Wide + edge, s.Free, s.Net, s.Under);
        // Full right up to the last yalm, and never on a steep slope, in water, on a road or under a thing.
        for (int z = 0; z < s.Done; z++) for (int x = 0; x < s.Done; x++) { int i = (z + edge) * s.Wide + x + edge, o = z * s.Done + x; if (float.IsNaN(s.Y[i]) || s.Wet[i] != 0) { s.Free[o] = s.Land[o] = 0; continue; } s.Land[o] = Soft(s, i) * Flat(s.Up[i]) * s.Free[o]; float c = Edge(s.Cover[i]) * s.Weight[i] * Flat(s.Up[i]) * s.Free[o]; s.Free[o] = c < .06f ? 0 : c; }
        return true;
    }
    /// <summary>1 for land of its own accord, with or without grass on it: nothing hard here nor a yalm beside it, by what the ground is called and how a step on it sounds.</summary>
    static float Soft(MeadowSheet s, int i) { float hard = 0; foreach (int o in stackalloc[] { 0, 1, -1, s.Wide, -s.Wide }) { int k = i + o; if (s.Coat[k] < 0 || (s.Steps[k] & 15) is 4 or 5 or 7 or 10) return 0; hard = MathF.Max(hard, s.Hard[k]); } return 1 - Smooth(.2f, .5f, hard); }
    /// <summary>After softening the border of a lawn is at .5. What was full before is full again a yalm and a half from it, and what was thin on purpose (half) stays as it is.</summary>
    static float Edge(float v) => v < .5f ? .5f * Smooth(.12f, .42f, v) : .5f + .5f * Smooth(.56f, .85f, v);
    /// <summary>Nothing grows on slopes of more than 45 degrees, and everything on those below 37.</summary>
    static float Flat(float up) => Smooth(.70f, .80f, up);

    /// <summary>All ground under the sheet. A point on the line between two plates belongs to the one after it, and to the one before only if that has nothing there.</summary>
    void Layers(MeadowSheet s)
    {
        s.Floors.Clear(); Array.Fill(s.First, -1); int w = s.Wide; for (int pz = Down(s.Z, size); pz <= Down(s.Z + w - 1, size); pz++) for (int px = Down(s.X, size); px <= Down(s.X + w - 1, size); px++)
            {
                if (PlateAt(px, pz) is not { } p) continue; int x0 = Math.Max(s.X, px * size), x1 = Math.Min(s.X + w - 1, px * size + size - 1), z0 = Math.Max(s.Z, pz * size), z1 = Math.Min(s.Z + w - 1, pz * size + size - 1); for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) In(p, (z - pz * size) * (size + 1) + x - px * size, (z - s.Z) * w + x - s.X);
            }
        // The last line of each plate lies on the next one's first.
        for (int pz = Down(s.Z, size) - 1; pz <= Down(s.Z + w - 1, size); pz++) for (int px = Down(s.X, size) - 1; px <= Down(s.X + w - 1, size); px++)
            {
                int ex = px * size + size - s.X, ez = pz * size + size - s.Z; if (ex < w && ex >= 0 && Open(px, pz, ex, true) && PlateAt(px, pz) is { } p) for (int z = Math.Max(0, pz * size - s.Z); z < Math.Min(w, ez); z++) if (s.First[z * w + ex] < 0) In(p, (z + s.Z - pz * size) * (size + 1) + size, z * w + ex);
                if (ez < w && ez >= 0 && Open(px, pz, ez, false) && PlateAt(px, pz) is { } q) for (int x = Math.Max(0, px * size - s.X); x < Math.Min(w, ex); x++) if (s.First[ez * w + x] < 0) In(q, size * (size + 1) + x + s.X - px * size, ez * w + x);
                if (ex < w && ex >= 0 && ez < w && ez >= 0 && s.First[ez * w + ex] < 0 && PlateAt(px, pz) is { } r) In(r, size * (size + 1) + size, ez * w + ex);
            }
        // Reading a plate for nothing but its last line is only worth it where that line has a gap.
        bool Open(int px, int pz, int e, bool across) { if (!plateAt.ContainsKey((px, pz))) return false; int from = across ? Math.Max(0, pz * size - s.Z) : Math.Max(0, px * size - s.X), to = Math.Min(w, across ? pz * size + size - s.Z : px * size + size - s.X); for (int i = from; i < to; i++) if (s.First[across ? i * w + e : e * w + i] < 0) return true; return false; }
        void In(Plate p, int from, int into) { int n = 0; for (int f = p.First[from]; f >= 0 && n < 16; n++) { ref var o = ref p.Spots[f]; s.Floors.Add(new() { Spot = o, Next = s.First[into] }); s.First[into] = s.Floors.Count - 1; f = o.Next; } }
    }
    struct Lawning(MeadowLand land, MeadowSheet s) : ILawn
    {
        int coat = -1; public void Model(string path) => coat = land.LawnCoat(path);
        public void At(int i, float y) { if (coat < 0) return; for (int f = s.First[i]; f >= 0; f = s.Floors[f].Next) if (s.Floors[f].Spot.Y > y - .6f) return; s.Floors.Add(new() { Spot = new() { Y = y, Coat = (short)coat, Up = 255, Shade = Plain }, Next = s.First[i] }); s.First[i] = s.Floors.Count - 1; }
    }
    /// <summary>Beds and terraces with grass on them that were built as models, as in towns. Their grass is one more layer, over the ground below. Where the ground itself comes as high, it counts alone.</summary>
    void Lawns(MeadowSheet s) { var v = new Lawning(this, s); things!.Lawns(s.X, s.Z, s.Wide, ref v); }

    /// <summary>Weights of a plant on the ground round it, at whole yalms. All together make one plant.</summary>
    static readonly (int X, int Z, float W)[] Reach = Weights(); static (int, int, float)[] Weights() { var l = new List<(int, int, float)>(); const float r = Grown * Grown; for (int z = -4; z <= 4; z++) for (int x = -4; x <= 4; x++) if (x * x + z * z < r) { float k = 1 - (x * x + z * z) / r; l.Add((x, z, k * k * 3 / (MathF.PI * r))); } return [.. l]; }
    /// <summary>Lays the weight of FFXIV's own plants on the layers they stand on. Inside FFXIV's own squares of grass its artists decided about every spot; some yalms outside them nobody did: that is Tended.</summary>
    bool Planted(MeadowSheet s)
    {
        Array.Clear(s.Tended); if (grass is null) return true; int w = s.Wide; float mid = (w - 1) / 2f, ring = mid + 35.3f, far = mid + Grown + GrassCell.Reach; for (int n = 0; n < grass.Cells.Length; n++)
        {
            var c = grass.Cells[n].Centre; float cx = c.X - s.X, cz = c.Z - s.Z, d = MathF.Max(MathF.Abs(cx - mid), MathF.Abs(cz - mid)); if (d >= ring) continue;
            for (int z = Math.Max(0, (int)(cz - 35.3f)); z < Math.Min(w, cz + 35.3f); z++) for (int x = Math.Max(0, (int)(cx - 35.3f)); x < Math.Min(w, cx + 35.3f); x++) { ref float t = ref s.Tended[z * w + x]; float v = 2.2f - MathF.Max(MathF.Abs(s.X + x - c.X), MathF.Abs(s.Z + z - c.Z)) / 16; if (v > t) t = MathF.Min(1, v); }
            if (d >= far) continue; if (stop()) return false; Hold(s, PlantsOf(n));
        }
        return true;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void Hold(MeadowSheet s, Square q)
    {
        int w = s.Wide; var floors = s.Floors.All; for (int b = 0; b < q.Count; b++)
        {
            ref var g = ref q.Bins[b]; int gx = g.X - s.X, gz = g.Z - s.Z; if (gx < -4 || gz < -4 || gx >= w + 4 || gz >= w + 4) continue;
            foreach (ref readonly var r in Reach.AsSpan()) { int x = gx + r.X, z = gz + r.Z; if ((uint)x >= (uint)w || (uint)z >= (uint)w) continue; for (int f = s.First[z * w + x]; f >= 0; f = floors[f].Next) if (MathF.Abs(floors[f].Spot.Y - g.Y) < Layer) floors[f].Held += r.W * g.N; }
        }
    }
    /// <summary>How many of FFXIV's plants stand nearest to each point, on the layer that was chosen. False: none.</summary>
    bool Rooted(MeadowSheet s)
    {
        Array.Clear(s.Roots); if (grass is null) return false; int w = s.Wide; bool any = false; float mid = (w - 1) / 2f, far = mid + GrassCell.Reach + 1; for (int n = 0; n < grass.Cells.Length; n++)
        {
            var c = grass.Cells[n].Centre; if (MathF.Abs(c.X - s.X - mid) >= far || MathF.Abs(c.Z - s.Z - mid) >= far) continue; var q = PlantsOf(n);
            for (int b = 0; b < q.Count; b++) { ref var g = ref q.Bins[b]; int x = g.X - s.X, z = g.Z - s.Z; if ((uint)x < (uint)w && (uint)z < (uint)w && MathF.Abs(s.Y[z * w + x] - g.Y) < Layer) { ref int r = ref s.Roots[z * w + x]; r = Math.Min(255, r + g.N); any = true; } }
        }
        return any;
    }
    /// <summary>Of several layers the one that holds most of FFXIV's plants, the topmost if there are none. Water lying over it makes it wet.</summary>
    void Choose(MeadowSheet s)
    {
        var floors = s.Floors.All; for (int i = 0; i < s.All; i++)
        {
            s.Y[i] = float.NaN; s.Up[i] = s.Mix[i] = s.Hard[i] = s.Sand[i] = s.Snow[i] = s.Earth[i] = s.Thick[i] = 0; s.Wet[i] = s.Counts[i] = 0; s.Coat[i] = -1; s.Tint[i] = new(-1); int f = s.First[i]; if (f < 0) continue; int best = f;
            if (floors[f].Next >= 0 || Watery(floors[f].Spot))
            {
                best = -1; float top = float.MinValue, held = -1; for (; f >= 0; f = floors[f].Next) if (!Watery(floors[f].Spot)) top = MathF.Max(top, floors[f].Spot.Y);
                for (f = s.First[i]; f >= 0; f = floors[f].Next) { ref var o = ref floors[f]; if (Watery(o.Spot)) continue; float h = o.Spot.Y == top ? o.Held * 1.5f + .001f : o.Held; if (h > held) (held, best) = (h, f); } if (best < 0) continue; for (f = s.First[i]; f >= 0; f = floors[f].Next) if (Watery(floors[f].Spot) && floors[f].Spot.Y > floors[best].Spot.Y - .05f) s.Wet[i] = 1;
            }
            ref var p = ref floors[best].Spot; s.Y[i] = p.Y; s.Up[i] = p.Up / 255f; s.Thick[i] = floors[best].Held; if (p.Coat < 0) { s.Hard[i] = 1; continue; } s.Coat[i] = p.Coat; s.Counts[i] = (byte)(p.Up > 204 ? 1 : 0); var c = coatList[p.Coat]; float mix = s.Mix[i] = c.Second < 0 ? 0 : (p.Shade >> 24) / 255f, known = 0; var colour = Vector3.Zero; Add(s, i, c.First, 1 - mix, c.Shade, ref colour, ref known); if (c.Second >= 0) Add(s, i, c.Second, mix, c.SecondShade, ref colour, ref known);
            if (known > .01f) s.Tint[i] = Vector3.Clamp(colour / known * new Vector3(p.Shade & 255, p.Shade >> 8 & 255, p.Shade >> 16 & 255) / 128, Vector3.Zero, Vector3.One);
        }
        if (lawnCoats.Count > 0) Rims(s);
    }
    /// <summary>Round a lawn that lies high over the ground its rim counts as being as high as itself, and bare. Otherwise the land between two points would fall from one to the other, and plants stand in the air.</summary>
    void Rims(MeadowSheet s)
    {
        int w = s.Wide; for (int z = 1; z < w - 1; z++) for (int x = 1; x < w - 1; x++) { int i = z * w + x; if (Lawn(i)) continue; float y = float.MinValue; for (int k = -w; k <= w; k += w) for (int n = -1; n < 2; n++) if (Lawn(i + k + n)) y = MathF.Max(y, s.Y[i + k + n]); if (y == float.MinValue || MathF.Abs(y - s.Y[i]) < .6f) continue; s.Blur[i] = y; s.Wet[i] = 2; }
        for (int i = 0; i < s.All; i++) if (s.Wet[i] == 2) { s.Y[i] = s.Blur[i]; s.Coat[i] = -1; s.Hard[i] = 1; s.Counts[i] = 0; s.Thick[i] = s.Sand[i] = s.Snow[i] = s.Earth[i] = 0; s.Up[i] = 1; s.Tint[i] = new(-1); }
        bool Lawn(int i) => s.Coat[i] >= 0 && coatList[s.Coat[i]].Lawn;
    }
    void Add(MeadowSheet s, int i, int paint, float w, Vector3 shade, ref Vector3 colour, ref float known)
    {
        if (w < .004f) return; var p = Seen(paint); if (p.Colour.X >= 0) { colour += w * p.Colour * shade; known += w; }
        switch (p.Word) { case GroundWord.Hard or GroundWord.Water: s.Hard[i] += w; break; case GroundWord.Sand: s.Sand[i] += w; break; case GroundWord.Snow: s.Snow[i] += w; break; case GroundWord.Leaves or GroundWord.Soil: s.Earth[i] += w; break; }
    }
    bool Watery(in GroundSpot s) => s.Coat >= 0 && coatList[s.Coat].Water;
    /// <summary>Finds what lies under sheets of water.</summary>
    void Flood(MeadowSheet s)
    {
        int wide = s.Wide, ox = s.X, oz = s.Z; foreach (var w in water)
        {
            if (w.Low.X > ox + wide || w.High.X < ox || w.Low.Z > oz + wide || w.High.Z < oz) continue; long work = 0;
            for (int t = w.From; t + 2 < w.From + w.Count; t += 3)
            {
                var a = desk.Water[t]; var b = desk.Water[t + 1]; var c = desk.Water[t + 2]; float d = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z); if (MathF.Abs(d) < 1e-6f) continue; var n = Vector3.Cross(b - a, c - a); if (MathF.Abs(n.Y) < .3f * n.Length()) continue;
                int x0 = Math.Max(0, (int)MathF.Ceiling(MathF.Min(a.X, MathF.Min(b.X, c.X)) - ox)), x1 = Math.Min(wide - 1, (int)MathF.Floor(MathF.Max(a.X, MathF.Max(b.X, c.X)) - ox)), z0 = Math.Max(0, (int)MathF.Ceiling(MathF.Min(a.Z, MathF.Min(b.Z, c.Z)) - oz)), z1 = Math.Min(wide - 1, (int)MathF.Floor(MathF.Max(a.Z, MathF.Max(b.Z, c.Z)) - oz)); if (x1 < x0 || z1 < z0) continue; if ((work += (x1 - x0 + 1) * (z1 - z0 + 1)) > 300L * s.All) break;
                for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) { float px = ox + x, pz = oz + z, u = ((b.Z - c.Z) * (px - c.X) + (c.X - b.X) * (pz - c.Z)) / d, v = ((c.Z - a.Z) * (px - c.X) + (a.X - c.X) * (pz - c.Z)) / d, q = 1 - u - v; if (u >= -.001f && v >= -.001f && q >= -.001f && u * a.Y + v * b.Y + q * c.Y > s.Y[z * wide + x] - .05f) s.Wet[z * wide + x] = 1; }
            }
        }
    }
    readonly List<int> paintsHere = new(); bool[] paintSeen = []; Use[] judged = [];
    /// <summary>
    /// How far grass belongs on each point, by what it is made of. Where FFXIV's artists planted, they also showed what stays bare: a texture that holds far fewer plants than the ground around it is a path there, whatever its name.
    /// Out of reach of their plants, the texture's standing in the whole zone counts. Earth nobody told anything about grows half as thick where there is grass near by.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Belong(MeadowSheet s, bool plants)
    {
        Array.Clear(s.Fit); if (judged.Length < useList.Count) Array.Resize(ref judged, useList.Count + 64); if (paintSeen.Length < paintList.Count) paintSeen = new bool[paintList.Count + 64]; Array.Clear(paintSeen); paintsHere.Clear(); bool open = false; int last = -1; for (int i = 0; i < s.All; i++)
        {
            int k = s.Coat[i]; if (k < 0 || k == last) continue; last = k; var c = coatList[k]; if (!paintSeen[c.First]) { paintSeen[c.First] = true; paintsHere.Add(c.First); } if (c.Second >= 0 && !paintSeen[c.Second]) { paintSeen[c.Second] = true; paintsHere.Add(c.Second); }
            open |= (judged[c.FirstUse] = Judged(c.FirstUse)).Open; if (c.SecondUse >= 0) open |= (judged[c.SecondUse] = Judged(c.SecondUse)).Open;
        }
        if (open)
        {
            for (int i = 0; i < s.All; i++) { s.A[i] = s.Counts[i]; int v = 0; if (s.Counts[i] != 0) { var c = coatList[s.Coat[i]]; int m = (int)(s.Mix[i] * 256 + .5f); if (Green(judged[c.FirstUse])) v += 256 - m; if (c.SecondUse >= 0 && Green(judged[c.SecondUse])) v += m; } s.G[i] = v; }
            s.Box(s.A, s.A, Nearby); s.Box(s.G, s.G, Nearby);
        }
        if (plants) { for (int i = 0; i < s.All; i++) { s.A[i] = s.Counts[i]; s.B[i] = s.Counts[i] * s.Roots[i]; } s.Box(s.A, s.A, Nearby); s.Box(s.B, s.B, Nearby); }
        foreach (int paint in paintsHere)
        {
            float most = Most(paintList[paint].Word); if (most == 0) continue; if (plants) { for (int i = 0; i < s.All; i++) { int p = s.Counts[i] == 0 ? 0 : Part(i, paint); s.C[i] = p; s.D[i] = p * s.Roots[i]; } s.Box(s.C, s.C, Nearby); s.Box(s.D, s.D, Nearby); }
            for (int i = 0; i < s.All; i++)
            {
                if (s.Coat[i] < 0) continue; int part = Part(i, paint); if (part < 2) continue; var c = coatList[s.Coat[i]]; var use = judged[c.First == paint ? c.FirstUse : c.SecondUse]; float zone = use.Elsewhere + (use.Grass - use.Elsewhere) * s.Tended[i]; if (use.Weak && (s.Steps[i] & 15) == 2) zone = MathF.Max(zone, .85f); else if (use.Open && s.A[i] > 0) zone += .36f * Smooth(.04f, .2f, s.G[i] / (256f * s.A[i]));
                float belongs = zone; if (plants && s.A[i] > 0) { float all = (float)s.B[i] / s.A[i], due = s.C[i] / 256f * all, sure = Math.Clamp((all - .03f) / .1f, 0, 1) * Math.Clamp(due / 6, 0, 1); if (sure > 0) { float share = due < .1f ? 0 : s.D[i] / 256f / due, good = MathF.Max(Smooth(.7f, .95f, share) * use.Grass, Smooth(.15f, .4f, share) * Beside(s.Thick[i], all)) * most; belongs += (good - zone) * sure; } }
                s.Fit[i] += part / 256f * belongs;
            }
        }
        int Part(int i, int paint) { int k = s.Coat[i]; var c = coatList[k]; int m = (int)(s.Mix[i] * 256 + .5f); return (c.First == paint ? 256 - m : 0) + (c.Second == paint ? m : 0); }
        static bool Green(Use u) => u.Grass > .7f;
    }
    /// <summary>Some paths are overgrown along their edges. On such ground only the spots count where FFXIV's plants stand about as close as they do around it; a stray one is not enough.</summary>
    static float Beside(float here, float all) => Smooth(.25f, .6f, here / MathF.Max(all, .3f));
    /// <summary>How thick the meadow stands, before its edges are softened: full wherever grass belongs or FFXIV's own plants stand, half on bare earth, nothing on paths. Weight: how far it may reach there at all.</summary>
    void Cover(MeadowSheet s)
    {
        for (int i = 0; i < s.All; i++)
        {
            if (float.IsNaN(s.Y[i]) || s.Wet[i] != 0) { s.Cover[i] = s.Weight[i] = 0; if (s.Wet[i] == 1) s.Sand[i] = MathF.Max(s.Sand[i], .7f); continue; }
            // A plant that stands right here counts on any ground.
            float f = s.Fit[i], t = s.Thick[i], own = Smooth(.04f, .22f, t), bare = Math.Clamp(MathF.Max(s.Hard[i] + .6f * s.Sand[i] * (1 - Smooth(.2f, .6f, t)), Smooth(.5f, .85f, 1 - f)), 0, 1); bool here = s.Roots[i] > 0;
            s.Cover[i] = MathF.Max(own * (1 - bare * (here ? .5f : 1)), f < .5f ? .5f * Smooth(.3f, .42f, f) : .5f + .5f * Smooth(.52f, .64f, f)) * Flat(s.Up[i]); s.Weight[i] = MathF.Max(Smooth(.22f, .38f, f), here ? .6f : 0);
        }
        // Patches too small to be meant, among bare ground and with no more than a stray plant: gone, unless they are plainly green: a flower bed is small as well. On models they have to be broad enough to be a bed and not a garland. Looks three yalms to each side, no further, so that neighbours agree.
        for (int i = 0; i < s.All; i++) s.C[i] = s.Cover[i] > .2f ? 1 : 0; s.Box(s.C, s.C, 3); s.Box(s.Roots, s.D, 3); for (int i = 0; i < s.All; i++) if (s.C[i] < (s.Fit[i] <= .8f ? 17 : coatList[s.Coat[i]].Lawn ? 12 : 6) && s.D[i] < 4) s.Cover[i] = 0;
    }
    /// <summary>The colour of the grassy ground round each point, for its kind. Bare spots hardly count, so a path doesn't change what grows beside it.</summary>
    void Colours(MeadowSheet s)
    {
        for (int i = 0; i < s.All; i++) { var t = s.Tint[i]; if (t.X < 0) { s.A[i] = s.B[i] = s.C[i] = s.D[i] = 0; continue; } int w = (int)(Math.Clamp(s.Fit[i], 0, 1) * 250) + 5; s.A[i] = w; s.B[i] = w * (int)(t.X * 4095 + .5f); s.C[i] = w * (int)(t.Y * 4095 + .5f); s.D[i] = w * (int)(t.Z * 4095 + .5f); }
        const int reach = 7; s.Box(s.A, s.A, reach); s.Box(s.B, s.B, reach); s.Box(s.C, s.C, reach); s.Box(s.D, s.D, reach);
    }
    static Vector3 Around(MeadowSheet s, int i) => s.A[i] == 0 ? new(-1) : new Vector3(s.B[i], s.C[i], s.D[i]) / (4095f * s.A[i]);
    static float Lowest(MeadowSheet s, out float high) { float low = float.MaxValue; high = float.MinValue; for (int z = MeadowSheet.Margin; z < MeadowSheet.Margin + s.Inner; z++) for (int x = MeadowSheet.Margin; x < MeadowSheet.Margin + s.Inner; x++) { float v = s.Y[z * s.Wide + x]; if (v < low) low = v; if (v > high) high = v; } if (low > high) low = high = 0; return low; }
    /// <summary>What grows here, by the colour of the ground round it as it shows on screen, and by sand, snow and earth in it.</summary>
    MeadowKind KindOf(Vector3 light, float sand, float snow, float earth)
    {
        if (snow > .35f) return MeadowKind.Snow; if (sand > .2f) return MeadowKind.Shore; if (light.X < 0) return forest ? MeadowKind.Forest : MeadowKind.Lush; float r = GroundColour.Screen(light.X), g = GroundColour.Screen(light.Y), b = GroundColour.Screen(light.Z), bright = (r + g + b) / 3, most = MathF.Max(r, MathF.Max(g, b)), least = MathF.Min(r, MathF.Min(g, b)), strong = most < .01f ? 0 : (most - least) / most;
        if (bright > .7f && strong < .15f) return MeadowKind.Snow; if (b > g * 1.08f && strong > .12f || b > r * 1.25f && g > r * 1.2f) return MeadowKind.Strange; if (forest || bright < .165f || bright < .21f && r > g * 1.02f || earth > .6f && r > g * 1.3f) return MeadowKind.Forest; if (g >= r * .95f) return MeadowKind.Lush; return strong < .4f && bright < .32f ? MeadowKind.Moor : MeadowKind.Dry;
    }
    MeadowPlant[] Own(MeadowSheet s, int tx, int tz)
    {
        if (grass is null) return []; float x0 = tx * MeadowTile.Size, z0 = tz * MeadowTile.Size; var l = new List<MeadowPlant>();
        for (int n = 0; n < grass.Cells.Length; n++) { var c = grass.Cells[n].Centre; if (MathF.Abs(c.X - x0 - 16) > 16 + GrassCell.Reach || MathF.Abs(c.Z - z0 - 16) > 16 + GrassCell.Reach) continue; foreach (var g in PointsOf(n)) { float x = g.Root.X - x0, z = g.Root.Z - z0; if (x < 0 || z < 0 || x >= MeadowTile.Size || z >= MeadowTile.Size) continue; var t = s.Tint[(int)MathF.Round(g.Root.Z - s.Z) * s.Wide + (int)MathF.Round(g.Root.X - s.X)]; l.Add(new(g.Root, g.Turn, new(g.Width, g.Height), g.Plant, t.X < 0 ? 0 : GroundColour.Pack(t))); } }
        return [.. l];
    }
}
