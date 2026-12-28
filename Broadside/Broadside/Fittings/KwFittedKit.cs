using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A fitting's ironwork being drawn over its timber (<see cref="KwFittedLooks"/>): what its tier's metal is made into
    /// and its accent (eitr, embers, silver on bloodgold), in the part's own frame, kit axes, metres. Its rank is the tier's
    /// place in the list (1 Black Forest to 7 Deep North): each design adds to what the rank before it had, so a later
    /// tier's fitting is always the richer. Everything lies on the timber, a few millimetres proud, so nothing that reckons
    /// with a fitting's size changes (the anchor's lead, the steering gear, ladders). All of it is closed solids, drawn from
    /// outside only (<see cref="MeshBuilder.Face"/>), half of what the timber's two-sided faces would take.
    /// </summary>
    public sealed class KwFittedKit
    {
        // A solid's six faces by its corners (0 to 3 the bottom ring, 4 to 7 the top ring over them), each seen from outside.
        private static readonly int[][] Faces =
        {
            new[] { 0, 3, 2, 1 }, new[] { 4, 5, 6, 7 }, new[] { 0, 1, 5, 4 }, new[] { 1, 2, 6, 5 }, new[] { 2, 3, 7, 6 }, new[] { 3, 0, 4, 7 },
        };

        public KwFittedKit(int rank) => Rank = rank;

        public int Rank { get; }
        public MeshBuilder Metal { get; } = new MeshBuilder(Vector3.zero);
        public MeshBuilder Accent { get; } = new MeshBuilder(Vector3.zero);

        /// <summary>A block of metal between two corners, in any order.</summary>
        public void Plate(Vector3 a, Vector3 c) => Block(Metal, a, c);

        /// <summary>A strip of the accent between two corners, in any order.</summary>
        public void Inlay(Vector3 a, Vector3 c) => Block(Accent, a, c);

        /// <summary>A round bar of metal from one point to another.</summary>
        public void Rod(Vector3 from, Vector3 to, float radius, int sides = 8) => Rod(Metal, from, to, radius, radius, sides);

        /// <summary>A nail's or bolt's domed head standing on a face, the way out of it given.</summary>
        public void Stud(Vector3 at, Vector3 way, float radius = 0.011f)
        {
            (Vector3 u, Vector3 v) = Square(way);
            Vector3 top = at + way * (radius * 0.6f);
            for (int i = 0; i < 6; i++)
                Face(Metal, at + Turn(u, v, i, 6) * radius, at + Turn(u, v, i + 1, 6) * radius, top);
        }

        /// <summary>So many heads evenly from one point to another, both ends among them.</summary>
        public void Studs(Vector3 from, Vector3 to, Vector3 way, int count, float radius = 0.011f)
        {
            for (int i = 0; i < count; i++)
                Stud(Vector3.Lerp(from, to, count > 1 ? (float)i / (count - 1) : 0.5f), way, radius);
        }

        /// <summary>A round boss standing on a face: a metal collar, and the accent domed in it.</summary>
        public void Boss(Vector3 at, Vector3 way, float radius)
        {
            Vector3 top = at + way * (radius * 0.3f);
            Rod(at, top, radius, 10);
            Rod(Accent, top, top + way * (radius * 0.4f), radius * 0.72f, radius * 0.35f, 10);
        }

        /// <summary>A block with corners of its own: 0 to 3 its bottom ring, 4 to 7 the ring over them, either way round.</summary>
        public static void Bar(MeshBuilder b, params Vector3[] corners)
        {
            bool mirrored = Vector3.Dot(Vector3.Cross(corners[1] - corners[0], corners[3] - corners[0]), corners[4] - corners[0]) < 0f;
            foreach (int[] face in Faces)
            {
                Vector3 p = corners[face[0]], q = corners[face[1]], r = corners[face[2]], s = corners[face[3]];
                if (mirrored)
                    Face(b, s, r, q, p);
                else
                    Face(b, p, q, r, s);
            }
        }

        /// <summary>A round bar from one point to another, thinning from one radius to the other, its ends closed.</summary>
        public static void Rod(MeshBuilder b, Vector3 from, Vector3 to, float thick, float thin, int sides)
        {
            (Vector3 u, Vector3 v) = Square((to - from).normalized);
            Vector3[] foot = new Vector3[sides], top = new Vector3[sides];
            for (int i = 0; i < sides; i++)
            {
                Vector3 p = Turn(u, v, i, sides), q = Turn(u, v, i + 1, sides);
                Face(b, from + p * thick, from + q * thick, to + q * thin, to + p * thin);
                (foot[sides - 1 - i], top[i]) = (from + p * thick, to + p * thin);
            }
            Face(b, foot);
            Face(b, top);
        }

        /// <summary>A ring round an axis: its radius to the middle of its bar, the bar's own.</summary>
        public static void Ring(MeshBuilder b, Vector3 centre, Vector3 axis, float radius, float bar, int around, int sides)
        {
            (Vector3 u, Vector3 v) = Square(axis);
            Vector3 On(int i, int j)
            {
                float a = j * 2f * Mathf.PI / sides;
                return centre + Turn(u, v, i, around) * (radius + bar * Mathf.Cos(a)) + axis * (bar * Mathf.Sin(a));
            }
            for (int i = 0; i < around; i++)
            {
                for (int j = 0; j < sides; j++)
                    Face(b, On(i, j), On(i + 1, j), On(i + 1, j + 1), On(i, j + 1));
            }
        }

        /// <summary>
        /// A flat hoop of sixteen stretches round the x axis, between two radii and two places along it, its corners where
        /// the captain's wheel's rim has its own (<see cref="KwWheelShapes"/>).
        /// </summary>
        public static void Hoop(MeshBuilder b, float inner, float outer, float x0, float x1)
        {
            const int stretches = 16;
            (float low, float high) = (Mathf.Min(x0, x1), Mathf.Max(x0, x1));
            for (int i = 0; i < stretches; i++)
            {
                float a = i * 2f * Mathf.PI / stretches, c = (i + 1) * 2f * Mathf.PI / stretches;
                Face(b, Round(a, inner, high), Round(a, outer, high), Round(c, outer, high), Round(c, inner, high));
                Face(b, Round(c, inner, low), Round(c, outer, low), Round(a, outer, low), Round(a, inner, low));
                Face(b, Round(a, outer, low), Round(c, outer, low), Round(c, outer, high), Round(a, outer, high));
                Face(b, Round(a, inner, high), Round(c, inner, high), Round(c, inner, low), Round(a, inner, low));
            }
        }

        /// <summary>A point round the x axis: an angle from port (y) toward up (z), a radius, a place along it.</summary>
        public static Vector3 Round(float angle, float radius, float x) => new Vector3(x, radius * Mathf.Cos(angle), radius * Mathf.Sin(angle));

        private static void Block(MeshBuilder b, Vector3 a, Vector3 c)
        {
            Vector3 lo = Vector3.Min(a, c), hi = Vector3.Max(a, c);
            Bar(b, lo, new Vector3(hi.x, lo.y, lo.z), new Vector3(hi.x, hi.y, lo.z), new Vector3(lo.x, hi.y, lo.z),
                new Vector3(lo.x, lo.y, hi.z), new Vector3(hi.x, lo.y, hi.z), hi, new Vector3(lo.x, hi.y, hi.z));
        }

        // One face, its corners anticlockwise seen from outside.
        private static void Face(MeshBuilder b, params Vector3[] corners)
        {
            List<Vector3> points = new List<Vector3>(corners);
            b.Face(points, Solid.Planar(points));
        }

        // Two ways square to a way and to each other, turning from the first to the second about it.
        private static (Vector3 U, Vector3 V) Square(Vector3 way)
        {
            Vector3 u = Vector3.Cross(way, Mathf.Abs(way.z) < 0.9f ? Vector3.forward : Vector3.right).normalized;
            return (u, Vector3.Cross(way, u));
        }

        private static Vector3 Turn(Vector3 u, Vector3 v, int i, int count)
        {
            float a = i * 2f * Mathf.PI / count;
            return u * Mathf.Cos(a) + v * Mathf.Sin(a);
        }
    }
}
