using EliteCrafting.Items;
using EliteCrafting.Rules;
using UnityEngine;

namespace EliteCrafting.Tables
{
    /// <summary>
    /// Runes, the Dvergr Chisel, gems and essences going into a Rune Table and out of it again (rune-table.md section 6).
    /// In: Store all moves every one the player carries into the table, and Ctrl + click puts one stack in
    /// (<see cref="StoreStack"/>). Out: Shift + click on a stone or an essence of a row takes as many as the player picks in
    /// the game's split dialog and as fit (<see cref="TakeOut"/>, <see cref="TakeEssence"/>). When the table is destroyed or
    /// taken down with the hammer, its ZDO owner drops everything it holds where it stood, as a chest drops its contents.
    /// </summary>
    internal static class RuneStash
    {
        /// <summary>Moves every rune, chisel, gem and essence in the inventory into the table; the count moved (0 without ownership).</summary>
        public static int StoreAll(TableStore store, Inventory inventory)
        {
            if (!store.Writable)
            {
                return 0;
            }
            int stored = 0;
            foreach (string id in StoneCatalog.AllIds)
            {
                int carried = RuneBag.Empty(inventory, StoneCatalog.PrefabFor(id));
                store.AddRunes(id, carried);
                stored += carried;
            }
            foreach (string id in EssenceKinds.All)
            {
                int carried = RuneBag.Empty(inventory, EssenceItems.PrefabFor(id));
                store.AddEssence(id, carried);
                stored += carried;
            }
            int raw = RuneBag.Empty(inventory, EssenceItems.RawPrefab);
            store.AddRaw(raw);
            return stored + raw;
        }

        /// <summary>Whether the table keeps this item: a rune, the chisel, a gem or an essence.</summary>
        public static bool Keeps(ItemDrop.ItemData? item) =>
            StoneIdOf(item) != null || EssenceItems.KindOf(item) != null || EssenceItems.IsRaw(item);

        /// <summary>One stack the player Ctrl + clicked into the table; the count moved, 0 for anything it does not keep.</summary>
        public static int StoreStack(TableStore store, Inventory inventory, ItemDrop.ItemData item)
        {
            if (!store.Writable || !Keeps(item) || !inventory.ContainsItem(item))
            {
                return 0;
            }
            int count = item.m_stack;
            inventory.RemoveItem(item);
            if (StoneIdOf(item) is { } stone)
            {
                store.AddRunes(stone, count);
            }
            else if (EssenceItems.KindOf(item) is { } essence)
            {
                store.AddEssence(essence, count);
            }
            else
            {
                store.AddRaw(count);
            }
            return count;
        }

        /// <summary>Up to <paramref name="amount"/> of the table's stones of one kind into the inventory, as many as fit; the count moved.</summary>
        public static int TakeOut(TableStore store, Inventory inventory, string runeId, int amount)
        {
            int count = store.Writable ? Mathf.Min(store.Runes(runeId), amount) : 0;
            int moved = count > 0 ? Give(inventory, StonePrefabs.Get(runeId), count) : 0;
            return moved > 0 && store.TakeRunes(runeId, moved) ? moved : 0;
        }

        /// <summary>Up to <paramref name="amount"/> of one essence into the inventory, as many as fit; the count moved.</summary>
        public static int TakeEssence(TableStore store, Inventory inventory, string essenceId, int amount)
        {
            int count = store.Writable ? Mathf.Min(store.Essence(essenceId), amount) : 0;
            int moved = count > 0 ? Give(inventory, EssenceItems.Get(essenceId), count) : 0;
            return moved > 0 && store.TakeEssence(essenceId, moved) ? moved : 0;
        }

        // Adds the prefab's item in full stacks: the game's add fills partial stacks first and returns false when the rest
        // found no room. Counted before and after, so what arrived is exact.
        private static int Give(Inventory inventory, GameObject? prefab, int count)
        {
            ItemDrop? drop = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
            if (drop == null)
            {
                return 0;
            }
            int before = RuneBag.CountPrefab(inventory, prefab!.name);
            int max = Mathf.Max(1, drop.m_itemData.m_shared.m_maxStackSize);
            int left = count;
            while (left > 0 && inventory.AddItem(Stack(drop, prefab, Mathf.Min(left, max))))
            {
                left -= max;
            }
            return RuneBag.CountPrefab(inventory, prefab.name) - before;
        }

        /// <summary>The id of a rune, the Dvergr Chisel or a gem, or null for any other item.</summary>
        public static string? StoneIdOf(ItemDrop.ItemData? item)
        {
            string? prefab = ItemTier.PrefabName(item);
            return prefab == null ? null : System.Array.Find(StoneCatalog.AllIds, id => StoneCatalog.PrefabFor(id) == prefab);
        }

        /// <summary>How many things the table keeps the player carries.</summary>
        public static int Carried(Inventory inventory)
        {
            int count = 0;
            foreach (ItemDrop.ItemData item in inventory.GetAllItems())
            {
                count += Keeps(item) ? item.m_stack : 0;
            }
            return count;
        }

        /// <summary>On the table's owner as it is destroyed: everything it holds dropped beside it, in full stacks.</summary>
        public static void DropAll(TableStore store, Vector3 at)
        {
            if (!store.Writable)
            {
                return;
            }
            foreach (string id in StoneCatalog.AllIds)
            {
                int held = store.Runes(id);
                if (held > 0 && store.TakeRunes(id, held))
                {
                    Drop(StonePrefabs.Get(id), held, at);
                }
            }
            DropEssence(store, at);
        }

        private static void DropEssence(TableStore store, Vector3 at)
        {
            foreach (string id in EssenceKinds.All)
            {
                int held = store.Essence(id);
                if (held > 0 && store.TakeEssence(id, held))
                {
                    Drop(EssenceItems.Get(id), held, at);
                }
            }
            int raw = store.RawEssence;
            if (raw > 0 && store.TakeRaw(raw))
            {
                Drop(EssenceItems.Raw, raw, at);
            }
        }

        // A stack of the prefab's item at the world level, so it stacks with the player's own.
        private static ItemDrop.ItemData Stack(ItemDrop drop, GameObject prefab, int count)
        {
            ItemDrop.ItemData item = drop.m_itemData.Clone();
            item.m_dropPrefab = prefab;
            item.m_stack = count;
            item.m_worldLevel = (byte)Game.m_worldLevel;
            return item;
        }

        private static void Drop(GameObject? prefab, int count, Vector3 at)
        {
            ItemDrop? drop = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
            if (drop == null)
            {
                return;
            }
            int max = Mathf.Max(1, drop.m_itemData.m_shared.m_maxStackSize);
            for (int left = count; left > 0; left -= max)
            {
                ItemDrop.ItemData item = Stack(drop, prefab!, Mathf.Min(left, max));
                Vector3 position = at + Vector3.up * 0.5f + Random.insideUnitSphere * 0.3f;
                ItemDrop.DropItem(item, 0, position, Quaternion.Euler(0f, Random.Range(0, 360), 0f));
            }
        }
    }
}
