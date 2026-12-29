using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// The game's iron gate in the other metals, 2 m by 3 m on its pivot and snap points: a square frame and a leaf hung at the
    /// right (<see cref="Swing.Right"/>). Its uprights end in the metal's own tips under the head, and its middle band, where
    /// the lock sits, is filled with the metal's tracery. Both sides are alike.
    /// </summary>
    public static class SwingGateShape
    {
        private const float Frame_ = 0.08f, Edge = 1f - Frame_ * 0.5f, Hinge = 0.905f, Wide = 1.81f, Stile = 0.075f, Upright = 0.052f;
        private const float Foot = -0.89f, Head = 1.88f, Low = -0.78f, Under = 0.2f, Over = 0.62f, Crown = 1.5f, Rail = 0.075f;
        private const int Uprights = 6;

        public static void Gate(Shape s, Metal m)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                Bar(s, m, Frame.At(side * Edge, 0.5f, 0f), new Vector3(Frame_, 3f - Frame_ * 2f, Frame_), 1);
                s.Snap("top", side, 2f, 0f);
                s.Snap("bottom", side, -1f, 0f);
            }
            foreach (float y in new[] { 2f - Frame_ * 0.5f, -1f + Frame_ * 0.5f })
                Bar(s, m, Frame.At(0f, y, 0f), new Vector3(2f, Frame_, Frame_ + 0.006f), 0);
            Leaf(s.Node(Swing.Right, Frame.At(Hinge, 0f, 0f)), m);
        }

        // One bar of the frame, and its collider.
        private static void Bar(Shape s, Metal m, Frame at, Vector3 size, int grain)
        {
            s.Box(at, size, m.Swatch, grain);
            s.Collider(at, size, true);
        }

        // In the hinge's frame: the leaf hangs toward -x.
        private static void Leaf(Shape s, Metal m)
        {
            foreach (float x in new[] { Stile * -0.5f, Stile * 0.5f - Wide })
                s.Box(Frame.At(x, (Foot + Head) * 0.5f, 0f), new Vector3(Stile, Head - Foot, Stile), m.Swatch);
            foreach (float y in new[] { Low, Under, Over, Crown })
                Across(s, m, y, y == Low || y == Crown);
            for (int i = 0; i < Uprights; i++)
                Standing(s, m, X(i));
            Tracery.Row(s, m, Frame.At(Wide * -0.5f, (Under + Over) * 0.5f, 0f), Wide - Stile * 2f, Over - Under - Rail, 7);
            Lock(s, m, 0.13f - Wide);
            foreach (float y in new[] { -0.45f, 1.25f })
                s.Box(Frame.At(0.012f, y, 0f), new Vector3(0.09f, 0.3f, 0.105f), m.Swatch);
            s.Collider(Frame.At(Wide * -0.5f, 0.495f, 0f), new Vector3(Wide, 2.77f, 0.14f), true);
        }

        private static float X(int upright) => -(Stile + (upright + 0.5f) * (Wide - Stile * 2f) / Uprights);

        private static void Across(Shape s, Metal m, float y, bool marked)
        {
            const float deep = 0.07f;
            s.Box(Frame.At(Wide * -0.5f, y, 0f), new Vector3(Wide - Stile * 1.5f, Rail, deep), m.Swatch, 0);
            for (int i = 0; marked && i < Uprights; i++)
            {
                foreach (float way in new[] { 1f, -1f })
                    Smith.Boss(s, m, Smith.Facing(X(i), y, way * (deep * 0.5f - 0.001f), way), 0.026f);
            }
        }

        // Below and above the middle band, which has work of its own.
        private static void Standing(Shape s, Metal m, float x)
        {
            Smith.Bar(s, m, new Vector3(x, Low, 0f), new Vector3(x, Under, 0f), Upright);
            Smith.Bar(s, m, new Vector3(x, Over, 0f), new Vector3(x, Crown + 0.1f, 0f), Upright);
            Smith.Tip(s, m, Frame.At(x, Crown + 0.1f, 0f), Upright);
        }

        private static void Lock(Shape s, Metal m, float x)
        {
            const float y = (Under + Over) * 0.5f, thick = 0.1f, radius = 0.062f;
            s.Box(Frame.At(x, y, 0f), new Vector3(0.24f, 0.3f, thick), m.Swatch, 1, 0.012f);
            foreach (float way in new[] { 1f, -1f })
            {
                Smith.Boss(s, m, Smith.Facing(x, y + 0.075f, way * thick * 0.5f, way), 0.022f, true);
                List<Vector3> ring = new List<Vector3>();
                for (int i = 0; i < 8; i++)
                    ring.Add(new Vector3(x + Mathf.Sin(i * Mathf.PI / 4f) * radius, y + 0.015f - Mathf.Cos(i * Mathf.PI / 4f) * radius, way * (thick * 0.5f + 0.014f)));
                s.Sweep(ring, _ => 0.012f, m.Swatch, 5, true);
            }
        }
    }
}