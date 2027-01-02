using System.Numerics; using System.Runtime.InteropServices; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

/// <summary>
/// Brings SceneLaw what it wants to know: 144 spots of the lit picture after one of its passes, of the picture of movement, of what movement standing ground should have there, and of the finished picture, all of one frame.
/// The card picks them out into a tiny picture of our own, which is read some frames later without waiting. Everything happens between Saved.Take and Restore of whoever calls. One thread at a time.
/// </summary>
sealed unsafe class SceneProof : IDisposable
{
    const int Rows = 4, Ring = 4; const DXGI_FORMAT F = DXGI_FORMAT.DXGI_FORMAT_R32G32B32A32_FLOAT; struct Back { public ID3D11Texture2D* T; public bool Out; public int Pass, Passes; public bool Lit, Moves, Shown; public Vector2 Nudges; }
    ID3D11Device* dev; ID3D11VertexShader* vs; ID3D11PixelShader* spotPs, expectPs; ID3D11RasterizerState* flat; ID3D11DepthStencilState* off; ID3D11Texture2D* got; ID3D11RenderTargetView* gotR; Feed part = new(16); readonly Back[] back = new Back[Ring]; int next, oldest; Back now; bool open;
    public readonly SceneLaw Law = new(); /// <summary>Why it stopped. Null while all is well.</summary>
    public string? Trouble { get; private set; } /// <summary>This frame is being asked about.</summary>
    public bool Open => open && Trouble is null; /// <summary>How the nudge has changed since the last picture (then minus now). Set before Close.</summary>
    public Vector2 Nudges; public int Reads { get; private set; }

