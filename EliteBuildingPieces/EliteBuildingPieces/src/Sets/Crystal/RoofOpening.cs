using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// One roof tile of the game's with an opening in it, for a skylight or a dormer: its slope, the opening's lower and upper
    /// edge, and the boards and covering round that, in the stuff of the roof it goes with (<see cref="SkylightStuff"/>).
    /// </summary>
    public readonly struct RoofOpening
    {
        /// <summary>Half the opening's width, to the middle of what frames it.</summary>
        public const float Half = 0.8f;

        private readonly float length, eave;

        /// <summary>A tile by its slope, the height of its middle and half its length up the slope; the opening and the eave in metres up it.</summary>
        public RoofOpening(float degrees, float middle, float length, float low, float high, float eave)
        {
            (At, this.length, Low, High, this.eave) = (Frame.At(0f, middle, 0f).TurnX(degrees - 90f), length, low, high, eave);
        }

        /// <summary>x across the roof, y up its slope, z out of it.</summary>
        public Frame At { get; }
        public float Low { get; }
        public float High { get; }

        /// <summary>From the pivot's line to the tile's lower and upper end.</summary>
        public float Bottom => -length;
        public float Top => length;

        /// <summary>The tile's four corners to snap by, its foot at this height.</summary>
        public static void Snaps(Shape s, float foot)
        {
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, 1f, -1f);
                s.Snap("bottom", x, foot, 1f);
            }
        }

        /// <summary>The boards or slabs one sees from inside: above and below the opening, and one down each side of it.</summary>
        public void Deck(Shape s, SkylightStuff stuff)
        {
            const float thick = 0.1f, side = 1f - Half;
            float board = 2f / stuff.DeckBoards;
            for (int i = 0; i < stuff.DeckBoards; i++)
            {
                float x = -1f + board * (i + 0.5f);
                Board(s, stuff.Deck, x, board, High, length + 0.03f, thick + s.Vary(-0.008f, 0.008f));
                Board(s, stuff.Deck, x, board, -length - 0.03f, Low, thick + s.Vary(-0.008f, 0.008f));
            }
            Board(s, stuff.Deck, -1f + side * 0.5f, side, Low, High, thick);
            Board(s, stuff.Deck, 1f - side * 0.5f, side, Low, High, thick);
        }

        private void Board(Shape s, Swatch swatch, float x, float width, float low, float high, float thick) =>
            s.Add(TimberCasing.Plank(new Vector3(width, high - low, thick), 1, 0.014f), At.Move(x, (low + high) * 0.5f, 0f), swatch);

        /// <summary>
        /// Over the boards: below the opening the covering of the roof it goes with, lapping over the tile below; above it,
        /// under the lap of the tile above, plain boards of the same; and narrow ones down the sides. The frame round the
        /// opening is this wide.
        /// </summary>
        public void Covering(Shape s, SkylightStuff stuff, float frame)
        {
            float low = High + frame * 0.5f - 0.02f, high = length + 0.02f;
            stuff.Cover(s, At, Low - frame * 0.5f + 0.02f, eave);
            for (int i = 0; i < 4; i++)
                s.Add(TimberCasing.Plank(new Vector3(0.5f, high - low, 0.05f), 1, 0.012f), At.Move(-0.75f + 0.5f * i, (low + high) * 0.5f, 0.072f + s.Vary(-0.006f, 0.006f)), stuff.Skin);
            foreach (float side in new[] { -1f, 1f })
                s.Add(TimberCasing.Plank(new Vector3(0.14f, High - Low + 0.1f, 0.06f), 1, 0.012f), At.Move(side * 0.925f, (Low + High) * 0.5f, 0.078f), stuff.Skin);
        }
    }
}
