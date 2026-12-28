using System.Text;
using EliteCrafting.Affixes;
using EliteCrafting.Display;
using EliteCrafting.Items;
using EliteCrafting.Rolling;
using EliteCrafting.Rules;
using EliteCrafting.Text;

namespace EliteCrafting.Tables.Window
{
    /// <summary>The Inscribe tab's words: the chosen gear, the rune's description and what the essence or the pick does.</summary>
    internal static class InscribeText
    {
        private const string Gold = "<color=#FFB75C>";

        public static string Describe(InscribeChoice choice)
        {
            ItemDrop.ItemData item = choice.Item!;
            var sb = new StringBuilder(choice.Tempers ? GearLine(item) : Gear(item));   // tempering shows the inscriptions as pills
            sb.Append("\n\n").Append(RuneLine(choice.Def));
            sb.Append('\n').Append(choice.Tempers ? TemperLine(choice) : SteerLine(choice));
            return sb.ToString();
        }

        /// <summary>"Swords · item level 4 (Mountains)".</summary>
        public static string GearLine(ItemDrop.ItemData item)
        {
            int level = ItemTier.Of(item);
            return Words.Localize("$ecf_table_gear_line", TableWords.ClassName(ItemClasses.Classify(item)), level.ToString(),
                TableWords.Biome(level));
        }

        // The gear line, then the item's inscriptions (or that it has none).
        private static string Gear(ItemDrop.ItemData item)
        {
            ItemState state = ItemState.Read(item);
            string block = state.IsMagic ? DisplayCache.Block(state, item) : "";
            return GearLine(item) + "\n\n" + (block.Length > 0 ? block.Trim('\n') : Words.Localize("$ecf_table_plain"));
        }

        private static string RuneLine(StoneDef? def) =>
            def == null ? "" : Gold + Words.Localize(def.Name) + "</color>: " + Words.Localize(def.Description);

        private static string TemperLine(InscribeChoice choice)
        {
            ItemDrop.ItemData item = choice.Item!;
            bool any = choice.Line != null || TemperOps.Candidates(ItemState.Read(item), RollContext.For(item)).Count > 0;
            return Words.Localize(any ? "$ecf_table_pick_line" : "$ecf_table_no_line");
        }

        private static string SteerLine(InscribeChoice choice)
        {
            if (!TableIcons.Steers(choice.Def))
            {
                return Words.Localize("$ecf_table_no_steer");
            }
            Essence? essence = choice.Steering;
            if (essence == null)
            {
                return Words.Localize("$ecf_table_pick_essence", choice.EssenceCost.ToString());
            }
            string name = TableWords.EssenceName(essence);
            if (!choice.RuneApplies)
            {
                return Words.Localize("$ecf_table_steer_other", Words.Localize(choice.Def!.Name), name);
            }
            int count = EssencePills.Of(choice.Item!, essence, choice.Def!).Count;
            return Words.Localize("$ecf_table_steer", name, count.ToString(), choice.EssenceCost.ToString());
        }
    }
}
