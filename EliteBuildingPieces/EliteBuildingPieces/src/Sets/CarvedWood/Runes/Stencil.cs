using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Runes
{
    /// <summary>One side of a hole: from a point to a point, and the way into the hole.</summary>
    public readonly struct Rim
    {
        public Rim(Vector2 a, Vector2 b, Vector2 into)
        {
            (A, B, Into) = (a, b, into);
        }

        public Vector2 A { get; }
        public Vector2 B { get; }
        public Vector2 Into { get; }
    }

    /// <summary>
    /// Strokes cut out of a flat rectangle: what is left of it as convex faces, and the sides of the holes. With a wall under
    /// every side it is a board with the strokes cut right through.
    /// </summary>
    public sealed class Stencil
    {
        // The two ways of cutting a face with the four edges of a stroke, tried to keep the parts few: the long sides
        // first, or the ends first.
        private static readonly int[] LongSides = { 0, 2, 1, 3 };
        private static readonly int[] Ends = { 1, 3, 0, 2 };

        private Stencil(IReadOnlyList<Vector2[]> faces, IReadOnlyList<Rim> rims)
        {
            (Faces, Rims) = (faces, rims);
        }

        /// <summary>Convex, their corners in order round them; together the rectangle without the strokes.</summary>
        public IReadOnlyList<Vector2[]> Faces { get; }

        /// <summary>The outline of the holes, no part of it inside another stroke or outside the rectangle.</summary>
        public IReadOnlyList<Rim> Rims { get; }

        /// <summary>Cuts strokes of this width, their ends square, out of the rectangle between two corners.</summary>
        public static Stencil Cut(Vector2 min, Vector2 max, IReadOnlyList<Stroke> strokes, float wide)
        {
            List<Box> boxes = new List<Box>();
            List<Vector2[]> faces = new List<Vector2[]> { new[] { min, new Vector2(max.x, min.y), max, new Vector2(min.x, max.y) } };
            foreach (Stroke stroke in strokes)
            {
                Box box = Box.Of(stroke, wide);
                boxes.Add(box);
                faces = Cut(faces, box);
            }
            return new Stencil(faces, RimEdges(boxes, min, max));
        }

        // The faces after one stroke is cut out: every face that overlaps the stroke's rectangle gives its parts
        // outside it, the others stay whole.
        private static List<Vector2[]> Cut(List<Vector2[]> faces, Box box)
        {
            List<Vector2[]> kept = new List<Vector2[]>();
            foreach (Vector2[] face in faces)
            {
                if (Convex.Area(Inside(face, box)) >= 1e-8f)
                    kept.AddRange(Split(face, box));
                else
                    kept.Add(face);
            }
            return kept;
        }

        // The part of the face inside the stroke's rectangle, to tell whether the two overlap at all.
        private static List<Vector2> Inside(Vector2[] face, Box box)
        {
            List<Vector2> rest = new List<Vector2>(face);
            for (int e = 0; e < 4; e++)
            {
                rest = Convex.Keep(rest, box.Corners[e], box.Normals[e], false);
                if (rest.Count < 3)
                    break;
            }
            return rest;
        }

        // The parts of the face outside the stroke: its edges cut in the order that leaves the fewest parts.
        private static List<Vector2[]> Split(Vector2[] face, Box box)
        {
            List<Vector2[]> best = null;
            foreach (int[] order in new[] { LongSides, Ends })
            {
                List<Vector2[]> parts = Parts(face, box, order);
                if (best == null || parts.Count < best.Count)
                    best = parts;
            }
            return best;
        }

        // One way round the edges: each edge's outside is a finished part, the rest goes on to the next edge, and what
        // is left after the last edge is inside the stroke and dropped.
        private static List<Vector2[]> Parts(Vector2[] face, Box box, int[] order)
        {
            List<Vector2[]> parts = new List<Vector2[]>();
            List<Vector2> rest = new List<Vector2>(face);
            foreach (int e in order)
            {
                List<Vector2> outer = Convex.Keep(rest, box.Corners[e], box.Normals[e], true);
                if (Convex.Area(outer) >= 1e-7f)
                    parts.Add(outer.ToArray());
                rest = Convex.Keep(rest, box.Corners[e], box.Normals[e], false);
                if (rest.Count < 3) break;
            }
            return parts;
        }

        // ---- The rims: the strokes' edges, kept inside the rectangle, cut out of the other strokes' rectangles, and
        // off the pieces that lie on an earlier stroke's edge with the same way, which that stroke keeps. ----

        private static List<Rim> RimEdges(List<Box> boxes, Vector2 min, Vector2 max)
        {
            List<Rim> rims = new List<Rim>();
            for (int j = 0; j < boxes.Count; j++)
                rims.AddRange(Rimmed(boxes[j], boxes, j, min, max));
            return rims;
        }

        private static List<Rim> Rimmed(Box box, List<Box> boxes, int self, Vector2 min, Vector2 max)
        {
            List<Rim> rims = new List<Rim>();
            for (int e = 0; e < 4; e++)
            {
                Vector2 a = box.Corners[e], b = box.Corners[(e + 1) % 4];
                foreach (Span span in Spans(a, b, boxes, self, min, max))
                {
                    Vector2 p = a + (b - a) * span.Lo, q = a + (b - a) * span.Hi;
                    if ((q - p).sqrMagnitude > 1e-8f && !OnBorder(p, q, min, max))
                        rims.Add(new Rim(p, q, -box.Normals[e]));
                }
            }
            return rims;
        }

        // The pieces of one edge, by how far along it they run from its start.
        private static List<Span> Spans(Vector2 a, Vector2 b, List<Box> boxes, int self, Vector2 min, Vector2 max)
        {
            List<Span> spans = new List<Span> { new Span(0f, 1f) };
            spans = Hold(spans, Border(a, b, min, max));
            for (int i = 0; i < boxes.Count; i++)
                if (i != self)
                    spans = Trim(spans, Range(a, b, boxes[i].Corners, boxes[i].Normals));
            return Together(spans, a, b, boxes, self);
        }

        // The range of the edge that stays inside the rectangle min..max.
        private static Span Border(Vector2 a, Vector2 b, Vector2 min, Vector2 max)
        {
            float lo = 0f, hi = 1f;
            Vector2 d = b - a;
            for (int axis = 0; axis < 2; axis++)
            {
                float from = axis == 0 ? min.x : min.y, to = axis == 0 ? max.x : max.y;
                float start = axis == 0 ? a.x : a.y, change = axis == 0 ? d.x : d.y;
                if (Mathf.Abs(change) < 1e-12f)
                {
                    if (start < from || start > to)
                        return new Span(1f, 0f);
                    continue;
                }
                float t0 = (from - start) / change, t1 = (to - start) / change;
                lo = Mathf.Max(lo, Mathf.Min(t0, t1));
                hi = Mathf.Min(hi, Mathf.Max(t0, t1));
            }
            return new Span(lo, hi);
        }

        // The range where the edge stays inside a box; empty, Lo over Hi, where it never does.
        private static Span Range(Vector2 a, Vector2 b, Vector2[] points, Vector2[] normals)
        {
            float lo = 0f, hi = 1f;
            Vector2 d = b - a;
            for (int i = 0; i < points.Length; i++)
            {
                float f0 = Vector2.Dot(a - points[i], normals[i]), f1 = Vector2.Dot(d, normals[i]);
                if (f1 > 1e-12f)
                    hi = Mathf.Min(hi, -f0 / f1);
                else if (f1 < -1e-12f) lo = Mathf.Max(lo, -f0 / f1);
                else if (f0 > 1e-12f) return new Span(1f, 0f);
            }
            return new Span(lo, hi);
        }

        private static List<Span> Hold(List<Span> spans, Span range)
        {
            List<Span> kept = new List<Span>();
            foreach (Span s in spans)
            {
                float lo = Mathf.Max(s.Lo, range.Lo), hi = Mathf.Min(s.Hi, range.Hi);
                if (lo < hi)
                    kept.Add(new Span(lo, hi));
            }
            return kept;
        }

        private static List<Span> Trim(List<Span> spans, Span range)
        {
            List<Span> kept = new List<Span>();
            foreach (Span s in spans)
            {
                if (range.Hi <= s.Lo || range.Lo >= s.Hi) { kept.Add(s); continue; }
                if (range.Lo > s.Lo)
                    kept.Add(new Span(s.Lo, range.Lo));
                if (range.Hi < s.Hi) kept.Add(new Span(range.Hi, s.Hi));
            }
            return kept;
        }

        // Where the edge lies on an earlier stroke's edge with the same way, that first stroke keeps the piece.
        private static List<Span> Together(List<Span> spans, Vector2 a, Vector2 b, List<Box> boxes, int self)
        {
            Vector2 d = b - a;
            float reach = d.magnitude;
            if (reach < 1e-9f)
                return spans;
            Vector2 u = d / reach;
            for (int i = 0; i < self; i++)
                foreach (Span overlap in Overlaps(a, u, reach, boxes[i])) spans = Trim(spans, overlap);
            return spans;
        }

        private static IEnumerable<Span> Overlaps(Vector2 a, Vector2 u, float reach, Box other)
        {
            for (int e = 0; e < 4; e++)
            {
                Vector2 p = other.Corners[e], q = other.Corners[(e + 1) % 4];
                Vector2 v = (q - p).normalized;
                if (Vector2.Dot(u, v) < 0.999f || !OnLine(p, a, u) || !OnLine(q, a, u)) continue;
                float s0 = Vector2.Dot(p - a, u) / reach, s1 = Vector2.Dot(q - a, u) / reach;
                yield return new Span(Mathf.Max(0f, Mathf.Min(s0, s1)), Mathf.Min(1f, Mathf.Max(s0, s1)));
            }
        }

        private static bool OnLine(Vector2 p, Vector2 a, Vector2 u)
        {
            Vector2 off = p - a;
            return Mathf.Abs(u.x * off.y - u.y * off.x) <= 1e-6f;
        }

        // True when the piece lies on one of the rectangle's borders, which gets no rim.
        private static bool OnBorder(Vector2 p, Vector2 q, Vector2 min, Vector2 max)
        {
            return On(p.x, q.x, min.x) || On(p.x, q.x, max.x) || On(p.y, q.y, min.y) || On(p.y, q.y, max.y);
        }

        private static bool On(float x, float y, float line) => Mathf.Abs(x - line) < 1e-6f && Mathf.Abs(y - line) < 1e-6f;

        /// <summary>A stretch of an edge, by how far along it from its start.</summary>
        private readonly struct Span
        {
            public Span(float lo, float hi)
            {
                (Lo, Hi) = (lo, hi);
            }

            public float Lo { get; }
            public float Hi { get; }
        }
    }

    /// <summary>A stroke's rectangle: its corners in order round it, and each edge's outward normal.</summary>
    internal sealed class Box
    {
        public Box(Vector2[] corners, Vector2[] normals)
        {
            (Corners, Normals) = (corners, normals);
        }

        public Vector2[] Corners { get; }
        public Vector2[] Normals { get; }

        // The rectangle round the stroke: half its width to each side of the line, and half that longer at both ends,
        // so strokes that meet at a point join without a notch.
        public static Box Of(Stroke stroke, float wide)
        {
            Vector2 way = stroke.B - stroke.A;
            float reach = way.magnitude;
            Vector2 d = reach > 1e-9f ? way / reach : new Vector2(1f, 0f);
            Vector2 n = new Vector2(-d.y, d.x);
            float h = wide * 0.5f;
            Vector2[] corners =
            {
                stroke.A - d * h - n * h,
                stroke.B + d * h - n * h,
                stroke.B + d * h + n * h,
                stroke.A - d * h + n * h,
            };
            Vector2[] normals = new Vector2[4];
            for (int e = 0; e < 4; e++)
            {
                Vector2 edge = corners[(e + 1) % 4] - corners[e];
                normals[e] = new Vector2(edge.y, -edge.x).normalized;
            }
            return new Box(corners, normals);
        }
    }
}
