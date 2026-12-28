using EliteCrafting.Rolling;

namespace EliteCrafting.Stones
{
    /// <summary>
    /// <c>reroll</c> (the Recasting Rune): the item is rolled completely fresh at its own rarity
    /// (<see cref="ItemRoller.RollFresh"/>, user decision 2026-10-05): every affix, dormant ones included, goes, and as
    /// many as the rarity holds (two on Magic, three on Rare since 2026-12-25) are drawn at the item's own tiers and the
    /// rune's floor, one of them an added essence's own. The rarity stays. Not confirm-gated by default: it is the rune a player uses again and again.
    /// Never on the base rarity (an owner's <c>applies_to</c>): a Normal item holds no affixes, so it refuses.
    /// </summary>
    internal sealed class RerollVerb : IStoneVerb
    {
        public StoneResult Run(StoneJob job)
        {
            if (job.Rarity!.IsBase)
            {
                return StoneResult.Refuse("wrong_rarity", job.StoneName, StoneNames.Rarity(job.Rarity));
            }
            RollOutcome outcome = ItemRoller.RollFresh(job.State, job.Rarity, job.RollContext());
            if (!outcome.Success)
            {
                return StoneResult.Refuse("no_eligible_affix");
            }
            return StoneResult.Success(outcome.State!, "rerolled", job.ItemName);
        }
    }
}
