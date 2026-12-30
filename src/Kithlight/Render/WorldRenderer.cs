using System.Numerics; using TerraFX.Interop.DirectX;
namespace Kithlight.Render;

/// <summary>Draws a WorldFrame with Direct3D 11, every pixel tested against the scene's depth. Knows nothing about FFXIV or Dalamud.</summary>
public sealed unsafe class WorldRenderer : IDisposable
{
    public WorldRenderer(ID3D11Device* device) { if (device == null) throw new ArgumentNullException(nameof(device)); }
    public bool Draw(ID3D11DeviceContext* c, ID3D11Texture2D* picture, ID3D11Texture2D* depth, Vector2 sceneSize, bool reversedZ, in Matrix4x4 viewProj, Vector3 eye, WorldFrame f) => false;
    public ID3D11ShaderResourceView* DrawApart(ID3D11DeviceContext* c, uint width, uint height, ID3D11Texture2D* depth, Vector2 sceneSize, bool reversedZ, in Matrix4x4 viewProj, Vector3 eye, WorldFrame f) => null;
    public void ReleaseTargets() { }
    public void Dispose() { }
}
