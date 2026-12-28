using EliteCrafting.Affixes;
using EliteCrafting.Items;
using EliteCrafting.Rules;

namespace EliteCrafting.Rolling
{
    /// <summary>
    /// Inheritance's roll (rune-table.md section 5, user decision 2026-12-25): a Normal item becomes the first magic rarity
    /// holding one inscription of an old item, tier and value as they were, and what the rarity needs beside it is rolled
    /// fresh. Pure: the old item is the caller's to destroy, the new state the caller's to write.
    /// </summary>
    internal static class InheritOps
    {
        /// <summary>
        /// Whether inscription <paramref name="index"/> of the old item can move to the item the context describes: active,
        /// and still something that item may hold.
        /// </summary>
        public static bool CanMove(ItemState old, int index, RollContext target)
        {
            AffixDef? def = old.DefinitionAt(index);
            return def != null && old.IsActiveAt(index) && ItemClasses.Satisfies(target.Class, def.Requires);
        }

        /// <summary>
        /// The new item's state: <paramref name="to"/>'s rarity, the inherited inscription first, the rest of its minimum
        /// drawn by the ordinary roll. All or nothing. Sockets and gems of the new item stay.
        /// </summary>
        public static RollOutcome Inherit(ItemState item, RarityDef to, AffixRoll inherited, RollContext context)
        {
            ItemStateBuilder builder = item.ToBuilder();
            builder.ClearAffixes();
            builder.SetRarity(to.Id);
            builder.AddAffix(inherited);
            return RollOps.Fill(new AffixDraw(builder, context), to.MinAffixes, allOrNothing: true)
                ? RollOutcome.Ok(builder.Build())
                : RollOutcome.Fail(RollFailure.NoEligibleAffix);
        }
    }
}
