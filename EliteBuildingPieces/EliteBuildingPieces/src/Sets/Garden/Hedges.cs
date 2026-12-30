using EliteBuildingPieces.Kit;
using UnityEngine;
using static EliteBuildingPieces.Sets.Garden.HedgeBody;

namespace EliteBuildingPieces.Sets.Garden
{
    /// <summary>
    /// The clipped hedges, 2 m high and 0.8 m thick on the game's 2 m grid: a straight one of 2 m, a corner with two arms of 1 m
    /// (two corners and any number of straights make a side) and a rounded end of 1 m.
    /// </summary>
    internal static class Hedges
    {
        // Where the rounded end begins to turn, from its middle.
        private const float Turn = 0.1f;

        private static readonly Vector3 right = new Vector3(1f, 0f, 0f), into = new Vector3(0f, 0f, 1f);

        public static void Straight(Shape s)
        {
            Core(s, Frame.Identity, -1f, 1f);
            foreach (float z in new[] { -1f, 1f })
                Clothe(s, new Side(_ => 2f, (inward, t) => (new Vector3((t * 2f - 1f) * z, 0f, z * (Half - inward)), into * z)));
            Close(s, -right, -right);
            Close(s, right, right);
            Block(s, new Vector3(-1f, 0f, -SolidHalf), new Vector3(1f, SolidHigh, SolidHalf));
            Joint(s, "bottom", -1f, 0f);
            Joint(s, "bottom", 1f, 0f);
            Joint(s, "mid", 0f, 0f);
        }

        /// <summary>One arm to +x and one to +z from the corner, which stands on the grid.</summary>
        public static void Corner(Shape s)
        {
            // Mitred, and its outer edge taken off, under the leaves there.
            Vector3 edge = new Vector3(-0.19f, 0f, -0.19f);
            Core(s, Frame.Identity, -Half, 1f, arm => arm.Cut(Vector3.zero, into - right).Cut(edge, -into - right));
            Core(s, Frame.Identity.TurnY(-90f), -Half, 1f, arm => arm.Cut(Vector3.zero, -into - right).Cut(new Vector3(edge.x, 0f, -edge.z), into - right));
            Clothe(s, Bent(1f));
            Clothe(s, Bent(-1f));
            Edge(s, new Vector3(-0.36f, 0f, -0.36f), -into - right);
            Close(s, right, right);
            Close(s, into, into);
            Block(s, new Vector3(-SolidHalf, 0f, -SolidHalf), new Vector3(1f, SolidHigh, SolidHalf));
            Block(s, new Vector3(-SolidHalf, 0f, SolidHalf), new Vector3(SolidHalf, SolidHigh, 1f));
            Joint(s, "end", 1f, 0f);
            Joint(s, "end", 0f, 1f);
            Joint(s, "corner", 0f, 0f);
        }

        // The corner's outer side (1) or its inner one (-1): in along one arm, out along the other.
        private static Side Bent(float outer) => new Side(inward => 2f * (1f + outer * (Half - inward)), (inward, t) =>
        {
            float off = outer * (Half - inward), arm = 1f + off, run = (t * 2f - 1f) * arm;
            Vector3 at = run < 0f ? new Vector3(-run - off, 0f, -off) : new Vector3(-off, 0f, run - off);
            float turned = Mathf.Clamp01(0.5f + run / 0.36f);
            return (at, (into * -(1f - turned) - right * turned).normalized * outer);
        });

        /// <summary>The free end of a hedge: joined at -x, clipped round at +x.</summary>
        public static void End(Shape s)
        {
            Core(s, Frame.Identity, -0.5f, Turn + CoreHalf, RoundOff);
            Clothe(s, new Side(inward => 1.2f + Mathf.PI * (Half - inward), Rounded));
            Close(s, right * -0.5f, -right);
            Block(s, new Vector3(-0.5f, 0f, -SolidHalf), new Vector3(Turn + 0.06f, SolidHigh, SolidHalf));
            Block(s, new Vector3(Turn + 0.06f, 0f, -SolidHalf * 0.72f), new Vector3(Turn + SolidHalf * 0.94f, SolidHigh, SolidHalf * 0.72f));
            Joint(s, "end", -0.5f, 0f);
            Joint(s, "bottom", 0.5f, 0f);
        }

        // Along the front, round the end and back.
        private static (Vector3 At, Vector3 Out) Rounded(float inward, float t)
        {
            float radius = Half - inward, run = t * (1.2f + Mathf.PI * radius);
            if (run < 0.6f)
                return (new Vector3(run - 0.5f, 0f, -radius), -into);
            if (run > 0.6f + Mathf.PI * radius)
                return (new Vector3(Turn - (run - 0.6f - Mathf.PI * radius), 0f, radius), into);
            float angle = (run - 0.6f) / Mathf.Max(radius, 0.01f);
            Vector3 way = new Vector3(Mathf.Sin(angle), 0f, -Mathf.Cos(angle));
            return (new Vector3(Turn, 0f, 0f) + way * radius, way);
        }

        private static void RoundOff(Solid core)
        {
            for (int i = -2; i <= 2; i++)
            {
                float angle = i * 36f * Mathf.Deg2Rad;
                Vector3 way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                core.Cut(new Vector3(Turn, 0f, 0f) + way * CoreHalf, way);
                core.Cut(new Vector3(Turn, CoreHigh - 0.16f, 0f) + way * CoreHalf, way * 1.3f + new Vector3(0f, 1f, 0f));
            }
        }

        private static void Block(Shape s, Vector3 min, Vector3 max) => s.Collider(Frame.At((min + max) * 0.5f), max - min);
    }
}
