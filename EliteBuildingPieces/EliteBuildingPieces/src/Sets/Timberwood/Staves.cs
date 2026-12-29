using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Timberwood
{
    /// <summary>
    /// What the Timberwood pieces are put together from, measured from the game's stave wall so they stand in line with
    /// it: thick upright boards, a heavy hewn post (the game's own, borrowed) and round-edged rails on the side a builder
    /// stands on (-z).
    /// </summary>
    public static class Staves
    {
        /// <summary>The stave wall's own depths: its boards, and how far its rails stand out in front.</summary>
        public const float Thick = 0.212f, RailMiddle = -0.148f, RailDeep = 0.097f, RailHigh = 0.15f;

        /// <summary>An upright board between two heights, a little uneven in depth.</summary>
        public static void Board(Shape s, float left, float right, float bottom, float top, float thick = Thick) =>
            s.Box(Frame.At((left + right) * 0.5f, (bottom + top) * 0.5f, s.Vary(-0.006f, 0.006f)),
                new Vector3(right - left, top - bottom, thick + s.Vary(-0.01f, 0.01f)), Swatches.TimberBoard, 1, 0.022f);

        /// <summary>The Timberwood pole's hewn post, cut to this width, height and depth.</summary>
        public static void Post(Shape s, float x, float bottom, float width, float height, float deep) =>
            s.Borrow("stave_pole_2m", "New/default", Frame.At(x, bottom, 0f), new Vector3(width / 0.705f, height / 2.03f, deep / 0.705f));

        /// <summary>A rail across the boards' front.</summary>
        public static void Rail(Shape s, float left, float right, float y) =>
            s.Box(Frame.At((left + right) * 0.5f, y, RailMiddle), new Vector3(right - left, RailHigh, RailDeep), Swatches.TimberBoard, 0, 0.032f);

        /// <summary>A wall's snap points, at its four corners.</summary>
        public static void Corners(Shape s, float half, float bottom, float top)
        {
            foreach (float x in new[] { half, -half })
            {
                s.Snap("top", x, top, 0f);
                s.Snap("bottom", x, bottom, 0f);
            }
        }
    }
}