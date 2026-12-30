using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// Cuts a flat outline into triangles: the numbers of its corners, three at a time, n - 2 of them, for a simple
    /// polygon that runs counter-clockwise. Ear clipping: a corner whose triangle holds no other corner and that
    /// bulges out is cut off and the rest go on without it; when no corner can be cut, what is left fans out from
    /// its first (a polygon too tangled to clip).
    /// </summary>
    internal static class Ears
    {
        // A cross product this small counts as on a triangle's edge, not inside it.
        private const float Near = 1e-7f;

        /// <summary>The corner numbers of the triangles, three at a time, in the order they were cut.</summary>
        public static int[] Of(IReadOnlyList<Vector2> outline)
        {
            List<int> left = new List<int>();
            for (int i = 0; i < outline.Count; i++)
                left.Add(i);
            List<int> cut = new List<int>();
            while (left.Count > 3)
            {
                int ear = Find(left, outline);
                if (ear < 0)
                    break;
                Cut(left, ear, cut);
            }
            Fan(left, cut);
            return cut.ToArray();
        }

        // The first corner that can be cut off: its triangle bulges out and holds no other corner.
        private static int Find(List<int> left, IReadOnlyList<Vector2> outline)
        {
            int n = left.Count;
            for (int i = 0; i < n; i++)
            {
                Vector2 a = outline[left[(i + n - 1) % n]], b = outline[left[i]], c = outline[left[(i + 1) % n]];
                if ((b.x - a.x) * (c.y - b.y) - (b.y - a.y) * (c.x - b.x) <= 0f)
                    continue;
                if (Holds(left, outline, a, b, c, i))
                    continue;
                return i;
            }
            return -1;
        }

        // Whether any corner but the triangle's own three lies in it.
        private static bool Holds(List<int> left, IReadOnlyList<Vector2> outline, Vector2 a, Vector2 b, Vector2 c, int at)
        {
            int n = left.Count;
            for (int k = 0; k < n; k++)
            {
                if (k == at || k == (at + n - 1) % n || k == (at + 1) % n)
                    continue;
                if (In(a, b, c, outline[left[k]]))
                    return true;
            }
            return false;
        }

        // Whether p lies in the counter-clockwise triangle a, b, c; its edges count as in.
        private static bool In(Vector2 a, Vector2 b, Vector2 c, Vector2 p)
        {
            return (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x) >= -Near
                && (c.x - b.x) * (p.y - b.y) - (c.y - b.y) * (p.x - b.x) >= -Near
                && (a.x - c.x) * (p.y - c.y) - (a.y - c.y) * (p.x - c.x) >= -Near;
        }

        // Cuts corner left[at] off: its triangle first, then the outline without it.
        private static void Cut(List<int> left, int at, List<int> cut)
        {
            int n = left.Count;
            cut.Add(left[(at + n - 1) % n]);
            cut.Add(left[at]);
            cut.Add(left[(at + 1) % n]);
            left.RemoveAt(at);
        }

        // What is left fans out from its first corner.
        private static void Fan(List<int> left, List<int> cut)
        {
            for (int i = 1; i + 1 < left.Count; i++)
            {
                cut.Add(left[0]);
                cut.Add(left[i]);
                cut.Add(left[i + 1]);
            }
        }
    }
}
