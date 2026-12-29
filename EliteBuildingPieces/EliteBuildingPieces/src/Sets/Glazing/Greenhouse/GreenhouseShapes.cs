using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crystal;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing.Greenhouse
{
    /// <summary>
    /// The greenhouse's walls, gables and roofs, each a sheet of glass on the pivot and snap points of the game's wooden piece of
    /// that shape, so they join each other and any other house.
    /// </summary>
    public static class GreenhouseShapes
    {
        private const float Lift = 0.045f;
        private static readonly float[] thirds = { -0.333f, 0.333f }, none = { };

        /// <summary>2 m by 2 m, its middle at the pivot.</summary>
        public static void Wall(Shape s, Metal m) => Panel(s, m, 1f, -1f, 1f, thirds, new[] { 0f });

        /// <summary>1 m by 1 m, standing on its pivot.</summary>
        public static void Small(Shape s, Metal m) => Panel(s, m, 0.5f, 0f, 1f, new[] { 0f }, none);

        private static void Panel(Shape s, Metal m, float half, float low, float high, float[] uprights, float[] levels)
        {
            GlassSheet.Lay(s, Frame.Identity, m, Rect.MinMaxRect(-half, low, half, high), uprights, levels);
            s.Collider(Frame.At(0f, (low + high) * 0.5f, 0f), new Vector3(half * 2f, high - low, GlassSheet.Deep), true);
            CrystalWindows.Corners(s, half, low, high, 0f);
        }

        /// <summary>The gables under both slopes: the tall side at +x.</summary>
        public static void Gable26(Shape s, Metal m) => Gable(s, m, 1f, none);

        public static void Gable45(Shape s, Metal m) => Gable(s, m, 2f, new[] { 0.9f });

        private static void Gable(Shape s, Metal m, float rise, float[] levels)
        {
            const int steps = 5;
            GlassSheet.Lay(s, Frame.Identity, m, new[] { new Vector2(-1f, 0f), new Vector2(1f, 0f), new Vector2(1f, rise) }, thirds, levels);
            float length = Mathf.Sqrt(4f + rise * rise);
            Frame slope = Frame.At(0f, rise * 0.5f, 0f).TurnZ(Mathf.Atan2(rise, 2f) * Mathf.Rad2Deg);
            s.Collider(slope.Move(0f, -0.04f, 0f), new Vector3(length - 0.12f, 0.08f, GlassSheet.Deep), true);
            s.Collider(Frame.At(0f, 0.03f, 0f), new Vector3(2f, 0.06f, GlassSheet.Deep), true);
            for (int i = 1; i < steps; i++)
            {
                float high = rise * i / steps;
                s.Collider(Frame.At(-1f + 2f * (i + 0.5f) / steps, high * 0.5f, 0f), new Vector3(2f / steps, high, GlassSheet.Deep), true);
            }
            s.Snap("top", 1f, rise, 0f);
            s.Snap("bottom", -1f, 0f, 0f);
            s.Snap("bottom", 1f, 0f, 0f);
        }

        // ---- Roofs: in a slope's frame, x across the roof, y up it, z out of it ----

        private static Frame Slope(float rise, float middle) => Frame.At(0f, middle, 0f).TurnX(Mathf.Atan2(rise, 2f) * Mathf.Rad2Deg - 90f);

        private static float Length(float rise) => Mathf.Sqrt(4f + rise * rise);

        public static void Roof26(Shape s, Metal m) => Roof(s, m, 1f, 0.5f, 0f, new[] { 0f });

        public static void Roof45(Shape s, Metal m) => Roof(s, m, 2f, 0f, -1f, new[] { -0.44f, 0.44f });

        private static void Roof(Shape s, Metal m, float rise, float middle, float foot, float[] levels)
        {
            float half = Length(rise) * 0.5f;
            Tile(s, m, Slope(rise, middle), -half, half, levels);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, foot + rise, -1f);
                s.Snap("bottom", x, foot, 1f);
            }
        }

        private static void Tile(Shape s, Metal m, Frame slope, float low, float high, float[] levels)
        {
            GlassSheet.Lay(s, slope.Move(0f, 0f, Lift), m, Rect.MinMaxRect(-1f, low, 1f, high), thirds, levels);
            s.Collider(slope.Move(0f, (low + high) * 0.5f, Lift), new Vector3(2f, high - low, GlassSheet.Deep));
        }

        public static void Ridge26(Shape s, Metal m) => Ridge(s, m, 1f, none);

        public static void Ridge45(Shape s, Metal m) => Ridge(s, m, 2f, none);

        /// <summary>Two half tiles and the ridge bar over them.</summary>
        private static void Ridge(Shape s, Metal m, float rise, float[] levels)
        {
            float top = rise * 0.5f, high = Length(rise) * 0.5f;
            foreach (float turn in new[] { 0f, 180f })
            {
                Frame side = Frame.At(0f, 0f, 0f).TurnY(turn).Move(0f, 0f, 1f).TurnX(Mathf.Atan2(rise, 2f) * Mathf.Rad2Deg - 90f);
                Tile(s, m, side, 0f, high, levels);
            }
            s.Box(Frame.At(0f, top + 0.085f, 0f), new Vector3(2f, 0.09f, 0.15f), m.Swatch, 0, 0.02f);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("bottom", x, 0f, 1f);
                s.Snap("bottom", x, 0f, -1f);
                s.Snap("edge", x, top, 0f);
            }
        }
    }
}
