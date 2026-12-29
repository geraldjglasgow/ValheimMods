using EliteBuildingPieces.Kit;
using UnityEngine;
using static EliteBuildingPieces.Sets.Glazing.Stained.StainedColours;

namespace EliteBuildingPieces.Sets.Glazing.Stained
{
    /// <summary>
    /// The boss windows: each boss's sign in coloured crystal before rays in its two colours. The signs are drawn from what
    /// one remembers of each: antlers, a bare tree, a skull in slime, wings, a crown of swords, mandibles, horns, a crown of ice.
    /// </summary>
    public static class BossSigns
    {
        private const float Size = 0.76f;

        public static void Eikthyr(LeadedGlass g)
        {
            g.Pair(Blue, P(0.05f, -0.2f), P(0.17f, -0.2f), P(0.14f, -0.3f));
            g.Even(Amber, P(0f, 0.08f), P(0.15f, 0.06f), P(0.24f, -0.12f), P(0.14f, -0.44f), P(0.12f, -0.8f), P(0f, -0.92f));
            g.Pair(Amber, P(0.25f, -0.1f), P(0.56f, 0.02f), P(0.45f, -0.18f), P(0.23f, -0.22f));
            g.Pair(Clear, P(0.03f, 0.1f), P(0.15f, 0.07f), P(0.42f, 0.24f), P(0.84f, 0.16f), P(0.58f, 0.36f), P(0.66f, 0.48f), P(1f, 0.52f), P(0.76f, 0.64f), P(0.84f, 0.98f),
                P(0.6f, 0.68f), P(0.42f, 0.46f), P(0.32f, 0.88f), P(0.29f, 0.42f));
            Rays(g, Blue, Violet);
        }

        public static void Elder(LeadedGlass g)
        {
            g.Even(Amber, P(0f, 0.3f), P(0.12f, 0.5f), P(0.24f, 1f), P(0.27f, 0.52f), P(0.72f, 0.88f), P(0.42f, 0.36f), P(0.96f, 0.36f), P(0.36f, 0.12f), P(0.19f, -0.1f), P(0.2f, -0.45f),
                P(0.72f, -0.84f), P(0.26f, -0.72f), P(0.2f, -1f), P(0f, -0.72f));
            Rays(g, Green, Clear);
        }

        public static void Bonemass(LeadedGlass g)
        {
            g.Pair(Violet, P(0.1f, 0.22f), P(0.36f, 0.3f), P(0.38f, 0.04f), P(0.16f, 0f));
            g.Even(Violet, P(0f, -0.06f), P(0.08f, -0.22f), P(0f, -0.24f));
            g.Even(Clear, P(0f, 0.72f), P(0.32f, 0.66f), P(0.52f, 0.42f), P(0.52f, 0.06f), P(0.34f, -0.14f), P(0.3f, -0.46f), P(0f, -0.5f));
            g.Even(Green, P(0f, 0.98f), P(0.42f, 0.9f), P(0.74f, 0.56f), P(0.82f, 0.02f), P(0.98f, -0.5f), P(0.84f, -0.98f), P(0.66f, -0.62f), P(0.46f, -0.98f), P(0.24f, -0.7f), P(0f, -0.98f));
            Rays(g, Amber, Violet);
        }

        public static void Moder(LeadedGlass g)
        {
            g.Even(Clear, P(0f, 0.86f), P(0.1f, 0.66f), P(0.22f, 0.92f), P(0.17f, 0.5f), P(0.1f, 0.3f), P(0.19f, 0.02f), P(0.1f, -0.42f), P(0f, -1f));
            g.Pair(Violet, P(0.14f, 0.26f), P(0.32f, 0.68f), P(1f, 0.82f), P(0.9f, 0.26f), P(0.7f, 0.4f), P(0.62f, -0.08f), P(0.42f, 0.12f), P(0.18f, -0.2f), P(0.21f, 0.02f));
            Rays(g, Blue, Green);
        }

