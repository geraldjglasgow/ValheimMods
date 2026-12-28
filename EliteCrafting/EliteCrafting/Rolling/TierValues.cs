using EliteCrafting.Affixes;
using EliteCrafting.Rules;

namespace EliteCrafting.Rolling
{
    /// <summary>
    /// The value of one inscription at one tier (classes-and-tiers.md section 5), rolled the same way by every rune and
    /// gem: uniform in the tier's range at its decimals; a scaled inscription is then multiplied by the class's
    /// <c>damage_scale</c> and rounded again (what is stored is final); flags store 1.
    /// </summary>
    internal static class TierValues
    {
        public static AffixRoll Roll(AffixDef def, AffixTierDef tier, RollContext context) =>
            new AffixRoll(def.Id, tier.Grade, ValueOf(def, tier, context));

        /// <summary>A bound of the tier as this class stores it (the tier's own, or scaled).</summary>
        public static float Bound(AffixDef def, float value, AffixTierDef tier, float damageScale) =>
            def.Scaled ? RollMath.Scale(value, damageScale, tier.Decimals) : value;

        private static float ValueOf(AffixDef def, AffixTierDef tier, RollContext context)
        {
            if (def.Value == AffixValueType.Flag)
            {
                return 1f;
            }
            float value = RollMath.RollValue(tier.Min, tier.Max, tier.Decimals, context.Random);
            return Bound(def, value, tier, context.Class.DamageScale);
        }
    }
}
