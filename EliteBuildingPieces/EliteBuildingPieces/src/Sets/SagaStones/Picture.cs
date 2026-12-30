using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using UnityEngine;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// One flat shape of a picture, in metres: its outline in order round it (either way), how far its top stands out of the
    /// cut back ground, and how wide the slope along its edges is. A slit is no relief but the opposite: a thin patch of the
    /// ground's own colour on the top of a figure of that height, which looks cut into it (an eye, a gap between two legs).
    /// </summary>
    public sealed class Outline
    {
        public Outline(IEnumerable<Vector2> points, float up, float edge, bool slit)
        {
            (Points, Up, Edge, Slit) = (points.ToArray(), up, edge, slit);
        }

        public IReadOnlyList<Vector2> Points { get; }
        public float Up { get; }
        public float Edge { get; }
        public bool Slit { get; }
    }

    /// <summary>
    /// Ribbons woven over and under each other in a picture: how wide they are, how far they stand out, where the origin of
    /// their knot lies in the picture, by how many degrees it is turned left, and how long the band is that they are sawn off to at
    /// both ends (0: they end in the picture).
    /// </summary>
    public sealed class Weave
    {
        public Weave(Knot knot, float wide, float up, Vector2 at, float turn, float length)
        {
            (Knot, Wide, Up, At, Turn, Length) = (knot, wide, up, at, turn, length);
        }

        public Knot Knot { get; }
        public float Wide { get; }
        public float Up { get; }
        public Vector2 At { get; }
        public float Turn { get; }
        public float Length { get; }
    }

    /// <summary>
    /// A picture as a table of flat outlines, one over the other by their height, as on the picture stones of Gotland. Its
    /// numbers are centimetres: x to the right from the middle, y up from the foot. Outlines that overlap need different
    /// heights, or their tops lie in one plane and flicker. Whole figures are pictures too, put into others
    /// (<see cref="Put"/>) smaller, turned or mirrored. Cut into stone by <see cref="Relief"/>.
    /// </summary>
    public sealed class Picture
    {
        private const float Cm = 0.01f, Edge = 1.3f;
        private readonly List<Outline> outlines = new List<Outline>();
        private readonly List<Weave> weaves = new List<Weave>();

        public IReadOnlyList<Outline> Outlines => outlines;
        public IReadOnlyList<Weave> Weaves => weaves;

        /// <summary>A raised figure, its top this far out of the ground.</summary>
        public Picture Raise(float up, params float[] outline) => Add(Points(outline), up, Edge, false);

        /// <summary>A slit in the top of a figure that stands this far out.</summary>
        public Picture Slit(float on, params float[] outline) => Add(Points(outline), on, 0f, true);

        /// <summary>A stroke through these points, as wide all along: a spear, a rope.</summary>
        public Picture Line(float up, float wide, params float[] way) => Taper(up, wide, wide, way);

        /// <summary>A stroke through these points that grows or shrinks from one width to another: a tail, a horn.</summary>
        public Picture Taper(float up, float from, float to, params float[] way) =>
            Add(Stroked(Points(way), from, to), up, Mathf.Min(Edge, Mathf.Max(from, to) * 0.28f), false);

        /// <summary>A slit drawn as a stroke.</summary>
        public Picture SlitLine(float on, float wide, params float[] way) => Add(Stroked(Points(way), wide, wide), on, 0f, true);

        /// <summary>A round one: a shield, a boss.</summary>
        public Picture Disc(float up, float x, float y, float radius, int sides = 12) => Add(Round(x, y, radius, sides), up, Mathf.Min(Edge, radius * 0.3f), false);

        /// <summary>A round slit: an eye.</summary>
        public Picture Eye(float on, float x, float y, float radius, int sides = 6) => Add(Round(x, y, radius, sides), on, 0f, true);

        /// <summary>
        /// Ribbons that go over and under each other, their knot in centimetres too, its origin at x and y, turned left by degrees.
        /// A pattern that goes on in the next block runs along its own y a little past both ends of this length, where it is sawn off.
        /// </summary>
        public Picture Woven(float up, float wide, float x, float y, float turn, float length, IEnumerable<Strand> strands)
        {
            Knot knot = new Knot(strands.Select(s => new Strand(s.Points.Select(p => p * Cm), s.Closed, s.Wide) { Swell = s.Swell }).ToArray());
            weaves.Add(new Weave(knot, wide * Cm, up * Cm, new Vector2(x, y) * Cm, turn, length * Cm));
            return this;
        }

        /// <summary>
        /// Another picture's outlines in this one: its foot at x and y, so many times its size, turned left by degrees, mirrored
        /// first, everything raised by so much more. Heights and edges keep their size.
        /// </summary>
        public Picture Put(Picture other, float x, float y, float size = 1f, float turn = 0f, bool mirrored = false, float up = 0f)
        {
            float a = turn * Mathf.Deg2Rad, c = Mathf.Cos(a) * size, s = Mathf.Sin(a) * size;
            Vector2 At(Vector2 p)
            {
                float across = mirrored ? -p.x : p.x;
                return new Vector2(x * Cm + across * c - p.y * s, y * Cm + across * s + p.y * c);
            }
            foreach (Outline o in other.outlines)
                outlines.Add(new Outline(o.Points.Select(At), o.Up + up * Cm, o.Edge * Mathf.Min(1f, size), o.Slit));
            return this;
        }

        /// <summary>
        /// Another picture on top of a figure that stands this far out, a line cut round it: on stone of its own colour it would
        /// not be seen in the shade. Its outlines run counter-clockwise.
        /// </summary>
        public Picture Inlay(float on, Picture other, float x, float y, float size = 1f, float turn = 0f)
        {
            const float line = 1.6f;
            Picture laid = new Picture().Put(other, x, y, size, turn);
            foreach (Outline o in laid.outlines.Where(o => !o.Slit))
                outlines.Add(new Outline(Inset.Of(o.Points, -line * Cm), on * Cm, 0f, true));
            outlines.AddRange(laid.outlines);
            return this;
        }

        private Picture Add(IEnumerable<Vector2> points, float up, float edge, bool slit)
        {
            outlines.Add(new Outline(points.Select(p => p * Cm), up * Cm, edge * Cm, slit));
            return this;
        }

        private static Vector2[] Points(float[] at) => Enumerable.Range(0, at.Length / 2).Select(i => new Vector2(at[i * 2], at[i * 2 + 1])).ToArray();

        private static IEnumerable<Vector2> Round(float x, float y, float radius, int sides) => Enumerable.Range(0, sides).Select(i =>
        {
            float a = (i + 0.5f) * 2f * Mathf.PI / sides;
            return new Vector2(x + Mathf.Cos(a) * radius, y + Mathf.Sin(a) * radius);
        });

        // Up its left side and back down its right one, mitred where it bends.
        private static IEnumerable<Vector2> Stroked(Vector2[] way, float from, float to)
        {
            float length = 0f, run = 0f;
            for (int i = 1; i < way.Length; i++)
                length += Vector2.Distance(way[i - 1], way[i]);
            List<Vector2> left = new List<Vector2>(), right = new List<Vector2>();
            for (int i = 0; i < way.Length; i++)
            {
                run += i > 0 ? Vector2.Distance(way[i - 1], way[i]) : 0f;
                Vector2 side = Side(way, i) * (Mathf.Lerp(from, to, run / length) * 0.5f);
                left.Add(way[i] + side);
                right.Insert(0, way[i] - side);
            }
            return left.Concat(right);
        }

        private static Vector2 Side(Vector2[] way, int i)
        {
            Vector2 before = Left(way[Mathf.Max(i - 1, 0)], way[Mathf.Max(i, 1)]), after = Left(way[Mathf.Min(i, way.Length - 2)], way[Mathf.Min(i + 1, way.Length - 1)]);
            return (before + after) / Mathf.Max(0.5f, 1f + Vector2.Dot(before, after));
        }

        private static Vector2 Left(Vector2 a, Vector2 b) => new Vector2(a.y - b.y, b.x - a.x).normalized;
    }
}
