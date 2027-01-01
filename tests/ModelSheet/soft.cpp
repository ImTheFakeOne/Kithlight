// The software picture: a small rasteriser round the very shader the graphics card runs (Render/SkinShaders.cs, Surface), compiled as C++ by clang.
#include <cmath>
#include <cstdint>
#include <cstring>
#include <algorithm>
#include <thread>
#include <vector>
#include <atomic>
typedef uint32_t uint; typedef float float2 __attribute__((ext_vector_type(2))); typedef float float3 __attribute__((ext_vector_type(3))); typedef float float4 __attribute__((ext_vector_type(4)));
#define I static inline
I float2 mk2(float a, float b) { return (float2){a, b}; } I float3 mk3(float a, float b, float c) { return (float3){a, b, c}; } I float4 mk4(float a, float b, float c, float d) { return (float4){a, b, c, d}; } I float4 mk4(float3 a, float d) { return (float4){a.x, a.y, a.z, d}; }
#define float2(...) mk2(__VA_ARGS__)
#define float3(...) mk3(__VA_ARGS__)
#define float4(...) mk4(__VA_ARGS__)
#define FORK
#define LOOP
I float saturate(float x) { return x < 0 ? 0 : x > 1 ? 1 : x; } I float3 saturate(float3 v) { return mk3(saturate(v.x), saturate(v.y), saturate(v.z)); }
I float dot(float3 a, float3 b) { return a.x * b.x + a.y * b.y + a.z * b.z; } I float length(float3 a) { return sqrtf(dot(a, a)); } I float length(float2 a) { return sqrtf(a.x * a.x + a.y * a.y); } I float3 normalize(float3 a) { return a / std::max(length(a), 1e-12f); } I float3 cross(float3 a, float3 b) { return a.yzx * b.zxy - a.zxy * b.yzx; }
I float lerp(float a, float b, float t) { return a + (b - a) * t; } I float3 lerp(float3 a, float3 b, float t) { return a + (b - a) * t; } I float3 lerp(float3 a, float3 b, float3 t) { return a + (b - a) * t; }
I float max(float a, float b) { return a > b ? a : b; } I float min(float a, float b) { return a < b ? a : b; } I float max(float a, double b) { return max(a, (float)b); } I float min(float a, double b) { return min(a, (float)b); } I float max(float a, int b) { return max(a, (float)b); } I float min(float a, int b) { return min(a, (float)b); }
I float3 max(float3 a, float3 b) { return mk3(max(a.x, b.x), max(a.y, b.y), max(a.z, b.z)); } I float3 min(float3 a, float3 b) { return mk3(min(a.x, b.x), min(a.y, b.y), min(a.z, b.z)); } I float3 min(float3 a, float b) { return min(a, mk3(b, b, b)); }
I float clamp(float x, float a, float b) { return x < a ? a : x > b ? b : x; } I float smoothstep(float a, float b, float x) { x = saturate((x - a) / (b - a)); return x * x * (3 - 2 * x); } I float pow(float a, float b) { return powf(max(a, 0.f), b); } I float pow(float a, double b) { return powf(max(a, 0.f), (float)b); } I float3 cos(float3 v) { return mk3(cosf(v.x), cosf(v.y), cosf(v.z)); } I float3 exp(float3 v) { return mk3(expf(v.x), expf(v.y), expf(v.z)); } I float3 sqrt(float3 v) { return mk3(sqrtf(v.x), sqrtf(v.y), sqrtf(v.z)); }
I float sqrt(float x) { return sqrtf(x); } I float log2(float x) { return log2f(x); } I float abs(float x) { return fabsf(x); } I float abs(double x) { return fabsf((float)x); }
static float4 Sun, SunC, Amb; static const uint8_t* mips[7];
static float4 At(int l, float3 p) { int n = 64 >> l; p = p * (float)n - .5f; int x = (int)floorf(p.x), y = (int)floorf(p.y), z = (int)floorf(p.z); float u = p.x - x, v = p.y - y, w = p.z - z; float4 o = {0, 0, 0, 0}; for (int k = 0; k < 8; k++) { const uint8_t* t = mips[l] + ((((z + (k >> 2)) & n - 1) * n + ((y + (k >> 1 & 1)) & n - 1)) * n + ((x + (k & 1)) & n - 1)) * 4; float f = (k & 1 ? u : 1 - u) * (k & 2 ? v : 1 - v) * (k & 4 ? w : 1 - w); o += (float4){(float)t[0], (float)t[1], (float)t[2], (float)t[3]} * f; } return o * (1 / 255.f); }
static float4 Grain3(float3 p, float lod) { lod = lod < 0 ? 0 : lod > 6 ? 6 : lod; int l = (int)lod; float f = lod - l; float4 a = At(l, p); if (f < .02f || l == 6) return a; float4 b = At(l + 1, p); return a + (b - a) * f; }
#pragma clang diagnostic ignored "-Wimplicit-const-int-float-conversion"
#include SURFACE
struct Vert { float P[3]; int16_t N[4]; uint T, C, M, J, W; };
struct Out { float3 P, N, T, R, Nr, Tr, C; float x, y, w, glow, mix, open, gloss, hair; uint a, b; };
struct Scene { float vp[16], eye[3], sun[3], sunC[3], amb[3]; float pixels, time, invH, ground, back0[3], back1[3], dusk; int w, h, shells; };
static float3 mul3(const float* m, float3 v) { return mk3(v.x * m[0] + v.y * m[4] + v.z * m[8], v.x * m[1] + v.y * m[5] + v.z * m[9], v.x * m[2] + v.y * m[6] + v.z * m[10]); }
#include <functional>
template <class F> static void Rows(int n, F f) { std::atomic<int> at{0}; auto go = [&] { for (int i; (i = at++) < n;) f(i); }; std::thread t(go); go(); t.join(); }
extern "C" void draw(const Vert* v, int nv, const int* ix, int ni, const float* parts, const Scene* s, const uint8_t* const* grain, float* rgb)
{
    for (int i = 0; i < 7; i++) mips[i] = grain[i]; Sun = mk4(s->sun[0], s->sun[1], s->sun[2], 0); SunC = mk4(s->sunC[0], s->sunC[1], s->sunC[2], 0); Amb = mk4(s->amb[0], s->amb[1], s->amb[2], s->dusk); float3 eye = mk3(s->eye[0], s->eye[1], s->eye[2]); const int W = s->w, H = s->h; const int shells = s->shells;
    std::vector<Out> o(nv); auto s8 = [](uint c, int k) { return (float)(int8_t)(c >> k) / 127.f; }; auto u8 = [](uint c, int k) { return (float)(c >> k & 255) / 255.f; };
    for (int i = 0; i < nv; i++) { Out& q = o[i]; const Vert& a = v[i]; q.R = mk3(a.P[0], a.P[1], a.P[2]); q.Nr = mk3(a.N[0], a.N[1], a.N[2]) / 32767.f; q.Tr = mk3(s8(a.T, 0), s8(a.T, 8), s8(a.T, 16)); q.gloss = a.N[3] / 32767.f; q.hair = s8(a.T, 24); q.C = mk3(u8(a.C, 0), u8(a.C, 8), u8(a.C, 16)); q.glow = u8(a.C, 24); q.a = a.M & 127; q.b = a.M >> 8 & 255; q.mix = u8(a.M, 16); q.open = u8(a.M, 24); q.P = q.N = q.T = mk3(0, 0, 0);
        for (int k = 0; k < 32; k += 8) { float w = u8(a.W, k); if (w <= 0) continue; const float* m = parts + (a.J >> k & 255) * 16; q.P += (mul3(m, q.R) + mk3(m[12], m[13], m[14])) * w; q.N += mul3(m, q.Nr) * w; q.T += mul3(m, q.Tr) * w; } q.N = normalize(q.N); }
    // The sun's own view, for shadows.
    const int SM = 768; std::vector<float> sm(SM * SM, -1e9f); float3 lo = {1e9f, 1e9f, 1e9f}, hi = -lo; for (auto& q : o) { lo = min(lo, q.P); hi = max(hi, q.P); } float3 mid = (lo + hi) * .5f; float big = length(hi - lo) * .5f + .01f; float3 sx = normalize(cross(mk3(.01f, 1, 0), Sun.xyz)), sy = cross(Sun.xyz, sx);
    auto toSun = [&](float3 p) { p = p - mid; return mk3((dot(p, sx) / big * .5f + .5f) * SM, (dot(p, sy) / big * .5f + .5f) * SM, dot(p, Sun.xyz)); };
    for (int t = 0; t < ni; t += 3) { float3 a = toSun(o[ix[t]].P), b = toSun(o[ix[t + 1]].P), c = toSun(o[ix[t + 2]].P); float d = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x); if (fabsf(d) < 1e-9f) continue; int x0 = std::max(0, (int)min(a.x, min(b.x, c.x))), x1 = std::min(SM - 1, (int)max(a.x, max(b.x, c.x)) + 1), y0 = std::max(0, (int)min(a.y, min(b.y, c.y))), y1 = std::min(SM - 1, (int)max(a.y, max(b.y, c.y)) + 1); for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float u = ((x - a.x) * (c.y - a.y) - (y - a.y) * (c.x - a.x)) / d, w = ((b.x - a.x) * (y - a.y) - (b.y - a.y) * (x - a.x)) / d; if (u < 0 || w < 0 || u + w > 1) continue; float z = a.z + (b.z - a.z) * u + (c.z - a.z) * w; float& m = sm[y * SM + x]; if (z > m) m = z; } }
    auto lit = [&](float3 p, float soft, float give) { float3 q = toSun(p); float sum = 0; static const float off[9][2] = {{0, 0}, {.9f, .3f}, {-.3f, .9f}, {-.9f, -.3f}, {.3f, -.9f}, {.5f, .6f}, {-.6f, .5f}, {-.5f, -.6f}, {.6f, -.5f}}; for (auto& f : off) { int x = (int)(q.x + f[0] * soft), y = (int)(q.y + f[1] * soft); if (x < 0 || y < 0 || x >= SM || y >= SM) { sum++; continue; } sum += sm[y * SM + x] <= q.z + give; } return sum / 9; };
    std::vector<float> zb(W * H, 1e9f); std::vector<int> tri(W * H, -1); std::vector<float2> uv(W * H); std::vector<uint8_t> lay(W * H, 0);
    for (int L = 0; L <= shells; L++)
    {
        float f = shells ? (float)L / shells : 0; std::vector<float3> sc(nv); for (int i = 0; i < nv; i++) { Out& q = o[i]; float3 p = q.P; if (L) { float len = q.hair * q.hair * .25f; float3 d = normalize(q.N * (1 - .55f * f) + normalize(q.T) * (.35f + .75f * f)); p = p + d * (len * f); } p = p - eye; const float* m = s->vp; float cx = p.x * m[0] + p.y * m[4] + p.z * m[8] + m[12], cy = p.x * m[1] + p.y * m[5] + p.z * m[9] + m[13], cw = p.x * m[3] + p.y * m[7] + p.z * m[11] + m[15]; sc[i] = mk3((cx / cw * .5f + .5f) * W, (.5f - cy / cw * .5f) * H, cw); }
        for (int t = 0; t < ni; t += 3)
        {
            int A = ix[t], B = ix[t + 1], C = ix[t + 2]; if (L && (o[A].a == 18 || o[A].hair + o[B].hair + o[C].hair < .05f || !(o[A].a == 3 || o[A].a == 4 || o[A].b == 3 || o[A].b == 4))) continue; float3 a = sc[A], b = sc[B], c = sc[C]; if (a.z < .02f || b.z < .02f || c.z < .02f) continue; float d = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x); if (fabsf(d) < 1e-7f) continue; int x0 = std::max(0, (int)ceilf(min(a.x, min(b.x, c.x)) - .5f)), x1 = std::min(W - 1, (int)floorf(max(a.x, max(b.x, c.x)) - .5f)), y0 = std::max(0, (int)ceilf(min(a.y, min(b.y, c.y)) - .5f)), y1 = std::min(H - 1, (int)floorf(max(a.y, max(b.y, c.y)) - .5f));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            {
                float px = x + .5f, py = y + .5f, u = ((px - a.x) * (c.y - a.y) - (py - a.y) * (c.x - a.x)) / d, w = ((b.x - a.x) * (py - a.y) - (b.y - a.y) * (px - a.x)) / d; if (u < 0 || w < 0 || u + w > 1) continue; float iz = (1 - u - w) / a.z + u / b.z + w / c.z, z = 1 / iz; int i = y * W + x; if (z >= zb[i]) continue; u = u / b.z * z; w = w / c.z * z;
                if (L) { float k = 1 - u - w; float hair = o[A].hair * k + o[B].hair * u + o[C].hair * w; hair *= hair * .25f; uint st = o[A].mix * k + o[B].mix * u + o[C].mix * w > .5f ? o[A].b : o[A].a; if (st != 3 && st != 4) continue; if (hair < .0008f) continue; float3 R = o[A].R * k + o[B].R * u + o[C].R * w, T = normalize(o[A].Tr * k + o[B].Tr * u + o[C].Tr * w); if (Hairs(R, T, st, f, z / s->pixels) < 0) continue; }
                zb[i] = z; tri[i] = t; uv[i] = mk2(u, w); lay[i] = (uint8_t)L;
            }
        }
    }
    const float* m = s->vp; // the floor's place under a pixel comes from two points of its ray
    Rows(H, [&](int y) { for (int x = 0; x < W; x++)
    {
        int i = y * W + x; float3 c; float fy = (float)y / H;
        if (tri[i] < 0)
        {
            c = lerp(mk3(s->back0[0], s->back0[1], s->back0[2]), mk3(s->back1[0], s->back1[1], s->back1[2]), fy);
            if (s->ground > -1e5f) { float X = (x + .5f) / W * 2 - 1, Y = 1 - (y + .5f) / H * 2; // solve the two screen equations and the floor's for a place
                float h = s->ground - eye.y; float a1 = m[0] - X * m[3], b1 = m[8] - X * m[11], c1 = -(h * (m[4] - X * m[7]) + m[12] - X * m[15]), a2 = m[1] - Y * m[3], b2 = m[9] - Y * m[11], c2 = -(h * (m[5] - Y * m[7]) + m[13] - Y * m[15]), det = a1 * b2 - a2 * b1; if (fabsf(det) > 1e-9f) { float gx = (c1 * b2 - c2 * b1) / det, gz = (a1 * c2 - a2 * c1) / det, gw = gx * m[3] + h * m[7] + gz * m[11] + m[15];
                    if (gw > 0) { float3 p = mk3(gx, h, gz) + eye; float foot = gw / s->pixels; float4 n = Grain3(p * .9f, log2f(max(foot * .9f * 64, .001f))), n2 = Grain3(p * 6.f, log2f(max(foot * 6 * 64, .001f))); float3 g = mk3(.33f, .36f, .20f) * (.7f + .45f * n.x + .25f * n2.y); g = g * g; float l = lit(p, 5, big * .02f); float ao = 1; float3 q = (p - mid) / big; ao = 1 - .35f * saturate(1.1f - sqrtf(q.x * q.x + q.z * q.z) * 1.6f); float3 k = Amb.xyz * Amb.xyz * ao + SunC.xyz * SunC.xyz * (.95f * l); float3 f = Seen3(g * k); c = lerp(f, c, smoothstep(big * 3, big * 9, length(p - mid))); } } }
        }
        else
        {
            int t = tri[i]; const Out &a = o[ix[t]], &b = o[ix[t + 1]], &d = o[ix[t + 2]]; float u = uv[i].x, w = uv[i].y, k = 1 - u - w; Surf q; float3 P = a.P * k + b.P * u + d.P * w; q.V = normalize(eye - P); q.N = normalize(a.N * k + b.N * u + d.N * w); float3 T = a.T * k + b.T * u + d.T * w; q.Nr = normalize(a.Nr * k + b.Nr * u + d.Nr * w); float3 fn = cross(b.P - a.P, d.P - a.P); if (dot(fn, q.N) < 0) fn = -fn; if (dot(fn, q.V) < 0) { q.N = -q.N; q.Nr = -q.Nr; } q.T = normalize(T - q.N * dot(T, q.N)); float3 Tr = a.Tr * k + b.Tr * u + d.Tr * w; q.Tr = normalize(Tr - q.Nr * dot(Tr, q.Nr)); q.R = a.R * k + b.R * u + d.R * w; q.C = a.C * k + b.C * u + d.C * w; q.Glow = a.glow * k + b.glow * u + d.glow * w; q.Gloss = a.gloss * k + b.gloss * u + d.gloss * w; q.Hair = a.hair * k + b.hair * u + d.hair * w; q.Ex = q.Gloss; q.Ey = q.Hair; q.Hair *= q.Hair; q.Mix = a.mix * k + b.mix * u + d.mix * w; q.Open = a.open * k + b.open * u + d.open * w; q.A = a.a; q.B = a.b; q.Foot = zb[i] / s->pixels; q.Time = s->time; q.Dim = 0; q.High = q.R.y * s->invH; q.Small = s->invH; q.Layer = -1; q.Lit = lit(P + q.N * (big * .012f), 1.8f, big * .012f); if (q.A == 18) q.Gloss = 0;
            float root = shells ? (float)lay[i] / shells : 1; bool furry = q.A != 18 && (q.A == 3 || q.A == 4 || q.B == 3 || q.B == 4); if (furry && shells && q.Hair * .25f > .001f) { q.Open *= .50f + .50f * root; if (lay[i]) q.Layer = root; } c = Seen3(Surface(q));
        }
        rgb[i * 3] = c.x; rgb[i * 3 + 1] = c.y; rgb[i * 3 + 2] = c.z;
    } });
}
