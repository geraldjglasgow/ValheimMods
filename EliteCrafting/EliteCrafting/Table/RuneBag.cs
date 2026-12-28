using System.Collections.Generic;
using EliteCrafting.Items;
using EliteCrafting.Rules;

namespace EliteCrafting.Tables
{
    /// <summary>Items of one prefab (runes by rune id) in an inventory, counted and taken wherever they lie in it.</summary>
    internal static class RuneBag
    {
        public static int Count(Inventory inventory, string runeId) => CountPrefab(inventory, StoneCatalog.PrefabFor(runeId));

        public static int CountPrefab(Inventory inventory, string prefab)
        {
            int count = 0;
            foreach (ItemDrop.ItemData item in inventory.GetAllItems())
            {
                if (ItemTier.PrefabName(item) == prefab)
                {
                    count += item.m_stack;
                }
            }
            return count;
        }

        /// <summary>Takes every item of the prefab out; how many there were.</summary>
        public static int Empty(Inventory inventory, string prefab)
        {
            int count = CountPrefab(inventory, prefab);
            Take(inventory, prefab, count);
            return count;
        }

        /// <summary>Takes up to <paramref name="count"/> of the prefab out, the last stacks first; how many were taken.</summary>
        public static int Take(Inventory inventory, string prefab, int count)
        {
            int left = count;
            List<ItemDrop.ItemData> items = inventory.GetAllItems();
            for (int i = items.Count - 1; i >= 0 && left > 0; i--)
            {
                ItemDrop.ItemData item = items[i];
                if (ItemTier.PrefabName(item) != prefab)
                {
                    continue;
                }
                int take = System.Math.Min(item.m_stack, left);
                inventory.RemoveItem(item, take);
                left -= take;
            }
            return count - left;
        }
    }
}
