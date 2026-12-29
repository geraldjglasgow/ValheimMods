using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The outline of an opening or a leaf that is not square: round, arched, or with its corners cut. A bulging line of
    /// points, counterclockwise with x to the right and y up, from which <see cref="OutlineWork"/> joins rims and saws
    /// boards.
    /// </summary>
    public sealed class Outline
    {
        private readonly List<Vector2> points = new List<Vector2>();

        private Outline(IEnumerable<Vector2> line)
        {
            foreach (Vector2 p in line)
            {
                if (points.Count == 0 || ((points[points.Count - 1] - p).sqrMagnitude > 1e-6f && (points[0] - p).sqrMagnitude > 1e-6f))
                    points.Add(p);
            }
        }

        public int Count => points.Count;

        /// <summary>A corner; numbers past the last go round again.</summary>
        public Vector2 this[int i] => points[(i + points.Count) % points.Count];

        /// <summary>A circle of flat sides, one of them level at its foot.</summary>
        public static Outline Round(float radius, int sides, Vector2 middle = default)
        {
            List<Vector2> line = new List<Vector2>();
            for (int i = 0; i < sides; i++)
            {
                float a = 2f * Mathf.PI * (i + 0.5f) / sides - Mathf.PI * 0.5f;
                line.Add(middle + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius);
            }
            return new Outline(line);
        }

        /// <summary>Upright sides from the foot to where the arch springs, then a half ellipse to the top. Its last side is the foot.</summary>
        public static Outline Arch(float half, float foot, float spring, float top, int steps)
        {
            List<Vector2> line = new List<Vector2> { new Vector2(half, foot) };
            for (int i = 0; i <= steps; i++)
            {
                float a = Mathf.PI * i / steps;
                line.Add(new Vector2(Mathf.Cos(a) * half, spring + Mathf.Sin(a) * (top - spring)));
            }
            line.Add(new Vector2(-half, foot));
            return new Outline(line);
        }

        /// <summary>The right half of an arch, as one leaf of two fills it: from this x to its upright side.</summary>
        public static Outline Quarter(float half, float from, float foot, float spring, float top, int steps)
        {
            List<Vector2> line = new List<Vector2> { new Vector2(half, foot) };
            for (int i = 0; i < steps; i++)
            {
                float a = Mathf.PI * 0.5f * i / steps;
                line.Add(new Vector2(Mathf.Cos(a) * half, spring + Mathf.Sin(a) * (top - spring)));
            }
            line.Add(new Vector2(from, top));
            line.Add(new Vector2(from, foot));
            return new Outline(line);
        }

        /// <summary>A rectangle with its four corners cut off, so wide and so high: a hexagon where the cuts meet halfway up.</summary>
        public static Outline Cut(float half, float foot, float head, float wide, float high) => new Outline(new[]
        {
            new Vector2(half - wide, foot), new Vector2(half, foot + high), new Vector2(half, head - high), new Vector2(half - wide, head),
            new Vector2(wide - half, head), new Vector2(-half, head - high), new Vector2(-half, foot + high), new Vector2(wide - half, foot),
        });

        /// <summary>The way out across the side from this corner to the next.</summary>
        public Vector2 Out(int side)
        {
            Vector2 way = (this[side + 1] - this[side]).normalized;
            return new Vector2(way.y, -way.x);
        }

        /// <summary>The same outline moved in by this much on every side.</summary>
        public Outline Inset(float by)
        {
            List<Vector2> line = new List<Vector2>();
            for (int i = 0; i < Count; i++)
            {
                Vector2 before = Out(i - 1), after = Out(i);
                line.Add(this[i] - (before + after) * (by / (1f + Vector2.Dot(before, after))));
            }
            return new Outline(line);
        }

        /// <summary>The whole outline moved.</summary>
        public Outline Moved(float x, float y) => new Outline(points.ConvertAll(p => p + new Vector2(x, y)));

        /// <summary>Its sides as saw cuts: a board sawn by them ends on the outline.</summary>
        public Saw[] Saws()
        {
            Saw[] saws = new Saw[Count];
            for (int i = 0; i < Count; i++)
                saws[i] = new Saw(this[i].x, this[i].y, Out(i));
            return saws;
        }

        /// <summary>The smallest and largest corner.</summary>
        public (Vector2 Min, Vector2 Max) Bounds()
        {
            Vector2 min = this[0], max = this[0];
            foreach (Vector2 p in points)
                (min, max) = (Vector2.Min(min, p), Vector2.Max(max, p));
            return (min, max);
        }

        /// <summary>How high its upper (or lower) line is at this x; beyond its ends, the height of the end.</summary>
        public float At(float x, bool upper)
        {
            (Vector2 min, Vector2 max) = Bounds();
            float at = Mathf.Clamp(x, min.x + 1e-4f, max.x - 1e-4f), found = upper ? float.MinValue : float.MaxValue;
            for (int i = 0; i < Count; i++)
            {
                Vector2 a = this[i], b = this[i + 1];
                if (Mathf.Min(a.x, b.x) > at || Mathf.Max(a.x, b.x) < at || Mathf.Abs(a.x - b.x) < 1e-6f)
                    continue;
                float y = Mathf.Lerp(a.y, b.y, (at - a.x) / (b.x - a.x));
                found = upper ? Mathf.Max(found, y) : Mathf.Min(found, y);
            }
            return found;
        }
    }
}
