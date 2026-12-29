using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// The pantry shelves' look: an open oak stand, 2 m wide and high, its front toward -z, with three shelves of four
    /// places. Each place is a bare node (<c>place_0</c>.. in the order they fill: eye height first) on its shelf,
    /// where <see cref="PantryView"/> sets the food.
    /// </summary>
    public static class PantryShape
    {
        public const int Places = 12;
        public const string PlaceName = "place_";

        /// <summary>The room at a place: an item is made smaller to fit it.</summary>
        public static readonly Vector3 Room = new Vector3(0.38f, 0.4f, 0.36f);

        private const float Post = 0.93f, Deep = 0.19f, Pitch = 0.43f, Thick = 0.07f;
        private const int Across = 4;
        private static readonly float[] shelves = { 1.27f, 0.74f, 0.21f };

        public static void Stand(Shape s)
        {
            foreach (float x in new[] { -Post, Post })
                Side(s, x);
            foreach (float y in shelves)
                Shelf(s, y);
            Top(s);
            // One box: the chest opens wherever a player looks at it, between the shelves too.
            s.Collider(Frame.At(0f, 0.97f, 0f), new Vector3(2f, 1.94f, 0.5f));
            for (int i = 0; i < Places; i++)
                s.Node(PlaceName + i, Frame.At((i % Across - (Across - 1) * 0.5f) * Pitch, shelves[i / Across] + 0.002f, -0.02f));
        }

        // Two posts joined by short rungs under the shelves.
        private static void Side(Shape s, float x)
        {
            foreach (float z in new[] { -Deep, Deep })
                s.Beam(new Vector3(x, 0f, z), new Vector3(x, 1.88f, z), 0.12f, 0.12f, FurnishingSwatches.DarkOak, 0.02f);
            foreach (float y in shelves)
                s.Beam(new Vector3(x, y - Thick - 0.03f, -Deep), new Vector3(x, y - Thick - 0.03f, Deep), 0.08f, 0.08f, FurnishingSwatches.DarkOak, 0.012f);
        }

        // Two boards with uneven edges, and a slat behind so nothing falls off the back.
        private static void Shelf(Shape s, float y)
        {
            const float board = 0.225f;
            foreach (float z in new[] { -board * 0.5f, board * 0.5f })
                s.Box(Frame.At(0f, y - Thick * 0.5f + (z > 0f ? -0.004f : 0f), z), new Vector3(1.86f, Thick, board), FurnishingSwatches.LightOak, 0, 0.014f);
            s.Box(Frame.At(0f, y + 0.1f, Deep + 0.02f), new Vector3(1.76f, 0.1f, 0.035f), FurnishingSwatches.LightOak, 0, 0.01f);
        }

        private static void Top(Shape s)
        {
            foreach (float z in new[] { -0.135f, 0.135f })
                s.Box(Frame.At(0f, 1.9f + (z > 0f ? 0.004f : 0f), z), new Vector3(2f, 0.08f, 0.27f), FurnishingSwatches.DarkOak, 0, 0.02f);
            s.Beam(new Vector3(-0.87f, 1.78f, -Deep), new Vector3(0.87f, 1.78f, -Deep), 0.12f, 0.07f, FurnishingSwatches.DarkOak, 0.015f);
            s.Beam(new Vector3(-0.87f, 1.78f, Deep), new Vector3(0.87f, 1.78f, Deep), 0.12f, 0.07f, FurnishingSwatches.DarkOak, 0.015f);
            foreach (float side in new[] { -1f, 1f })
                s.Beam(new Vector3(side * 0.9f, 1.5f, -Deep), new Vector3(side * 0.66f, 1.76f, -Deep), 0.08f, 0.06f, FurnishingSwatches.DarkOak, 0.014f);
        }
    }
}
