using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// What makes Yggdrasil wood the dvergr's: thick rounded pales side by side, and the dark band with pyramid studs that
    /// ties them, after the wall and the pole in their towns. The game's own pole, which its hammer does not offer, is
    /// borrowed for the posts and beams.
    /// </summary>
    public static class Dvergr
    {
        private const string Source = "piece_dvergr_pole";

        // A band's height, how far its plate and the lip along either edge stand out, and the size of a stud.
        private const float High = 0.19f, Lip = 0.05f, Plate = 0.03f, LipOut = 0.055f, Stud = 0.055f;

        // One pale or one stud every so far.
        private const float Pace = 0.42f;

        private static readonly Look metal = Look.Of(Source, "dvergr_metal_furnmiture", "dvergr_metal_furnmiture_worn");

        /// <summary>The bands' dark metal.</summary>
        public static readonly Swatch Metal = new Swatch(metal, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 0.8f, 0.8f, true);

        private static int Count(float wide) => Mathf.Max(1, Mathf.RoundToInt(wide / Pace));

        /// <summary>Upright pales that fill a space, each a little nearer or farther than the next.</summary>
        public static void Pales(Shape s, Timber t, Frame piece, float left, float right, float bottom, float top, float deep, params Saw[] saws)
        {
            int count = Count(right - left);
            float wide = (right - left) / count;
            for (int i = 0; i < count; i++)
            {
                Frame at = Frame.At(left + wide * (i + 0.5f), (bottom + top) * 0.5f, s.Vary(-0.018f, 0.018f));
                Joinery.Squared(s, piece, at, new Vector3(wide, top - bottom, deep + s.Vary(-0.02f, 0.02f)), t.Board, 1, 0.035f, saws);
            }
        }

        /// <summary>A band across both sides of a wall this deep, its middle at this height, a stud to each pale.</summary>
        public static void Band(Shape s, Frame piece, float left, float right, float y, float deep)
        {
            Strip(s, piece, left, right, y, deep * 0.5f);
            Strip(s, piece.Move(left + right, 0f, 0f).TurnY(180f), left, right, y, deep * 0.5f);
        }

        // On the side that faces -z.
        private static void Strip(Shape s, Frame piece, float left, float right, float y, float face)
        {
            const float sunk = 0.03f;
            float middle = (left + right) * 0.5f, wide = right - left;
            s.Box(Frame.At(middle, y, -face - (Plate - sunk) * 0.5f).In(piece), new Vector3(wide, High, Plate + sunk), Metal, 0);
            foreach (float way in new[] { 1f, -1f })
                s.Box(Frame.At(middle, y + way * High * 0.5f, -face - (LipOut - sunk) * 0.5f).In(piece), new Vector3(wide, Lip, LipOut + sunk), Metal, 0);
            int studs = Count(wide);
            for (int i = 0; i < studs; i++)
                Pyramid(s, Frame.At(left + wide * (i + 0.5f) / studs, y, -face - Plate).TurnX(-90f).In(piece));
        }

        private static void Pyramid(Shape s, Frame at) =>
            s.Lathe(at, new[] { new Vector2(Stud, -0.005f), new Vector2(0f, 0.05f) }, Metal, 4);

        /// <summary>A band all round a post, its middle at the frame, whose y runs along the post.</summary>
        public static void Collar(Shape s, Frame at, float wide, float deep)
        {
            s.Box(at, new Vector3(wide + Plate * 2f, High, deep + Plate * 2f), Metal, 0);
            foreach (float way in new[] { 1f, -1f })
                s.Box(at.Move(0f, way * High * 0.5f, 0f), new Vector3(wide + LipOut * 2f, Lip, deep + LipOut * 2f), Metal, 0);
            for (int i = 0; i < 4; i++)
                Pyramid(s, at.TurnY(i * 90f).Move(0f, 0f, (i % 2 == 0 ? deep : wide) * -0.5f - Plate).TurnX(-90f));
        }

        /// <summary>
        /// The game's pole laid from a to b, with its band: as much of its 4 m as the piece is long, the band too unless
        /// its share of the game's height is given.
        /// </summary>
        public static void Pole(Shape s, Timber t, Vector3 a, Vector3 b, float? banded = null)
        {
            Frame middle = Frame.Between(a, b, new Vector3(0f, 0f, 1f)), foot = new Frame(a, middle.X, middle.Y, middle.Z);
            Vector3 scale = new Vector3(0.45f, Vector3.Distance(a, b) * 0.25f, 0.45f);
            s.Borrow(Source, "New/wood_high", foot, scale, t.Board.Look);
            // The game's band sits a little above the middle; here in the middle, so a beam looks the same from both ends.
            float high = banded ?? scale.y;
            // Where the game's own sits, over the middle of the length.
            Frame band = foot.Move(0f, banded.HasValue ? scale.y * 2f - high * 2.5445f : -0.5445f * scale.y, 0f);
            s.Borrow(Source, "New/deco_high", band, new Vector3(scale.x, high, scale.z), metal);
        }
    }
}
