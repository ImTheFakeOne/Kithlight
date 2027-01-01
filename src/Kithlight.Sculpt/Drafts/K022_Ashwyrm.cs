using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Ashwyrm
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(22)] public static void Make(Sculpt s)
    {
        var char_ = new Coat(Stuff.Skin, 0x644E4B, 0x3A2B2F, Gloss: .16f); // 0D090C 1C1418 2A1E23 3A2B2F 4E3B3D 644E4B 7D655C 9A8171 B8A08A
        var dread = new Coat(Stuff.Skin, 0x715493, 0x483369, Gloss: .25f); // 140D22 2A1C42 382755 483369 5B417D 715493 8A6CA9 A487BE C0A6D2
        var ashbelly = new Coat(Stuff.WetSkin, 0xB18467, 0x7B5548, Gloss: 0); // 1C1216 46302C 604239 7B5548 966C56 B18467 CB9E7B DDB690 ECCFA6
        var wyrmpit = new Coat(Stuff.Skin, 0x191015, 0x0E080B, Gloss: 0); // 080508 0E080B 191015 291A1E
        var wyrmeye = new Coat(Stuff.Ember, 0xFFCD69, Gloss: 0, Glow: .9f); // 3A1010 D0501C F39622 FFCD69 FFF6C0
        var ember2 = new Coat(Stuff.Ember, 0xFFCC63, Gloss: 0, Glow: .9f); // 4A1118 8F2219 C13B1A E65F1E FA8729 FFAB3E FFCC63 FFE48D FFF3B8

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("body");
        s.Loft([V(-14.15f, 2.39f, 4.12f), V(-8.51f, 2.48f, 10.75f), V(-.34f, 2.57f, 13.07f), V(7.55f, 2.65f, 10.53f), V(12.56f, 2.74f, 4.19f), V(13.18f, 2.83f, -3.66f), V(9.44f, 2.92f, -10.34f), V(2.8f, 3.01f, -13.72f), V(-4.39f, 3.09f, -12.86f), V(-9.73f, 3.18f, -8.29f), V(-11.57f, 3.27f, -1.71f), V(-9.5f, 3.76f, 4.57f), V(-4.45f, 4.66f, 8.52f), V(1.72f, 5.56f, 8.93f), V(6.85f, 6.46f, 5.92f), V(9.32f, 7.36f, .79f), V(8.54f, 7.78f, -4.59f), V(5.07f, 8.21f, -8.43f), V(.28f, 8.63f, -9.62f), V(-4.1f, 9.05f, -8.01f), V(-6.69f, 9.48f, -4.44f), V(-6.83f, 9.9f, -.28f), V(-4.75f, 10.32f, 3.03f), V(-1.4f, 10.75f, 4.49f), V(1.94f, 11.17f, 3.87f), V(4.17f, 11.59f, 1.65f), V(1.25f, 17.57f, 1.87f), V(0, 24.38f, -1.66f), V(0, 29.9f, 2.39f)], [.37f, .92f, 1.47f, 2.02f, 2.23f, 2.43f, 2.63f, 2.84f, 3.04f, 3.24f, 3.45f, 3.65f, 3.85f, 3.96f, 3.96f, 3.96f, 3.96f, 3.96f, 3.96f, 3.96f, 3.96f, 3.96f, 3.96f, 3.96f, 3.96f, 3.96f, 3.13f, 2.76f, 2.58f], [.35f, .86f, 1.38f, 1.9f, 2.09f, 2.28f, 2.48f, 2.67f, 2.86f, 3.05f, 3.24f, 3.43f, 3.62f, 3.72f, 3.72f, 3.72f, 3.72f, 3.72f, 3.72f, 3.72f, 3.72f, 3.72f, 3.72f, 3.72f, 3.72f, 3.72f, 2.94f, 2.59f, 2.42f], char_); // ashwyrm.py:32 ashwyrm, painted there
        s.Use("head");
        s.Loft([V(0, 29.85f, -.29f), V(0, 30.52f, 2.43f), V(0, 30.46f, 5.11f), V(0, 29.54f, 8.36f), V(0, 28.64f, 11.4f), V(0, 28.37f, 12.42f)], [2.21f, 3.68f, 3.96f, 2.94f, 2.02f, 1.1f], [2.21f, 2.58f, 2.48f, 1.84f, 1.2f, .74f], char_, up: V(0, 1, .06f), sq: 2.4f).Light(.05f); // ashwyrm.py:39 ashwyrm, painted there
        s.Loft([V(1.65f, 32.27f, 7.7f), V(3.61f, 32.78f, 6.07f), V(4.74f, 31.82f, 3.13f)], [.55f, .92f, .46f], [.46f, .69f, .37f], char_, up: V(0, 1, .06f)).Light(.08f).Pair(); // ashwyrm.py:43 ashwyrm
        s.Use("eye-1.06.71");
        s.Loft([V(-2.16f, 31.78f, 7.22f), V(-2.47f, 31.57f, 6.83f), V(-2.79f, 31.35f, 6.44f), V(-3.1f, 31.14f, 6.05f), V(-3.41f, 30.92f, 5.66f), V(-3.72f, 30.71f, 5.27f), V(-4.03f, 30.49f, 4.88f)], [0, .51f, .65f, .69f, .65f, .51f, 0], [0, 1.05f, 1.32f, 1.4f, 1.32f, 1.05f, 0], wyrmpit, up: V(-.02f, .88f, -.47f)); // anatomy.py:12 lambda
        s.Use("eye1.06.71");
        s.Loft([V(4.03f, 30.49f, 4.88f), V(3.72f, 30.71f, 5.27f), V(3.41f, 30.92f, 5.66f), V(3.1f, 31.14f, 6.05f), V(2.79f, 31.35f, 6.44f), V(2.47f, 31.57f, 6.83f), V(2.16f, 31.78f, 7.22f)], [0, .51f, .65f, .69f, .65f, .51f, 0], [0, 1.05f, 1.32f, 1.4f, 1.32f, 1.05f, 0], wyrmpit, up: V(.02f, .88f, -.47f)); // anatomy.py:12 lambda
        s.Use("rest");
        s.Alone(s.Loft([V(3.93f, 4.12f, 12.3f), V(3.59f, 5.49f, 12.41f), V(2.61f, 6.39f, 12.74f)], [.6f, .34f, .09f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(13.33f, 4.76f, 1.09f), V(13.29f, 6.08f, 1.43f), V(13.16f, 6.94f, 2.42f)], [.79f, .45f, .12f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(7.75f, 5.26f, -11.68f), V(8.21f, 7.35f, -11.38f), V(9.54f, 8.74f, -10.5f)], [.92f, .53f, .14f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(-5.48f, 5.76f, -12.31f), V(-5.08f, 7.5f, -12.54f), V(-3.93f, 8.66f, -13.21f)], [1.05f, .6f, .16f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(-11.56f, 6.26f, -1.41f), V(-11.61f, 8.93f, -2.21f), V(-11.75f, 10.63f, -4.31f)], [1.18f, .68f, .18f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(-5.15f, 7.89f, 8.23f), V(-5.95f, 9.98f, 7.89f), V(-7.65f, 11.18f, 7.19f)], [1.31f, .75f, .2f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(5.81f, 9.68f, 6.89f), V(4.89f, 12.61f, 7.71f), V(2.95f, 14.29f, 9.44f)], [1.35f, .77f, .2f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(9.09f, 11.08f, -3.02f), V(9.29f, 13.29f, -2.33f), V(9.77f, 14.67f, -.61f)], [1.35f, .77f, .2f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(2.42f, 11.86f, -9.44f), V(3.44f, 14.87f, -9.26f), V(5.88f, 16.72f, -8.83f)], [1.35f, .77f, .2f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(-5.5f, 12.65f, -6.62f), V(-5.05f, 14.85f, -7.25f), V(-3.99f, 16.19f, -8.74f)], [1.35f, .77f, .2f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(-6.4f, 13.45f, .86f), V(-6.94f, 16.44f, -.1f), V(-8.16f, 18.24f, -2.29f)], [1.35f, .77f, .2f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(-.43f, 11.99f, 1.3f), V(-.99f, 12.67f, -.79f), V(-2.66f, 12.96f, -2.1f)], [1.35f, .77f, .2f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(3.96f, 13.35f, -1.51f), V(4.23f, 13.64f, -4.31f), V(5.06f, 12.23f, -6.16f)], [1.3f, .75f, .19f], null, dread)); // ashwyrm.py:36 ashwyrm
        s.Alone(s.Loft([V(0, 28.24f, 2.5f), V(0, 27.37f, 6.78f), V(0, 27.43f, 10.91f)], [3.13f, 2.48f, 1.1f], [1.38f, .92f, .55f], ashbelly, up: V(0, 1, .06f)).Light(-.08f)); // ashwyrm.py:40 ashwyrm
        s.Alone(s.Loft([V(-2.83f, 31.49f, 7.24f), V(-3.05f, 31.34f, 6.97f), V(-3.27f, 31.18f, 6.69f), V(-3.49f, 31.03f, 6.42f), V(-3.71f, 30.88f, 6.14f), V(-3.93f, 30.73f, 5.87f), V(-4.15f, 30.58f, 5.59f)], [0, .36f, .46f, .48f, .46f, .36f, 0], [0, .57f, .72f, .77f, .72f, .57f, 0], wyrmeye, up: V(-.02f, .88f, -.47f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(3.75f, 30.55f, 6.9f), V(3.77f, 31.12f, 6.6f), V(3.79f, 31.69f, 6.3f)], [.05f, .3f, .05f], null, wyrmpit, up: V(.57f, -.39f, -.72f)).Pair()); // anatomy.py:18 eye
        s.Alone(s.Ball(V(.82f, 29.43f, 11.86f), V(.29f, .28f, .33f), wyrmpit).Pair()); // ashwyrm.py:43 ashwyrm
        s.Alone(s.Loft([V(2.29f, 31.98f, 2.22f), V(3.91f, 35.79f, -.44f), V(5.34f, 40.58f, -2.71f)], [1.24f, .99f, .52f], null, char_, up: V(.01f, 0, 1), sq: 2.6f).Pair()); // ashwyrm.py:45 ashwyrm, painted there
        s.Alone(s.Loft([V(3.6f, 30.7f, 2.36f), V(6.33f, 31.65f, .23f), V(8.64f, 33.42f, -1.51f)], [.97f, .77f, .41f], null, char_, up: V(.01f, 0, 1), sq: 2.6f).Pair()); // ashwyrm.py:45 ashwyrm, painted there
        s.Alone(s.Loft([V(4.15f, 30.58f, 5.59f), V(3.93f, 30.73f, 5.87f), V(3.71f, 30.88f, 6.14f), V(3.49f, 31.03f, 6.42f), V(3.27f, 31.18f, 6.69f), V(3.05f, 31.34f, 6.97f), V(2.83f, 31.49f, 7.24f)], [0, .36f, .46f, .48f, .46f, .36f, 0], [0, .57f, .72f, .77f, .72f, .57f, 0], wyrmeye, up: V(.02f, .88f, -.47f))); // anatomy.py:12 lambda
        s.Alone(s.Ball(V(7.73f, 6.62f, -10.59f), V(.51f, .51f, .51f), ember2).Light(.05f)); // ashwyrm.py:53 ashwyrm
        s.Alone(s.Ball(V(-10.71f, 9.11f, .78f), V(.45f, .45f, .45f), ember2).Light(.05f)); // ashwyrm.py:53 ashwyrm
        s.Alone(s.Ball(V(7.45f, 14.64f, 2.55f), V(.39f, .39f, .39f), ember2).Light(.05f)); // ashwyrm.py:53 ashwyrm
        s.Alone(s.Ball(V(-1.07f, 18.62f, -8.91f), V(.33f, .33f, .33f), ember2).Light(.05f)); // ashwyrm.py:53 ashwyrm
        s.Alone(s.Ball(V(-4.06f, 22.37f, 5.3f), V(.27f, .27f, .27f), ember2).Light(.05f)); // ashwyrm.py:53 ashwyrm
    }
}
