using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The bars of a window as one piece of joinery: a flat sheet of wood or metal with openings cut in it, every opening
    /// chamfered all round, so the chamfers mitre in each corner and no bar ends anywhere. The strips between the openings
    /// carry the grain along them: uprights run through, cross bars are let into them flush. The sheet's rim is the rebate
    /// that sits in the window's frame.
    /// </summary>
    public static class Fretwork
    {
        /// <summary>How far the sheet reaches into the frame round it.</summary>
        public const float Sunk = 0.04f;

        /// <summary>A sheet's stuff and measures: how thick it is, how wide its bars, its rebate and the chamfer are.</summary>
        public readonly struct Cut
        {
            public Cut(Swatch swatch, float deep, float bar, float rebate, float bevel)
            {
                (Swatch, Deep, Bar, Rebate, Bevel) = (swatch, deep, bar, rebate, bevel);
            }

            public Swatch Swatch { get; }
            public float Deep { get; }
            public float Bar { get; }
            public float Rebate { get; }
            public float Bevel { get; }
        }

        /// <summary>
        /// A lattice filling a frame's clear opening, in the frame's x-y plane, and what each opening of it holds: called
        /// with the opening, for its pane.
        /// </summary>
        public static void Lattice(Shape s, Frame at, Rect clear, int columns, int rows, Cut cut, System.Action<Rect> pane)
        {
            float wide = (clear.width - cut.Rebate * 2f - cut.Bar * (columns - 1)) / columns, high = (clear.height - cut.Rebate * 2f - cut.Bar * (rows - 1)) / rows;
            float left = clear.xMin + cut.Rebate, low = clear.yMin + cut.Rebate, bevel = cut.Bevel;
            for (int c = 0; c <= columns; c++)
            {
                float x = left + c * (wide + cut.Bar);
                Strip(s, at, cut, c == 0 ? clear.xMin - Sunk : x - cut.Bar + bevel, c == columns ? clear.xMax + Sunk : x - bevel, clear.yMin - Sunk, clear.yMax + Sunk, true);
                for (int r = 0; r <= rows && c < columns; r++)
                {
                    float y = low + r * (high + cut.Bar);
                    Strip(s, at, cut, x - bevel, x + wide + bevel, r == 0 ? clear.yMin - Sunk : y - cut.Bar + bevel, r == rows ? clear.yMax + Sunk : y - bevel, false);
                    if (r == rows)
                        continue;
                    Rect opening = new Rect(x, y, wide, high);
                    Opening(s, at, cut, Corners(opening));
                    pane(opening);
                }
            }
        }

        private static Vector2[] Corners(Rect r) =>
            new[] { new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax) };

        // The flat of a bar on both sides of the sheet, its grain up it or across.
        private static void Strip(Shape s, Frame at, Cut cut, float left, float right, float bottom, float top, bool upright) =>
            Flat(s, at, cut, upright ? new Vector2(0f, 1f) : new Vector2(1f, 0f), Corners(Rect.MinMaxRect(left, bottom, right, top)));

        /// <summary>A flat part of the sheet, on both its sides: its corners in order round it, its grain this way.</summary>
        public static void Flat(Shape s, Frame at, Cut cut, Vector2 grain, params Vector2[] corners)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3[] laid = System.Array.ConvertAll(corners, c => On(c, side * cut.Deep * 0.5f));
                Face(s, at, cut.Swatch, On(grain, 0f), new Vector3(0f, 0f, side), laid);
            }
        }

        /// <summary>An opening: its rim's corners in order (left hand to the middle), the walls between the sheet's sides and the chamfer round them.</summary>
        public static void Opening(Shape s, Frame at, Cut cut, IReadOnlyList<Vector2> rim)
        {
            Vector2[] outer = Outset(rim, cut.Bevel);
            float face = cut.Deep * 0.5f, wall = face - cut.Bevel;
            for (int i = 0; i < rim.Count; i++)
            {
                int j = (i + 1) % rim.Count;
                Vector2 along = (rim[j] - rim[i]).normalized, inward = new Vector2(-along.y, along.x);
                Face(s, at, cut.Swatch, On(along, 0f), On(inward, 0f), On(rim[i], wall), On(rim[j], wall), On(rim[j], -wall), On(rim[i], -wall));
                foreach (float side in new[] { 1f, -1f })
                    Face(s, at, cut.Swatch, On(along, 0f), On(inward, side).normalized, On(rim[i], side * wall), On(rim[j], side * wall), On(outer[j], side * face), On(outer[i], side * face));
            }
        }

        /// <summary>The corners of a convex rim moved outward, every side by as much.</summary>
        public static Vector2[] Outset(IReadOnlyList<Vector2> rim, float by)
        {
            Vector2[] moved = new Vector2[rim.Count];
            for (int i = 0; i < rim.Count; i++)
            {
                Vector2 before = Outward(rim[(i + rim.Count - 1) % rim.Count], rim[i]), after = Outward(rim[i], rim[(i + 1) % rim.Count]);
                moved[i] = rim[i] + (before + after) * (by / (1f + Vector2.Dot(before, after)));
            }
            return moved;
        }

        private static Vector2 Outward(Vector2 a, Vector2 b)
        {
            Vector2 along = (b - a).normalized;
            return new Vector2(along.y, -along.x);
        }

        private static Vector3 On(Vector2 p, float z) => new Vector3(p.x, p.y, z);

        /// <summary>One flat face: its corners in order round it, the way it faces and its grain, in the frame.</summary>
        public static void Face(Shape s, Frame at, Swatch swatch, Vector3 along, Vector3 facing, params Vector3[] corners)
        {
            Vector3 u = (along - facing * Vector3.Dot(along, facing)).normalized, v = Vector3.Cross(facing, u);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = -min;
            foreach (Vector3 c in corners)
            {
                Vector2 p = new Vector2(Vector3.Dot(c, u), Vector3.Dot(c, v));
                (min, max) = (Vector2.Min(min, p), Vector2.Max(max, p));
            }
            Vector2 size = max - min, place = swatch.Place(size.x, size.y, s.Random);
            Vector2[] map = System.Array.ConvertAll(corners, c => swatch.At(Vector3.Dot(c, u) - min.x, Vector3.Dot(c, v) - min.y, size, place));
            s.Part(swatch.Look).Polygon(System.Array.ConvertAll(corners, at.Point), map, at.Way(facing));
        }
    }
}
