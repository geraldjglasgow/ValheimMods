using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Goods and odds and ends of a yard among the code-made decorations (<see cref="KwDockPen"/>): a stack of two slatted
    /// crates, a heap of sacks, a basket of fish, a pile of planks on sticks, and a chopping block with its axe. In the
    /// piece's frame, metres.
    /// </summary>
    public static class KwDockGoods
    {
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        private static Vector2 P(float r, float y) => new Vector2(r, y);

        // A crate up from the pen's origin: corner posts, three slats a side over a dark inside, a lid of boards.
        private static void Crate(KwDockPen pen, float wide, float high, float deep)
        {
            float x = wide / 2f, z = deep / 2f;
            pen.Box(KwDockLook.Dark, V(-x + 0.035f, 0.02f, -z + 0.035f), V(x - 0.035f, high - 0.03f, z - 0.035f));
            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float sz in new[] { -1f, 1f })
                    pen.Beam(KwDockLook.Wood, V(sx * (x - 0.03f), 0f, sz * (z - 0.03f)), V(sx * (x - 0.03f), high - 0.025f, sz * (z - 0.03f)), 0.05f, 0.05f, Vector3.right);
            }
            for (int row = 0; row < 3; row++)
            {
                float y = high * (0.18f + 0.3f * row), slat = high * 0.2f;
                foreach (float side in new[] { -1f, 1f })
                {
                    pen.Beam(KwDockLook.Wood, V(-x, y, side * z), V(x, y, side * z), 0.02f, slat, Vector3.up);
                    pen.Beam(KwDockLook.Wood, V(side * x, y, -z), V(side * x, y, z), 0.02f, slat, Vector3.up);
                }
            }
            for (int board = 0; board < 4; board++)
            {
                float at = -z + deep * (board + 0.5f) / 4f;
                pen.Beam(KwDockLook.Wood, V(-x - 0.012f, high - 0.012f, at), V(x + 0.012f, high - 0.012f, at), deep / 4f - 0.012f, 0.024f, Vector3.up);
            }
        }

        /// <summary>A large crate roped shut, a smaller one askew on it, and a sack leaning at its side.</summary>
        public static void Crates(KwDockPen pen)
        {
            pen.In(V(-0.15f, 0f, 0f), 0f, 3f);
            Crate(pen, 0.72f, 0.46f, 0.56f);
            pen.Rope(new[] { V(0.2f, 0.01f, -0.305f), V(0.2f, 0.47f, -0.3f), V(0.2f, 0.475f, 0.3f), V(0.2f, 0.01f, 0.305f) }, 0.014f);
            pen.In(V(-0.19f, 0.465f, -0.02f), 0f, -17f);
            Crate(pen, 0.5f, 0.34f, 0.4f);
            pen.In(V(0.4f, 0f, 0.06f), 0f, 15f, 8f);
            Sack(pen, 0.19f, 0.42f, 0.85f);
            pen.Home();
        }

        // A full sack standing up from the pen's origin, tied at its neck.
        private static void Sack(KwDockPen pen, float r, float high, float squash)
        {
            pen.Turned(KwDockLook.Sack, Vector3.zero, Vector3.up, new[]
            {
                P(0f, 0f), P(r * 0.8f, 0.004f), P(r, high * 0.16f), P(r * 1.03f, high * 0.42f), P(r * 0.82f, high * 0.68f),
                P(r * 0.26f, high * 0.84f), P(r * 0.24f, high * 0.88f), P(r * 0.46f, high), P(0f, high * 0.93f),
            }, 9, squash);
            pen.Ring(V(0f, high * 0.86f, 0f), Vector3.up, r * 0.27f, 0.012f, 7, KwDockLook.Rope, 4);
        }

        /// <summary>Two sacks standing, one lying across their feet.</summary>
        public static void Sacks(KwDockPen pen)
        {
            pen.In(V(-0.25f, 0f, -0.12f), 0f, 10f, 5f);
            Sack(pen, 0.24f, 0.62f, 0.82f);
            pen.In(V(0.22f, 0f, -0.14f), -4f, 70f, -6f);
            Sack(pen, 0.23f, 0.55f, 0.85f);
            pen.In(V(-0.28f, 0.15f, 0.24f), 0f, 8f, -90f);
            Sack(pen, 0.2f, 0.58f, 0.74f);
            pen.Home();
        }

        /// <summary>A wicker basket heaped with fish.</summary>
        public static void FishBasket(KwDockPen pen)
        {
            pen.Turned(KwDockLook.Wicker, Vector3.zero, Vector3.up, new[] { P(0.21f, 0f), P(0.29f, 0.17f), P(0.31f, 0.3f), P(0.285f, 0.3f), P(0.24f, 0.2f) }, 12);
            pen.Disc(KwDockLook.Wicker, V(0f, 0.2f, 0f), Vector3.up, 0.26f, 12);
            pen.Ring(V(0f, 0.3f, 0f), Vector3.up, 0.3f, 0.02f, 12, KwDockLook.Wicker, 4);
            foreach (float side in new[] { -1f, 1f })
                pen.Rope(new[] { V(side * 0.3f, 0.29f, -0.08f), V(side * 0.33f, 0.38f, -0.05f), V(side * 0.33f, 0.38f, 0.05f), V(side * 0.3f, 0.29f, 0.08f) }, 0.014f, false, 4);
            foreach ((float x, float y, float z, float yaw, float tip) in new[]
            {
                (-0.2f, 0.25f, -0.1f, 14f, -4f), (-0.18f, 0.25f, 0.04f, -9f, -3f), (-0.14f, 0.26f, 0.15f, 22f, 2f),
                (-0.16f, 0.31f, -0.03f, 40f, -10f), (0.06f, 0.31f, -0.17f, -68f, 6f), (-0.1f, 0.34f, 0.07f, -24f, 12f),
            })
                Fish(pen, V(x, y, z), yaw, tip);
        }

        // A fish along x from its nose, deeper than it is thick, its tail spread.
        private static void Fish(KwDockPen pen, Vector3 at, float yaw, float tip)
        {
            pen.In(at, 0f, yaw, tip);
            pen.Turned(KwDockLook.Fish, Vector3.zero, Vector3.right, new[] { P(0f, 0f), P(0.032f, 0.05f), P(0.045f, 0.14f), P(0.034f, 0.25f), P(0.012f, 0.35f), P(0f, 0.36f) }, 7, 0.6f);
            pen.Beam(KwDockLook.Fish, V(0.345f, 0f, 0f), V(0.41f, 0.045f, 0f), 0.008f, 0.04f, Vector3.up);
            pen.Beam(KwDockLook.Fish, V(0.345f, 0f, 0f), V(0.41f, -0.045f, 0f), 0.008f, 0.04f, Vector3.up);
            pen.Home();
        }

        /// <summary>Sawn planks piled on sticks, three layers, none quite over the one below, one slid off against the pile.</summary>
        public static void Planks(KwDockPen pen)
        {
            System.Random random = new System.Random(3);
            float Throw(float most) => ((float)random.NextDouble() * 2f - 1f) * most;
            for (int layer = 0; layer < 3; layer++)
            {
                float y = 0.025f + layer * 0.095f;
                foreach (float x in new[] { -0.75f, 0f, 0.75f })
                    pen.Beam(KwDockLook.Dark, V(x, y, -0.4f), V(x, y, 0.4f), 0.05f, 0.05f, Vector3.up);
                for (int board = 0; board < (layer == 2 ? 3 : 4); board++)
                {
                    float z = -0.3f + board * 0.2f + Throw(0.012f), slip = Throw(0.07f);
                    pen.Beam(KwDockLook.Wood, V(-1.05f + slip, y + 0.047f, z), V(1.05f + slip + Throw(0.05f), y + 0.047f, z + Throw(0.015f)), 0.175f, 0.042f, Vector3.up, 0.006f);
                }
            }
            pen.Beam(KwDockLook.Pale, V(-0.95f, 0.08f, 0.47f), V(1.0f, 0.16f, 0.45f), 0.17f, 0.04f, V(0f, 0.45f, 0.9f), 0.006f);
        }

        /// <summary>A chopping block with the axe left in it, split billets round its foot.</summary>
        public static void Chopping(KwDockPen pen)
        {
            Vector3 block = V(-0.12f, 0f, -0.06f);
            pen.Turned(KwDockLook.Dark, block, Vector3.up, new[] { P(0.31f, 0f), P(0.27f, 0.1f), P(0.255f, 0.44f) }, 11);
            pen.Disc(KwDockLook.Pale, block + V(0f, 0.44f, 0f), Vector3.up, 0.255f, 11);
            pen.In(V(-0.1f, 0.44f, -0.05f), 0f, 35f);
            pen.Beam(KwDockLook.Iron, V(-0.055f, 0.05f, 0f), V(0.055f, 0.06f, 0f), 0.03f, 0.13f, Vector3.up, 0.008f);
            pen.Beam(KwDockLook.Wood, V(0.03f, 0.07f, 0f), V(0.52f, 0.32f, 0f), 0.03f, 0.04f, Vector3.up, 0.008f);
            foreach ((float x, float z, float yaw) in new[] { (0.27f, 0.1f, 65f), (0.35f, -0.2f, 100f), (0.02f, 0.34f, -12f), (0.33f, 0.33f, 30f) })
            {
                pen.In(V(x, 0f, z), 0f, yaw);
                pen.Beam(KwDockLook.Dark, V(-0.18f, 0.045f, -0.03f), V(0.18f, 0.045f, -0.03f), 0.06f, 0.09f, Vector3.up, 0.02f);
                pen.Beam(KwDockLook.Pale, V(-0.18f, 0.04f, 0.025f), V(0.18f, 0.04f, 0.025f), 0.055f, 0.075f, Vector3.up, 0.006f);
            }
            pen.Home();
        }
    }
}
