using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The coins a stall has taken: a number in its ZDO, so they never need room among the goods, handed out as the game's own
    /// coins when its owner collects them or the stall breaks. Whether cheated coins are among them is kept too, since the
    /// game's traders pass that on as well.
    /// </summary>
    public static class StallCoins
    {
        private const string Item = "Coins", TakingsKey = "ebp_stall_coins", MarkedKey = "ebp_stall_coins_cheated";

        private static GameObject Prefab => ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab(Item) : null;

        /// <summary>The coin's name in an inventory; null while there is no item database.</summary>
        public static string Name => Prefab != null ? Prefab.GetComponent<ItemDrop>().m_itemData.m_shared.m_name : null;

        public static int In(MarketStall stall) => stall.Zdo.GetInt(TakingsKey);

        /// <summary>On the stall's owner.</summary>
        public static void Add(MarketStall stall, int coins, bool cheated)
        {
            stall.Zdo.Set(TakingsKey, In(stall) + coins);
            if (cheated)
                stall.Zdo.Set(MarkedKey, true);
        }

        /// <summary>On the stall's owner: as many as fit go into the bag, the rest stays. Gives how many went.</summary>
        public static int Collect(MarketStall stall, Inventory bag)
        {
            int all = In(stall), left = all;
            while (left > 0)
            {
                ItemDrop.ItemData coins = Stack(stall, left);
                if (coins == null)
                    break;
                int room = bag.HaveEmptySlot() ? coins.m_stack : bag.FindFreeStackSpace(coins.m_shared.m_name, coins.m_worldLevel);
                int part = coins.m_stack = Mathf.Min(room, coins.m_stack);
                if (part <= 0 || !bag.AddItem(coins))
                    break;
                left -= part;
            }
            Keep(stall, left);
            return all - left;
        }

        /// <summary>On the owner of a stall that breaks: they fall where it stood.</summary>
        public static void Spill(MarketStall stall)
        {
            int left = In(stall);
            while (left > 0)
            {
                ItemDrop.ItemData coins = Stack(stall, left);
                if (coins == null)
                    break;
                left -= coins.m_stack;
                Vector3 at = stall.transform.position + Vector3.up * 0.8f + Random.insideUnitSphere * 0.3f;
                ItemDrop.DropItem(coins, 0, at, Quaternion.Euler(0f, Random.Range(0, 360), 0f));
            }
            Keep(stall, left);
        }

        private static void Keep(MarketStall stall, int left)
        {
            stall.Zdo.Set(TakingsKey, left);
            if (left == 0)
                stall.Zdo.Set(MarkedKey, false);
        }

        // At most this many, and never more than a stack holds.
        private static ItemDrop.ItemData Stack(MarketStall stall, int most)
        {
            GameObject prefab = Prefab;
            if (prefab == null)
                return null;
            ItemDrop.ItemData coins = prefab.GetComponent<ItemDrop>().m_itemData.Clone();
            (coins.m_dropPrefab, coins.m_stack) = (prefab, Mathf.Min(most, coins.m_shared.m_maxStackSize));
            (coins.m_worldLevel, coins.m_cheated) = ((byte)Game.m_worldLevel, stall.Zdo.GetBool(MarkedKey));
            return coins;
        }
    }
}
