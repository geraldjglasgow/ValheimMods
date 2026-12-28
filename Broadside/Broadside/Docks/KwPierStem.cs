using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A round stem along a path, for the later docks (<see cref="KwPierPen"/>'s round counterpart to <see cref="KwPierRope"/>): its
    /// radius its own at every point, its rings carried along without twisting and sharing their vertices, a log's bark (or a
    /// pole's) once round it; and the paths it is drawn along: a strand wound round an axis. Plain geometry.
    /// </summary>
    public static class KwPierStem
    {
        // Texels a strip holds, in metres, and a little spare: a longer stem's bark is stretched along it.
        private const float Longest = 11.4f;

        /// <summary>A stem along the path, its radius asked for each point; its ends closed on the end grain when asked.</summary>
        public static void Draw(KwPierPen pen, IReadOnlyList<Vector3> path, Func<int, float> radius, int sides, bool closed)
        {
            float length = 0f;
            for (int i = 1; i < path.Count; i++)
                length += Vector3.Distance(path[i - 1], path[i]);
            Vector3 place = pen.Uv.Pole(Mathf.Min(length, Longest));
            float squeeze = Mathf.Min(1f, Longest / Mathf.Max(length, 0.01f)), along = 0f;
            Vector3 normal = Square(Way(path, 0));
            int first = pen.Mesh.Count;
            for (int i = 0; i < path.Count; i++)
            {
                Vector3 way = Way(path, i);
                normal = (normal - way * Vector3.Dot(normal, way)).normalized;
                along += i > 0 ? Vector3.Distance(path[i - 1], path[i]) * squeeze : 0f;
                Ring(pen, path[i], normal, Vector3.Cross(way, normal), radius(i), along, sides, place);
            }
            Stitch(pen.Mesh, first, path.Count, sides);
            if (!closed)
                return;
            Cap(pen, first, path[0], -Way(path, 0), sides, radius(0));
            Cap(pen, first + (path.Count - 1) * (sides + 1), path[path.Count - 1], Way(path, path.Count - 1), sides, radius(path.Count - 1));
        }

        /// <summary>A strand wound round an axis from a to b: so far off it, starting at an angle and turning so far (radians), a point every step.</summary>
        public static List<Vector3> Wound(Vector3 a, Vector3 b, float off, float start, float turn, float step, Func<float, float>? spread = null)
        {
            Vector3 way = (b - a).normalized, x = Square(way), y = Vector3.Cross(way, x);
            int count = Mathf.Max(2, Mathf.CeilToInt(Vector3.Distance(a, b) / step) + 1);
            List<Vector3> path = new List<Vector3>(count);
            for (int i = 0; i < count; i++)
            {
                float t = i / (count - 1f), angle = start + turn * t, r = off + (spread != null ? spread(t) : 0f);
                path.Add(Vector3.Lerp(a, b, t) + (x * Mathf.Cos(angle) + y * Mathf.Sin(angle)) * r);
            }
            return path;
        }

        private static void Ring(KwPierPen pen, Vector3 at, Vector3 n, Vector3 b, float radius, float along, int sides, Vector3 place)
        {
            for (int j = 0; j <= sides; j++)
            {
                float angle = j * 2f * Mathf.PI / sides;
                Vector3 side = n * Mathf.Cos(angle) + b * Mathf.Sin(angle);
                pen.Mesh.Vertex(at + side * radius, side, pen.Uv.Round((float)j / sides, along, place));
            }
        }

        // Rings run round from n to b with the way along them n x b, so the same winding faces out everywhere.
        private static void Stitch(KwPierMesh mesh, int first, int rings, int sides)
        {
            int per = sides + 1;
            for (int i = 0; i + 1 < rings; i++)
            {
                for (int j = 0; j < sides; j++)
                {
                    int a = first + i * per + j, b = a + per;
                    mesh.Triangle(a, a + 1, b + 1);
                    mesh.Triangle(a, b + 1, b);
                }
            }
        }

        // An end closed: its last ring's points again, on the end grain.
        private static void Cap(KwPierPen pen, int ring, Vector3 at, Vector3 facing, int sides, float radius)
        {
            List<Vector3> rim = pen.Mesh.Raw().Points.GetRange(ring, sides);
            int first = pen.Mesh.Count;
            for (int j = 0; j < sides; j++)
            {
                float angle = j * 2f * Mathf.PI / sides;
                pen.Mesh.Vertex(rim[j] - pen.Mesh.Offset, facing, pen.Uv.End(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius));
            }
            bool flip = Vector3.Dot(Vector3.Cross(rim[1] - rim[0], rim[2] - rim[0]), facing) < 0f;
            for (int j = 1; j + 1 < sides; j++)
                pen.Mesh.Triangle(first, first + (flip ? j + 1 : j), first + (flip ? j : j + 1));
        }

        private static Vector3 Way(IReadOnlyList<Vector3> path, int i)
        {
            Vector3 before = i > 0 ? (path[i] - path[i - 1]).normalized : Vector3.zero, after = i + 1 < path.Count ? (path[i + 1] - path[i]).normalized : Vector3.zero;
            return (before + after).normalized;
        }

        private static Vector3 Square(Vector3 way) => Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
    }
}
