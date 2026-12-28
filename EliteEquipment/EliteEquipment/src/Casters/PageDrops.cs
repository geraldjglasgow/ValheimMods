using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Which page a creature or a chest gives (features/casters.md, "The spellbook", "Where pages come from"): one of the
    /// loot pages (<see cref="Spell.Loot"/>: never a boss's), <see cref="OwnBiome"/> of the time from the source's own
    /// biome, else from the biomes before it, each as likely as the other (a fixed share, so the late biomes' own pages do
    /// not drown among all the earlier ones). The biome is the world's at the source's x and z, so a
    /// dungeon (built high above its entrance) counts as the biome outside it; the sea counts as the Mountains (a sailing
    /// tier). Asked on the machine that makes the game's own loot, so every player finds the same item.
    /// </summary>
    public static class PageDrops
    {
        private const float OwnBiome = 0.6f;

        public static bool Roll(float chance) => Random.value < chance;

        /// <summary>A page prefab for a source at this position, or null when no page fits.</summary>
        public static GameObject Pick(Vector3 position)
        {
            int tier = Tier(position);
            bool own = Roll(OwnBiome);
            Spell spell = OneOf(tier, own) ?? OneOf(tier, !own);
            return spell != null ? Page(spell) : null;
        }

        /// <summary>The spell's page item, or null before the scene has woken.</summary>
        public static GameObject Page(Spell spell) => ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(spell.Item) : null;

        /// <summary>One loot page of this tier, or of the tiers before it, each as likely; null for none.</summary>
        private static Spell OneOf(int tier, bool own)
        {
            Spell picked = null;
            int seen = 0;
            foreach (Spell spell in Spells.All)
            {
                bool fits = spell.Loot && (own ? spell.Tier == tier : spell.Tier < tier);
                if (fits && Random.Range(0, ++seen) == 0)
                    picked = spell;
            }
            return picked;
        }

        /// <summary>The biome's place in the game's order, as <see cref="Spell.Tier"/> counts it.</summary>
        public static int Tier(Vector3 position)
        {
            WorldGenerator world = WorldGenerator.instance;
            switch (world != null ? world.GetBiome(position.x, position.z) : Heightmap.Biome.Meadows)
            {
                case Heightmap.Biome.BlackForest:
                    return 2;
                case Heightmap.Biome.Swamp:
                    return 3;
                case Heightmap.Biome.Mountain:
                case Heightmap.Biome.Ocean:
                    return 4;
                case Heightmap.Biome.Plains:
                    return 5;
                case Heightmap.Biome.Mistlands:
                    return 6;
                case Heightmap.Biome.AshLands:
                    return 7;
                case Heightmap.Biome.DeepNorth:
                    return 8;
                default:
                    return 1;
            }
        }
    }
}
