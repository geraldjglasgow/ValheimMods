using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StoneBasics
{
    /// <summary>How coping stones lie on their line: how far they stand above it, how high they are, how far out of the wall's faces.</summary>
    public readonly struct Band
    {
        public Band(float above, float high, float out_)
        {
            (Above, High, Out) = (above, high, out_);
        }

        public float Above { get; }
        public float High { get; }
        public float Out { get; }
    }

    /// <summary>
    /// The stones that cover a slanted edge, along a line in a piece's x-y plane that rises toward +x: one rough slab in plain
    /// stone, a row of sawn stones with a thin moulding under them in marble and grausten. Both ends are cut upright, so
    /// the copings of two pieces meet up a slope and at a ridge. Also the boxes under such an edge.
    /// </summary>
    public static class Coping
    {
        /// <summary>On a gable, as the released stone gables have it.</summary>
        public static readonly Band Roof = new Band(0.17f, 0.3f, 0.08f);

        /// <summary>Under an inverted gable: flatter and further in, so its sides do not lie in one plane with those of the gable below.</summary>
        public static readonly Band Soffit = new Band(0.05f, 0.2f, 0.05f);

        private const float Stone = 0.9f, Past = 0.45f, Fillet = 0.1f, ThickBox = 0.3f, Tip = 0.08f, Lean = 0.02f;

        /// <summary>Lays the stones from the low end to the high one; what would hang below the foot is sawn off level there.</summary>
        public static void Lay(Shape s, Mason m, Frame piece, Vector2 from, Vector2 to, float deep, Band band, float foot)
        {
            Frame line = Line(from, to, band.Above - band.High * 0.5f);
            float length = Vector2.Distance(from, to);
            if (m.Sawn)
            {
                Sawn(s, m, piece, line, length, deep, band, Ends(from, to, band, foot, Lean));
                Frame under = line.Move(0f, (band.High + Fillet) * -0.5f + 0.02f, 0f);
                Joinery.Squared(s, piece, under, new Vector3(length + Past * 2f, Fillet, deep + band.Out), m.Face, 0, 0.02f, Ends(from, to, band, foot + 0.004f, Lean * 2f));
            }
            else
            {
                Rough(s, m, piece, line, length, deep, band, Ends(from, to, band, foot, 0f));
            }
        }

        // Upright cuts at both ends, leaning in a hair from the top down: no end lies in one plane with that of the wall under it.
        private static Saw[] Ends(Vector2 from, Vector2 to, Band band, float foot, float lean)
        {
            float up = band.Above * Vector2.Distance(from, to) / (to.x - from.x);
            return new[]
            {
                new Saw(from.x, from.y + up, new Vector3(-1f, -lean, 0f)), new Saw(to.x, to.y + up, new Vector3(1f, -lean, 0f)),
                new Saw(0f, from.y + foot, new Vector3(0f, -1f, 0f)),
            };
        }

        // The line's middle, moved square to it: x along it, y out of it.
        private static Frame Line(Vector2 from, Vector2 to, float up)
        {
            Vector2 way = (to - from).normalized, middle = (from + to) * 0.5f;
            Vector3 along = new Vector3(way.x, way.y, 0f), out_ = new Vector3(-way.y, way.x, 0f);
            return new Frame(new Vector3(middle.x, middle.y, 0f) + out_ * up, along, out_, new Vector3(0f, 0f, 1f));
        }

        // The end stones reach past the ends, to be sawn upright there.
        private static void Sawn(Shape s, Mason m, Frame piece, Frame line, float length, float deep, Band band, Saw[] ends)
        {
            const float chamfer = 0.03f;
            int count = Mathf.Max(1, Mathf.RoundToInt(length / Stone));
            for (int i = 0; i < count; i++)
            {
                float left = length * i / count - (i == 0 ? Past : 0f), right = length * (i + 1) / count + (i == count - 1 ? Past : 0f);
                Frame at = line.Move((left + right - length) * 0.5f, 0f, 0f);
                Joinery.Squared(s, piece, at, new Vector3(right - left, band.High, deep + band.Out * 2f), m.Face, 0, chamfer, ends);
            }
        }

        private static void Rough(Shape s, Mason m, Frame piece, Frame line, float length, float deep, Band band, Saw[] ends)
        {
            bool big = length > 2.5f;
            float top = big ? 1f : 0.5f;
            Hewn stone = (big ? m.Slab() : m.Long()).Between(1, top - band.High, 3f, m.Face).Move(0f, band.High * 0.5f - top, 0f);
            stone.Scale((length + Past * 2f) / (big ? 4f : 2f), 1f, deep + band.Out * 2f);
            foreach (Saw end in ends)
                stone.Cut(Joinery.Into(line, end.At - line.Origin), Joinery.Into(line, end.Off), m.Face);
            stone.Lay(s, line.In(piece));
        }

        /// <summary>
        /// The boxes of a wall that ends in such an edge: columns as high as the line is at their low side, a box along the
        /// line that covers their steps, and narrow ones at both ends, where that box would stand out of the piece. The
        /// one at the high end reaches the tip: the ridge rests on it.
        /// </summary>
        public static void Boxes(Shape s, Frame piece, Vector2 from, Vector2 to, float deep, Band band)
        {
            float thick = Mathf.Max(band.High, ThickBox), wide = to.x - from.x, rise = to.y - from.y, steep = rise / wide;
            float length = Vector2.Distance(from, to), cos = wide / length;
            float low = band.Above * steep, high = length - (thick - band.Above) * steep;
            Frame along = Line(from, to, band.Above - thick * 0.5f).Move((low + high - length) * 0.5f, 0f, 0f);
            s.Collider(along.In(piece), new Vector3(high - low, thick, deep));
            int count = Mathf.Max(2, Mathf.CeilToInt(rise * cos / thick));
            for (int i = 1; i < count; i++)
                Column(s, piece, from.x + wide * i / count, wide / count, rise * i / count, deep);
            float post = thick * rise / length + 0.04f;
            Column(s, piece, to.x - post, post, rise - post * steep + band.Above / cos, deep);
            Column(s, piece, to.x - Tip, Tip, rise - Tip * steep + band.Above / cos, deep);
            Column(s, piece, from.x, low * cos + 0.02f, band.Above / cos, deep);
        }

        private static void Column(Shape s, Frame piece, float left, float wide, float high, float deep) =>
            s.Collider(Frame.At(left + wide * 0.5f, high * 0.5f, 0f).In(piece), new Vector3(wide, high, deep));
    }
}
