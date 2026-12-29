using System.Collections.Generic;
using System.Linq;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// One line of what a stall sells: a kind of goods, how much of it lies there, and what one purchase gives and costs. Things
    /// that do not stack are each a line of their own, since two swords of one kind differ in wear and maker.
    /// </summary>
    public sealed class StallOffer
    {
        private StallOffer(ItemDrop.ItemData sample, int have, StallPrice price)
        {
            (Sample, Kind, Have, Price) = (sample, StallBook.Kind(sample), have, price);
            // The last few of a lot are sold for their share, rounded up, so nothing is left lying unsellable.
            Lot = Mathf.Min(Mathf.Max(1, price.Lot), have, sample.m_shared.m_maxStackSize);
            Coins = Lot == price.Lot ? price.Coins : Mathf.CeilToInt((float)price.Coins * Lot / Mathf.Max(1, price.Lot));
        }

        /// <summary>The goods themselves (the first stack of them).</summary>
        public ItemDrop.ItemData Sample { get; }
        public string Kind { get; }
        public int Have { get; }
        public StallPrice Price { get; }

        /// <summary>What one purchase gives, and what it costs.</summary>
        public int Lot { get; }
        public int Coins { get; }

        private bool Alone => Sample.m_shared.m_maxStackSize <= 1;

        /// <summary>Its line in the shop's window, kept while the list is refreshed: which goods, and which one of them.</summary>
        public string Line => Alone ? Kind + "@" + Sample.m_gridPos.x + "," + Sample.m_gridPos.y : Kind;

        /// <summary>Whether a buyer who was shown the other gets the same for the same.</summary>
        public bool Same(StallOffer other) => Line == other.Line && Lot == other.Lot && Coins == other.Coins;

        /// <summary>What a stall sells, in the order it lies there; for its owner also what has no price yet.</summary>
        public static List<StallOffer> List(Inventory goods, StallBook book, bool unpriced)
        {
            List<StallOffer> offers = new List<StallOffer>();
            foreach (ItemDrop.ItemData item in goods.GetAllItemsInGridOrder().Where(i => i.m_dropPrefab != null))
            {
                string kind = StallBook.Kind(item);
                StallPrice price = book.Of(kind);
                bool alone = item.m_shared.m_maxStackSize <= 1;
                if ((price.Set || unpriced) && (alone || !offers.Exists(o => o.Kind == kind)))
                    offers.Add(new StallOffer(item, alone ? 1 : Count(goods, kind), price));
            }
            return offers;
        }

        private static int Count(Inventory goods, string kind) =>
            goods.GetAllItems().Where(i => i.m_dropPrefab != null && StallBook.Kind(i) == kind).Sum(i => i.m_stack);

        /// <summary>Takes one purchase's worth out of the stall and hands it over as one stack.</summary>
        public ItemDrop.ItemData TakeFrom(Inventory goods)
        {
            ItemDrop.ItemData bought = Sample.Clone();
            (bought.m_stack, bought.m_equipped) = (Lot, false);
            int left = Lot;
            foreach (ItemDrop.ItemData item in goods.GetAllItemsInGridOrder())
            {
                if (left <= 0 || (Alone ? item != Sample : item.m_dropPrefab == null || StallBook.Kind(item) != Kind))
                    continue;
                int part = Mathf.Min(left, item.m_stack);
                left -= part;
                bought.m_cheated |= item.m_cheated;
                goods.RemoveItem(item, part);
            }
            return bought;
        }

        /// <summary>Its name as a buyer reads it: how good it is, and how many one purchase gives.</summary>
        public string Name()
        {
            string name = Localization.instance.Localize(Sample.m_shared.m_name);
            if (Sample.m_shared.m_maxQuality > 1 && Sample.m_quality > 1)
                name = Lang.Format("ebp_town_stall_quality", name, Sample.m_quality);
            return Lot > 1 ? name + " x" + Lot : name;
        }
    }
}
