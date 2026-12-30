using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Carving
{
    /// <summary>
    /// One ribbon of a carved pattern as a line in the pattern's own plane, in metres: x across the pattern, y along it.
    /// Open (it is cut off where it ends) or a loop. Made from corners with rounded turns (<see cref="Rounded"/>), as a
    /// circle or an egg (<see cref="Ring"/>) or straight (<see cref="Line"/>): only its bends have points, so straight runs
    /// cost nothing.
    /// </summary>
    public sealed class Strand
    {
        private readonly float[] runs;

        public Strand(IEnumerable<Vector2> points, bool closed, float wide = 1f)
        {
            (Points, Closed, Wide) = (points.ToArray(), closed, wide);
            runs = new float[Points.Count + 1];
            for (int i = 1; i <= Points.Count; i++)
                runs[i] = runs[i - 1] + (i < Points.Count || closed ? Vector2.Distance(Points[i - 1], Points[i % Points.Count]) : 0f);
        }

        public IReadOnlyList<Vector2> Points { get; }

        public bool Closed { get; }

        /// <summary>How wide it is, as a share of the <see cref="Ribbon"/> it is cut as.</summary>
        public float Wide { get; }

        /// <summary>For a body that swells and tapers: its share of that width, from its start (0) to its end (1); null for one width all along.</summary>
        public Func<float, float> Swell { get; set; }

        /// <summary>Its width so far along it.</summary>
        public float WideAt(float run) => Swell == null ? Wide : Wide * Swell(run / Length);

        public float Length => runs[Points.Count];

        /// <summary>How many straight lengths it has.</summary>
        public int Spans => Closed ? Points.Count : Points.Count - 1;

        /// <summary>How far along it a point is.</summary>
        public float Run(int point) => runs[point];

        public Vector2 From(int span) => Points[span];
        public Vector2 To(int span) => Points[(span + 1) % Points.Count];
        public Vector2 Way(int span) => (To(span) - From(span)).normalized;

        /// <summary>A straight ribbon: a border.</summary>
        public static Strand Line(Vector2 a, Vector2 b, float wide = 1f) => new Strand(new[] { a, b }, false, wide);

        /// <summary>A circle, or an egg standing along x and y.</summary>
        public static Strand Ring(Vector2 middle, float halfX, float halfY, int sides, float wide = 1f) =>
            new Strand(Enumerable.Range(0, sides).Select(i =>
            {
                float a = (i + 0.5f) * 2f * Mathf.PI / sides;
                return middle + new Vector2(Mathf.Cos(a) * halfX, Mathf.Sin(a) * halfY);
            }), true, wide);

        /// <summary>
        /// A line through these corners, each turned in an arc of this radius (smaller where there is no room for it), one
        /// straight length for each so many degrees of a turn.
        /// </summary>
        public static Strand Rounded(IReadOnlyList<Vector2> corners, float radius, bool closed, float step = 24f, float wide = 1f)
        {
            List<Vector2> line = new List<Vector2>();
            int n = corners.Count;
            for (int i = 0; i < n; i++)
            {
                if (!closed && (i == 0 || i == n - 1))
                    line.Add(corners[i]);
                else
                    Turn(line, corners[(i + n - 1) % n], corners[i], corners[(i + 1) % n], radius, step);
            }
            return new Strand(line, closed, wide);
        }

        private static void Turn(List<Vector2> line, Vector2 before, Vector2 corner, Vector2 after, float radius, float step)
        {
            Vector2 back = (before - corner).normalized, on = (after - corner).normalized;
            float bend = Mathf.PI - Mathf.Acos(Mathf.Clamp(Vector2.Dot(back, on), -1f, 1f));
            if (bend < 0.02f)
                return;
            float room = Mathf.Min(Vector2.Distance(before, corner), Vector2.Distance(corner, after)) * 0.5f;
            float leg = Mathf.Min(radius * Mathf.Tan(bend * 0.5f), room), turned = leg / Mathf.Tan(bend * 0.5f);
            Vector2 middle = corner + (back + on).normalized * (turned / Mathf.Cos(bend * 0.5f)), a = corner + back * leg - middle, b = corner + on * leg - middle;
            // An odd number: the middle of a turn is a straight length, where a pattern can be cut off square.
            int parts = Mathf.Max(0, Mathf.RoundToInt((bend * Mathf.Rad2Deg / step - 1f) * 0.5f)) * 2 + 1;
            for (int i = 0; i <= parts; i++)
            {
                float t = bend * i / parts;
                line.Add(middle + (a * Mathf.Sin(bend - t) + b * Mathf.Sin(t)) / Mathf.Sin(bend));
            }
        }

        /// <summary>The part of an open line that always goes up y, between two heights: cut off square across the pattern.</summary>
        public Strand Between(float from, float to)
        {
            List<Vector2> line = new List<Vector2>();
            for (int i = 0; i < Spans; i++)
            {
                Vector2 a = From(i), b = To(i);
                if (b.y <= from || a.y >= to)
                    continue;
                if (line.Count == 0)
                    line.Add(a.y < from ? At(a, b, from) : a);
                line.Add(b.y > to ? At(a, b, to) : b);
            }
            return new Strand(line, false, Wide);
        }

        private static Vector2 At(Vector2 a, Vector2 b, float y) => Vector2.Lerp(a, b, (y - a.y) / (b.y - a.y));
    }
}
