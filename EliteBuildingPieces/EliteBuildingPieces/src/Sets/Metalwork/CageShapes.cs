using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// The game's iron cage walls and floors in the other metals: its own panel of five uprights and four straps, with the
    /// metal's mark over each of its rivets. Same size, pivot and snap points, so the metals mix. Flametal's panel is forged
    /// anew, its uprights twisted.
    /// </summary>
    public static class CageShapes
    {
        // Measured from the game's panels: half a bar, a strap's height and where it lies in front of the bars.
        private const float Bar = 0.076f, StrapHigh = 0.1f, StrapBack = -0.037f, StrapFront = -0.072f, Below = 0.09f, Above = 0.072f;

        public static void Wall2x2(Shape s, Metal m)
        {
            Panel(s, m, Frame.At(0f, -1f, 0f), 2, false);
            s.Collider(Frame.Identity, new Vector3(2f, 2f, 0.1f), true);
            Upright(s, 1f, -1f, 1f);
        }

        public static void Wall1x1(Shape s, Metal m)
        {
            Panel(s, m, Frame.Identity, 1, false);
            s.Collider(Frame.At(0f, 0.5f, 0f), new Vector3(1f, 1f, 0.1f), true);
            Upright(s, 0.5f, 0f, 1f);
        }

        public static void Floor2x2(Shape s, Metal m)
        {
            Panel(s, m, Frame.At(0f, 0f, -1f).TurnX(90f), 2, true);
            s.Collider(Frame.Identity, new Vector3(2f, 0.1f, 2f), true);
            Level(s, 1f, 0f, -1f, 1f);
        }

        /// <summary>The game's small floor hangs half a metre below its pivot and behind it: so does this one.</summary>
        public static void Floor1x1(Shape s, Metal m)
        {
            Panel(s, m, Frame.At(0f, -0.5f, 0f).TurnY(180f).TurnX(90f), 1, true);
            s.Collider(Frame.At(0f, -0.5f, -0.5f), new Vector3(1f, 0.1f, 1f), true);
            Level(s, 0.5f, -0.5f, -1f, 0f);
        }

        private static void Upright(Shape s, float half, float bottom, float top)
        {
            foreach (float x in new[] { half, -half })
            {
                s.Snap("top", x, top, 0f);
                s.Snap("bottom", x, bottom, 0f);
            }
        }

        private static void Level(Shape s, float half, float y, float back, float front)
        {
            foreach (float x in new[] { half, -half })
            {
                s.Snap("corner", x, y, front);
                s.Snap("corner", x, y, back);
            }
        }

        // The panel stands on the frame's origin, x across, y up, its straps toward -z.
        private static void Panel(Shape s, Metal m, Frame at, int size, bool floor)
        {
            if (m == Metal.Flametal)
                Forged(s, m, at, size);
            else if (m.Swatch.Look.Base != null)
                s.Borrow(Prefab(size), "New/default", at, Vector3.one, m.Swatch.Look);
            else
                s.Carve(Prefab(size), "New/default", at, Vector3.one, m.Swatch);
            for (int i = 1; i < size * 2; i++)
            {
                for (int k = 0; k < size * 2; k++)
                    Smith.Boss(s, m, at.Move(i * 0.5f - size * 0.5f, 0.25f + k * 0.5f, StrapFront + 0.002f).TurnX(-90f), 0.036f, floor);
            }
        }

        private static string Prefab(int size) => size == 2 ? "iron_wall_2x2" : "iron_wall_1x1";

        private static void Forged(Shape s, Metal m, Frame at, int size)
        {
            float half = size * 0.5f;
            foreach (float side in new[] { 1f, -1f })
                s.Box(at.Move(side * (half - Bar * 0.25f), size * 0.5f, 0f), new Vector3(Bar * 0.5f, size, Bar), m.Swatch);
            for (int i = 1; i < size * 2; i++)
            {
                float x = i * 0.5f - half;
                for (int k = 0; k < size; k++)
                    Smith.Bar(s, m, at.Point(new Vector3(x, k, 0f)), at.Point(new Vector3(x, k + 1f, 0f)), Bar);
                Smith.Point(s, m, at.Move(x, size, 0f), Bar, Above);
                Smith.Point(s, m, at.Move(x, 0f, 0f).TurnX(180f), Bar, Below);
            }
            for (int k = 0; k < size * 2; k++)
                s.Box(at.Move(0f, 0.25f + k * 0.5f, (StrapBack + StrapFront) * 0.5f), new Vector3(size, StrapHigh, StrapBack - StrapFront), m.Swatch, 0);
        }
    }
}
