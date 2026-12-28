using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Draws a ship decoration's parts in one look into a <see cref="MeshBuilder"/>, in kit axes (x forward, y left, z up;
    /// metres): bevelled blocks and beams, thin plates, sheets of cloth and pictures. Every face of a solid is drawn once,
    /// outward (the kit's own solids draw both sides), so a decorated ship costs half as much; cloth is drawn on both. Each
    /// face lies on its look's texture with the grain along the part (<see cref="KwDecoSwatch"/>). Round parts are
    /// <see cref="KwDecoRound"/>'s. No engine calls but plain vector arithmetic, so the shapes are checked offline.
    /// </summary>
    public sealed class KwDecoPen
    {
        private static readonly int[] Signs = { -1, 1 };
        private readonly MeshBuilder mesh;
        private readonly KwDecoSwatch swatch;
        private int faces;

        public KwDecoPen(MeshBuilder mesh, KwDecoLook look) => (this.mesh, swatch) = (mesh, KwDecoSwatch.Of(look));

        /// <summary>One face, its corners anticlockwise seen from outside, its grain along a way.</summary>
        public void Face(List<Vector3> ring, Vector3 grain)
        {
            Vector3 normal = Normal(ring);
            if (ring.Count < 3 || normal.sqrMagnitude < 1e-14f)
                return;
            normal = normal.normalized;
            Vector3 along = grain - normal * Vector3.Dot(grain, normal);
            along = along.sqrMagnitude > 1e-8f ? along.normalized : (ring[1] - ring[0]).normalized;
            Vector3 across = Vector3.Cross(normal, along);
            List<Vector2> flat = ring.ConvertAll(p => new Vector2(Vector3.Dot(p, along), Vector3.Dot(p, across)));
            Vector2 low = flat[0], high = flat[0];
            foreach (Vector2 p in flat)
                (low, high) = (Vector2.Min(low, p), Vector2.Max(high, p));
            int seed = faces++;
            mesh.Face(ring, flat.ConvertAll(p => swatch.Map(p - low, high - low, seed)));
        }

        /// <summary>The same turned to look away from a point inside the solid.</summary>
        public void Out(List<Vector3> ring, Vector3 inside, Vector3 grain)
        {
            Vector3 middle = Vector3.zero;
            foreach (Vector3 p in ring)
                middle += p / ring.Count;
            if (Vector3.Dot(Normal(ring), middle - inside) < 0f)
                ring.Reverse();
            Face(ring, grain);
        }

        // Newell's normal, right for any flat ring, long as its area.
        private static Vector3 Normal(List<Vector3> ring)
        {
            Vector3 n = Vector3.zero;
            for (int i = 0; i < ring.Count; i++)
                n += Vector3.Cross(ring[i] - ring[0], ring[(i + 1) % ring.Count] - ring[0]);
            return n;
        }

        /// <summary>An upright box between two corners, its edges cut off by a bevel.</summary>
        public void Box(Vector3 min, Vector3 max, float bevel = 0.008f)
        {
            Vector3 half = (max - min) / 2f;
            Block((min + max) / 2f, new Vector3(half.x, 0f, 0f), new Vector3(0f, half.y, 0f), new Vector3(0f, 0f, half.z), bevel);
        }

        /// <summary>A beam from a to c, so wide (across the way "up" gives) and so high.</summary>
        public void Beam(Vector3 a, Vector3 c, float width, float height, Vector3 up, float bevel = 0.006f)
        {
            Vector3 way = (c - a).normalized, side = Vector3.Cross(up, way).normalized;
            Block((a + c) / 2f, (c - a) / 2f, side * (width / 2f), Vector3.Cross(way, side) * (height / 2f), bevel);
        }

        /// <summary>A box about its middle along three half ways square to one another, its grain along the longest.</summary>
        public void Block(Vector3 middle, Vector3 x, Vector3 y, Vector3 z, float bevel)
        {
            Vector3[] half = { x, y, z }, unit = { x.normalized, y.normalized, z.normalized };
            float least = Mathf.Min(x.magnitude, Mathf.Min(y.magnitude, z.magnitude)), cut = Mathf.Min(bevel, least * 0.6f);
            Vector3 grain = x.sqrMagnitude >= y.sqrMagnitude && x.sqrMagnitude >= z.sqrMagnitude ? x : y.sqrMagnitude >= z.sqrMagnitude ? y : z;
            for (int i = 0; i < 3; i++)
            {
                int j = (i + 1) % 3, k = (i + 2) % 3;
                foreach (int s in Signs)
                {
                    Vector3 face = middle + half[i] * s, across = half[j] - unit[j] * cut, up = half[k] - unit[k] * cut;
                    Out(new List<Vector3> { face - across - up, face + across - up, face + across + up, face - across + up }, middle, grain);
                    if (cut > 0.0005f)
                        Edge(middle, half, unit, (j, k, i), s, cut, grain);
                }
            }
            if (cut > 0.0005f)
                Corners(middle, half, unit, cut, grain);
        }

        // The two bevels along one axis (at) on one side of a second (j): each between that side's face and a face of the third (k).
        private void Edge(Vector3 middle, Vector3[] half, Vector3[] unit, (int J, int K, int At) axes, int s, float cut, Vector3 grain)
        {
            (int j, int k, int at) = axes;
            Vector3 run = half[at] - unit[at] * cut;
            foreach (int t in Signs)
            {
                Vector3 a = middle + half[j] * s + (half[k] - unit[k] * cut) * t, b = middle + (half[j] - unit[j] * cut) * s + half[k] * t;
                Out(new List<Vector3> { a - run, a + run, b + run, b - run }, middle, grain);
            }
        }

        private void Corners(Vector3 middle, Vector3[] half, Vector3[] unit, float cut, Vector3 grain)
        {
            for (int i = 0; i < 8; i++)
            {
                int a = (i & 1) == 0 ? -1 : 1, b = (i & 2) == 0 ? -1 : 1, c = (i & 4) == 0 ? -1 : 1;
                Vector3 corner = middle + half[0] * a + half[1] * b + half[2] * c;
                Vector3 x = unit[0] * (cut * a), y = unit[1] * (cut * b), z = unit[2] * (cut * c);
                Out(new List<Vector3> { corner - y - z, corner - x - z, corner - x - y }, middle, grain);
            }
        }

        /// <summary>A flat outline (anticlockwise seen from the way it is thickened) made a plate so thick.</summary>
        public void Plate(List<Vector3> outline, Vector3 thick, Vector3 grain)
        {
            List<Vector3> top = outline.ConvertAll(p => p + thick), under = new List<Vector3>(outline);
            under.Reverse();
            Face(top, grain);
            Face(under, grain);
            for (int i = 0; i < outline.Count; i++)
            {
                int j = (i + 1) % outline.Count;
                Face(new List<Vector3> { outline[i], outline[j], top[j], top[i] }, outline[j] - outline[i]);
            }
        }

        /// <summary>
        /// A sheet of cloth or paper seen from both sides: rows of points, each row as long as the first; the whole sheet wears
        /// the look's part as one picture (a chart, a carpet), its rows up it.
        /// </summary>
        public void Sheet(List<Vector3[]> rows)
        {
            float up = rows.Count - 1f, wide = rows[0].Length - 1f;
            for (int r = 0; r + 1 < rows.Count; r++)
            {
                for (int i = 0; i + 1 < rows[r].Length; i++)
                {
                    List<Vector3> ring = new List<Vector3> { rows[r][i], rows[r][i + 1], rows[r + 1][i + 1], rows[r + 1][i] };
                    List<Vector2> uv = new List<Vector2>
                    {
                        swatch.Picture(i / wide, r / up), swatch.Picture((i + 1) / wide, r / up),
                        swatch.Picture((i + 1) / wide, (r + 1) / up), swatch.Picture(i / wide, (r + 1) / up),
                    };
                    mesh.Polygon(ring, uv);
                }
            }
        }

        /// <summary>A face wearing the look's part as a picture through a map of each corner's shares across and up it.</summary>
        public void Picture(List<Vector3> ring, List<Vector2> shares) => mesh.Face(ring, shares.ConvertAll(s => swatch.Picture(s.x, s.y)));
    }
}
