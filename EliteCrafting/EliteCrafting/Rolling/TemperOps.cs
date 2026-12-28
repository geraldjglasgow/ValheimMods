using System.Collections.Generic;
using EliteCrafting.Affixes;
using EliteCrafting.Rules;

namespace EliteCrafting.Rolling
{
    /// <summary>
    /// The Tempering Rune's roll (stones.md, user decision 2026-12-25): one inscription the player picks rolls its tier and
    /// value again, by the ordinary odds of the item's level and class, and the better of the old and the new one stays, so
    /// it never gets worse. What the inscription is never changes. Pure like the rest of <see cref="ItemRoller"/>: a copy
    /// is changed and returned, nothing is written.
    /// </summary>
    internal static class TemperOps
    {
        /// <summary>
        /// Whether tempering could improve inscription <paramref name="index"/>: it is active, has a value (not a flag),
        /// and is below the best this item can roll of it.
        /// </summary>
        public static bool CanImprove(ItemState state, int index, RollContext context)
        {
            AffixDef? def = state.DefinitionAt(index);
            if (def == null || !state.IsActiveAt(index) || def.Value == AffixValueType.Flag)
            {
                return false;
            }
            List<AffixTierDef> tiers = Open(def, context);
            if (tiers.Count == 0)
            {
                return false;
            }
            AffixTierDef top = tiers[tiers.Count - 1];
            float best = TierValues.Bound(def, def.EffectDef.BetterLower ? top.Min : top.Max, top, context.Class.DamageScale);
            return Better(def, best, state.Affixes[index].Value);
        }

        /// <summary>The ids of every inscription tempering could improve, in the item's order.</summary>
        public static List<string> Candidates(ItemState state, RollContext context)
        {
            List<string> ids = new List<string>();
            for (int i = 0; i < state.AffixCount; i++)
            {
                if (CanImprove(state, i, context))
                {
                    ids.Add(state.Affixes[i].Id);
                }
            }
            return ids;
        }

        /// <summary>
        /// The inscription the next Tempering Rune works on at the Rune Table: <paramref name="picked"/> while it can still
        /// improve, the first that can when nothing on the item is picked. A pick that has reached its best leaves none, so
        /// pressing on never spends a rune on an inscription the player did not choose.
        /// </summary>
        public static string? Pick(ItemState state, string? picked, RollContext context)
        {
            List<string> open = Candidates(state, context);
            if (picked != null && state.IndexOf(picked) >= 0)
            {
                return open.Contains(picked) ? picked : null;
            }
            return open.Count > 0 ? open[0] : null;
        }

        /// <summary>
        /// Rolls inscription <paramref name="id"/> again. <paramref name="rolled"/> is what came up; the state holds it only
        /// when it is better. Fails when the item does not hold the inscription or it cannot improve.
        /// </summary>
        public static RollOutcome Temper(ItemState current, string id, RollContext context, out AffixRoll rolled)
        {
            rolled = default;
            int index = current.IndexOf(id);
            if (index < 0 || !CanImprove(current, index, context))
            {
                return RollOutcome.Fail(RollFailure.NoEligibleAffix);
            }
            AffixDef def = current.DefinitionAt(index)!;
            AffixTierDef tier = TierEligibility.Pick(Open(def, context), context, new List<float>());
            rolled = TierValues.Roll(def, tier, context);
            ItemStateBuilder builder = current.ToBuilder();
            if (Better(def, rolled.Value, current.Affixes[index].Value))
            {
                builder.ReplaceAffix(id, rolled);
            }
            return RollOutcome.Ok(builder.Build());
        }

        /// <summary>Whether <paramref name="value"/> is a better roll of the inscription than <paramref name="held"/>.</summary>
        public static bool Better(AffixDef def, float value, float held) =>
            def.EffectDef.BetterLower ? value < held : value > held;

        // An inscription its class no longer rolls (retired, or an older version's) tempers as an allowed one.
        private static List<AffixTierDef> Open(AffixDef def, RollContext context)
        {
            ClassFit fit = def.FitFor(context.Class.ClassId);
            List<AffixTierDef> tiers = new List<AffixTierDef>();
            TierEligibility.Eligible(def, fit == ClassFit.None ? ClassFit.Allowed : fit, context, tiers);
            return tiers;
        }
    }
}
