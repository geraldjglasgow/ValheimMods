using System.Collections.Generic;
using EliteCrafting.Affixes;
using EliteCrafting.Items;
using EliteCrafting.Rolling;
using EliteCrafting.Rules;
using EliteCrafting.Stones;

namespace EliteCrafting.Tables.Window
{
    /// <summary>
    /// The Inscribe tab (rune-table.md section 4): your gear on the left, as the game's Upgrade tab lists it; on the right
    /// the chosen piece with its inscriptions, the five runes and the five essences the table holds, the cost and the
    /// Inscribe button, and Store all under the piece's name. A rune that rolls inscriptions takes an essence, and the pills
    /// show what it could give; the Tempering Rune shows the piece's own inscriptions as pills to pick one from. A press
    /// runs the same checks, confirm and commit as clicking a rune onto the item, paid by the table
    /// (<see cref="TableSupply"/>).
    /// </summary>
    internal sealed class InscribeTab : TableTab
    {
        private readonly List<ItemDrop.ItemData> _gear = new List<ItemDrop.ItemData>();
        private readonly List<ListRow> _rows = new List<ListRow>();
        private ItemDrop.ItemData? _item;
        private string _rune = StoneCatalog.BuiltInIds[0];
        private Essence? _essence;
        private string? _line;

        public override string Label => "$ecf_table_tab_inscribe";

        public override void Fill(TableView view)
        {
            GearList.Gather(view.Inventory, _gear, ItemClasses.IsMagicBase);
            if (_item == null || !_gear.Contains(_item))
            {
                _item = _gear.Count > 0 ? _gear[0] : null;
            }
            GearList.Rows(_gear, _item, _rows, Choose);
            view.Parts.List?.Fill(_rows);
            InscribePane.Fill(view, Choice(), PickLine);
        }

        /// <summary>Store all: every rune, chisel, gem and essence the player carries goes into the table.</summary>
        public override void Extra(TableView view) => StoreAll(view);

        /// <summary>A rune picked; with Shift the table's runes of that kind come out into the inventory (user 2026-10-07).</summary>
        public override void PickRune(int index)
        {
            _rune = StoneCatalog.BuiltInIds[index];
            if (TableWindow.ShiftHeld)
            {
                TakeOut(_rune);
            }
            TableWindow.MarkDirty();
        }

        // Picked once more, the essence is off again.
        public override void PickEssence(int index)
        {
            Essence? essence = EssenceRow.Clicked(index, TakeEssence);
            if (essence != null && Choice().Offers(essence))
            {
                _essence = _essence == essence ? null : essence;
                TableWindow.MarkDirty();
            }
        }

        public override void Act(TableView view, bool all)
        {
            InscribeChoice choice = Choice();
            ItemDrop.ItemData? rune = TableIcons.RuneItem(_rune);
            if (_item == null || rune == null || choice.NeedsPick)
            {
                return;
            }
            _line = choice.Line;   // stays the pick, so a line that reaches its best is not followed by another by itself
            StoneJob job = StoneJob.Create(view.Player, rune, _item, new TableSupply(view.Store, choice.Steering)).AtLine(view.Player, choice.Line);
            StoneResult result = StonePipeline.Evaluate(job);
            if (result.Refused)
            {
                StoneFeedback.Show(view.Player, result.Refusal!);
                return;
            }
            ConfirmGate.Pass(job, result, all);
        }

        private InscribeChoice Choice()
        {
            bool tempers = _item != null && TableIcons.Def(_rune)?.Verb == StoneVerb.Temper;
            string? line = tempers ? TemperOps.Pick(ItemState.Read(_item!), _line, RollContext.For(_item!)) : null;
            return new InscribeChoice(_item, _rune, _essence, line);
        }

        private void PickLine(string id)
        {
            _line = id;
            TableWindow.MarkDirty();
        }

        private void Choose(ItemDrop.ItemData item)
        {
            _item = item;
            _line = null;
            TableWindow.MarkDirty();
        }
    }
}