        public static void Yagluth(LeadedGlass g)
        {
            g.Pair(Red, P(0.09f, 0f), P(0.32f, 0.07f), P(0.32f, -0.16f), P(0.12f, -0.2f));
            g.Even(Red, P(0f, -0.24f), P(0.07f, -0.4f), P(0f, -0.42f));
            g.Even(Clear, P(0f, 0.2f), P(0.46f, 0.2f), P(0.5f, -0.12f), P(0.34f, -0.36f), P(0.28f, -0.82f), P(0f, -0.9f));
            g.Even(Amber, P(0f, 1f), P(0.1f, 0.54f), P(0.36f, 0.94f), P(0.32f, 0.5f), P(0.74f, 0.72f), P(0.52f, 0.22f), P(0f, 0.22f));
            Rays(g, Red, Violet);
        }

        public static void Queen(LeadedGlass g)
        {
            g.Pair(Amber, P(0.1f, 0.12f), P(0.32f, 0.2f), P(0.3f, -0.06f), P(0.13f, -0.1f));
            g.Even(Green, P(0f, 0.62f), P(0.24f, 0.44f), P(0.42f, 0.08f), P(0.26f, -0.26f), P(0f, -0.38f));
            g.Pair(Clear, P(0.27f, -0.28f), P(0.62f, -0.3f), P(0.6f, -0.72f), P(0.1f, -1f), P(0.34f, -0.66f), P(0.36f, -0.5f), P(0.12f, -0.36f));
            g.Pair(Clear, P(0.2f, 0.52f), P(0.3f, 0.4f), P(0.56f, 0.6f), P(0.98f, 0.5f), P(0.58f, 0.76f));
            Rays(g, Violet, Blue);
        }

        public static void Fader(LeadedGlass g)
        {
            g.Pair(Red, P(0.09f, 0.14f), P(0.27f, 0.24f), P(0.25f, 0.02f));
            g.Even(Clear, P(0f, 0.56f), P(0.26f, 0.48f), P(0.38f, 0.18f), P(0.2f, -0.12f), P(0.26f, -0.52f), P(0.13f, -0.86f), P(0f, -0.92f));
            g.Pair(Violet, P(0.28f, 0.46f), P(0.38f, 0.22f), P(0.82f, 0.34f), P(1f, 0.98f), P(0.68f, 0.62f));
            g.Pair(Violet, P(0.24f, -0.1f), P(0.66f, -0.3f), P(0.62f, -0.78f), P(0.48f, -0.42f), P(0.27f, -0.34f));
            Rays(g, Red, Amber);
        }

        public static void King(LeadedGlass g)
        {
            g.Even(Violet, P(0f, -0.04f), P(0.1f, -0.16f), P(0f, -0.28f));
            g.Even(Clear, P(0f, 0.96f), P(0.18f, 0.32f), P(0.46f, 0.86f), P(0.5f, 0.26f), P(0.92f, 0.62f), P(0.78f, -0.34f), P(0f, -0.38f));
            g.Pair(Blue, P(0.1f, -0.42f), P(0.72f, -0.4f), P(0.62f, -0.9f), P(0.46f, -0.56f), P(0.32f, -1f), P(0.2f, -0.58f));
            Rays(g, Blue, Violet);
        }

        // Rays from the middle to the frame, broad ones in two colours.
        private static void Rays(LeadedGlass g, Look one, Look other)
        {
            const int count = 12;
            for (int i = 0; i < count; i++)
            {
                Vector2 a = StainedPatterns.At(360f * (i + 0.5f) / count, 2f), b = StainedPatterns.At(360f * (i + 1.5f) / count, 2f);
                g.Ground(i % 2 == 0 ? one : other, Vector2.zero, a, b);
                g.Line(Vector2.zero, a);
            }
        }

        private static Vector2 P(float x, float y) => new Vector2(x, y) * Size;
    }
}
