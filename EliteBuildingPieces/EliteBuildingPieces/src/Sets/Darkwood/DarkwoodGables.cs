using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Darkwood
{
    /// <summary>
    /// The darkwood gable walls for the three roof slopes, 2 m wide and 1, 2 or 4 m high, and the same upside down, on
    /// the wood ones' pivots and snap points: the slope runs from the snap point at the left to the one at the right. The
    /// rafter's top lies just under the shingles instead of standing out through them, as the plain wood one does; it is
    /// sawn upright at both ends, so rafters run on up a longer slope and two gables meet cleanly at the ridge.
    /// </summary>
    public static class DarkwoodGables
    {
        private const float Above = 0.07f, Below = 0.24f, Storey = 2f, End = 1f - Joinery.Short, Deep = 0.36f;

        public static void Low(Shape s, Timber t) => Upright(s, t, 1f, 2);
        public static void Mid(Shape s, Timber t) => Upright(s, t, 2f, 3);
        public static void Steep(Shape s, Timber t) => Upright(s, t, 4f, 4);

        public static void LowInverted(Shape s, Timber t) => Inverted(s, t, 1f, 1.25f, Fill);
        public static void MidInverted(Shape s, Timber t) => Inverted(s, t, 2f, 2.25f, Fill);
        public static void SteepInverted(Shape s, Timber t) => Inverted(s, t, 4f, 0f, Fill);

        private static void Upright(Shape s, Timber t, float rise, int twists)
        {
            Vector3 up = Up(rise);
            Plain(s, t, rise, Fill);
            // The carving runs along the middle of what shows of the rafter under the roof, from just above the foot.
            float drop = 0.095f / up.y, skip = Mathf.Max(0f, (drop + 0.04f / up.y - Joinery.Sill) * 2f / rise);
            Vector3 from = new Vector3(-End + skip, skip * rise * 0.5f - drop, 0f), to = new Vector3(End, rise - drop, 0f);
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 face = new Vector3(0f, 0f, side), off = face * (Deep * 0.5f);
                DarkwoodVine.Carve(s, t, from + off, to + off, face, new Vector3(0f, 1f, 0f), twists, 0.05f);
            }
        }

        /// <summary>The gable without its carving, for the other woods; each fills it its own way (<see cref="Fill"/> is the framed one).</summary>
        public static void Plain(Shape s, Timber t, float rise, Action<Shape, Timber, Frame, float> fill)
        {
            fill(s, t, Frame.Identity, rise);
            Columns(s, t, Frame.Identity, rise);
            Slope(s, t, Frame.Identity, rise, Deep, 0f);
            // Its foot ends level with the sill of a wall below.
            Rafter(s, t, Frame.Identity, rise, Deep, new Saw(0f, -Joinery.Sill, new Vector3(0f, -1f, 0f)));
            s.Snap("top", 1f, rise, 0f);
            s.Snap("bottom", -1f, 0f, 0f);
            s.Snap("bottom", 1f, 0f, 0f);
        }

        /// <summary>
        /// Turned over about x, as the game turns its own; the rafter a little shallower than the upright one's, whose
        /// sides would else lie in one plane with its where the two fill a square, and level with the top.
        /// </summary>
        public static void Inverted(Shape s, Timber t, float rise, float top, Action<Shape, Timber, Frame, float> fill)
        {
            const float deep = 0.34f;
            Frame over = Frame.At(0f, top, 0f).TurnX(180f);
            fill(s, t, over, rise);
            Columns(s, t, over, rise);
            Rafter(s, t, over, rise, deep, new Saw(0f, Joinery.Short, new Vector3(0f, -1f, 0f)));
            // The rafter's box starts where all of it is below the level top; a low one fills the tip before that.
            float low = Below * 2f / rise, tip = low * Up(rise).y, high = tip * rise * 0.25f + Above;
            Slope(s, t, over, rise, deep, low);
            s.Collider(Frame.At(-1f + tip * 0.5f, high * 0.5f, 0f).In(over), new Vector3(tip, high, deep));
            s.Snap("bottom", 1f, top - rise, 0f);
            s.Snap("top", -1f, top, 0f);
            s.Snap("top", 1f, top, 0f);
        }

        // Out of the slope, square to it.
        private static Vector3 Up(float rise) => new Vector3(-rise, 2f, 0f).normalized;

        /// <summary>Upright boards between sills, a sill more at each storey.</summary>
        public static void Fill(Shape s, Timber t, Frame piece, float rise)
        {
            const float hidden = 0.004f;
            Vector3 up = Up(rise);
            Saw slope = new Saw(-1f, 0f, up), inside = new Saw(-1f, -0.1f / up.y, up);
            for (float floor = 0f; floor < rise - 0.01f; floor += Storey)
            {
                float top = Mathf.Min(rise, floor + Storey), left = floor * 2f / rise - 1f;
                Joinery.Boards(s, t, piece, left, 1f, floor + hidden, top, inside);
                Joinery.Level(s, t, piece, left, 1f, floor, slope);
                if (top < rise)
                    Joinery.Level(s, t, piece, left, 1f, top - Joinery.Sill, slope);
            }
        }

        private static void Rafter(Shape s, Timber t, Frame piece, float rise, float deep, params Saw[] saws)
        {
            float length = Mathf.Sqrt(4f + rise * rise), middle = (Above - Below) * 0.5f;
            Vector3 up = Up(rise), along = new Vector3(up.y, -up.x, 0f);
            int parts = Mathf.CeilToInt(length / 3f);
            Saw[] all = new Saw[saws.Length + 2];
            saws.CopyTo(all, 2);
            all[0] = new Saw(-End, 0f, new Vector3(-1f, 0f, 0f));
            all[1] = new Saw(End, 0f, new Vector3(1f, 0f, 0f));
            for (int i = 0; i < parts; i++)
            {
                // The end parts reach past the ends, to be sawn upright there.
                float from = i == 0 ? -0.6f : length * i / parts, to = i == parts - 1 ? length + 0.6f : length * (i + 1) / parts;
                Vector3 at = new Vector3(-1f, 0f, 0f) + along * ((from + to) * 0.5f) + up * middle;
                Frame timber = new Frame(at, up * -1f, along, new Vector3(0f, 0f, 1f));
                Joinery.Framed(s, t, piece, timber, new Vector3(Above + Below, to - from, deep), 1, all);
            }
        }

        // The rafter's box, shorter by what its corners would stand out of the piece, at the low end and at the ridge.
        private static void Slope(Shape s, Timber t, Frame piece, float rise, float deep, float low)
        {
            Vector3 up = Up(rise), along = new Vector3(up.y, -up.x, 0f);
            float length = Mathf.Sqrt(4f + rise * rise) - Below * rise * 0.5f;
            Vector3 at = new Vector3(-1f, 0f, 0f) + along * ((low + length) * 0.5f) + up * ((Above - Below) * 0.5f);
            s.Collider(new Frame(at, up * -1f, along, new Vector3(0f, 0f, 1f)).In(piece), new Vector3(Above + Below, length - low, deep));
        }

        // Boxes under the slope, each as high as the rafter is at its low side (the rafter's own box covers the steps), and
        // a narrow one at the high end, up to the tip that the rafter's box leaves out: the ridge rests on it.
        private static void Columns(Shape s, Timber t, Frame piece, float rise)
        {
            const float post = 0.14f;
            int count = Mathf.CeilToInt(rise * Up(rise).y / (Above + Below));
            for (int i = 1; i < count; i++)
                Column(s, t, piece, rise, 2f * i / count, 2f / count);
            Column(s, t, piece, rise, 2f - post, post);
        }

        private static void Column(Shape s, Timber t, Frame piece, float rise, float left, float wide)
        {
            float high = left * rise * 0.5f + Above / Up(rise).y;
            s.Collider(Frame.At(left + wide * 0.5f - 1f, high * 0.5f, 0f).In(piece), new Vector3(wide, high, Joinery.FrameDeep));
        }
    }
}
