using System.Collections.Generic;
using System.Text;
using EliteCrafting.Text;
using UnityEngine;

namespace EliteCrafting.Tables.Window
{
    /// <summary>
    /// The Trade tab (rune-table.md section 3): the trophies you carry that the table takes, and any Raw Essence, on the
    /// left; on the right what one is worth and the five essences to choose from. Trade gives up one for essences of the
    /// chosen kind, Shift every one of that kind; Trade all trophies (under the name) every trophy but the bosses'.
    /// </summary>
    internal sealed class TradeTab : TableTab
    {
        private readonly List<TradeOffer> _offers = new List<TradeOffer>();
        private readonly List<ListRow> _rows = new List<ListRow>();
        private string? _chosen;
        private Essence _essence = Essences.All[0];

        public override string Label => "$ecf_table_tab_trade";

        public override void Fill(TableView view)
        {
            TradeOffers.Gather(view.Store, view.Inventory, _offers);
            TradeOffer? offer = Offer();
            _chosen = offer?.Prefab;
            _rows.Clear();
            foreach (TradeOffer row in _offers)
            {
                string prefab = row.Prefab;
                _rows.Add(new ListRow(row.Icon, Words.Localize(row.NameKey), row.Count.ToString(), null, row == offer,
                    dim: row.Trades == 0, () => Choose(prefab)));
            }
            view.Parts.List?.Fill(_rows);
            FillPane(view, offer);
        }

        public override void PickEssence(int index)
        {
            Essence? essence = EssenceRow.Clicked(index, TakeEssence);
            if (essence != null)
            {
                _essence = essence;
                TableWindow.MarkDirty();
            }
        }

        public override void Act(TableView view, bool all)
        {
            TradeOffer? offer = Offer();
            if (offer != null)
            {
                Report(view, TradeOffers.Trade(view.Store, view.Inventory, offer, all ? offer.Trades : 1, _essence.Id));
            }
        }

        /// <summary>Trade all trophies: every trophy the table takes but the bosses', out of the whole inventory, in one press.</summary>
        public override void Extra(TableView view)
        {
            TradeOffers.Gather(view.Store, view.Inventory, _offers);
            int gained = 0;
            foreach (TradeOffer offer in _offers)
            {
                if (ForAll(offer))
                {
                    gained += TradeOffers.Trade(view.Store, view.Inventory, offer, offer.Trades, _essence.Id);
                }
            }
            Report(view, gained);
        }

        private static bool ForAll(TradeOffer offer) => !offer.Boss && !offer.IsRaw;

        // One top-left line with the essences gained, and the game's crafting sound.
        private void Report(TableView view, int gained)
        {
            if (gained <= 0)
            {
                return;
            }
            view.Player.Message(MessageHud.MessageType.TopLeft,
                Words.Localize("$ecf_table_traded", gained.ToString(), Words.Localize(_essence.ItemKey)));
            InventoryGui.instance?.m_craftItemEffects.Create(view.Player.transform.position, Quaternion.identity);
        }

        private TradeOffer? Offer() => _offers.Find(o => o.Prefab == _chosen) ?? (_offers.Count > 0 ? _offers[0] : null);

        private void Choose(string prefab)
        {
            _chosen = prefab;
            TableWindow.MarkDirty();
        }

        private void FillPane(TableView view, TradeOffer? offer)
        {
            PanelParts parts = view.Parts;
            string name = Words.Localize(offer?.NameKey ?? "$ecf_table_no_trophies");
            PaneText.Header(parts, offer?.Icon, name);
            PaneText.Body(parts, offer != null ? Describe(offer) : Words.Localize("$ecf_table_no_trophies_desc"));
            PaneText.Labels(parts, null, "$ecf_table_label_trade");
            parts.Runes?.Show(false);
            EssenceRow.Fill(view, _essence, 0, essence => true);
            parts.Cost?.Clear();
            if (offer != null)
            {
                parts.Cost?.Add(offer.Icon, name, offer.Unit, offer.Trades > 0);
            }
            PaneText.Button(parts, "$ecf_table_trade", offer != null && offer.Trades > 0 && view.Store.Writable);
            PaneText.Extra(parts, "$ecf_table_trade_all", _offers.Exists(ForAll) && view.Store.Writable);
        }

        private string Describe(TradeOffer offer)
        {
            string kind = TableWords.Colored(Words.Localize(_essence.ItemKey), _essence.Color);
            var sb = new StringBuilder();
            sb.Append(Words.Localize(offer.IsRaw ? "$ecf_table_raw_worth" : "$ecf_table_trophy_worth", offer.Gives.ToString(), kind,
                offer.Unit.ToString()));
            if (offer.Trades > 0)
            {
                sb.Append('\n').Append(Words.Localize("$ecf_table_trade_every", offer.Count.ToString(), (offer.Trades * offer.Gives).ToString()));
            }
            if (offer.Boss)
            {
                sb.Append('\n').Append(Words.Localize("$ecf_table_trophy_boss"));
            }
            sb.Append("\n\n").Append(TableWords.Colored(Words.Localize(_essence.NameKey), _essence.Color)).Append(": ")
                .Append(Words.Localize("$ecf_essence_" + _essence.Id + "_gives"));
            return sb.ToString();
        }
    }
}
