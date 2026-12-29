using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// What happens at a stall, each on the game of the player who does it, which owns the stall by then
    /// (<see cref="MarketStall.Deal"/>): goods, coins and prices change hands in one step.
    /// </summary>
    public static class StallDeals
    {
        /// <summary>One purchase, if the stall still offers what the buyer was shown at the same price.</summary>
        public static void Buy(MarketStall stall, StallOffer shown)
        {
            Player buyer = Player.m_localPlayer;
            if (buyer == null || buyer.IsDead())
                return;
            StallOffer offer = stall.Offers(false).Find(shown.Same);
            string coin = StallCoins.Name, no = Refusal(buyer.GetInventory(), offer, coin);
            if (no != null)
            {
                buyer.Message(MessageHud.MessageType.Center, no);
                return;
            }
            bool cheated = buyer.GetInventory().ItemCheated(coin);
            buyer.GetInventory().RemoveItem(coin, offer.Coins);
            ItemDrop.ItemData goods = offer.TakeFrom(stall.Goods);
            goods.m_cheated |= cheated;
            StallCoins.Add(stall, offer.Coins, cheated);
            Hand(buyer, goods, offer.Lot);
        }

        private static string Refusal(Inventory bag, StallOffer offer, string coin)
        {
            if (offer == null)
                return Lang.Get("ebp_town_stall_changed");
            if (coin == null || bag.CountItems(coin) < offer.Coins)
                return "$msg_missingrequirement";
            return bag.CanAddItem(offer.Sample, offer.Lot) ? null : "$inventory_full";
        }

        // What does not fit after all lies at the buyer's feet.
        private static void Hand(Player buyer, ItemDrop.ItemData goods, int lot)
        {
            ItemDrop.ItemData shown = goods.Clone();
            if (!buyer.GetInventory().AddItem(goods))
                ItemDrop.DropItem(goods, 0, buyer.transform.position + buyer.transform.forward + Vector3.up, buyer.transform.rotation);
            buyer.ShowPickupMessage(shown, lot);
            if (StoreGui.instance != null)
                StoreGui.instance.m_buyEffects.Create(buyer.transform.position, Quaternion.identity);
        }

        /// <summary>The owner's price for a kind of goods; none takes it off the list.</summary>
        public static void Price(MarketStall stall, string kind, StallPrice price)
        {
            if (!stall.Mine)
                return;
            StallBook book = StallBook.Read(stall.Zdo);
            book.Set(kind, price);
            book.Write(stall.Zdo);
        }

        /// <summary>The owner takes the coins.</summary>
        public static void Collect(MarketStall stall)
        {
            Player owner = Player.m_localPlayer;
            if (owner == null || !stall.Mine)
                return;
            int all = StallCoins.In(stall), got = StallCoins.Collect(stall, owner.GetInventory());
            string said = got > 0 ? Lang.Format("ebp_town_stall_collected", got) : all > 0 ? "$inventory_full" : Lang.Get("ebp_town_stall_nocoins");
            owner.Message(MessageHud.MessageType.Center, said);
            if (got > 0 && StoreGui.instance != null)
                StoreGui.instance.m_sellEffects.Create(owner.transform.position, Quaternion.identity);
        }
    }
}
