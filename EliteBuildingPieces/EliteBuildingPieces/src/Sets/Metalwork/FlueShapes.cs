using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Furnishing;
using EliteBuildingPieces.Sets.Hearthside;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// The released iron flue and its rain hat (<see cref="IronFlueShapes"/>) in copper and black metal, with the metal's marks
    /// round their bands. Any flue stands on any other and on a stone chimney.
    /// </summary>
    public static class FlueShapes
    {
        private const float Band = 0.243f;

        public static void Pipe(Shape s, Metal m)
        {
            IronFlueShapes.Pipe(s, Smith.Sheet(m));
            foreach (float y in new[] { 0.05f, 1f, 1.95f })
                Marks(s, m, y);
        }

        public static void Hat(Shape s, Metal m)
        {
            IronFlueShapes.Hat(s, Smith.Sheet(m));
            Marks(s, m, 0.05f);
            Smith.Tip(s, m, Frame.At(0f, IronFlueShapes.HatHeight - 0.02f, 0f), 0.055f);
        }

        // On the flats of the twelve-sided band.
        private static void Marks(Shape s, Metal m, float y)
        {
            for (int i = 0; i < 6; i++)
            {
                Vector3 at = ChandelierParts.Round(i, 6, Band * 0.966f, y, 15f);
                Vector3 out_ = new Vector3(at.x, 0f, at.z).normalized, along = Vector3.Cross(out_, new Vector3(0f, 1f, 0f));
                Smith.Boss(s, m, new Frame(at, along, out_, Vector3.Cross(along, out_)), m == Metal.BlackMetal ? 0.018f : 0.022f, true);
            }
        }
    }
}