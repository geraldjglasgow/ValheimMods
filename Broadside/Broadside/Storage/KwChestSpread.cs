using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Where the chests of a wreck float, so none comes up inside another (they stood stacked or side by side in the hold):
    /// each over where it stood, or, where one already placed is in the way, at the nearest free spot out from there on a
    /// sunflower's spiral. Plain numbers: (x, z) and the radius of each chest's footprint.
    /// </summary>
    public static class KwChestSpread
    {
        /// <summary>The least water between two chests (m).</summary>
        public const float Gap = 0.25f;

        private const float Step = 0.3f, Turn = 137.5f * Mathf.Deg2Rad;
        private const int Most = 400;

        public static List<Vector2> Of(IReadOnlyList<(Vector2 At, float Radius)> chests)
        {
            List<Vector2> spots = new List<Vector2>();
            for (int i = 0; i < chests.Count; i++)
            {
                Vector2 spot = chests[i].At;
                for (int n = 1; n < Most && !Free(chests, spots, spot, i); n++)
                    spot = chests[i].At + new Vector2(Mathf.Cos(n * Turn), Mathf.Sin(n * Turn)) * (Step * Mathf.Sqrt(n));
                spots.Add(spot);
            }
            return spots;
        }

        private static bool Free(IReadOnlyList<(Vector2 At, float Radius)> chests, List<Vector2> spots, Vector2 spot, int index)
        {
            for (int i = 0; i < spots.Count; i++)
            {
                float apart = chests[i].Radius + chests[index].Radius + Gap;
                if ((spots[i] - spot).sqrMagnitude < apart * apart)
                    return false;
            }
            return true;
        }
    }
}
