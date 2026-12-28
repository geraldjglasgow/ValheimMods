using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The sea chests' solids, into a <see cref="KwChestMesh"/>, each closed and drawn on its outward side only (half the
    /// faces of <see cref="Solid"/>'s, which are drawn on both): stacked rectangles, a strip bent over a profile, a plain
    /// prism, a tube along a path, a bolt head. Kit axes (x forward, y left, z up); flat faces take planar UVs at two metres
    /// a texture as the rest of the kit, a tube's run along it.
    /// </summary>
    public static class KwChestPen
    {
        /// <summary>A level rectangle of a stack: its half sizes and height, and its middle.</summary>
        public readonly struct Ring
        {
            public readonly float HalfX, HalfY, Z;

            public Ring(float halfX, float halfY, float z) => (HalfX, HalfY, Z) = (halfX, halfY, z);

            // Anticlockwise seen from over it.
            public Vector3 Corner(int i) => new Vector3((i & 3) == 0 || (i & 3) == 3 ? HalfX : -HalfX, (i & 3) < 2 ? HalfY : -HalfY, Z);
        }

        /// <summary>
        /// A closed solid round the middle through its rectangles in order, from its underside, up its outside and, for a
        /// hollow one, down its inside to its floor.
        /// </summary>
        public static void Stack(KwChestMesh b, params Ring[] rings)
        {
            Ring first = rings[0], last = rings[rings.Length - 1];
            Quad(b, first.Corner(3), first.Corner(2), first.Corner(1), first.Corner(0));
            for (int r = 0; r + 1 < rings.Length; r++)
            {
                for (int i = 0; i < 4; i++)
                    Quad(b, rings[r].Corner(i), rings[r].Corner(i + 1), rings[r + 1].Corner(i + 1), rings[r + 1].Corner(i));
            }
            Quad(b, last.Corner(0), last.Corner(1), last.Corner(2), last.Corner(3));
        }

        /// <summary>
        /// A strip from y0 to y1 over a profile: outer and inner the same number of points (forward, up), going from the
        /// back over to the front; closed at both ends and along both edges.
        /// </summary>
        public static void Strip(KwChestMesh b, Vector3 at, Vector2[] outer, Vector2[] inner, float y0, float y1)
        {
            Func<Vector2, float, Vector3> to = (p, y) => at + new Vector3(p.x, y, p.y);
            int last = outer.Length - 1;
            for (int i = 0; i < last; i++)
            {
                (Vector2 a, Vector2 c, Vector2 ia, Vector2 ic) = (outer[i], outer[i + 1], inner[i], inner[i + 1]);
                Quad(b, to(a, y1), to(a, y0), to(c, y0), to(c, y1));
                Quad(b, to(ia, y0), to(ia, y1), to(ic, y1), to(ic, y0));
                Quad(b, to(a, y0), to(ia, y0), to(ic, y0), to(c, y0));
                Quad(b, to(a, y1), to(c, y1), to(ic, y1), to(ia, y1));
            }
            Quad(b, to(outer[0], y0), to(outer[0], y1), to(inner[0], y1), to(inner[0], y0));
            Quad(b, to(outer[last], y1), to(outer[last], y0), to(inner[last], y0), to(inner[last], y1));
        }

        /// <summary>A profile (forward, up; from the back over to the front, its foot closing it) filled from y0 to y1.</summary>
        public static void Prism(KwChestMesh b, Vector3 at, Vector2[] outline, float y0, float y1)
        {
            List<Vector3> right = new List<Vector3>(), left = new List<Vector3>();
            for (int i = 0; i < outline.Length; i++)
            {
                right.Add(at + new Vector3(outline[outline.Length - 1 - i].x, y0, outline[outline.Length - 1 - i].y));
                left.Add(at + new Vector3(outline[i].x, y1, outline[i].y));
            }
            b.Face(right, Solid.Planar(right));
            b.Face(left, Solid.Planar(left));
            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 p = outline[i], q = outline[(i + 1) % outline.Length];
                Quad(b, at + new Vector3(p.x, y1, p.y), at + new Vector3(p.x, y0, p.y), at + new Vector3(q.x, y0, q.y), at + new Vector3(q.x, y1, q.y));
            }
        }

        /// <summary>
        /// A plate lying on a face: its middle on the face, the ways along it (half sizes) and out of it (its thickness), a
        /// little let into the face and its edges bevelled; a bolt head when small and square.
        /// </summary>
        public static void Plate(KwChestMesh b, Vector3 middle, Vector3 u, Vector3 v, Vector3 outward, float bevel = 0.7f)
        {
            // u, v and outward right-handed, whichever way the caller names them
            if (Vector3.Dot(Vector3.Cross(u, v), outward) < 0f)
                u = -u;
            Vector3 sunk = middle - outward.normalized * 0.004f, top = middle + outward;
            float in0 = 1f - bevel * outward.magnitude / u.magnitude, in1 = 1f - bevel * outward.magnitude / v.magnitude;
            Vector3 tu = u * Mathf.Max(in0, 0.3f), tv = v * Mathf.Max(in1, 0.3f);
            Vector3[] foot = { sunk + u + v, sunk - u + v, sunk - u - v, sunk + u - v }, head = { top + tu + tv, top - tu + tv, top - tu - tv, top + tu - tv };
            Quad(b, foot[3], foot[2], foot[1], foot[0]);
            for (int i = 0; i < 4; i++)
                Quad(b, foot[i], foot[(i + 1) % 4], head[(i + 1) % 4], head[i]);
            Quad(b, head[0], head[1], head[2], head[3]);
        }

        /// <summary>A round tube through points (a rope's run), its ends closed.</summary>
        public static void Tube(KwChestMesh b, IReadOnlyList<Vector3> path, float radius, int sides)
        {
            List<Vector3[]> rings = new List<Vector3[]>();
            float[] along = new float[path.Count];
            Vector3 side = Vector3.zero;
            for (int i = 0; i < path.Count; i++)
            {
                Vector3 way = (path[Mathf.Min(i + 1, path.Count - 1)] - path[Mathf.Max(i - 1, 0)]).normalized;
                side = side == Vector3.zero ? Vector3.Cross(way, Mathf.Abs(way.z) < 0.9f ? Vector3.forward : Vector3.right).normalized
                    : (side - way * Vector3.Dot(side, way)).normalized;
                rings.Add(Round(path[i], side, Vector3.Cross(way, side), radius, sides));
                along[i] = i == 0 ? 0f : along[i - 1] + (path[i] - path[i - 1]).magnitude;
            }
            for (int i = 0; i + 1 < rings.Count; i++)
                Sleeve(b, rings[i], rings[i + 1], along[i] * 4f, along[i + 1] * 4f);
            List<Vector3> start = new List<Vector3>(rings[0]), end = new List<Vector3>(rings[rings.Count - 1]);
            start.Reverse();
            b.Face(start, Solid.Planar(start));
            b.Face(end, Solid.Planar(end));
        }

        private static Vector3[] Round(Vector3 centre, Vector3 u, Vector3 v, float radius, int sides)
        {
            Vector3[] ring = new Vector3[sides];
            for (int i = 0; i < sides; i++)
            {
                float a = i * 2f * Mathf.PI / sides;
                ring[i] = centre + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * radius;
            }
            return ring;
        }

        private static void Sleeve(KwChestMesh b, Vector3[] from, Vector3[] to, float u0, float u1)
        {
            for (int i = 0; i < from.Length; i++)
            {
                int j = (i + 1) % from.Length;
                float v0 = (float)i / from.Length, v1 = (i + 1f) / from.Length;
                b.Face(new List<Vector3> { from[i], from[j], to[j], to[i] },
                    new List<Vector2> { new Vector2(u0, v0), new Vector2(u0, v1), new Vector2(u1, v1), new Vector2(u1, v0) });
            }
        }

        private static void Quad(KwChestMesh b, Vector3 p, Vector3 q, Vector3 r, Vector3 s)
        {
            List<Vector3> quad = new List<Vector3> { p, q, r, s };
            b.Face(quad, Solid.Planar(quad));
        }
    }
}
