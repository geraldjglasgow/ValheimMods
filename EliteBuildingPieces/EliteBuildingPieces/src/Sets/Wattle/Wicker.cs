using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Wattle
{
    /// <summary>
    /// The round wood of wattle, all in the stakewall's one material so a piece draws once: bent rods in as few corners
    /// as still read as round (a ring of four, shaded smooth), their cut and sharpened ends, and the dark strips inside a weave.
    /// </summary>
    internal static class Wicker
    {
        // Metres of rod one height of the bark stands for, and of its girth one width of it.
        private const float Grain = 2.2f, Girth = 0.75f;
        private const float CutSize = 0.072f;

        // The shadow strips stand this far off the middle: the end of a wall or door met at a corner lies in the middle.
        private const float Aside = 0.006f;

        // Where the stakewall's texture has bark, a sawn end, and the darkest of its bark's cracks.
        private static readonly Rect Bark = Rect.MinMaxRect(0.012f, 0.068f, 0.558f, 0.905f);
        private static readonly Vector2 Shade = new Vector2(0.4883f, 0.4688f);
        private static readonly Vector2 Cut = new Vector2(0.681f, 0.895f);
        private static readonly Vector2 Weathered = new Vector2(0.3f, 0.47f);

        /// <summary>
        /// A rod along a path, its radius at each point, so many sides round. Its ends are open unless capped. An end
        /// given a plane across x is sawn upright there, so rods of two pieces meet flush.
        /// </summary>
        public static void Rod(Shape s, IReadOnlyList<Vector3> path, Func<int, float> radius, int sides, Ends ends)
        {
            MeshPart part = s.Part(Looks.Stake);
            int first = part.Points.Count;
            float length = Length(path), round = Mathf.Min(1f, 2f * Mathf.PI * radius(0) / Girth), run = 0f;
            float high = Mathf.Max(Grain, length);
            Vector2 place = new Vector2(s.Vary(0f, 1f - round), s.Vary(0f, 1f - length / high));
            for (int i = 0; i < path.Count; i++)
            {
                run += i > 0 ? Vector3.Distance(path[i - 1], path[i]) : 0f;
                Ring ring = new Ring(path, i, radius(i), sides, ends.PlaneAt(i, path.Count));
                for (int k = 0; k <= sides; k++)
                    part.Vertex(ring.Point(k), ring.Way(k), BarkAt(place, (float)k / sides * round, run / high));
            }
            Skin(part, first, path.Count, sides);
            if (ends.CapStart)
                Cap(s, new Ring(path, 0, radius(0), sides, ends.PlaneAt(0, path.Count)), (path[0] - path[1]).normalized, ends.StartX);
            int last = path.Count - 1;
            if (ends.CapEnd)
                Cap(s, new Ring(path, last, radius(last), sides, ends.PlaneAt(last, path.Count)), (path[last] - path[last - 1]).normalized, ends.EndX);
        }

        /// <summary>A sharpened end: from a ring of a stake's girth to its tip, each side a cut in pale wood.</summary>
        public static void Point(Shape s, Vector3 shoulder, Vector3 tip, float radius, int sides)
        {
            Ring ring = new Ring(new[] { shoulder, tip }, 0, radius, sides, null);
            MeshPart part = s.Part(Looks.Stake);
            for (int k = 0; k < sides; k++)
            {
                Vector3[] corners = { ring.Point(k), ring.Point(k + 1), tip };
                Vector2[] map = { Cut + ring.Flat(k) * CutSize, Cut + ring.Flat(k + 1) * CutSize, Cut };
                part.Polygon(corners, map, ring.Way(k) + ring.Way(k + 1) + (tip - shoulder).normalized);
            }
        }

        /// <summary>
        /// The shadow between two rows: a thin dark strip in the middle of the weave, seen from both faces, so no slit
        /// shows light through and the rods behind stay in sight.
        /// </summary>
        public static void Chink(Shape s, float left, float right, float foot, float top)
        {
            MeshPart part = s.Part(Looks.Stake);
            int first = part.Points.Count;
            foreach (Vector2 corner in new[] { new Vector2(left, foot), new Vector2(right, foot), new Vector2(right, top), new Vector2(left, top) })
                // Almost one point of the texture, but not quite: with no spread the mesh would get no tangents.
                part.Vertex(new Vector3(corner.x, corner.y, Aside), new Vector3(0f, 0f, -1f), Shade + corner * 0.002f);
            for (int i = 1; i <= 2; i++)
            {
                part.Kept(first, first + i + 1, first + i, false);
                part.Kept(first, first + i + 1, first + i, true);
            }
        }

        private static Vector2 BarkAt(Vector2 place, float around, float along) =>
            new Vector2(Bark.x + (place.x + around) * Bark.width, Bark.y + (place.y + along) * Bark.height);

        private static float Length(IReadOnlyList<Vector3> path)
        {
            float length = 0f;
            for (int i = 1; i < path.Count; i++)
                length += Vector3.Distance(path[i - 1], path[i]);
            return length;
        }

        private static void Skin(MeshPart part, int first, int rings, int sides)
        {
            for (int i = 0; i + 1 < rings; i++)
            {
                for (int k = 0; k < sides; k++)
                {
                    int a = first + i * (sides + 1) + k, b = a + 1, c = a + sides + 1, d = c + 1;
                    part.Triangle(a, b, d);
                    part.Triangle(a, d, c);
                }
            }
        }

        // A sawn end: pale where a rod was cut off in the open, the colour of its bark where it is sawn flush at a piece's
        // side, or a corner would show a bright stripe of them.
        private static void Cap(Shape s, Ring ring, Vector3 way, float? flush)
        {
            Vector2 heart = flush.HasValue ? Weathered : Cut;
            float size = flush.HasValue ? CutSize * 0.6f : CutSize;
            Vector3[] corners = new Vector3[ring.Sides];
            Vector2[] map = new Vector2[ring.Sides];
            for (int k = 0; k < ring.Sides; k++)
            {
                corners[k] = ring.Point(k);
                map[k] = heart + ring.Flat(k) * size;
            }
            s.Part(Looks.Stake).Polygon(corners, map, way);
        }
    }

    /// <summary>Which ends of a rod are closed, and the planes across x its ends are sawn to (null: square to the rod).</summary>
    internal struct Ends
    {
        public bool CapStart, CapEnd;
        public float? StartX, EndX;

        public static Ends Open => default;
        public static Ends Both => new Ends { CapStart = true, CapEnd = true };

        public float? PlaneAt(int i, int count) => i == 0 ? StartX : i == count - 1 ? EndX : null;
    }

    /// <summary>One ring of a rod: square to the path, its corners up, down, front and back, where the rod runs level.</summary>
    internal readonly struct Ring
    {
        private readonly Vector3 middle, along, side, up;
        private readonly float radius;
        private readonly float? plane;

        public Ring(IReadOnlyList<Vector3> path, int i, float radius, int sides, float? plane)
        {
            Vector3 way = (path[Mathf.Min(path.Count - 1, i + 1)] - path[Mathf.Max(0, i - 1)]).normalized;
            Vector3 toward = Mathf.Abs(way.y) < 0.8f ? new Vector3(0f, 1f, 0f) : new Vector3(1f, 0f, 0f);
            side = Vector3.Cross(way, toward).normalized;
            up = Vector3.Cross(side, way);
            (middle, along, this.radius, Sides, this.plane) = (path[i], way, radius, sides, plane);
        }

        public int Sides { get; }

        public Vector2 Flat(int k)
        {
            float a = k * 2f * Mathf.PI / Sides;
            return new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        }

        public Vector3 Way(int k) => side * Flat(k).x + up * Flat(k).y;

        public Vector3 Point(int k)
        {
            Vector3 point = middle + Way(k) * radius;
            return plane.HasValue && Mathf.Abs(along.x) > 0.1f ? point + along * ((plane.Value - point.x) / along.x) : point;
        }
    }
}
