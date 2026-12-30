using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// What closes the bow from below, where it stands out over the gable: the ship's deck, boards from gunwale to gunwale, and the
    /// beam on the gable's top it begins with. So the hall is shut without a gable wall over the walls' height.
    /// </summary>
    public static class BowDeck
    {
        private const float Board = 0.29f, Thick = 0.08f;

        // Every other board lies higher, and each a little as it will: two neighbours never in one plane.
        private const float Step = 0.005f, Uneven = 0.003f;

        // How far its boards end inside the hull's lowest line, within the gunwales, and how far over their feet they lie.
        private const float Inside = 0.2f, Over = 0.03f;

        /// <summary>The beam on the gable wall, half over the hall and half over the bow.</summary>
        public static void Beam(Hull hull) =>
            hull.Shape.Box(Frame.At(0f, 0.107f, -hull.Start), new Vector3(5.8f, 0.21f, 0.34f), hull.Wood.Beam, 0, 0.025f);

        /// <summary>The boards from one place past the gable to another.</summary>
        public static void Boards(Hull hull, float from, float to)
        {
            int count = Mathf.RoundToInt((to - from) / Board);
            for (int i = 0; i < count; i++)
                Lay(hull, Mathf.Lerp(from, to, (float)i / count), Mathf.Lerp(from, to, (i + 1f) / count), i % 2 * Step + hull.Shape.Vary(0f, Uneven));
        }

        // A board across the ship, its ends sawn along the gunwales, its underside following their rise.
        private static void Lay(Hull hull, float from, float to, float high)
        {
            Vector3 a = End(from), b = End(to), way = (b - a).normalized;
            Vector3 middle = new Vector3(0f, (a.y + b.y) * 0.5f + Thick * 0.5f + high, (from + to) * 0.5f - hull.Start);
            Vector3 along = new Vector3(0f, b.y - a.y, b.z - a.z).normalized, right = new Vector3(1f, 0f, 0f);
            Frame at = new Frame(middle, right, Vector3.Cross(along, right), along);
            Solid board = Solid.Box(new Vector3(a.x * 2f, Thick, Vector3.Distance(new Vector3(0f, a.y, a.z), new Vector3(0f, b.y, b.z))));
            foreach (float side in new[] { 1f, -1f })
                board.Cut(new Vector3((a.x + b.x) * 0.5f * side, 0f, 0f), new Vector3(way.z * side, 0f, -way.x));
            hull.Shape.Add(board, at, hull.Wood.Strake, 0);
        }

        private static Vector3 End(float past)
        {
            Vector3 at = HullForm.At(0, past);
            return new Vector3(Mathf.Max(0.02f, at.x - Inside), at.y - 0.02f + Over, past);
        }
    }
}
