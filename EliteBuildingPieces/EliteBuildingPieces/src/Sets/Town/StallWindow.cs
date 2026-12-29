using TMPro;
using Translations;
using UnityEngine;
using UnityEngine.UI;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The game's shop window while it shows a stall: the stall's name over it, the goods as they really are, and its buttons'
    /// words. For the stall's owner it is the price list: the buy button sets a price, the sell button collects the coins.
    /// A buyer has no sell button. Everything is put back when the window closes, for the game's own traders.
    /// </summary>
    public static class StallWindow
    {
        private static TMP_Text topic, buy;
        private static string topicWas, buyWas, sellWas;
        private static UITooltip sell;
        private static GameObject hidden;

        /// <summary>The stall the window shows; null while it shows a trader of the game's, or nothing.</summary>
        public static StallTrader Of(StoreGui gui) => gui.m_trader is StallTrader trader && trader != null && trader.Stall != null ? trader : null;

        public static void Dress(StoreGui gui, StallTrader trader)
        {
            Undress();
            topic = Text(gui.m_rootPanel.transform.Find("topic"));
            if (topic != null)
                (topicWas, topic.text) = (topic.text, Localization.instance.Localize(trader.Stall.Title));
            if (!trader.Stall.Mine)
            {
                // The sell button stands on a panel of its own beside the window.
                Transform panel = gui.m_sellButton.transform.parent;
                hidden = panel != gui.m_rootPanel.transform ? panel.gameObject : gui.m_sellButton.gameObject;
                hidden.SetActive(false);
                return;
            }
            buy = Text(gui.m_buyButton.transform.Find("Text"));
            if (buy != null)
                (buyWas, buy.text) = (buy.text, Lang.Get("ebp_town_stall_setprice"));
            sell = gui.m_sellButton.GetComponent<UITooltip>();
            if (sell != null)
                sellWas = sell.m_text;
        }

        private static TMP_Text Text(Transform at) => at != null ? at.GetComponent<TMP_Text>() : null;

        public static void Undress()
        {
            if (topic != null)
                topic.text = topicWas;
            if (buy != null)
                buy.text = buyWas;
            if (sell != null)
                sell.m_text = sellWas;
            if (hidden != null)
                hidden.SetActive(true);
            (topic, buy, sell, hidden) = (null, null, null, null);
        }

        /// <summary>What the owner would collect, on the button that does it.</summary>
        public static void Takings(StoreGui gui, StallTrader trader)
        {
            int coins = trader.Stall.Mine && trader.Stall.Valid ? StallCoins.In(trader.Stall) : 0;
            gui.m_sellButton.interactable = coins > 0;
            if (sell != null)
                sell.m_text = Lang.Format("ebp_town_stall_collect", coins);
        }

        /// <summary>The window writes its lines for an item's prefab: here for the thing that lies on the counter.</summary>
        public static void Lines(StoreGui gui, StallTrader trader)
        {
            bool mine = trader.Stall.Mine;
            for (int i = 0; i < gui.m_itemList.Count && i < trader.Offers.Count; i++)
            {
                StallOffer offer = trader.Offers[i];
                Transform line = gui.m_itemList[i].transform;
                string name = mine && offer.Have > 1 ? offer.Name() + " (" + offer.Have + ")" : offer.Name();
                Image icon = line.Find("icon").GetComponent<Image>();
                TMP_Text label = line.Find("name").GetComponent<TMP_Text>(), price = Utils.FindChild(line, "price").GetComponent<TMP_Text>();
                (icon.sprite, label.text) = (offer.Sample.GetIcon(), name);
                line.GetComponent<UITooltip>().Set(name, offer.Sample.GetTooltip(offer.Lot), gui.m_tooltipAnchor);
                if (mine)
                    (icon.color, label.color, price.color, price.text) = (Color.white, Color.white, Color.white, offer.Price.Set ? offer.Coins.ToString() : "-");
            }
        }
    }
}
