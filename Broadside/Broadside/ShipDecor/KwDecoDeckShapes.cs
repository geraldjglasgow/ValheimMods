using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What stands about a ship's deck (kit axes, metres; <see cref="KwDecoDeck"/>): casks (the water butt and a stand of
    /// barrels), the bucket and mop, the fish basket, the coiled hawser, the belaying pin rack on a rail and the rope fender.
    /// </summary>
    public static class KwDecoDeckShapes
    {
        private const KwDecoLook Fine = KwDecoLook.FineWood, Dark = KwDecoLook.DarkWood, Iron = KwDecoLook.Iron, Rope = KwDecoLook.Rope;
        private static readonly float[] Sides = { -1f, 1f };
        private static readonly Vector3 Up = new Vector3(0f, 0f, 1f), Left = new Vector3(0f, 1f, 0f);

        private static Vector2 P(float radius, float height) => new Vector2(radius, height);

        // How far a cask's side stands out at a share of its height: its ends' radius swelling to its belly's.
        private static float Belly(float t, float end, float belly) => end + (belly - end) * Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);

        /// <summary>A cask along an axis from a point: staves swelling to the belly, four hoops, its heads let in under the rim (the far one left open when told).</summary>
        public static void Cask(KwDecoDraft d, KwDecoLook wood, Vector3 at, Vector3 axis, float high, float end, float belly, bool open)
        {
            const int sides = 12, steps = 4;
            List<Vector2> skin = new List<Vector2> { P(end - 0.022f, 0.03f), P(end - 0.022f, 0f) };
            for (int i = 0; i <= steps; i++)
                skin.Add(P(Belly((float)i / steps, end, belly), high * i / steps));
            float deep = open ? high * 0.35f : 0.03f;
            skin.Add(P(end - 0.022f, high));
            skin.Add(P(end - 0.022f, high - deep));
            // the near head lies the other way round: the outline's first point closes it inward
            d[wood].Turned(at, axis, skin, sides, true);
            foreach (float t in new[] { 0.05f, 0.27f, 0.73f, 0.95f })
                Hoop(d[Iron], at, axis, high * t, 0.045f, z => Belly(z / high, end, belly) + 0.004f);
        }

        // A flat iron hoop about an axis, lying on a side whose radius is known at each height.
        private static void Hoop(KwDecoPen pen, Vector3 at, Vector3 axis, float middle, float wide, System.Func<float, float> radius)
        {
            float a = middle - wide / 2f, c = middle + wide / 2f;
            pen.Turned(at, axis, new[] { P(radius(a) - 0.004f, a), P(radius(a) + 0.002f, a), P(radius(c) + 0.002f, c), P(radius(c) - 0.004f, c) }, 12, false);
        }

        /// <summary>A water butt on a chock: an open cask of water, a ladle over its rim.</summary>
        public static void Butt(KwDecoDraft d)
        {
            foreach (float s in Sides)
                d[Dark].Box(new Vector3(-0.3f, s * 0.17f - 0.04f, 0f), new Vector3(0.3f, s * 0.17f + 0.04f, 0.07f), 0.012f);
            Cask(d, Fine, Up * 0.07f, Up, 0.86f, 0.27f, 0.335f, true);
            d[KwDecoLook.Water].Turned(Up * 0.8f, new[] { P(0.252f, 0f), P(0.25f, 0.003f) }, 14);
            Vector3 cup = new Vector3(0.09f, 0.08f, 0.79f), rim = new Vector3(0.2f, 0.2f, 0.95f);
            d[Dark].Rod(cup, rim + (rim - cup) * 0.35f, 0.011f, 6);
            d[Dark].Turned(cup - Up * 0.03f, new[] { P(0.03f, 0f), P(0.055f, 0.03f), P(0.06f, 0.06f), P(0.05f, 0.06f), P(0.03f, 0.02f) }, 10);
            d.Solid(new Vector3(-0.3f, -0.3f, 0f), new Vector3(0.3f, 0.3f, 0.93f));
        }

        /// <summary>Three casks lashed together: two standing, one lying before them on chocks, its bung up.</summary>
        public static void Barrels(KwDecoDraft d)
        {
            foreach (float s in Sides)
            {
                Cask(d, s < 0f ? Fine : Dark, new Vector3(-0.24f, s * 0.31f, 0f), Up, 0.8f, 0.24f, 0.295f, false);
                d[Dark].Box(new Vector3(0.16f, s * 0.2f - 0.035f, 0f), new Vector3(0.62f, s * 0.2f + 0.035f, 0.075f), 0.012f);
                foreach (float x in Sides)
                    d[Dark].Beam(new Vector3(0.39f + x * 0.17f, s * 0.2f - 0.035f, 0.1f), new Vector3(0.39f + x * 0.17f, s * 0.2f + 0.035f, 0.1f), 0.07f, 0.07f, Up, 0.02f);
            }
            Cask(d, Fine, new Vector3(0.39f, -0.36f, 0.31f), Left, 0.72f, 0.2f, 0.25f, false);
            d[Dark].Rod(new Vector3(0.39f, 0f, 0.55f), new Vector3(0.39f, 0f, 0.58f), 0.026f, 8);
            Lashing(d, 0.46f);
            Lashing(d, 0.5f);
            d.Solid(new Vector3(-0.53f, -0.6f, 0f), new Vector3(0.62f, 0.6f, 0.8f));
        }

        // A rope round the two standing casks at a height.
        private static void Lashing(KwDecoDraft d, float z)
        {
            List<Vector3> path = new List<Vector3>();
            foreach (float s in Sides)
            {
                for (int i = 0; i <= 6; i++)
                {
                    float a = (s * 90f + (i - 3) * 30f) * Mathf.Deg2Rad;
                    path.Add(new Vector3(-0.24f + Mathf.Cos(a) * 0.303f, s * 0.31f + Mathf.Sin(a) * 0.303f, z));
                }
            }
            d[Rope].Tube(path, 0.014f, 5, true);
        }

        /// <summary>A bucket with a rope handle and a mop standing in it.</summary>
        public static void Bucket(KwDecoDraft d)
        {
            d[Fine].Turned(Vector3.zero, new[] { P(0.125f, 0f), P(0.165f, 0.27f), P(0.148f, 0.27f), P(0.12f, 0.03f) }, 12);
            foreach (float z in new[] { 0.05f, 0.21f })
                Hoop(d[Iron], Vector3.zero, Up, z, 0.024f, h => 0.125f + h * 0.04f / 0.27f + 0.003f);
            List<Vector3> handle = new List<Vector3>();
            for (int i = 0; i <= 8; i++)
            {
                float a = i / 8f * Mathf.PI;
                handle.Add(new Vector3(0.02f + 0.16f * Mathf.Sin(a) * 0.75f, Mathf.Cos(a) * 0.166f, 0.25f - Mathf.Sin(a) * 0.05f));
            }
            d[Rope].Tube(handle, 0.009f, 5);
            d[KwDecoLook.Water].Turned(Up * 0.2f, new[] { P(0.136f, 0f), P(0.135f, 0.002f) }, 12);
            Mop(d, new Vector3(-0.04f, 0.02f, 0.05f), new Vector3(-0.24f, 0.13f, 1.28f));
            d.Soft(new Vector3(-0.26f, -0.17f, 0f), new Vector3(0.17f, 0.17f, 1.28f));
        }

        private static void Mop(KwDecoDraft d, Vector3 foot, Vector3 top)
        {
            Vector3 way = (top - foot).normalized;
            (Vector3 u, Vector3 v) = KwDecoRound.Square(way);
            d[Dark].Rod(foot + way * 0.12f, top, 0.0145f, 7);
            d[Rope].Rod(foot + way * 0.23f, foot + way * 0.29f, 0.028f, 7);
            for (int i = 0; i < 9; i++)
            {
                float a = i * 40f * Mathf.Deg2Rad;
                Vector3 side = u * Mathf.Cos(a) + v * Mathf.Sin(a);
                d[KwDecoLook.Canvas].Tube(new List<Vector3> { foot + way * 0.26f + side * 0.018f, foot + way * 0.15f + side * 0.055f, foot + side * 0.06f }, 0.013f, 4);
            }
        }

        /// <summary>A wicker basket heaped with fish.</summary>
        public static void Fish(KwDecoDraft d)
        {
            List<Vector2> weave = new List<Vector2> { P(0.19f, 0f) };
            for (int i = 0; i < 9; i++)
                weave.Add(P(0.2f + i * 0.011f + (i % 2) * 0.012f, 0.016f + i * 0.03f));
            weave.Add(P(0.275f, 0.275f));
            weave.Add(P(0.262f, 0.275f));
            weave.Add(P(0.24f, 0.2f));
            d[Rope].Turned(Vector3.zero, weave, 16);
            d[Rope].Ring(Up * 0.278f, Up, 0.275f, 0.017f, 18, 5);
            for (int i = 0; i < 16; i += 2)
            {
                float a = (i + 0.5f) * 22.5f * Mathf.Deg2Rad;
                Vector3 way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                d[Dark].Rod(way * 0.208f, way * 0.297f + Up * 0.265f, 0.0075f, 4);
            }
            foreach (float s in Sides)
                d[Rope].Tube(KwDecoRound.Arc(new Vector3(0f, s * 0.285f, 0.275f), Left, 0.06f, -10f, 190f, 7), 0.011f, 5);
            Catch(d);
            d.Soft(new Vector3(-0.29f, -0.29f, 0f), new Vector3(0.29f, 0.29f, 0.38f));
        }

        private static void Catch(KwDecoDraft d)
        {
            for (int i = 0; i < 11; i++)
            {
                // the lower ones round the basket, the last three heaped over them
                float a = i * 137f * Mathf.Deg2Rad, r = i < 8 ? 0.09f : 0.04f, z = i < 8 ? 0.235f + 0.008f * i : 0.29f + 0.026f * (i - 8);
                KwDecoFish.Draw(d[KwDecoLook.Fish], new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, z), new Vector3(Mathf.Cos(a * 1.7f + 0.6f), Mathf.Sin(a * 1.7f + 0.6f), i % 2 == 0 ? 0.12f : -0.08f), 0.4f, i % 2 == 0);
            }
        }

        /// <summary>A hawser coiled down on the deck, five turns high, its end laid over the top.</summary>
        public static void Hawser(KwDecoDraft d)
        {
            const float tube = 0.034f;
            for (int layer = 0; layer < 5; layer++)
            {
                float r = 0.34f - layer * 0.008f + (layer % 2) * 0.012f;
                d[Rope].Tube(KwDecoRound.Arc(new Vector3(0.006f * (layer % 2), 0f, tube + layer * tube * 1.72f), Up, r, layer * 23f, layer * 23f + 338f, 17), tube, 6, true);
            }
            for (int layer = 0; layer < 2; layer++)
                d[Rope].Tube(KwDecoRound.Arc(new Vector3(0f, 0f, tube * (1f + layer * 1.72f)), Up, 0.262f, layer * 50f, layer * 50f + 335f, 14), tube, 6, true);
            // the working end: once more half way round on top, then down into the coil, whipped against fraying
            List<Vector3> tail = KwDecoRound.Arc(Up * (tube + 5f * tube * 1.72f), Up, 0.33f, 20f, 215f, 11);
            tail.AddRange(new[] { new Vector3(-0.08f, -0.23f, 0.29f), new Vector3(0.05f, -0.15f, 0.2f), new Vector3(0.12f, -0.04f, 0.16f) });
            d[Rope].Tube(tail, tube, 6);
            d[KwDecoLook.Cloth].Rod(new Vector3(0.095f, -0.08f, 0.172f), new Vector3(0.124f, -0.034f, 0.158f), tube + 0.003f, 7);
            d.Soft(new Vector3(-0.38f, -0.38f, 0f), new Vector3(0.38f, 0.38f, 0.36f));
        }

        /// <summary>A pin rail on a ship's rail: a stout board along it with six turned pins through, line belayed to three.</summary>
        public static void Pins(KwDecoDraft d)
        {
            d[Dark].Box(new Vector3(-0.02f, -0.52f, 0f), new Vector3(0.2f, 0.52f, 0.05f), 0.012f);
            foreach (float s in Sides)
                d[Iron].Box(new Vector3(-0.075f, s * 0.46f - 0.025f, 0.048f), new Vector3(0.19f, s * 0.46f + 0.025f, 0.058f), 0.002f);
            for (int i = 0; i < 6; i++)
            {
                Vector3 at = new Vector3(0.12f, -0.36f + i * 0.144f, 0f);
                d[Fine].Turned(at - Up * 0.17f, new[] { P(0.009f, 0f), P(0.0135f, 0.03f), P(0.0135f, 0.2f), P(0.026f, 0.225f), P(0.016f, 0.25f), P(0.024f, 0.31f), P(0.021f, 0.345f), P(0.007f, 0.36f) }, 8);
                if (i % 2 == 1)
                    Belayed(d, at, i);
            }
            d.Soft(new Vector3(-0.07f, -0.52f, -0.3f), new Vector3(0.2f, 0.52f, 0.19f));
        }

        // A line crossed over and under a pin, the rest of it hanging in a coil.
        private static void Belayed(KwDecoDraft d, Vector3 pin, int seed)
        {
            foreach (float z in new[] { 0.066f, 0.084f })
                d[Rope].Ring(pin + Up * z, Up, 0.026f, 0.0095f, 9, 4);
            d[Rope].Ring(pin - Up * 0.022f, Up, 0.024f, 0.0095f, 9, 4);
            for (int i = 0; i < 3; i++)
            {
                List<Vector3> loop = new List<Vector3>();
                for (int k = 0; k < 10; k++)
                {
                    float a = k * 36f * Mathf.Deg2Rad;
                    loop.Add(pin + new Vector3(0.03f + i * 0.014f, Mathf.Sin(a) * (0.05f + 0.006f * ((i + seed) % 3)), 0.1f - (0.17f + 0.012f * i) * (1f - Mathf.Cos(a))));
                }
                d[Rope].Tube(loop, 0.0085f, 4, true);
            }
        }

        /// <summary>A rope fender hung over the ship's side: a bellied body of turns, an eye at its head, its lanyard up to a ring.</summary>
        public static void Fender(KwDecoDraft d)
        {
            const float top = -0.38f, high = 0.52f;
            List<Vector2> turns = new List<Vector2> { P(0.03f, 0f) };
            for (int i = 0; i <= 12; i++)
                turns.Add(P(0.05f + 0.075f * Mathf.Sin(Mathf.Clamp01((i + 0.6f) / 13f) * Mathf.PI) + (i % 2) * 0.011f, 0.015f + i * (high - 0.03f) / 12f));
            turns.Add(P(0.03f, high));
            d[Rope].Turned(new Vector3(0.135f, 0f, top - high), turns, 12);
            d[Rope].Ring(new Vector3(0.135f, 0f, top + 0.03f), new Vector3(1f, 0f, 0f), 0.036f, 0.012f, 10, 5);
            d[Rope].Tube(new List<Vector3> { new Vector3(0.135f, 0f, top + 0.06f), new Vector3(0.09f, 0f, top + 0.2f), new Vector3(0.035f, 0f, -0.05f) }, 0.011f, 5);
            d[Rope].Ring(new Vector3(0.135f, 0f, top - high - 0.02f), new Vector3(1f, 0f, 0f), 0.03f, 0.01f, 9, 4);
            d[Iron].Turned(Vector3.zero, new Vector3(1f, 0f, 0f), new[] { P(0.042f, 0f), P(0.042f, 0.008f), P(0.014f, 0.014f), P(0.012f, 0.03f) }, 10, true);
            d[Iron].Ring(new Vector3(0.036f, 0f, -0.03f), Left, 0.032f, 0.008f, 12, 5);
            d.Soft(new Vector3(0f, -0.13f, top - high - 0.05f), new Vector3(0.27f, 0.13f, 0.04f));
        }
    }
}
