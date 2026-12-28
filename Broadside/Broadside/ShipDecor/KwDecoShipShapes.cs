using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The larger things on deck and in the galley (kit axes, metres): the awning on its poles, the deck bench, the binnacle
    /// with its compass (<see cref="Card"/>, a node of its own, turned to the north by <see cref="KwDecoCompass"/>), the ship's
    /// bell in its little belfry (<see cref="KwDockBell"/>'s part) and the galley stove in its box of bricks.
    /// </summary>
    public static class KwDecoShipShapes
    {
        public const string Card = "card";
        private const KwDecoLook Fine = KwDecoLook.FineWood, Dark = KwDecoLook.DarkWood, Brass = KwDecoLook.Bronze, Iron = KwDecoLook.Iron, Rope = KwDecoLook.Rope;
        private static readonly float[] Sides = { -1f, 1f };
        private static readonly Vector3 Fore = new Vector3(1f, 0f, 0f), Left = new Vector3(0f, 1f, 0f), Up = new Vector3(0f, 0f, 1f);

        private static Vector2 P(float radius, float height) => new Vector2(radius, height);

        /// <summary>An awning 2.8 by 2.2 m: canvas on four poles, higher in front, its front edge cut in tongues, guys at its corners.</summary>
        public static void Awning(KwDecoDraft d)
        {
            const float deep = 1.1f, wide = 1.4f;
            foreach (float x in Sides)
            {
                foreach (float y in Sides)
                    Pole(d, new Vector3(x * deep * 0.94f, y * wide * 0.95f, 0f), Canopy(x * 0.94f, y * 0.95f));
                d[Dark].Rod(new Vector3(x * deep * 0.94f, -wide, Canopy(x * 0.94f, 0.95f) - 0.012f), new Vector3(x * deep * 0.94f, wide, Canopy(x * 0.94f, 0.95f) - 0.012f), 0.024f, 7);
            }
            List<Vector3[]> rows = new List<Vector3[]>();
            for (int r = 0; r <= 6; r++)
            {
                Vector3[] row = new Vector3[9];
                for (int i = 0; i < row.Length; i++)
                    row[i] = new Vector3(Mathf.Lerp(-deep, deep, r / 6f), Mathf.Lerp(wide, -wide, i / 8f), Canopy(r / 3f - 1f, 1f - i / 4f) + 0.03f);
                rows.Add(row);
            }
            d[KwDecoLook.Canvas].Sheet(rows);
            Tongues(d, rows[6]);
            d.Solid(new Vector3(-deep, -wide, 2.02f), new Vector3(deep, wide, 2.08f), "col_roof");
        }

        // The canopy's height at shares of its half depth and half width: higher in front, sagging between the poles.
        private static float Canopy(float x, float y) => 2.12f + x * 0.09f - 0.075f * (1f - x * x) * (1f - y * y);

        private static void Pole(KwDecoDraft d, Vector3 foot, float high)
        {
            d[Fine].Turned(foot, new[] { P(0.045f, 0f), P(0.045f, 0.05f), P(0.03f, 0.07f), P(0.026f, high) }, 8);
            d[Brass].Turned(foot + Up * high, new[] { P(0.03f, 0f), P(0.016f, 0.02f), P(0.034f, 0.05f), P(0.026f, 0.078f), P(0.005f, 0.105f) }, 8);
            foreach (float z in new[] { -0.045f, -0.025f, -0.005f })
                d[Rope].Ring(foot + Up * (high + z), Up, 0.034f, 0.009f, 8, 4);
            d.Soft(foot + new Vector3(-0.05f, -0.05f, 0f), foot + new Vector3(0.05f, 0.05f, high), "hit_pole");
        }

        // The cloth hanging from the front edge in rounded tongues.
        private static void Tongues(KwDecoDraft d, Vector3[] edge)
        {
            for (int i = 0; i + 1 < edge.Length; i++)
            {
                Vector3 a = edge[i], c = edge[i + 1], down = new Vector3(0.012f, 0f, -0.1f);
                List<Vector3> front = new List<Vector3> { a, a + down, Vector3.Lerp(a, c, 0.25f) + down * 1.65f, Vector3.Lerp(a, c, 0.75f) + down * 1.65f, c + down, c };
                List<Vector3> back = new List<Vector3>(front);
                back.Reverse();
                d[KwDecoLook.Cloth].Face(front, Up);
                d[KwDecoLook.Cloth].Face(back, Up);
            }
        }

        /// <summary>A locker bench 1.5 m long with a slatted back and rope beckets, for two.</summary>
        public static void DeckBench(KwDecoDraft d)
        {
            d[Fine].Box(new Vector3(-0.2f, -0.72f, 0.04f), new Vector3(0.2f, 0.72f, 0.42f));
            d[Dark].Box(new Vector3(-0.21f, -0.73f, 0f), new Vector3(0.21f, 0.73f, 0.06f));
            d[Dark].Box(new Vector3(-0.23f, -0.76f, 0.42f), new Vector3(0.24f, 0.76f, 0.47f), 0.012f);
            foreach (float s in Sides)
            {
                d[Dark].Box(new Vector3(0.192f, s * 0.36f - 0.31f, 0.1f), new Vector3(0.214f, s * 0.36f + 0.31f, 0.38f), 0.01f);
                d[Dark].Beam(new Vector3(-0.2f, s * 0.68f, 0.44f), new Vector3(-0.28f, s * 0.68f, 0.96f), 0.06f, 0.05f, Fore, 0.012f);
                foreach (float k in Sides)
                    d[Iron].Rod(new Vector3(k * 0.09f, s * 0.715f, 0.3f), new Vector3(k * 0.09f, s * 0.74f, 0.3f), 0.018f, 7, 0.012f);
                d[Rope].Tube(new List<Vector3> { new Vector3(-0.09f, s * 0.725f, 0.3f), new Vector3(-0.07f, s * 0.765f, 0.24f), new Vector3(0f, s * 0.775f, 0.21f), new Vector3(0.07f, s * 0.765f, 0.24f), new Vector3(0.09f, s * 0.725f, 0.3f) }, 0.013f, 5);
                d.Point(s < 0f ? "seat0" : "seat1", new Vector3(0.02f, s * 0.36f, 0.015f));
            }
            for (int i = 0; i < 3; i++)
            {
                Vector3 at = new Vector3(-0.215f - i * 0.024f, 0f, 0.58f + i * 0.155f);
                d[Fine].Beam(at - Left * 0.72f, at + Left * 0.72f, 0.115f, 0.024f, Fore, 0.007f);
            }
            d.Solid(new Vector3(-0.24f, -0.76f, 0f), new Vector3(0.24f, 0.76f, 0.47f));
        }

        /// <summary>A binnacle 1.1 m high: an eight-sided cupboard, a bronze bowl in rings, its card under glass and a lubber's line forward.</summary>
        public static void Binnacle(KwDecoDraft d)
        {
            d[Dark].Turned(Vector3.zero, new[] { P(0.23f, 0f), P(0.23f, 0.06f), P(0.2f, 0.085f) }, 8);
            d[Fine].Turned(Vector3.zero, new[] { P(0.19f, 0.08f), P(0.17f, 0.72f) }, 8);
            d[Dark].Turned(Vector3.zero, new[] { P(0.17f, 0.7f), P(0.215f, 0.76f), P(0.215f, 0.8f), P(0.2f, 0.81f) }, 8);
            d[Dark].Box(new Vector3(0.155f, -0.085f, 0.2f), new Vector3(0.192f, 0.085f, 0.6f), 0.01f);
            d[Brass].Turned(new Vector3(0.19f, 0.055f, 0.4f), Fore, new[] { P(0.007f, 0f), P(0.016f, 0.01f), P(0.01f, 0.022f) }, 7, true);
            d[Brass].Turned(Up * 0.8f, new[] { P(0.12f, 0f), P(0.165f, 0.03f), P(0.178f, 0.11f), P(0.186f, 0.115f), P(0.186f, 0.13f), P(0.165f, 0.13f), P(0.16f, 0.06f) }, 18);
            foreach (float s in Sides)
            {
                d[Brass].Beam(new Vector3(0f, s * 0.195f, 0.8f), new Vector3(0f, s * 0.195f, 0.95f), 0.03f, 0.014f, Left, 0.003f);
                d[Iron].Turned(new Vector3(0f, s * 0.225f, 0.9f), new[] { P(0.02f, 0f), P(0.045f, 0.025f), P(0.045f, 0.055f), P(0.02f, 0.08f) }, 10);
            }
            d[Brass].Turned(new Vector3(0.158f, 0f, 0.905f), new[] { P(0.006f, 0f), P(0.006f, 0.022f), P(0.002f, 0.03f) }, 5);
            d[KwDecoLook.Glass].Turned(Up * 0.926f, new[] { P(0.166f, 0f), P(0.14f, 0.012f), P(0.07f, 0.02f) }, 16);
            CompassCard(d);
            d.Solid(new Vector3(-0.2f, -0.2f, 0f), new Vector3(0.2f, 0.2f, 0.93f));
        }

        // The card floating in the bowl, forward on it the north: a rose of eight points, the north one tipped with a flower.
        private static void CompassCard(KwDecoDraft d)
        {
            Vector3 at = Up * 0.893f;
            d.In(Card, at);
            d[KwDecoLook.Parchment].Turned(at - Up * 0.004f, new[] { P(0.145f, 0f), P(0.145f, 0.004f) }, 24);
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f * Mathf.Deg2Rad, reach = i % 2 == 0 ? 0.125f : 0.085f, half = i % 2 == 0 ? 0.02f : 0.016f;
                Vector3 way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f), side = new Vector3(-way.y, way.x, 0f), low = at + Up * (i % 2 == 0 ? 0.002f : 0.001f);
                d[i == 0 ? KwDecoLook.Cloth : KwDecoLook.Coal].Face(new List<Vector3> { low, low + way * 0.03f - side * half, low + way * reach }, way);
                d[i == 0 ? KwDecoLook.Cloth : Brass].Face(new List<Vector3> { low, low + way * reach, low + way * 0.03f + side * half }, way);
            }
            d[KwDecoLook.Cloth].Face(new List<Vector3> { at + new Vector3(0.112f, -0.016f, 0.0025f), at + new Vector3(0.142f, 0f, 0.0025f), at + new Vector3(0.112f, 0.016f, 0.0025f) }, Fore);
            d[Brass].Turned(at, new[] { P(0.013f, 0f), P(0.009f, 0.008f), P(0.002f, 0.014f) }, 8);
            d.In(KwDecoDraft.Body);
        }

        /// <summary>A bronze bell under a little roof between two posts 1.35 m high, its rope to pull.</summary>
        public static void Bell(KwDecoDraft d)
        {
            const float axle = 1.16f;
            Belfry(d);
            d.In(KwDockBell.PartName, Up * axle);
            d[Iron].Rod(new Vector3(0f, -0.235f, axle), new Vector3(0f, 0.235f, axle), 0.012f, 6);
            d[Fine].Box(new Vector3(-0.028f, -0.09f, axle - 0.03f), new Vector3(0.028f, 0.09f, axle + 0.03f));
            d[Brass].Turned(Up * (axle - 0.31f), new[] { P(0.15f, 0f), P(0.156f, 0.012f), P(0.128f, 0.06f), P(0.103f, 0.14f), P(0.094f, 0.21f), P(0.072f, 0.25f), P(0.03f, 0.27f), P(0.026f, 0.29f) }, 16, false);
            d[Brass].Turned(Up * (axle - 0.31f), new[] { P(0.02f, 0.255f), P(0.082f, 0.2f), P(0.092f, 0.14f), P(0.116f, 0.06f), P(0.15f, 0f) }, 16, false);
            d[Iron].Turned(Up * (axle - 0.34f), new[] { P(0.012f, 0f), P(0.03f, 0.022f), P(0.026f, 0.045f), P(0.009f, 0.06f), P(0.007f, 0.26f) }, 8);
            d[Rope].Tube(new List<Vector3> { Up * (axle - 0.33f), Up * (axle - 0.45f), new Vector3(0.004f, 0f, axle - 0.58f) }, 0.01f, 5);
            d[Rope].Turned(Up * (axle - 0.66f), new[] { P(0.01f, 0f), P(0.026f, 0.03f), P(0.02f, 0.07f), P(0.01f, 0.085f) }, 7);
            d.In(KwDecoDraft.Body);
            d.Solid(new Vector3(-0.1f, -0.29f, 0f), new Vector3(0.1f, 0.29f, 0.3f));
            d.Soft(new Vector3(-0.16f, -0.29f, 0.3f), new Vector3(0.16f, 0.29f, 1.38f), "hit_bell");
        }

        // The two posts on their foot, braced, a beam across them and the little roof over it.
        private static void Belfry(KwDecoDraft d)
        {
            d[Dark].Box(new Vector3(-0.13f, -0.32f, 0f), new Vector3(0.13f, 0.32f, 0.055f), 0.014f);
            foreach (float s in Sides)
            {
                d[Fine].Beam(new Vector3(0f, s * 0.25f, 0.05f), new Vector3(0f, s * 0.25f, 1.27f), 0.07f, 0.07f, Fore, 0.012f);
                foreach (float x in Sides)
                    d[Dark].Beam(new Vector3(x * 0.11f, s * 0.25f, 0.05f), new Vector3(x * 0.03f, s * 0.25f, 0.27f), 0.04f, 0.035f, Left, 0.006f);
                // the roof's two slopes
                d[Dark].Beam(new Vector3(s * 0.085f, -0.34f, 1.315f), new Vector3(s * 0.085f, 0.34f, 1.315f), 0.2f, 0.022f, new Vector3(s * 0.55f, 0f, 1f).normalized, 0.005f);
            }
            d[Dark].Beam(new Vector3(0f, -0.35f, 1.372f), new Vector3(0f, 0.35f, 1.372f), 0.045f, 0.03f, Up, 0.008f);
            d[Fine].Beam(new Vector3(0f, -0.24f, 1.24f), new Vector3(0f, 0.24f, 1.24f), 0.06f, 0.06f, Up, 0.008f);
        }
    }
}
