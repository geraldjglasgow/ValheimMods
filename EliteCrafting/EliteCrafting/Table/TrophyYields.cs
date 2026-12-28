using System.Collections.Generic;
using EliteCrafting.Items;

namespace EliteCrafting.Tables
{
    /// <summary>
    /// What a trophy trades for at the Rune Table (rune-table.md section 3): essences of the kind the player picks, more
    /// the later its creature's biome, about two trophies of an item's own biome for one use on it (user decision
    /// 2026-12-25; one essence per item level). A boss's trophy pays two uses; it also unlocks a Forsaken power at the
    /// altar, so Trade all trophies never takes one (<see cref="IsBoss"/>): only a press on that trophy does. A trophy the
    /// game does not have is simply never offered.
    /// </summary>
    internal static class TrophyYields
    {
        /// <summary>How much Raw Essence trades for one essence: what a trophy paid of it, about five times what it pays now.</summary>
        public const int RawPerEssence = 5;

        // By biome: Meadows, Black Forest, Swamp and the sea, Mountains, Plains, Mistlands, Ashlands, Deep North.
        private static readonly string[][] ByTier =
        {
            new[] { "TrophyBoar", "TrophyNeck", "TrophyDeer" },
            new[]
            {
                "TrophyGreydwarf", "TrophyGreydwarfBrute", "TrophyGreydwarfShaman", "TrophyBjorn", "TrophyFrostTroll",
                "TrophyForestTroll", "TrophyGhost", "TrophySkeleton", "TrophySkeletonPoison",
            },
            new[]
            {
                "TrophySurtling", "TrophyBlob", "TrophyLeech", "TrophyAbomination", "TrophyWraith", "TrophyDraugr",
                "TrophyDraugrElite", "TrophyDraugrFem", "TrophySerpent", "TrophyWrithan",
            },
            new[] { "TrophyWolf", "TrophyHatchling", "TrophyUlv", "TrophyFenring", "TrophyCultist", "TrophySGolem" },
            new[]
            {
                "TrophyLox", "TrophyGoblin", "TrophyGoblinBrute", "TrophyGoblinShaman", "TrophyDeathsquito", "TrophyGrowth",
                "TrophyBjornUndead",
            },
            new[] { "TrophyHare", "TrophySeeker", "TrophySeekerBrute", "TrophyGjall", "TrophyTick", "TrophyDvergr" },
            new[]
            {
                "TrophyAsksvin", "TrophyVolture", "TrophyMorgen", "TrophyCharredArcher", "TrophyCharredMage",
                "TrophyCharredMelee", "TrophyFallenValkyrie", "TrophyBlob_Lava", "TrophyBonemawSerpent",
            },
            new[]
            {
                "TrophyBarka", "TrophyElaking", "TrophyMole", "TrophyMoose", "TrophySeal", "TrophyBlob_Frost",
                "TrophyBlob_Morkhalla", "TrophyJotunWarrior", "TrophyJotunWitch",
            },
        };

        // The seven bosses, Meadows to Ashlands.
        private static readonly string[] Bosses =
        {
            "TrophyEikthyr", "TrophyTheElder", "TrophyBonemass", "TrophyDragonQueen", "TrophyGoblinKing", "TrophySeekerQueen",
            "TrophyFader",
        };

        private static readonly Dictionary<string, int> Yields = Index();

        /// <summary>The essences one of this trophy trades for; false for anything else.</summary>
        public static bool TryGet(ItemDrop.ItemData? item, out int amount)
        {
            amount = 0;
            string? prefab = ItemTier.PrefabName(item);
            return prefab != null && Yields.TryGetValue(prefab, out amount);
        }

        /// <summary>A boss trophy: taken one press at a time, never by Trade all trophies.</summary>
        public static bool IsBoss(ItemDrop.ItemData? item) => System.Array.IndexOf(Bosses, ItemTier.PrefabName(item)) >= 0;

        // Half the tier, rounded up, for a creature; twice the tier for a boss.
        private static Dictionary<string, int> Index()
        {
            var yields = new Dictionary<string, int>();
            for (int tier = 1; tier <= ByTier.Length; tier++)
            {
                foreach (string trophy in ByTier[tier - 1])
                {
                    yields[trophy] = (tier + 1) / 2;
                }
            }
            for (int tier = 1; tier <= Bosses.Length; tier++)
            {
                yields[Bosses[tier - 1]] = tier * 2;
            }
            return yields;
        }
    }
}
