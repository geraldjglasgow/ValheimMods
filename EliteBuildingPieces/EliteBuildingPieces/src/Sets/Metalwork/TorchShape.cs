using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Furnishing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// The game's standing iron torch in the other metals: a pole and a basket of ribs under a ring, on its pivot, so its
    /// flame burns where it does. The ribs end in the metal's tips and the pole carries its knot (<see cref="Shaft"/>).
    /// </summary>
    public static class TorchShape
    {
        private const float Foot = -0.654f, Neck = 0.47f, Hoop = 0.7f, Radius = 0.108f;
        private const int Ribs = 5;

        public static void Standing(Shape s, Metal m)
        {
            Shaft.Pole(s, m, new Vector3(0f, Foot, 0f), new Vector3(0f, Neck, 0f), 0.05f, 0.1f);
            Swatch sheet = Smith.Sheet(m);
            s.Lathe(Frame.Identity, new[] { new Vector2(0.03f, Neck - 0.05f), new Vector2(0.036f, Neck), new Vector2(0.062f, 0.6f), new Vector2(0.05f, 0.6f), new Vector2(0f, 0.55f) }, sheet, 8);
            ChandelierParts.Hoop(s, Hoop, Radius + 0.012f, 0.042f, 0.02f, sheet, 10);
            for (int i = 0; i < Ribs; i++)
            {
                Vector3 low = ChandelierParts.Round(i, Ribs, 0.036f, Neck + 0.02f), high = ChandelierParts.Round(i, Ribs, Radius, Hoop + 0.02f);
                s.Beam(low, high, 0.02f, 0.02f, m.Swatch, 0f);
                Smith.Tip(s, m, Frame.At(high - new Vector3(0f, 0.004f, 0f)).TurnY(-i * 360f / Ribs + 90f), 0.026f);
            }
            for (int i = 0; i < 3; i++)
                s.Beam(ChandelierParts.Round(i, 3, 0.02f, Foot + 0.1f), ChandelierParts.Round(i, 3, 0.13f, Foot + 0.012f), 0.026f, 0.026f, m.Swatch, 0f);
            s.Collider(Frame.At(0f, 0.085f, 0f), new Vector3(0.23f, 1.476f, 0.23f), true);
        }
    }
}