using System;
using System.Collections.Generic;

namespace EliteCrafting.Tables.Window
{
    /// <summary>The player's gear as the tabs' left list shows it: in the inventory's own order, the top row first, left to right.</summary>
    internal static class GearList
    {
        public static void Gather(Inventory inventory, List<ItemDrop.ItemData> into, Func<ItemDrop.ItemData, bool> fits)
        {
            into.Clear();
            foreach (ItemDrop.ItemData item in inventory.GetAllItems())
            {
                if (fits(item))
                {
                    into.Add(item);
                }
            }
            into.Sort((a, b) => a.m_gridPos.y != b.m_gridPos.y ? a.m_gridPos.y.CompareTo(b.m_gridPos.y) : a.m_gridPos.x.CompareTo(b.m_gridPos.x));
        }

        public static void Rows(List<ItemDrop.ItemData> gear, ItemDrop.ItemData? chosen, List<ListRow> into, Action<ItemDrop.ItemData> choose)
        {
            into.Clear();
            foreach (ItemDrop.ItemData item in gear)
            {
                ItemDrop.ItemData picked = item;
                into.Add(new ListRow(item.GetIcon(), InscribePane.NameOf(item), item.m_quality.ToString(), Durability(item),
                    item == chosen, dim: false, () => choose(picked), item));
            }
        }

        private static float? Durability(ItemDrop.ItemData item) =>
            item.m_shared.m_useDurability && item.m_durability < item.GetMaxDurability() ? item.GetDurabilityPercentage() : (float?)null;
    }
}
