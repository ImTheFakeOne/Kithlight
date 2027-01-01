using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Wellsprig
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(49)] public static void Make(Sculpt s)
    {
        var calf = new Coat(Stuff.Skin, 0x6A909E, 0x385874, Gloss: .2f); // 101A2C 1B2C44 28405C 385874 4D738A 6A909E 8FAFB0 B8CDC0 E0EAD4
        var belly = new Coat(Stuff.WetSkin, 0xBABAA2, 0x838D86, Gloss: 0); // 232A38 4A5560 667274 838D86 9FA595 BABAA2 D3CEAF E5DEBE F4ECCE
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var leaf_eye = new Coat(Stuff.Ember, 0x86B83C, Gloss: 0, Glow: .9f); // 3F6A2C 3F6A2C 86B83C D5EF7A
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var tusk = new Coat(Stuff.Horn, 0xD4C299, 0xB6A180, Gloss: 0); // 2A2024 6D5A50 937E68 B6A180 D4C299 E9DBB5 F8EFD2
        var lily = new Coat(Stuff.Leaf, 0x679E48, 0x336D39, Gloss: 0); // 0E211E 1A3D2C 255433 336D39 49863F 679E48 8DB654 B3CC6A D6DD8C
        var lotus = new Coat(Stuff.Skin, 0xE18BA0, 0xB95077, Gloss: 0); // 4A1836 7E2C52 9D3B64 B95077 D06D8C E18BA0 EDAAB3 F7C8C7 FDE4DA
        var weed = new Coat(Stuff.Skin, 0x518047, 0x2B5539, Gloss: 0); // 0C1C1A 173228 204331 2B5539 3B6A41 518047 6E964C 8EAB57 B0BF66
        var coin = new Coat(Stuff.Skin, 0xF1C254, 0xC58729, Gloss: .4f); // 3A200F 7A4818 A1671F C58729 DEA638 F1C254 FDDA78 FFEAA2 FFF6CC

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("body");
        s.Loft([V(0, 8.5f, -17.75f), V(0, 8.5f, -13.5f), V(0, 8.5f, -8.25f), V(0, 8.5f, -1.25f), V(0, 8.5f, 5.25f), V(0, 8.5f, 10.75f)], [1.51f, 2.65f, 5.04f, 6.3f, 5.86f, 4.16f], [1.18f, 2.12f, 4.48f, 5.9f, 5.61f, 4.37f], calf, sq: 2.15f); // seacow.py:56 seacow, painted there
        s.Use("tail");
        s.Loft([V(0, 8.5f, -15.75f), V(0, 8.5f, -18.75f), V(0, 8.5f, -22), V(0, 8.5f, -25.25f), V(0, 8.5f, -27.25f)], [1.51f, 3.91f, 5.29f, 4.16f, .76f], [1.01f, .63f, .5f, .38f, .19f], calf).Light(.03f); // seacow.py:57 seacow, painted there
        s.Use("head");
        s.Loft([V(0, 9.53f, 7.04f), V(0, 10.15f, 10.48f), V(0, 9.73f, 13.64f), V(0, 8.16f, 16.51f), V(0, 7.08f, 18.35f), V(0, 6.81f, 19.19f)], [4.88f, 4.98f, 4.56f, 3.71f, 3.07f, 1.8f], [4.66f, 4.77f, 4.35f, 3.39f, 2.65f, 1.59f], calf, sq: 2.25f); // seacow.py:60 seacow, painted there
        s.Loft([V(2.86f, 12, 12.94f), V(4.19f, 11.48f, 14.4f), V(3.39f, 10.19f, 16.22f)], [.64f, 1.01f, .32f], [.48f, .64f, .21f], calf).Light(.08f).Pair(); // seacow.py:63 seacow
        s.Use("muzzle");
        s.Ball(V(2.01f, 6.38f, 17.67f), V(2.28f, 2.01f, 1.86f), belly).Pair(); // seacow.py:62 seacow, painted there
        s.Use("flip-1");
        s.Loft([V(4.54f, 6.26f, 6.25f), V(7.81f, 4.61f, 5), V(9.63f, 3.46f, 3.05f), V(10.84f, 2.68f, 1.74f)], [2.19f, 2.57f, 2.38f, .95f], [1.6f, 1, .75f, .4f], calf, up: V(.3f, 1, .1f)).Light(.03f).Pair(); // seacow.py:67 seacow
        s.Use("flip1");
        s.Use("pad0");
        s.Net(9, [.21f, 14.82f, 10.58f, .21f, 14.82f, 10.58f, .21f, 14.82f, 10.58f, .21f, 14.82f, 10.58f, .21f, 14.82f, 10.58f, .21f, 14.82f, 10.58f, .21f, 14.82f, 10.58f, .21f, 14.82f, 10.58f, .21f, 14.82f, 10.58f, -.41f, 14.68f, 9.78f, -.77f, 14.71f, 10.48f, -.67f, 14.79f, 11.14f, -.12f, 14.88f, 11.51f, .67f, 14.96f, 11.5f, 1.17f, 14.95f, 10.88f, 1.15f, 14.88f, 10.22f, .74f, 14.79f, 9.7f, -.04f, 14.7f, 9.63f, -.72f, 14.62f, 9.38f, -1.26f, 14.67f, 10.43f, -1.11f, 14.78f, 11.42f, -.29f, 14.92f, 11.97f, .9f, 15.04f, 11.96f, 1.65f, 15.02f, 11.03f, 1.62f, 14.92f, 10.04f, 1, 14.78f, 9.26f, -.17f, 14.65f, 9.16f, -1.35f, 14.52f, 8.58f, -2.24f, 14.6f, 10.33f, -2, 14.79f, 11.97f, -.62f, 15.02f, 12.89f, 1.35f, 15.22f, 12.88f, 2.61f, 15.19f, 11.32f, 2.56f, 15.02f, 9.67f, 1.53f, 14.79f, 8.37f, -.42f, 14.58f, 8.21f, -1.66f, 14.49f, 8.18f, -2.73f, 14.59f, 10.28f, -2.44f, 14.82f, 12.25f, -.79f, 15.1f, 13.35f, 1.57f, 15.34f, 13.34f, 3.09f, 15.3f, 11.47f, 3.02f, 15.09f, 9.49f, 1.79f, 14.81f, 7.93f, -.55f, 14.56f, 7.73f, -2.3f, 14.49f, 7.37f, -3.73f, 14.63f, 10.16f, -3.34f, 14.93f, 12.79f, -1.13f, 15.3f, 14.26f, 2.02f, 15.61f, 14.24f, 4.04f, 15.57f, 11.75f, 3.95f, 15.29f, 9.11f, 2.3f, 14.92f, 7.03f, -.82f, 14.58f, 6.77f, -2.94f, 14.58f, 6.55f, -4.73f, 14.75f, 10.04f, -4.24f, 15.13f, 13.33f, -1.49f, 15.59f, 15.16f, 2.45f, 15.99f, 15.14f, 4.98f, 15.93f, 12.03f, 4.86f, 15.58f, 8.73f, 2.81f, 15.12f, 6.13f, -1.09f, 14.69f, 5.8f, -3.27f, 14.67f, 6.14f, -5.23f, 14.85f, 9.98f, -4.7f, 15.27f, 13.59f, -1.67f, 15.78f, 15.61f, 2.66f, 16.21f, 15.59f, 5.44f, 16.15f, 12.16f, 5.32f, 15.77f, 8.53f, 3.06f, 15.26f, 5.67f, -1.23f, 14.79f, 5.31f, -3.93f, 14.94f, 5.3f, -6.25f, 15.16f, 9.84f, -5.62f, 15.65f, 14.11f, -2.04f, 16.25f, 16.5f, 3.08f, 16.76f, 16.47f, 6.36f, 16.69f, 12.42f, 6.22f, 16.24f, 8.13f, 3.55f, 15.63f, 4.75f, -1.52f, 15.08f, 4.33f], lily); // seacow.py:18 lilypad, painted there
        s.Use("lily01");
        s.Loft([V(.71f, 20.42f, 10.29f), V(.71f, 22.34f, 11.04f), V(.71f, 24.3f, 11.72f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(0, 1, -.6f)); // seacow.py:25 lily
        s.Loft([V(.93f, 20.42f, 10.2f), V(1.46f, 22.34f, 10.73f), V(1.94f, 24.3f, 11.21f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(-.42f, 1, -.42f)); // seacow.py:25 lily
        s.Loft([V(1.02f, 20.42f, 9.98f), V(1.77f, 22.34f, 9.98f), V(2.45f, 24.3f, 9.98f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(-.6f, 1, 0)); // seacow.py:25 lily
        s.Loft([V(.93f, 20.42f, 9.76f), V(1.46f, 22.34f, 9.23f), V(1.94f, 24.3f, 8.75f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(-.42f, 1, .42f)); // seacow.py:25 lily
        s.Loft([V(.71f, 20.42f, 9.67f), V(.71f, 22.34f, 8.92f), V(.71f, 24.3f, 8.24f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(0, 1, .6f)); // seacow.py:25 lily
        s.Loft([V(.49f, 20.42f, 9.76f), V(-.04f, 22.34f, 9.23f), V(-.52f, 24.3f, 8.75f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(.42f, 1, .42f)); // seacow.py:25 lily
        s.Loft([V(.4f, 20.42f, 9.98f), V(-.35f, 22.34f, 9.98f), V(-1.03f, 24.3f, 9.98f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(.6f, 1, 0)); // seacow.py:25 lily
        s.Loft([V(.49f, 20.42f, 10.2f), V(-.04f, 22.34f, 10.73f), V(-.52f, 24.3f, 11.21f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(.42f, 1, -.42f)); // seacow.py:25 lily
        s.Use("lily11");
        s.Loft([V(.85f, 20.42f, 10.26f), V(1.05f, 22.09f, 10.68f), V(1.24f, 23.85f, 11.08f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(-.26f, 1, -.54f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(1.02f, 20.42f, 10.05f), V(1.47f, 22.09f, 10.15f), V(1.9f, 23.85f, 10.25f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(-.58f, 1, -.13f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(.96f, 20.42f, 9.79f), V(1.32f, 22.09f, 9.5f), V(1.67f, 23.85f, 9.22f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(-.47f, 1, .37f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(.71f, 20.42f, 9.67f), V(.71f, 22.09f, 9.21f), V(.71f, 23.85f, 8.76f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(0, 1, .6f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(.47f, 20.42f, 9.79f), V(.11f, 22.09f, 9.5f), V(-.24f, 23.85f, 9.22f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(.47f, 1, .37f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(.41f, 20.42f, 10.05f), V(-.04f, 22.09f, 10.15f), V(-.48f, 23.85f, 10.25f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(.58f, 1, -.13f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(.58f, 20.42f, 10.26f), V(.38f, 22.09f, 10.68f), V(.18f, 23.85f, 11.08f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(.26f, 1, -.54f)).Light(.05f); // seacow.py:25 lily
        s.Use("lily21");
        s.Loft([V(1.01f, 20.42f, 10.08f), V(1.17f, 21.65f, 10.13f), V(1.36f, 23.04f, 10.19f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(-.57f, 1, -.19f)).Light(.1f); // seacow.py:25 lily
        s.Loft([V(.9f, 20.42f, 9.73f), V(.99f, 21.65f, 9.59f), V(1.12f, 23.04f, 9.43f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(-.35f, 1, .49f)).Light(.1f); // seacow.py:25 lily
        s.Loft([V(.53f, 20.42f, 9.73f), V(.43f, 21.65f, 9.59f), V(.31f, 23.04f, 9.43f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(.35f, 1, .49f)).Light(.1f); // seacow.py:25 lily
        s.Loft([V(.42f, 20.42f, 10.08f), V(.25f, 21.65f, 10.13f), V(.06f, 23.04f, 10.19f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(.57f, 1, -.19f)).Light(.1f); // seacow.py:25 lily
        s.Loft([V(.71f, 20.42f, 10.29f), V(.71f, 21.65f, 10.46f), V(.71f, 23.04f, 10.67f)], [.39f, .98f, .1f], [.23f, .35f, .06f], lotus, up: V(0, 1, -.6f)).Light(.1f); // seacow.py:25 lily
        s.Use("coin");
        s.Loft([V(0, 12.75f, 16.44f), V(0, 13.31f, 17.02f), V(0, 13.41f, 17.13f), V(0, 13.44f, 17.16f)], [2.6f, 2.6f, 2.24f, .02f], null, coin, up: V(0, 1, .01f)).Light(-.14f); // seacow.py:78 lambda
        s.Use("rest");
        s.Alone(s.Ball(V(1.01f, 8.92f, 18.64f), V(.55f, .42f, .53f), eye).Light(-.4f).Pair()); // seacow.py:62 seacow
        s.Alone(s.Ball(V(3.98f, 10.05f, 14.41f), V(1.4f, 1.4f, 1.4f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(4.28f, 10.09f, 14.65f), V(1.2f, 1.12f, 1.2f), leaf_eye).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(4.54f, 10.12f, 14.96f), V(.88f, .96f, .88f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(4.85f, 10.84f, 15.23f), V(.39f, .39f, .39f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Ball(V(10.65f, 2.8f, 1.1f), V(.42f, .36f, .42f), tusk).Light(-.05f).Pair()); // seacow.py:68 seacow
        s.Alone(s.Ball(V(10.9f, 2.64f, 1.68f), V(.42f, .36f, .42f), tusk).Light(-.05f).Pair()); // seacow.py:68 seacow
        s.Alone(s.Ball(V(10.65f, 2.8f, 2.8f), V(.42f, .36f, .42f), tusk).Light(-.05f).Pair()); // seacow.py:68 seacow
        s.Alone(s.Loft([V(.21f, 15.22f, 10.58f), V(-.14f, 18.02f, 10.28f), V(.71f, 20.82f, 9.98f)], [.62f, .5f, .55f], null, lily).Light(.08f)); // seacow.py:76 hat
        s.Alone(s.Loft([V(-2.6f, 12.26f, 8.56f), V(-3.98f, 12.33f, 9.58f), V(-4.83f, 12.41f, 10.95f), V(-5.02f, 12.5f, 12.48f), V(-4.52f, 12.6f, 13.96f), V(-3.41f, 12.67f, 15.19f), V(-1.83f, 12.72f, 16), V(0, 12.74f, 16.29f), V(1.83f, 12.72f, 16), V(3.41f, 12.67f, 15.19f), V(4.52f, 12.6f, 13.96f), V(5.02f, 12.5f, 12.48f), V(4.83f, 12.41f, 10.95f), V(3.98f, 12.33f, 9.58f), V(2.6f, 12.26f, 8.56f)], [.5f, .5f, .5f, .5f, .5f, .5f, .5f, .5f, .5f, .5f, .5f, .5f, .5f, .5f, .5f], null, weed)); // seacow.py:77 hat
    }
}
