using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hidden
{
    /// <summary>What stands between the books: a skull (the game's own), stubs of candle and corked bottles.</summary>
    public static class Curios
    {
        public static readonly Swatch Red = Glass(0.56f, 0.57f, 0.62f, 0.60f), Green = Glass(0.66f, 0.12f, 0.72f, 0.24f);

        private static readonly Swatch wax = Glass(0.56f, 0.66f, 0.62f, 0.72f), cork = Glass(0.03f, 0.37f, 0.30f, 0.44f);

        private static Swatch Glass(float left, float low, float right, float high) =>
            new Swatch(BookRow.Old, Rect.MinMaxRect(left, low, right, high), true, 0.3f, 0.3f);

        // Turned to look out at the room, a little aside.
        public static void Skull(Shape s, Vector3 at) =>
            s.Borrow("Skull1", "fi_vil_combs_props_bone_skull", Frame.At(at).TurnY(105f), new Vector3(1.05f, 1.05f, 1.05f));

        public static void Candle(Shape s, Vector3 at, float tall)
        {
            s.Lathe(Frame.At(at), new[] { new Vector2(0.052f, 0f), new Vector2(0.042f, 0.03f), new Vector2(0.04f, tall - 0.02f), new Vector2(0.028f, tall), new Vector2(0f, tall - 0.01f) }, wax, 8);
            s.Beam(at + new Vector3(0f, tall - 0.02f, 0f), at + new Vector3(0.004f, tall + 0.025f, 0f), 0.009f, 0.009f, cork, 0f);
        }

        public static void Potion(Shape s, Vector3 at, Swatch glass, float size)
        {
            Vector2[] bottle =
            {
                new Vector2(0.055f, 0f), new Vector2(0.085f, 0.04f), new Vector2(0.085f, 0.1f), new Vector2(0.03f, 0.16f),
                new Vector2(0.028f, 0.2f), new Vector2(0.038f, 0.205f), new Vector2(0.038f, 0.22f), new Vector2(0f, 0.22f),
            };
            s.Lathe(Frame.At(at), System.Array.ConvertAll(bottle, p => p * size), glass, 9);
            s.Lathe(Frame.At(at + new Vector3(0f, 0.2f * size, 0f)), new[] { new Vector2(0.024f, 0f), new Vector2(0.027f, 0.05f), new Vector2(0f, 0.052f) }, cork, 7);
        }
    }
}