    /// <summary>Slow, safe on a worker thread, throws on failure.</summary>
    public SceneProof(ID3D11Device* device)
    {
        dev = device; dev->AddRef(); try
        {
            var b = Gpu.Compile(Shaders.Whole, "VS", "vs_5_0"); try { ID3D11VertexShader* s = null; Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreateVertexShader"); vs = s; } finally { Gpu.Free(ref b); } spotPs = Ps(null); expectPs = Ps("EXPECT");
            var r = new D3D11_RASTERIZER_DESC { FillMode = D3D11_FILL_MODE.D3D11_FILL_SOLID, CullMode = D3D11_CULL_MODE.D3D11_CULL_NONE, DepthClipEnable = true }; ID3D11RasterizerState* rs = null; Gpu.Check(dev->CreateRasterizerState(&r, &rs), "CreateRasterizerState"); flat = rs; var z = new D3D11_DEPTH_STENCIL_DESC { DepthFunc = D3D11_COMPARISON_FUNC.D3D11_COMPARISON_ALWAYS }; z.FrontFace = z.BackFace = new() { StencilFailOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilDepthFailOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilPassOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilFunc = D3D11_COMPARISON_FUNC.D3D11_COMPARISON_ALWAYS }; ID3D11DepthStencilState* zs = null; Gpu.Check(dev->CreateDepthStencilState(&z, &zs), "CreateDepthStencilState"); off = zs;
            got = Gpu.Texture(dev, SceneLaw.Spots, Rows, F, Gpu.Target); gotR = Gpu.TargetView(dev, got, F); var d = new D3D11_TEXTURE2D_DESC { Width = SceneLaw.Spots, Height = Rows, MipLevels = 1, ArraySize = 1, Format = F, SampleDesc = new() { Count = 1 }, Usage = D3D11_USAGE.D3D11_USAGE_STAGING, CPUAccessFlags = 0x20000 }; for (int i = 0; i < Ring; i++) { ID3D11Texture2D* t = null; Gpu.Check(dev->CreateTexture2D(&d, null, &t), "CreateTexture2D"); back[i].T = t; }
        }
        catch { Dispose(); throw; }
    }
    ID3D11PixelShader* Ps(string? def) { var b = Gpu.Compile(SceneShaders.Spots, "PS", "ps_5_0", def); try { ID3D11PixelShader* s = null; Gpu.Check(dev->CreatePixelShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreatePixelShader"); return s; } finally { Gpu.Free(ref b); } }

    /// <summary>A new frame begins. ask: whether to look at this one, should there be room to remember it.</summary>
    public void Begin(ID3D11DeviceContext* c, bool ask) { open = expected = false; if (Trouble is not null) return; try { Read(c); } catch (Exception e) { Trouble = e.Message; } if (!ask || back[next].Out) return; now = new() { Pass = -1 }; open = true; }
    /// <summary>The lit picture as it stands after this pass, before ours is on it.</summary>
    public void Lit(ID3D11DeviceContext* c, ID3D11Texture2D* lit, Vector2 size, int pass) { if (Open && !now.Lit && Row(c, lit, size, 0)) { now.Lit = true; now.Pass = pass; } }
    /// <summary>The picture of movement, before we write to it.</summary>
    public void Moves(ID3D11DeviceContext* c, ID3D11Texture2D* motion, Vector2 size) { if (Open && !now.Moves) now.Moves = Row(c, motion, size, 1); }
    bool expected;
    /// <summary>What standing ground has there. frame: the constants of our shaders, with both cameras.</summary>
    public void Expect(ID3D11DeviceContext* c, ID3D11Buffer* frame, ID3D11ShaderResourceView* depth) { if (!Open || frame == null || depth == null) return; try { Draw(c, expectPs, depth, 0, frame, 2); expected = true; } catch (Exception e) { Trouble = e.Message; } }
    /// <summary>The finished picture, before the interface. That ends the asking for this frame.</summary>
    public void Shown(ID3D11DeviceContext* c, ID3D11Texture2D* picture, int passes)
    {
        if (!Open) return; D3D11_TEXTURE2D_DESC d; picture->GetDesc(&d); now.Shown = Row(c, picture, new(d.Width, d.Height), 3); now.Passes = passes; now.Moves &= expected; expected = false; open = false; ref var b = ref back[next]; c->CopyResource((ID3D11Resource*)b.T, (ID3D11Resource*)got); var t = b.T; b = now; b.T = t; b.Nudges = Nudges; b.Out = true; next = (next + 1) % Ring;
    }
    bool Row(ID3D11DeviceContext* c, ID3D11Texture2D* t, Vector2 size, int row)
    {
        ID3D11ShaderResourceView* v = null; try { D3D11_TEXTURE2D_DESC d; t->GetDesc(&d); if (d.SampleDesc.Count != 1 || d.ArraySize != 1 || (d.BindFlags & Gpu.Shader) == 0) return false; var f = d.Format switch { DXGI_FORMAT.DXGI_FORMAT_R16G16_TYPELESS => DXGI_FORMAT.DXGI_FORMAT_R16G16_FLOAT, DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_TYPELESS => DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_FLOAT, _ => Gpu.Picture(d.Format) }; v = Gpu.View(dev, t, f); *(Vector4*)part.Open(dev, c, 1) = new(MathF.Min(size.X, d.Width), MathF.Min(size.Y, d.Height), 0, 0); part.Close(c); Draw(c, spotPs, v, 1, null, row); return true; } catch (Exception e) { Trouble = e.Message; return false; } finally { Gpu.Free(ref v); }
    }
    void Draw(ID3D11DeviceContext* c, ID3D11PixelShader* ps, ID3D11ShaderResourceView* from, uint slot, ID3D11Buffer* cb, int row)
    {
        c->OMSetRenderTargets(0, null, null); var r = gotR; var vp = new D3D11_VIEWPORT { TopLeftY = row, Width = SceneLaw.Spots, Height = 1, MaxDepth = 1 }; c->RSSetViewports(1, &vp); c->RSSetState(flat); c->OMSetBlendState(null, null, ~0u); c->OMSetDepthStencilState(off, 0); c->PSSetShaderResources(slot, 1, &from); c->OMSetRenderTargets(1, &r, null); if (cb != null) c->PSSetConstantBuffers(Saved.Slot, 1, &cb); else { var p = part.V; c->PSSetShaderResources(2, 1, &p); } c->IASetInputLayout(null); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->VSSetShader(vs, null, 0); c->PSSetShader(ps, null, 0); c->Draw(3, 0); ID3D11ShaderResourceView* none = null; c->PSSetShaderResources(slot, 1, &none); c->PSSetShaderResources(2, 1, &none); c->OMSetRenderTargets(0, null, null);
    }
    void Read(ID3D11DeviceContext* c)
    {
        while (back[oldest].Out)
        {
            ref var b = ref back[oldest]; D3D11_MAPPED_SUBRESOURCE m; var hr = c->Map((ID3D11Resource*)b.T, 0, D3D11_MAP.D3D11_MAP_READ, (uint)D3D11_MAP_FLAG.D3D11_MAP_FLAG_DO_NOT_WAIT, &m); if (hr == DXGI.DXGI_ERROR_WAS_STILL_DRAWING) return; Gpu.Check(hr, "Map"); try { var all = (byte*)m.pData; uint pitch = m.RowPitch; ReadOnlySpan<Vector4> At(int row) => new(all + row * pitch, SceneLaw.Spots); Reads++; if (b.Lit && b.Shown) Law.Light(b.Pass, At(0), At(3), b.Passes); if (b.Moves) Law.Move(At(1), At(2), b.Nudges); } finally { c->Unmap((ID3D11Resource*)b.T, 0); b.Out = false; oldest = (oldest + 1) % Ring; }
        }
    }
    public void Forget() { open = expected = false; Law.Forget(); }
    public void Dispose() { Trouble ??= "closed"; foreach (ref var b in back.AsSpan()) { Gpu.Free(ref b.T); b.Out = false; } part.Free(); Gpu.Free(ref gotR); Gpu.Free(ref got); Gpu.Free(ref off); Gpu.Free(ref flat); Gpu.Free(ref spotPs); Gpu.Free(ref expectPs); Gpu.Free(ref vs); Gpu.Free(ref dev); }
}
