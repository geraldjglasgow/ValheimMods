using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.TurfHouses
{
    /// <summary>
    /// The parts every turf wall is put together from, whatever its outline: its two sides, the flat ends that meet the next
    /// wall's, its grown top and the grass on it. Heights are given from the piece's foot.
    /// </summary>
    public static class TurfBody
    {
        /// <summary>Where the strips end: just inside the piece's own end, in which a roof over it ends too, and past the flat of the wall's.</summary>
        public const float Reach = 0.9985f;

        // How far the ends stay behind the piece's own, how far the turf's edges on them stand out, how the top is crowned, and
        // where the sods end under a slope: inside the turf laid along it.
        private const float Short = 0.003f, Bulge = 0.045f, Crown = 0.03f, Hidden = 0.05f;
        private const float Inner = 0.5f + SodFace.Root, Rim = 0.5f + Sod.Still;

        private static readonly Vector3 up = new Vector3(0f, 1f, 0f);

        /// <summary>The two sides of a wall 2 m wide, the second the first turned half round, cut off by these slopes (from left to right).</summary>
        public static SodFace[] Sides(Shape s, float foot, params (Vector2 From, Vector2 To)[] slopes)
        {
            SodFace[] sides = new SodFace[2];
            for (int i = 0; i < 2; i++)
            {
                float hand = i == 0 ? 1f : -1f;
                List<Saw> cuts = new List<Saw> { new Saw(1f, 0f, new Vector3(1f, 0f, 0f)), new Saw(-1f, 0f, new Vector3(-1f, 0f, 0f)) };
                foreach ((Vector2 from, Vector2 to) in slopes)
                {
                    Vector2 along = (to - from).normalized;
                    Vector3 off = new Vector3(-along.y * hand, along.x, 0f);
                    cuts.Add(new Saw(from.x * hand - off.x * Hidden, from.y - off.y * Hidden, off));
                }
                sides[i] = new SodFace(s, new Frame(new Vector3(0f, foot, 0.5f * hand), new Vector3(hand, 0f, 0f), up, new Vector3(0f, 0f, hand)), cuts.ToArray());
            }
            return sides;
        }

        /// <summary>
        /// A wall's end on the side given: earth, with the edges of the turf that lies in it. Its rim shows from the front as well,
        /// where a groove between two sods runs out.
        /// </summary>
        public static void End(Shape s, float foot, float high, float way)
        {
            SodFace piece = Piece(s, foot);
            float x = way * (1f - Short);
            Outline(piece, x, way, high);
            foreach (float z in new[] { -1f, 1f })
            {
                float from = z * (0.5f + SodFace.Groove), to = z * Rim;
                piece.Flat(Turf.Earth, new Vector3(-way, 0f, 0f), new Vector3(x, 0f, from), new Vector3(x, 0f, to), new Vector3(x, high - SodFace.Fall, to), new Vector3(x, high - SodFace.Fall, from));
            }
            for (float y = 0f; y < high - 0.01f; y += SodFace.Course)
            {
                Edge(piece, x, way, y + 0.17f, y + 0.2f, Bulge * 0.4f);
                Edge(piece, x, way, y + SodFace.Sods + 0.02f, y + SodFace.Course, Bulge);
            }
        }

        // The flat of an end. The crown over it lies a little further in: the wall built on this one has its own end there.
        private static void Outline(SodFace piece, float x, float way, float high)
        {
            Vector3 out_ = new Vector3(way, 0f, 0f);
            piece.Flat(Turf.Earth, out_, new Vector3(x, 0f, -Rim), new Vector3(x, 0f, Rim), new Vector3(x, high - SodFace.Fall, Rim), new Vector3(x, high, Inner), new Vector3(x, high, -Inner), new Vector3(x, high - SodFace.Fall, -Rim));
            Crowned(piece, x - way * 0.006f, way, high, -0.02f);
        }

        /// <summary>What closes the crowned top at its end, from so far under its edges.</summary>
        public static void Crowned(SodFace piece, float x, float way, float high, float low) =>
            piece.Flat(Turf.Earth, new Vector3(way, 0f, 0f), new Vector3(x, high + low, -Inner), new Vector3(x, high + low, Inner), new Vector3(x, high, Inner), new Vector3(x, high + Crown, 0f), new Vector3(x, high, -Inner));

        // The edge of a layer of turf across a wall's end: it stands out in a blunt wedge. Its two sides differ by a few
        // millimetres, so those of two walls that meet never lie in one plane, nor in that of a roof's end over them.
        private static void Edge(SodFace piece, float x, float way, float low, float high, float outward)
        {
            float nose = x + way * outward, y = Mathf.Lerp(low, high, 0.4f), a = way > 0f ? -0.494f : -0.488f, b = way > 0f ? 0.488f : 0.494f;
            piece.Flat(Turf.Grass, new Vector3(way * (high - y), outward, 0f), new Vector3(nose, y, a), new Vector3(nose, y, b), new Vector3(x, high, b), new Vector3(x, high, a));
            piece.Flat(Turf.Grass, new Vector3(way * (y - low), -outward, 0f), new Vector3(nose, y, a), new Vector3(nose, y, b), new Vector3(x, low, b), new Vector3(x, low, a));
            foreach (float z in new[] { a, b })
                piece.Flat(Turf.Grass, new Vector3(0f, 0f, z), new Vector3(x, low, z), new Vector3(nose, y, z), new Vector3(x, high, z));
        }

        /// <summary>The grown upper face between the strips of the two sides, a little higher in its middle.</summary>
        public static void Top(Shape s, float foot, Vector2 from, Vector2 to)
        {
            foreach (float z in new[] { -Inner, Inner })
            {
                Piece(s, foot).Flat(Turf.Grass, new Vector3(from.y - to.y, to.x - from.x, z * 0.12f), new Vector3(from.x, from.y, z), new Vector3(to.x, to.y, z),
                    new Vector3(to.x, to.y + Crown, 0f), new Vector3(from.x, from.y + Crown, 0f));
            }
        }

        /// <summary>What shows from below: the flat foot, and on either side down to the edge of the sods, which stand out this far at most.</summary>
        public static void Underside(Shape s, float foot, float outward)
        {
            const float x = 1f - Short, z = 0.5f;
            SodFace piece = Piece(s, foot);
            piece.Flat(Turf.Earth, up * -1f, new Vector3(-x, 0f, -z), new Vector3(x, 0f, -z), new Vector3(x, 0f, z), new Vector3(-x, 0f, z));
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 inner = new Vector3(x, 0f, side * z), outer = new Vector3(x, -SodFace.Hang, side * (z + outward));
                piece.Flat(Turf.Earth, new Vector3(0f, -outward, -side * SodFace.Hang), inner, outer, new Vector3(-x, outer.y, outer.z), new Vector3(-x, 0f, inner.z));
            }
        }

        /// <summary>Grass along the top, so many stands along each upper edge and in the middle.</summary>
        public static void Tufts(Shape s, float foot, Vector2 from, Vector2 to, int count)
        {
            for (int i = 0; i < count * 3; i++)
            {
                int row = i % 3 - 1;
                Vector2 on = Vector2.Lerp(from, to, (i / 3 + s.Vary(0.2f, 0.8f)) / count);
                float z = row * 0.42f + s.Vary(-0.05f, 0.05f), side = row != 0 ? row : s.Random.Next(2) == 0 ? 1f : -1f;
                Turf.Tuft(s, new Vector3(Mathf.Clamp(on.x, -0.8f, 0.8f), foot + on.y - 0.03f, z), new Vector3(0f, 0f, side * 0.25f), s.Vary(0.34f, 0.46f), s.Vary(0.26f, 0.42f));
            }
        }

        /// <summary>A little grass on the ledge at this height, on either side of the wall.</summary>
        public static void Ledges(Shape s, float height)
        {
            foreach (float side in new[] { -1f, 1f })
                Turf.Tuft(s, new Vector3(s.Vary(-0.8f, 0.8f), height - 0.03f, side * 0.54f), new Vector3(0f, 0f, side * 0.3f), s.Vary(0.2f, 0.32f), s.Vary(0.16f, 0.26f));
        }

        /// <summary>The piece's own frame from its foot up, for faces that belong to neither side.</summary>
        public static SodFace Piece(Shape s, float foot) => new SodFace(s, Frame.At(0f, foot, 0f));
    }
}
