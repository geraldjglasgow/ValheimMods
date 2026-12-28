using EliteCrafting.Affixes;
using EliteCrafting.Rolling;
using EliteCrafting.Rules;

namespace EliteCrafting.Tables.Window
{
    /// <summary>What the Inscribe tab has chosen: the gear, the rune, the essence (null for none) and the line to temper.</summary>
    internal readonly struct InscribeChoice
    {
        private readonly Essence? _essence;

        public InscribeChoice(ItemDrop.ItemData? item, string rune, Essence? essence, string? line)
        {
            Item = item;
            Rune = rune;
            _essence = essence;
            Line = line;
        }

        public ItemDrop.ItemData? Item { get; }
        public string Rune { get; }

        /// <summary>The inscription id the Tempering Rune works on; null for every other rune.</summary>
        public string? Line { get; }

        public StoneDef? Def => TableIcons.Def(Rune);

        public bool Tempers => Def?.Verb == StoneVerb.Temper;

        /// <summary>The Tempering Rune without an inscription picked: nothing to press until the player picks one.</summary>
        public bool NeedsPick => Tempers && Line == null;

        /// <summary>Whether the rune takes the item as it is now (its rarity).</summary>
        public bool RuneApplies
        {
            get
            {
                string? rarity = Item != null ? RarityOf(Item) : null;
                return rarity != null && Def != null && Def.AppliesToRarity(rarity);
            }
        }

        /// <summary>The essence that steers the next press: chosen, for a rune that rolls, with enough to give this item.</summary>
        public Essence? Steering => _essence != null && Offers(_essence) ? _essence : null;

        public int EssenceCost => Item != null ? Essences.CostOn(Item) : 0;

        /// <summary>Whether the essence can be added now: the rune rolls inscriptions and the essence has enough for the item.</summary>
        public bool Offers(Essence essence) =>
            Item != null && TableIcons.Steers(Def) && EssenceReach.Offered(essence.Id, RollContext.For(Item));

        /// <summary>Runes one use costs on this item (the rune's cost for the item's rarity; 1 when unknown).</summary>
        public int RuneCost
        {
            get
            {
                string rarity = (Item != null ? RarityOf(Item) : null) ?? "";
                return Def != null ? System.Math.Max(Def.CostFor(rarity), 0) : 1;
            }
        }

        private static string? RarityOf(ItemDrop.ItemData item)
        {
            ItemState state = ItemState.Read(item);
            return state.IsMagic ? state.RarityId : ActiveRules.Current.Economy.BaseRarity?.Id;
        }
    }
}
