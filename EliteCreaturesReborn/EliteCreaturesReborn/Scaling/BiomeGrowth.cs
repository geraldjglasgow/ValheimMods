using EliteCreaturesReborn.Rules;
using EliteCreaturesReborn.Traits;

namespace EliteCreaturesReborn.Scaling
{
    /// <summary>
    /// A mutation field that grows with the creature's biome: its value plus its <c>&lt;field&gt; per biome</c> companion
    /// once for every biome past the Meadows (Meadows 0 to Deep North 7), so a mutation whose number is an amount rather
    /// than a share - Miasmic's poison, Plated's armour - keeps pace with the player as the game goes on. A creature of
    /// the Ocean, of a modded biome or of a biome the file has no block for counts as the biome being entered: the world
    /// tier it was rolled at. Both the rank (in the rules) and the tier (in the traits) come from the creature's ZDO, so
    /// every machine reads the same value. Which fields grow is fixed at each call site, as the enhanced ones are.
    /// </summary>
    public static class BiomeGrowth
    {
        /// <summary>How many biomes past the Meadows the creature counts as, 0 to 7.</summary>
        public static int Rank(BiomeRules rules, CreatureTraits traits) =>
            rules.Rank >= 0 ? rules.Rank : PresetTables.ClampTier(traits.Tier);

        /// <summary>The field's value at the creature's biome, before any large-star enhancement.</summary>
        public static float Value(BiomeRules rules, CreatureTraits traits, Mutation mutation, string field) =>
            rules.PowerOf(mutation, field) + rules.PowerOf(mutation, Fields.PerBiome(field)) * Rank(rules, traits);
    }
}
