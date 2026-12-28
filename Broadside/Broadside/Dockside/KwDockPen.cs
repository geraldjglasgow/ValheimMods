using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Draws a code-made dockside decoration (<see cref="KwDockMade"/>) into one mesh a look, in the piece's own frame: x to
    /// its right, y up, z to its front, metres, the origin on the ground. Timbers with chamfered edges and their grain along
    /// them, turned round things (barrels, buckets, sacks) from a profile, round poles, rings and ropes. Every face is drawn
    /// once, on its outside. A part may be drawn in a frame of its own (<see cref="In"/>), so a barrel can lie on its side.
    /// </summary>
    public sealed class KwDockPen
    {
        private const float RopeRepeat = 7f;

        /// <summary>How much of a texture a metre along the grain, or across it, takes.</summary>
        public const float Grain = 0.5f;

        private readonly Dictionary<KwDockLook, MeshBuilder> parts = new Dictionary<KwDockLook, MeshBuilder>();
        private Vector3 origin;
        private Quaternion turn = Quaternion.identity;
        private int boards;

        /// <summary>What was drawn, by look.</summary>
        public IReadOnlyDictionary<KwDockLook, MeshBuilder> Parts => parts;

        /// <summary>What follows is drawn in a frame at a point, turned (degrees about x, y and z).</summary>
        public KwDockPen In(Vector3 at, float x = 0f, float y = 0f, float z = 0f)
        {
            (origin, turn) = (at, Quaternion.Euler(x, y, z));
            return this;
        }

        /// <summary>Back to the piece's own frame.</summary>
        public KwDockPen Home() => In(Vector3.zero);

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // One face, its corners in order either way round, seen from the side its outward way points to.
        private void Face(KwDockLook look, List<Vector3> corners, List<Vector2> uv, Vector3 outward)
        {
            if (!parts.TryGetValue(look, out MeshBuilder b))
                parts[look] = b = new MeshBuilder(Vector3.zero);
            List<Vector3> kit = corners.ConvertAll(c => KwMesh.ToKit(origin + turn * c));
            Vector3 normal = Vector3.zero;
            for (int i = 1; i + 1 < kit.Count; i++)
                normal += Vector3.Cross(kit[i] - kit[0], kit[i + 1] - kit[0]);
            if (Vector3.Dot(normal, KwMesh.ToKit(turn * outward)) < 0f)
            {
                kit.Reverse();
                uv = new List<Vector2>(uv);
                uv.Reverse();
            }
            b.Face(kit, uv);
        }

        /// <summary>A board or timber between two points, this wide across and this thick along its up, its long edges chamfered.</summary>
        public void Beam(KwDockLook look, Vector3 a, Vector3 b, float wide, float thick, Vector3 up, float bevel = 0f)
        {
            Vector3 along = (b - a).normalized, side = Vector3.Cross(up, along).normalized, top = Vector3.Cross(along, side);
            float length = (b - a).magnitude, off = (boards * 0.37f) % 1f, across = (boards++ * 0.23f) % 1f;
            Vector2[] ring = Section(wide / 2f, thick / 2f, bevel);
            for (int i = 0; i < ring.Length; i++)
            {
                Vector2 p = ring[i], q = ring[(i + 1) % ring.Length];
                float v = (q - p).magnitude * Grain;
                Vector3 from = side * p.x + top * p.y, to = side * q.x + top * q.y;
                Face(look, new List<Vector3> { a + from, b + from, b + to, a + to },
                    new List<Vector2> { new Vector2(off, across), new Vector2(off + length * Grain, across), new Vector2(off + length * Grain, across + v), new Vector2(off, across + v) }, from + to);
                across += v;
            }
            foreach ((Vector3 end, Vector3 way) in new[] { (a, -along), (b, along) })
            {
                List<Vector2> flat = new List<Vector2>(ring);
                Face(look, flat.ConvertAll(p => end + side * p.x + top * p.y), flat.ConvertAll(p => p * Grain + Vector2.one * off), way);
            }
        }

        // A timber's cross-section, half its width and thickness, its corners cut when it is chamfered.
        private static Vector2[] Section(float w, float h, float bevel) => bevel <= 0f
            ? new[] { new Vector2(-w, -h), new Vector2(w, -h), new Vector2(w, h), new Vector2(-w, h) }
            : new[]
            {
                new Vector2(-w + bevel, -h), new Vector2(w - bevel, -h), new Vector2(w, -h + bevel), new Vector2(w, h - bevel),
                new Vector2(w - bevel, h), new Vector2(-w + bevel, h), new Vector2(-w, h - bevel), new Vector2(-w, -h + bevel),
            };

        /// <summary>An upright box from its lowest corner to its highest.</summary>
        public void Box(KwDockLook look, Vector3 min, Vector3 max, float bevel = 0f)
        {
            float y = (min.y + max.y) / 2f, z = (min.z + max.z) / 2f;
            Beam(look, V(min.x, y, z), V(max.x, y, z), max.z - min.z, max.y - min.y, Vector3.up, bevel);
        }

        /// <summary>A round pole from one point to another, its radius at each.</summary>
        public void Pole(KwDockLook look, Vector3 a, Vector3 b, float ra, float rb, int sides = 7, KwDockLook? ends = null)
        {
            Turned(look, a, b - a, new[] { new Vector2(ra, 0f), new Vector2(rb, (b - a).magnitude) }, sides);
            Vector3 way = (b - a).normalized;
            Disc(ends ?? look, a, -way, ra, sides, way);
            Disc(ends ?? look, b, way, rb, sides, way);
        }

        /// <summary>A flat round face.</summary>
        public void Disc(KwDockLook look, Vector3 at, Vector3 outward, float radius, int sides, Vector3? axis = null)
        {
            (Vector3 u, Vector3 v) = Across(axis ?? outward);
            List<Vector3> rim = new List<Vector3>();
            List<Vector2> uv = new List<Vector2>();
            for (int i = 0; i < sides; i++)
            {
                (float x, float y) = Round(i, sides);
                rim.Add(at + (u * x + v * y) * radius);
                uv.Add(new Vector2(x, y) * (radius * Grain) + Vector2.one * 0.37f);
            }
            Face(look, rim, uv, outward);
        }

        /// <summary>
        /// A shape turned about an axis from a point: its profile (radius, height along the axis) in order, its outside on the
        /// right going up; squashed across one way when asked (a sack lying down).
        /// </summary>
        public void Turned(KwDockLook look, Vector3 at, Vector3 axis, Vector2[] profile, int sides, float squash = 1f)
        {
            Vector3 up = axis.normalized;
            (Vector3 u, Vector3 v) = Across(up);
            v *= squash;
            for (int p = 0; p + 1 < profile.Length; p++)
            {
                (Vector2 lo, Vector2 hi) = (profile[p], profile[p + 1]);
                Vector2 out2 = new Vector2(hi.y - lo.y, lo.x - hi.x);
                for (int i = 0; i < sides; i++)
                {
                    (float x0, float y0) = Round(i, sides);
                    (float x1, float y1) = Round(i + 1, sides);
                    Vector3 d0 = u * x0 + v * y0, d1 = u * x1 + v * y1;
                    float s0 = i / (float)sides, s1 = (i + 1) / (float)sides, wide = Mathf.Max(lo.x, hi.x) * 2f * Mathf.PI * Grain;
                    Face(look, Corners(at + up * lo.y + d0 * lo.x, at + up * hi.y + d0 * hi.x, at + up * hi.y + d1 * hi.x, at + up * lo.y + d1 * lo.x, lo.x, hi.x),
                        Uvs(lo, hi, s0 * wide, s1 * wide), (d0 + d1) * out2.x + up * out2.y);
                }
            }
        }

        // A quad, or a triangle where its profile meets the axis.
        private static List<Vector3> Corners(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float lo, float hi) =>
            lo < 1e-4f ? new List<Vector3> { a, b, c } : hi < 1e-4f ? new List<Vector3> { a, b, d } : new List<Vector3> { a, b, c, d };

        private static List<Vector2> Uvs(Vector2 lo, Vector2 hi, float v0, float v1)
        {
            float u0 = lo.y * Grain + (lo.y == hi.y ? lo.x * Grain : 0f), u1 = hi.y * Grain + (lo.y == hi.y ? hi.x * Grain : 0f);
            Vector2 a = new Vector2(u0, v0), b = new Vector2(u1, v0), c = new Vector2(u1, v1), d = new Vector2(u0, v1);
            return lo.x < 1e-4f ? new List<Vector2> { a, b, c } : hi.x < 1e-4f ? new List<Vector2> { a, b, d } : new List<Vector2> { a, b, c, d };
        }

        /// <summary>A rope through some points, its strands running along it; closed on itself when asked.</summary>
        public void Rope(IReadOnlyList<Vector3> points, float radius, bool closed = false, int sides = 5, KwDockLook look = KwDockLook.Rope)
        {
            int count = closed ? points.Count : points.Count - 1;
            float run = 0f;
            for (int n = 0; n < count; n++)
            {
                Vector3 a = points[n], b = points[(n + 1) % points.Count];
                Vector3 before = closed || n > 0 ? points[(n + points.Count - 1) % points.Count] : a, after = closed || n + 2 < points.Count ? points[(n + 2) % points.Count] : b;
                float next = run + (b - a).magnitude * RopeRepeat;
                Tube(look, a, b, b - before, after - a, radius, sides, run, next);
                run = next;
            }
        }

        // One stretch of a rope, its two ends square to the way it runs there.
        private void Tube(KwDockLook look, Vector3 a, Vector3 b, Vector3 wayA, Vector3 wayB, float radius, int sides, float u0, float u1)
        {
            (Vector3 ua, Vector3 va) = Across(wayA);
            (Vector3 ub, Vector3 vb) = Across(wayB);
            for (int i = 0; i < sides; i++)
            {
                (float x0, float y0) = Round(i, sides);
                (float x1, float y1) = Round(i + 1, sides);
                Vector3 a0 = ua * x0 + va * y0, a1 = ua * x1 + va * y1, b0 = ub * x0 + vb * y0, b1 = ub * x1 + vb * y1;
                float v0 = i / (float)sides, v1 = (i + 1) / (float)sides;
                Face(look, new List<Vector3> { a + a0 * radius, b + b0 * radius, b + b1 * radius, a + a1 * radius },
                    new List<Vector2> { new Vector2(u0, v0), new Vector2(u1, v0), new Vector2(u1, v1), new Vector2(u0, v1) }, a0 + a1);
            }
        }

        /// <summary>A ring of rope round an axis.</summary>
        public void Ring(Vector3 at, Vector3 axis, float radius, float thick, int around = 12, KwDockLook look = KwDockLook.Rope, int sides = 5)
        {
            (Vector3 u, Vector3 v) = Across(axis);
            List<Vector3> points = new List<Vector3>();
            for (int i = 0; i < around; i++)
            {
                (float x, float y) = Round(i, around);
                points.Add(at + (u * x + v * y) * radius);
            }
            Rope(points, thick, true, sides, look);
        }

        private static (float, float) Round(int i, int sides)
        {
            float a = i * 2f * Mathf.PI / sides;
            return (Mathf.Cos(a), Mathf.Sin(a));
        }

        // Two ways square to an axis and each other.
        private static (Vector3, Vector3) Across(Vector3 axis)
        {
            Vector3 up = axis.normalized, u = Vector3.Cross(up, Mathf.Abs(up.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            return (u, Vector3.Cross(up, u));
        }
    }
}
