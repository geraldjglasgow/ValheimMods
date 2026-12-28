using System.Collections.Generic;
using EliteCrafting.Affixes;
using EliteCrafting.Rolling;
using EliteCrafting.Stones;
using EliteCrafting.Text;

namespace EliteCrafting.Tables.Window
{
    /// <summary>
    /// The Inherit tab (rune-table.md section 5): your magic gear on the left; on the right the chosen old item, its
    /// inscriptions as pills to pick the one to hand on, and in the rune row the plain items you carry that can receive it
    /// (same class, at least its item level). Inherit destroys the old item, so it asks first the way the destructive runes
    /// do (<see cref="ConfirmGate.Ask"/>). The work is <see cref="Inheritance"/>'s.
    /// </summary>
    internal sealed class InheritTab : TableTab
    {
        private readonly List<ItemDrop.ItemData> _gear = new List<ItemDrop.ItemData>();
        private readonly List<ItemDrop.ItemData> _heirs = new List<ItemDrop.ItemData>();
        private readonly List<ListRow> _rows = new List<ListRow>();
        private ItemDrop.ItemData? _old;
        private ItemDrop.ItemData? _heir;
        private string? _line;

        public override string Label => "$ecf_table_tab_inherit";

        public override void Fill(TableView view)
        {
            GearList.Gather(view.Inventory, _gear, Inheritance.IsSource);
            if (_old == null || !_gear.Contains(_old))
            {
                _old = _gear.Count > 0 ? _gear[0] : null;
            }
            _heirs.Clear();
            if (_old != null)
            {
                GearList.Gather(view.Inventory, _heirs, item => Inheritance.IsHeir(item, _old));
            }
            if (_heir == null || !_heirs.Contains(_heir))
            {
                _heir = _heirs.Count > 0 ? _heirs[0] : null;
            }
            _line = Line();
            GearList.Rows(_gear, _old, _rows, Choose);
            view.Parts.List?.Fill(_rows);
            InheritPane.Fill(view, Chosen(view), _heirs, PickLine);
        }

        /// <summary>One of the plain items in the row.</summary>
        public override void PickRune(int index)
        {
            if (index < _heirs.Count)
            {
                _heir = _heirs[index];
                TableWindow.MarkDirty();
            }
        }

        public override void Extra(TableView view) => StoreAll(view);

        public override void Act(TableView view, bool all)
        {
            Inheritance chosen = Chosen(view);
            StoneMessage? refusal = chosen.Refusal();
            if (refusal != null)
            {
                StoneFeedback.Show(view.Player, refusal);
                return;
            }
            string old = Words.Localize(chosen.Old!.m_shared.m_name);
            var ask = new Question(Words.Localize("$ecf_ui_inherit_title", old), Words.Localize("$ecf_ui_inherit_body", old),
                new StoneMessage("inherit_confirm", new[] { old }));
            ConfirmGate.Ask(view.Player, ask, all, () => Commit(view, chosen), () => TableWindow.Run(v => Commit(v, chosen)));
        }

        private static void Commit(TableView view, Inheritance chosen) => StoneFeedback.Show(view.Player, chosen.Commit());

        private Inheritance Chosen(TableView view) => new Inheritance(view.Store, view.Player, _old, _line, _heir);

        // The picked inscription while it can still move, else the first that can.
        private string? Line()
        {
            if (_old == null)
            {
                return null;
            }
            ItemState state = ItemState.Read(_old);
            RollContext context = RollContext.For(_heir ?? _old);
            string? first = null;
            for (int i = 0; i < state.AffixCount; i++)
            {
                if (InheritOps.CanMove(state, i, context))
                {
                    first ??= state.Affixes[i].Id;
                    if (state.Affixes[i].Id == _line)
                    {
                        return _line;
                    }
                }
            }
            return first;
        }

        private void PickLine(string id)
        {
            _line = id;
            TableWindow.MarkDirty();
        }

        private void Choose(ItemDrop.ItemData item)
        {
            _old = item;
            TableWindow.MarkDirty();
        }
    }
}
