using System;

namespace EliteCrafting.Rules
{
    /// <summary>
    /// The five essences (rune-table.md section 3, user decision 2026-12-25), named for what they do: an inscription
    /// belongs to one (YAML <c>essence</c>), and an essence added to a rune at the Rune Table guarantees one of its own.
    /// Ids only; how an essence looks is <c>Tables.Essences</c>, its item <c>Tables.EssenceItems</c>.
    /// </summary>
    public static class EssenceKinds
    {
        public const string Might = "might";
        public const string Elements = "elements";
        public const string Guard = "guard";
        public const string Swiftness = "swiftness";
        public const string Fortune = "fortune";

        /// <summary>Every kind, in the order the Rune Table shows them.</summary>
        public static readonly string[] All = { Might, Elements, Guard, Swiftness, Fortune };

        public static bool IsKnown(string? id) => id != null && Array.IndexOf(All, id) >= 0;

        /// <summary>The essence of an inscription that names none (one another mod registered): by its category.</summary>
        public static string DefaultFor(AffixCategory category)
        {
            switch (category)
            {
                case AffixCategory.Offense: return Might;
                case AffixCategory.Defense: return Guard;
                default: return Fortune;
            }
        }
    }
}
