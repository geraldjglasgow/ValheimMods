using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The stakewall in squared woods: five pointed pales as high as the game's stakes, two rails and a stay behind them (-z),
    /// on its snap points and colliders. Timberwood's stand round one of its hewn posts, as in the stave wall.
    /// </summary>
    public static class StakeWalls
    {
        private const float Foot = -0.2f, Stake = 3.42f;

        public static void Wall(Shape s, Timber t)
        {
            const int count = 5;
            const float wide = 2f / count;
            // Finewood's pales are of its pale wood, the rails of the oak its frames are made of; the others the other way round.
            bool hewn = t.Tier == Tier.Timberwood, fine = t.Tier == Tier.Finewood;
            for (int i = 0; i < count; i++)
            {
                bool post = hewn && i == count / 2;
                float high = Stake + (post ? 0.12f : s.Vary(-0.16f, 0.06f)), deep = post ? 0.5f : 0.28f + s.Vary(-0.02f, 0.02f);
                Frame foot = Frame.At(-1f + wide * (i + 0.5f), Foot, s.Vary(-0.02f, 0.02f));
                Woodwork.Pointed(s, foot, new Vector3(wide + (post ? 0.06f : 0f), high, deep), post ? 0.4f : 0.5f, fine ? t.Board : Woodwork.Heavy(t), hewn ? 0.04f : 0.03f, true);
            }
            foreach (float y in new[] { 0.74f, 2.2f })
                Rail(s, y, fine ? t.Frame : t.Board, fine ? t.Board : Swatches.DarkTrim, hewn);
            if (!hewn)
                Woodwork.Squared(s, t, new Vector3(0f, 0.36f, -0.3f), new Vector3(0f, 2.62f, -0.3f), 0.2f, 0.18f, fine ? t.Frame : t.Board);
            s.Collider(Frame.At(0f, 1.5667f, 0f), new Vector3(2f, 3.4674f, 0.4f));
            s.Collider(Frame.At(0f, 1.5f, -0.28f), new Vector3(0.2f, 2.3f, 0.2f), true);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("bottom", x, 0f, 0f);
                s.Snap("mid", x, 2f, 0f);
            }
        }

        // Pegged to every pale but the hewn post.
        private static void Rail(Shape s, float y, Swatch rail, Swatch peg, bool hewn)
        {
            const float z = -0.17f;
            s.Box(Frame.At(0f, y, z), new Vector3(2f - Joinery.Short, 0.2f, 0.16f), rail, 0, 0.03f);
            for (int i = 0; i < 5; i++)
            {
                if (!hewn || i != 2)
                    s.Box(Frame.At(-0.8f + 0.4f * i, y, z - 0.08f), new Vector3(0.06f, 0.06f, 0.04f), peg, 1);
            }
        }
    }
}
