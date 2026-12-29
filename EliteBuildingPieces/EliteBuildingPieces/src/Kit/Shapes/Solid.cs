using System;
using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// A flat-sided convex block in its own frame: a box, cut by planes. Cutting gives everything the building pieces
    /// need from one thing: chamfered timbers (<see cref="Bevel"/>), boards sawn on the slant for gables, wedges, keyed
    /// arch stones, pointed pales. Laid into a shape with <see cref="Shape.Add(Solid, Frame, Swatch, int)"/>.
    /// </summary>
    public sealed class Solid
    {
        private const float Tiny = 1e-5f;
        private List<Side> sides = new List<Side>();

        /// <summary>One flat side: its corners in order round it, and the way it faces.</summary>
        public sealed class Side
        {
            public Side(List<Vector3> corners, Vector3 normal)
            {
                (Corners, Normal) = (corners, normal);
            }

            public List<Vector3> Corners { get; }
            public Vector3 Normal { get; }
        }

        public IReadOnlyList<Side> Sides => sides;

        /// <summary>A box of this size round the origin.</summary>
        public static Solid Box(Vector3 size) => Box(size * -0.5f, size * 0.5f);

        public static Solid Box(Vector3 min, Vector3 max)
        {
            Solid solid = new Solid();
            for (int axis = 0; axis < 3; axis++)
            {
                solid.sides.Add(BoxSide(min, max, axis, false));
                solid.sides.Add(BoxSide(min, max, axis, true));
            }
            return solid;
        }

        private static Side BoxSide(Vector3 min, Vector3 max, int axis, bool far)
        {
            int u = (axis + 1) % 3, v = (axis + 2) % 3;
            List<Vector3> corners = new List<Vector3>();
            for (int i = 0; i < 4; i++)
            {
                Vector3 p = default;
                p[axis] = far ? max[axis] : min[axis];
                p[u] = i == 1 || i == 2 ? max[u] : min[u];
                p[v] = i >= 2 ? max[v] : min[v];
                corners.Add(p);
            }
            Vector3 normal = default;
            normal[axis] = far ? 1f : -1f;
            return new Side(corners, normal);
        }

        /// <summary>
        /// Cuts away what lies on the side of the plane its normal points to; the cut is a new flat side. Nothing changes
        /// when the plane misses the block; a block wholly cut away has no sides left.
        /// </summary>
        public Solid Cut(Vector3 at, Vector3 normal)
        {
            Vector3 n = normal.normalized;
            if (!sides.Exists(s => s.Corners.Exists(c => Vector3.Dot(c - at, n) > Tiny)))
                return this;
            List<Side> kept = new List<Side>();
            List<Vector3> rim = new List<Vector3>();
            foreach (Side side in sides)
            {
                List<Vector3> corners = Clip(side.Corners, at, n, rim);
                if (corners.Count >= 3)
                    kept.Add(new Side(corners, side.Normal));
            }
            sides = kept;
            List<Vector3> face = Round(rim, n);
            if (face.Count >= 3 && kept.Count > 0)
                sides.Add(new Side(face, n));
            return this;
        }

        // The corners on the kept side, and a new one wherever an edge crosses the plane (also collected for the cut's rim).
        private static List<Vector3> Clip(List<Vector3> corners, Vector3 at, Vector3 n, List<Vector3> rim)
        {
            List<Vector3> kept = new List<Vector3>();
            for (int i = 0; i < corners.Count; i++)
            {
                Vector3 a = corners[i], b = corners[(i + 1) % corners.Count];
                float da = Vector3.Dot(a - at, n), db = Vector3.Dot(b - at, n);
                if (da <= Tiny)
                    kept.Add(a);
                if ((da > Tiny && db < -Tiny) || (da < -Tiny && db > Tiny))
                {
                    Vector3 cross = a + (b - a) * (da / (da - db));
                    kept.Add(cross);
                    rim.Add(cross);
                }
                else if (Mathf.Abs(da) <= Tiny)
                {
                    rim.Add(a);
                }
            }
            return kept;
        }

        // The cut's corners without doubles, in order round its middle.
        private static List<Vector3> Round(List<Vector3> rim, Vector3 n)
        {
            List<Vector3> corners = new List<Vector3>();
            foreach (Vector3 p in rim)
            {
                if (!corners.Exists(c => (c - p).sqrMagnitude < 1e-8f))
                    corners.Add(p);
            }
            if (corners.Count < 3)
                return corners;
            Vector3 middle = Vector3.zero;
            corners.ForEach(c => middle += c / corners.Count);
            Vector3 x = (corners[0] - middle).normalized, y = Vector3.Cross(n, x);
            corners.Sort((a, b) => Angle(a - middle, x, y).CompareTo(Angle(b - middle, x, y)));
            return corners;
        }

        private static double Angle(Vector3 way, Vector3 x, Vector3 y) => Math.Atan2(Vector3.Dot(way, y), Vector3.Dot(way, x));

        /// <summary>Takes the twelve edges of a box of this size round the origin off at 45 degrees, this many metres in.</summary>
        public Solid Bevel(Vector3 size, float width)
        {
            Vector3 half = size * 0.5f;
            for (int axis = 0; axis < 3; axis++)
            {
                int u = (axis + 1) % 3, v = (axis + 2) % 3;
                for (int i = 0; i < 4; i++)
                {
                    Vector3 n = default, at = default;
                    (n[u], n[v]) = (i % 2 == 0 ? 1f : -1f, i < 2 ? 1f : -1f);
                    (at[u], at[v]) = (n[u] * (half[u] - width), n[v] * half[v]);
                    Cut(at, n);
                }
            }
            return this;
        }
    }
}
