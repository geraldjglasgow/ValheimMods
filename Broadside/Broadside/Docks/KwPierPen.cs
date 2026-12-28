using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Draws the later materials' docks, posts and ladders (<see cref="KwPierStyle"/>) into a <see cref="KwPierMesh"/>, each part
    /// on a strip of its material's atlas (<see cref="KwPierUv"/>): timbers and boards between two points with their edges
    /// chamfered, flat metal straps, hoops round a square or a round timber, stud heads, and round stems along a path. Every
    /// face is drawn once, on its outside, with flat normals but on what is round. Metres, in the piece's own frame.
    /// </summary>
    public sealed class KwPierPen
    {
        /// <summary>A round log's sides, as <see cref="KwPierMesh.Round"/> draws them.</summary>
        private const int Sides = 10;

        /// <summary>How far a hoop stands off the timber it is round, and how far in a round one's rims reach.</summary>
        private const float Proud = 0.007f, Inner = 0.7f;

        public KwPierPen(KwPierMesh mesh, KwPierUv uv)
        {
            (Mesh, Uv) = (mesh, uv);
        }

        public KwPierMesh Mesh { get; }
        public KwPierUv Uv { get; }

        /// <summary>A sawn timber from a to b, this wide and tall (tall toward up), its upper and lower long edges chamfered by so much; cut every run.</summary>
        public void Timber(Vector3 a, Vector3 b, Vector3 up, float wide, float tall, float top = 0f, float foot = 0f)
        {
            Vector3 way = (b - a).normalized;
            float length = Vector3.Distance(a, b);
            for (float s = 0f; s < length - 0.001f; s += Uv.Run)
            {
                float end = Mathf.Min(length, s + Uv.Run);
                Prism(a + way * s, a + way * end, up, Section(wide, tall, top, foot), Uv.Timber(end - s, Mathf.Max(wide, tall)));
            }
        }

        /// <summary>A board from a to b, its width across a whole board strip, its upper edges eased.</summary>
        public void Board(Vector3 a, Vector3 b, Vector3 up, float wide, float thick, float ease = 0.006f) =>
            Prism(a, b, up, Section(wide, thick, ease, 0f), Uv.Board(Vector3.Distance(a, b), wide));

        /// <summary>A flat metal bar from a to b, up its face; cut every run.</summary>
        public void Strap(Vector3 a, Vector3 b, Vector3 up, float wide, float thick)
        {
            Vector3 way = (b - a).normalized;
            float length = Vector3.Distance(a, b);
            for (float s = 0f; s < length - 0.001f; s += Uv.Run)
            {
                float end = Mathf.Min(length, s + Uv.Run);
                Prism(a + way * s, a + way * end, up, Section(wide, thick, 0f, 0f), Uv.Band(end - s, wide));
            }
        }

        /// <summary>A metal hoop round a squared timber, from a to b along it: the timber's own width, height and chamfer.</summary>
        public void Hoop(Vector3 a, Vector3 b, Vector3 up, float wide, float tall, float bevel)
        {
            Vector3 way = (b - a).normalized, side = Vector3.Cross(up, way).normalized, top = Vector3.Cross(way, side);
            Vector2[] ring = Section(wide + 2f * Proud, tall + 2f * Proud, bevel, bevel);
            float width = Vector3.Distance(a, b), round = 0f;
            Vector3 place = Uv.Band(2f * (wide + tall), width);
            for (int i = 0; i < ring.Length; i++)
            {
                Vector2 p = ring[i], q = ring[(i + 1) % ring.Length];
                Vector3 from = side * p.x + top * p.y, to = side * q.x + top * q.y;
                float next = round + (q - p).magnitude;
                Mesh.Face(new[] { a + from, a + to, b + to, b + from }, new[] { Uv.Side(round, 0f, place), Uv.Side(next, 0f, place), Uv.Side(next, width, place), Uv.Side(round, width, place) }, Out(p, q, side, top));
                round = next;
            }
            End(a, -way, side, top, ring);
            End(b, way, side, top, ring);
        }

        /// <summary>A metal hoop round a log, a pole or twisted stems, this wide, its middle at a point on the axis; its rims closed inward.</summary>
        public void Ring(Vector3 at, Vector3 axis, float radius, float width)
        {
            Vector3 way = axis.normalized, x = Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right).normalized, y = Vector3.Cross(way, x);
            Vector3 place = Uv.Band(2f * Mathf.PI * radius, width), half = way * (width * 0.5f);
            float step = 2f * Mathf.PI * radius / Sides;
            for (int i = 0; i < Sides; i++)
            {
                Vector3 p = Around(x, y, i), q = Around(x, y, i + 1);
                Vector3 from = at + p * (radius + Proud), to = at + q * (radius + Proud);
                Mesh.Face(new[] { from - half, to - half, to + half, from + half },
                    new[] { Uv.Side(i * step, 0f, place), Uv.Side((i + 1) * step, 0f, place), Uv.Side((i + 1) * step, width, place), Uv.Side(i * step, width, place) }, p + q);
                foreach (float rim in new[] { -1f, 1f })
                {
                    Vector3 lift = half * rim, p1 = at + p * (radius * Inner) + lift, q1 = at + q * (radius * Inner) + lift;
                    Mesh.Face(new[] { from + lift, to + lift, q1, p1 }, new[] { Uv.Side(i * step, 0f, place), Uv.Side((i + 1) * step, 0f, place), Uv.Side((i + 1) * step, width * 0.5f, place), Uv.Side(i * step, width * 0.5f, place) }, way * rim);
                }
            }
        }

        private static Vector3 Around(Vector3 x, Vector3 y, int i)
        {
            float angle = i * 2f * Mathf.PI / Sides;
            return x * Mathf.Cos(angle) + y * Mathf.Sin(angle);
        }

        /// <summary>A stud's head standing off a surface: a low four-sided boss.</summary>
        public void Stud(Vector3 at, Vector3 outward, float radius, float high)
        {
            Vector3 n = outward.normalized, x = Vector3.Cross(n, Mathf.Abs(n.y) < 0.9f ? Vector3.up : Vector3.right).normalized, y = Vector3.Cross(n, x);
            Vector3 place = Uv.Band(4f * radius, 2f * radius), tip = at + n * high;
            Vector3[] foot = { at - x * radius - y * radius, at + x * radius - y * radius, at + x * radius + y * radius, at - x * radius + y * radius };
            for (int i = 0; i < 4; i++)
            {
                Vector3 p = foot[i], q = foot[(i + 1) % 4], r = Vector3.Lerp(q, tip, 0.55f) + n * (high * 0.45f), s = Vector3.Lerp(p, tip, 0.55f) + n * (high * 0.45f);
                Mesh.Face(new[] { p, q, r, s }, new[] { Uv.Side(0f, 0f, place), Uv.Side(2f * radius, 0f, place), Uv.Side(1.5f * radius, radius, place), Uv.Side(0.5f * radius, radius, place) }, (p + q) * 0.5f - at + n * radius);
            }
            Vector3[] top = System.Array.ConvertAll(foot, p => Vector3.Lerp(p, tip, 0.55f) + n * (high * 0.45f));
            Mesh.Face(top, new[] { Uv.Side(0f, 0f, place), Uv.Side(radius, 0f, place), Uv.Side(radius, radius, place), Uv.Side(0f, radius, place) }, n);
        }

        // A straight part of any cross-section: its long sides in the grain on its place, its two ends on the end grain.
        private void Prism(Vector3 a, Vector3 b, Vector3 up, Vector2[] ring, Vector3 place)
        {
            Vector3 way = (b - a).normalized, side = Vector3.Cross(up, way).normalized, top = Vector3.Cross(way, side);
            float length = Vector3.Distance(a, b);
            for (int i = 0; i < ring.Length; i++)
            {
                Vector2 p = ring[i], q = ring[(i + 1) % ring.Length];
                float wide = (q - p).magnitude;
                Vector3 f = side * p.x + top * p.y, t = side * q.x + top * q.y;
                Mesh.Face(new[] { a + f, b + f, b + t, a + t }, new[] { Uv.Side(0f, 0f, place), Uv.Side(length, 0f, place), Uv.Side(length, wide, place), Uv.Side(0f, wide, place) }, Out(p, q, side, top));
            }
            End(a, -way, side, top, ring);
            End(b, way, side, top, ring);
        }

        private static Vector3 Out(Vector2 p, Vector2 q, Vector3 side, Vector3 top) => side * (q.y - p.y) - top * (q.x - p.x);

        // An end of a straight part: its outline as a fan, facing out along it.
        private void End(Vector3 at, Vector3 facing, Vector3 side, Vector3 top, Vector2[] ring)
        {
            int first = Mesh.Count;
            foreach (Vector2 p in ring)
                Mesh.Vertex(at + side * p.x + top * p.y, facing, Uv.End(p.x, p.y));
            bool flip = Vector3.Dot(Vector3.Cross(side, top), facing) < 0f;
            for (int i = 1; i + 1 < ring.Length; i++)
                Mesh.Triangle(first, first + (flip ? i + 1 : i), first + (flip ? i : i + 1));
        }

        // A cross-section going round it with its outside on the right, from its lower left corner; its upper and lower edges cut when chamfered.
        private static Vector2[] Section(float wide, float tall, float top, float foot)
        {
            float w = wide * 0.5f, h = tall * 0.5f;
            List<Vector2> ring = new List<Vector2>();
            void Corner(Vector2 one, Vector2 two, float cut)
            {
                ring.Add(one);
                if (cut > 0f)
                    ring.Add(two);
            }
            Corner(new Vector2(-w, -h + foot), new Vector2(-w + foot, -h), foot);
            Corner(new Vector2(w - foot, -h), new Vector2(w, -h + foot), foot);
            Corner(new Vector2(w, h - top), new Vector2(w - top, h), top);
            Corner(new Vector2(-w + top, h), new Vector2(-w, h - top), top);
            return ring.ToArray();
        }
    }
}
