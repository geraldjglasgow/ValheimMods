using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Hidden;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// The two secret levers' shapes: a candlestick on a wall whose arm can be pulled down, and a short row of books between
    /// two ends, one of which tips out. What moves is the part named <see cref="Handle"/> (<see cref="SecretLever"/>); books and
    /// wax are the hidden bookcase's own.
    /// </summary>
    public static class LeverShapes
    {
        public const string Handle = "lever";

        /// <summary>The candlestick's hinge at the wall, and the wick's place on its arm.</summary>
        public static readonly Vector3 Hinge = new Vector3(0f, 0f, -0.05f), Wick = new Vector3(0f, 0.29f, -0.22f);

        /// <summary>The wall's face at z 0, the candle to the room (-z).</summary>
        public static void Candlestick(Shape s)
        {
            Swatch metal = Metal.Bronze.Swatch;
            s.Box(Frame.At(0f, 0f, -0.014f), new Vector3(0.13f, 0.34f, 0.03f), metal, 1, 0.01f);
            s.Box(Frame.At(0f, 0f, -0.035f), new Vector3(0.085f, 0.11f, 0.04f), metal, 1, 0.01f);
            foreach (float y in new[] { 0.13f, -0.13f })
                s.Lathe(Frame.At(0f, y, -0.028f).TurnX(-90f), new[] { new Vector2(0.02f, 0f), new Vector2(0.016f, 0.01f), new Vector2(0f, 0.014f) }, metal, 6);
            Arm(s.Node(Handle, Frame.At(Hinge)), metal);
            s.Collider(Frame.At(0f, 0.05f, -0.14f), new Vector3(0.18f, 0.46f, 0.28f));
            s.Snap("center", 0f, 0f, 0f);
        }

        private static void Arm(Shape s, Swatch metal)
        {
            const float z = -0.22f, cup = 0.03f;
            Vector3[] arm = { new Vector3(0f, 0f, 0.02f), new Vector3(0f, -0.035f, -0.06f), new Vector3(0f, -0.055f, -0.14f), new Vector3(0f, -0.03f, z + 0.015f), new Vector3(0f, cup, z) };
            s.Sweep(arm, t => Mathf.Lerp(0.024f, 0.018f, t), metal, 7);
            s.Lathe(Frame.At(0f, cup - 0.01f, z), new[] { new Vector2(0.015f, -0.02f), new Vector2(0.075f, 0.012f), new Vector2(0.08f, 0.028f), new Vector2(0.066f, 0.026f), new Vector2(0f, 0.014f) }, metal, 10);
            Curios.Candle(s, new Vector3(0f, cup, z), Wick.y - cup - 0.03f);
        }

        private const float Half = 0.36f, Board = 0.045f, High = 0.36f;

        /// <summary>Stands on a table, a shelf or a mantel; the books' backs to the room (-z).</summary>
        public static void Books(Shape s)
        {
            const float deep = 0.32f, gap = 0.142f, left = gap * -0.5f, end = Half - 0.025f;
            s.Box(Frame.At(0f, Board * 0.5f, 0f), new Vector3(Half * 2f + 0.04f, Board, deep), Swatches.DarkTimber, 0, 0.012f);
            foreach (float side in new[] { 1f, -1f })
                s.Box(Frame.At(side * Half, High * 0.36f, 0f), new Vector3(0.05f, High * 0.72f, deep - 0.05f), Swatches.TimberBoard, 1, 0.012f);
            // The bookcase's rows stand toward its front: a part of its own brings them back to the middle.
            Shape row = s.Node("row", Frame.At(0f, Board, -Row));
            BookRow.Fill(row, -end, left, 0f, High);
            BookRow.Fill(row, -left, end, 0f, High);
            BookRow.Fill(s.Node(Handle, Frame.At(0f, Board, -Row)), left, -left, 0f, High);
            s.Collider(Frame.At(0f, High * 0.46f, 0f), new Vector3(Half * 2f + 0.04f, High * 0.92f, deep));
            s.Snap("bottom", 0f, 0f, 0f);
        }

        // Where a row's middle lies in the bookcase.
        private const float Row = BookcaseShape.Front + 0.19f;
    }
}
