using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// The lines of a longship lying keel up on a hall 6 m wide: eight of them from the gunwale on the wall (0) to the keel (7), a
    /// strake between each two. Along the hall they run level; past the gable's plane they draw in and up to the stem. Every
    /// hull piece is a stretch of this one form, so they meet without a gap. Given for the right side (x to the right, y over the
    /// walls' tops, z metres past the gable: the hall lies at z below 0); the left side is its mirror picture.
    /// </summary>
    public static class HullForm
    {
        /// <summary>Strakes a side, how thick they are, and how far the walls stand from the middle of the hall.</summary>
        public const int Strakes = 7;
        public const float Thick = 0.07f, Wall = 3f;

        /// <summary>Where the narrowing piece ends and the stem piece goes on.</summary>
        public const float Joint = 2f;

        // How full the bow is (1: straight lines to the stem), and how late the lines rise toward it.
        private const float Full = 1.75f, Late = 2.1f;

        // How far from the middle the lines end, inside the stem's timber.
        private const float Rabbet = 0.05f;

        // Across the hall (x, y): the inner face of the planks where one laps the next.
        private static readonly Vector2[] across =
        {
            new Vector2(3.14f, 0.02f), new Vector2(3.07f, 0.64f), new Vector2(2.87f, 1.22f), new Vector2(2.52f, 1.74f),
            new Vector2(2.05f, 2.17f), new Vector2(1.47f, 2.5f), new Vector2(0.81f, 2.74f), new Vector2(0.15f, 3.16f),
        };

        // Where they end on the stem (z, y).
        private static readonly Vector2[] stem =
        {
            new Vector2(3.1f, 0.34f), new Vector2(3.33f, 0.88f), new Vector2(3.55f, 1.42f), new Vector2(3.75f, 1.93f),
            new Vector2(3.93f, 2.41f), new Vector2(4.09f, 2.86f), new Vector2(4.22f, 3.27f), new Vector2(4.33f, 3.7f),
        };

        /// <summary>How far past the gable a line runs: to the stem.</summary>
        public static float End(int line) => stem[line].x;

        /// <summary>A point of a line so far past the gable (never past the stem).</summary>
        public static Vector3 At(int line, float past)
        {
            Vector2 from = across[line], to = stem[line];
            if (past <= 0f)
                return new Vector3(from.x, from.y, past);
            float share = Mathf.Min(1f, past / to.x);
            return new Vector3(Mathf.Lerp(from.x, Rabbet, Mathf.Pow(share, Full)), Mathf.Lerp(from.y, to.y, Mathf.Pow(share, Late)), Mathf.Min(past, to.x));
        }

        /// <summary>The way a line runs there, toward the stem: level over the hall, and still so where the bow begins.</summary>
        public static Vector3 Along(int line, float past)
        {
            Vector2 from = across[line], to = stem[line];
            float share = Mathf.Clamp01(past / to.x);
            float inward = (Rabbet - from.x) * Full * Mathf.Pow(share, Full - 1f), upward = (to.y - from.y) * Late * Mathf.Pow(share, Late - 1f);
            return new Vector3(inward / to.x, upward / to.x, 1f).normalized;
        }

        /// <summary>The way up the strake over a line there, square to the line (that of the strake below for the last one).</summary>
        public static Vector3 Up(int line, float past)
        {
            int low = Mathf.Min(line, Strakes - 1);
            return (At(low + 1, past) - At(low, past)).normalized;
        }

        /// <summary>The way out of the hull at a line: square to it, between the strakes over and under it.</summary>
        public static Vector3 Out(int line, float past)
        {
            Vector3 over = Up(line, past) + Up(Mathf.Max(line - 1, 0), past);
            return Vector3.Cross(Along(line, past), over).normalized * -1f;
        }

        /// <summary>
        /// The middle of the planking at a line, one board and half a lap out: what the hull is to somebody who runs into it.
        /// </summary>
        public static Vector3 Skin(int line, float past) => At(line, past) + Out(line, past) * Thick;
    }
}
