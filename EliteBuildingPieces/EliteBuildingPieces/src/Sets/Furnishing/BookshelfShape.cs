using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// The bookshelf's look: a dark oak case, 1 m wide and 2 m high, its front toward -z, with four shelves of uneven
    /// books, some leaning, some lying in piles, a scroll and a skull.
    /// </summary>
    public static class BookshelfShape
    {
        private const float Half = 0.5f, Side = 0.08f, Inside = Half - Side, Deep = 0.36f, Back = 0.15f;
        private static readonly float[] shelves = { 0.13f, 0.58f, 1.02f, 1.46f };

        public static void Shelf(Shape s)
        {
            Case(s);
            Standing(s, shelves[0], -Inside, 0.1f, 0.33f);
            Pile(s, shelves[0], 0.25f, 3);
            Skull(s, new Vector3(-0.27f, shelves[1], 0f));
            Standing(s, shelves[1], -0.1f, Inside, 0.3f);
            Standing(s, shelves[2], -Inside, 0.3f, 0.32f);
            Pile(s, shelves[3], -0.23f, 2);
            Scroll(s, new Vector3(-0.23f, shelves[3] + 0.155f, -0.02f));
            Standing(s, shelves[3], 0f, Inside, 0.29f);
            s.Collider(Frame.At(0f, 1f, 0f), new Vector3(1f, 2f, Deep));
        }

        private static void Case(Shape s)
        {
            foreach (float x in new[] { -Half + Side * 0.5f, Half - Side * 0.5f })
                s.Box(Frame.At(x, 0.97f, 0f), new Vector3(Side, 1.94f, Deep), FurnishingSwatches.DarkOak, 1, 0.018f);
            const float board = Inside * 2f / 3f;
            for (int i = 0; i < 3; i++)
                s.Box(Frame.At((i - 1) * board, 0.985f, Back + s.Vary(0f, 0.008f)), new Vector3(board, 1.9f, 0.035f), FurnishingSwatches.LightOak, 1, 0.008f);
            foreach (float y in shelves)
                s.Box(Frame.At(0f, y - 0.03f, -0.01f), new Vector3(Inside * 2f + 0.02f, 0.06f, Deep - 0.05f), FurnishingSwatches.LightOak, 0, 0.012f);
            s.Box(Frame.At(0f, 0.045f, -0.14f), new Vector3(Inside * 2f + 0.02f, 0.09f, 0.05f), FurnishingSwatches.DarkOak, 0, 0.01f);
            s.Box(Frame.At(0f, 1.955f, -0.01f), new Vector3(1f, 0.09f, Deep + 0.06f), FurnishingSwatches.DarkOak, 0, 0.025f);
        }

        // Books upright from one side of the shelf to the other; the last ones have room and lean on the rest.
        private static void Standing(Shape s, float y, float from, float to, float tall)
        {
            float x = from + 0.004f;
            while (true)
            {
                float wide = s.Vary(0.045f, 0.085f), high = tall * s.Vary(0.72f, 1f), deep = s.Vary(0.19f, 0.23f);
                if (x + wide > to - 0.07f)
                    break;
                Upright(s, Frame.At(x + wide * 0.5f, y, s.Vary(-0.02f, 0.01f)), wide, high, deep);
                x += wide + 0.003f;
            }
            const float lean = 13f;
            Frame foot = Frame.At(x + 0.055f + 0.02f, y, 0f).TurnZ(lean);
            Upright(s, foot.Move(0f, 0.012f, 0f), 0.05f, tall * 0.8f, 0.2f);
        }

        // Its back toward the room, the back's edges rounded off, on some a pair of raised bands.
        private static void Upright(Shape s, Frame foot, float wide, float high, float deep)
        {
            Swatch cover = Cover(s);
            Vector3 size = new Vector3(wide, high, deep);
            float round = wide * 0.3f;
            Solid book = Solid.Box(size);
            foreach (float side in new[] { -1f, 1f })
                book.Cut(new Vector3(side * (wide * 0.5f - round), 0f, -deep * 0.5f), new Vector3(side, 0f, -1f));
            s.Add(book, foot.Move(0f, high * 0.5f, 0f), cover);
            s.Box(foot.Move(0f, high * 0.5f + 0.002f, 0.004f), new Vector3(wide - 0.018f, high, deep - 0.02f), FurnishingSwatches.Pages, 0);
            if (wide < 0.062f)
                return;
            foreach (float up in new[] { 0.2f, 0.78f })
                s.Box(foot.Move(0f, high * up, -deep * 0.5f), new Vector3(wide * 0.5f, 0.016f, 0.012f), FurnishingSwatches.Covers[5], 0);
        }

        // Lying books, each turned a little, their leaves or their backs toward the room.
        private static void Pile(Shape s, float y, float x, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float thick = s.Vary(0.055f, 0.075f), wide = s.Vary(0.27f, 0.3f) - i * 0.015f, deep = s.Vary(0.2f, 0.23f);
                Frame at = Frame.At(x, y + thick * 0.5f, 0f).TurnY(s.Vary(-9f, 9f));
                Swatch cover = Cover(s);
                float board = 0.012f;
                s.Box(at.Move(0f, thick * 0.5f - board * 0.5f, 0f), new Vector3(wide, board, deep), cover, 0);
                s.Box(at.Move(0f, -thick * 0.5f + board * 0.5f, 0f), new Vector3(wide, board, deep), cover, 0);
                s.Box(at.Move(0f, 0f, 0.004f), new Vector3(wide - 0.02f, thick - board * 2f + 0.002f, deep - 0.02f), FurnishingSwatches.Pages, 0);
                if (i % 2 == 0)
                    s.Box(at.Move(0f, 0f, -deep * 0.5f + 0.006f), new Vector3(wide, thick - 0.004f, 0.013f), cover, 0);
                y += thick + 0.002f;
            }
        }

        private static void Scroll(Shape s, Vector3 at)
        {
            Vector3 way = new Vector3(0.15f, 0f, 0.03f);
            s.Log(at - way, at + way, 0.03f, 0.03f, FurnishingSwatches.Parchment, 8);
            s.Log(at - way * 0.12f, at + way * 0.12f, 0.034f, 0.034f, FurnishingSwatches.Covers[0], 8);
        }

        private static void Skull(Shape s, Vector3 at) =>
            s.Borrow("TrophySkeleton", "attach/model", Frame.At(at.x, at.y + 0.15f, at.z).TurnY(195f), new Vector3(0.95f, 0.95f, 0.95f));

        private static Swatch Cover(Shape s) => FurnishingSwatches.Covers[s.Random.Next(FurnishingSwatches.Covers.Length)];
    }
}
