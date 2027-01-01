using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

/// <summary>
/// How long the graphics card needs for what we draw: two timestamps round it, inside a question whether the card's clock ran evenly meanwhile.
/// Answers come some frames later and are fetched without ever waiting or flushing. Only asks while somebody wants to know. At the first failure it is off for good, and the drawing goes on.
/// </summary>
sealed unsafe class CardClock : IDisposable
{
    const int Ring = 6; struct Ask { public ID3D11Query* Even, From, To; public bool Out; } readonly Ask[] asks = new Ask[Ring]; int next, oldest, open = -1; bool made; long wantedAt = long.MinValue / 2; double mean;
    /// <summary>Why it is off. Null while all is well.</summary>
    public string? Problem { get; private set; }
    /// <summary>Milliseconds, smoothed, or 0 while that isn't known. Asking is what makes it measure, so ask at least once a second.</summary>
    public double Took { get { long now = Environment.TickCount64; if (now - Volatile.Read(ref wantedAt) > 3000) mean = 0; Volatile.Write(ref wantedAt, now); return Problem is null ? mean : 0; } }

    /// <summary>Just before we draw, on the real immediate context. End has to follow.</summary>
    public void Begin(ID3D11DeviceContext* c)
    {
        open = -1; if (Problem is not null || c == null || Environment.TickCount64 - Volatile.Read(ref wantedAt) > 1500) return; try { if (!made) Make(c); Read(c); if (asks[next].Out) return; c->Begin((ID3D11Asynchronous*)asks[next].Even); c->End((ID3D11Asynchronous*)asks[next].From); open = next; } catch (Exception e) { Problem = e.Message; Free(); }
    }
    public void End(ID3D11DeviceContext* c) { if (open < 0) return; ref var a = ref asks[open]; open = -1; c->End((ID3D11Asynchronous*)a.To); c->End((ID3D11Asynchronous*)a.Even); a.Out = true; next = (next + 1) % Ring; }
    void Make(ID3D11DeviceContext* c)
    {
        made = true; if (c->GetType() != D3D11_DEVICE_CONTEXT_TYPE.D3D11_DEVICE_CONTEXT_IMMEDIATE) throw new InvalidOperationException("not the immediate context"); ID3D11Device* d = null; c->GetDevice(&d); if (d == null) throw new InvalidOperationException("no device");
        try { foreach (ref var a in asks.AsSpan()) { a.Even = New(d, D3D11_QUERY.D3D11_QUERY_TIMESTAMP_DISJOINT); a.From = New(d, D3D11_QUERY.D3D11_QUERY_TIMESTAMP); a.To = New(d, D3D11_QUERY.D3D11_QUERY_TIMESTAMP); } } finally { d->Release(); }
    }
    static ID3D11Query* New(ID3D11Device* d, D3D11_QUERY what) { var q = new D3D11_QUERY_DESC { Query = what }; ID3D11Query* o = null; Gpu.Check(d->CreateQuery(&q, &o), "CreateQuery"); return o; }
    void Read(ID3D11DeviceContext* c)
    {
        while (asks[oldest].Out)
        {
            ref var a = ref asks[oldest]; D3D11_QUERY_DATA_TIMESTAMP_DISJOINT even; ulong from, to; if (!Got(c, a.Even, &even, (uint)sizeof(D3D11_QUERY_DATA_TIMESTAMP_DISJOINT)) || !Got(c, a.From, &from, 8) || !Got(c, a.To, &to, 8)) return;
            a.Out = false; oldest = (oldest + 1) % Ring; if (even.Disjoint || even.Frequency == 0 || to < from) continue; double ms = (to - from) * 1000.0 / even.Frequency; if (ms < 200) mean = mean == 0 ? ms : mean + (ms - mean) * .1;
        }
    }
    /// <summary>False: not there yet. It is asked again in a later frame.</summary>
    static bool Got(ID3D11DeviceContext* c, ID3D11Query* q, void* into, uint bytes) { var hr = c->GetData((ID3D11Asynchronous*)q, into, bytes, (uint)D3D11_ASYNC_GETDATA_FLAG.D3D11_ASYNC_GETDATA_DONOTFLUSH); Gpu.Check(hr, "GetData"); return hr.Value == 0; }
    void Free() { open = -1; foreach (ref var a in asks.AsSpan()) { Gpu.Free(ref a.Even); Gpu.Free(ref a.From); Gpu.Free(ref a.To); a.Out = false; } }
    public void Dispose() { Problem ??= "closed"; Free(); }
}
