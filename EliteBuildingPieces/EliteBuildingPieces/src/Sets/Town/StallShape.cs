using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crossings;
using EliteBuildingPieces.Sets.Furnishing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The market stall's look: an oak counter 2 m wide with two steps of five places for the goods, under a striped awning on
    /// four poles. Buyers stand in front (-z). Each place is a bare node (<c>place_0</c>.. as the slots of its chest run) where
    /// <see cref="StallView"/> sets what lies in that slot.
    /// </summary>
    public static class StallShape
    {
        public const int Across = 5, Rows = 2;
        public const string PlaceName = "place_";

        private const float Pole = 0.97f, Front = -0.5f, Back = 0.52f, Low = 0.88f, High = 1.07f, Pitch = 0.376f;

        private static readonly Look weave = Look.Of("jute_carpet", "jute_carpet");
        private static readonly Rect cloth = Rect.MinMaxRect(0.08f, 0.04f, 0.92f, 0.96f);
        private static readonly Swatch red = new Swatch(weave, cloth, false, 2f, 1.6f);
        private static readonly Swatch pale = new Swatch(Look.Tinted("ebp_linen", weave, new Color(1.4f, 2.6f, 2.25f), 0f, 0.05f), cloth, false, 2f, 1.6f);

        public static void Stall(Shape s)
        {
            Frames(s);
            Counter(s);
            Awning(s);
            for (int i = 0; i < Across * Rows; i++)
                s.Node(PlaceName + i, Frame.At((i % Across - (Across - 1) * 0.5f) * Pitch, i < Across ? High + 0.004f : Low + 0.004f, i < Across ? 0.14f : -0.27f));
            // Two boxes over the goods as well: the stall answers wherever a buyer looks at them.
            s.Collider(Frame.At(0f, 0.45f, -0.08f), new Vector3(1.96f, 0.9f, 0.9f));
            s.Collider(Frame.At(0f, 1.15f, 0f), new Vector3(1.9f, 0.5f, 0.72f));
            foreach (float x in new[] { -Pole, Pole })
            {
                s.Collider(Frame.At(x, 1.15f, Front), new Vector3(0.1f, 2.3f, 0.1f));
                s.Collider(Frame.At(x, 1.25f, Back), new Vector3(0.1f, 2.5f, 0.1f));
            }
            s.Collider(Slope.Move(0f, -0.02f, 0f), new Vector3(2.3f, 0.06f, 1.66f));
            foreach ((float x, float z) in new[] { (1f, 0.5f), (-1f, 0.5f), (1f, -0.5f), (-1f, -0.5f) })
                s.Snap("bottom", x, 0f, z);
        }

        // Four poles, joined under the counter and by the beams the awning lies on.
        private static void Frames(Shape s)
        {
            foreach (float x in new[] { -Pole, Pole })
            {
                s.Beam(new Vector3(x, 0f, Front), new Vector3(x, 2.13f, Front), 0.1f, 0.1f, FurnishingSwatches.DarkOak, 0.018f);
                s.Beam(new Vector3(x, 0f, Back), new Vector3(x, 2.5f, Back), 0.1f, 0.1f, FurnishingSwatches.DarkOak, 0.018f);
                s.Beam(new Vector3(x, 0.3f, Front), new Vector3(x, 0.3f, Back), 0.08f, 0.08f, FurnishingSwatches.DarkOak, 0.012f);
                s.Beam(new Vector3(x, 1.78f, Front + 0.02f), new Vector3(x - Mathf.Sign(x) * 0.34f, 2.09f, Front), 0.07f, 0.06f, FurnishingSwatches.DarkOak, 0.012f);
                foreach (float z in new[] { Front, Back })
                    Ropes.Wind(s, Frame.At(x, (z < 0f ? 2.13f : 2.5f) - 0.06f, z), 0.075f, 0.018f, 3);
            }
            s.Beam(new Vector3(-1.13f, 2.1f, Front), new Vector3(1.13f, 2.1f, Front), 0.085f, 0.085f, FurnishingSwatches.DarkOak, 0.016f);
            s.Beam(new Vector3(-1.13f, 2.47f, Back), new Vector3(1.13f, 2.47f, Back), 0.085f, 0.085f, FurnishingSwatches.DarkOak, 0.016f);
        }

        // Upright boards in front and at the sides, the counter's board, and the step behind it.
        private static void Counter(Shape s)
        {
            float left = -0.92f;
            foreach (float wide in new[] { 0.31f, 0.29f, 0.33f, 0.3f, 0.32f, 0.29f })
            {
                s.Box(Frame.At(left + wide * 0.5f, 0.46f, Front + 0.05f + s.Vary(-0.006f, 0.006f)), new Vector3(wide, 0.76f, 0.05f), FurnishingSwatches.LightOak, 1, 0.01f);
                left += wide;
            }
            foreach (float x in new[] { -Pole + 0.01f, Pole - 0.01f })
                s.Box(Frame.At(x, 0.62f, 0f), new Vector3(0.05f, 0.42f, 0.94f), FurnishingSwatches.LightOak, 2, 0.01f);
            s.Box(Frame.At(0f, 0.2f, Front + 0.015f), new Vector3(1.86f, 0.09f, 0.05f), FurnishingSwatches.DarkOak, 0, 0.012f);
            s.Box(Frame.At(0f, Low - 0.035f, -0.32f), new Vector3(2.02f, 0.07f, 0.5f), FurnishingSwatches.LightOak, 0, 0.016f);
            s.Box(Frame.At(0f, (Low + High) * 0.5f - 0.03f, -0.06f), new Vector3(1.86f, High - Low, 0.04f), FurnishingSwatches.DarkOak, 0, 0.008f);
            s.Box(Frame.At(0f, High - 0.03f, 0.13f), new Vector3(1.9f, 0.06f, 0.42f), FurnishingSwatches.LightOak, 0, 0.014f);
            foreach (float x in new[] { -Pole + 0.07f, 0f, Pole - 0.07f })
                s.Beam(new Vector3(x, High - 0.095f, -0.05f), new Vector3(x, High - 0.095f, Back), 0.06f, 0.075f, FurnishingSwatches.DarkOak, 0.01f);
            s.Beam(new Vector3(-Pole, High - 0.1f, Back), new Vector3(Pole, High - 0.1f, Back), 0.08f, 0.07f, FurnishingSwatches.DarkOak, 0.012f);
        }

        // The awning's plane: its middle, y out of the cloth, falling toward the buyers.
        private static Frame Slope => Frame.At(0f, 2.3f, -0.14f).TurnX(-20.5f);

        // Seven strips of cloth, each with a flap in front.
        private static void Awning(Shape s)
        {
            const int strips = 7;
            const float wide = 2.32f / strips, half = 0.83f;
            for (int i = 0; i < strips; i++)
            {
                Swatch dye = i % 2 == 0 ? red : pale;
                Frame at = Slope.Move((i - (strips - 1) * 0.5f) * wide, 0.035f + s.Vary(-0.003f, 0.003f), 0f);
                s.Box(at, new Vector3(wide, 0.024f, half * 2f), dye, 2);
                Vector3 edge = at.Point(new Vector3(0f, 0.004f, -half));
                Solid flap = Solid.Box(new Vector3(wide, 0.26f, 0.022f));
                foreach (float side in new[] { -1f, 1f })
                    flap.Cut(new Vector3(0f, -0.13f, 0f), new Vector3(side * 0.09f, -wide * 0.5f, 0f));
                s.Add(flap, Frame.At(edge.x, edge.y - 0.115f, edge.z).TurnX(s.Vary(-4f, 4f)), dye);
            }
        }
    }
}
