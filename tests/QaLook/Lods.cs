using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models;
static class Lods
{
    // How much surface each part keeps from the finest level to the others; a healthy level keeps nearly all of it
    public static void Run()
    {
        foreach (var s in GameData.AllSpecies)
        {
            var m = KithModels.Get(s.No); if (m.Skin is not { } k) continue; var all = new float[3][]; var low = new float[3]; var tot = new float[3];
            for (int q = 0; q < k.Levels.Length; q++) { var l = k.Levels[q]; var a = all[q] = new float[m.Parts.Length]; low[q] = l.V.Min(v => v.P.Y); for (int i = 0; i < l.I.Length; i += 3) { var x = l.V[l.I[i]]; float ar = Vector3.Cross(l.V[l.I[i + 1]].P - x.P, l.V[l.I[i + 2]].P - x.P).Length() / 2; int best = 0; for (int j = 1; j < 4; j++) if ((x.W >> j * 8 & 255) > (x.W >> best * 8 & 255)) best = j; a[x.J >> best * 8 & 255] += ar; tot[q] += ar; } }
            var lost = Enumerable.Range(0, m.Parts.Length).Where(p => all[0][p] > tot[0] * .004f && all[2][p] < all[0][p] * .35f).ToList(); string note = lost.Count > 0 || tot[2] < tot[0] * .7f ? "  <--" : ""; Console.WriteLine($"{s.No,3} {s.Name,-13} surface kept: middle {tot[1] / tot[0]:P0}, far {tot[2] / tot[0]:P0}; parts that lost two thirds or more when far: {lost.Count} {string.Join(",", lost.Take(8).Select(p => m.Names.Length > p ? m.Names[p] : p.ToString()))}{note}");
        }
    }
}
