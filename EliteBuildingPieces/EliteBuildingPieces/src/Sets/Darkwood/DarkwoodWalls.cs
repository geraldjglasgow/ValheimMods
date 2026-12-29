using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Darkwood
{
    /// <summary>
    /// The straight darkwood walls: upright brown boards between tarred sills, on the wood walls' three sizes, with their
    /// pivots, snap points and colliders (which rain gets past, as past the game's).
    /// </summary>
    public static class DarkwoodWalls
    {
        /// <summary>2 m by 2 m, its middle at the origin.</summary>
        public static void Wall(Shape s, Timber t) => Panel(s, t, 1f, -1f, 1f);

        /// <summary>2 m wide and 1 m high, its middle at the origin.</summary>
        public static void Half(Shape s, Timber t) => Panel(s, t, 1f, -0.5f, 0.5f);

        /// <summary>1 m by 1 m, standing on the origin.</summary>
        public static void Quarter(Shape s, Timber t) => Panel(s, t, 0.5f, 0f, 1f);

        private static void Panel(Shape s, Timber t, float half, float bottom, float top)
        {
            const float hidden = 0.004f;
            Joinery.Boards(s, t, Frame.Identity, -half, half, bottom + hidden, top - hidden);
            Joinery.Level(s, t, Frame.Identity, -half, half, bottom);
            Joinery.Level(s, t, Frame.Identity, -half, half, top - Joinery.Sill);
            s.Collider(Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(half * 2f, top - bottom, Joinery.FrameDeep), true);
            foreach (float x in new[] { half, -half })
                s.Snap("top", x, top, 0f);
            foreach (float x in new[] { half, -half })
                s.Snap("bottom", x, bottom, 0f);
        }
    }
}
