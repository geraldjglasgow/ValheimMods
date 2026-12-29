using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The straight windows: heavy uprights, a head and a deeper sill, and glazing bars with a crystal pane in each
    /// opening. As deep as the game's wood and crystal walls and on their snap points, so they take a wall's place.
    /// </summary>
    public static class CrystalWindows
    {
        public const float Deep = 0.3f;
        private const float Upright = 0.14f, Rail = 0.13f, Bar = 0.075f, Bevel = 0.02f;

        /// <summary>1 m by 1 m, standing on its pivot like the crystal wall.</summary>
        public static void Small(Shape s, CrystalTimber timber) => Window(s, 0.5f, 0f, 1f, 2, 2, timber);

        /// <summary>1 m wide and 2 m high, its middle at the pivot like the 2 m walls.</summary>
        public static void Tall(Shape s, CrystalTimber timber) => Window(s, 0.5f, -1f, 1f, 2, 3, timber);

        /// <summary>2 m by 2 m, its middle at the pivot.</summary>
        public static void Large(Shape s, CrystalTimber timber) => Window(s, 1f, -1f, 1f, 3, 3, timber);

        private static void Window(Shape s, float half, float bottom, float top, int columns, int rows, CrystalTimber timber)
        {
            Surround(s, half, bottom, top, timber.Frame);
            Glaze(s, new Rect(-half + Upright, bottom + Rail, (half - Upright) * 2f, top - bottom - Rail * 2f), columns, rows, timber.Frame);
            Body(s, half, bottom, top);
        }

        /// <summary>The frame round a window or a panel: uprights the whole height, the head and the sill let into them.</summary>
        public static void Surround(Shape s, float half, float bottom, float top, Swatch wood)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * (half - Upright * 0.5f);
                s.Beam(new Vector3(x, bottom, 0f), new Vector3(x, top, 0f), Upright, Deep, wood, Bevel);
            }
            float inner = half - Upright + 0.025f;
            s.Beam(new Vector3(-inner, top - Rail * 0.5f, 0f), new Vector3(inner, top - Rail * 0.5f, 0f), Rail, Deep - 0.05f, wood, Bevel);
            s.Beam(new Vector3(-inner, bottom + Rail * 0.5f, 0f), new Vector3(inner, bottom + Rail * 0.5f, 0f), Rail, Deep + 0.07f, wood, Bevel);
        }

        // Uprights through, the cross bars between them and a little thinner, so no two faces share a plane.
        private static void Glaze(Shape s, Rect opening, int columns, int rows, Swatch wood)
        {
            float wide = (opening.width - Bar * (columns - 1)) / columns, high = (opening.height - Bar * (rows - 1)) / rows;
            for (int c = 0; c < columns; c++)
            {
                float left = opening.xMin + c * (wide + Bar), right = left + wide;
                if (c > 0)
                    s.Beam(new Vector3(left - Bar * 0.5f, opening.yMin, 0f), new Vector3(left - Bar * 0.5f, opening.yMax, 0f), Bar, 0.15f, wood, 0.012f);
                for (int r = 0; r < rows; r++)
                {
                    float low = opening.yMin + r * (high + Bar);
                    if (r > 0)
                        s.Beam(new Vector3(left - 0.01f, low - Bar * 0.5f, 0f), new Vector3(right + 0.01f, low - Bar * 0.5f, 0f), Bar, 0.12f, wood, 0.012f);
                    CrystalPanes.Pane(s, Frame.At(0f, 0f, s.Vary(-0.012f, 0.012f)), left, right, low, low + high);
                }
            }
        }

        /// <summary>
        /// One solid box, no roof to what stands under it (the game's walls are the same), and the walls' four corners to
        /// snap by.
        /// </summary>
        public static void Body(Shape s, float half, float bottom, float top)
        {
            s.Collider(Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(half * 2f, top - bottom, Deep), true);
            foreach (float x in new[] { half, -half })
            {
                s.Snap("top", x, top, 0f);
                s.Snap("bottom", x, bottom, 0f);
            }
        }
    }
}
