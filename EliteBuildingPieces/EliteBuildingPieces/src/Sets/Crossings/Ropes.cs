using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// Rope: the cart's own hauling rope, laid along a path as a round twisted length (<see cref="Lay"/>), wound round a
    /// timber (<see cref="Wind"/>) or knotted (<see cref="Knot"/>). The cart draws it as a flat ribbon with a bump map that
    /// fakes the roundness across it, so only the middle strip of the texture is used here, where that map is flat; the
    /// strands are turned round the rope by shifting the texture along as it goes round.
    /// </summary>
    public static class Ropes
    {
        public static readonly Look Rope = Look.Of("Cart", "cart_rope");

        // The material repeats its texture four times over; one repeat is this many metres of rope and one turn of the strands.
        private const float Repeats = 4f, RepeatLength = 0.35f, Strip = 0.45f, StripWidth = 0.1f;

        /// <summary>A rope along the points; closed: the last joins the first. Its ends are open (hide them in a timber).</summary>
        public static void Lay(Shape s, IReadOnlyList<Vector3> path, float radius, int sides = 6, bool closed = false) =>
            Lay(s, path, _ => radius, sides, closed);

        /// <summary>The same, its radius asked for along it (0 at the first point, 1 at the last).</summary>
        public static void Lay(Shape s, IReadOnlyList<Vector3> path, Func<float, float> radius, int sides, bool closed = false)
        {
            MeshPart part = s.Part(Rope);
            int count = path.Count, rings = closed ? count + 1 : count, first = part.Points.Count;
            float run = s.Vary(0f, RepeatLength);
            Vector3 x = default;
            for (int i = 0; i < rings; i++)
            {
                if (i > 0)
                    run += Vector3.Distance(path[i - 1], path[i % count]);
                x = Across(path, i, closed, x, out Vector3 y);
                Ring(part, path[i % count], x, y, radius((float)i / (rings - 1)), sides, run);
            }
            Skin(part, first, rings, sides);
        }

        /// <summary>So many turns side by side round the frame's y, their middle at its origin.</summary>
        public static void Wind(Shape s, Frame axis, float around, float radius, int turns)
        {
            const int steps = 8;
            List<Vector3> path = new List<Vector3>();
            for (int i = 0; i <= turns * steps; i++)
            {
                float turn = (float)i / steps, a = turn * 2f * Mathf.PI;
                path.Add(axis.Point(new Vector3(Mathf.Cos(a) * around, (turn - turns * 0.5f) * radius * 1.85f, Mathf.Sin(a) * around)));
            }
            Lay(s, path, radius, 5);
        }

        /// <summary>A thick knot at a point, longest along the way.</summary>
        public static void Knot(Shape s, Vector3 at, Vector3 way, float radius)
        {
            Vector3 half = way.normalized * (radius * 1.5f);
            Lay(s, new[] { at - half, at, at + half }, t => t > 0.25f && t < 0.75f ? radius : radius * 0.35f, 5);
        }

        // The ring's two ways across the path, carried on from the ring before so the rope does not twist by itself.
        private static Vector3 Across(IReadOnlyList<Vector3> path, int i, bool closed, Vector3 last, out Vector3 y)
        {
            int n = path.Count;
            Vector3 before = path[closed ? (i - 1 + n) % n : Mathf.Max(0, i - 1)], after = path[closed ? (i + 1) % n : Mathf.Min(n - 1, i + 1)];
            Vector3 way = (after - before).normalized, x = last - way * Vector3.Dot(last, way);
            if (x.sqrMagnitude < 0.01f)
                x = Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f ? new Vector3(0f, 1f, 0f) : new Vector3(1f, 0f, 0f));
            x = x.normalized;
            y = Vector3.Cross(way, x);
            return x;
        }

        private static void Ring(MeshPart part, Vector3 middle, Vector3 x, Vector3 y, float radius, int sides, float run)
        {
            for (int k = 0; k <= sides; k++)
            {
                float share = (float)k / sides, a = share * 2f * Mathf.PI;
                Vector3 way = x * Mathf.Cos(a) + y * Mathf.Sin(a);
                part.Vertex(middle + way * radius, way, new Vector2((run / RepeatLength + share) / Repeats, Strip + share * StripWidth));
            }
        }

        private static void Skin(MeshPart part, int first, int rings, int sides)
        {
            for (int i = 0; i + 1 < rings; i++)
            {
                for (int k = 0; k < sides; k++)
                {
                    int a = first + i * (sides + 1) + k, c = a + sides + 1;
                    part.Triangle(a, a + 1, c + 1);
                    part.Triangle(a, c + 1, c);
                }
            }
        }
    }
}
