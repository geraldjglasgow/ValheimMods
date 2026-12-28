using System;
using EliteCrafting.Affixes;
using EliteCrafting.Display;
using EliteCrafting.Items;
using EliteCrafting.Rules;
using EliteCrafting.Stones;
using EliteCrafting.Text;

namespace EliteCrafting.Tables.Window
{
    /// <summary>The Inscribe tab's right side: the chosen gear, the rune and essence rows, the pills, the cost and the button.</summary>
    internal static class InscribePane
    {
        public static void Fill(TableView view, InscribeChoice choice, Action<string> pickLine)
        {
            PanelParts parts = view.Parts;
            PaneText.Header(parts, choice.Item?.GetIcon(), choice.Item != null ? NameOf(choice.Item) : Words.Localize("$ecf_table_no_gear"),
                choice.Item);
            PaneText.Body(parts, choice.Item != null ? InscribeText.Describe(choice) : Words.Localize("$ecf_table_no_gear_desc"));
            PaneText.Labels(parts, "$ecf_table_label_rune", "$ecf_table_label_essence");
            FillRunes(view, choice);
            EssenceRow.Fill(view, choice.Steering, choice.EssenceCost, choice.Offers);
            FillPills(parts, choice, pickLine);
            bool ready = FillCost(view, choice);
            PaneText.Button(parts, "$ecf_table_inscribe", ready && !choice.NeedsPick && TableUse.Works(view, choice));
            PaneText.Extra(parts, "$ecf_table_store_all", RuneStash.Carried(view.Inventory) > 0 && view.Store.Writable);
        }

        // Under the text: the item's own inscriptions to pick one to temper, or what the chosen essence can give.
        private static void FillPills(PanelParts parts, InscribeChoice choice, Action<string> pickLine)
        {
            if (choice.Item == null || choice.Def == null)
            {
                return;
            }
            if (choice.Tempers)
            {
                PaneText.Pills(parts, LinePills.ToTemper(choice.Item, choice.Line), StoneVisuals.Tint(choice.Rune), pickLine);
            }
            else if (choice.Steering is { } essence)
            {
                PaneText.Pills(parts, EssencePills.Of(choice.Item, essence, choice.Def), essence.Color);
            }
        }

        /// <summary>
        /// A slot's number: what the table holds, none shown at 0 (user 2026-10-07: the rows "should not show your
        /// inventory quantity").
        /// </summary>
        public static string Held(int stored) => stored > 0 ? stored.ToString() : "";

        /// <summary>The item's localized name in its rarity's colour (plain for Normal).</summary>
        public static string NameOf(ItemDrop.ItemData item)
        {
            string? topic = DisplayCache.Topic(ItemState.Read(item), item);
            return Words.Localize(topic ?? item.m_shared.m_name);
        }

        private static void FillRunes(TableView view, InscribeChoice choice)
        {
            SlotRow? row = view.Parts.Runes;
            if (row == null)
            {
                return;
            }
            row.Show(true);
            row.Fit(StoneCatalog.BuiltInIds.Length);
            for (int i = 0; i < row.Count && i < StoneCatalog.BuiltInIds.Length; i++)
            {
                string id = StoneCatalog.BuiltInIds[i];
                int stored = view.Store.Runes(id);
                bool usable = StoneVerbs.IsUsable(TableIcons.Def(id));
                row[i].Show(TableIcons.Rune(id), null, Held(stored), true, dim: !usable || stored == 0);
                row[i].Choose(id == choice.Rune, StoneVisuals.Tint(id));
            }
        }

        // The rune, then the essence when one steers; true when the press can be paid.
        private static bool FillCost(TableView view, InscribeChoice choice)
        {
            CostRow? cost = view.Parts.Cost;
            cost?.Clear();
            if (choice.Item == null || cost == null)
            {
                return false;
            }
            int runes = view.Store.Runes(choice.Rune);
            bool enough = runes >= choice.RuneCost && StoneVerbs.IsUsable(choice.Def);
            cost.Add(TableIcons.Rune(choice.Rune), Words.Localize(choice.Def?.Name ?? ""), choice.RuneCost, runes >= choice.RuneCost);
            return choice.Steering is { } essence ? AddEssence(view, cost, essence, choice.EssenceCost) && enough : enough;
        }

        /// <summary>The essence's cost slot; true when the table holds enough.</summary>
        public static bool AddEssence(TableView view, CostRow cost, Essence essence, int amount)
        {
            bool paid = view.Store.Essence(essence.Id) >= amount;
            cost.Add(EssenceIcons.Of(essence), Words.Localize(essence.ItemKey), amount, paid);
            return paid;
        }
    }
}
