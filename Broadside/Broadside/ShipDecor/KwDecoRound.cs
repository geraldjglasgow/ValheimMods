using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Round parts drawn with a <see cref="KwDecoPen"/>, plain arithmetic: things turned on a lathe (a post, a bell, a cask, a
    /// bowl: an outline of radius and height, its way up the outside facing out and its way back down the inside facing in),
    /// rods, tubes along a line of points (rope, hooks, bent iron) and rings.
    /// </summary>
    public static class KwDecoRound
    {
        private static readonly Vector3 Up = new Vector3(0f, 0f, 1f);

        /// <summary>Two ways square to an axis and to each other, turning anticlockwise about it.</summary>
        public static (Vector3 U, Vector3 V) Square(Vector3 axis)
        {
            Vector3 u = Vector3.Cross(Mathf.Abs(axis.z) < 0.9f ? Up : new Vector3(0f, 1f, 0f), axis).normalized;
            return (u, Vector3.Cross(axis, u));
        }

        /// <summary>
        /// An outline turned upright on a point: (radius, height) from the bottom up; closed at an end whose radius is more
        /// than nothing when asked to be. A turn of a few sides starts with a flat side facing forward.
        /// </summary>
        public static void Turned(this KwDecoPen pen, Vector3 at, IReadOnlyList<Vector2> outline, int sides = 10, bool closed = true) =>
            pen.Turned(at, Up, outline, sides, closed);

        /// <summary>The same about any axis.</summary>
        public static void Turned(this KwDecoPen pen, Vector3 at, Vector3 axis, IReadOnlyList<Vector2> outline, int sides, bool closed)
        {
            axis = axis.normalized;
            Vector3 u = axis.z > 0.99f ? new Vector3(1f, 0f, 0f) : Square(axis).U, v = Vector3.Cross(axis, u);
            Vector3 P(int i, int s)
            {
                float a = (s + 0.5f) * 2f * Mathf.PI / sides;
                return at + axis * outline[i].y + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * outline[i].x;
            }
            for (int i = 0; i + 1 < outline.Count; i++)
            {
                for (int s = 0; s < sides; s++)
                    pen.Face(Quad(P(i, s), P(i, s + 1), P(i + 1, s + 1), P(i + 1, s)), axis);
            }
            if (!closed)
                return;
            End(pen, outline[0], s => P(0, sides - s), sides, u);
            End(pen, outline[outline.Count - 1], s => P(outline.Count - 1, s), sides, u);
        }

        private static void End(KwDecoPen pen, Vector2 at, System.Func<int, Vector3> point, int sides, Vector3 grain)
        {
            if (at.x < 1e-4f)
                return;
            List<Vector3> ring = new List<Vector3>();
            for (int s = 0; s < sides; s++)
                ring.Add(point(s));
            pen.Face(ring, grain);
        }

        // A quad with its doubled corners left out (the tip of a cone).
        private static List<Vector3> Quad(params Vector3[] corners)
        {
            List<Vector3> ring = new List<Vector3>();
            foreach (Vector3 p in corners)
            {
                if (ring.Count == 0 || (p - ring[ring.Count - 1]).sqrMagnitude > 1e-10f && (p - ring[0]).sqrMagnitude > 1e-10f)
                    ring.Add(p);
            }
            return ring;
        }

        /// <summary>A round rod from a to c, thinner or thicker at the far end when told, closed.</summary>
        public static void Rod(this KwDecoPen pen, Vector3 a, Vector3 c, float radius, int sides = 6, float far = -1f) =>
            pen.Turned(a, c - a, new[] { new Vector2(radius, 0f), new Vector2(far >= 0f ? far : radius, (c - a).magnitude) }, sides, true);

        /// <summary>A tube through a line of points, closed at its ends or round into its start.</summary>
        public static void Tube(this KwDecoPen pen, IReadOnlyList<Vector3> path, float radius, int sides = 5, bool loop = false)
        {
            int count = path.Count;
            Vector3 u = Vector3.zero;
            List<Vector3[]> rings = new List<Vector3[]>();
            for (int i = 0; i < count; i++)
            {
                Vector3 way = (loop ? path[(i + 1) % count] - path[(i + count - 1) % count] : path[Mathf.Min(i + 1, count - 1)] - path[Mathf.Max(i - 1, 0)]).normalized;
                u = u == Vector3.zero ? Square(way).U : (u - way * Vector3.Dot(u, way)).normalized;
                rings.Add(Hoop(path[i], u, Vector3.Cross(way, u), radius, sides));
            }
            for (int i = 0; i + 1 < count + (loop ? 1 : 0); i++)
                Skin(pen, rings[i], rings[(i + 1) % count], (path[i] + path[(i + 1) % count]) / 2f, loop && i == count - 1);
            if (loop)
                return;
            pen.Out(new List<Vector3>(rings[0]), path[1], u);
            pen.Out(new List<Vector3>(rings[count - 1]), path[count - 2], u);
        }

        private static Vector3[] Hoop(Vector3 at, Vector3 u, Vector3 v, float radius, int sides)
        {
            Vector3[] ring = new Vector3[sides];
            for (int s = 0; s < sides; s++)
            {
                float a = s * 2f * Mathf.PI / sides;
                ring[s] = at + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * radius;
            }
            return ring;
        }

        // Between two hoops; where a loop closes, the second turned to the first's nearest point (its frame may have rolled).
        private static void Skin(KwDecoPen pen, Vector3[] a, Vector3[] b, Vector3 middle, bool closing)
        {
            int turn = 0, sides = a.Length;
            for (int t = 1; closing && t < sides; t++)
                turn = (b[t] - a[0]).sqrMagnitude < (b[turn] - a[0]).sqrMagnitude ? t : turn;
            for (int s = 0; s < sides; s++)
            {
                int n = (s + 1) % sides;
                pen.Out(new List<Vector3> { a[s], a[n], b[(n + turn) % sides], b[(s + turn) % sides] }, middle, b[(s + turn) % sides] - a[s]);
            }
        }

        /// <summary>A ring round a centre and axis: its radius and its tube's.</summary>
        public static void Ring(this KwDecoPen pen, Vector3 centre, Vector3 axis, float radius, float tube, int around = 12, int sides = 5) =>
            pen.Tube(Arc(centre, axis, radius, 0f, 360f - 360f / around, around - 1), tube, sides, true);

        /// <summary>Points on an arc round a centre and axis, from one angle to another (degrees, from the axis's own first way).</summary>
        public static List<Vector3> Arc(Vector3 centre, Vector3 axis, float radius, float from, float to, int steps)
        {
            (Vector3 u, Vector3 v) = Square(axis.normalized);
            List<Vector3> points = new List<Vector3>();
            for (int i = 0; i <= steps; i++)
            {
                float a = Mathf.Lerp(from, to, (float)i / steps) * Mathf.Deg2Rad;
                points.Add(centre + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * radius);
            }
            return points;
        }
    }
}
