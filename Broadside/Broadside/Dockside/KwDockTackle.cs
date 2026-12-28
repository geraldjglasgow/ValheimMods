using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Rope and fishing tackle among the code-made decorations (<see cref="KwDockPen"/>): two more arrangements of the
    /// lobster pots (hooped pots of slats over dark netting, with a float and its line), another of the rope coils, and the
    /// mooring bitt (a squared post with a crosspiece, its hawser made fast in figures of eight). In the piece's frame, metres.
    /// </summary>
    public static class KwDockTackle
    {
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // A point of a pot's round: along it, how far round (0 to 6), its reach.
        private static Vector3 Arch(float at, int i, float reach) => V(at, 0.045f + Mathf.Sin(Mathf.PI * i / 6f) * reach, Mathf.Cos(Mathf.PI * i / 6f) * reach);

        // A pot up from the pen's origin, along x: a frame, three hoops, slats over a net's dark round, a mouth in each end.
        private static void Pot(KwDockPen pen, float length, float r)
        {
            float x = length / 2f;
            foreach (float side in new[] { -1f, 1f })
            {
                pen.Beam(KwDockLook.Wood, V(-x - 0.02f, 0.025f, side * r), V(x + 0.02f, 0.025f, side * r), 0.04f, 0.05f, Vector3.up);
                pen.Beam(KwDockLook.Wood, V(side * x, 0.025f, -r), V(side * x, 0.025f, r), 0.04f, 0.05f, Vector3.up);
                pen.Beam(KwDockLook.Wicker, V(side * (x - 0.02f), 0.045f, 0f), V(side * (x - 0.02f), 0.045f + r * 0.86f, 0f), r * 1.1f, 0.01f, Vector3.right);
                pen.Ring(V(side * (x - 0.005f), 0.045f + r * 0.45f, 0f), Vector3.right, r * 0.3f, 0.012f, 8, KwDockLook.Rope, 4);
            }
            for (int i = 0; i < 6; i++)
            {
                Vector3 a = Arch(-x + 0.02f, i, r - 0.02f), b = Arch(-x + 0.02f, i + 1, r - 0.02f), mid = (a + b) / 2f;
                pen.Beam(KwDockLook.Wicker, mid, mid + V(length - 0.04f, 0f, 0f), (b - a).magnitude + 0.004f, 0.012f, (mid - V(mid.x, 0.045f, 0f)).normalized);
                foreach (float hoop in new[] { -x, 0f, x })
                    pen.Pole(KwDockLook.Dark, Arch(hoop, i, r), Arch(hoop, i + 1, r), 0.013f, 0.013f, 4);
            }
            for (int i = 1; i < 6; i++)
                pen.Pole(KwDockLook.Wood, Arch(-x - 0.02f, i, r + 0.012f), Arch(x + 0.02f, i, r + 0.012f), 0.012f, 0.012f, 4);
        }

        // A cork float.
        private static void Float(KwDockPen pen, Vector3 at) => pen.Turned(KwDockLook.Pale, at, V(0.3f, 1f, 0.1f), new[]
        {
            new Vector2(0f, 0f), new Vector2(0.06f, 0.03f), new Vector2(0.075f, 0.1f), new Vector2(0.05f, 0.17f), new Vector2(0f, 0.19f),
        }, 8);

        /// <summary>Two pots, one on the other askew, a float in a coil of line at their side.</summary>
        public static void PotsStacked(KwDockPen pen)
        {
            pen.In(V(-0.08f, 0f, -0.1f), 0f, 4f);
            Pot(pen, 0.66f, 0.25f);
            pen.In(V(-0.06f, 0.31f, -0.08f), 0f, -14f, 3f);
            Pot(pen, 0.62f, 0.23f);
            pen.Home();
            Coil(pen, V(0.4f, 0f, 0.36f), 0.15f, 0.018f, 3, 1);
            Float(pen, V(0.39f, 0.02f, 0.36f));
        }

        /// <summary>A pot standing, one tipped on its end against it, a float on its line before them.</summary>
        public static void PotsTipped(KwDockPen pen)
        {
            pen.In(V(-0.1f, 0f, -0.12f), 0f, -6f);
            Pot(pen, 0.66f, 0.25f);
            pen.In(V(0.42f, 0.3f, 0.3f), 0f, 24f, 74f);
            Pot(pen, 0.54f, 0.21f);
            pen.Home();
            Float(pen, V(-0.3f, 0.02f, 0.3f));
            pen.Rope(new[] { V(-0.27f, 0.03f, 0.33f), V(-0.12f, 0.015f, 0.42f), V(0.04f, 0.015f, 0.32f), V(-0.06f, 0.015f, 0.24f), V(-0.2f, 0.05f, 0.14f) }, 0.012f);
        }

        /// <summary>A rope laid down in a coil from a point: its outer turn, how thick, how many turns across and layers up.</summary>
        public static void Coil(KwDockPen pen, Vector3 at, float outer, float thick, int turns, int layers)
        {
            for (int layer = 0; layer < layers; layer++)
            {
                // the inner turns of a tall coil show only at its top
                for (int n = 0; n < (layer == layers - 1 ? turns : 1); n++)
                {
                    float r = outer - thick * 1.9f * n - (layer % 2) * thick * 0.8f;
                    if (r > thick)
                        pen.Ring(at + V(0.004f * layer, thick * (1f + 1.75f * layer), 0.003f * n), V(0.03f * ((layer + n) % 3 - 1), 1f, 0.02f * (n % 2)), r, thick, 12, KwDockLook.Rope, thick > 0.024f ? 6 : 4);
                }
            }
        }

        /// <summary>A thick hawser in a tall coil, its end trailing, a flat coil of line, and a hank thrown over a plank.</summary>
        public static void Coils(KwDockPen pen)
        {
            Coil(pen, V(-0.35f, 0f, -0.08f), 0.37f, 0.042f, 2, 4);
            pen.Rope(new[] { V(-0.02f, 0.28f, -0.1f), V(0.05f, 0.17f, 0.04f), V(0.06f, 0.045f, 0.2f), V(-0.05f, 0.04f, 0.42f), V(-0.22f, 0.04f, 0.55f) }, 0.04f);
            Coil(pen, V(0.31f, 0f, 0.36f), 0.24f, 0.022f, 5, 1);
            pen.Beam(KwDockLook.Wood, V(0.12f, 0.02f, -0.4f), V(0.55f, 0.16f, -0.12f), 0.16f, 0.04f, Vector3.up, 0.006f);
            for (int n = 0; n < 4; n++)
            {
                pen.In(V(0.36f + n * 0.03f, 0.11f + n * 0.008f, -0.25f + n * 0.018f), 0f, -33f + n * 4f);
                pen.Ring(Vector3.zero, Vector3.right, 0.1f, 0.018f, 9, KwDockLook.Rope, 4);
            }
            pen.Home();
        }

        /// <summary>A squared bitt, iron-banded, a crosspiece through it, the hawser made fast on it and its end coiled before it.</summary>
        public static void Bitt(KwDockPen pen)
        {
            pen.Beam(KwDockLook.Wood, Vector3.zero, V(0f, 0.98f, 0f), 0.27f, 0.27f, Vector3.forward, 0.03f);
            pen.Beam(KwDockLook.Wood, V(0f, 0.98f, 0f), V(0f, 1.05f, 0f), 0.2f, 0.2f, Vector3.forward, 0.05f);
            foreach (float y in new[] { 0.09f, 0.9f })
                pen.Beam(KwDockLook.Iron, V(0f, y - 0.03f, 0f), V(0f, y + 0.03f, 0f), 0.29f, 0.29f, Vector3.forward, 0.032f);
            pen.Beam(KwDockLook.Wood, V(-0.31f, 0.72f, 0f), V(0.31f, 0.72f, 0f), 0.12f, 0.12f, Vector3.up, 0.02f);
            foreach (float lift in new[] { -0.012f, 0.03f, 0.07f })
                Hitch(pen, lift);
            pen.Rope(new[] { V(0.1f, 0.6f, 0.17f), V(0.09f, 0.35f, 0.19f), V(0.06f, 0.1f, 0.24f), V(-0.02f, 0.03f, 0.27f) }, 0.026f);
            Coil(pen, V(-0.17f, 0f, 0.2f), 0.2f, 0.026f, 2, 2);
        }

        // One turn of the hawser over the crosspiece's one end, across the post's front, under the other, and back behind.
        private static void Hitch(KwDockPen pen, float lift)
        {
            float o = lift * 0.8f;
            pen.Rope(new[]
            {
                V(-0.22f - o, 0.81f, 0f), V(-0.2f, 0.74f, 0.1f + o), V(0f, 0.62f + lift, 0.165f), V(0.2f, 0.7f, 0.1f + o),
                V(0.22f + o, 0.63f, 0f), V(0.2f, 0.7f, -0.1f - o), V(0f, 0.6f + lift, -0.16f), V(-0.2f, 0.74f, -0.1f - o),
            }, 0.026f, true);
        }
    }
}
