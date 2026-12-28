using System.Collections.Generic;
using EliteCrafting.Affixes;
using EliteCrafting.Display;
using EliteCrafting.Rolling;
using EliteCrafting.Rules;
using EliteCrafting.Text;

namespace EliteCrafting.Tables.Window
{
    /// <summary>
    /// What a rune can give an item with an essence added (user request 2026-10-07: "show the possible mods you can roll
    /// when selecting an essence"): exactly the candidates its guaranteed draw would pick from (<see cref="AffixDraw"/>, on
    /// the item as the rune leaves it: Recasting clears it, a promotion keeps what it has at the next rarity), each worded
    /// for its hover box: the line at its best value here, the range and tiers this item level can roll, prefix or suffix.
    /// An item the rune does not take shows everything the essence covers on its kind of item, so the pills always answer
    /// "what can this essence give this item".
    /// </summary>
    internal static class EssencePills
    {
        private static readonly List<PoolEntry> Entries = new List<PoolEntry>();
        private static readonly List<AffixTierDef> Tiers = new List<AffixTierDef>();

        public static List<Pill> Of(ItemDrop.ItemData item, Essence essence, StoneDef rune)
        {
            var pills = new List<Pill>();
            ItemStateBuilder? builder = After(ItemState.Read(item), rune, ActiveRules.Current.Economy);
            if (builder == null)
            {
                return pills;
            }
            RollContext context = RollContext.For(item, rune.TierFloor);
            context.Essence = essence.Id;
            new AffixDraw(builder, context).Candidates(Entries);
            foreach (PoolEntry entry in Entries)
            {
                TierEligibility.Eligible(entry.Def, entry.Fit, context, Tiers);
                pills.Add(Word(entry.Def, context.Class.DamageScale));
            }
            return pills;
        }

        // The item as the rune's guaranteed draw finds it; bare at the top rarity for one the rune does not take.
        private static ItemStateBuilder? After(ItemState state, StoneDef rune, EconomyRules economy)
        {
            RarityDef? now = state.IsMagic ? state.Rarity : economy.BaseRarity;
            bool takes = now != null && rune.AppliesToRarity(now.Id);
            RarityDef? to = !takes ? economy.Rarities[economy.Rarities.Count - 1]
                : rune.Verb == StoneVerb.Promote ? economy.Next(now!) : now;
            if (to == null)
            {
                return null;
            }
            ItemStateBuilder builder = state.ToBuilder();
            if (!takes || rune.Verb == StoneVerb.Reroll)
            {
                builder.ClearAffixes();
            }
            return builder.SetRarity(to.Id);
        }

        private static Pill Word(AffixDef def, float scale)
        {
            string name = DisplayWords.Name(def.Name, def.Id);
            if (Tiers.Count == 0)
            {
                return new Pill(name, "");
            }
            AffixTierDef weakest = Tiers[0];
            AffixTierDef strongest = Tiers[0];
            float min = float.MaxValue;
            float max = float.MinValue;
            foreach (AffixTierDef tier in Tiers)
            {
                weakest = tier.Grade < weakest.Grade ? tier : weakest;
                strongest = tier.Grade > strongest.Grade ? tier : strongest;
                min = System.Math.Min(min, TierValues.Bound(def, tier.Min, tier, scale));
                max = System.Math.Max(max, TierValues.Bound(def, tier.Max, tier, scale));
            }
            return new Pill(name, Describe(def, min, max, def.ShownTier(weakest.Grade), def.ShownTier(strongest.Grade)));
        }

        private static string Describe(AffixDef def, float min, float max, int weakest, int strongest)
        {
            string kind = Words.Localize(def.Kind == AffixKind.Prefix ? "$ecf_table_pill_prefix" : "$ecf_table_pill_suffix");
            string line = AffixLines.Sentence(def.Id, max, def);
            if (def.Value == AffixValueType.Flag)
            {
                return line + "\n" + kind;
            }
            string range = Words.Localize("$ecf_table_pill_rolls", DisplayWords.Plain(min), DisplayWords.Plain(max),
                "T" + weakest, "T" + strongest);
            return line + "\n" + range + "\n" + kind;
        }
    }
}
