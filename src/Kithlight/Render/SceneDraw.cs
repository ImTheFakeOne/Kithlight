using System.Numerics; using System.Runtime.InteropServices; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

/// <summary>What is known of the scene when ours is drawn inside it. Exposure: what its linear light has to be multiplied by to look as it will. Nudge: this picture's, -1 to 1 across the screen; it is in the camera already. Was: the last picture's camera without its nudge (with it, if MotionNudged), for places relative to the eye as it is now. Motion: see SceneLaw.</summary>
public readonly record struct SceneHow(float Exposure, Vector2 Nudge, Matrix4x4 Was, float TimeWas, Vector4 Motion, bool MotionNudged);

// Drawing inside the scene: onto its lit picture, before its upscaler, with the nudged camera. Ours is made as ever, in our own picture with four samples a pixel, and laid over the lit one as linear light.
// Then the scene's depth, and where it can be written its movement, become ours wherever we cover half a pixel, and FFXIV's fog, glass, upscaler, bloom and tone mapping take ours for its own.
public sealed unsafe partial class WorldRenderer
{
    SceneHow? inside; ID3D11PixelShader* deepPs, stillPs; ID3D11DepthStencilState* deepNear, deepFar; ID3D11BlendState* two; ID3D11Texture2D* stir; ID3D11RenderTargetView* stirR; ID3D11ShaderResourceView* stirV; void* deepOf, motionOf; ID3D11DepthStencilView* deepV; ID3D11RenderTargetView* motionV; volatile bool sceneReady;
    /// <summary>MakeScene has been through.</summary>
    public bool SceneReady => sceneReady; /// <summary>Who measures the scene. May be null.</summary>
    internal SceneProof? Proof; /// <summary>The last DrawInside also wrote movement.</summary>
    public bool Moved { get; private set; }

