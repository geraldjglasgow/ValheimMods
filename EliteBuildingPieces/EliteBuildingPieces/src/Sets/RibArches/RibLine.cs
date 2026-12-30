using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// The line of half an arch in its plane, for one roof and one reach: the back of the bone, straight up the inner face of
    /// a 2 m wall, round the corner under the eave and straight under the roof to the ridge. All else of the bone lies on the
    /// hall's side of it, so what fits wall and roof is this line alone. Measured from the wall line at the floor, x into the
    /// hall; a place on it is the way walked along it from the foot.
    /// </summary>
    public sealed class RibLine
    {
        /// <summary>
        /// Where the back lies: in from the wall line (the wood walls' inner face is at 0.15 m) and square under the roof line
        /// (the roofs' underside is at 0.05 m).
        /// </summary>
        public const float In = 0.16f, Under = 0.07f;

        // How tight the back goes round the corner, over how long a way the cuts through the bone turn with it there (longer,
        // for they are thicker than the bend is wide), and over how long they turn upright at the ridge.
        private const float Bend = 0.42f, Turning = 1.05f, Upright = 1.2f;

        // Where the pivot is, seen from the ridge: high up, from where the game measures what lies on the arch.
        private const float PivotIn = 0.3f, PivotUnder = 0.5f;

        private const float Wall = 2f;

        private readonly float turn, straight;
        private readonly Vector2 middle, roof, ridge;

        public RibLine(float reach, float slope)
        {
            (Reach, Height, turn) = (reach, Wall + reach * slope, Mathf.PI * 0.5f - Mathf.Atan(slope));
            float steep = Mathf.Sqrt(1f + slope * slope);
            Vector2 corner = new Vector2(In, Wall + In * slope - Under * steep);
            straight = corner.y - Bend * Mathf.Tan(turn * 0.5f);
            middle = new Vector2(In + Bend, straight);
            roof = middle - Inward(turn) * Bend;
            ridge = new Vector2(reach, Height - Under * steep);
            Knee = straight + Bend * turn * 0.5f;
            Length = straight + Bend * turn + Vector2.Distance(roof, ridge);
        }

        /// <summary>From the wall line to the ridge, and the ridge over the floor: the game's grid.</summary>
        public float Reach { get; }
        public float Height { get; }

        /// <summary>Where on the line the middle of the knee is, and how long the line is.</summary>
        public float Knee { get; }
        public float Length { get; }

        /// <summary>The point of the wall line at the floor, seen from the piece's pivot.</summary>
        public Vector2 Foot => new Vector2(PivotIn - Reach, PivotUnder - Height);

        /// <summary>A point of the back.</summary>
        public Vector2 At(float way)
        {
            if (way <= straight)
                return new Vector2(In, way);
            float round = (way - straight) / Bend;
            return round <= turn ? middle - Inward(round) * Bend : roof + (ridge - roof).normalized * (way - straight - Bend * turn);
        }

        /// <summary>
        /// The way a cut through the bone goes there, from the back into the hall, and how much longer than square across the
        /// bone it is: level at the foot, square under the roof, upright at the ridge.
        /// </summary>
        public (Vector2 Inward, float Slant) Cut(float way)
        {
            float knee = turn * Mathf.SmoothStep(0f, 1f, (way - Knee + Turning) / (2f * Turning));
            float upright = (Mathf.PI * 0.5f - turn) * Mathf.SmoothStep(0f, 1f, 1f - (Length - way) / Upright);
            float square = way < Knee ? 0f : turn;
            return (Inward(knee + upright), 1f / Mathf.Cos(knee + upright - square));
        }

        // Into the hall, square to a line that has turned so far from upright.
        private static Vector2 Inward(float turned) => new Vector2(Mathf.Cos(turned), -Mathf.Sin(turned));
    }
}
