using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Carving
{
    /// <summary>
    /// Round a square post with its corners taken off: eight flat sides, the pattern folded over each corner, so it lies on
    /// the wood everywhere. On a corner the relief stands out along the line between both sides.
    /// </summary>
    internal sealed class PostGround : Ground
    {
        private const float Near = 1e-4f;
        private readonly Frame middle;
        private readonly float length;
        private readonly Vector2[] corners = new Vector2[8], ways = new Vector2[8], outs = new Vector2[8];
        private readonly float[] starts = new float[9];

        public PostGround(Frame middle, float length, float half, float chamfer)
        {
            (this.middle, this.length) = (middle, length);
            float flat = half - chamfer;
            for (int i = 0; i < 4; i++)
            {
                corners[i * 2] = Quarter(new Vector2(-flat, -half), i);
                corners[i * 2 + 1] = Quarter(new Vector2(flat, -half), i);
            }
            for (int i = 0; i < 8; i++)
            {
                Vector2 side = corners[(i + 1) % 8] - corners[i];
                ways[i] = side.normalized;
                outs[i] = new Vector2(ways[i].y, -ways[i].x);
                starts[i + 1] = starts[i] + side.magnitude;
            }
        }

        // The place as many quarter turns to the right round the post (from the front to its +x side).
        private static Vector2 Quarter(Vector2 p, int turns)
        {
            for (int i = 0; i < turns; i++)
                p = new Vector2(-p.y, p.x);
            return p;
        }

        public override float Round => starts[8];

        // The pattern's x = 0 is the middle of the front, the first side.
        private float Along(float x) => x + starts[1] * 0.5f;

        public override int Flat(Vector2 at)
        {
            float along = Along(at.x);
            int turns = Mathf.FloorToInt(along / Round);
            float rest = along - turns * Round;
            int side = 0;
            while (side < 7 && rest >= starts[side + 1])
                side++;
            return turns * 8 + side;
        }

        public override IEnumerable<Edge> Edges(Vector2 min, Vector2 max)
        {
            yield return new Edge(new Vector2(0f, 1f), length * 0.5f, true);
            yield return new Edge(new Vector2(0f, -1f), length * 0.5f, true);
            for (int flat = Flat(min); flat <= Flat(max); flat++)
                yield return new Edge(new Vector2(1f, 0f), Start(flat) - starts[1] * 0.5f, false);
        }

        private static int Side(int flat) => (flat % 8 + 8) % 8;
        private float Start(int flat) => Mathf.Floor(flat / 8f) * Round + starts[Side(flat)];

        public override Vector3 Point(Vector3 at, int flat)
        {
            int side = Side(flat);
            float t = Along(at.x) - Start(flat);
            Vector2 place = corners[side] + ways[side] * t;
            if (t < Near)
                place = corners[side] + Mitre(side, (side + 7) % 8) * at.z;
            else if (t > starts[side + 1] - starts[side] - Near)
                place = corners[(side + 1) % 8] + Mitre(side, (side + 1) % 8) * at.z;
            else
                place += outs[side] * at.z;
            return middle.Point(new Vector3(place.x, at.y, place.y));
        }

        private Vector2 Mitre(int a, int b) => (outs[a] + outs[b]) / (1f + Vector2.Dot(outs[a], outs[b]));

        public override Vector3 Way(Vector3 at, Vector3 way, int flat)
        {
            Vector2 level = ways[Side(flat)] * way.x + outs[Side(flat)] * way.z;
            return middle.Way(new Vector3(level.x, way.y, level.y));
        }
    }
}
