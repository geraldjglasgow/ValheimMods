using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>
    /// The stuff the monuments are cut from, beside the kit's swatches: the plain part of the game's boss stone textures
    /// (the grey rock its standing stones and runestones share, mossy on top), and the pigment rubbed into carved runes.
    /// </summary>
    public static class Rock
    {
        /// <summary>Grey standing stone: the right of Eikthyr's boss stone texture, clear of his picture; its streaks lie level.</summary>
        public static readonly Swatch Standing =
            new Swatch(Look.Of("BossStone_Eikthyr", "bossstone_eikthyr"), Rect.MinMaxRect(0.42f, 0.01f, 0.99f, 0.45f), true, 2.2f, 2.9f);

        /// <summary>The same rock laid finer, for faces.</summary>
        public static readonly Swatch Face = Standing.Scaled(0.7f);

        /// <summary>Black marble, for the Queen of the Mistlands.</summary>
        public static readonly Swatch BlackMarble = Tiled(Look.Of("blackmarble_1x1", "blackmarble", "blackmarble_worn"), 2.6f);

        /// <summary>The Ashlands' grausten, for Fader.</summary>
        public static readonly Swatch Grausten = Tiled(Look.Of("Piece_grausten_pillarbase_small", "Grausten_mat", "Grausten_Broken_mat"), 2f);

        /// <summary>The blue-grey stone of the Deep North's own Jotun statues.</summary>
        public static readonly Swatch Jotun = Tiled(Look.Of("Morkhalla_StatuePieceFace", "JotunStatues_mat"), 2.4f);

        /// <summary>
        /// Black marble, Jotun stone and iron for round work, whose swatch goes once round: a strip of each, as the kit lays
        /// a tiling one round dozens of times.
        /// </summary>
        public static readonly Swatch BlackMarbleRound = Strip(BlackMarble.Look, 2.6f), JotunRound = Strip(Jotun.Look, 2.4f), IronRound = Strip(Looks.Iron, 1f);

        /// <summary>The Elder's own mossy hide, its strands running up it.</summary>
        public static readonly Swatch Mossy =
            new Swatch(Look.Of("TrophyTheElder", "Elder_mat"), Rect.MinMaxRect(0.35f, 0.14f, 0.465f, 0.41f), true, 1.5f, 0.5f);

        private static Swatch Strip(Look look, float metres) => new Swatch(look, Rect.MinMaxRect(0.1f, 0.05f, 0.4f, 0.95f), true, metres * 0.9f, metres * 0.3f);

        private static Swatch Tiled(Look look, float metres) => new Swatch(look, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, metres, metres, true);

        /// <summary>Matte red for carved runes: the plain red weave of the game's jute carpet, its edges left out.</summary>
        public static readonly Swatch Pigment =
            new Swatch(Look.Of("jute_carpet", "jute_carpet"), Rect.MinMaxRect(0.08f, 0.04f, 0.92f, 0.26f), false, 1.2f, 0.32f);
    }
}
