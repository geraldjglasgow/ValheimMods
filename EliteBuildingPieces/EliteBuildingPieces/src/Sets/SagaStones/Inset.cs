using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// The outline moved inwards: the same number of corners, each moved a little toward the middle by the mitre of
    /// its two edges, the move cut off so a sharp corner does not fly away. Tried with less and less of the edge until
    /// the result is a simple polygon of its own that lies inside the outline; the outline itself when even that fails.
    /// </summary>
    internal static class Inset
    {
        private const int Tries = 6;
        // Each further try takes this share of the last one's edge.
        private const float Shrunk = 0.6f;
        // No corner moves further than this many edges.
        private const float Reach = 2.5f;
        // The mitre divides by one plus the edges' dot product; by no less than this.
        private const float Share = 0.01f;

        /// <summary>The same number of corners, each moved inwards by the edge's mitre.</summary>
        public static Vector2[] Of(IReadOnlyList<Vector2> outline, float edge)
        {
            float amount = edge;
            for (int i = 0; i < Tries; i++)
            {
                Vector2[] inset = Move(outline, amount);
                if (Good(inset, outline))
                    return inset;
                amount *= Shrunk;
            }
            Vector2[] whole = new Vector2[outline.Count];
            for (int i = 0; i < outline.Count; i++)
                whole[i] = outline[i];
            return whole;
        }

        // Every corner moved by its two edges' mitre, this much of the edge.
        private static Vector2[] Move(IReadOnlyList<Vector2> outline, float edge)
        {
            int n = outline.Count;
            Vector2[] moved = new Vector2[n];
            for (int i = 0; i < n; i++)
                moved[i] = Step(outline[i], Way(outline, i - 1, i), Way(outline, i, i + 1), edge);
            return moved;
        }

        // The way out of the edge from corner a to corner b (the outline runs counter-clockwise).
        private static Vector2 Way(IReadOnlyList<Vector2> outline, int a, int b)
        {
            int n = outline.Count;
            Vector2 along = outline[(b + n) % n] - outline[(a + n) % n];
            return new Vector2(along.y, -along.x).normalized;
        }

        // One corner moved in by the mitre of its two edges' ways out, the move cut to at most Reach edges.
        private static Vector2 Step(Vector2 corner, Vector2 n1, Vector2 n2, float edge)
        {
            float share = 1f + Vector2.Dot(n1, n2);
            Vector2 step = share > Share ? (n1 + n2) / share : (n1 + n2).normalized;
            Vector2 away = -step * edge;
            float reach = Reach * edge;
            if (away.sqrMagnitude > reach * reach)
                away = away.normalized * reach;
            return corner + away;
        }

        // Whether the moved outline keeps its way round, some room of its own, crosses neither itself nor the
        // outline it came from.
        private static bool Good(Vector2[] inset, IReadOnlyList<Vector2> outline)
        {
            if (Area(inset) <= 0f)
                return false;
            for (int i = 0; i < inset.Length; i++)
            {
                Vector2 a = inset[i], b = inset[(i + 1) % inset.Length];
                if (Self(inset, i, a, b))
                    return false;
                for (int j = 0; j < outline.Count; j++)
                    if (Crosses(a, b, outline[j], outline[(j + 1) % outline.Count]))
                        return false;
            }
            return true;
        }

        // Whether any edge of the moved outline but its own two crosses this one.
        private static bool Self(Vector2[] inset, int i, Vector2 a, Vector2 b)
        {
            int n = inset.Length;
            for (int j = 0; j < n; j++)
            {
                if (j == i || j == (i + 1) % n || (j + 1) % n == i)
                    continue;
                if (Crosses(a, b, inset[j], inset[(j + 1) % n]))
                    return true;
            }
            return false;
        }

        // Whether the two segments cross, not merely touch at an end.
        private static bool Crosses(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            float one = Side(a, b, c), two = Side(a, b, d), three = Side(c, d, a), four = Side(c, d, b);
            return ((one > 0f && two < 0f) || (one < 0f && two > 0f)) && ((three > 0f && four < 0f) || (three < 0f && four > 0f));
        }

        // Which side of the line a to b a point lies on.
        private static float Side(Vector2 a, Vector2 b, Vector2 p) => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);

        // The polygon's signed area, positive when it runs counter-clockwise.
        private static float Area(Vector2[] points)
        {
            float sum = 0f;
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 a = points[i], b = points[(i + 1) % points.Length];
                sum += a.x * b.y - b.x * a.y;
            }
            return sum * 0.5f;
        }
    }
}
