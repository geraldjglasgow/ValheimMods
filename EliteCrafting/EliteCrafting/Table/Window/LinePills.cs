using System.Collections.Generic;
using EliteCrafting.Affixes;
using EliteCrafting.Rolling;
using EliteCrafting.Rules;
using EliteCrafting.Stones;
using EliteCrafting.Text;

namespace EliteCrafting.Tables.Window
{
    /// <summary>
    /// An item's own inscriptions as pills to pick one from: to temper (Inscribe tab, Tempering Rune) or to hand on (Inherit
    /// tab). One that cannot be picked shows dim, its hover saying why.
    /// </summary>
    internal static class LinePills
    {
        public static List<Pill> ToTemper(ItemDrop.ItemData item, string? chosen)
        {
            RollContext context = RollContext.For(item);
            ItemState state = ItemState.Read(item);
            return Of(state, chosen, i => TemperOps.CanImprove(state, i, context), "$ecf_table_line_temper", "$ecf_table_line_best");
        }

        /// <summary>The old item's inscriptions; without an heir yet, whether each could move to an item like itself.</summary>
        public static List<Pill> ToInherit(ItemDrop.ItemData old, ItemDrop.ItemData? heir, string? chosen)
        {
            RollContext context = RollContext.For(heir ?? old);
            ItemState state = ItemState.Read(old);
            return Of(state, chosen, i => InheritOps.CanMove(state, i, context), "$ecf_table_line_inherit", "$ecf_table_line_stays");
        }

        private static List<Pill> Of(ItemState state, string? chosen, System.Func<int, bool> open, string openTip, string closedTip)
        {
            var pills = new List<Pill>();
            for (int i = 0; i < state.AffixCount; i++)
            {
                AffixRoll roll = state.Affixes[i];
                AffixDef? def = state.DefinitionAt(i);
                bool pickable = open(i);
                pills.Add(new Pill(StoneNames.Line(roll, def), Words.Localize(pickable ? openTip : closedTip), roll.Id, roll.Id == chosen, !pickable));
            }
            return pills;
        }
    }
}
