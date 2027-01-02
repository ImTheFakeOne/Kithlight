using System.Numerics; using System.Runtime.InteropServices; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

// The plants once more, for drawing inside the scene: with their own movement in a second target (SceneShaders). Made only when somebody wants it, on a worker thread.
sealed unsafe partial class MeadowPainter
{
    ID3D11VertexShader* stirVs; ID3D11PixelShader* stirPs; /// <summary>Set while drawing inside the scene.</summary>
    internal bool Stirs; internal bool CanStir => stirPs != null;
    /// <summary>Slow, throws on failure.</summary>
    internal void MakeStirs() { if (CanStir) return; FreeStirs(); string code = SceneShaders.Stirred(MeadowShaders.Plant, SceneShaders.MeadowShade); var b = Gpu.Compile(code, "VS", "vs_5_0"); try { stirVs = Vs(b); } finally { Gpu.Free(ref b); } stirPs = Ps(code); }
    void FreeStirs() { Gpu.Free(ref stirPs); Gpu.Free(ref stirVs); }
}
sealed unsafe partial class ThicketPainter
{
    ID3D11VertexShader* stirVs; ID3D11PixelShader* stirPs; internal bool Stirs; internal bool CanStir => stirPs != null;
    internal void MakeStirs() { if (CanStir) return; FreeStirs(); string code = SceneShaders.Stirred(ThicketShaders.Plant, SceneShaders.ThicketShade); var b = Gpu.Compile(code, "VS", "vs_5_0"); try { ID3D11VertexShader* s = null; Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreateVertexShader"); stirVs = s; } finally { Gpu.Free(ref b); } stirPs = Ps(code); }
    void FreeStirs() { Gpu.Free(ref stirPs); Gpu.Free(ref stirVs); }
}
sealed unsafe partial class SkinPainter
{
    ID3D11VertexShader* stirBodyVs, stirHairVs; ID3D11PixelShader* stirBodyPs, stirHairPs; internal bool Stirs; internal bool CanStir => stirHairPs != null; /// <summary>Set while a frame is worked out that is drawn inside the scene: then the parts of the last one go along.</summary>
    internal bool Follows;
    internal void MakeStirs()
    {
        if (CanStir) return; FreeStirs(); string code = SceneShaders.StirredSkin(SkinShaders.Body); ID3D11VertexShader* V(string? def) { var b = Gpu.Compile(code, "VS", "vs_5_0", def); try { ID3D11VertexShader* s = null; Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreateVertexShader"); return s; } finally { Gpu.Free(ref b); } } ID3D11PixelShader* P(string? def) { var b = Gpu.Compile(code, "PS", "ps_5_0", def); try { ID3D11PixelShader* s = null; Gpu.Check(dev->CreatePixelShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreatePixelShader"); return s; } finally { Gpu.Free(ref b); } } stirBodyVs = V(null); stirHairVs = V("HAIR"); stirBodyPs = P(null); stirHairPs = P("HAIR");
    }
    void FreeStirs() { Gpu.Free(ref stirHairPs); Gpu.Free(ref stirBodyPs); Gpu.Free(ref stirHairVs); Gpu.Free(ref stirBodyVs); }

    // Where everybody's parts were in the last picture drawn inside the scene, and are in this one.
    readonly record struct Trail(object Mesh, float Seed, Vector3 Centre, int At); List<Trail> wasKith = new(), isKith = new(); Matrix4x4[] wasParts = [], isParts = []; float wasTime = float.NaN, isTime = float.NaN;
    /// <summary>Keeps the parts of this frame for the next one. False when there is no last one, or it is too long ago to have to do with this.</summary>
    bool PartsBefore(WorldFrame f)
    {
        if (f.Time != isTime) { (wasKith, isKith) = (isKith, wasKith); (wasParts, isParts) = (isParts, wasParts); wasTime = isTime; isTime = f.Time; isKith.Clear(); foreach (ref var k in CollectionsMarshal.AsSpan(f.Kith)) if (k.Mesh is { } m && k.PartsAt >= 0 && k.PartsAt + m.Parts.Length <= f.PartCount) isKith.Add(new(m, k.Seed, k.Centre, k.PartsAt)); if (isParts.Length < f.PartCount) isParts = new Matrix4x4[Math.Max(f.PartCount, 1024)]; f.Parts.AsSpan(0, f.PartCount).CopyTo(isParts); }
        else if (f.Time == isTime) { /* the same frame drawn once more: nobody has moved */ wasKith.Clear(); wasKith.AddRange(isKith); if (wasParts.Length < isParts.Length) wasParts = new Matrix4x4[isParts.Length]; isParts.AsSpan().CopyTo(wasParts); wasTime = isTime; }
        float past = isTime - wasTime; return wasKith.Count > 0 && past is >= 0 and < .25f;
    }
    /// <summary>Who this was in the last picture: the same kind with the same seed, close by. -1: nobody.</summary>
    int Where(in KithDraw k) { float by = 4; int best = -1; foreach (ref var t in CollectionsMarshal.AsSpan(wasKith)) if (ReferenceEquals(t.Mesh, k.Mesh) && t.Seed == k.Seed && Vector3.DistanceSquared(t.Centre, k.Centre) is var d && d < by) { by = d; best = t.At; } return best; }
}
