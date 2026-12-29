using System;
using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing
{
    /// <summary>
    /// Cuts flat panes: what lies of one outside another, an outline with bays into triangles, and the part of a line that is
    /// not over a pane. All outlines run left hand to the middle.
    /// </summary>
    public static class PaneCutter
    {
        private const float Tiny = 1e-4f, Least = 2e-5f;

        /// <summary>Twice the area on the left hand of a line, for a point beside it.</summary>
        public static float Side(Vector2 a, Vector2 b, Vector2 p) => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);

        public static float Area(IReadOnlyList<Vector2> pane)
        {
            float twice = 0f;
            for (int i = 1; i + 1 < pane.Count; i++)
                twice += Side(pane[0], pane[i], pane[i + 1]);
            return twice * 0.5f;
        }

        /// <summary>The part of a convex pane on the left hand of a line (or on its right), or fewer than three corners.</summary>
        public static List<Vector2> Clip(IReadOnlyList<Vector2> pane, Vector2 a, Vector2 b, bool left)
        {
            float length = Vector2.Distance(a, b), way = left ? 1f : -1f;
            List<Vector2> kept = new List<Vector2>();
            for (int i = 0; i < pane.Count; i++)
            {
                Vector2 p = pane[i], q = pane[(i + 1) % pane.Count];
                float dp = Side(a, b, p) / length * way, dq = Side(a, b, q) / length * way;
                if (dp >= -Tiny)
                    kept.Add(p);
                if ((dp > Tiny && dq < -Tiny) || (dp < -Tiny && dq > Tiny))
                    kept.Add(p + (q - p) * (dp / (dp - dq)));
            }
            return kept;
        }

        /// <summary>The part of a convex pane inside another.</summary>
        public static List<Vector2> Inside(IReadOnlyList<Vector2> pane, IReadOnlyList<Vector2> other)
        {
            List<Vector2> kept = new List<Vector2>(pane);
            for (int i = 0; i < other.Count && kept.Count > 2; i++)
                kept = Clip(kept, other[i], other[(i + 1) % other.Count], true);
            return kept;
        }

        private static bool Whole(IReadOnlyList<Vector2> pane) => pane.Count > 2 && Area(pane) > Least;

        /// <summary>What is left of convex panes when another convex one is cut out of them: convex pieces.</summary>
        public static List<List<Vector2>> Without(IEnumerable<List<Vector2>> panes, IReadOnlyList<Vector2> gone)
        {
            List<List<Vector2>> left = new List<List<Vector2>>();
            foreach (List<Vector2> pane in panes)
            {
                if (!Whole(Inside(pane, gone)))
                {
                    left.Add(pane);
                    continue;
                }
                List<Vector2> rest = pane;
                for (int i = 0; i < gone.Count; i++)
                {
                    List<Vector2> off = Clip(rest, gone[i], gone[(i + 1) % gone.Count], false);
                    if (Whole(off))
                        left.Add(off);
                    rest = Clip(rest, gone[i], gone[(i + 1) % gone.Count], true);
                }
            }
            return left;
        }

        /// <summary>The parts of a line within a convex pane (keep) or outside it.</summary>
        public static IEnumerable<(Vector2 A, Vector2 B)> Line(Vector2 a, Vector2 b, IReadOnlyList<Vector2> pane, bool keep)
        {
            float from = 0f, to = 1f;
            for (int i = 0; i < pane.Count && from < to; i++)
            {
                float da = Side(pane[i], pane[(i + 1) % pane.Count], a), db = Side(pane[i], pane[(i + 1) % pane.Count], b);
                if (da < 0f && db < 0f)
                    to = from;
                else if (da < 0f)
                    from = Mathf.Max(from, da / (da - db));
                else if (db < 0f)
                    to = Mathf.Min(to, da / (da - db));
            }
            bool meets = to - from > Tiny;
            if (keep && meets)
                yield return (a + (b - a) * from, a + (b - a) * to);
            if (!keep && !meets)
                yield return (a, b);
            if (!keep && meets && from > Tiny)
                yield return (a, a + (b - a) * from);
            if (!keep && meets && to < 1f - Tiny)
                yield return (a + (b - a) * to, b);
        }

        /// <summary>An outline of any form cut into triangles.</summary>
        public static List<List<Vector2>> Triangles(IReadOnlyList<Vector2> outline)
        {
            List<Vector2> rest = new List<Vector2>(outline);
            List<List<Vector2>> cut = new List<List<Vector2>>();
            while (rest.Count > 3)
            {
                int ear = rest.FindIndex(p => Ear(rest, rest.IndexOf(p)));
                if (ear < 0)
                    throw new InvalidOperationException("a pane's outline crosses itself");
                cut.Add(new List<Vector2> { rest[(ear + rest.Count - 1) % rest.Count], rest[ear], rest[(ear + 1) % rest.Count] });
                rest.RemoveAt(ear);
            }
            cut.Add(rest);
            return cut;
        }

        // A corner that can be cut off: it points outward and no other corner lies in its triangle.
        private static bool Ear(List<Vector2> rest, int i)
        {
            Vector2 a = rest[(i + rest.Count - 1) % rest.Count], b = rest[i], c = rest[(i + 1) % rest.Count];
            if (Side(a, b, c) <= 0f)
                return false;
            return !rest.Exists(p => p != a && p != b && p != c && Side(a, b, p) >= 0f && Side(b, c, p) >= 0f && Side(c, a, p) >= 0f);
        }
    }
}
