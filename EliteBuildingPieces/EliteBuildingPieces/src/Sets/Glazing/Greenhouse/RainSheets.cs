using EliteBuildingPieces.Sets.Crystal;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing.Greenhouse
{
    /// <summary>The sheets that keep the rain one sees out from under the glass roofs (<see cref="RainCover"/>), one a slope.</summary>
    public static class RainSheets
    {
        private const float Over = 0.04f;

        public static void Roof26(GameObject piece) => Sheet(piece, 1f, 0f, -1f, 1f);

        public static void Roof45(GameObject piece) => Sheet(piece, 1f, -1f, -1f, 1f);

        public static void Ridge26(GameObject piece) => Ridge(piece, 0.5f);

        public static void Ridge45(GameObject piece) => Ridge(piece, 1f);

        private static void Ridge(GameObject piece, float high)
        {
            Sheet(piece, 1f, 0f, 0f, high);
            Sheet(piece, -1f, 0f, 0f, high);
        }

        // From its foot (z, y) up to its head.
        private static void Sheet(GameObject piece, float footZ, float footY, float headZ, float headY)
        {
            Vector3 up = new Vector3(0f, Mathf.Abs(headZ - footZ), (headY - footY) * Mathf.Sign(footZ)).normalized, lift = up * Over;
            RainCover.Add(piece, new[]
            {
                new Vector3(-1f, footY, footZ) + lift, new Vector3(-1f, headY, headZ) + lift,
                new Vector3(1f, headY, headZ) + lift, new Vector3(1f, footY, footZ) + lift,
            }, up);
        }
    }
}
