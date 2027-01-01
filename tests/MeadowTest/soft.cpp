// The meadow without a graphics card: the very text the card runs (Render/MeadowShaders.cs), compiled as C++ by clang, behind a small rasteriser with four samples to a pixel.
#include <cmath>
#include <cstdint>
#include <cstring>
#include <algorithm>
#include <thread>
#include <vector>
#include <atomic>
typedef uint32_t uint; typedef float float2 __attribute__((ext_vector_type(2))); typedef float float3 __attribute__((ext_vector_type(3))); typedef float float4 __attribute__((ext_vector_type(4))); typedef int int2 __attribute__((ext_vector_type(2))); typedef float4 loose4 __attribute__((aligned(4))); // what comes from outside lies anywhere
#define I static inline
I float2 mk2(float a, float b) { return (float2){a, b}; } I float3 mk3(float a, float b, float c) { return (float3){a, b, c}; } I float4 mk4(float a, float b, float c, float d) { return (float4){a, b, c, d}; } I float4 mk4(float3 a, float d) { return (float4){a.x, a.y, a.z, d}; } I int2 mi2(int a, int b) { return (int2){a, b}; }
#define float2(...) mk2(__VA_ARGS__)
#define float3(...) mk3(__VA_ARGS__)
#define float4(...) mk4(__VA_ARGS__)
#define int2(...) mi2(__VA_ARGS__)
#define OUT(t) t&
#define EARLY static
#define TARGET
#define discard return mk4(0, 0, 0, -1)
I float saturate(float x) { return x < 0 ? 0 : x > 1 ? 1 : x; } I float3 saturate(float3 v) { return mk3(saturate(v.x), saturate(v.y), saturate(v.z)); }
I float dot(float2 a, float2 b) { return a.x * b.x + a.y * b.y; } I float dot(float3 a, float3 b) { return a.x * b.x + a.y * b.y + a.z * b.z; } I float dot(float4 a, float4 b) { return a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w; } I float length(float3 a) { return sqrtf(dot(a, a)); } I float length(float2 a) { return sqrtf(dot(a, a)); } I float3 normalize(float3 a) { return a / std::max(length(a), 1e-12f); }
I float lerp(float a, float b, float t) { return a + (b - a) * t; } I float3 lerp(float3 a, float3 b, float t) { return a + (b - a) * t; }
template <class A, class B> I float max(A a, B b) { return (float)a > (float)b ? (float)a : (float)b; } template <class A, class B> I float min(A a, B b) { return (float)a < (float)b ? (float)a : (float)b; } I float3 min(float3 a, float3 b) { return mk3(min(a.x, b.x), min(a.y, b.y), min(a.z, b.z)); } I float3 max(float3 a, float3 b) { return mk3(max(a.x, b.x), max(a.y, b.y), max(a.z, b.z)); }
I float clamp(float x, float a, float b) { return x < a ? a : x > b ? b : x; } I float3 clamp(float3 v, float a, float b) { return mk3(clamp(v.x, a, b), clamp(v.y, a, b), clamp(v.z, a, b)); } I float smoothstep(float a, float b, float x) { x = saturate((x - a) / (b - a)); return x * x * (3 - 2 * x); } I float step(float a, float x) { return x >= a; }
I float pow_(float a, float b) { return powf(max(a, 0.f), b); }
#define pow pow_
I float frac(float x) { return x - floorf(x); } I float2 frac(float2 v) { return mk2(frac(v.x), frac(v.y)); } I float rsqrt(float x) { return 1 / sqrtf(x); } I void sincos(float a, float& s, float& c) { s = sinf(a); c = cosf(a); }
#define sin sinf
#define cos cosf
#define log2 log2f
#define abs fabsf
#define floor floorf
#define round roundf
#define atan2 atan2f
struct MeadowStand { uint X, Y, Z, W; };
struct Leaf { float P[3]; uint N, C; _Float16 S, T, Mat, Kind, WX, WY, WZ, Level, DX, DY, DZ, DW, RX, RZ, T2, Shape; };
struct Call { int Base, First, Count, At, N; };
struct Scene { float vp[16], size[4], scene[4], lin[4], rayX[4], rayY[4], ray0[4], rayO[4], sun[4], sunC[4], amb[4], fogC[4], fogD[4]; };
static const float* vp; static float4 Size, Scene_, Lin, RayX, RayY, Ray0, RayO, Sun, SunC, Amb, FogC, FogD; static const loose4* notes; static const MeadowStand* stands; static const uint* press; static loose4* light; static loose4* nears; static loose4* feet; static const float* inv; static const float* picture; static int sw, sh;
#define Scene Scene_
I float Inv(int2 t) { int x = t.x < 0 ? 0 : t.x >= sw ? sw - 1 : t.x, y = t.y < 0 ? 0 : t.y >= sh ? sh - 1 : t.y; return inv[y * sw + x]; }
I float4 Around(float2 px, float4& w, float2& f) { float2 t = px - .5f; int x = (int)floorf(t.x), y = (int)floorf(t.y); f = mk2(t.x - x, t.y - y); w = mk4((1 - f.x) * (1 - f.y), f.x * (1 - f.y), (1 - f.x) * f.y, f.x * f.y); return mk4(Inv(mi2(x, y)), Inv(mi2(x + 1, y)), Inv(mi2(x, y + 1)), Inv(mi2(x + 1, y + 1))); }
I float3 Fogged(float3 c, float w) { return lerp(c, FogC.xyz, saturate((w - FogD.x) * FogD.y) * FogC.w); }
I float4 Note(uint i) { return notes[i]; } I MeadowStand Stand(uint i) { return stands[i]; } I uint Press(uint i) { return press[i]; } I float4 Light(uint x, uint y) { return light[y * LIGHTW + x]; } I float4 Foot(uint x, uint y) { return feet[y * LIGHTW + x]; } I float4 Near(uint x, uint y) { return nears[y * NEARS * 2 + x]; } I float4 Picture(int2 p) { int x = p.x < 0 ? 0 : p.x >= sw ? sw - 1 : p.x, y = p.y < 0 ? 0 : p.y >= sh ? sh - 1 : p.y; const float* c = picture + (y * sw + x) * 3; return mk4(c[0], c[1], c[2], 1); }
I float4 Screen(float3 p) { return mk4(p.x * vp[0] + p.y * vp[4] + p.z * vp[8] + vp[12], p.x * vp[1] + p.y * vp[5] + p.z * vp[9] + vp[13], 0, p.x * vp[3] + p.y * vp[7] + p.z * vp[11] + vp[15]); }
I float3 Plain(float3 c) { return c; }
struct In { float3 P; float4 N, C, U, W, D, R; uint A; }; struct Mid { float4 Pos, P; float3 N, C; float4 U; float4 R; Mid() {} Mid(int) { memset((void*)this, 0, sizeof *this); } };
#pragma clang diagnostic ignored "-Wimplicit-const-int-float-conversion"
#include BODY
template <class F> static void Both(int n, F f) { std::atomic<int> at{0}; auto go = [&] { for (int i; (i = at++) < n;) f(i); }; std::thread t(go); go(); t.join(); }
#undef Scene
extern "C" void setup(const Scene* s, const loose4* no, const MeadowStand* st, const uint* pr, loose4* li, loose4* ne, loose4* fe, const float* iv, const float* pic, int w, int h)
{
    auto F = [](const float* q) { return mk4(q[0], q[1], q[2], q[3]); }; vp = s->vp; Size = F(s->size); Scene_ = F(s->scene); Lin = F(s->lin); RayX = F(s->rayX); RayY = F(s->rayY); Ray0 = F(s->ray0); RayO = F(s->rayO); Sun = F(s->sun); SunC = F(s->sunC); Amb = F(s->amb); FogC = F(s->fogC); FogD = F(s->fogD); notes = no; stands = st; press = pr; light = li; nears = ne; feet = fe; inv = iv; picture = pic; sw = w; sh = h;
}
extern "C" void learn(const uint* ids, int n, float dt)
{
    // As MeadowPainter.Learn has the card do it: everything fades, then what is new fills up what is missing to 1.
    float k0 = expf(-dt / LIGHTLASTS), k1 = expf(-dt / NEARLASTS), k2 = expf(-dt / FOOTLASTS), comes = 1 - expf(-dt * LIGHTCOMES); auto under = [](loose4& to, float4 c) { to = to + c * (1 - to.w); }; Both(64, [&](int part) { const int all = LIGHTW * LIGHTH; for (int i = (long long)all * part / 64; i < (long long)all * (part + 1) / 64; i++) { light[i] = light[i] * k0; feet[i] = feet[i].w > .04f ? feet[i] * k2 : feet[i]; /* eight bits on the card: there it stops by itself */ } }); for (int i = 0; i < NEARS * 2 * (NEARS + 1); i++) nears[i] = nears[i] * k1;
    Both(64, [&](int k) { for (int i = (long long)n * k / 64; i < (long long)n * (k + 1) / 64; i++) { uint a = ids[i]; Plant p = Read(a); float4 s = Seen_(p); if (s.w > 0) under(light[a], mk4(s.xyz * s.w, s.w) * Soon(p, comes)); float2 t = Stands(p); if (t.y > 0) under(feet[a], mk4(t.x * t.y, 0, 0, t.y)); } });
    int skip = n / 16384 + 1; for (int i = 0, v = 0; i < n; i += skip, v++) { Plant p = Read(ids[i]); float4 s = Seen_(p); if (s.w <= 0) continue; float4 to = Cell(p, v % 3); under(nears[(int)to.y * NEARS * 2 + (int)to.x], mk4(s.xyz * s.w, s.w) * to.z); }
}
static In Corner(const Leaf& l, uint id)
{
    In in; auto s8 = [](uint c, int at) { return (float)(int8_t)(c >> at) / 127.f; }; auto u8 = [](uint c, int at) { return (float)(c >> at & 255) / 255.f; };
    in.P = mk3(l.P[0], l.P[1], l.P[2]); in.N = mk4(s8(l.N, 0), s8(l.N, 8), s8(l.N, 16), 0); in.C = mk4(u8(l.C, 0), u8(l.C, 8), u8(l.C, 16), 1); in.U = mk4(l.S, l.T, l.Mat, l.Kind); in.W = mk4(l.WX, l.WY, l.WZ, l.Level); in.D = mk4(l.DX, l.DY, l.DZ, l.DW); in.R = mk4(l.RX, l.RZ, l.T2, l.Shape); in.A = id; return in;
}
// What the shader makes of every plant, measured in the world and not on the screen: for asking whether one and the same plant changes from frame to frame.
struct Sig { float High, Area, Light, Seen, X, Y, Far, Level; };
extern "C" void probe(const Leaf* v, const unsigned short* ix, const Call* calls, int nc, const uint* ids, Sig* out)
{
    for (int k = 0; k < nc; k++)
    {
        const Call& q = calls[k]; int verts = 0; for (int i = 0; i < q.Count; i++) verts = std::max(verts, (int)ix[q.First + i] + 1);
        Both(64, [&](int part) { std::vector<Mid> o(verts); for (int i = (long long)q.N * part / 64; i < (long long)q.N * (part + 1) / 64; i++)
        {
            uint id = ids[q.At + i]; Plant p = Read(id); bool any = false; for (int j = 0; j < verts; j++) { o[j] = VS(Corner(v[q.Base + j], id)); any |= o[j].Pos.w != 0; if (j == 0 && !any) break; } if (!any) continue;
            Sig s = {0, 0, 0, 0, 9, 9, length(p.At), v[q.Base].Level}; int seen = 0; for (int j = 0; j < verts; j++) { const Mid& m = o[j]; if (m.Pos.w < .05f) continue; float x = m.Pos.x / m.Pos.w, y = m.Pos.y / m.Pos.w; if (x > -1 && x < 1 && y > -1 && y < 1 && (Lin.z == 0 || Inv(mi2((x * .5f + .5f) * sw, (.5f - y * .5f) * sh)) * m.Pos.w < 1.003f)) seen++; }
            float light = 0; for (int j = 0; j < q.Count; j += 3) { const Mid &a = o[ix[q.First + j]], &b = o[ix[q.First + j + 1]], &c = o[ix[q.First + j + 2]]; float3 e = b.P.xyz - a.P.xyz, f = c.P.xyz - a.P.xyz; float n = length(mk3(e.y * f.z - e.z * f.y, e.z * f.x - e.x * f.z, e.x * f.y - e.y * f.x)) * .5f; s.Area += n; s.High += n * ((a.P.y + b.P.y + c.P.y) * .6667f - 2 * p.At.y); light += n * dot((a.C * a.U.y + b.C * b.U.y + c.C * c.U.y) / 3 * a.R.xyz, mk3(.3f, .59f, .11f)); }
            s.Light = light / max(s.Area, 1e-9f); s.High /= max(s.Area, 1e-9f); s.Seen = (float)seen / verts; float4 r = Screen(p.At); if (r.w > .05f) { s.X = r.x / r.w; s.Y = r.y / r.w; } out[id] = s;
        } });
    }
}
// For looking into it: what stands in the way of a plant right now.
extern "C" void why(uint id, float* o) { Plant p = Read(id); float far = length(p.At), px = FogD.w * Note(uint(COMMON)).z / Away(p.At), keep = min(Keep(px), p.Most), few = rsqrt(clamp(keep * .5, .008, 1)); float4 f = Foot(id % LIGHTW, id / LIGHTW); o[0] = Hidden(p.At, p.High * 1.25, .25 * min(few, 5) + .8 * p.High); o[1] = f.x; o[2] = f.w; o[3] = Above(p.At, Slack(far, false)); o[4] = Grows(keep, p.Rank); o[5] = Level(px) + (p.Seed - .5f) * .16f; float thin, low; float2 a, w; Around_(p, thin, low, a, w); o[6] = thin; o[7] = far; }
// Draws everything and returns how many triangles reached the picture. rgba: premultiplied. zs: 1/distance of the nearest sample of ours, 0 where nothing is.
extern "C" long long draw(const Leaf* v, const unsigned short* ix, const Call* calls, int nc, const uint* ids, float* rgba, float* zs)
{
    const int W = sw, H = sh; std::vector<float> z(W * H * 4, 0.f); std::vector<uint> col(W * H * 4, 0u); static const float off[4][2] = {{.375f, .125f}, {.875f, .375f}, {.125f, .625f}, {.625f, .875f}}; std::atomic<long long> made{0};
    struct T { Mid a, b, c; }; const int Chunk = 6000;
    for (int k = 0; k < nc; k++)
    {
        const Call& q = calls[k]; int verts = 0; for (int i = 0; i < q.Count; i++) verts = std::max(verts, (int)ix[q.First + i] + 1);
        for (int from = 0; from < q.N; from += Chunk)
        {
            int n = std::min(Chunk, q.N - from); std::vector<T> parts[16]; Both(16, [&](int part) { std::vector<Mid> o(verts); auto& out = parts[part]; for (int i = (long long)n * part / 16; i < (long long)n * (part + 1) / 16; i++) { uint id = ids[q.At + from + i]; bool any = false; for (int j = 0; j < verts; j++) { const Leaf& l = v[q.Base + j]; In in; auto s8 = [](uint c, int at) { return (float)(int8_t)(c >> at) / 127.f; }; auto u8 = [](uint c, int at) { return (float)(c >> at & 255) / 255.f; };
                in.P = mk3(l.P[0], l.P[1], l.P[2]); in.N = mk4(s8(l.N, 0), s8(l.N, 8), s8(l.N, 16), 0); in.C = mk4(u8(l.C, 0), u8(l.C, 8), u8(l.C, 16), 1); in.U = mk4(l.S, l.T, l.Mat, l.Kind); in.W = mk4(l.WX, l.WY, l.WZ, l.Level); in.D = mk4(l.DX, l.DY, l.DZ, l.DW); in.R = mk4(l.RX, l.RZ, l.T2, l.Shape); in.A = id; o[j] = VS(in); any |= o[j].Pos.w != 0; if (j == 0 && !any) break; }
                if (any) for (int j = 0; j < q.Count; j += 3) { const Mid &a = o[ix[q.First + j]], &b = o[ix[q.First + j + 1]], &c = o[ix[q.First + j + 2]]; if (a.Pos.w < .05f || b.Pos.w < .05f || c.Pos.w < .05f) continue; out.push_back({a, b, c}); } } });
            for (auto& p : parts) made += p.size();
            Both(H / 48 + 1, [&](int band) { int y0b = band * 48, y1b = std::min(H, y0b + 48); for (auto& p : parts) for (auto& t : p)
            {
                float ax = (t.a.Pos.x / t.a.Pos.w * .5f + .5f) * W, ay = (.5f - t.a.Pos.y / t.a.Pos.w * .5f) * H, bx = (t.b.Pos.x / t.b.Pos.w * .5f + .5f) * W, by = (.5f - t.b.Pos.y / t.b.Pos.w * .5f) * H, cx = (t.c.Pos.x / t.c.Pos.w * .5f + .5f) * W, cy = (.5f - t.c.Pos.y / t.c.Pos.w * .5f) * H; int y0 = std::max(y0b, (int)min(ay, min(by, cy))), y1 = std::min(y1b - 1, (int)max(ay, max(by, cy))); if (y0 > y1) continue; int x0 = std::max(0, (int)min(ax, min(bx, cx))), x1 = std::min(W - 1, (int)max(ax, max(bx, cx))); float d = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax); if (fabsf(d) < 1e-9f) continue; d = 1 / d;
                float ia = 1 / t.a.Pos.w, ib = 1 / t.b.Pos.w, ic = 1 / t.c.Pos.w; for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                {
                    int on = 0, all = 0; float us = 0, ws = 0, zz[4]; for (int s = 0; s < 4; s++) { float px = x + off[s][0], py = y + off[s][1], u = ((px - ax) * (cy - ay) - (py - ay) * (cx - ax)) * d, w = ((bx - ax) * (py - ay) - (by - ay) * (px - ax)) * d; if (u < 0 || w < 0 || u + w > 1) continue; all++; us += u; ws += w; zz[s] = (1 - u - w) * ia + u * ib + w * ic; if (zz[s] >= z[(y * W + x) * 4 + s]) on |= 1 << s; } if (!on) continue;
                    float u = us / all, w = ws / all; { float px = x + .5f, py = y + .5f, u2 = ((px - ax) * (cy - ay) - (py - ay) * (cx - ax)) * d, w2 = ((bx - ax) * (py - ay) - (by - ay) * (px - ax)) * d; if (u2 >= 0 && w2 >= 0 && u2 + w2 <= 1) { u = u2; w = w2; } } float iz = (1 - u - w) * ia + u * ib + w * ic, k0 = (1 - u - w) * ia / iz, k1 = u * ib / iz, k2 = w * ic / iz; Mid m; m.Pos = mk4(x + .5f, y + .5f, .05f, 1 / iz);
                    m.P = t.a.P * k0 + t.b.P * k1 + t.c.P * k2; m.N = t.a.N * k0 + t.b.N * k1 + t.c.N * k2; m.C = t.a.C * k0 + t.b.C * k1 + t.c.C * k2; m.U = t.a.U * k0 + t.b.U * k1 + t.c.U * k2; m.R = t.a.R; float4 c = PS(m); for (int s = 0; s < 4; s++) if (on >> s & 1) { int at = (y * W + x) * 4 + s; z[at] = zz[s]; if (c.w < 0) continue; auto B = [](float v) { return (uint)(saturate(v) * 255 + .5f); }; col[at] = B(c.x) | B(c.y) << 8 | B(c.z) << 16 | B(c.w) << 24; }
                }
            } });
        }
    }
    for (int i = 0; i < W * H; i++) { float4 c = mk4(0, 0, 0, 0); float near = 0; for (int s = 0; s < 4; s++) { uint q = col[i * 4 + s]; c += mk4(q & 255, q >> 8 & 255, q >> 16 & 255, q >> 24) / 1020.f; if (q >> 24) near = std::max(near, z[i * 4 + s]); } rgba[i * 4] = c.x; rgba[i * 4 + 1] = c.y; rgba[i * 4 + 2] = c.z; rgba[i * 4 + 3] = c.w; if (zs) zs[i] = near; } return made;
}
