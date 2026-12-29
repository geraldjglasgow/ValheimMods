using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Furnishing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>The released iron chandelier's ring (<see cref="ChandelierShapes.Ring"/>) in the other metals, their marks round its hoop and their tip under it.</summary>
    public static class RingShape
    {
        private const float Hoop = 0.5f;

        public static void Chandelier(Shape s, Metal m)
        {
            ChandelierShapes.Ring(s, Smith.Sheet(m));
            for (int i = 0; i < 8; i++)
            {
                Vector3 at = ChandelierParts.Round(i, 8, Hoop - 0.002f, 0f), out_ = new Vector3(at.x, 0f, at.z).normalized, along = Vector3.Cross(out_, new Vector3(0f, 1f, 0f));
                Smith.Boss(s, m, new Frame(at, along, out_, Vector3.Cross(along, out_)), 0.024f);
            }
            Smith.Tip(s, m, Frame.At(0f, -0.02f, 0f).TurnX(180f), 0.055f);
        }
    }
}