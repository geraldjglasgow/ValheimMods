using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>A corner of a face on a roof's side: its place, the way it faces and its place in the texture.</summary>
    public readonly struct RoofPoint
    {
        public RoofPoint(Vector3 at, Vector3 normal, Vector2 uv)
        {
            (At, Normal, Uv) = (at, normal, uv);
        }

        public Vector3 At { get; }
        public Vector3 Normal { get; }
        public Vector2 Uv { get; }

        public static RoofPoint Between(RoofPoint a, RoofPoint b, float share) =>
            new RoofPoint(a.At + (b.At - a.At) * share, a.Normal + (b.Normal - a.Normal) * share, a.Uv + (b.Uv - a.Uv) * share);
    }

    /// <summary>
    /// One flat side of a roof piece, on which its boards and shingles are laid: x across the roof, y up the slope from the
    /// side's middle, z out of it from the line of the snap points. A ridge, a hip and a valley are two such sides, each
    /// cut off by the upright plane between them, so whatever is laid on both meets there without a gap.
    /// </summary>
    public sealed class RoofPlane
    {
        // So near the cut everything lies between the beam below and the cap or the board above it.
        private const float Hidden = 0.1f;

        private readonly Vector3 cutAt, cutOff;
        private readonly bool cut;

        public RoofPlane(Shape shape, Frame at, float length)
        {
            (Shape, At, Length) = (shape, at, length);
        }

        /// <summary>One cut off at a plane given in the piece's own frame: a point of it, and the way to what goes.</summary>
        public RoofPlane(Shape shape, Frame at, float length, Vector3 cutAt, Vector3 cutOff) : this(shape, at, length)
        {
            Vector3 from = cutAt - at.Origin;
            this.cutAt = new Vector3(Vector3.Dot(from, at.X), Vector3.Dot(from, at.Y), Vector3.Dot(from, at.Z));
            this.cutOff = new Vector3(Vector3.Dot(cutOff, at.X), Vector3.Dot(cutOff, at.Y), Vector3.Dot(cutOff, at.Z)).normalized;
            cut = true;
        }

        public Shape Shape { get; }
        public Frame At { get; }

        /// <summary>How long it is up the slope; its foot and its head from the middle.</summary>
        public float Length { get; }
        public float Low => Length * -0.5f;
        public float High => Length * 0.5f;

        /// <summary>
        /// Its length over a straight slope's that climbs as high: a steeper side over a cut corner has the same rows, closer
        /// together, so they run on round the house at one height.
        /// </summary>
        public float Share { get; set; } = 1f;

        /// <summary>How far to the right (+x) its covering goes: past the piece's side under a hip's eave.</summary>
        public float Reach { get; set; } = 1f;

        /// <summary>
        /// How far faces are kept apart that would lie in one plane at the piece's sides and ends, where they flicker: the
        /// covering's sides lie this much inside the deck's, the timbers' ends this much beyond it.
        /// </summary>
        public float Hair { get; set; }

        /// <summary>Its left and right sides are the piece's own, where the next piece goes on; else the cut ends them.</summary>
        public bool LeftSide { get; set; } = true;
        public bool RightSide { get; set; } = true;

        /// <summary>It ends in a ridge: the covering runs up to the cut instead of under the next tile's lap.</summary>
        public bool Peak { get; set; }

        /// <summary>Where the covering's face at the left (-1) or right (1) side lies.</summary>
        public float Side(float way) => way * (1f - Hair);

        /// <summary>A flat face, the swatch's grain along the way given, at a random place in it.</summary>
        public void Face(Swatch swatch, Vector3 normal, Vector3 along, params Vector3[] corners)
        {
            Vector3 n = normal.normalized, u = (along - n * Vector3.Dot(along, n)).normalized, v = Vector3.Cross(n, u);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = -min;
            foreach (Vector3 c in corners)
            {
                Vector2 p = new Vector2(Vector3.Dot(c, u), Vector3.Dot(c, v));
                (min, max) = (Vector2.Min(min, p), Vector2.Max(max, p));
            }
            Vector2 size = max - min, place = swatch.Place(size.x, size.y, Shape.Random);
            Face(swatch.Look, n, c => swatch.At(Vector3.Dot(c, u) - min.x, Vector3.Dot(c, v) - min.y, size, place), corners);
        }

        /// <summary>A flat face, each corner's place in the texture asked for.</summary>
        public void Face(Look look, Vector3 normal, Func<Vector3, Vector2> uv, params Vector3[] corners) =>
            Lay(look, Array.ConvertAll(corners, c => new RoofPoint(c, normal, uv(c))));

        /// <summary>A strip between two rows of corners as long as each other, for bent faces.</summary>
        public void Strip(Look look, IReadOnlyList<RoofPoint> a, IReadOnlyList<RoofPoint> b)
        {
            MeshPart part = Shape.Part(look);
            Dictionary<int, int> laid = new Dictionary<int, int>();
            int Corner(int i) => laid.TryGetValue(i, out int made) ? made : laid[i] = Vertex(part, i < a.Count ? a[i] : b[i - a.Count]);
            for (int i = 0; i + 1 < a.Count; i++)
            {
                if (cut && (Off(a[i]) > 0f || Off(a[i + 1]) > 0f || Off(b[i]) > 0f || Off(b[i + 1]) > 0f))
                {
                    Lay(look, new[] { a[i], a[i + 1], b[i + 1], b[i] });
                    continue;
                }
                part.Triangle(Corner(i), Corner(i + 1), Corner(a.Count + i + 1));
                part.Triangle(Corner(i), Corner(a.Count + i + 1), Corner(a.Count + i));
            }
        }

        /// <summary>A worked block of the game's rough stone, given on this side of the roof.</summary>
        public void Lay(Hewn block)
        {
            block.Map(At.Point);
            if (cut)
                block.Cut(At.Point(cutAt), At.Way(cutOff));
            block.Lay(Shape);
        }

        private void Lay(Look look, IReadOnlyList<RoofPoint> corners)
        {
            IReadOnlyList<RoofPoint> kept = cut ? Clip(corners) : corners;
            if (kept.Count < 3 || (cut && Buried(kept)))
                return;
            MeshPart part = Shape.Part(look);
            int first = part.Points.Count;
            foreach (RoofPoint point in kept)
                Vertex(part, point);
            for (int i = 1; i + 1 < kept.Count; i++)
                part.Triangle(first, first + i, first + i + 1);
        }

        private int Vertex(MeshPart part, RoofPoint point) => part.Vertex(At.Point(point.At), At.Way(point.Normal), point.Uv);

        /// <summary>The point lies on this side of the roof, not beyond the cut.</summary>
        public bool Holds(Vector3 point) => !cut || Vector3.Dot(point - cutAt, cutOff) <= 0f;

        private float Off(RoofPoint point) => Vector3.Dot(point.At - cutAt, cutOff);


        private bool Buried(IReadOnlyList<RoofPoint> corners)
        {
            foreach (RoofPoint corner in corners)
            {
                if (Off(corner) < -Hidden)
                    return false;
            }
            return true;
        }

        private List<RoofPoint> Clip(IReadOnlyList<RoofPoint> corners)
        {
            const float tiny = 1e-4f;
            List<RoofPoint> kept = new List<RoofPoint>();
            for (int i = 0; i < corners.Count; i++)
            {
                RoofPoint a = corners[i], b = corners[(i + 1) % corners.Count];
                float da = Off(a), db = Off(b);
                if (da <= tiny)
                    kept.Add(a);
                if ((da > tiny && db < -tiny) || (da < -tiny && db > tiny))
                    kept.Add(RoofPoint.Between(a, b, da / (da - db)));
            }
            return kept;
        }
    }
}
