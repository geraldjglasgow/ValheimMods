using System.Collections.Generic;
using EliteCrafting.Items;
using EliteCrafting.Rules;

namespace EliteCrafting.Rolling
{
    /// <summary>
    /// How much an essence can give a kind of item (rune-table.md section 3): the inscriptions of its own that can roll on
    /// the item's class at its level. An essence with fewer than <see cref="Fewest"/> is not offered there, so a choice
    /// always leaves something to chance (the user, 2026-12-25: "there's only like two mods for some things").
    /// </summary>
    internal static class EssenceReach
    {
        public const int Fewest = 4;

        private static readonly List<AffixTierDef> Tiers = new List<AffixTierDef>();

        /// <summary>The essence's inscriptions that can roll on the context's item, whatever it holds now.</summary>
        public static int Count(string essence, RollContext context)
        {
            int count = 0;
            IReadOnlyList<PoolEntry> pool = context.Rules.Affixes.Pool(context.Class.ClassId);
            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i].Def.Essence == essence && Rolls(pool[i], context))
                {
                    count++;
                }
            }
            return count;
        }

        public static bool Offered(string essence, RollContext context) => Count(essence, context) >= Fewest;

        private static bool Rolls(PoolEntry entry, RollContext context)
        {
            if (!ItemClasses.Satisfies(context.Class, entry.Def.Requires))
            {
                return false;
            }
            TierEligibility.Eligible(entry.Def, entry.Fit, context, Tiers);
            return Tiers.Count > 0;
        }
    }
}
