using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing.Greenhouse
{
    /// <summary>
    /// The greenhouse's moving glass: a door in a 2 m wall with a fixed light on either side, on the wood door's place, and a
    /// window of two casements on the wood shutter's. The game's own door and shutter do the work; the leaves follow
    /// (<see cref="Swing"/>).
    /// </summary>
    public static class GreenhouseDoors
    {
        private const float Inside = 0.66f, Sill = 0.05f, Rail = 0.07f, Thin = 0.115f;

        // The leaves reach this far into the frame, which is deeper: no light comes through round them.
        private const float Into = 0.008f;

        private static readonly float[] none = { };

        /// <summary>2 m by 2 m, its middle at the pivot. The rail over the leaf has no collider: a player would stop at it.</summary>
        public static void Door(Shape s, Metal m)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Rect light = side < 0f ? Rect.MinMaxRect(-1f, -1f, -Inside, 1f) : Rect.MinMaxRect(Inside, -1f, 1f, 1f);
                GlassSheet.Lay(s, Frame.Identity, m, light, none, new[] { 0f });
                s.Collider(Frame.At(light.center.x, 0f, 0f), new Vector3(light.width, 2f, GlassSheet.Deep), true);
                s.Snap("top", side, 1f, 0f);
                foreach (float z in new[] { 0f, 0.264f, -0.264f })
                    s.Snap("bottom", side, -1f, z);
            }
            GlassSheet.Bar(s, Frame.Identity, m, -Inside - 0.01f, 1f - Rail, Inside + 0.01f, 1f);
            GlassSheet.Bar(s, Frame.Identity, m, -Inside - 0.01f, -1f, Inside + 0.01f, Sill - 1f);
            // For its hold on what it stands on, not to step over.
            s.Collider(Frame.At(0f, -0.99f, 0f), new Vector3(2f, 0.02f, GlassSheet.Deep), true);
            Leaf(s.Node(Swing.Right, Frame.At(Inside, 0f, 0f)), m);
        }

        // In the hinge's frame: it hangs toward -x.
        private static void Leaf(Shape s, Metal m)
        {
            const float wide = Inside * 2f + Into, low = Sill - 1f - Into, high = 1f - Rail + Into;
            GlassSheet.Lay(s, Frame.Identity, m, Rect.MinMaxRect(-wide, low, Into, high), new[] { -Inside }, new[] { -0.3f, 0.32f }, Thin);
            foreach (float side in new[] { -1f, 1f })
                s.Beam(new Vector3(-wide + 0.03f, -0.14f, side * 0.09f), new Vector3(-wide + 0.03f, 0.16f, side * 0.09f), 0.04f, 0.075f, m.Swatch, 0.01f);
            s.Collider(Frame.At(-Inside, (low + high) * 0.5f, 0f), new Vector3(Inside * 2f, high - low, 0.12f), true);
        }

        /// <summary>1 m by 1 m, its pivot in the middle of the right edge.</summary>
        public static void Window(Shape s, Metal m)
        {
            const float jamb = 0.07f, open = 1f - jamb * 2f;
            foreach (float x in new[] { -1f, -jamb })
            {
                GlassSheet.Bar(s, Frame.Identity, m, x, -0.5f, x + jamb, 0.5f);
                s.Collider(Frame.At(x + jamb * 0.5f, 0f, 0f), new Vector3(jamb, 1f, GlassSheet.Deep), true);
            }
            foreach (float y in new[] { -0.5f, 0.5f - jamb })
            {
                GlassSheet.Bar(s, Frame.Identity, m, -1f + jamb, y, -jamb, y + jamb);
                s.Collider(Frame.At(-0.5f, y + jamb * 0.5f, 0f), new Vector3(open, jamb, GlassSheet.Deep), true);
            }
            Casement(s.Node(Swing.Right, Frame.At(-jamb, 0f, 0f)), m, open, -1f);
            Casement(s.Node(Swing.Left, Frame.At(-1f + jamb, 0f, 0f)), m, open, 1f);
            foreach (float x in new[] { 0f, -1f })
            {
                s.Snap("top", x, 0.5f, 0f);
                s.Snap("bottom", x, -0.5f, 0f);
            }
        }

        // In its hinge's frame: it hangs this way along x.
        private static void Casement(Shape s, Metal m, float open, float way)
        {
            float wide = open * 0.5f, high = open * 0.5f + Into, a = way * -Into, b = way * wide;
            GlassSheet.Lay(s, Frame.Identity, m, Rect.MinMaxRect(Mathf.Min(a, b), -high, Mathf.Max(a, b), high), none, new[] { 0f }, Thin);
            s.Collider(Frame.At((a + b) * 0.5f, 0f, 0f), new Vector3(wide, open, 0.1f), true);
        }
    }
}
