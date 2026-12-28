using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Coopers' work among the code-made decorations (<see cref="KwDockPen"/>): a barrel or keg of bellied staves with a
    /// sunk head and four iron hoops, standing or lying, open with something in it or shut; and with them the single barrel,
    /// two more arrangements of the nail barrels, and the bucket. In the piece's frame, metres.
    /// </summary>
    public static class KwDockBarrels
    {
        private const int Staves = 12;

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        private static Vector2 P(float r, float y) => new Vector2(r, y);

        /// <summary>A barrel up from the pen's origin: its height, its belly's radius, shut or open down to a level inside.</summary>
        public static void Barrel(KwDockPen pen, float high, float belly, float open = 0f)
        {
            float end = belly * 0.8f, mid = belly * 0.94f, inner = end * 0.88f, sunk = open > 0f ? open : 0.03f;
            pen.Turned(KwDockLook.Dark, Vector3.zero, Vector3.up, new[]
            {
                P(end, 0f), P(mid, high * 0.22f), P(belly, high * 0.5f), P(mid, high * 0.78f), P(end, high), P(inner, high), P(inner, high - sunk),
            }, Staves);
            pen.Disc(KwDockLook.Dark, Vector3.zero, Vector3.down, end, Staves, Vector3.up);
            if (open <= 0f)
                pen.Disc(KwDockLook.Wood, V(0f, high - sunk, 0f), Vector3.up, inner, Staves);
            float low = end + (mid - end) * 0.23f, bulge = mid + (belly - mid) * 0.18f;
            foreach ((float at, float r) in new[] { (0.05f, low), (0.27f, bulge), (0.73f, bulge), (0.95f, low) })
                Hoop(pen, high * at, r, high * 0.045f, Staves);
        }

        // A flat iron band round it, its upper edge turned in to the staves.
        private static void Hoop(KwDockPen pen, float y, float r, float wide, int sides)
        {
            float far = r + 0.008f, h = wide / 2f;
            pen.Turned(KwDockLook.Iron, Vector3.zero, Vector3.up, new[] { P(far, y - h), P(far, y + h), P(r - 0.01f, y + h) }, sides);
        }

        /// <summary>One barrel, standing, its bung in its head.</summary>
        public static void Single(KwDockPen pen)
        {
            pen.In(Vector3.zero, 0f, 11f);
            Barrel(pen, 0.88f, 0.33f);
            pen.Pole(KwDockLook.Pale, V(0.12f, 0.84f, 0.05f), V(0.12f, 0.875f, 0.05f), 0.03f, 0.026f, 6);
            pen.Home();
        }

        // A keg lying along x from a point, on two pairs of chocks.
        private static void Lying(KwDockPen pen, Vector3 at, float yaw, float high, float belly)
        {
            pen.In(at + V(0f, belly + 0.02f, 0f), 0f, yaw, -90f);
            Barrel(pen, high, belly);
            pen.In(at, 0f, yaw);
            foreach (float x in new[] { high * 0.16f, high * 0.84f })
            {
                foreach (float side in new[] { -1f, 1f })
                    pen.Beam(KwDockLook.Wood, V(x - 0.05f, 0.05f, side * belly * 0.62f), V(x + 0.05f, 0.05f, side * belly * 0.62f), 0.1f, 0.1f, Vector3.up, 0.015f);
            }
            pen.Home();
        }

        // Bronze spikes heaped in an open keg, their heads up.
        private static void Spikes(KwDockPen pen, Vector3 at, float radius, int count, int seed)
        {
            System.Random random = new System.Random(seed);
            float Throw(float most) => ((float)random.NextDouble() * 2f - 1f) * most;
            for (int n = 0; n < count; n++)
            {
                Vector3 foot = at + V(Throw(radius * 0.7f), 0f, Throw(radius * 0.7f)), head = foot + V(Throw(0.05f), 0.11f + Throw(0.02f), Throw(0.05f));
                pen.Pole(KwDockLook.Bronze, foot, head, 0.006f, 0.007f, 4);
                pen.Pole(KwDockLook.Bronze, head, head + V(0f, 0.008f, 0f), 0.018f, 0.014f, 5);
            }
        }

        /// <summary>A keg open and full of spikes, one lying shut on chocks beside it, a bundle of treenails before them.</summary>
        public static void NailsLying(KwDockPen pen)
        {
            pen.In(V(-0.45f, 0f, 0.02f), 0f, 20f);
            Barrel(pen, 0.6f, 0.25f, 0.09f);
            pen.Disc(KwDockLook.Bronze, V(0f, 0.51f, 0f), Vector3.up, 0.18f, 12);
            Spikes(pen, V(0f, 0.5f, 0f), 0.17f, 16, 5);
            pen.Home();
            Lying(pen, V(0.0f, 0f, -0.14f), 4f, 0.66f, 0.25f);
            Treenails(pen, V(0.28f, 0f, 0.33f), 12f);
        }

        /// <summary>Three kegs, one on the other two, and a small box of spikes.</summary>
        public static void NailsStacked(KwDockPen pen)
        {
            foreach ((float x, float y, float z, float yaw) in new[] { (-0.46f, 0f, -0.16f, 8f), (0.0f, 0f, -0.18f, 47f), (-0.23f, 0.47f, -0.16f, 25f) })
            {
                pen.In(V(x, y, z), 0f, yaw);
                Barrel(pen, 0.47f, 0.22f);
            }
            pen.In(V(0.46f, 0f, 0.1f), 0f, -18f);
            foreach (float side in new[] { -1f, 1f })
            {
                pen.Beam(KwDockLook.Wood, V(-0.2f, 0.09f, side * 0.13f), V(0.2f, 0.09f, side * 0.13f), 0.022f, 0.18f, Vector3.up);
                pen.Beam(KwDockLook.Wood, V(side * 0.2f, 0.09f, -0.12f), V(side * 0.2f, 0.09f, 0.12f), 0.022f, 0.18f, Vector3.up);
            }
            pen.Box(KwDockLook.Bronze, V(-0.19f, 0.01f, -0.12f), V(0.19f, 0.11f, 0.12f));
            Spikes(pen, V(0f, 0.09f, 0f), 0.13f, 14, 9);
            Treenails(pen, V(-0.3f, 0f, 0.35f), -6f);
        }

        // A bundle of treenails tied with cord.
        private static void Treenails(KwDockPen pen, Vector3 at, float yaw)
        {
            pen.In(at, 0f, yaw);
            foreach ((float y, float z) in new[] { (0.025f, -0.05f), (0.025f, 0f), (0.025f, 0.05f), (0.068f, -0.025f), (0.068f, 0.025f), (0.11f, 0f) })
                pen.Pole(KwDockLook.Pale, V(-0.19f + z * 0.4f, y, z), V(0.19f + z * 0.4f, y, z), 0.024f, 0.02f, 5);
            foreach (float x in new[] { -0.09f, 0.1f })
                pen.Rope(new[] { V(x, 0.008f, -0.085f), V(x, 0.075f, -0.055f), V(x, 0.142f, 0f), V(x, 0.075f, 0.055f), V(x, 0.008f, 0.085f) }, 0.009f, false, 4);
            pen.Home();
        }

        /// <summary>A bucket, half full of something dark, its rope handle fallen to one side.</summary>
        public static void Bucket(KwDockPen pen)
        {
            const float high = 0.32f, foot = 0.14f, rim = 0.185f;
            pen.Turned(KwDockLook.Wood, Vector3.zero, Vector3.up, new[] { P(foot, 0f), P(rim, high), P(rim - 0.022f, high), P(foot + 0.005f, 0.14f) }, 10);
            pen.Disc(KwDockLook.Dark, V(0f, 0.16f, 0f), Vector3.up, foot + 0.012f, 10);
            foreach (float at in new[] { 0.07f, 0.24f })
                Hoop(pen, at, Mathf.Lerp(foot, rim, at / high) + 0.002f, 0.026f, 10);
            foreach (float side in new[] { -1f, 1f })
                pen.Box(KwDockLook.Wood, V(side * rim - 0.02f, high - 0.02f, -0.03f), V(side * rim + 0.02f, high + 0.06f, 0.03f), 0.008f);
            List<Vector3> bail = new List<Vector3>();
            for (int i = 0; i <= 8; i++)
            {
                float a = Mathf.PI * i / 8f;
                bail.Add(V(Mathf.Cos(a) * rim, high + 0.03f - Mathf.Sin(a) * 0.1f, Mathf.Sin(a) * 0.235f));
            }
            pen.Rope(bail, 0.013f);
        }
    }
}
