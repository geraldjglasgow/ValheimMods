using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Timberwood;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Diagonals
{
    /// <summary>
    /// The wooden walls from corner to corner of a tile: each wood's own straight wall, longer, between two corner posts. What
    /// lies on the straight wall's front or round it (battens, rails, the dvergr's bands) runs on round the posts.
    /// </summary>
    public static class DiagonalWalls
    {
        // The boards end inside the posts. All of it stands a hair lower than the walls beside it: no two tops in one plane.
        private const float End = Diagonal.Half - 0.02f, Sunk = 0.003f;

        /// <summary>2 m high, its middle at the origin.</summary>
        public static void Wall(Shape s, Timber t) => Panel(s, t, -1f, 1f);

        /// <summary>1 m high, its middle at the origin.</summary>
        public static void Half(Shape s, Timber t) => Panel(s, t, -0.5f, 0.5f);

        private static void Panel(Shape s, Timber t, float bottom, float top)
        {
            float low = bottom - Sunk, high = top - Sunk;
            Stretch.Wall(s, t, Frame.Identity, -End, End, low, high);
            if (t.Round)
                Logs(s, t, low, high);
            else
                Diagonal.Posts(s, low, high, Thick(t), Woodwork.Heavy(t));
            Dressing(s, t, low, high);
            s.Collider(Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(Diagonal.Half * 2f, top - bottom, Stretch.Solid(t)), true);
            Diagonal.Corners(s, bottom, top);
        }

        // Half as thick as its walls, and a little: the game's ashwood wall lies towards its back.
        private static float Thick(Timber t) => t.Tier == Tier.Ashwood || t.Tier == Tier.Yggdrasil ? 0.187f : t.Tier == Tier.Timberwood ? 0.15f : 0.165f;

        // Upright logs, thick enough to take in the ends of the lying ones at any corner.
        private static void Logs(Shape s, Timber t, float bottom, float top)
        {
            foreach (float way in new[] { -1f, 1f })
            {
                float radius = way < 0f ? 0.305f : 0.313f;
                s.Log(new Vector3(way * Diagonal.Half, bottom, 0f), new Vector3(way * Diagonal.Half, top, 0f), radius, radius, t.Frame, 9);
            }
        }

        // The places and sizes of the battens, rails and bands are those of Stretch.Ties.
        private static void Dressing(Shape s, Timber t, float bottom, float top)
        {
            float high = top - bottom;
            bool whole = high > 1.5f;
            if (t.Tier == Tier.Wood)
                Round(s, t, bottom, high, whole ? new[] { 0.18f, 0.88f } : new[] { 0.35f }, 0.1f, 0.285f);
            else if (t.Tier == Tier.Yggdrasil)
                Bands(s, bottom + high * (whole ? 0.68f : 0.6f));
            else if (t.Tier == Tier.Ashwood)
                Braces(s, t, bottom, top);
            else if (t.Tier == Tier.Finewood)
                Rails(s, t, bottom, top, whole);
            if (t.Tier != Tier.Timberwood)
                return;
            Round(s, t, bottom, high, whole ? new[] { 0.18f, 0.82f } : new[] { 0.5f }, 0.08f, 0.206f);
            Staves.Post(s, 0f, bottom, 0.68f, high, 0.69f);
        }

        // Collars that take in the ends of the battens at these shares of the wall's height.
        private static void Round(Shape s, Timber t, float bottom, float high, float[] shares, float half, float apothem)
        {
            foreach (float share in shares)
                Diagonal.Collars(s, bottom + high * share - half, bottom + high * share + half, apothem, t.Board, 0.03f);
        }

        // The dvergr's band goes on round the post: its plate and the lip along either edge.
        private static void Bands(Shape s, float y)
        {
            Diagonal.Posts(s, y - 0.095f, y + 0.095f, 0.198f, Dvergr.Metal, 0f);
            foreach (float way in new[] { 1f, -1f })
                Diagonal.Posts(s, y + way * 0.095f - 0.025f, y + way * 0.095f + 0.025f, 0.22f, Dvergr.Metal, 0f);
        }

        // The charred cross on the back of the game's ashwood wall.
        private static void Braces(Shape s, Timber t, float bottom, float top)
        {
            const float wide = 0.13f, in_ = 0.16f;
            foreach (float way in new[] { 1f, -1f })
            {
                Vector3 low = new Vector3(-way * (Diagonal.Half - in_), bottom + 0.05f, 0.12f + way * 0.004f), high = new Vector3(way * (Diagonal.Half - in_), top - 0.05f, 0.12f + way * 0.004f);
                s.Beam(low, high, wide, 0.09f, t.Frame, 0.015f);
            }
        }

        // Finewood's pegged frame: two posts between the sills, and in the high wall a rail on either side of each.
        private static void Rails(Shape s, Timber t, float bottom, float top, bool whole)
        {
            const float deep = Joinery.FrameDeep - 0.02f, stile = 0.2f, at = Diagonal.Half / 3f;
            float low = bottom + Joinery.Sill, high = top - Joinery.Sill, middle = (low + high) * 0.5f;
            foreach (float side in new[] { -1f, 1f })
            {
                Joinery.Framed(s, t, Frame.Identity, Frame.At(side * at, middle, 0f), new Vector3(stile, high - low + 0.02f, deep), 1);
                foreach (float face in new[] { -1f, 1f })
                {
                    float z = face * Joinery.FrameDeep * 0.5f;
                    foreach (float x in new[] { side * at - 0.05f, side * at + 0.05f })
                    {
                        Woodwork.Peg(s, t, Frame.Identity, x, bottom + Joinery.Sill * 0.5f, z, face);
                        Woodwork.Peg(s, t, Frame.Identity, x, top - Joinery.Sill * 0.5f, z, face);
                    }
                }
            }
            if (!whole)
                return;
            float inner = at - stile * 0.5f, outer = at + stile * 0.5f;
            foreach ((float from, float to) in new[] { (-End, -outer), (-inner, inner), (outer, End) })
                Joinery.Framed(s, t, Frame.Identity, Frame.At((from + to) * 0.5f, middle, 0f), new Vector3(to - from, 0.16f, deep - 0.02f), 0);
        }
    }
}
