using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// One of the game's metals as a building material: how it looks forged, what it is bought with and where it is worked,
    /// and how strong its parts are, with the game's own iron gate (2000) and flametal gate (3000) as the marks.
    /// </summary>
    public sealed class Metal
    {
        private Metal(string key, string item, string station, float health, Swatch swatch)
        {
            (Key, Item, Station, Health, Swatch) = (key, item, station, health, swatch);
        }

        /// <summary>Its part of a prefab name (a save key).</summary>
        public string Key { get; }
        public string Item { get; }
        public string Station { get; }

        /// <summary>The health of a gate or a grate of it; bars have half, small things a tenth.</summary>
        public float Health { get; }
        public Swatch Swatch { get; }

        /// <summary>The key of its name's word.</summary>
        public string Word => "ebp_metal_" + Key.ToLowerInvariant();

        public static readonly Metal Copper = new Metal("Copper", "Copper", PieceDef.Forge, 1000f, Forged("copper", new Color(1.7f, 1.12f, 0.8f), 0.55f));
        public static readonly Metal Bronze = new Metal("Bronze", "Bronze", PieceDef.Forge, 1250f, Forged("bronze", new Color(1.65f, 1.22f, 0.68f), 0.55f));
        public static readonly Metal Iron = new Metal("Iron", "Iron", PieceDef.Forge, 2000f, Swatches.Iron);
        public static readonly Metal Silver = new Metal("Silver", "Silver", PieceDef.Forge, 2250f, Forged("silver", new Color(1.45f, 1.56f, 1.86f), 0.62f));
        public static readonly Metal BlackMetal = new Metal("BlackMetal", "BlackMetal", PieceDef.Forge, 2500f, Forged("blackmetal", new Color(0.4f, 0.72f, 0.42f), 0.6f));
        public static readonly Metal Flametal = new Metal("Flametal", "FlametalNew", PieceDef.BlackForge, 3000f,
            new Swatch(Look.Of("flametal_gate", "flametalgate_mat", "flametalgateBroken_mat"), Rect.MinMaxRect(0.4f, 0.02f, 0.98f, 0.98f), true, 2f, 1.2f));
        public static readonly Metal Bloodgold = new Metal("Bloodgold", "Gold", PieceDef.BlackForge, 3500f,
            new Swatch(Look.Of("bar_gold_stack", "BloodGoldBar_mat"), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 2f, 2f, true));

        /// <summary>From the first the player finds to the last.</summary>
        public static readonly Metal[] All = { Copper, Bronze, Iron, Silver, BlackMetal, Flametal, Bloodgold };

        // The game's forged iron in the metal's colour: the hammer marks, the rain and the snow of the game's own metalwork.
        private static Swatch Forged(string name, Color tint, float smooth) =>
            new Swatch(Look.Tinted("ebp_" + name, Looks.Iron, tint, 0.75f, smooth), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 2f, 2f, true);
    }
}