    /// <summary>Compiles what only drawing inside the scene needs. Slow: for a worker thread, while others may draw the usual way. Throws on failure.</summary>
    public void MakeScene()
    {
        if (sceneReady) return; meadow?.MakeStirs(); grow?.MakeStirs(); skin?.MakeStirs(); FreeInside(); /* of a try that failed */ deepPs = Ps(SceneShaders.Deep); stillPs = Ps(SceneShaders.Deep, "STILL"); deepNear = DepthState(true, true, D3D11_COMPARISON_FUNC.D3D11_COMPARISON_GREATER_EQUAL); deepFar = DepthState(true, true, D3D11_COMPARISON_FUNC.D3D11_COMPARISON_LESS_EQUAL); two = Blend(false, 3);
        foreach (var m in typeof(SceneProof).GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)) if (!m.ContainsGenericParameters && !m.IsAbstract) System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(m.MethodHandle); sceneReady = true;
    }
    /// <summary>
    /// Draws everything of ours onto the lit scene. lit: the view of it that is bound. viewProj: the scene's own camera with the nudge in it, eye its place. motion: the game's picture of movement, or null to leave that alone.
    /// The same rules as for Draw: nothing of the game's state is changed afterwards, and when it returns false nothing was drawn.
    /// </summary>
    public bool DrawInside(ID3D11DeviceContext* c, ID3D11RenderTargetView* lit, ID3D11Texture2D* depth, ID3D11Texture2D* motion, Vector2 sceneSize, bool reversedZ, in Matrix4x4 viewProj, Vector3 eye, WorldFrame f, in SceneHow how)
    {
        Problem = null; Moved = false; if (dev == null || c == null || lit == null || depth == null || !sceneReady) { Problem = "Nothing to draw on"; return false; } if (f.Empty && !(MeadowPainter.Wanted && MeadowTrouble is null)) { grow?.Idle(); return true; } ticks++; bool taken = false; try
        {
            Look(lit, out uint tw, out uint th, out _); var z = FindDepth(depth, c, ref sceneSize); uint w = (uint)sceneSize.X, h = (uint)sceneSize.Y; if (w > tw || h > th) { Problem = $"The lit picture is smaller than the scene ({tw}x{th} for {w}x{h})"; return false; } var into = Deepen(depth); var moves = motion == null ? null : Moving(motion, depth);
            within = true; aimed = false; if (skin != null) skin.Follows = true; inside = how with { Exposure = float.IsFinite(how.Exposure) ? Math.Clamp(how.Exposure, 1e-6f, 1e6f) : 1 }; Fill(c, w, h, true, true, sceneSize, reversedZ, viewProj, eye, f, out var rect); if (count + (skin?.Shown ?? 0) + f.Shadows.Count + f.Rings.Count + f.Motes.Count + (grow?.Shown ?? 0) + (meadow?.Shown ?? 0) == 0) return true;
            bool any = rect.right > rect.left && rect.bottom > rect.top; if (any) { Room(tw, th); StirRoom(); } saved!.Take(c); taken = true; Aim(c); CopyDepth(c, depth); Proof?.Expect(c, Constants, z); Paint(c, lit, overColour, z, w, h, rect);
            if (any)
            {   // Ours becomes part of the scene's depth. Nothing of the game's may be bound for reading while it is written.
                Views(c, null, null, null); c->OMSetRenderTargets(moves == null ? 0u : 1u, &moves, into); var v = stackalloc ID3D11ShaderResourceView*[3]; v[0] = oursV; v[1] = oursZV; v[2] = stirV; c->PSSetShaderResources(1, 3, v); Scissor(c, rect); c->IASetInputLayout(null); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->VSSetShader(wholeVs, null, 0); c->PSSetShader(moves == null ? stillPs : deepPs, null, 0); c->RSSetState(flat); c->OMSetBlendState(two, null, ~0u); c->OMSetDepthStencilState(reversedZ ? deepNear : deepFar, 0); c->Draw(3, 0); v[0] = v[1] = v[2] = null; c->PSSetShaderResources(1, 3, v); c->OMSetRenderTargets(0, null, null); Moved = moves != null;
            }
            return true;
        }
        catch (Exception e) { Problem = e.Message; return false; } finally { inside = null; if (meadow != null) meadow.Stirs = false; if (grow != null) grow.Stirs = false; if (skin != null) skin.Stirs = skin.Follows = false; if (taken) saved!.Restore(c); }
    }
    void Aim(ID3D11DeviceContext* c) => aimed = Exact is { } x && x.Aim(c, MemoryMarshal.Cast<FrameData, Vector4>(new ReadOnlySpan<FrameData>(ref given)));
    /// <summary>Plants and sculpted kith write their own movement beside their colour. Whatever else there is has none, and leaves what is below it.</summary>
    void Stirring(ID3D11DeviceContext* c, bool on, bool first = true)
    {
        if (inside is null) return; var t = stackalloc ID3D11RenderTargetView*[2]; t[0] = oursR; t[1] = stirR; if (on && first) { var clear = stackalloc float[4]; c->ClearRenderTargetView(stirR, clear); } c->OMSetRenderTargets(on ? 2u : 1u, t, oursD); if (meadow != null) meadow.Stirs = on && meadow.CanStir; if (grow != null) grow.Stirs = on && grow.CanStir; if (skin != null) skin.Stirs = on && skin.CanStir;
    }
    void StirRoom() { if (stirV != null) return; FreeStir(); const DXGI_FORMAT F = DXGI_FORMAT.DXGI_FORMAT_R16G16_FLOAT; stir = Gpu.Texture(dev, ow, oh, F, Gpu.Target | Gpu.Shader, 4); stirR = Gpu.TargetView(dev, stir, F, true); stirV = Gpu.View(dev, stir, F, true); }
    void FreeStir() { Gpu.Free(ref stirV); Gpu.Free(ref stirR); Gpu.Free(ref stir); }
    /// <summary>A view for writing the scene's depth. It is held, and so is the texture, until the next one comes or ReleaseTargets.</summary>
    ID3D11DepthStencilView* Deepen(ID3D11Texture2D* t)
    {
        if (deepOf == t && deepV != null) return deepV; Gpu.Free(ref deepV); deepOf = null; D3D11_TEXTURE2D_DESC d; t->GetDesc(&d); var f = d.Format switch { DXGI_FORMAT.DXGI_FORMAT_R24G8_TYPELESS or DXGI_FORMAT.DXGI_FORMAT_D24_UNORM_S8_UINT => DXGI_FORMAT.DXGI_FORMAT_D24_UNORM_S8_UINT, DXGI_FORMAT.DXGI_FORMAT_R32_TYPELESS or DXGI_FORMAT.DXGI_FORMAT_D32_FLOAT => DXGI_FORMAT.DXGI_FORMAT_D32_FLOAT, DXGI_FORMAT.DXGI_FORMAT_R32G8X24_TYPELESS or DXGI_FORMAT.DXGI_FORMAT_D32_FLOAT_S8X24_UINT => DXGI_FORMAT.DXGI_FORMAT_D32_FLOAT_S8X24_UINT, DXGI_FORMAT.DXGI_FORMAT_R16_TYPELESS or DXGI_FORMAT.DXGI_FORMAT_D16_UNORM => DXGI_FORMAT.DXGI_FORMAT_D16_UNORM, _ => throw new InvalidOperationException($"Can't write this depth ({d.Format})") };
        var v = new D3D11_DEPTH_STENCIL_VIEW_DESC { Format = f, ViewDimension = D3D11_DSV_DIMENSION.D3D11_DSV_DIMENSION_TEXTURE2D }; ID3D11DepthStencilView* z = null; Gpu.Check(dev->CreateDepthStencilView((ID3D11Resource*)t, &v, &z), "CreateDepthStencilView"); deepV = z; deepOf = t; return z;
    }
    /// <summary>A view for writing movement. Null when this picture isn't one that goes with the scene's depth.</summary>
    ID3D11RenderTargetView* Moving(ID3D11Texture2D* t, ID3D11Texture2D* depth)
    {
        if (motionOf == t && motionV != null) return motionV; Gpu.Free(ref motionV); motionOf = null; D3D11_TEXTURE2D_DESC d, z; t->GetDesc(&d); depth->GetDesc(&z); if (d.Width != z.Width || d.Height != z.Height || d.SampleDesc.Count != 1 || (d.BindFlags & Gpu.Target) == 0) return null;
        var f = d.Format switch { DXGI_FORMAT.DXGI_FORMAT_R16G16_TYPELESS => DXGI_FORMAT.DXGI_FORMAT_R16G16_FLOAT, DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_TYPELESS => DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_FLOAT, var x => x }; motionV = Gpu.TargetView(dev, t, f); motionOf = t; return motionV;
    }
    /// <summary>Lets go of what only drawing inside the scene needs, but for its shaders. Ours gets its usual depth again with the next picture.</summary>
    public void LeaveScene() { FreeScene(); FreeStir(); if (oursZV != null) FreeOurs(); }
    void FreeScene() { Gpu.Free(ref deepV); Gpu.Free(ref motionV); deepOf = motionOf = null; }
    void FreeInside() { sceneReady = false; Gpu.Free(ref deepPs); Gpu.Free(ref stillPs); Gpu.Free(ref deepNear); Gpu.Free(ref deepFar); Gpu.Free(ref two); }
}
