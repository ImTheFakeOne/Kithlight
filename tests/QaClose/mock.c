// A pretend Direct3D for Linux: counts references, never frees, and notices whoever touches something that is gone.
#include <stdlib.h>
#include <stdatomic.h>
#include <unistd.h>
#include <string.h>
typedef struct O { void** v; atomic_int ref; int kind; void* data; size_t size; } O;
static atomic_int bad, alive, calls, inflight, failAfter = 1 << 30; static atomic_int pace; static void* dv[64]; static void* cv[200]; static void* bv[8];
#define TOUCH(o) do { calls++; if (!(o) || ((O*)(o))->ref <= 0) bad++; } while (0)
static O* mk(void** v, int k) { O* o = calloc(1, sizeof(O)); o->v = v; o->ref = 1; o->kind = k; alive++; return o; }
static int QI(O* o, void* id, void** out) { TOUCH(o); *out = 0; return 0x80004002; }
static unsigned Add(O* o) { TOUCH(o); return ++o->ref; }
static unsigned Rel(O* o) { TOUCH(o); int r = --o->ref; if (r == 0) alive--; return r; }
static void nap(void) { int p = pace; if (p > 0) usleep(rand() % p); }
static int make(O* d, void** out) { TOUCH(d); nap(); if (out) *out = 0; if (--failAfter < 0) return 0x887A0005; if (out) *out = mk(cv, 2); return 0; }
static int C3(O* d, void* a, void* b, void** out) { return make(d, out); }
static int C2(O* d, void* a, void** out) { return make(d, out); }
static int C4(O* d, void* a, size_t n, void* l, void** out) { return make(d, out); }
static int C5(O* d, void* a, unsigned n, void* b, size_t l, void** out) { return make(d, out); }
static int Feat(O* d, int f, void* p, unsigned n) { TOUCH(d); memset(p, 0, n); return 0; }
static int Level(O* d) { TOUCH(d); return 0xb000; }
static int Zero(O* d) { TOUCH(d); return 0; }
static int Un(O* d) { bad += 1000; return 0x80004001; }
static void* Ptr(O* o) { TOUCH(o); return o->data; } static size_t Size(O* o) { TOUCH(o); return o->size; }
static void init(void) { for (int i = 0; i < 64; i++) dv[i] = Un; for (int i = 0; i < 200; i++) cv[i] = Un; dv[0] = cv[0] = bv[0] = QI; dv[1] = cv[1] = bv[1] = Add; dv[2] = cv[2] = bv[2] = Rel; bv[3] = Ptr; bv[4] = Size; dv[3] = dv[5] = dv[6] = dv[7] = dv[8] = dv[9] = dv[10] = C3; dv[11] = C5; dv[12] = dv[15] = C4; dv[20] = dv[21] = dv[22] = dv[23] = dv[24] = dv[25] = C2; dv[33] = Feat; dv[37] = Level; dv[38] = dv[39] = Zero; }
O* mock_device(void) { init(); return mk(dv, 1); } O* mock_context(void) { init(); return mk(cv, 3); }
int mock_bad(void) { return bad; } int mock_alive(void) { return alive; } int mock_calls(void) { return calls; } int mock_inflight(void) { return inflight; } void mock_pace(int p) { pace = p; } void mock_fail(int n) { failAfter = n; } void mock_reset(void) { bad = 0; alive = 0; calls = 0; }
int D3DCreateBlob(size_t n, O** out) { init(); O* b = mk(bv, 4); b->data = calloc(1, n ? n : 1); b->size = n; *out = b; return 0; }
int D3DCompile(void* s, size_t n, void* a, void* b, void* c, void* e, void* t, unsigned f, unsigned g, O** code, O** err) { inflight++; int p = pace; if (p > 0) usleep(rand() % (p * 20)); if (err) *err = 0; inflight--; return D3DCreateBlob(64, code); }
