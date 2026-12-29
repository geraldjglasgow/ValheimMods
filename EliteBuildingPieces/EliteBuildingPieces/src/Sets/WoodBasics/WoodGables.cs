using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Darkwood;
using EliteBuildingPieces.Sets.LogHouse;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The gables for the three roof slopes, both ways up, in the woods without them: the darkwood gable's rafter and
    /// colliders round finewood's boards or the dvergr's banded pales, and the log gable turned over. On the wood gables'
    /// pivots and snap points.
    /// </summary>
    public static class WoodGables
    {
        // How deep across the slope the rafter hides what is under it.
        private const float Hidden = 0.24f;

        /// <summary>An upright gable that rises this many metres over its 2.</summary>
        public static Action<Shape, Timber> Upright(float rise) => (s, t) =>
        {
            DarkwoodGables.Plain(s, t, rise, Filling(t));
            if (t.Tier == Tier.Finewood)
                Pegs(s, t, Frame.Identity, rise);
        };

        /// <summary>The same turned over, its level top at this height, as the game's three have it.</summary>
        public static Action<Shape, Timber> Inverted(float rise, float top) => (s, t) =>
        {
            Frame over = Frame.At(0f, top, 0f).TurnX(180f);
            if (t.Round)
            {
                LogWalls.Logged(s, Mathf.RoundToInt(rise), over);
                s.Snap("bottom", 1f, top - rise, 0f);
                s.Snap("top", -1f, top, 0f);
                s.Snap("top", 1f, top, 0f);
                return;
            }
            DarkwoodGables.Inverted(s, t, rise, top, Filling(t));
            if (t.Tier == Tier.Finewood)
                Pegs(s, t, over, rise);
        };

        private static Action<Shape, Timber, Frame, float> Filling(Timber t) =>
            t.Tier == Tier.Yggdrasil ? Pales : DarkwoodGables.Fill;

        // Pales sawn along under the rafter, with a band every storey where there is room for one.
        private static void Pales(Shape s, Timber t, Frame piece, float rise)
        {
            const float edge = 0.012f;
            Vector3 up = new Vector3(-rise, 2f, 0f).normalized;
            Dvergr.Pales(s, t, piece, -1f, 1f, edge, rise, Stretch.PaleDeep, new Saw(-1f, -0.1f / up.y, up));
            for (float y = 0.32f; y < rise - 1.2f; y += 1.36f)
            {
                float left = (y + 0.12f) * 2f / rise - 1f + Hidden / Mathf.Abs(up.x);
                Dvergr.Band(s, piece, left, 1f - edge, y, Stretch.PaleDeep + 0.02f);
            }
        }

        // The pegs that hold the rafter on the boards, two to a metre.
        private static void Pegs(Shape s, Timber t, Frame piece, float rise)
        {
            Vector3 along = new Vector3(2f, rise, 0f).normalized, in_ = new Vector3(rise, -2f, 0f).normalized * 0.085f;
            float length = Mathf.Sqrt(4f + rise * rise);
            int count = Mathf.RoundToInt(length * 1.4f);
            for (int i = 0; i < count; i++)
            {
                Vector3 at = new Vector3(-1f, 0f, 0f) + along * (length * (i + 0.75f) / (count + 0.5f)) + in_;
                foreach (float face in new[] { -1f, 1f })
                    Woodwork.Peg(s, t, piece, at.x, at.y, face * 0.17f, face);
            }
        }
    }
}
