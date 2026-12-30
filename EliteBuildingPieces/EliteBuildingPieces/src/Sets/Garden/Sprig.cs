using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Garden
{
    /// <summary>
    /// One picture of leaves or flowers cut out of a game material: where it lies in the texture and how big it is in metres,
    /// at the coarseness the game draws it. The hedges wear the game's own bush, yellowed as the plains' bush when damaged;
    /// the vines and flowers are those wound round the midsummer pole.
    /// </summary>
    internal sealed class Sprig
    {
        /// <summary>The bush's leaves: a plant's material, which moves in the wind (<see cref="Calm"/> holds it still enough for a hedge).</summary>
        public static readonly Look Bush = Look.Of("Bush01", "Bush01", "Bush01_heath", "Bush01_heath");

        private static readonly Look wreath = Look.Of("piece_maypole", "Midsummerpole_mat");

        public static readonly Sprig Leaves = new Sprig(Bush, 0.11f, 0.09f, 0.9f, 0.89f, 0.78f, 0.78f, 0.06f);

        /// <summary>A dense clump with a few small flowers in it, and the long band of leaves.</summary>
        public static readonly Sprig Clump = new Sprig(wreath, 0.03f, 0.625f, 0.37f, 0.97f, 0.86f, 0.86f, 0.14f, true);
        public static readonly Sprig Band = new Sprig(wreath, 0.045f, 0.305f, 0.955f, 0.54f, 2.2f, 0.57f, 0.05f);

        /// <summary>The bare stems that climb.</summary>
        public static readonly Sprig Stems = new Sprig(wreath, 0.235f, 0.557f, 0.955f, 0.612f, 1.6f, 0.13f, 0f);

        public static readonly Sprig Yellow = new Sprig(wreath, 0.64f, 0.903f, 0.727f, 0.983f, 0.15f, 0.14f, 0.03f);
        public static readonly Sprig White = new Sprig(wreath, 0.833f, 0.9f, 0.932f, 0.985f, 0.17f, 0.15f, 0.03f);

        private readonly Rect area;

        private Sprig(Look look, float left, float bottom, float right, float top, float wide, float high, float cup, bool rounded = false)
        {
            (Look, area, Size, Cup, Rounded) = (look, Rect.MinMaxRect(left, bottom, right, top), new Vector2(wide, high), cup, rounded);
        }

        public Look Look { get; }

        /// <summary>How wide and high it is at its own scale.</summary>
        public Vector2 Size { get; }

        /// <summary>How far its middle stands out over its edge, at its own scale.</summary>
        public float Cup { get; }

        /// <summary>Its picture fills its corners too: cut off, so that turned any way round it stays a round clump.</summary>
        public bool Rounded { get; }

        /// <summary>The texture coordinate of a point of the picture: 0 to 1 across and up it.</summary>
        public Vector2 At(float across, float up) => new Vector2(area.xMin + across * area.width, area.yMin + up * area.height);
    }
}
