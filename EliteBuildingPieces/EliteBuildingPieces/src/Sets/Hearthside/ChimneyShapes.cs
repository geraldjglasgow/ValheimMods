using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>
    /// The chimney's stone sections, 0.9 m square, stacked by the snap point on their axis: plain lengths, two that wear a
    /// sloped stone skirt over the roof they pass through (26 and 45 degrees), and the cap with its openings.
    /// </summary>
    public static class ChimneyShapes
    {
        public const float CapHeight = 0.9f, LidHalf = 0.66f, CapOpening = 0.42f;

        public static void Tall(Shape s) => Plain(s, 2f);

        public static void Short(Shape s) => Plain(s, 1f);

        private static void Plain(Shape s, float height)
        {
            Masonry.Shaft(s, height);
            s.Collider(Frame.At(0f, height * 0.5f, 0f), new Vector3(Masonry.Outer * 2f, height, Masonry.Outer * 2f));
            Masonry.Stack(s, 0f, height);
        }
        /// <summary>For the 26 degree roof: it rises 1 m over the 2 m of a roof piece.</summary>
        public static void Roof26(Shape s) => ThroughRoof(s, 26.565f, 0.5f);

        /// <summary>For the 45 degree roof: 2 m over 2 m.</summary>
        public static void Roof45(Shape s) => ThroughRoof(s, 45f, 1f);

        // The skirt lies on the roof piece that stays in place, its high side toward -z like the game's roofs, thick enough
        // to stand proud of the thatch (0.43 m over the roof's line beside the chimney) and to reach down to the boards.
        private static void ThroughRoof(Shape s, float slope, float y)
        {
            Plain(s, 2f);
            Frame skirt = Frame.At(0f, y, 0f).TurnX(slope);
            float stretch = 1f / Mathf.Cos(slope * Mathf.Deg2Rad);
            Vector3 size = new Vector3(1.42f, 0.36f, 1.6f * stretch);
            Masonry.Slab(s, skirt.Move(0f, 0.18f, 0f), size);
            Masonry.Slab(s, skirt.Move(0f, 0.38f, 0f), new Vector3(1.24f, 0.2f, 1.2f * stretch));
            s.Collider(skirt.Move(0f, 0.18f, 0f), size);
        }

        /// <summary>A collar, four stubby posts and a heavy lid: the smoke leaves under it, the rain does not come in.</summary>
        public static void Cap(Shape s)
        {
            Masonry.Slab(s, Frame.At(0f, 0.09f, 0f), new Vector3(1.08f, 0.2f, 1.08f));
            s.Box(Frame.At(0f, 0.19f, 0f), new Vector3(0.6f, 0.03f, 0.6f), Masonry.Cinders);
            foreach (float x in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -1f, 1f })
                    s.Box(Frame.At(x * 0.37f, 0.4f, z * 0.37f).TurnY(s.Vary(-5f, 5f)), new Vector3(0.22f, 0.46f, 0.22f), Swatches.Stone, 1, 0.03f);
            }
            Masonry.Block(s, Frame.At(0f, 0.7f, 0f), new Vector3(LidHalf * 2f - 0.1f, 0.2f, LidHalf * 2f - 0.1f));
            Masonry.Slab(s, Frame.At(0f, 0.84f, 0f).TurnY(4f), new Vector3(0.8f, 0.14f, 0.8f));
            s.Collider(Frame.At(0f, 0.3f, 0f), new Vector3(0.95f, 0.6f, 0.95f));
            s.Collider(Frame.At(0f, 0.7f, 0f), new Vector3(LidHalf * 2f, 0.2f, LidHalf * 2f));
            s.Snap("bottom", 0f, 0f, 0f);
        }
    }
}