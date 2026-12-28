using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The cabin's furniture (kit axes, metres; x forward; <see cref="KwDecoCabin"/>): the captain's desk with his charts, his
    /// chair, the bunk, the mess table and its bench, and the washstand. Seats are 0.47 m high, as the game's are, so its
    /// sitting pose rests on them; tables 0.78 m.
    /// </summary>
    public static class KwDecoRoomShapes
    {
        private const KwDecoLook Fine = KwDecoLook.FineWood, Dark = KwDecoLook.DarkWood, Brass = KwDecoLook.Bronze;
        private static readonly float[] Sides = { -1f, 1f };
        private static readonly Vector3 Fore = new Vector3(1f, 0f, 0f), Left = new Vector3(0f, 1f, 0f), Up = new Vector3(0f, 0f, 1f);

        private static Vector2 P(float radius, float height) => new Vector2(radius, height);

        /// <summary>A desk 1.6 m wide: two chests of drawers under a thick top, on it a chart held open, rolled charts, ink and dividers.</summary>
        public static void Desk(KwDecoDraft d)
        {
            d[Dark].Box(new Vector3(-0.4f, -0.8f, 0.73f), new Vector3(0.4f, 0.8f, 0.78f), 0.014f);
            d[Fine].Box(new Vector3(-0.36f, -0.76f, 0.655f), new Vector3(0.36f, 0.76f, 0.73f), 0.004f);
            foreach (float s in Sides)
                Drawers(d, s * 0.54f);
            d[Fine].Box(new Vector3(-0.33f, -0.34f, 0.2f), new Vector3(-0.3f, 0.34f, 0.655f), 0.004f);
            KwDecoSmallShapes.OpenChart(d, new Vector3(0f, 0.17f, 0.782f), 0.62f, 0.9f);
            KwDecoSmallShapes.Rolls(d, new Vector3(-0.3f, -0.45f, 0.78f));
            KwDecoSmallShapes.Ink(d, new Vector3(0.14f, -0.6f, 0.78f));
            KwDecoSmallShapes.Dividers(d, new Vector3(0.18f, -0.4f, 0.783f));
            d.Solid(new Vector3(-0.38f, -0.78f, 0f), new Vector3(0.38f, 0.78f, 0.78f));
        }

        // A chest of three drawers standing on turned feet, its drawers' faces and knobs toward the front.
        private static void Drawers(KwDecoDraft d, float mid)
        {
            d[Fine].Box(new Vector3(-0.34f, mid - 0.2f, 0.09f), new Vector3(0.33f, mid + 0.2f, 0.66f));
            d[Dark].Box(new Vector3(-0.355f, mid - 0.215f, 0.07f), new Vector3(0.345f, mid + 0.215f, 0.105f));
            for (int i = 0; i < 3; i++)
            {
                float z = 0.13f + i * 0.172f;
                d[Dark].Box(new Vector3(0.32f, mid - 0.17f, z), new Vector3(0.348f, mid + 0.17f, z + 0.152f), 0.01f);
                foreach (float k in Sides)
                    Knob(d, new Vector3(0.346f, mid + k * 0.09f, z + 0.076f));
            }
            foreach (float x in Sides)
            {
                foreach (float y in Sides)
                    d[Dark].Turned(new Vector3(x * 0.29f, mid + y * 0.16f, 0f), new[] { P(0.022f, 0f), P(0.036f, 0.03f), P(0.026f, 0.075f) }, 8);
            }
        }

        private static void Knob(KwDecoDraft d, Vector3 at) =>
            d[Brass].Turned(at, Fore, new[] { P(0.008f, 0f), P(0.02f, 0.012f), P(0.013f, 0.026f) }, 7, true);

        /// <summary>An armchair in dark wood: turned legs, a leaning back with two finials, a hide seat and back tacked in bronze.</summary>
        public static void Chair(KwDecoDraft d)
        {
            d[Dark].Box(new Vector3(-0.27f, -0.28f, 0.37f), new Vector3(0.27f, 0.28f, 0.42f), 0.01f);
            d[KwDecoLook.Hide].Box(new Vector3(-0.23f, -0.245f, 0.415f), new Vector3(0.25f, 0.245f, 0.475f), 0.022f);
            foreach (float s in Sides)
            {
                ChairSide(d, s);
                d[Dark].Turned(new Vector3(-0.342f, s * 0.24f, 1.115f), new[] { P(0.03f, 0f), P(0.018f, 0.015f), P(0.036f, 0.045f), P(0.03f, 0.075f), P(0.006f, 0.1f) }, 8);
            }
            d[Dark].Rod(new Vector3(0f, -0.24f, 0.13f), new Vector3(0f, 0.24f, 0.13f), 0.015f, 6);
            ChairBack(d);
            d.Solid(new Vector3(-0.3f, -0.29f, 0f), new Vector3(0.27f, 0.29f, 0.46f));
            d.Point("seat0", new Vector3(0f, 0f, 0.02f));
        }

        // One side: the turned front leg, the back leg carrying on up the leaning back, the stretcher, the arm on its post.
        private static void ChairSide(KwDecoDraft d, float s)
        {
            d[Dark].Turned(new Vector3(0.23f, s * 0.24f, 0f), new[] { P(0.022f, 0f), P(0.032f, 0.03f), P(0.024f, 0.06f), P(0.036f, 0.16f), P(0.024f, 0.28f), P(0.034f, 0.31f), P(0.034f, 0.37f) }, 8);
            d[Dark].Beam(new Vector3(-0.24f, s * 0.24f, 0f), new Vector3(-0.24f, s * 0.24f, 0.38f), 0.055f, 0.055f, Fore, 0.01f);
            d[Dark].Beam(new Vector3(-0.24f, s * 0.24f, 0.38f), new Vector3(-0.34f, s * 0.24f, 1.12f), 0.055f, 0.05f, Fore, 0.01f);
            d[Dark].Rod(new Vector3(-0.23f, s * 0.24f, 0.13f), new Vector3(0.23f, s * 0.24f, 0.13f), 0.015f, 6);
            d[Dark].Turned(new Vector3(0.21f, s * 0.255f, 0.42f), new[] { P(0.024f, 0f), P(0.016f, 0.05f), P(0.028f, 0.13f), P(0.018f, 0.21f) }, 8);
            d[Dark].Beam(new Vector3(-0.28f, s * 0.255f, 0.66f), new Vector3(0.27f, s * 0.265f, 0.645f), 0.07f, 0.032f, Up, 0.01f);
        }

        // The leaning back: a top rail with a carved crest, a lower rail, a hide between them tacked down its edges.
        private static void ChairBack(KwDecoDraft d)
        {
            Vector3 Lean(float y, float z) => new Vector3(-0.24f - (z - 0.38f) * 0.135f, y, z);
            d[Dark].Beam(Lean(-0.24f, 0.58f), Lean(0.24f, 0.58f), 0.055f, 0.03f, Fore, 0.008f);
            d[Dark].Beam(Lean(-0.24f, 1.03f), Lean(0.24f, 1.03f), 0.1f, 0.036f, Fore, 0.01f);
            d[Dark].Beam(Lean(-0.12f, 1.09f), Lean(0.12f, 1.09f), 0.07f, 0.034f, Fore, 0.012f);
            d[KwDecoLook.Hide].Block((Lean(0f, 0.6f) + Lean(0f, 0.985f)) / 2f, Fore * 0.018f, Left * 0.2f, (Lean(0f, 0.985f) - Lean(0f, 0.6f)) / 2f, 0.012f);
            for (int i = 0; i < 6; i++)
            {
                foreach (float s in Sides)
                    d[Brass].Rod(Lean(s * 0.185f, 0.63f + i * 0.066f) + Fore * 0.015f, Lean(s * 0.185f, 0.63f + i * 0.066f) + Fore * 0.023f, 0.007f, 5, 0.004f);
            }
            d[Brass].Turned(Lean(0f, 1.06f) + Fore * 0.016f, Fore, new[] { P(0.034f, 0f), P(0.03f, 0.008f), P(0.01f, 0.014f) }, 8, true);
        }

        /// <summary>A bunk 2.1 m long, its head aft: drawers under it, a mattress between boards that keep a sleeper in, a pillow and a blanket.</summary>
        public static void Bunk(KwDecoDraft d)
        {
            d[Fine].Box(new Vector3(-1.05f, -0.44f, 0.05f), new Vector3(1.05f, 0.44f, 0.36f), 0.01f);
            d[Dark].Box(new Vector3(-1.03f, -0.42f, 0f), new Vector3(1.03f, 0.42f, 0.06f), 0.004f);
            foreach (float s in Sides)
            {
                d[Dark].Box(new Vector3(-1.06f, s * 0.45f - 0.022f, 0.34f), new Vector3(1.06f, s * 0.45f + 0.022f, 0.52f), 0.01f);
                foreach (float x in Sides)
                {
                    d[Dark].Box(new Vector3(x * 1.05f - 0.035f, s * 0.45f - 0.035f, 0f), new Vector3(x * 1.05f + 0.035f, s * 0.45f + 0.035f, x < 0f ? 0.92f : 0.68f), 0.01f);
                    BunkDrawer(d, new Vector3(x * 0.5f, s * 0.44f, 0.2f), Left * s);
                }
            }
            BunkEnds(d);
            d[KwDecoLook.Canvas].Box(new Vector3(-1.02f, -0.42f, 0.35f), new Vector3(1.02f, 0.42f, 0.45f), 0.03f);
            d[KwDecoLook.Hide].Box(new Vector3(-0.98f, -0.3f, 0.44f), new Vector3(-0.66f, 0.3f, 0.55f), 0.045f);
            d[KwDecoLook.Cloth].Box(new Vector3(-0.42f, -0.425f, 0.4f), new Vector3(1f, 0.425f, 0.485f), 0.03f);
            d[KwDecoLook.Hide].Box(new Vector3(-0.5f, -0.426f, 0.41f), new Vector3(-0.34f, 0.426f, 0.496f), 0.03f);
            d.Solid(new Vector3(-1.08f, -0.47f, 0f), new Vector3(1.08f, 0.47f, 0.45f));
            d.Point("spawnpoint", new Vector3(0f, 0f, 0.5f));
        }

        private static void BunkDrawer(KwDecoDraft d, Vector3 at, Vector3 way)
        {
            d[Dark].Block(at, Fore * 0.42f, way * 0.016f, Up * 0.1f, 0.008f);
            foreach (float k in Sides)
                d[Brass].Ring(at + way * 0.022f + new Vector3(k * 0.2f, 0f, -0.02f), way, 0.026f, 0.005f, 10, 4);
        }

        // The boards at its head and foot, three planks high at the head under a rail.
        private static void BunkEnds(KwDecoDraft d)
        {
            for (int i = 0; i < 3; i++)
                d[Fine].Box(new Vector3(-1.068f, -0.42f, 0.36f + i * 0.17f), new Vector3(-1.032f, 0.42f, 0.525f + i * 0.17f));
            d[Dark].Box(new Vector3(-1.085f, -0.47f, 0.87f), new Vector3(-1.015f, 0.47f, 0.915f), 0.012f);
            d[Fine].Box(new Vector3(1.032f, -0.42f, 0.36f), new Vector3(1.068f, 0.42f, 0.62f));
        }

        /// <summary>A mess table 1.8 m long on two trestles, a fiddle round its edge so nothing slides off, two bowls and a jug.</summary>
        public static void Mess(KwDecoDraft d)
        {
            for (int i = 0; i < 4; i++)
                d[Fine].Box(new Vector3(-0.375f + i * 0.1885f, -0.9f, 0.73f), new Vector3(-0.19f + i * 0.1885f, 0.9f, 0.775f), 0.007f);
            foreach (float s in Sides)
            {
                d[Dark].Box(new Vector3(s * 0.385f - 0.014f, -0.91f, 0.735f), new Vector3(s * 0.385f + 0.014f, 0.91f, 0.81f), 0.006f);
                d[Dark].Box(new Vector3(-0.385f, s * 0.9f - 0.014f, 0.735f), new Vector3(0.385f, s * 0.9f + 0.014f, 0.81f), 0.006f);
                Trestle(d, s * 0.6f);
            }
            d[Dark].Beam(new Vector3(0f, -0.72f, 0.26f), new Vector3(0f, 0.72f, 0.26f), 0.05f, 0.1f, Up, 0.008f);
            KwDecoSmallShapes.Bowl(d, new Vector3(0.17f, 0.45f, 0.775f));
            KwDecoSmallShapes.Bowl(d, new Vector3(-0.16f, -0.3f, 0.775f));
            KwDecoSmallShapes.Jug(d, new Vector3(0.05f, 0.05f, 0.775f), 0.9f, KwDecoLook.Copper);
            d.Solid(new Vector3(-0.38f, -0.9f, 0f), new Vector3(0.38f, 0.9f, 0.775f));
        }

        private static void Trestle(KwDecoDraft d, float y)
        {
            d[Dark].Box(new Vector3(-0.32f, y - 0.05f, 0f), new Vector3(0.32f, y + 0.05f, 0.075f), 0.014f);
            d[Dark].Box(new Vector3(-0.33f, y - 0.04f, 0.665f), new Vector3(0.33f, y + 0.04f, 0.73f), 0.01f);
            foreach (float s in Sides)
                d[Dark].Beam(new Vector3(s * 0.24f, y, 0.06f), new Vector3(-s * 0.16f, y + s * 0.012f, 0.68f), 0.05f, 0.065f, Left, 0.008f);
        }

        /// <summary>The mess table's bench, 1.5 m long, for two.</summary>
        public static void Bench(KwDecoDraft d)
        {
            foreach (float s in Sides)
            {
                d[Fine].Box(new Vector3(s * 0.082f - 0.08f, -0.76f, 0.425f), new Vector3(s * 0.082f + 0.08f, 0.76f, 0.47f));
                d[Dark].Box(new Vector3(-0.15f, s * 0.55f - 0.035f, 0.37f), new Vector3(0.15f, s * 0.55f + 0.035f, 0.425f));
                foreach (float x in Sides)
                    d[Dark].Beam(new Vector3(x * 0.15f, s * 0.6f, 0f), new Vector3(x * 0.09f, s * 0.54f, 0.39f), 0.055f, 0.055f, Left, 0.01f);
                d.Point(s < 0f ? "seat0" : "seat1", new Vector3(0f, s * 0.38f, 0.015f));
            }
            d[Dark].Beam(new Vector3(0f, -0.57f, 0.18f), new Vector3(0f, 0.57f, 0.18f), 0.04f, 0.06f, Up, 0.008f);
            d.Solid(new Vector3(-0.17f, -0.76f, 0f), new Vector3(0.17f, 0.76f, 0.47f));
        }

        /// <summary>A washstand: a cupboard with a basin on its top, a jug beside it, a splash board and a cloth on its rail.</summary>
        public static void Washstand(KwDecoDraft d)
        {
            d[Fine].Box(new Vector3(0.02f, -0.3f, 0.07f), new Vector3(0.42f, 0.3f, 0.76f), 0.01f);
            d[Dark].Box(new Vector3(0f, -0.33f, 0.76f), new Vector3(0.46f, 0.33f, 0.8f), 0.01f);
            d[Dark].Box(new Vector3(0f, -0.33f, 0f), new Vector3(0.44f, 0.33f, 0.075f));
            d[Fine].Box(new Vector3(0f, -0.32f, 0.8f), new Vector3(0.022f, 0.32f, 1f));
            d[Dark].Box(new Vector3(-0.002f, -0.34f, 0.99f), new Vector3(0.05f, 0.34f, 1.02f));
            foreach (float s in Sides)
            {
                d[Dark].Box(new Vector3(0.41f, s * 0.145f - 0.125f, 0.13f), new Vector3(0.434f, s * 0.145f + 0.125f, 0.7f), 0.012f);
                Knob(d, new Vector3(0.434f, s * 0.045f, 0.42f));
                d[Brass].Rod(new Vector3(0.22f + s * 0.12f, 0.29f, 0.66f), new Vector3(0.22f + s * 0.12f, 0.35f, 0.66f), 0.008f, 5);
            }
            d[Brass].Turned(new Vector3(0.25f, -0.08f, 0.8f), new[] { P(0.08f, 0f), P(0.165f, 0.055f), P(0.185f, 0.062f), P(0.185f, 0.07f), P(0.15f, 0.064f), P(0.07f, 0.012f) }, 14);
            d[KwDecoLook.Water].Turned(new Vector3(0.25f, -0.08f, 0.84f), new[] { P(0.115f, 0f), P(0.114f, 0.002f) }, 14);
            KwDecoSmallShapes.Jug(d, new Vector3(0.16f, 0.21f, 0.8f), 1f, Brass);
            Towel(d);
            d.Solid(new Vector3(0f, -0.33f, 0f), new Vector3(0.45f, 0.33f, 0.8f));
        }

        // Its rail on the left side, a linen cloth folded over it.
        private static void Towel(KwDecoDraft d)
        {
            d[Brass].Rod(new Vector3(0.07f, 0.35f, 0.66f), new Vector3(0.37f, 0.35f, 0.66f), 0.009f, 6);
            d[KwDecoLook.Canvas].Box(new Vector3(0.13f, 0.332f, 0.42f), new Vector3(0.31f, 0.34f, 0.668f), 0.003f);
            d[KwDecoLook.Canvas].Box(new Vector3(0.13f, 0.36f, 0.34f), new Vector3(0.31f, 0.368f, 0.668f), 0.003f);
            d[KwDecoLook.Canvas].Box(new Vector3(0.13f, 0.332f, 0.664f), new Vector3(0.31f, 0.368f, 0.676f), 0.004f);
        }
    }
}
