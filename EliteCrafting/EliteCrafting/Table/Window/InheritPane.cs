using System;
using System.Collections.Generic;
using EliteCrafting.Items;
using EliteCrafting.Stones;
using EliteCrafting.Text;
using UnityEngine;

namespace EliteCrafting.Tables.Window
{
    /// <summary>The Inherit tab's right side: the old item and its inscriptions, the plain items to receive one, the cost, the button.</summary>
    internal static class InheritPane
    {
        private static readonly Color Picked = new Color(0.12f, 1f, 0f);   // Magic's green: what the item becomes
        private static readonly Color Stopped = new Color(1f, 0.55f, 0.4f);

        public static void Fill(TableView view, Inheritance chosen, List<ItemDrop.ItemData> heirs, Action<string> pickLine)
        {
            PanelParts parts = view.Parts;
            ItemDrop.ItemData? old = chosen.Old;
            StoneMessage? refusal = chosen.Refusal();
            PaneText.Header(parts, old?.GetIcon(), old != null ? InscribePane.NameOf(old) : Words.Localize("$ecf_table_no_heirloom"), old);
            PaneText.Body(parts, old != null ? Describe(chosen, refusal) : Words.Localize("$ecf_table_no_heirloom_desc"));
            PaneText.Labels(parts, heirs.Count > 0 ? "$ecf_table_label_heir" : null, null);
            FillHeirs(parts.Runes, chosen.Heir, heirs);
            parts.Essences?.Show(false);
            if (old != null)
            {
                PaneText.Pills(parts, LinePills.ToInherit(old, chosen.Heir, chosen.Line), chosen.Essence?.Color ?? Color.white, pickLine);
            }
            FillCost(view, chosen);
            PaneText.Button(parts, "$ecf_table_inherit", refusal == null);
            PaneText.Extra(parts, "$ecf_table_store_all", RuneStash.Carried(view.Inventory) > 0 && view.Store.Writable);
        }

        // What happens, or why it cannot (the button is grey then).
        private static string Describe(Inheritance chosen, StoneMessage? refusal)
        {
            string gear = InscribeText.GearLine(chosen.Old!);
            if (chosen.Heir == null)
            {
                int level = ItemTier.Of(chosen.Old!);
                string kind = TableWords.ClassName(ItemClasses.Classify(chosen.Old!));
                return gear + "\n\n" + Words.Localize("$ecf_table_no_heir", kind, level.ToString(), TableWords.Biome(level));
            }
            string what = Words.Localize("$ecf_table_inherit_what", Words.Localize(chosen.Old!.m_shared.m_name),
                Words.Localize(chosen.Heir.m_shared.m_name));
            string why = refusal != null ? "\n" + TableWords.Colored(Words.Localize(refusal.Key, refusal.Words), Stopped) : "";
            return gear + "\n\n" + what + why;
        }

        private static void FillHeirs(SlotRow? row, ItemDrop.ItemData? heir, List<ItemDrop.ItemData> heirs)
        {
            row?.Show(heirs.Count > 0);
            if (row == null || heirs.Count == 0)
            {
                return;
            }
            // At least as many places as the runes take, so one or two items keep the size of the other tabs' slots.
            row.Fit(Mathf.Max(heirs.Count, Rules.StoneCatalog.BuiltInIds.Length));
            for (int i = 0; i < row.Count; i++)
            {
                if (i >= heirs.Count)
                {
                    row[i].Clear();
                    continue;
                }
                row[i].Show(heirs[i].GetIcon(), null, "", true, dim: false);
                row[i].Choose(heirs[i] == heir, Picked);
            }
        }

        // The old item itself, then the essence of the inscription it hands on.
        private static void FillCost(TableView view, Inheritance chosen)
        {
            CostRow? cost = view.Parts.Cost;
            cost?.Clear();
            if (cost == null || chosen.Old == null || chosen.Heir == null || chosen.Essence == null)
            {
                return;
            }
            cost.Add(chosen.Old.GetIcon(), Words.Localize(chosen.Old.m_shared.m_name), 1, true);
            InscribePane.AddEssence(view, cost, chosen.Essence, chosen.Cost);
        }
    }
}
