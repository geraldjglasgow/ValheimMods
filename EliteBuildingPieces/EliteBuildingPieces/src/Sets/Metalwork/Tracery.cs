using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// The open work between two rails, a row of cells in each metal's own manner, so a railing is known by its shape from
    /// afar: riveted copper sheet, bronze balusters with a cast bulb, plain iron bars, silver lozenges, black metal bars,
    /// twisted flametal, bloodgold scrolls.
    /// </summary>
    public static class Tracery
    {
        private const float Bar = 0.045f, Thin = 0.034f;

        /// <summary>Fills the space round the frame's origin (x across, y up) with cells about as wide as high as they look best.</summary>
        public static void Row(Shape s, Metal m, Frame at, float wide, float high, int cells)
        {
            float each = wide / cells;
            for (int i = 0; i < cells; i++)
                Cell(s, m, at.Move((i + 0.5f) * each - wide * 0.5f, 0f, 0f), each, high);
            for (int i = 1; Bordered(m) && i < cells; i++)
                Upright(s, m, at.Move(i * each - wide * 0.5f, 0f, 0f), high, Bar);
        }

        // Where the cell's own work does not stand between bars by itself.
        private static bool Bordered(Metal m) => m == Metal.Copper || m == Metal.Bloodgold;

        private static void Cell(Shape s, Metal m, Frame at, float wide, float high)
        {
            if (m == Metal.Copper)
                Sheet(s, m, at, wide, high);
            else if (m == Metal.Bronze)
                Baluster(s, m, at, high);
            else if (m == Metal.Silver)
                Lozenge(s, m, at, wide, high);
            else if (m == Metal.Bloodgold)
                Scrolls(s, m, at, wide, high);
            else
                Upright(s, m, at, high, Bar);
        }

        private static void Upright(Shape s, Metal m, Frame at, float high, float thick) =>
            Smith.Bar(s, m, at.Point(new Vector3(0f, high * -0.5f, 0f)), at.Point(new Vector3(0f, high * 0.5f, 0f)), thick);

        // A plate in the lower two thirds, riveted to the bars beside it.
        private static void Sheet(Shape s, Metal m, Frame at, float wide, float high)
        {
            float tall = high * 0.66f, middle = (tall - high) * 0.5f;
            s.Box(at.Move(0f, middle, 0f), new Vector3(wide - 0.01f, tall, 0.018f), m.Swatch);
            foreach (float way in new[] { 1f, -1f })
            {
                foreach (float y in new[] { 0.36f, -0.36f })
                    s.Lathe(at.Move(0f, middle + y * tall, way * 0.008f).TurnX(way * 90f), new[] { new Vector2(0.026f, 0f), new Vector2(0f, 0.02f) }, m.Swatch, 5);
            }
        }

        private static void Baluster(Shape s, Metal m, Frame at, float high)
        {
            float bulb = Mathf.Min(0.075f, high * 0.16f);
            Upright(s, m, at, high, Thin);
            Vector2[] cast = { new Vector2(0.02f, -bulb * 1.5f), new Vector2(0.034f, -bulb), new Vector2(0.056f, 0f), new Vector2(0.034f, bulb), new Vector2(0.02f, bulb * 1.5f) };
            s.Lathe(at, cast, m.Swatch, 7);
        }

        // Four bars on their points, and a cut stud where the next cell's touch them.
        private static void Lozenge(Shape s, Metal m, Frame at, float wide, float high)
        {
            Vector3 up = new Vector3(0f, high * 0.5f, 0f), side = new Vector3(wide * 0.5f, 0f, 0f);
            foreach (float x in new[] { 1f, -1f })
            {
                foreach (float y in new[] { 1f, -1f })
                    s.Beam(at.Point(up * y), at.Point(side * x), Thin, Thin * (x * y > 0f ? 1f : 0.86f), m.Swatch, 0f, at.Z);
            }
            float cut = Mathf.Min(wide, high) * 0.16f;
            s.Lathe(at.Move(wide * 0.5f, 0f, 0f), new[] { new Vector2(0f, cut * -1.6f), new Vector2(cut, 0f), new Vector2(0f, cut * 1.6f) }, m.Swatch, 4);
        }

        // An S beaten round at both ends, and a bead where it crosses the middle.
        private static void Scrolls(Shape s, Metal m, Frame at, float wide, float high)
        {
            float radius = Mathf.Min(wide * 0.4f, high * 0.24f);
            List<Vector3> path = new List<Vector3>();
            for (int i = 0; i <= 14; i++)
            {
                float share = i / 14f * 2f - 1f, end = Mathf.Abs(share), way = share < 0f ? -1f : 1f;
                float turn = end * 1.45f * Mathf.PI, r = radius * Mathf.Lerp(1f, 0.32f, end);
                Vector3 hub = new Vector3(0f, way * (high * 0.5f - radius), 0f);
                Vector3 spoke = new Vector3(Mathf.Sin(turn) * r, -Mathf.Cos(turn) * Mathf.Lerp(hub.y * way, r, Mathf.Min(1f, end * 2.4f)), 0f) * way;
                path.Add(at.Point(hub + spoke));
            }
            s.Sweep(path, t => Smith.Curling(Mathf.Abs(t * 2f - 1f), 0.024f, 0.014f), m.Swatch, 5);
            foreach (float way in new[] { 1f, -1f })
                Smith.Boss(s, m, at.Move(0f, 0f, way * 0.01f).TurnX(way * 90f), 0.022f);
        }
    }
}