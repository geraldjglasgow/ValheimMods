using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The straight windows: a casing in the material's own way (<see cref="TimberCasing"/>), and in it one sheet of bars
    /// (<see cref="Fretwork"/>) with a crystal pane in each opening. As deep as the game's wood and crystal walls and on
    /// their snap points, so they take a wall's place.
    /// </summary>
    public static class CrystalWindows
    {
        /// <summary>1 m by 1 m, standing on its pivot like the crystal wall.</summary>
        public static void Small(Shape s, Timber t) => Window(s, t, 0.5f, 0f, 1f, 2, 2);

        /// <summary>1 m wide and 2 m high, its middle at the pivot like the 2 m walls.</summary>
        public static void Tall(Shape s, Timber t) => Window(s, t, 0.5f, -1f, 1f, 2, 3);

        /// <summary>2 m by 2 m, its middle at the pivot.</summary>
        public static void Large(Shape s, Timber t) => Window(s, t, 1f, -1f, 1f, 3, 3);

        private static void Window(Shape s, Timber t, float half, float bottom, float top, int columns, int rows)
        {
            Rect clear = TimberCasing.Round(s, t, half, bottom, top);
            Bars(s, clear, columns, rows, Sheet(t));
            Body(s, half, bottom, top);
        }

        public static void Small(Shape s, Mason m) => Window(s, m, 0.5f, 0f, 1f, 2, 2);

        public static void Tall(Shape s, Mason m) => Window(s, m, 0.5f, -1f, 1f, 2, 3);

        public static void Large(Shape s, Mason m) => Window(s, m, 1f, -1f, 1f, 3, 3);

        private static void Window(Shape s, Mason m, float half, float bottom, float top, int columns, int rows)
        {
            Rect clear = StoneCasing.Round(s, m, half, bottom, top);
            Bars(s, clear, columns, rows, StoneCasing.Bars(m));
            StoneCasing.Body(s, m, clear, half, bottom, top);
        }

        /// <summary>The bars' measures in wood.</summary>
        public static Fretwork.Cut Sheet(Timber t) => new Fretwork.Cut(TimberCasing.Bars(t), 0.17f, 0.075f, 0.035f, 0.016f);

        /// <summary>The bars of an upright window and their panes.</summary>
        public static void Bars(Shape s, Rect clear, int columns, int rows, Fretwork.Cut cut) =>
            Fretwork.Lattice(s, Frame.Identity, clear, columns, rows, cut,
                pane => CrystalPanes.Pane(s, Frame.At(0f, 0f, s.Vary(-0.012f, 0.012f)), pane.xMin, pane.xMax, pane.yMin, pane.yMax));

        /// <summary>
        /// One solid box, no roof to what stands under it (the game's walls are the same), and the walls' four corners to
        /// snap by.
        /// </summary>
        public static void Body(Shape s, float half, float bottom, float top)
        {
            s.Collider(Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(half * 2f, top - bottom, TimberCasing.Deep), true);
            Corners(s, half, bottom, top, 0f);
        }

        /// <summary>A wall's four corners to snap by.</summary>
        public static void Corners(Shape s, float half, float bottom, float top, float z)
        {
            foreach (float x in new[] { half, -half })
            {
                s.Snap("top", x, top, z);
                s.Snap("bottom", x, bottom, z);
            }
        }
    }
}
