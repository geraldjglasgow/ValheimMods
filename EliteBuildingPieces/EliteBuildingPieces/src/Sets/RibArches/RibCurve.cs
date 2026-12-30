using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// The line of half an arch of a reach and a height: it leaves its foot straight up, bends over and meets the other
    /// half at the crown climbing as a 26 degree roof does, so that roof, with its eaves on 2 m walls, lies on its back.
    /// Its frame is the piece's: the foot at the low end of x, the crown at the high end, the pivot near the crown, from
    /// where the game measures what lies on it.
    /// </summary>
    public sealed class RibCurve
    {
        /// <summary>The rib is this thick (half) at its foot and at its crown.</summary>
        public const float FootRadius = 0.36f, CrownRadius = 0.22f;

        /// <summary>How far under the crown's height the middle of the bone ends, and how far in from the crown the pivot is.</summary>
        public const float Sunk = 0.26f, PivotIn = 0.3f, PivotUnder = 0.5f;

        // How far the first handle goes up from the foot and the second back from the crown (shares of height and reach).
        private const float Rise = 0.57f, Lean = 0.46f, Climb = 0.5f;

        private readonly Vector2 foot, low, high, crown;

        public static readonly RibCurve Two = new RibCurve(2f, 3f), Three = new RibCurve(3f, 3.5f), Four = new RibCurve(4f, 4f);

        private RibCurve(float reach, float height)
        {
            (Reach, Height) = (reach, height);
            foot = new Vector2(FootX, FootY);
            low = foot + new Vector2(0f, height * Rise);
            crown = new Vector2(CrownX, FootY + height - Sunk);
            high = crown - new Vector2(1f, Climb).normalized * (reach * Lean);
        }

        public float Reach { get; }

        /// <summary>The crown's height over the foot, on the game's grid: where the two halves snap and the ridge lies.</summary>
        public float Height { get; }

        public float CrownX => PivotIn;
        public float FootX => CrownX - Reach;
        public float FootY => PivotUnder - Height;
        public float CrownY => FootY + Height;

        /// <summary>A point of the bone's middle line: 0 at the foot, 1 at the crown.</summary>
        public Vector2 At(float t)
        {
            float m = 1f - t;
            return foot * (m * m * m) + low * (3f * m * m * t) + high * (3f * m * t * t) + crown * (t * t * t);
        }

        /// <summary>The way the line runs there, of length 1.</summary>
        public Vector2 Way(float t)
        {
            float m = 1f - t;
            return ((low - foot) * (m * m) + (high - low) * (2f * m * t) + (crown - high) * (t * t)).normalized;
        }

        /// <summary>The way out of the arch there: up and away from the hall.</summary>
        public Vector2 Out(float t)
        {
            Vector2 way = Way(t);
            return new Vector2(-way.y, way.x);
        }

        public float Radius(float t) => Mathf.Lerp(FootRadius, CrownRadius, t);
    }
}
