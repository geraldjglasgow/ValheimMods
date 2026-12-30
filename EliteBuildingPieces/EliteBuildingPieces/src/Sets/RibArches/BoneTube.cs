using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>One cut through a bone: its middle, its two half widths across the way it runs (in x and y, and in z).</summary>
    public readonly struct BoneRing
    {
        public BoneRing(Vector3 middle, Vector3 across, float wide, float deep, float? cutX = null, float? cutZ = null)
        {
            (Middle, Across, Wide, Deep, CutX, CutZ) = (middle, across, wide, deep, cutX, cutZ);
        }

        public Vector3 Middle { get; }

        /// <summary>The way across the bone that is not z (or x, for a bone that runs along z); of length 1.</summary>
        public Vector3 Across { get; }

        public float Wide { get; }
        public float Deep { get; }

        /// <summary>An end that is cut off at this x, or this z, whatever way the bone runs: it meets the next piece.</summary>
        public float? CutX { get; }
        public float? CutZ { get; }
    }

    /// <summary>
    /// A bone as rings along it: chunky and knobbly, a little uneven, its cut flat at the sides so it reads as bone and
    /// not as a pipe, and the same from both sides. Its skin takes the bone's picture once round and along its length.
    /// </summary>
    public static class BoneTube
    {
        // A flattened, roundish cut: how far out each of its corners is, the same left and right of the arch's plane.
        private static readonly Vector2[] Plain =
        {
            new Vector2(1f, 0f), new Vector2(0.82f, 0.68f), new Vector2(0.3f, 1f), new Vector2(-0.34f, 0.96f),
            new Vector2(-0.86f, 0.62f), new Vector2(-1.04f, 0f), new Vector2(-0.86f, -0.62f), new Vector2(-0.34f, -0.96f),
            new Vector2(0.3f, -1f), new Vector2(0.82f, -0.68f),
        };

        /// <summary>Lays the bone, its ends closed. The second way of the cut is z unless the bone runs along z; its cut is roundish unless given.</summary>
        public static void Lay(Shape s, IReadOnlyList<BoneRing> rings, Swatch swatch, Vector3? second = null, Vector2[] cut = null)
        {
            Vector3 deep = second ?? Vector3.forward;
            cut = cut ?? Plain;
            float[] run = Run(rings);
            Vector2 size = new Vector2(run[rings.Count - 1], 1f), place = swatch.Place(size.x, 0f, s.Random);
            Vector3[][] corners = new Vector3[rings.Count][];
            for (int i = 0; i < rings.Count; i++)
                corners[i] = Corners(rings, i, deep, cut);
            MeshPart part = s.Part(swatch.Look);
            // Round the bone the picture goes there and back, so it has no seam and both sides look alike.
            Skin(part, rings, corners, (i, side) => swatch.At(run[i], Mathf.Min(side, 1f - side) * 2f * Mathf.PI * rings[i].Wide, size, place));
            Cap(part, corners[0], cut, -1f, rings, swatch);
            Cap(part, corners[rings.Count - 1], cut, 1f, rings, swatch);
        }

        private static float[] Run(IReadOnlyList<BoneRing> rings)
        {
            float[] run = new float[rings.Count];
            for (int i = 1; i < rings.Count; i++)
                run[i] = run[i - 1] + Vector3.Distance(rings[i - 1].Middle, rings[i].Middle);
            return run;
        }

        private static Vector3 Way(IReadOnlyList<BoneRing> rings, int i) =>
            (rings[Math.Min(rings.Count - 1, i + 1)].Middle - rings[Math.Max(0, i - 1)].Middle).normalized;

        // A ring's corners; a cut end slides each of them along the bone until it lies in the cut.
        private static Vector3[] Corners(IReadOnlyList<BoneRing> rings, int i, Vector3 deep, Vector2[] cut)
        {
            BoneRing ring = rings[i];
            Vector3 way = Way(rings, i);
            Vector3[] corners = new Vector3[cut.Length];
            for (int k = 0; k < cut.Length; k++)
            {
                Vector3 at = ring.Middle + ring.Across * (cut[k].x * ring.Wide) + deep * (cut[k].y * ring.Deep);
                if (ring.CutX is float x)
                    at += way * ((x - at.x) / way.x);
                if (ring.CutZ is float z)
                    at += way * ((z - at.z) / way.z);
                corners[k] = at;
            }
            return corners;
        }

        private static void Skin(MeshPart part, IReadOnlyList<BoneRing> rings, Vector3[][] corners, Func<int, float, Vector2> uv)
        {
            int first = part.Points.Count, sides = corners[0].Length, row = sides + 1;
            for (int i = 0; i < corners.Length; i++)
            {
                for (int k = 0; k <= sides; k++)
                {
                    Vector3 at = corners[i][k % sides];
                    part.Vertex(at, Normal(corners, rings, i, k % sides), uv(i, (float)k / sides));
                }
            }
            for (int i = 0; i + 1 < corners.Length; i++)
            {
                for (int k = 0; k < sides; k++)
                {
                    int a = first + i * row + k, b = a + 1, c = a + row, d = c + 1;
                    part.Triangle(a, b, d);
                    part.Triangle(a, d, c);
                }
            }
        }

        // Smooth along and round: the two ways over the surface, turned to point out of the ring.
        private static Vector3 Normal(Vector3[][] corners, IReadOnlyList<BoneRing> rings, int i, int k)
        {
            int sides = corners[i].Length;
            Vector3 along = corners[Math.Min(corners.Length - 1, i + 1)][k] - corners[Math.Max(0, i - 1)][k];
            Vector3 round = corners[i][(k + 1) % sides] - corners[i][(k + sides - 1) % sides];
            Vector3 normal = Vector3.Cross(round, along).normalized;
            return Vector3.Dot(normal, corners[i][k] - rings[i].Middle) < 0f ? -normal : normal;
        }

        private static void Cap(MeshPart part, Vector3[] corners, Vector2[] cut, float end, IReadOnlyList<BoneRing> rings, Swatch swatch)
        {
            BoneRing ring = rings[end < 0f ? 0 : rings.Count - 1];
            Vector3 way = end < 0f ? -Way(rings, 0) : Way(rings, rings.Count - 1);
            if (ring.CutX.HasValue)
                way = new Vector3(Mathf.Sign(way.x), 0f, 0f);
            if (ring.CutZ.HasValue)
                way = new Vector3(0f, 0f, Mathf.Sign(way.z));
            Vector2 size = new Vector2(ring.Wide * 2f, ring.Deep * 2f);
            List<Vector2> map = new List<Vector2>();
            for (int k = 0; k < cut.Length; k++)
                map.Add(swatch.At((cut[k].x + 1f) * ring.Wide, (cut[k].y + 1f) * ring.Deep, size, Vector2.zero));
            part.Polygon(corners, map, way);
        }
    }
}
