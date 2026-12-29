using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crystal;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing.Greenhouse
{
    /// <summary>
    /// The greenhouse's one building block: crystal in a slim metal frame of any convex outline (a wall, a gable, a roof tile, a
    /// door's leaf). The frame's bars are mitred at the corners; the glazing bars inside, with the rebate round them, are one
    /// sheet (<see cref="Fretwork"/>), so a slanted side cuts panes and bars alike.
    /// </summary>
    public static class GlassSheet
    {
        /// <summary>How wide the frame is and how deep: two side by side make a post.</summary>
        public const float Wide = 0.06f, Deep = 0.14f;

        private const float Under = 0.03f, Far = 9f;

        private static Fretwork.Cut Bars(Metal metal) => new Fretwork.Cut(metal.Swatch, 0.09f, 0.045f, 0.022f, 0.01f);

        private static Fretwork.Cut Rail(Metal metal, float deep) => new Fretwork.Cut(metal.Swatch, deep, 0f, 0f, 0.012f);

        /// <summary>
        /// A glazed frame in the frame's x-y plane: its outline (left hand to the middle), where uprights stand in it (x) and
        /// where cross bars run (y).
        /// </summary>
        public static void Lay(Shape s, Frame at, Metal metal, Vector2[] outline, float[] uprights, float[] levels, float deep = Deep)
        {
            Fretwork.Cut cut = Bars(metal);
            Vector2[] clear = Fretwork.Outset(outline, -Wide), under = Fretwork.Outset(clear, Under);
            Border(s, at, Rail(metal, deep), outline, clear, true);
            Vector2[] lip = Fretwork.Outset(clear, cut.Bevel - cut.Rebate), glass = Fretwork.Outset(clear, -cut.Rebate);
            Border(s, at, cut, under, lip, false);
            for (int c = 0; c <= uprights.Length; c++)
            {
                (float left, float right) = Between(uprights, c, cut.Bar);
                if (c > 0)
                    Strip(s, at, cut, lip, uprights[c - 1], true, -Far, Far);
                for (int r = 0; r <= levels.Length; r++)
                {
                    (float low, float high) = Between(levels, r, cut.Bar);
                    if (r > 0)
                        Strip(s, at, cut, lip, levels[r - 1], false, left - cut.Bevel, right + cut.Bevel);
                    Pane(s, at, cut, PaneCutter.Inside(Box(left, low, right, high), glass), under);
                }
            }
        }

        // Each side of an outline as a piece of its own, mitred at both ends: a solid bar, or a flat strip.
        private static void Border(Shape s, Frame at, Fretwork.Cut cut, Vector2[] outer, Vector2[] inner, bool solid)
        {
            for (int i = 0; i < outer.Length; i++)
            {
                int j = (i + 1) % outer.Length;
                Vector2[] side = { outer[i], outer[j], inner[j], inner[i] };
                if (solid)
                    Bar(s, at, cut, side);
                else
                    Fretwork.Flat(s, at, cut, outer[j] - outer[i], side);
            }
        }

        private static (float From, float To) Between(float[] bars, int i, float wide) =>
            (i == 0 ? -Far : bars[i - 1] + wide * 0.5f, i == bars.Length ? Far : bars[i] - wide * 0.5f);

        private static Vector2[] Box(float left, float low, float right, float high) =>
            new[] { new Vector2(left, low), new Vector2(right, low), new Vector2(right, high), new Vector2(left, high) };

        // The flat of a glazing bar, as far as the rebate.
        private static void Strip(Shape s, Frame at, Fretwork.Cut cut, Vector2[] lip, float middle, bool upright, float from, float to)
        {
            float half = cut.Bar * 0.5f - cut.Bevel;
            Vector2[] box = upright ? Box(middle - half, from, middle + half, to) : Box(from, middle - half, to, middle + half);
            List<Vector2> flat = PaneCutter.Inside(box, lip);
            if (flat.Count > 2)
                Fretwork.Flat(s, at, cut, upright ? new Vector2(0f, 1f) : new Vector2(1f, 0f), flat.ToArray());
        }

        private static void Pane(Shape s, Frame at, Fretwork.Cut cut, List<Vector2> opening, Vector2[] under)
        {
            if (opening.Count < 3)
                return;
            Fretwork.Opening(s, at, cut, opening);
            List<Vector2> pane = PaneCutter.Inside(Fretwork.Outset(opening, CrystalPanes.Sunk * 0.8f), under);
            CrystalPanes.Pane(s, at.Move(0f, 0f, s.Vary(-0.006f, 0.006f)), pane.ToArray());
        }

        /// <summary>A solid bar or plate of this outline, its edges chamfered on both sides.</summary>
        public static void Bar(Shape s, Frame at, Fretwork.Cut cut, params Vector2[] outline)
        {
            Vector2[] flat = Fretwork.Outset(outline, -cut.Bevel);
            Fretwork.Flat(s, at, cut, outline[1] - outline[0], flat);
            float face = cut.Deep * 0.5f, wall = face - cut.Bevel;
            for (int i = 0; i < outline.Length; i++)
            {
                int j = (i + 1) % outline.Length;
                Vector2 along = (outline[j] - outline[i]).normalized;
                Vector3 On(Vector2 p, float z) => new Vector3(p.x, p.y, z);
                Vector3 out_ = new Vector3(along.y, -along.x, 0f);
                Fretwork.Face(s, at, cut.Swatch, On(along, 0f), out_, On(outline[i], wall), On(outline[j], wall), On(outline[j], -wall), On(outline[i], -wall));
                foreach (float side in new[] { 1f, -1f })
                    Fretwork.Face(s, at, cut.Swatch, On(along, 0f), (out_ + new Vector3(0f, 0f, side)).normalized, On(outline[i], side * wall), On(outline[j], side * wall), On(flat[j], side * face), On(flat[i], side * face));
            }
        }

        /// <summary>A plain bar between two corners of a box.</summary>
        public static void Bar(Shape s, Frame at, Metal metal, float left, float low, float right, float high) =>
            Bar(s, at, Rail(metal, Deep), Box(left, low, right, high));

        /// <summary>A rectangular glazed frame.</summary>
        public static void Lay(Shape s, Frame at, Metal metal, Rect outline, float[] uprights, float[] levels, float deep = Deep) =>
            Lay(s, at, metal, Box(outline.xMin, outline.yMin, outline.xMax, outline.yMax), uprights, levels, deep);
    }
}
