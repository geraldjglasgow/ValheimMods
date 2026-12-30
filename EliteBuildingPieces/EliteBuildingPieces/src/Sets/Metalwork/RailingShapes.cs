using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// A railing 2 m long and 1 m high for balconies, stairs and bridges, and the gate that goes with it, standing on their
    /// pivot like the game's stone fence and on the same snap points. Each panel has a post at both ends, so a single one
    /// stands by itself. The gate's leaf hangs at its right post (<see cref="Swing.Right"/>).
    /// </summary>
    public static class RailingShapes
    {
        /// <summary>A post's height, the foot rail's, the hand rail's underside and its thickness.</summary>
        public const float High = 0.9f, Low = 0.14f, Top = 0.82f, Hand = 0.05f;

        private const float Thick = 0.08f, Middle = 1f - Thick * 0.5f;
        private const int Cells = 6;

        public static void Panel(Shape s, Metal m)
        {
            Posts(s, m);
            const float wide = 2f - Thick * 2f;
            Rails(s, m, 0f, wide + 0.02f);
            Tracery.Row(s, m, Frame.At(0f, (Low + Top) * 0.5f, 0f), wide, Top - Low, Cells);
            Spikes(s, m, 0f, wide);
            s.Collider(Frame.At(0f, 0.5f, 0f), new Vector3(2f, 1f, 0.12f), true);
        }

        public static void Gate(Shape s, Metal m)
        {
            Posts(s, m);
            foreach (float side in new[] { 1f, -1f })
                s.Collider(Frame.At(side * Middle, 0.5f, 0f), new Vector3(Thick, 1f, 0.12f), true);
            const float gap = 0.02f, wide = 2f - Thick * 2f - gap * 2f;
            Shape leaf = s.Node(Swing.Right, Frame.At(1f - Thick - gap, 0f, 0f));
            foreach (float x in new[] { -0.025f, 0.025f - wide })
                leaf.Beam(new Vector3(x, Low - 0.05f, 0f), new Vector3(x, Top + 0.05f, 0f), 0.05f, 0.05f, m.Swatch, 0f);
            Rails(leaf, m, wide * -0.5f, wide - 0.04f);
            Tracery.Row(leaf, m, Frame.At(wide * -0.5f, (Low + Top) * 0.5f, 0f), wide - 0.1f, Top - Low, Cells);
            Spikes(leaf, m, wide * -0.5f, wide - 0.1f);
            foreach (float y in new[] { Low, Top })
                leaf.Box(Frame.At(0.004f, y + (y > 0.5f ? -0.1f : 0.1f), 0f), new Vector3(0.05f, 0.08f, 0.085f), m.Swatch);
            Latch(leaf, m, 0.025f - wide);
            leaf.Collider(Frame.At(wide * -0.5f, 0.5f, 0f), new Vector3(wide, 0.86f, 0.1f), true);
        }

        // Black metal's bars go on through the handrail.
        private static void Spikes(Shape s, Metal m, float middle, float wide)
        {
            for (int i = 0; m == Metal.BlackMetal && i < Cells; i++)
                Spike(s, m, new Vector3(middle + ((i + 0.5f) / Cells - 0.5f) * wide, Top + Hand, 0f));
        }

        /// <summary>A bar's end standing out of the handrail at this place on it.</summary>
        public static void Spike(Shape s, Metal m, Vector3 on) => Smith.Tip(s, m, Frame.At(on.x, on.y - 0.002f, on.z), 0.036f);

        private static void Latch(Shape leaf, Metal m, float x)
        {
            const float y = 0.56f;
            leaf.Box(Frame.At(x + 0.02f, y, 0f), new Vector3(0.12f, 0.13f, 0.07f), m.Swatch);
            foreach (float way in new[] { 1f, -1f })
                Smith.Boss(leaf, m, Smith.Facing(x + 0.02f, y, way * 0.034f, way), 0.026f);
        }

        private static void Posts(Shape s, Metal m)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                Post(s, m, Frame.At(side * Middle, 0f, 0f), High);
                s.Snap("top", side, 1f, 0f);
                s.Snap("bottom", side, 0f, 0f);
            }
        }

        /// <summary>A post standing on this frame, so high, with the metal's tip and a foot plate.</summary>
        public static void Post(Shape s, Metal m, Frame foot, float high)
        {
            Smith.Bar(s, m, foot.Origin, foot.Point(new Vector3(0f, high, 0f)), Thick);
            // Turned across, so the curls of two panels side by side do not meet.
            Smith.Tip(s, m, Frame.At(0f, high, 0f).TurnY(90f).In(foot), Thick * 0.8f);
            s.Box(Frame.At(0f, 0.025f, 0f).In(foot), new Vector3(Thick - 0.004f, 0.05f, 0.17f), m.Swatch, 0);
        }

        /// <summary>The handrail, broad for a hand, and the rail at the foot.</summary>
        public static void Rails(Shape s, Metal m, float middle, float wide)
        {
            s.Box(Frame.At(middle, Top + Hand * 0.5f, 0f), new Vector3(wide, Hand, 0.095f), m.Swatch, 0, 0.012f);
            s.Box(Frame.At(middle, Low - 0.02f, 0f), new Vector3(wide, 0.045f, 0.055f), m.Swatch, 0);
        }
    }
}