using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>What the chandeliers share: candles in their pans, chains of forged links, hoops and crystal drops.</summary>
    public static class ChandelierParts
    {
        /// <summary>These candles against the game's resin candle, whose flame they burn.</summary>
        public const float FlameScale = 0.6f;

        private const float LinkLong = 0.085f, LinkWide = 0.032f, Bar = 0.011f;

        /// <summary>A candle on a drip pan, its foot at the point.</summary>
        public static void Candle(Shape s, Vector3 foot, float high, Swatch pan, Swatch wax = null)
        {
            Frame at = Frame.At(foot);
            Vector2[] dish =
            {
                new Vector2(0.025f, 0f), new Vector2(0.078f, 0.014f), new Vector2(0.086f, 0.04f), new Vector2(0.066f, 0.026f),
                new Vector2(0.001f, 0.024f),
            };
            Vector2[] stick =
            {
                new Vector2(0.048f, 0.02f), new Vector2(0.043f, high), new Vector2(0.032f, high + 0.01f), new Vector2(0.001f, high - 0.004f),
            };
            s.Lathe(at, dish, pan, 8);
            s.Lathe(at, stick, wax ?? FurnishingSwatches.Wax, 7);
        }

        /// <summary>Where the middle of that candle's flame stands (the game's, at <see cref="FlameScale"/>).</summary>
        public static Vector3 Tip(Vector3 foot, float high) => foot + new Vector3(0f, high + 0.078f * FlameScale, 0f);

        /// <summary>A chain of links from a to b, every other one turned.</summary>
        public static void Chain(Shape s, Vector3 a, Vector3 b, Swatch iron)
        {
            int links = Mathf.Max(1, Mathf.RoundToInt(Vector3.Distance(a, b) / (LinkLong - Bar)));
            Frame along = Frame.Between(a, b, new Vector3(0.3f, 0f, 1f));
            float pitch = Vector3.Distance(a, b) / links;
            for (int i = 0; i < links; i++)
                Link(s, along.Move(0f, (i + 0.5f - links * 0.5f) * pitch, 0f), i % 2 == 0, iron);
        }

        private static void Link(Shape s, Frame at, bool flat, Swatch iron)
        {
            const float end = LinkLong * 0.5f, bend = end - LinkWide * 0.7f;
            Vector2[] round =
            {
                new Vector2(LinkWide, -bend), new Vector2(LinkWide, bend), new Vector2(0f, end),
                new Vector2(-LinkWide, bend), new Vector2(-LinkWide, -bend), new Vector2(0f, -end),
            };
            List<Vector3> path = new List<Vector3>();
            foreach (Vector2 p in round)
                path.Add(at.Point(flat ? new Vector3(p.x, p.y, 0f) : new Vector3(0f, p.y, p.x)));
            s.Sweep(path, _ => Bar, iron, 4, true);
        }

        /// <summary>A standing iron band round the middle, as a barrel's hoop.</summary>
        public static void Hoop(Shape s, float y, float radius, float high, float thick, Swatch iron, int sides = 16)
        {
            float h = high * 0.5f, inner = radius - thick;
            Vector2[] band = { new Vector2(inner, h), new Vector2(inner, -h), new Vector2(radius, -h), new Vector2(radius, h), new Vector2(inner, h) };
            s.Lathe(Frame.At(0f, y, 0f), band, iron, sides);
        }

        /// <summary>A ring of points round the middle, the first turned from x by this many degrees.</summary>
        public static Vector3 Round(int i, int count, float radius, float y, float turned = 0f)
        {
            float a = (i * 360f / count + turned) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(a) * radius, y, Mathf.Sin(a) * radius);
        }

        /// <summary>A six-sided crystal hanging from the point: a short shoulder, straight sides, a long point below.</summary>
        public static void Drop(Shape s, Vector3 from, float radius, float high, float turned)
        {
            Solid drop = Solid.Box(new Vector3(radius * 2f, high, radius * 2f));
            for (int i = 0; i < 6; i++)
            {
                Vector3 way = Round(i, 6, 1f, 0f);
                Vector3 side = way * (radius * 0.87f);
                drop.Cut(side, way);
                drop.Cut(side + new Vector3(0f, high * 0.34f, 0f), way + new Vector3(0f, radius / (high * 0.16f), 0f));
                drop.Cut(side + new Vector3(0f, -high * 0.05f, 0f), way + new Vector3(0f, -radius / (high * 0.45f), 0f));
            }
            s.Add(drop, Frame.At(from + new Vector3(0f, -high * 0.5f, 0f)).TurnY(turned), Swatches.Crystal);
        }
    }
}
