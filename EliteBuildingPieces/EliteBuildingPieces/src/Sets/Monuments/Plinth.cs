using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>
    /// The plinth under every statue, and a piece of its own: a foot, a shaft and a cap, hewn blocks in the statue's kind
    /// of stone. Its pivot is on the ground, in its middle; the front is -z.
    /// </summary>
    public static class Plinth
    {
        /// <summary>The top of the cap, where a statue (or an item stand) stands.</summary>
        public const float Top = 0.8f;

        private const float Foot = 0.2f, Cap = 0.16f;

        /// <summary>The plain plinth: 0.8 m high, 1.1 m square at the cap.</summary>
        public static void Alone(Shape s)
        {
            Build(s, Rock.Standing);
            s.Snap("top", 0f, Top, 0f);
        }

        public static void Build(Shape s, Swatch stone)
        {
            Block(s, stone, -0.12f, Foot, 1.22f);
            Block(s, stone, Foot - 0.05f, Top - Cap + 0.05f, 0.96f);
            Block(s, stone, Top - Cap, Top, 1.1f);
            s.Collider(Frame.At(0f, Foot * 0.5f, 0f), new Vector3(1.22f, Foot, 1.22f));
            s.Collider(Frame.At(0f, (Foot + Top - Cap) * 0.5f, 0f), new Vector3(0.96f, Top - Cap - Foot, 0.96f));
            s.Collider(Frame.At(0f, Top - Cap * 0.5f, 0f), new Vector3(1.1f, Cap, 1.1f));
            s.Snap("bottom", 0f, 0f, 0f);
        }

        private static void Block(Shape s, Swatch stone, float bottom, float top, float wide) =>
            Sculpt.Hewn(s, Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(wide, top - bottom, wide), stone, 0.035f);
    }
}
