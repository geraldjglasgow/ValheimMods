using EliteCrafting.Affixes;
using EliteCrafting.Config;
using EliteCrafting.Items;
using EliteCrafting.Rolling;
using EliteCrafting.Rules;
using EliteCrafting.Stones;
using EliteCrafting.Text;

namespace EliteCrafting.Tables
{
    /// <summary>
    /// One inheritance at the Rune Table (rune-table.md section 5, user decision 2026-12-25): an old magic item is destroyed
    /// to move one of its inscriptions onto a plain item of the same class and at least its item level, which becomes Magic
    /// with it and one fresh inscription. It costs the inscription's own essence, one per item level of the new item. The
    /// new gear of each biome so starts from what the old had, and the Tempering Rune raises it to the new level's tiers.
    /// Runs on the client that has the table open; both items lie in its player's own inventory.
    /// </summary>
    internal sealed class Inheritance
    {
        private readonly TableStore _store;
        private readonly Player _player;

        public Inheritance(TableStore store, Player player, ItemDrop.ItemData? old, string? line, ItemDrop.ItemData? heir)
        {
            _store = store;
            _player = player;
            Old = old;
            Line = line;
            Heir = heir;
        }

        public ItemDrop.ItemData? Old { get; }

        /// <summary>The inscription id to move.</summary>
        public string? Line { get; }

        /// <summary>The plain item that receives it.</summary>
        public ItemDrop.ItemData? Heir { get; }

        public AffixDef? Def => ActiveRules.Current.Affixes.Get(Line);

        public Essence? Essence => Essences.Get(Def?.Essence);

        public int Cost => Heir != null ? Essences.CostOn(Heir) : 0;

        /// <summary>A magic item with an inscription to give: not sealed (sealed for good) and not a newer version's.</summary>
        public static bool IsSource(ItemDrop.ItemData item)
        {
            ItemState state = ItemState.Read(item);
            return state.IsMagic && state.HasAffixes && !state.IsSealed && !state.IsNewerFormat && ItemClasses.IsMagicBase(item);
        }

        /// <summary>A plain item that can receive from <paramref name="old"/>: the same class, at least its item level.</summary>
        public static bool IsHeir(ItemDrop.ItemData item, ItemDrop.ItemData old)
        {
            ItemState state = ItemState.Read(item);
            return item != old && !state.IsMagic && !state.IsSealed && !state.IsNewerFormat && ItemClasses.IsMagicBase(item)
                && ItemClasses.Classify(item).ClassId == ItemClasses.Classify(old).ClassId && ItemTier.Of(item) >= ItemTier.Of(old);
        }

        /// <summary>Why it cannot be done now, or null. Reads only.</summary>
        public StoneMessage? Refusal()
        {
            if (!_store.Writable)
            {
                return new StoneMessage("table_lost", new string[0]);
            }
            if (Old == null || Heir == null || Essence == null || !Carried() || !IsSource(Old) || !IsHeir(Heir, Old))
            {
                return new StoneMessage("inherit_pick", new string[0]);
            }
            if (_player.IsItemEquiped(Old))
            {
                return new StoneMessage("inherit_worn", new[] { Words.Localize(Old.m_shared.m_name) });
            }
            if (_player.IsItemEquiped(Heir) && !ModSettings.ModifyEquippedItems.Value)
            {
                return new StoneMessage("equipped", new string[0]);
            }
            return TableSupply.NotEnough(_store, Essence, Cost)
                ?? (Roll().Success ? null : new StoneMessage("no_eligible_affix", new string[0]));
        }

        /// <summary>Checks once more, writes the heir, takes the essence and destroys the old item. The message to show.</summary>
        public StoneMessage Commit()
        {
            StoneMessage? refusal = Refusal();
            if (refusal != null)
            {
                return refusal;
            }
            string line = StoneNames.Line(Moved(), Def);
            bool written;
            using (ItemChanges.Because(ItemChanges.Inherit))
            {
                written = ItemState.Write(Heir!, Roll().State!);
            }
            if (!written)
            {
                return new StoneMessage("no_eligible_affix", new string[0]);
            }
            _store.TakeEssence(Essence!.Id, Cost);
            _player.GetInventory().RemoveItem(Old);
            _store.MarkCast(StoneCatalog.BuiltInIds[0]);   // the Awakening Rune's colour: a plain item became Magic
            return new StoneMessage("inherited", new[] { Words.Localize(Heir!.m_shared.m_name), line });
        }

        private bool Carried() => _player.GetInventory().ContainsItem(Old) && _player.GetInventory().ContainsItem(Heir);

        private AffixRoll Moved()
        {
            ItemState old = ItemState.Read(Old);
            return old.Affixes[old.IndexOf(Line!)];
        }

        private RollOutcome Roll()
        {
            RuleSet rules = ActiveRules.Current;
            ItemState old = ItemState.Read(Old);
            RollContext context = RollContext.For(Heir!);
            int index = old.IndexOf(Line!);
            RarityDef? to = rules.Economy.BaseRarity != null ? rules.Economy.Next(rules.Economy.BaseRarity) : null;
            return to == null || index < 0 || !InheritOps.CanMove(old, index, context)
                ? RollOutcome.Fail(RollFailure.NoEligibleAffix)
                : ItemRoller.Inherit(ItemState.Read(Heir), to, old.Affixes[index], context);
        }
    }
}
