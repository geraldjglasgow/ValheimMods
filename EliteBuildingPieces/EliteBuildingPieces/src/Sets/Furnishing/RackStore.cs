using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// What hangs on a weapon rack, kept in the rack's ZDO, a place at a time: <c>ebp_rack&lt;n&gt;_item</c> (the item's
    /// prefab, 0 for an empty place), <c>_variant</c> and <c>_quality</c> for the look, and the whole item (durability,
    /// crafter, custom data) under the game's own numbered key and format (<see cref="ItemDrop.SaveToZDO"/>), as its
    /// armour stand does, so a game update that changes the format changes both sides. Written by the ZDO's owner only.
    /// </summary>
    public static class RackStore
    {
        private static readonly int[] items = Keys("item"), variants = Keys("variant"), qualities = Keys("quality");

        private static int[] Keys(string what)
        {
            int[] keys = new int[WeaponRackShape.Slots];
            for (int i = 0; i < keys.Length; i++)
                keys[i] = $"ebp_rack{i}_{what}".GetStableHashCode();
            return keys;
        }

        /// <summary>The prefab hash of the item in the place; 0 when it is empty.</summary>
        public static int Item(ZDO zdo, int slot) => zdo.GetInt(items[slot]);
        public static int Variant(ZDO zdo, int slot) => zdo.GetInt(variants[slot]);
        public static int Quality(ZDO zdo, int slot) => zdo.GetInt(qualities[slot], 1);

        /// <summary>The place counts as filled by its last write, so a failure before it leaves it empty.</summary>
        public static void Put(ZDO zdo, int slot, ItemDrop.ItemData item)
        {
            ItemDrop.ItemData one = item.Clone();
            (one.m_stack, one.m_equipped) = (1, false);
            ItemDrop.SaveToZDO(one, zdo, slot);
            zdo.Set(variants[slot], one.m_variant);
            zdo.Set(qualities[slot], one.m_quality);
            zdo.Set(items[slot], one.m_dropPrefab.name.GetStableHashCode());
        }

        public static void Clear(ZDO zdo, int slot) => zdo.Set(items[slot], 0);

        /// <summary>The item in the place as it was hung; null when it is empty or the game no longer has the item.</summary>
        public static ItemDrop.ItemData Read(ZDO zdo, int slot)
        {
            int hash = Item(zdo, slot);
            GameObject prefab = hash != 0 ? ObjectDB.instance.GetItemPrefab(hash) : null;
            if (prefab == null)
                return null;
            ItemDrop.ItemData item = prefab.GetComponent<ItemDrop>().m_itemData.Clone();
            item.m_dropPrefab = prefab;
            ItemDrop.LoadFromZDO(item, zdo, slot);
            (item.m_stack, item.m_equipped) = (1, false);
            return item;
        }

        /// <summary>Weapons, shields, tools and torches that come one to a slot and have a model to hold.</summary>
        public static bool Hangs(ItemDrop.ItemData item)
        {
            if (item?.m_dropPrefab == null || item.m_shared.m_maxStackSize > 1)
                return false;
            switch (item.m_shared.m_itemType)
            {
                case ItemDrop.ItemData.ItemType.OneHandedWeapon:
                case ItemDrop.ItemData.ItemType.TwoHandedWeapon:
                case ItemDrop.ItemData.ItemType.TwoHandedWeaponLeft:
                case ItemDrop.ItemData.ItemType.Bow:
                case ItemDrop.ItemData.ItemType.Shield:
                case ItemDrop.ItemData.ItemType.Tool:
                case ItemDrop.ItemData.ItemType.Torch:
                    return ItemStand.GetAttachPrefab(item.m_dropPrefab) != null;
                default:
                    return false;
            }
        }
    }
}
