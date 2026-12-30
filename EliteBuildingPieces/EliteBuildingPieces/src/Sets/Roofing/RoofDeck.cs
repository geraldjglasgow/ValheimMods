using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// A roof seen from inside the house: boards up the slope, a purlin across them, and a rafter that runs on from tile to
    /// tile, on the same lines as under the game's roofs. Only what can be seen is drawn: the covering hides the top.
    /// </summary>
    public static class RoofDeck
    {
        /// <summary>The boards' upper face, on which the covering lies, and their lower one.</summary>
        public const float Top = 0.045f, Bottom = -0.046f;

        private const float Groove = -0.031f, Chamfer = 0.016f, Board = 0.5f;
        private static readonly Vector3 across = new Vector3(1f, 0f, 0f), up = new Vector3(0f, 1f, 0f), outward = new Vector3(0f, 0f, 1f);

        public static void Wood(RoofPlane p, Timber t)
        {
            Boards(p, t.Board);
            if (t.Round)
            {
                Round(p, t.Frame, new Vector3(0f, p.Low - p.Hair, -0.04f), new Vector3(0f, p.High + p.Hair, -0.04f), 0.1f);
                if (!p.Peak)
                {
                    // An eave's is seen from in front: it lies against the boards.
                    float x = p.Half + p.Hair, z = p.Purlin == 0f ? -0.07f : Bottom;
                    Round(p, t.Frame, new Vector3(-x, p.Purlin, z), new Vector3(x, p.Purlin, z), 0.125f);
                }
                return;
            }
            Bar(p, t.Frame, false, 0f, p.Low - p.Hair, p.High + p.Hair, 0.16f, -0.125f);
            if (!p.Peak)
                Bar(p, t.Frame, true, p.Purlin, -p.Half - p.Hair, p.Half + p.Hair, 0.2f, -0.165f);
        }

        /// <summary>The roofs of the game's two woods from inside: boards, and one beam across them.</summary>
        public static void Plain(RoofPlane p, Swatch boards, Swatch beam)
        {
            Boards(p, boards);
            if (!p.Peak)
                Bar(p, beam, true, p.Purlin, -p.Half - p.Hair, p.Half + p.Hair, 0.18f, -0.165f);
        }

        /// <summary>
        /// Under the line two sides meet on: a rafter that hides where their boards end. A ridge's ends show only what hangs
        /// below the edge of the deck, whose lower side lies here.
        /// </summary>
        public static void Spine(RoofSpine spine, Swatch swatch, float wide, float deep, float under = Groove)
        {
            float half = Mathf.Max(wide * 0.5f, spine.Least.x), low = Mathf.Min(spine.Height(0f, Bottom) - deep, spine.Least.y > 0f ? -spine.Least.y : 0f), high = spine.Height(half, 0f);
            Vector2[] outline = { new Vector2(half, high), new Vector2(half, low + 0.02f), new Vector2(half - 0.02f, low), new Vector2(0.02f - half, low), new Vector2(-half, low + 0.02f), new Vector2(-half, high), new Vector2(half, high) };
            spine.Carry(swatch, outline, 0f, spine.Length, 0f, spine.Past > 0f ? Hanging(spine, outline, under) : null);
        }

        // What of a timber's end hangs below the two sides of the deck.
        private static Vector2[] Hanging(RoofSpine spine, Vector2[] outline, float under)
        {
            float top = spine.Height(0f, under), fall = top - spine.Height(1f, under);
            Vector2[] end = System.Array.ConvertAll(outline, p => new Vector2(Mathf.Sign(p.x) * Mathf.Clamp((top - p.y) / fall, 0f, Mathf.Abs(p.x)), p.y));
            (end[0], end[5]) = (new Vector2(end[1].x, spine.Height(end[1].x, under)), new Vector2(end[4].x, spine.Height(end[4].x, under)));
            end[6] = new Vector2(0f, top);
            return end;
        }

        /// <summary>The boards alone, seen from below, four side by side in a whole tile.</summary>
        public static void Boards(RoofPlane p, Swatch swatch)
        {
            float from = -p.Half;
            int count = Mathf.RoundToInt(p.Half * 2f / Board);
            for (int i = 1; i <= count; i++)
            {
                float to = i == count ? p.Half : -p.Half + Board * i + p.Shape.Vary(-0.045f, 0.045f), low = Bottom - p.Shape.Vary(0f, 0.009f);
                float left = from + Chamfer, right = to - Chamfer;
                p.Face(swatch, outward * -1f, up, new Vector3(left, p.Low, low), new Vector3(right, p.Low, low), new Vector3(right, p.High, low), new Vector3(left, p.High, low));
                foreach ((float edge, float inner, float way) in new[] { (from, left, -1f), (to, right, 1f) })
                    p.Face(swatch, new Vector3(way, 0f, -1f), up, new Vector3(edge, p.Low, Groove), new Vector3(inner, p.Low, low), new Vector3(inner, p.High, low), new Vector3(edge, p.High, Groove));
                from = to;
            }
            Rim(p, swatch, Bottom - 0.004f, Groove);
        }

        /// <summary>The deck's own edges round the tile, from its upper face down to here at its ends and at its sides.</summary>
        public static void Rim(RoofPlane p, Swatch swatch, float bottom, float side)
        {
            p.Face(swatch, up * -1f, across, new Vector3(-p.Half, p.Low, bottom), new Vector3(p.Half, p.Low, bottom), new Vector3(p.Half, p.Low, Top), new Vector3(-p.Half, p.Low, Top));
            if (!p.Peak)
                p.Face(swatch, up, across, new Vector3(-p.Half, p.High, bottom), new Vector3(p.Half, p.High, bottom), new Vector3(p.Half, p.High, Top), new Vector3(-p.Half, p.High, Top));
            foreach (float x in new[] { -p.Half, p.Half })
                p.Face(swatch, across * x, up, new Vector3(x, p.Low, side), new Vector3(x, p.High, side), new Vector3(x, p.High, Top), new Vector3(x, p.Low, Top));
        }

        /// <summary>
        /// A beam under the boards, down to this depth: across the roof at a height of the slope, or up it at a distance from
        /// the middle. Its upper side is hidden and left out.
        /// </summary>
        public static void Bar(RoofPlane p, Swatch swatch, bool level, float middle, float from, float to, float wide, float bottom)
        {
            const float edge = 0.022f;
            Vector3 At(float along, float side, float z) => level ? new Vector3(along, middle + side, z) : new Vector3(middle + side, along, z);
            Vector3 way = level ? across : up, aside = level ? up : across;
            float half = wide * 0.5f, inner = half - edge, top = Bottom + 0.02f;
            p.Face(swatch, outward * -1f, way, At(from, -inner, bottom), At(from, inner, bottom), At(to, inner, bottom), At(to, -inner, bottom));
            foreach (float side in new[] { -1f, 1f })
            {
                p.Face(swatch, aside * side - outward, way, At(from, inner * side, bottom), At(from, half * side, bottom + edge), At(to, half * side, bottom + edge), At(to, inner * side, bottom));
                p.Face(swatch, aside * side, way, At(from, half * side, bottom + edge), At(from, half * side, top), At(to, half * side, top), At(to, half * side, bottom + edge));
            }
            foreach ((float end, float out_) in new[] { (from, -1f), (to, 1f) })
                p.Face(swatch.End, way * out_, aside, At(end, -half, top), At(end, -half, bottom + edge), At(end, -inner, bottom), At(end, inner, bottom), At(end, half, bottom + edge), At(end, half, top));
        }

        /// <summary>A log under the boards, its lower half drawn.</summary>
        public static void Round(RoofPlane p, Swatch bark, Vector3 a, Vector3 b, float radius) => Log(p, bark, a, b, radius, radius, 180f, 360f, 6);

        /// <summary>
        /// A log laid on the roof or under it, drawn over part of its girth only: in degrees, 0 to the side, 90 out of the
        /// roof, 270 into the house. Its ends are whole.
        /// </summary>
        public static void Log(RoofPlane p, Swatch bark, Vector3 a, Vector3 b, float ra, float rb, float from, float to, int parts)
        {
            Vector3 way = (b - a).normalized, side = Vector3.Cross(way, outward).normalized, over = Vector3.Cross(side, way);
            float length = Vector3.Distance(a, b);
            Vector2 place = bark.Place(length, 0f, p.Shape.Random);
            List<RoofPoint> Ring(Vector3 middle, float radius, float along)
            {
                List<RoofPoint> ring = new List<RoofPoint>();
                for (int i = 0; i <= parts; i++)
                {
                    float degrees = Mathf.Lerp(from, to, (float)i / parts), turn = degrees * Mathf.Deg2Rad;
                    Vector3 out_ = side * Mathf.Cos(turn) + over * Mathf.Sin(turn);
                    ring.Add(new RoofPoint(middle + out_ * radius, out_, bark.Round(along, degrees / 360f, length, radius, place)));
                }
                return ring;
            }
            p.Strip(bark.Look, Ring(a, ra, 0f), Ring(b, rb, length));
            Sawn(p, bark.End, a, ra, side, over, way * -1f);
            Sawn(p, bark.End, b, rb, side, over, way);
        }

        private static void Sawn(RoofPlane p, Swatch end, Vector3 middle, float radius, Vector3 side, Vector3 over, Vector3 normal)
        {
            Vector3[] rim = new Vector3[8];
            for (int i = 0; i < rim.Length; i++)
            {
                float turn = i * Mathf.PI / 4f;
                rim[i] = middle + (side * Mathf.Cos(turn) + over * Mathf.Sin(turn)) * radius;
            }
            p.Face(end.Look, normal, c => end.At(Vector3.Dot(c - middle, side) / radius * 0.5f + 0.5f, Vector3.Dot(c - middle, over) / radius * 0.5f + 0.5f, Vector2.one, Vector2.zero), rim);
        }
    }
}
