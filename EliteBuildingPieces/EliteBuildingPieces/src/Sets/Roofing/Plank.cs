using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>A cut across a board: where its lower and its upper edge lie in the piece's upright plane, half its thickness, and how far along the board it is.</summary>
    public readonly struct PlankRib
    {
        public PlankRib(Vector2 low, Vector2 high, float half, float along)
        {
            (Low, High, Half, Along) = (low, high, half, along);
        }

        public Vector2 Low { get; }
        public Vector2 High { get; }
        public float Half { get; }
        public float Along { get; }
    }

    /// <summary>
    /// A thick board standing in the piece's upright plane (x and y), sawn along any line: from cut to cut its faces and edges
    /// run on, bent where the line bends. Its edges are chamfered; a carved one has a raised border along both edges, on both faces.
    /// </summary>
    public sealed class Plank
    {
        private const float Chamfer = 0.014f, Border = 0.05f, Deep = 0.013f, Whole = 0.2f;

        private readonly Shape shape;
        private readonly Swatch swatch;
        private readonly float middle;

        // The section round the board: which edge a point is measured from (0 the lower, 1 the upper), how far in, how much below the face.
        private readonly (int Edge, float In, float Under)[] section;

        /// <summary>Its middle so far behind the piece's plane (z).</summary>
        public Plank(Shape shape, Swatch swatch, float middle, bool carved)
        {
            (this.shape, this.swatch, this.middle) = (shape, swatch, middle);
            section = carved
                ? new[] { (0, 0f, Chamfer), (0, Chamfer, 0f), (0, Border, 0f), (0, Border + Deep, Deep), (1, Border + Deep, Deep), (1, Border, 0f), (1, Chamfer, 0f), (1, 0f, Chamfer) }
                : new[] { (0, 0f, Chamfer), (0, Chamfer, 0f), (1, Chamfer, 0f), (1, 0f, Chamfer) };
        }

        /// <summary>Lays the board along its cuts; its two ends are closed where asked.</summary>
        public void Lay(IReadOnlyList<PlankRib> ribs, bool closeStart, bool closeEnd)
        {
            float length = ribs[ribs.Count - 1].Along - ribs[0].Along, girth = 1f;
            Vector2 place = swatch.Place(length, girth, shape.Random), size = new Vector2(length, girth);
            for (int side = 0; side < 2; side++)
            {
                float way = side * 2f - 1f;
                for (int i = 0; i + 1 < section.Length; i++)
                    Strip(ribs, r => On(r, i, way), r => On(r, i + 1, way), r => new Vector3(0f, 0f, way), (r, over) => swatch.At(r.Along - ribs[0].Along, over + 0.45f * side, size, place));
            }
            int last = section.Length - 1;
            Strip(ribs, r => On(r, 0, -1f), r => On(r, 0, 1f), r => (Vector3)(r.Low - r.High), (r, over) => swatch.At(r.Along - ribs[0].Along, 0.9f + r.Half + over, size, place));
            Strip(ribs, r => On(r, last, 1f), r => On(r, last, -1f), r => (Vector3)(r.High - r.Low), (r, over) => swatch.At(r.Along - ribs[0].Along, 0.9f + r.Half - over, size, place));
            if (closeStart)
                End(ribs[0], ribs[1]);
            if (closeEnd)
                End(ribs[ribs.Count - 1], ribs[ribs.Count - 2]);
        }

        private Vector3 On(PlankRib rib, int i, float way)
        {
            (int edge, float inward, float under) = section[i];
            Vector2 across = rib.High - rib.Low;
            float wide = across.magnitude, share = Mathf.Min(1f, wide / Whole);
            Vector2 at = edge == 0 ? rib.Low + across / wide * (inward * share) : rib.High - across / wide * (inward * share);
            return new Vector3(at.x, at.y, middle + way * (rib.Half - under * share));
        }

        // One long side between two lines along the board, its normals turning with the bend.
        private void Strip(IReadOnlyList<PlankRib> ribs, Func<PlankRib, Vector3> a, Func<PlankRib, Vector3> b, Func<PlankRib, Vector3> outward, Func<PlankRib, float, Vector2> uv)
        {
            MeshPart part = shape.Part(swatch.Look);
            int before = -1;
            for (int i = 0; i < ribs.Count; i++)
            {
                PlankRib from = ribs[Mathf.Max(i - 1, 0)], to = ribs[Mathf.Min(i + 1, ribs.Count - 1)], rib = ribs[i];
                Vector3 pa = a(rib), pb = b(rib), along = (a(to) - a(from)).normalized + (b(to) - b(from)).normalized;
                Vector3 normal = Vector3.Cross(along, pb - pa).normalized;
                if (Vector3.Dot(normal, outward(rib)) < 0f)
                    normal *= -1f;
                int first = part.Vertex(pa, normal, uv(rib, Over(rib, pa)));
                part.Vertex(pb, normal, uv(rib, Over(rib, pb)));
                if (before >= 0)
                {
                    part.Triangle(before, before + 1, first + 1);
                    part.Triangle(before, first + 1, first);
                }
                before = first;
            }
        }

        private Vector3 Middle(PlankRib rib)
        {
            Vector2 at = (rib.Low + rib.High) * 0.5f;
            return new Vector3(at.x, at.y, middle);
        }

        // How far a point is from the lower edge.
        private static float Over(PlankRib rib, Vector3 at) => Vector2.Dot(new Vector2(at.x, at.y) - rib.Low, (rib.High - rib.Low).normalized);

        private void End(PlankRib rib, PlankRib next)
        {
            Vector3 across = (Vector3)(rib.High - rib.Low), normal = Vector3.Cross(across, new Vector3(0f, 0f, 1f)).normalized;
            if (Vector3.Dot(normal, Middle(rib) - Middle(next)) < 0f)
                normal *= -1f;
            Vector2 size = new Vector2(across.magnitude, rib.Half * 2f);
            Swatch end = swatch.End;
            for (int i = 0; i + 1 < section.Length; i++)
            {
                List<Vector3> corners = new List<Vector3> { On(rib, i, -1f), On(rib, i + 1, -1f), On(rib, i + 1, 1f), On(rib, i, 1f) };
                shape.Part(end.Look).Polygon(corners, corners.ConvertAll(c => end.At(Over(rib, c), c.z - middle + rib.Half, size, Vector2.zero)), normal);
            }
        }
    }
}
