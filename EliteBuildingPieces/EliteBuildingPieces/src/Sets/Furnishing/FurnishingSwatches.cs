using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// The stretches of the game's furniture textures this set is made of, measured from its oak table, preparation
    /// table, cartography table, barrel and resin candle, so the new furniture stands beside the game's as one family.
    /// </summary>
    public static class FurnishingSwatches
    {
        private static readonly Look oak = Look.Of("piece_table_oak", "Table_oak_mat", "Table_oak_worn_mat");
        private static readonly Look leather = Look.Of("piece_preptable", "preptable_MAT", "preptable_broken_MAT");
        private static readonly Look map = Look.Of("piece_cartographytable", "Cartographer_mat", "Cartographer_worn_mat");
        private static readonly Look barrel = Look.Of("piece_chest_barrel", "barrelplayer_mat");
        private static readonly Look wax = Look.Of("Candle_resin", "candle_mat");

        /// <summary>The long heavy table's dark, tarred oak (frames and posts).</summary>
        public static readonly Swatch DarkOak = new Swatch(oak, Rect.MinMaxRect(0.01f, 0.02f, 0.35f, 0.98f), true, 3f, 1f);

        /// <summary>Its worn, lighter oak (shelves, boards, rails).</summary>
        public static readonly Swatch LightOak = new Swatch(oak, Rect.MinMaxRect(0.56f, 0.02f, 0.99f, 0.98f), true, 3f, 1.3f);

        /// <summary>The barrel's bright hoop steel.</summary>
        public static readonly Swatch Steel = new Swatch(barrel, Rect.MinMaxRect(0.68f, 0.03f, 0.98f, 0.97f), true, 1f, 0.4f);

        /// <summary>Dark iron for bars, links and hoops, a little finer than the kit's.</summary>
        public static readonly Swatch Forged = new Swatch(Looks.Iron, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 1f, 1f);

        /// <summary>Resin wax.</summary>
        public static readonly Swatch Wax = new Swatch(wax, Rect.MinMaxRect(0.02f, 0.05f, 0.4f, 0.95f), true, 0.5f, 0.25f);

        /// <summary>Tallow, paler than resin wax (the strip the resin candle's wick is painted from).</summary>
        public static readonly Swatch Tallow = new Swatch(wax, Rect.MinMaxRect(0.86f, 0.53f, 0.905f, 0.95f), true, 0.5f, 0.25f);

        /// <summary>The map's bare parchment edge.</summary>
        public static readonly Swatch Parchment = new Swatch(map, Rect.MinMaxRect(0.03f, 0.62f, 0.09f, 0.95f), true, 0.5f, 0.1f);

        /// <summary>Pale leaves of a closed book.</summary>
        public static readonly Swatch Pages = new Swatch(leather, Rect.MinMaxRect(0.03f, 0.05f, 0.46f, 0.88f), false, 0.6f, 0.6f);

        /// <summary>The covers a book can have.</summary>
        public static readonly Swatch[] Covers =
        {
            Cover(0.78f, 0.72f, 0.985f, 0.985f), Cover(0.72f, 0.03f, 0.97f, 0.3f), Cover(0.75f, 0.44f, 0.845f, 0.64f),
            Cover(0.535f, 0.54f, 0.715f, 0.63f), Cover(0.515f, 0.835f, 0.64f, 0.94f), Cover(0.665f, 0.815f, 0.745f, 0.985f),
        };

        private static Swatch Cover(float left, float bottom, float right, float top) =>
            new Swatch(leather, Rect.MinMaxRect(left, bottom, right, top), true, 0.3f, 0.25f);
    }
}
