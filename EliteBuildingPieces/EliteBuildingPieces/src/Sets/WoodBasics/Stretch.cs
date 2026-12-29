using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.LogHouse;
using EliteBuildingPieces.Sets.Timberwood;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// A stretch of wall the way the game's own wall of each wood is made, for parapets and arrow slits, so they stand in
    /// line with the walls below: planks and battens, boards between sills, stacked logs, the dvergr's banded pales, lying
    /// ashwood boards, staves with rails. <see cref="Boards"/> fills the space, <see cref="Ties"/> is what holds it.
    /// </summary>
    public static class Stretch
    {
        /// <summary>How deep the dvergr's pales are.</summary>
        public const float PaleDeep = 0.3f;

        /// <summary>How deep its collider is.</summary>
        public static float Solid(Timber t) => t.Round ? 0.5f : 0.3f;

        /// <summary>The boards end a hair inside the sills, or their ends would lie in one plane.</summary>
        public static void Wall(Shape s, Timber t, Frame piece, float left, float right, float bottom, float top)
        {
            const float hidden = 0.004f;
            Boards(s, t, piece, left, right, bottom + hidden, top - hidden);
            Ties(s, t, piece, left, right, bottom, top);
        }

        public static void Boards(Shape s, Timber t, Frame piece, float left, float right, float bottom, float top)
        {
            if (t.Round)
                Logged(s, piece, left, right, bottom, top);
            else if (t.Tier == Tier.Wood)
                Upright(s, t, piece, left, right, bottom, top, 0.5f, 0.27f);
            else if (t.Tier == Tier.Timberwood)
                Upright(s, t, piece, left, right, bottom, top, 0.35f, Staves.Thick);
            else if (t.Tier == Tier.Yggdrasil)
                Dvergr.Pales(s, t, piece, left, right, bottom, top, PaleDeep);
            else if (t.Tier == Tier.Ashwood)
                Lying(s, t, piece, left, right, bottom, top);
            else
                Joinery.Boards(s, t, piece, left, right, bottom, top);
        }

        /// <summary>What goes across the boards: battens, sills, a band or rails.</summary>
        public static void Ties(Shape s, Timber t, Frame piece, float left, float right, float bottom, float top)
        {
            float high = top - bottom;
            if (t.Tier == Tier.Wood)
            {
                foreach (float share in high > 1.5f ? new[] { 0.18f, 0.88f } : new[] { 0.35f })
                    Woodwork.Rail(s, t, piece, left, right, bottom + high * share, -0.185f, 0.18f, 0.13f, t.Board);
            }
            else if (t.Tier == Tier.Timberwood)
            {
                foreach (float share in high > 1.5f ? new[] { 0.18f, 0.82f } : new[] { 0.5f })
                    s.Box(Frame.At((left + right) * 0.5f, bottom + high * share, Staves.RailMiddle).In(piece), new Vector3(right - left, Staves.RailHigh, Staves.RailDeep), t.Board, 0, 0.032f);
            }
            else if (t.Tier == Tier.Yggdrasil)
            {
                Dvergr.Band(s, piece, left, right, bottom + high * (high > 1.5f ? 0.68f : 0.6f), PaleDeep + 0.02f);
            }
            else if (t.Tier == Tier.Finewood || t.Tier == Tier.Darkwood)
            {
                Joinery.Level(s, t, piece, left, right, bottom);
                Joinery.Level(s, t, piece, left, right, top - Joinery.Sill);
            }
        }

        // Whole logs, a course every half metre.
        private static void Logged(Shape s, Frame piece, float left, float right, float bottom, float top)
        {
            int courses = Mathf.RoundToInt((top - bottom) / Logs.Course);
            float high = (top - bottom) / courses;
            for (int i = 0; i < courses; i++)
                Logs.Lay(s, Frame.At(0f, bottom + high * (i + 0.5f), 0f).In(piece), left, right);
        }

        private static void Upright(Shape s, Timber t, Frame piece, float left, float right, float bottom, float top, float pace, float deep)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt((right - left) / pace));
            float wide = (right - left) / count;
            for (int i = 0; i < count; i++)
            {
                Frame at = Frame.At(left + wide * (i + 0.5f), (bottom + top) * 0.5f, s.Vary(-0.008f, 0.008f)).In(piece);
                Woodwork.Board(s, t, at, new Vector3(wide, top - bottom, deep + s.Vary(-0.01f, 0.01f)));
            }
        }

        // Lying boards half a metre high, as the ashwood wall's.
        private static void Lying(Shape s, Timber t, Frame piece, float left, float right, float bottom, float top)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt((top - bottom) / 0.5f));
            float high = (top - bottom) / count;
            for (int i = 0; i < count; i++)
                Joinery.Squared(s, piece, Frame.At((left + right) * 0.5f, bottom + high * (i + 0.5f), 0f), new Vector3(right - left, high, 0.212f), t.Board, 0, 0.018f);
        }
    }
}
