using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Statling
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(29)] public static void Make(Sculpt s)
    {
        var slatefur = new Coat(Stuff.Stone, 0x657896, 0x384363, Gloss: 0); // 10121F 1C2036 292F4B 384363 4B5A7B 657896 879CB1 AFC2CA D5E2DE
        var snout = new Coat(Stuff.Skin, 0x463D45, 0x2D2731, Gloss: .5f); // 0D0B11 1B171F 241F28 2D2731 39313B 463D45 584D55 70656A 8A7E82
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var ice_eye = new Coat(Stuff.Ember, 0x62BFE0, Gloss: 0, Glow: .9f); // 2C6F98 2C6F98 62BFE0 D3F7FF
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var quill = new Coat(Stuff.Horn, 0x44506F, 0x2C3350, Gloss: 0); // 0E101C 1A1E33 222841 2C3350 37405E 44506F 556381 6B7A94 8494A8
        var pads = new Coat(Stuff.Skin, 0x65626C, 0x474552, Gloss: 0); // 17161F 2E2C38 3A3845 474552 56535F 65626C 767378 888484 9B9690
        var quilltip = new Coat(Stuff.Horn, 0xEBD592, 0xB8A16B, Gloss: 0); // 2E2A34 6F6458 958361 B8A16B D6BD7C EBD592 F6E7AD FCF3C8 FFFBE2
        var spark = new Coat(Stuff.Ember, 0xD4F6FF, Gloss: 0, Glow: .9f); // 3F6FB0 7CC4EE D4F6FF FFFFFF

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 8, -12), V(0, 9.6f, -8.6f), V(0, 10.8f, -3), V(0, 9.8f, 3), V(0, 8.6f, 7.6f)], [2.4f, 5.8f, 7, 6, 4.4f], [2.4f, 5.2f, 6.4f, 5.4f, 4.2f], slatefur); // quill.py:24 statling, painted there
        s.Loft([V(0, 9.86f, 6.4f), V(0, 10.34f, 8.66f), V(0, 10.04f, 11.65f), V(0, 8.74f, 14.53f), V(0, 7.83f, 16.65f), V(0, 7.62f, 17.74f)], [3.8f, 4.6f, 4.3f, 3, 2.3f, 1.5f], [3.8f, 4.5f, 4.2f, 3, 2.3f, 1.5f], slatefur, sq: 2.2f); // quill.py:27 statling, painted there
        s.Loft([V(2.2f, 12, 12.15f), V(3.3f, 11.72f, 13.42f), V(2.6f, 10.81f, 14.94f)], [.4f, .5f, .15f], [.3f, .35f, .1f], slatefur).Light(.1f).Pair(); // quill.py:30 statling
        s.Use("q00");
        s.Loft([V(-4.08f, 10.45f, -9.5f), V(-6.18f, 11.79f, -13.45f), V(-8.28f, 11.33f, -17.4f)], [.96f, 1.2f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(.13f, 13.1f, -9.5f), V(.08f, 15.13f, -14.66f), V(.04f, 15.06f, -19.82f)], [.96f, 1.2f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(3.95f, 10.75f, -9.5f), V(6.11f, 12.16f, -13.41f), V(8.26f, 11.78f, -17.32f)], [.96f, 1.2f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Use("q01");
        s.Loft([V(-2.53f, 12.36f, -9.5f), V(-3.84f, 14.3f, -14.09f), V(-5.15f, 14.3f, -18.68f)], [.96f, 1.2f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(2.46f, 12.4f, -9.5f), V(3.8f, 14.02f, -14.14f), V(5.13f, 13.7f, -18.78f)], [.96f, 1.2f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Use("q10");
        s.Loft([V(5.49f, 11.12f, -6), V(8.12f, 12.7f, -10.71f), V(10.75f, 12.11f, -15.42f)], [1.04f, 1.3f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f).Pair(); // quill.py:35 quill, painted there
        s.Loft([V(-1.72f, 14.98f, -6), V(-2.86f, 17.84f, -11.97f), V(-4.01f, 18.19f, -17.93f)], [1.04f, 1.3f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(4, 13.7f, -6), V(6.38f, 16.27f, -11.16f), V(8.76f, 16.49f, -16.32f)], [1.04f, 1.3f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Use("q11");
        s.Loft([V(-4.15f, 13.55f, -6), V(-6.3f, 16.03f, -11.28f), V(-8.44f, 16.17f, -16.56f)], [1.04f, 1.3f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(1.66f, 14.99f, -6), V(2.56f, 18.03f, -11.96f), V(3.45f, 18.54f, -17.92f)], [1.04f, 1.3f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Use("q20");
        s.Loft([V(-5.79f, 12.11f, -2), V(-8.35f, 14.25f, -6.99f), V(-10.91f, 14.11f, -11.98f)], [1.04f, 1.3f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(-1.5f, 15.95f, -2), V(-2.55f, 19.64f, -7.99f), V(-3.61f, 20.72f, -13.99f)], [1.04f, 1.3f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(4.42f, 14.35f, -2), V(6.69f, 17.48f, -7.35f), V(8.96f, 18.15f, -12.71f)], [1.04f, 1.3f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Use("q21");
        s.Loft([V(-4.26f, 14.51f, -2), V(-6.55f, 17.41f, -7.42f), V(-8.83f, 17.87f, -12.84f)], [1.04f, 1.3f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(1.68f, 15.9f, -2), V(2.71f, 19.89f, -7.88f), V(3.74f, 21.26f, -13.75f)], [1.04f, 1.3f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(5.76f, 12.21f, -2), V(8.35f, 14, -7.03f), V(10.94f, 13.51f, -12.07f)], [1.04f, 1.3f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Use("q30");
        s.Loft([V(-4.97f, 11.83f, 2.2f), V(-7.3f, 13.98f, -2.25f), V(-9.63f, 14.06f, -6.71f)], [1, 1.25f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(-.11f, 14.8f, 2.2f), V(-.09f, 18.89f, -3.06f), V(-.06f, 20.58f, -8.32f)], [1, 1.25f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(5.09f, 11.55f, 2.2f), V(7.39f, 13.61f, -2.29f), V(9.7f, 13.61f, -6.77f)], [1, 1.25f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Use("q31");
        s.Loft([V(-2.92f, 14.03f, 2.2f), V(-4.67f, 17.2f, -2.68f), V(-6.42f, 18.14f, -7.55f)], [1, 1.25f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(2.79f, 14.1f, 2.2f), V(4.48f, 17.6f, -2.55f), V(6.18f, 18.86f, -7.29f)], [1, 1.25f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Use("q40");
        s.Loft([V(3.3f, 11.67f, 6), V(4.65f, 13.71f, 2.94f), V(6, 14.31f, -.11f)], [.88f, 1.1f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f).Pair(); // quill.py:35 quill, painted there
        s.Loft([V(1.38f, 12.87f, 6), V(2.02f, 15.65f, 2.76f), V(2.66f, 16.88f, -.49f)], [.88f, 1.1f, .1f], null, quill, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Use("q41");
        s.Loft([V(-1.3f, 12.9f, 6), V(-1.9f, 15.53f, 2.67f), V(-2.51f, 16.62f, -.66f)], [.88f, 1.1f, .1f], null, quill, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Use("crest");
        s.Loft([V(1.6f, 13.87f, 10.54f), V(2.26f, 15.64f, 8.78f), V(2.93f, 16.5f, 7.01f)], [.58f, .72f, .1f], null, quill, up: V(0, .3f, 1)).Light(.05f).Pair(); // quill.py:35 quill, painted there
        s.Loft([V(0, 13.82f, 11.02f), V(0, 16.21f, 8.62f), V(0, 17.4f, 6.21f)], [.58f, .72f, .1f], null, quill, up: V(0, .3f, 1)).Light(.05f); // quill.py:35 quill, painted there
        s.Use("tail");
        s.Loft([V(.8f, 8, -11.2f), V(1.63f, 8.18f, -14.15f), V(2.45f, 7.11f, -17.11f)], [.68f, .85f, .1f], null, quill, up: V(0, .3f, 1)).Pair(); // quill.py:35 quill, painted there
        s.Loft([V(0, 8, -11.2f), V(0, 8.16f, -14.27f), V(0, 7.08f, -17.33f)], [.68f, .85f, .1f], null, quill, up: V(0, .3f, 1)); // quill.py:35 quill, painted there
        s.Use("leg-1True");
        s.Loft([V(-3.4f, 7.6f, 5.6f), V(-4.62f, 4.32f, 5.01f), V(-4.2f, 1.7f, 5.5f)], [2.5f, 2.1f, 1.55f], null, slatefur, up: V(0, 0, 1)).Light(-.03f); // quill.py:51 statling
        s.Loft([V(-4.2f, 1.4f, 4.5f), V(-4.2f, 1.45f, 6.4f), V(-4.2f, .9f, 7.9f)], [1.5f, 1.85f, 1.2f], [1.1f, 1.25f, .7f], pads).Light(.02f); // quill.py:51 statling
        s.Use("leg-1False");
        s.Loft([V(4.2f, 7.6f, -6.2f), V(5.42f, 4.32f, -4.68f), V(5, 1.7f, -5.7f)], [3.2f, 2.7f, 1.75f], null, slatefur, up: V(0, 0, 1)).Light(-.03f).Pair(); // quill.py:51 statling
        s.Loft([V(5, 1.4f, -6.7f), V(5, 1.45f, -4.8f), V(5, .9f, -3.3f)], [1.5f, 1.85f, 1.2f], [1.1f, 1.25f, .7f], pads).Light(.02f).Pair(); // quill.py:51 statling
        s.Use("leg1True");
        s.Loft([V(3.4f, 7.6f, 5.6f), V(4.62f, 4.32f, 5.74f), V(4.2f, 1.7f, 6.9f)], [2.5f, 2.1f, 1.55f], null, slatefur, up: V(0, 0, 1)).Light(-.03f); // quill.py:51 statling
        s.Loft([V(4.2f, 1.4f, 5.9f), V(4.2f, 1.45f, 7.8f), V(4.2f, .9f, 9.3f)], [1.5f, 1.85f, 1.2f], [1.1f, 1.25f, .7f], pads).Light(.02f); // quill.py:51 statling
        s.Use("leg1False");
        s.Use("spark");
        s.Loft([V(-3.61f, 20.72f, -13.99f), V(-4.14f, 22.35f, -12.23f)], [.34f, .34f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-4.14f, 22.35f, -12.23f), V(-5.23f, 20.73f, -11.62f)], [.34f, .34f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-5.23f, 20.73f, -11.62f), V(-4.74f, 20.45f, -9.84f)], [.34f, .34f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-4.74f, 20.45f, -9.84f), V(-7.66f, 21.01f, -8.88f)], [.34f, .34f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-7.66f, 21.01f, -8.88f), V(-6.42f, 18.14f, -7.55f)], [.34f, .34f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Use("rest");
        s.Alone(s.Ball(V(0, 8.36f, 17.81f), V(1.7f, 1.25f, 1.05f), snout)); // quill.py:28 statling
        s.Alone(s.Loft([V(-1.3f, 6.32f, 16.6f), V(0, 5.98f, 17.07f), V(1.3f, 6.32f, 16.6f)], [.15f, .32f, .15f], [.15f, .2f, .15f], eye).Light(-.2f)); // quill.py:28 statling
        s.Alone(s.Ball(V(3.35f, 10.13f, 13.21f), V(1.35f, 1.35f, 1.35f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(3.62f, 10.16f, 13.47f), V(1.15f, 1.07f, 1.15f), ice_eye).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(3.86f, 10.17f, 13.79f), V(.85f, .92f, .85f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(4.14f, 10.84f, 14.07f), V(.37f, .37f, .37f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Loft([V(3, 12.33f, 9.87f), V(4.3f, 13.74f, 9.81f), V(4.8f, 14.56f, 9.69f)], [1.4f, 1.55f, .5f], [.7f, .7f, .3f], slatefur, up: V(0, .1f, 1.01f)).Light(.06f).Pair()); // quill.py:31 statling, painted there
        s.Alone(s.Loft([V(-5.15f, 1, 7.6f), V(-5.3f, .95f, 8.7f), V(-5.35f, .3f, 9.6f)], [.42f, .24f, .06f], null, quilltip).Light(-.12f)); // quill.py:52 statling
        s.Alone(s.Loft([V(-4.2f, 1, 7.6f), V(-4.2f, .95f, 8.7f), V(-4.2f, .3f, 9.6f)], [.42f, .24f, .06f], null, quilltip).Light(-.12f)); // quill.py:52 statling
        s.Alone(s.Loft([V(-3.25f, 1, 7.6f), V(-3.1f, .95f, 8.7f), V(-3.05f, .3f, 9.6f)], [.42f, .24f, .06f], null, quilltip).Light(-.12f)); // quill.py:52 statling
        s.Alone(s.Loft([V(5.95f, 1, -3.6f), V(6.1f, .95f, -2.5f), V(6.15f, .3f, -1.6f)], [.42f, .24f, .06f], null, quilltip).Light(-.12f).Pair()); // quill.py:52 statling
        s.Alone(s.Loft([V(5, 1, -3.6f), V(5, .95f, -2.5f), V(5, .3f, -1.6f)], [.42f, .24f, .06f], null, quilltip).Light(-.12f).Pair()); // quill.py:52 statling
        s.Alone(s.Loft([V(4.05f, 1, -3.6f), V(3.9f, .95f, -2.5f), V(3.85f, .3f, -1.6f)], [.42f, .24f, .06f], null, quilltip).Light(-.12f).Pair()); // quill.py:52 statling
        s.Alone(s.Loft([V(3.25f, 1, 9), V(3.1f, .95f, 10.1f), V(3.05f, .3f, 11)], [.42f, .24f, .06f], null, quilltip).Light(-.12f)); // quill.py:52 statling
        s.Alone(s.Loft([V(4.2f, 1, 9), V(4.2f, .95f, 10.1f), V(4.2f, .3f, 11)], [.42f, .24f, .06f], null, quilltip).Light(-.12f)); // quill.py:52 statling
        s.Alone(s.Loft([V(5.15f, 1, 9), V(5.3f, .95f, 10.1f), V(5.35f, .3f, 11)], [.42f, .24f, .06f], null, quilltip).Light(-.12f)); // quill.py:52 statling
    }
}
