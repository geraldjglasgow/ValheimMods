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

        private readonly List<(Vector3 At, Vector3 Off)> cuts = new List<(Vector3, Vector3)>();
        private float? reach, back;

        public RoofPlane(Shape shape, Frame at, float length)
        {
            (Shape, At, Length) = (shape, at, length);
        }

        /// <summary>One cut off at a plane: see <see cref="Cut"/>.</summary>
        public RoofPlane(Shape shape, Frame at, float length, Vector3 cutAt, Vector3 cutOff) : this(shape, at, length) => Cut(cutAt, cutOff);

        /// <summary>Cuts it off at a plane given in the piece's own frame: a point of it, and the way to what goes.</summary>
        public RoofPlane Cut(Vector3 at, Vector3 off)
        {
            Vector3 from = at - At.Origin;
            cuts.Add((new Vector3(Vector3.Dot(from, At.X), Vector3.Dot(from, At.Y), Vector3.Dot(from, At.Z)),
                new Vector3(Vector3.Dot(off, At.X), Vector3.Dot(off, At.Y), Vector3.Dot(off, At.Z)).normalized));
            return this;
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

        /// <summary>Half its width: the piece's sides lie so far to the left and the right.</summary>
        public float Half { get; set; } = 1f;

        /// <summary>How far to the right (+x) and to the left its covering goes: past the piece's side under a hip's eave.</summary>
        public float Reach { get => reach ?? Half; set => reach = value; }
        public float Back { get => back ?? Half; set => back = value; }

        /// <summary>
        /// How far faces are kept apart that would lie in one plane at the piece's sides and ends, where they flicker: the
        /// covering's sides lie this much inside the deck's, the timbers' ends this much beyond it.
        /// </summary>
        public float Hair { get; set; }

        /// <summary>How much further inside its covering's sides lie: an eave's, not to share the plane of those that lap over it.</summary>
        public float Sunk { get; set; }

        /// <summary>Its left and right sides are the piece's own, where the next piece goes on; else the cut ends them.</summary>
        public bool LeftSide { get; set; } = true;
        public bool RightSide { get; set; } = true;

        /// <summary>It ends in a ridge: the covering runs up to the cut instead of under the next tile's lap.</summary>
        public bool Peak { get; set; }

        /// <summary>The covering alone, no boards or timbers under it: where nobody can see them.</summary>
        public bool Bare { get; set; }

        /// <summary>How far up from its middle the beam across lies that carries it; a side that ends in a ridge has none.</summary>
        public float Purlin { get; set; }

        /// <summary>Where the covering's face at the left (-1) or right (1) side lies.</summary>
        public float Side(float way) => way * (Half - Hair - Sunk);

        /// <summary>How wide each of a row is that fills the side evenly, when each is to be about so wide.</summary>
        public float Even(float about) => Half * 2f / Mathf.Floor(Half * 2f / about + 0.5f);

        /// <summary>The middle of the first of them, from the left.</summary>
        public float First(float wide) => (Mathf.Round(Half * 2f / wide) - 1f) * -0.5f * wide;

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
                if (cuts.Exists(c => Off(c, a[i].At) > 0f || Off(c, a[i + 1].At) > 0f || Off(c, b[i].At) > 0f || Off(c, b[i + 1].At) > 0f))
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
            foreach ((Vector3 at, Vector3 off) in cuts)
                block.Cut(At.Point(at), At.Way(off));
            block.Lay(Shape);
        }

        private void Lay(Look look, IReadOnlyList<RoofPoint> corners)
        {
            IReadOnlyList<RoofPoint> kept = corners;
            foreach ((Vector3, Vector3) cut in cuts)
                kept = Clip(kept, cut);
            if (kept.Count < 3 || cuts.Exists(cut => Buried(kept, cut)))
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
        public bool Holds(Vector3 point) => cuts.TrueForAll(cut => Off(cut, point) <= 0f);

        private static float Off((Vector3 At, Vector3 Off) cut, Vector3 point) => Vector3.Dot(point - cut.At, cut.Off);

        private static bool Buried(IReadOnlyList<RoofPoint> corners, (Vector3, Vector3) cut)
        {
            foreach (RoofPoint corner in corners)
            {
                if (Off(cut, corner.At) < -Hidden)
                    return false;
            }
            return true;
        }

        private static List<RoofPoint> Clip(IReadOnlyList<RoofPoint> corners, (Vector3, Vector3) cut)
        {
            const float tiny = 1e-4f;
            List<RoofPoint> kept = new List<RoofPoint>();
            for (int i = 0; i < corners.Count; i++)
            {
                RoofPoint a = corners[i], b = corners[(i + 1) % corners.Count];
                float da = Off(cut, a.At), db = Off(cut, b.At);
                if (da <= tiny)
                    kept.Add(a);
                if ((da > tiny && db < -tiny) || (da < -tiny && db > tiny))
                    kept.Add(RoofPoint.Between(a, b, da / (da - db)));
            }
            return kept;
        }
    }
}
