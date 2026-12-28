using System.Collections.Generic;
using EliteCrafting.Items;
using UnityEngine;

namespace EliteCrafting.Tables.Window
{
    /// <summary>One thing the Trade tab takes: its prefab, icon and name, how many there are, and what a trade of it is.</summary>
    internal sealed class TradeOffer
    {
        public TradeOffer(string prefab, Sprite? icon, string nameKey, int unit, int gives, bool boss)
        {
            Prefab = prefab;
            Icon = icon;
            NameKey = nameKey;
            Unit = unit;
            Gives = gives;
            Boss = boss;
        }

        public string Prefab { get; }
        public Sprite? Icon { get; }
        public string NameKey { get; }

        /// <summary>How many one trade takes: 1 trophy, or <see cref="TrophyYields.RawPerEssence"/> Raw Essence.</summary>
        public int Unit { get; }

        /// <summary>The essences one trade gives.</summary>
        public int Gives { get; }

        /// <summary>A boss's trophy: only a press on it trades it, never Trade all trophies.</summary>
        public bool Boss { get; }

        public bool IsRaw => Prefab == EssenceItems.RawPrefab;

        /// <summary>How many the player has (Raw Essence: carried and in the table).</summary>
        public int Count { get; set; }

        /// <summary>How many trades that makes.</summary>
        public int Trades => Count / Unit;
    }

    /// <summary>
    /// What a player can trade at the Rune Table: the trophies they carry that it takes, one entry per kind in the order
    /// they lie in the inventory, then Raw Essence, carried or left in the table's pool.
    /// </summary>
    internal static class TradeOffers
    {
        public static void Gather(TableStore store, Inventory inventory, List<TradeOffer> into)
        {
            into.Clear();
            foreach (ItemDrop.ItemData item in inventory.GetAllItems())
            {
                string? prefab = ItemTier.PrefabName(item);
                if (prefab == null || !TrophyYields.TryGet(item, out int gives))
                {
                    continue;
                }
                TradeOffer? offer = into.Find(o => o.Prefab == prefab);
                if (offer == null)
                {
                    offer = new TradeOffer(prefab, item.GetIcon(), item.m_shared.m_name, 1, gives, TrophyYields.IsBoss(item));
                    into.Add(offer);
                }
                offer.Count += item.m_stack;
            }
            AddRaw(store, inventory, into);
        }

        private static void AddRaw(TableStore store, Inventory inventory, List<TradeOffer> into)
        {
            int raw = store.RawEssence + RuneBag.CountPrefab(inventory, EssenceItems.RawPrefab);
            if (raw > 0)
            {
                into.Add(new TradeOffer(EssenceItems.RawPrefab, TableIcons.RawEssence(), "$ecf_essence_item", TrophyYields.RawPerEssence, 1, boss: false)
                {
                    Count = raw,
                });
            }
        }

        /// <summary>Trades <paramref name="times"/> of the offer for the essence, into the table; the essences gained.</summary>
        public static int Trade(TableStore store, Inventory inventory, TradeOffer offer, int times, string essenceId)
        {
            times = Mathf.Min(times, offer.Trades);
            if (times <= 0 || !store.Writable)
            {
                return 0;
            }
            int left = times * offer.Unit;
            if (offer.IsRaw)
            {
                int pooled = Mathf.Min(left, store.RawEssence);
                store.TakeRaw(pooled);
                left -= pooled;
            }
            RuneBag.Take(inventory, offer.Prefab, left);
            int gained = times * offer.Gives;
            store.AddEssence(essenceId, gained);
            return gained;
        }
    }
}
