using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

// The plants once more, for drawing inside the scene: with their own movement in a second target (SceneShaders). Made only when somebody wants it, on a worker thread.
sealed unsafe partial class MeadowPainter
{
    ID3D11VertexShader* stirVs; ID3D11PixelShader* stirPs; /// <summary>Set while drawing inside the scene.</summary>
    internal bool Stirs; internal bool CanStir => stirPs != null;
    /// <summary>Slow, throws on failure.</summary>
    internal void MakeStirs() { if (CanStir) return; string code = SceneShaders.Stirred(MeadowShaders.Plant, SceneShaders.MeadowShade); var b = Gpu.Compile(code, "VS", "vs_5_0"); try { stirVs = Vs(b); } finally { Gpu.Free(ref b); } stirPs = Ps(code); }
    void FreeStirs() { Gpu.Free(ref stirPs); Gpu.Free(ref stirVs); }
}
sealed unsafe partial class ThicketPainter
{
    ID3D11VertexShader* stirVs; ID3D11PixelShader* stirPs; internal bool Stirs; internal bool CanStir => stirPs != null;
    internal void MakeStirs() { if (CanStir) return; string code = SceneShaders.Stirred(ThicketShaders.Plant, SceneShaders.ThicketShade); var b = Gpu.Compile(code, "VS", "vs_5_0"); try { ID3D11VertexShader* s = null; Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreateVertexShader"); stirVs = s; } finally { Gpu.Free(ref b); } stirPs = Ps(code); }
    void FreeStirs() { Gpu.Free(ref stirPs); Gpu.Free(ref stirVs); }
}
