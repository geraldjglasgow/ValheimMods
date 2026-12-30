using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.TurfHouses
{
    /// <summary>
    /// The turf walls and their gables, 1 m thick on the stone walls' frames and snap points. Both sides look the same when the
    /// piece is turned half round, so a gable turned round is the one for the other hand. The sods stand out a little from
    /// the nominal metre and the ends are flat, so two walls that meet, in line or at a corner, close by themselves.
    /// </summary>
    public static class TurfWalls
    {
        // The turf along a slope stands out further than that of the courses it cuts.
        private const float CapOut = 0.112f;

        public static void Whole(Shape s) => Wall(s, 2f);
        public static void HalfHigh(Shape s) => Wall(s, 1f);

        private static void Wall(Shape s, float high)
        {
            float foot = high * -0.5f;
            foreach (SodFace side in TurfBody.Sides(s, foot))
                Courses(s, side, high, high);
            foreach (float way in new[] { -1f, 1f })
                TurfBody.End(s, foot, high, way);
            Vector2 left = new Vector2(-1f, high), right = new Vector2(1f, high);
            TurfBody.Top(s, foot, left, right);
            TurfBody.Underside(s, foot, SodFace.StripOut);
            TurfBody.Tufts(s, foot, left, right, 3);
            for (float y = SodFace.Course; y < high - 0.01f; y += SodFace.Course)
                TurfBody.Ledges(s, foot + y);
            s.Collider(Frame.Identity, new Vector3(2f, high, 1f));
            Snaps(s, high * 0.5f);
        }

        /// <summary>The stone walls' eight snap points: both faces, both ends, at this height over the pivot and under it.</summary>
        public static void Snaps(Shape s, float half)
        {
            foreach (float x in new[] { 1f, -1f })
            {
                CastleStone.Snaps(s, "top", x, half);
                CastleStone.Snaps(s, "bottom", x, -half);
            }
        }

        /// <summary>A gable on the wood ones' frame: the pivot at the middle of its foot, its tall side at x +1.</summary>
        public static void Low(Shape s) => Gable(s, 1f);
        public static void Steep(Shape s) => Gable(s, 2f);

        private static void Gable(Shape s, float rise)
        {
            Vector2 low = new Vector2(-1f, 0f), high = new Vector2(1f, rise);
            Slopes(s, rise, (low, high));
            TurfBody.End(s, 0f, rise, 1f);
            Frame slope = Frame.At(0f, rise * 0.5f, 0f).TurnZ(Mathf.Atan2(rise, 2f) * Mathf.Rad2Deg);
            s.Collider(slope.Move(0.05f, -0.15f, 0f), new Vector3(Vector2.Distance(low, high) - 0.2f, 0.3f, 1f));
            s.Collider(Frame.At(0.5f, rise * 0.25f, 0f), new Vector3(1f, rise * 0.5f, 1f));
            s.Collider(Frame.At(0.75f, rise * 0.6f, 0f), new Vector3(0.5f, rise * 0.3f, 1f));
            CastleStone.Snaps(s, "top", 1f, rise);
            CastleStone.Snaps(s, "bottom", 1f, 0f);
            CastleStone.Snaps(s, "bottom", -1f, 0f);
        }

        /// <summary>What closes a gable under the ridge: 2 m wide at the foot, its top over the middle.</summary>
        public static void LowPeak(Shape s) => Peak(s, 0.5f);
        public static void SteepPeak(Shape s) => Peak(s, 1f);

        private static void Peak(Shape s, float rise)
        {
            Vector2 top = new Vector2(0f, rise);
            Slopes(s, rise, (new Vector2(-1f, 0f), top), (top, new Vector2(1f, 0f)));
            s.Collider(Frame.At(0f, rise * 0.25f, 0f), new Vector3(1f, rise * 0.5f, 1f));
            float length = Mathf.Sqrt(1f + rise * rise);
            foreach (float side in new[] { 1f, -1f })
            {
                Frame slope = Frame.At(side * 0.5f, rise * 0.5f, 0f).TurnZ(-side * Mathf.Atan2(rise, 1f) * Mathf.Rad2Deg);
                s.Collider(slope.Move(0f, -0.1f, 0f), new Vector3(length - 0.1f, 0.2f, 1f));
            }
            CastleStone.Snaps(s, "bottom", 1f, 0f);
            CastleStone.Snaps(s, "bottom", -1f, 0f);
            CastleStone.Snaps(s, "top", 0f, rise);
        }

        // The wall under one or two slopes, turf laid along each, and grass on it. The slopes run from left to right.
        private static void Slopes(Shape s, float rise, params (Vector2 From, Vector2 To)[] slopes)
        {
            foreach (SodFace side in TurfBody.Sides(s, 0f, slopes))
                Courses(s, side, rise, rise - 0.01f);
            Saw foot = new Saw(0f, -SodFace.Hang, new Vector3(0f, -1f, 0f));
            foreach (SodFace side in TurfBody.Sides(s, 0f))
            {
                foreach ((Vector2 from, Vector2 to) in slopes)
                {
                    (Vector2 left, Vector2 right) = (Ending(from, to), Ending(to, from));
                    (Vector2 a, Vector2 b) = side.Turned ? (Mirrored(right), Mirrored(left)) : (left, right);
                    side.Within(foot).Strip(a, b, a.x < -0.99f, b.x > 0.99f, CapOut);
                }
            }
            foreach ((Vector2 from, Vector2 to) in slopes)
            {
                TurfBody.Top(s, 0f, from, to);
                TurfBody.Tufts(s, 0f, from, to, 2);
            }
            TurfBody.Underside(s, 0f, CapOut);
        }

        // Where the turf along a slope ends: at the ridge, or a little inside the piece's end, at its thin end further than the
        // strip and the flat end of the wall below.
        private static Vector2 Ending(Vector2 end, Vector2 other)
        {
            float inside = Mathf.Abs(end.x) < 0.99f ? 0f : end.y < other.y ? 0.0075f : 1f - TurfBody.Reach;
            return end + (other - end) * (inside / Mathf.Abs(other.x - end.x));
        }

        private static Vector2 Mirrored(Vector2 p) => new Vector2(-p.x, p.y);

        // Rows of sods up to a height, and the strips on them up to another: under a slope the last one would lie in the turf along it.
        private static void Courses(Shape s, SodFace side, float high, float strips)
        {
            for (int course = 0; course * SodFace.Course < high - 0.01f; course++)
            {
                side.Lay(Sod.Row(s, course), course);
                float top = (course + 1) * SodFace.Course;
                if (top <= strips)
                    side.Strip(new Vector2(-TurfBody.Reach, top), new Vector2(TurfBody.Reach, top), true, true);
            }
        }
    }
}
