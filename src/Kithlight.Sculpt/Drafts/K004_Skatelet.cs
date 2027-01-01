using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Skatelet
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(4)] public static void Make(Sculpt s)
    {
        var ray = new Coat(Stuff.Skin, 0x3883A5, 0x204C77, Gloss: .22f); // 0D1830 13264A 193760 204C77 29658F 3883A5 56A5B8 85C9C9 C2E8DC
        var raypale = new Coat(Stuff.Skin, 0xB1C8C8, 0x7693A2, Gloss: 0); // 1C2C46 3D5672 59758A 7693A2 94AFB7 B1C8C8 CDDED5 E3ECDF F5F7E8
        var rayrim = new Coat(Stuff.Skin, 0xDA943D, 0xAA5D2B, Gloss: .14f); // 40201E 6D3524 8C4727 AA5D2B C47831 DA943D EBAE52 F7C977 FFE2A0
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var amber = new Coat(Stuff.Ember, 0xE79A2C, Gloss: 0, Glow: .9f); // A8551C A8551C E79A2C FFD56A
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("disc");
        s.Net(9, [-26.9f, 10.25f, -2.04f, -20.29f, 10.08f, 3.86f, -13.6f, 10.56f, 9.3f, -6.84f, 10.53f, 13.03f, 0, 10.5f, 20.07f, 6.84f, 10.53f, 13.03f, 13.6f, 10.56f, 9.3f, 20.29f, 10.08f, 3.86f, 26.9f, 10.25f, -2.04f, -26.9f, 10.31f, -2.31f, -20.29f, 10.3f, 2.55f, -13.6f, 10.99f, 6.88f, -6.84f, 12.01f, 10.03f, 0, 14.26f, 16.21f, 6.84f, 12.01f, 10.03f, 13.6f, 10.99f, 6.88f, 20.29f, 10.3f, 2.55f, 26.9f, 10.31f, -2.31f, -26.9f, 10.36f, -2.63f, -20.29f, 10.46f, .99f, -13.6f, 11.29f, 4, -6.84f, 13.21f, 6.46f, 0, 17.41f, 11.64f, 6.84f, 13.21f, 6.46f, 13.6f, 11.29f, 4, 20.29f, 10.46f, .99f, 26.9f, 10.36f, -2.63f, -26.9f, 10.39f, -2.9f, -20.29f, 10.51f, -.31f, -13.6f, 11.34f, 1.6f, -6.84f, 13.68f, 3.5f, 0, 18.8f, 7.89f, 6.84f, 13.68f, 3.5f, 13.6f, 11.34f, 1.6f, 20.29f, 10.51f, -.31f, 26.9f, 10.39f, -2.9f, -26.9f, 10.4f, -3.23f, -20.29f, 10.45f, -1.86f, -13.6f, 11.19f, -1.27f, -6.84f, 13.63f, -.01f, 0, 19.02f, 3.46f, 6.84f, 13.63f, -.01f, 13.6f, 11.19f, -1.27f, 20.29f, 10.45f, -1.86f, 26.9f, 10.4f, -3.23f, -26.9f, 10.39f, -3.49f, -20.29f, 10.32f, -3.15f, -13.6f, 10.88f, -3.64f, -6.84f, 13.1f, -2.91f, 0, 18.03f, -.17f, 6.84f, 13.1f, -2.91f, 13.6f, 10.88f, -3.64f, 20.29f, 10.32f, -3.15f, 26.9f, 10.39f, -3.49f, -26.9f, 10.37f, -3.76f, -20.29f, 10.11f, -4.43f, -13.6f, 10.41f, -6.02f, -6.84f, 12.14f, -5.79f, 0, 16.02f, -3.75f, 6.84f, 12.14f, -5.79f, 13.6f, 10.41f, -6.02f, 20.29f, 10.11f, -4.43f, 26.9f, 10.37f, -3.76f, -26.9f, 10.33f, -4.08f, -20.29f, 9.78f, -5.97f, -13.6f, 9.68f, -8.85f, -6.84f, 10.49f, -9.22f, 0, 12.44f, -7.98f, 6.84f, 10.49f, -9.22f, 13.6f, 9.68f, -8.85f, 20.29f, 9.78f, -5.97f, 26.9f, 10.33f, -4.08f, -26.9f, 10.29f, -4.34f, -20.29f, 9.46f, -7.25f, -13.6f, 9, -11.21f, -6.84f, 8.9f, -12.07f, 0, 8.93f, -11.49f, 6.84f, 8.9f, -12.07f, 13.6f, 9, -11.21f, 20.29f, 9.46f, -7.25f, 26.9f, 10.29f, -4.34f], ray); // ray.py:20 skatelet, painted there
        s.Loft([V(0, 10.5f, -8.06f), V(-.19f, 10.67f, -13.68f), V(-.68f, 11.33f, -19.32f), V(-1.28f, 12.49f, -24.98f), V(-1.73f, 14.14f, -30.67f), V(-1.78f, 16.29f, -36.38f)], [2.5f, 1.7f, 1.25f, 1, .85f, .6f], [2.2f, 1.5f, 1.2f, 1, .85f, .6f], ray).Light(.02f); // ray.py:24 skatelet, painted there
        s.Loft([V(3.4f, 13.03f, 4.43f), V(4, 15.09f, 6.73f), V(4.1f, 13.59f, 9.61f)], [1.4f, 1.9f, .9f], [1, 1.45f, .7f], ray).Light(.05f).Pair(); // ray.py:30 skatelet
        s.Use("under");
        s.Net(9, [-26.9f, 10.25f, -2.04f, -20.29f, 10.08f, 3.86f, -13.6f, 10.56f, 9.3f, -6.84f, 10.53f, 13.03f, 0, 10.5f, 20.07f, 6.84f, 10.53f, 13.03f, 13.6f, 10.56f, 9.3f, 20.29f, 10.08f, 3.86f, 26.9f, 10.25f, -2.04f, -26.9f, 10.23f, -2.31f, -20.29f, 9.84f, 2.58f, -13.6f, 10.06f, 6.93f, -6.84f, 9.63f, 10.15f, 0, 8.67f, 16.49f, 6.84f, 9.63f, 10.15f, 13.6f, 10.06f, 6.93f, 20.29f, 9.84f, 2.58f, 26.9f, 10.23f, -2.31f, -26.9f, 10.21f, -2.63f, -20.29f, 9.61f, 1.03f, -13.6f, 9.57f, 4.08f, -6.84f, 8.79f, 6.68f, 0, 7.03f, 12.15f, 6.84f, 8.79f, 6.68f, 13.6f, 9.57f, 4.08f, 20.29f, 9.61f, 1.03f, 26.9f, 10.21f, -2.63f, -26.9f, 10.2f, -2.89f, -20.29f, 9.47f, -.25f, -13.6f, 9.26f, 1.7f, -6.84f, 8.31f, 3.77f, 0, 6.18f, 8.52f, 6.84f, 8.31f, 3.77f, 13.6f, 9.26f, 1.7f, 20.29f, 9.47f, -.25f, 26.9f, 10.2f, -2.89f, -26.9f, 10.21f, -3.22f, -20.29f, 9.36f, -1.8f, -13.6f, 9, -1.16f, -6.84f, 8, .28f, 0, 5.78f, 4.12f, 6.84f, 8, .28f, 13.6f, 9, -1.16f, 20.29f, 9.36f, -1.8f, 26.9f, 10.21f, -3.22f, -26.9f, 10.22f, -3.48f, -20.29f, 9.32f, -3.1f, -13.6f, 8.88f, -3.54f, -6.84f, 7.96f, -2.65f, 0, 5.94f, .44f, 6.84f, 7.96f, -2.65f, 13.6f, 8.88f, -3.54f, 20.29f, 9.32f, -3.1f, 26.9f, 10.22f, -3.48f, -26.9f, 10.23f, -3.75f, -20.29f, 9.33f, -4.39f, -13.6f, 8.84f, -5.94f, -6.84f, 8.1f, -5.58f, 0, 6.52f, -3.27f, 6.84f, 8.1f, -5.58f, 13.6f, 8.84f, -5.94f, 20.29f, 9.33f, -4.39f, 26.9f, 10.23f, -3.75f, -26.9f, 10.26f, -4.08f, -20.29f, 9.39f, -5.95f, -13.6f, 8.9f, -8.81f, -6.84f, 8.48f, -9.12f, 0, 7.71f, -7.75f, 6.84f, 8.48f, -9.12f, 13.6f, 8.9f, -8.81f, 20.29f, 9.39f, -5.95f, 26.9f, 10.26f, -4.08f, -26.9f, 10.29f, -4.34f, -20.29f, 9.46f, -7.25f, -13.6f, 9, -11.21f, -6.84f, 8.9f, -12.07f, 0, 8.93f, -11.49f, 6.84f, 8.9f, -12.07f, 13.6f, 9, -11.21f, 20.29f, 9.46f, -7.25f, 26.9f, 10.29f, -4.34f], raypale).Light(-.08f); // ray.py:20 skatelet
        s.Use("rest");
        s.Alone(s.Loft([V(2.5f, 9.7f, -8.02f), V(5.2f, 9.35f, -13.01f), V(6, 8.92f, -17.49f)], [1.6f, 2.6f, .3f], [.9f, .6f, .15f], ray).Light(.02f).Pair()); // ray.py:22 skatelet
        s.Alone(s.Loft([V(-1.28f, 12.98f, -23.2f), V(-1.28f, 15.09f, -24.91f), V(-1.28f, 16.95f, -27.81f)], [.35f, .3f, .1f], [1.6f, 1.5f, .3f], rayrim, up: V(0, 0, 1))); // ray.py:25 skatelet
        s.Alone(s.Loft([V(-1.73f, 14.63f, -28.89f), V(-1.73f, 16.23f, -30.57f), V(-1.73f, 17.69f, -33.45f)], [.35f, .3f, .1f], [1.28f, 1.2f, .3f], rayrim, up: V(0, 0, 1))); // ray.py:25 skatelet
        s.Alone(s.Loft([V(-1.78f, 16.31f, -35.89f), V(-4.38f, 16.9f, -38.22f), V(-6.98f, 17.62f, -41.86f)], [.7f, 1.35f, .1f], [.45f, .4f, .1f], rayrim, up: V(0, 1, .01f)).Light(.03f)); // ray.py:27 skatelet
        s.Alone(s.Loft([V(-1.78f, 16.31f, -35.89f), V(.82f, 16.9f, -38.22f), V(3.42f, 17.62f, -41.86f)], [.7f, 1.35f, .1f], [.45f, .4f, .1f], rayrim, up: V(0, 1, .01f)).Light(.03f)); // ray.py:27 skatelet
        s.Alone(s.Ball(V(5.15f, 14.94f, 7.69f), V(1.4f, 1.4f, 1.4f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(5.43f, 15.07f, 7.93f), V(1.2f, 1.12f, 1.2f), amber).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(5.67f, 15.18f, 8.25f), V(.88f, .96f, .88f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(5.94f, 15.99f, 8.48f), V(.39f, .39f, .39f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Loft([V(4, 16.18f, 5.47f), V(5.35f, 16.39f, 7.26f), V(5.15f, 15.61f, 9.01f)], [.5f, .75f, .3f], [.35f, .45f, .2f], ray).Light(.16f).Pair()); // ray.py:31 skatelet
        s.Alone(s.Ball(V(3.9f, 14.06f, 3.08f), V(1, .5f, .65f), eye).Pair()); // ray.py:32 skatelet
        s.Alone(s.Loft([V(0, 15.09f, 3.73f), V(0, 16.26f, 2.97f), V(0, 16.99f, 1.63f)], [.62f, .36f, .09f], null, rayrim)); // ray.py:33 skatelet
        s.Alone(s.Loft([V(0, 14.42f, .35f), V(0, 15.59f, -.4f), V(0, 16.32f, -1.74f)], [.72f, .41f, .11f], null, rayrim)); // ray.py:33 skatelet
        s.Alone(s.Loft([V(0, 13.06f, -2.98f), V(0, 14.22f, -3.74f), V(0, 14.95f, -5.08f)], [.62f, .36f, .09f], null, rayrim)); // ray.py:33 skatelet
        s.Alone(s.Loft([V(0, 11.7f, -6.12f), V(0, 12.86f, -6.88f), V(0, 13.59f, -8.21f)], [.5f, .29f, .07f], null, rayrim)); // ray.py:33 skatelet
    }
}
