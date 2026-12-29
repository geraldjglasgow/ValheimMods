using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The straight walls of finewood and Yggdrasil wood on the wood walls' three sizes, pivots, snap points and colliders:
    /// finewood a pegged frame round boards, a post in its middle; Yggdrasil wood the dvergr's banded pales.
    /// </summary>
    public static class WoodWalls
    {
        private const float Stile = 0.2f;

        /// <summary>2 m by 2 m, its middle at the origin.</summary>
        public static void Wall(Shape s, Timber t) => Panel(s, t, 1f, -1f, 1f);

        /// <summary>2 m wide and 1 m high, its middle at the origin.</summary>
        public static void Half(Shape s, Timber t) => Panel(s, t, 1f, -0.5f, 0.5f);

        /// <summary>1 m by 1 m, standing on the origin.</summary>
        public static void Quarter(Shape s, Timber t) => Panel(s, t, 0.5f, 0f, 1f);

        private static void Panel(Shape s, Timber t, float half, float bottom, float top)
        {
            Stretch.Wall(s, t, Frame.Identity, -half, half, bottom, top);
            if (t.Tier == Tier.Finewood)
                Framing(s, t, half, bottom, top);
            s.Collider(Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(half * 2f, top - bottom, Joinery.FrameDeep), true);
            foreach (float x in new[] { half, -half })
            {
                s.Snap("top", x, top, 0f);
                s.Snap("bottom", x, bottom, 0f);
            }
        }

        // The post in the middle, tenoned into the sills and pegged; in the high wall a rail to either side of it.
        private static void Framing(Shape s, Timber t, float half, float bottom, float top)
        {
            const float deep = Joinery.FrameDeep - 0.02f;
            float low = bottom + Joinery.Sill, high = top - Joinery.Sill, middle = (low + high) * 0.5f;
            Joinery.Framed(s, t, Frame.Identity, Frame.At(0f, middle, 0f), new Vector3(Stile, high - low + 0.02f, deep), 1);
            bool rails = top - bottom > 1.5f;
            foreach (float side in new[] { -1f, 1f })
            {
                if (rails)
                    Joinery.Framed(s, t, Frame.Identity, Frame.At(side * (half + Stile * 0.5f) * 0.5f, middle, 0f), new Vector3(half - Stile * 0.5f - Joinery.Short, 0.16f, deep - 0.02f), 0);
                foreach (float face in new[] { -1f, 1f })
                {
                    float z = face * Joinery.FrameDeep * 0.5f;
                    Woodwork.Peg(s, t, Frame.Identity, side * 0.05f, bottom + Joinery.Sill * 0.5f, z, face);
                    Woodwork.Peg(s, t, Frame.Identity, side * 0.05f, top - Joinery.Sill * 0.5f, z, face);
                }
            }
        }
    }
}
