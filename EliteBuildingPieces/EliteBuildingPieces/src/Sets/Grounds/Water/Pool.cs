using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// Still water in a basin: the disc and the material of the game's own hot tub, as a part of its own (<see cref="WaterLook"/>
    /// moves its ripples), over a dark bottom, so a shallow basin looks deep and the ground never shows through.
    /// </summary>
    public static class Pool
    {
        public const string Node = "water";
        private static readonly Look Water = Look.Of("piece_bathtub", "water_hottub");
        private static readonly Swatch Depth = new Swatch(Looks.DarkWood, Rect.MinMaxRect(0.36f, 0.3f, 0.41f, 0.35f), true, 4f, 4f);

        /// <summary>Water of this radius at this height; the name begins with <see cref="Node"/>.</summary>
        public static void Lay(Shape s, string name, float radius, float height, float deep)
        {
            s.Disc(Frame.At(0f, height - deep, 0f), radius, Depth, 16);
            Shape water = s.Node(name, Frame.At(0f, height, 0f));
            water.Borrow("piece_bathtub", "water/WaterSurface", Frame.Identity, new Vector3(radius, 1f, radius), Water);
        }
    }
}
