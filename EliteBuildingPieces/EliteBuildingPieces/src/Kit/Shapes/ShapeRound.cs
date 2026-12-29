using System;
using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// A shape's round work: logs, ropes, bars and antlers swept along a path (<see cref="Sweep"/>), bowls, barrels and
    /// wheels turned round an axis (<see cref="Lathe"/>), and the game's own meshes borrowed whole (<see cref="Borrow"/>).
    /// </summary>
    public sealed partial class Shape
    {
        /// <summary>A log from a to b in its bark, both ends sawn, narrowing from ra to rb.</summary>
        public void Log(Vector3 a, Vector3 b, float ra, float rb, Swatch bark, int sides = 9)
        {
            Sweep(new[] { a, b }, t => Mathf.Lerp(ra, rb, t), bark, sides);
            Vector3 way = (b - a).normalized;
            Disc(Facing(a, way * -1f), ra, bark.End, sides);
            Disc(Facing(b, way), rb, bark.End, sides);
        }

        private static Frame Facing(Vector3 at, Vector3 way)
        {
            Frame f = Frame.Between(at, at + way, new Vector3(0f, 0f, 1f));
            return new Frame(at, f.X, f.Y, f.Z);
        }

        /// <summary>A flat disc facing up the frame's y, the swatch laid whole across it (a sawn end, a lid).</summary>
        public void Disc(Frame at, float radius, Swatch swatch, int sides = 9)
        {
            List<Vector3> corners = new List<Vector3>();
            List<Vector2> map = new List<Vector2>();
            Vector2 size = new Vector2(radius * 2f, radius * 2f);
            for (int i = 0; i < sides; i++)
            {
                Vector2 r = Ring(i, sides) * radius;
                corners.Add(at.Point(new Vector3(r.x, 0f, r.y)));
                Vector2 share = new Vector2((r.x + radius) / size.x, (r.y + radius) / size.y);
                map.Add(swatch.At(share.x * size.x, share.y * size.y, size, Vector2.zero));
            }
            Part(swatch.Look).Polygon(corners, map, at.Y);
        }

        /// <summary>
        /// A round length along a path: a rope, a bar, a branch, a ring (closed: the last point joins the first). Its radius
        /// is asked for along it (0 at the start, 1 at the end); its ends are open unless it narrows to nothing.
        /// </summary>
        public void Sweep(IReadOnlyList<Vector3> path, Func<float, float> radius, Swatch swatch, int sides = 8, bool closed = false)
        {
            int rings = closed ? path.Count + 1 : path.Count;
            float[] run = new float[rings];
            for (int i = 1; i < rings; i++)
                run[i] = run[i - 1] + Vector3.Distance(path[i - 1], path[i % path.Count]);
            float length = run[rings - 1], thick = radius(0.5f);
            Vector2 place = swatch.Place(length, 0f, Random);
            MeshPart part = Part(swatch.Look);
            int first = part.Points.Count;
            Vector3 x = default;
            for (int i = 0; i < rings; i++)
            {
                x = Side(path, i, closed, x, out Vector3 y);
                float share = run[i] / Mathf.Max(length, 0.0001f);
                RingOf(part, path[i % path.Count], x, y, radius(share), sides, s => swatch.Round(run[i], s, length, thick, place));
            }
            Skin(part, first, rings, sides);
        }

        // The ring's two ways across the path, carried on from the ring before so the skin does not twist.
        private static Vector3 Side(IReadOnlyList<Vector3> path, int i, bool closed, Vector3 last, out Vector3 y)
        {
            int n = path.Count;
            Vector3 before = path[closed ? (i - 1 + n) % n : Mathf.Max(0, i - 1)], after = path[closed ? (i + 1) % n : Mathf.Min(n - 1, i + 1)];
            Vector3 way = (after - before).normalized;
            Vector3 x = last - way * Vector3.Dot(last, way);
            if (x.sqrMagnitude < 0.01f)
                x = Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f ? new Vector3(0f, 1f, 0f) : new Vector3(1f, 0f, 0f));
            x = x.normalized;
            y = Vector3.Cross(way, x);
            return x;
        }

        private static void RingOf(MeshPart part, Vector3 middle, Vector3 x, Vector3 y, float radius, int sides, Func<float, Vector2> uv)
        {
            for (int s = 0; s <= sides; s++)
            {
                Vector2 r = Ring(s, sides);
                Vector3 out_ = x * r.x + y * r.y;
                part.Vertex(middle + out_ * radius, out_, uv((float)s / sides));
            }
        }

        private static void Skin(MeshPart part, int first, int rings, int sides)
        {
            for (int i = 0; i + 1 < rings; i++)
            {
                for (int s = 0; s < sides; s++)
                {
                    int a = first + i * (sides + 1) + s, b = a + 1, c = a + sides + 1, d = c + 1;
                    part.Triangle(a, b, d);
                    part.Triangle(a, d, c);
                }
            }
        }

        private static Vector2 Ring(int i, int sides)
        {
            float a = i * 2f * Mathf.PI / sides;
            return new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        }

        /// <summary>
        /// Turned round the frame's y: the profile gives radius (x) and height (y) from one end to the other, drawn on
        /// the side the profile's left hand points to (bottom to top: outside; top to bottom: inside, as in a bowl).
        /// </summary>
        public void Lathe(Frame at, IReadOnlyList<Vector2> profile, Swatch swatch, int sides = 12)
        {
            MeshPart part = Part(swatch.Look);
            float run = 0f, whole = 0f, wide = 0f;
            for (int i = 0; i + 1 < profile.Count; i++)
                (whole, wide) = (whole + Vector2.Distance(profile[i], profile[i + 1]), Mathf.Max(wide, profile[i].x, profile[i + 1].x));
            Vector2 place = swatch.Place(whole, 0f, Random);
            for (int i = 0; i + 1 < profile.Count; i++)
            {
                Vector2 a = profile[i], b = profile[i + 1], way = (b - a).normalized;
                float next = run + Vector2.Distance(a, b);
                int first = part.Points.Count;
                Turned(part, at, a, way, sides, s => swatch.Round(run, s, whole, wide, place));
                Turned(part, at, b, way, sides, s => swatch.Round(next, s, whole, wide, place));
                Skin(part, first, 2, sides);
                run = next;
            }
        }

        private static void Turned(MeshPart part, Frame at, Vector2 point, Vector2 way, int sides, Func<float, Vector2> uv)
        {
            for (int s = 0; s <= sides; s++)
            {
                Vector2 r = Ring(s, sides);
                Vector3 normal = new Vector3(r.x * way.y, -way.x, r.y * way.y);
                part.Vertex(at.Point(new Vector3(r.x * point.x, point.y, r.y * point.x)), at.Way(normal), uv((float)s / sides));
            }
        }

        /// <summary>
        /// The game's own mesh, laid at the frame (its own origin there) and stretched: from a prefab's child
        /// ("New/High"), in the material it wears, or in another look over the same texture coordinates (the game makes
        /// its crystal wall that way from a stone block). False when the game no longer has it; the piece goes on without.
        /// </summary>
        public bool Borrow(string prefab, string child, Frame at, Vector3 scale, Look look = null)
        {
            IReadOnlyList<GameMesh> meshes = GameMeshes.Find(prefab, child);
            bool mirrored = Mirrors(scale);
            foreach (GameMesh mesh in meshes)
            {
                MeshPart part = Part(look ?? mesh.Look);
                int first = part.Points.Count;
                for (int i = 0; i < mesh.Points.Length; i++)
                    part.Vertex(at.Point(Vector3.Scale(mesh.Points[i], scale)), at.Way(Unscale(mesh.Normals[i], scale)), mesh.Uvs[i]);
                for (int i = 0; i + 2 < mesh.Triangles.Length; i += 3)
                    part.Kept(first + mesh.Triangles[i], first + mesh.Triangles[i + 1], first + mesh.Triangles[i + 2], mirrored);
            }
            return meshes.Count > 0;
        }

        private static bool Mirrors(Vector3 scale) => scale.x * scale.y * scale.z < 0f;

        private static Vector3 Unscale(Vector3 normal, Vector3 scale) =>
            new Vector3(normal.x / scale.x, normal.y / scale.y, normal.z / scale.z);
    }
}

