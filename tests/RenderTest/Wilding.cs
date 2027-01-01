using System.Numerics; using Kithlight.Core; using Kithlight.Render; using Country = Land;
/// <summary>Thickets as a part of the land: the meadow's own grass grown tall, with a kind's plants among it. Made-up land only.</summary>
static unsafe partial class Program
{
    /// <summary>A thicket as the live game hands it over when it knows the land from files.</summary>
    static ThicketDraw Grown(Land l, ThicketKind kind, float x, float z, float radius, uint seed = 7996, bool barren = false) { var t = new Thicket($"w{kind}_{seed}", 1, Home.X + x, Home.Z + z, radius, kind, seed); var land = MeadowPatch.Under(l, t, barren); return new ThicketDraw { Shape = t, Land = land, Ground = land.Heights(t, out int side), Side = side, Alpha = 1 }; }
    static void Wilding(WorldRenderer r)
    {
        if (r.Meadow is null || r.Thickets is not { } grow) { Ok(false, "a meadow and thickets can be drawn: " + r.MeadowTrouble + r.ThicketTrouble); return; } const int w = 1600, h = 720; var kinds = Enum.GetValues<ThicketKind>(); try
        {
            foreach (var (name, hour) in new[] { ("day", 12f), ("dusk", 19), ("night", 0) })
            {   // Beside the meadow, as a player comes upon it
                var l = Ground(hour); var g = new Glade(l, On(3, 10, 3.0f), On(-2.5f, -6, .7f), w, h); var f = g.Frame(); f.Thickets.Add(Grown(l, ThicketKind.LanternGrass, -4, -4, 8.5f)); Stand(f, l, 8, -2.2f, 4.6f, .5f); var px = Graze(r, g, f); Save($"wild-lantern-{name}.png", px, w); Ok(r.ThicketTrouble is null && grow.Plants > 50 && grow.Triangles < 60_000 && f.Thickets[0].Land is { Barren: false }, $"a thicket by {name}: {grow.Plants:N0} plants of its own in {grow.Triangles:N0} triangles beside {r.Meadow.Plants:N0} of the meadow in {r.Meadow.Triangles:N0}{r.ThicketTrouble}");
                if (name == "dusk") continue; foreach (var k in kinds) { if (k == ThicketKind.LanternGrass) continue; f = g.Frame(); f.Thickets.Add(Grown(l, k, -4, -4, 8.5f, 7996 + (uint)k * 31)); Stand(f, l, 8, -2.2f, 4.6f, .5f); Save($"wild-kind-{name}-{(int)k}-{k}.png", Graze(r, g, f), w); }
            }
            foreach (var (name, hour) in new[] { ("day", 12f), ("night", 0) })
            {   // From eighty yalms: can it be found?
                var l = Ground(hour); var g = new Glade(l, On(4, 24, 3.2f), On(-4, -40, 0), w, h); var f = g.Frame(); f.Thickets.Add(Grown(l, ThicketKind.LanternGrass, 2, -54, 10)); f.Thickets.Add(Grown(l, ThicketKind.CrystalScrub, 26, -52, 9, 5511)); f.Thickets.Add(Grown(l, ThicketKind.Reeds, -46, -46, 9, 9127)); f.Thickets.Add(Grown(l, ThicketKind.EmberBrush, 10, -2, 8, 3313)); Save($"wild-far-{name}.png", Graze(r, g, f), w);
            }
            { var l = Ground(); var g = new Glade(l, On(-9, 3, 5.5f), On(2, -12, 0), w, h); var f = g.Frame(); f.Thickets.Add(Grown(l, ThicketKind.GlowFern, 3, Country.Road(3) + 2, 10, 4177)); Save("wild-road.png", Graze(r, g, f), w); }
            { var l = Ground(); var g = new Glade(l, On(1.2f, 4.6f, 1.5f), On(-3, -3, .7f), w, h); var f = g.Frame(); f.Thickets.Add(Grown(l, ThicketKind.LanternGrass, -4, -4, 8.5f)); Save("wild-close.png", Graze(r, g, f), w); }
            foreach (float hour in new[] { 12f, 0 }) { var l = new Land(null, hour) { Home = Home, Sand = true }; var g = new Glade(l, On(3, 10, 3.0f), On(-2.5f, -6, .7f), w, h); var f = g.Frame(); f.Thickets.Add(Grown(l, ThicketKind.EmberBrush, -4, -4, 8.5f, 7996, true)); Stand(f, l, 8, -2.2f, 4.6f, .5f); MeadowPainter.Source = l; r.Ready(f); var z = g.Depth(); var pic = g.Picture(); rig.Draw(r, pic, z, new(w, h), true, g.Cam.VP, g.Cam.Eye, f); Save($"wild-sand-{(hour == 0 ? "night" : "day")}.png", rig.Read(pic), w); Free((nint)pic, (nint)z); }
            foreach (var k in new[] { ThicketKind.LanternGrass, ThicketKind.SeaHolly, ThicketKind.CrystalScrub }) Faces(r, k);
            {   // The same with the meadow switched off: then it brings its own
                var l = Ground(); var g = new Glade(l, On(3, 10, 3.0f), On(-2.5f, -6, .7f), w, h); var f = g.Frame(); f.Thickets.Add(Grown(l, ThicketKind.LanternGrass, -4, -4, 8.5f)); MeadowPainter.Enabled = false; var px = Graze(r, g, f, frames: 2); MeadowPainter.Enabled = true; Save("wild-alone.png", px, w); Ok(grow.Plants > 2000, $"without a meadow it brings its own grass: {grow.Plants:N0} plants");
                MeadowPainter.Source = l; f.Thickets[0] = f.Thickets[0] with { Height = .3f, From = Home + On(-4, -4, 0) }; Stand(f, l, 8, -5.4f, -2.6f, .6f); Stand(f, l, 5, -2.8f, -5.6f, -2.4f); Save("wild-battle.png", Graze(r, g, f), w);
            }
        }
        finally { MeadowPainter.Source = null; MeadowPainter.Enabled = true; }
    }
}
