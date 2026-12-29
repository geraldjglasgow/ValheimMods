using System.Collections.Generic;
using Translations;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The stall as the game's own shop window sees it: a trader with nobody behind it, whose goods are the stall's offers. The
    /// window then does what it does for Haldor (the list, the mouse and the gamepad, closing when one walks away);
    /// <see cref="StallWindow"/> sends its buttons here instead of to its own trade, which makes goods out of nothing.
    /// </summary>
    public sealed class StallTrader : Trader
    {
        private readonly Dictionary<string, TradeItem> lines = new Dictionary<string, TradeItem>();

        /// <summary>The offers behind the window's lines, in the same order.</summary>
        public List<StallOffer> Offers { get; private set; } = new List<StallOffer>();

        public MarketStall Stall { get; private set; }

        // The game's trader looks round, greets and talks: a stall does not.
        private new void Start()
        {
        }

        private new void Update()
        {
        }

        public void Keep(MarketStall owner)
        {
            Stall = owner;
            m_name = owner.Title;
            owner.Changed += Refresh;
        }

        private void OnDestroy()
        {
            if (Stall != null)
                Stall.Changed -= Refresh;
        }

        private bool Shown => StoreGui.instance != null && StoreGui.instance.m_trader == this && StoreGui.IsVisible();

        public void Open()
        {
            if (StoreGui.instance == null)
                return;
            Fill();
            StoreGui.instance.Show(this);
        }

        // Goods can change many times in one step: the window follows once, right after.
        private void Refresh()
        {
            if (Shown && !IsInvoking(nameof(Follow)))
                Invoke(nameof(Follow), 0.05f);
        }

        private void Follow()
        {
            if (!Shown || !Stall.Valid)
                return;
            Fill();
            // The window cannot show an empty list.
            if (Offers.Count == 0)
                StoreGui.instance.Hide();
            else
                StoreGui.instance.FillList();
        }

        // A line keeps its object while the goods are there, so what the player has picked stays picked.
        private void Fill()
        {
            Offers = Stall.Offers(Stall.Mine);
            m_items.Clear();
            foreach (StallOffer offer in Offers)
            {
                if (!lines.TryGetValue(offer.Line, out TradeItem line))
                    lines[offer.Line] = line = new TradeItem { m_tooltip = "" };
                (line.m_prefab, line.m_stack, line.m_price) = (offer.Sample.m_dropPrefab.GetComponent<ItemDrop>(), offer.Lot, offer.Coins);
                m_items.Add(line);
            }
        }

        /// <summary>The window's button on a line: buy it, or for the owner, set its price.</summary>
        public void Choose(TradeItem line)
        {
            int at = m_items.IndexOf(line);
            if (at < 0 || at >= Offers.Count)
                return;
            StallOffer offer = Offers[at];
            if (Stall.Mine)
                TextInput.instance.RequestText(new Pricing(Stall, offer), Lang.Format("ebp_town_stall_ask", Localization.instance.Localize(offer.Sample.m_shared.m_name)), 9);
            else
                Stall.Deal(stall => StallDeals.Buy(stall, offer));
        }

        /// <summary>The game's text window, asking for a price.</summary>
        private sealed class Pricing : TextReceiver
        {
            private readonly MarketStall stall;
            private readonly StallOffer offer;

            public Pricing(MarketStall stall, StallOffer offer)
            {
                (this.stall, this.offer) = (stall, offer);
            }

            public string GetText() => offer.Price.ToString();

            public void SetText(string text)
            {
                if (stall != null)
                    stall.Deal(s => StallDeals.Price(s, offer.Kind, StallPrice.Read(text)));
            }
        }
    }
}
