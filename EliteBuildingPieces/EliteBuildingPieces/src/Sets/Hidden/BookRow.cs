using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hidden
{
    /// <summary>
    /// Rows of thick old books in four colours of leather, uneven in height, depth and lean, and small lying stacks. All
    /// of it, and the skull, candles and bottles beside it (<see cref="Curios"/>), is one picture of the game's: the one
    /// its crypt skulls wear, which also holds candles and coloured cloth.
    /// </summary>
    public static class BookRow
    {
        public static readonly Look Old = Look.Of("Skull1", "darkland_skull1");

        private static readonly Swatch[] covers =
        {
            Cover(0.760f, 0.05f, 0.855f, 0.31f), Cover(0.645f, 0.11f, 0.735f, 0.30f), Cover(0.512f, 0.03f, 0.565f, 0.24f),
            new Swatch(Old, Rect.MinMaxRect(0.03f, 0.37f, 0.30f, 0.44f), false, 0.7f, 0.25f),
        };

        private static readonly Swatch pages = new Swatch(Old, Rect.MinMaxRect(0.87f, 0.69f, 0.95f, 0.735f), false, 0.4f, 0.2f);

        private static Swatch Cover(float left, float low, float right, float high) =>
            new Swatch(Old, Rect.MinMaxRect(left, low, right, high), true, 0.45f, 0.25f);

        /// <summary>Books standing on a shelf from one side to the other, under the shelf above.</summary>
        public static void Fill(Shape s, float left, float right, float shelf, float above)
        {
            float x = left + 0.012f;
            int last = -1;
            while (true)
            {
                float thick = s.Vary(0.065f, 0.115f);
                if (x + thick > right - 0.01f)
                    return;
                int cover = s.Random.Next(covers.Length);
                last = cover = cover == last ? (cover + 1) % covers.Length : cover;
                float tall = (above - shelf) * s.Vary(0.68f, 0.9f), deep = s.Vary(0.22f, 0.27f);
                Book(s, Frame.At(x + thick * 0.5f, shelf + tall * 0.5f, BookcaseShape.Front + 0.06f + deep * 0.5f + s.Vary(0f, 0.03f)), new Vector3(thick, tall, deep), covers[cover]);
                x += thick + 0.004f;
            }
        }

        /// <summary>A few books lying on each other.</summary>
        public static void Lying(Shape s, float x, float shelf, int count)
        {
            float y = shelf;
            for (int i = 0; i < count; i++)
            {
                float thick = s.Vary(0.06f, 0.085f);
                Frame flat = Frame.At(x + s.Vary(-0.02f, 0.02f), y + thick * 0.5f, BookcaseShape.Middle - 0.02f).TurnY(s.Vary(-9f, 9f)).TurnZ(90f);
                Book(s, flat, new Vector3(thick, 0.36f - i * 0.03f, 0.25f), covers[(i * 2 + 1) % covers.Length]);
                y += thick;
            }
        }

        // A block with a rounded back to the room (-z), and the pages' edge laid on its head.
        private static void Book(Shape s, Frame at, Vector3 size, Swatch cover)
        {
            Solid block = Solid.Box(size);
            float round = size.x * 0.22f;
            foreach (float side in new[] { -1f, 1f })
                block.Cut(new Vector3(side * (size.x * 0.5f - round), 0f, size.z * -0.5f), new Vector3(side, 0f, -1f));
            s.Add(block, at, cover);
            s.Box(at.Move(0f, size.y * 0.5f, 0.012f), new Vector3(size.x - 0.022f, 0.005f, size.z - 0.03f), pages, 2);
        }
    }
}