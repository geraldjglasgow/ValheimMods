using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.LogHouse
{
    /// <summary>
    /// Walls of stacked logs on the wood walls' frames and snap points, a course every half metre, so they run on into
    /// each other, into the game's log beams and into the gables; the gables, sawn on the slant along the game's roofs;
    /// and the corner, the crossed log ends where two walls meet.
    /// </summary>
    public static class LogWalls
    {
        private const float Thick = 0.5f, Half = Logs.Course * 0.5f;

        /// <summary>2 m by 2 m, its middle at the origin like the wood wall's.</summary>
        public static void Wall(Shape s) => Straight(s, 1f, -1f, 4);

        /// <summary>2 m by 1 m, its middle at the origin like the wood half wall's.</summary>
        public static void HalfWall(Shape s) => Straight(s, 1f, -0.5f, 2);

        /// <summary>1 m by 1 m, standing on the origin like the wood quarter wall.</summary>
        public static void QuarterWall(Shape s) => Straight(s, 0.5f, 0f, 2);

        private static void Straight(Shape s, float half, float bottom, int courses)
        {
            float high = courses * Logs.Course;
            for (int i = 0; i < courses; i++)
                Logs.Lay(s, Frame.At(0f, bottom + Half + i * Logs.Course, 0f), -half, half);
            s.Collider(Frame.At(0f, bottom + high * 0.5f, 0f), new Vector3(half * 2f, high, Thick), true);
            foreach (float x in new[] { half, -half })
            {
                s.Snap("top", x, bottom + high, 0f);
                s.Snap("bottom", x, bottom, 0f);
            }
        }

        public static void Gable26(Shape s) => Gable(s, 1);

        public static void Gable45(Shape s) => Gable(s, 2);

        public static void Gable67(Shape s) => Gable(s, 4);

        /// <summary>
        /// 2 m wide, rising to its height at x 1, its foot at the origin's height like the game's gables. The logs are sawn
        /// just above the roof's line, into the roof's boards, so no light shows between them.
        /// </summary>
        private static void Gable(Shape s, int rise)
        {
            Logged(s, rise, Frame.Identity);
            s.Snap("top", 1f, rise, 0f);
            s.Snap("bottom", -1f, 0f, 0f);
            s.Snap("bottom", 1f, 0f, 0f);
        }

        /// <summary>The gable's logs and colliders laid at a frame (turned over: the inverted gable).</summary>
        public static void Logged(Shape s, int rise, Frame piece)
        {
            const float lift = 0.03f;
            float run = 2f / rise;
            for (int i = 0; i < rise * 2; i++)
            {
                float y = Half + i * Logs.Course, at = (y - lift) * run - 1f;
                Logs.Lay(s, Frame.At(0f, y, 0f).In(piece), new Cut(at, run), 1f, 1f, 0f);
                float left = Mathf.Max(-1f, at);
                s.Collider(Frame.At((left + 1f) * 0.5f, y, 0f).In(piece), new Vector3(1f - left, Logs.Course, Thick), true);
            }
            Slope(s, rise, piece);
        }

        // One more box along the slant, just under it, for the roof to rest on; its ends stop short of the foot and the ridge.
        private static void Slope(Shape s, float rise, Frame piece)
        {
            const float deep = 0.2f;
            Vector3 foot = new Vector3(-1f, 0f, 0f), ridge = new Vector3(1f, rise, 0f), way = (ridge - foot).normalized;
            Vector3 low = foot + way * (deep * 2f / rise), high = ridge - way * (deep * rise * 0.5f);
            Vector3 inward = new Vector3(way.y, -way.x, 0f) * (deep * 0.5f);
            s.Collider(Frame.Between(low + inward, high + inward, new Vector3(0f, 0f, 1f)).In(piece), new Vector3(deep, Vector3.Distance(low, high), Thick), true);
        }

        /// <summary>
        /// 2 m high round the line two walls share: every course's log runs on past the corner, both ways, toward -x and -z.
        /// The walls stand toward +x and +z and begin where these logs end, inside the crossing.
        /// </summary>
        public static void Corner(Shape s)
        {
            const float reach = 0.6f;
            for (int i = 0; i < 4; i++)
            {
                float y = -1f + Half + i * Logs.Course;
                Logs.Lay(s, Frame.At(0f, y, 0f), -reach + s.Vary(-0.05f, 0.05f), 0f);
                Logs.Lay(s, Frame.At(0f, y, 0f).TurnY(-90f), -reach + s.Vary(-0.05f, 0.05f), 0f);
            }
            s.Collider(Frame.At(-reach * 0.5f, 0f, 0f), new Vector3(reach, 2f, Thick), true);
            s.Collider(Frame.At(0f, 0f, -reach * 0.5f), new Vector3(Thick, 2f, reach), true);
            s.Snap("top", 0f, 1f, 0f);
            s.Snap("mid", 0f, 0f, 0f);
            s.Snap("bottom", 0f, -1f, 0f);
        }
    }
}
