using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.LogHouse;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The single timbers of the set, each wood in its own way: plain wood is the game's plank stretched, core wood a whole
    /// log, the others squared and chamfered. Posts of Yggdrasil wood and Timberwood are of the same wood as their boards, as the
    /// game's are; the rest have a darker frame wood.
    /// </summary>
    public static class Woodwork
    {
        // A whole log's width through the wall.
        private const float Log = 0.55f;

        /// <summary>The wood of the posts, beams and braces.</summary>
        public static Swatch Heavy(Timber t) => t.Tier == Tier.Yggdrasil || t.Tier == Tier.Timberwood ? t.Board : t.Frame;

        /// <summary>How far the edges are taken off: Timberwood and the dvergr's timbers are hewn rounder.</summary>
        public static float Edge(Timber t) => t.Tier == Tier.Timberwood ? 0.045f : t.Tier == Tier.Yggdrasil ? 0.035f : 0.025f;

        /// <summary>A post, beam or brace from a to b: a log in core wood. Width across, depth toward side (as <see cref="Shape.Beam"/>).</summary>
        public static void Post(Shape s, Timber t, Vector3 a, Vector3 b, float wide, float deep, Vector3? side = null)
        {
            if (t.Round)
                Logs.Between(s, a, b, Mathf.Max(wide, deep) / Log);
            else
                Squared(s, t, a, b, wide, deep, Heavy(t), side);
        }

        /// <summary>A squared timber from a to b, in core wood too (hewn: the pale wood inside a log).</summary>
        public static void Squared(Shape s, Timber t, Vector3 a, Vector3 b, float wide, float deep, Swatch swatch, Vector3? side = null)
        {
            Vector3 way = (b - a).normalized;
            Vector3 toward = side ?? (Mathf.Abs(way.z) > 0.9f ? new Vector3(0f, 1f, 0f) : new Vector3(0f, 0f, 1f));
            Vector3 size = new Vector3(wide, Vector3.Distance(a, b), deep);
            if (t.Tier == Tier.Wood)
                Plank(s, Frame.Between(a, b, toward), size);
            else
                s.Box(Frame.Between(a, b, toward), size, swatch, 1, Mathf.Min(Edge(t), Mathf.Min(wide, deep) * 0.3f));
        }

        /// <summary>The game's own plank, its length along the frame's y.</summary>
        public static void Plank(Shape s, Frame at, Vector3 size) =>
            s.Borrow("woodwall", "New/high/plank", new Frame(at.Origin, at.Z, at.X, at.Y), new Vector3(size.z, size.x, size.y), Looks.Planks);

        /// <summary>A board standing in a row of them, its middle at the frame: only its long edges are taken off.</summary>
        public static void Board(Shape s, Timber t, Frame at, Vector3 size)
        {
            if (t.Tier == Tier.Wood)
                Plank(s, at, size);
            else
                Joinery.Board(s, Frame.Identity, at, size, t.Board);
        }

        /// <summary>A lying timber between two x of a piece, its middle at this height and depth.</summary>
        public static void Rail(Shape s, Timber t, Frame piece, float left, float right, float y, float z, float high, float deep, Swatch swatch) =>
            Squared(s, t, piece.Point(new Vector3(left, y, z)), piece.Point(new Vector3(right, y, z)), high, deep, swatch, piece.Z);

        /// <summary>
        /// An upright timber standing on this place, its head cut to a point: from two sides like a pale, or from four like a
        /// finial.
        /// </summary>
        public static void Pointed(Shape s, Frame foot, Vector3 size, float point, Swatch swatch, float edge, bool four)
        {
            Solid pale = Solid.Box(size).Bevel(size, edge);
            float top = size.y * 0.5f;
            foreach (float way in new[] { 1f, -1f })
            {
                pale.Cut(new Vector3(0f, top, 0f), new Vector3(way * point, size.x * 0.5f, 0f));
                if (four)
                    pale.Cut(new Vector3(0f, top, 0f), new Vector3(0f, size.z * 0.5f, way * point));
            }
            s.Add(pale, foot.Move(0f, top, 0f), swatch);
        }

        /// <summary>A board that sheds the rain, laid along a wall's or a merlon's top.</summary>
        public static void Coping(Shape s, Swatch swatch, Frame piece, float left, float right, float bottom, float high, float deep)
        {
            Vector3 size = new Vector3(right - left, high, deep);
            Solid coping = Solid.Box(size).Bevel(size, 0.018f);
            foreach (float way in new[] { 1f, -1f })
                coping.Cut(new Vector3(0f, high * 0.5f, way * deep * 0.12f), new Vector3(0f, deep * 0.38f, way * high * 0.55f));
            s.Add(coping, Frame.At((left + right) * 0.5f, bottom + high * 0.5f, 0f).In(piece), swatch, 0);
        }

        /// <summary>The end of a wooden peg that holds a joint, on the side that faces this way along the frame's z.</summary>
        public static void Peg(Shape s, Timber t, Frame piece, float x, float y, float z, float side) =>
            s.Box(Frame.At(x, y, z + side * 0.006f).In(piece), new Vector3(0.05f, 0.05f, 0.03f), t.Tier == Tier.Timberwood ? Swatches.DarkTrim : t.Board, 1);
    }
}
