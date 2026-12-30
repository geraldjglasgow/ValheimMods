using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.TurfHouses
{
    /// <summary>
    /// The corner of a turf house, a metre square: flat sods piled up, their edges rounded, between strips of turf at the walls'
    /// heights. Alike from all four sides, so it is as well a wall's end or a pillar.
    /// </summary>
    public static class TurfCorner
    {
        private const float Round = 0.07f;

        public static void Whole(Shape s) => Build(s, 2f);
        public static void HalfHigh(Shape s) => Build(s, 1f);

        private static void Build(Shape s, float high)
        {
            float foot = high * -0.5f;
            Band(s, Turf.Earth, Ring(s, foot, SodFace.Root, 0f), Ring(s, foot - SodFace.Hang + 0.008f, 0.03f, 0f));
            for (float y = foot; y < foot + high - 0.01f; y += SodFace.Course)
                Course(s, y);
            Lid(s, foot + high);
            for (int i = 0; i < 4; i++)
            {
                Vector3 side = Frame.Identity.TurnY(90f * i).Z;
                Turf.Tuft(s, new Vector3(0f, foot + high - 0.03f, 0f) + side * 0.4f + new Vector3(side.z, 0f, side.x) * s.Vary(-0.25f, 0.25f), side * 0.25f, s.Vary(0.34f, 0.46f), s.Vary(0.26f, 0.42f));
            }
            s.Collider(Frame.Identity, new Vector3(1f, high, 1f));
            foreach (float x in new[] { 0.5f, -0.5f })
            {
                CastleStone.Snaps(s, "top", x, -foot);
                CastleStone.Snaps(s, "bottom", x, foot);
            }
        }

        // Two flat sods, the grass on each its upper edge, and the strip, its fringe hanging over.
        private static void Course(Shape s, float y)
        {
            // The ledge falls a little steeper than a wall's, so where the two run into each other they are not one plane.
            const float strip = SodFace.StripOut, fall = SodFace.Fall + 0.006f;
            float split = s.Vary(0.16f, 0.24f);
            Vector3[] a = Ring(s, y - SodFace.Hang, s.Vary(0.025f, 0.055f), 0.014f), b = Lifted(a, split + SodFace.Hang - 0.02f), c = Ring(s, y + split, 0.004f, 0f), d = Ring(s, y + split + 0.012f, s.Vary(0.025f, 0.055f), 0.014f), e = Lifted(d, SodFace.Sods - split + 0.03f);
            Band(s, Turf.Earth, a, b);
            Band(s, Turf.Grass, b, c);
            Band(s, Turf.Earth, c, d);
            Band(s, Turf.Earth, d, e);
            Vector3[] edge = Ring(s, y + SodFace.Course - fall, strip - 0.01f, 0f), fringe = Ring(s, y + SodFace.Course - fall - 0.055f, strip, 0.016f, 0.035f);
            Band(s, Turf.Earth, Ring(s, y + SodFace.Sods - 0.02f, SodFace.Root, 0f), fringe);
            Band(s, Turf.Grass, fringe, edge);
            Band(s, Turf.Grass, edge, Ring(s, y + SodFace.Course, SodFace.Root, 0f));
        }

        // Twelve points round the square at a height, so far outside it and a little uneven.
        private static Vector3[] Ring(Shape s, float y, float outward, float uneven, float ragged = 0.008f)
        {
            Vector3[] ring = new Vector3[12];
            float half = 0.5f + outward;
            for (int i = 0; i < ring.Length; i++)
            {
                Frame side = Frame.Identity.TurnY(90f * (i / 3));
                float along = (i % 3 - 1) * (half - Round);
                ring[i] = side.Point(new Vector3(along, y + (uneven > 0f ? s.Vary(-ragged, ragged) : 0f), half + s.Vary(-uneven, uneven)));
            }
            return ring;
        }

        private static Vector3[] Lifted(Vector3[] ring, float by) => System.Array.ConvertAll(ring, p => new Vector3(p.x, p.y + by, p.z));

        // The strip between two rings, soft round the corners.
        private static void Band(Shape s, Swatch look, Vector3[] low, Vector3[] high)
        {
            MeshPart part = s.Part(look.Look);
            int first = part.Points.Count, count = low.Length;
            for (int i = 0; i <= count; i++)
            {
                int on = i % count, before = (on + count - 1) % count, after = (on + 1) % count;
                Vector3 normal = Vector3.Cross(low[after] - low[before], high[on] - low[on]).normalized;
                float along = i / 3f;
                part.Vertex(low[on], normal, look.At(low[on].y, along, Vector2.one, Vector2.zero));
                part.Vertex(high[on], normal, look.At(low[on].y + Vector3.Distance(low[on], high[on]), along, Vector2.one, Vector2.zero));
            }
            for (int i = 0; i < count; i++)
            {
                int k = first + i * 2;
                part.Triangle(k, k + 1, k + 3);
                part.Triangle(k, k + 3, k + 2);
            }
        }

        private static void Lid(Shape s, float y)
        {
            List<Vector3> rim = new List<Vector3>(Ring(s, y, SodFace.Root, 0f));
            MeshPart part = s.Part(Turf.Grass.Look);
            int middle = part.Vertex(new Vector3(0f, y + 0.03f, 0f), new Vector3(0f, 1f, 0f), Vector2.zero), first = part.Points.Count;
            foreach (Vector3 p in rim)
                part.Vertex(p, new Vector3(p.x * 0.12f, 1f, p.z * 0.12f), Turf.Grass.At(p.z, p.x, Vector2.one, Vector2.zero));
            for (int i = 0; i < rim.Count; i++)
                part.Triangle(middle, first + i, first + (i + 1) % rim.Count);
            List<Vector3> foot = rim.ConvertAll(p => new Vector3(p.x, -p.y, p.z));
            s.Part(Turf.Earth.Look).Polygon(foot, foot.ConvertAll(p => Turf.Earth.At(p.z, p.x, Vector2.one, Vector2.zero)), new Vector3(0f, -1f, 0f));
        }
    }
}
