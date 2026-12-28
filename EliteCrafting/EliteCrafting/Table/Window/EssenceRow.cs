using System;
using UnityEngine;

namespace EliteCrafting.Tables.Window
{
    /// <summary>
    /// The row of the five essences with what the table holds of each, on the Inscribe and Trade tabs: grey where an
    /// essence cannot be chosen (the rune ignores essence, or the essence has too little to give the item), dim where the
    /// table holds less than a use costs.
    /// </summary>
    internal static class EssenceRow
    {
        /// <summary><paramref name="offered"/> says which can be chosen; <paramref name="cost"/> 0 when nothing is paid.</summary>
        public static void Fill(TableView view, Essence? chosen, int cost, Func<Essence, bool> offered)
        {
            SlotRow? row = view.Parts.Essences;
            if (row == null)
            {
                return;
            }
            row.Show(true);
            row.Fit(Essences.All.Length);
            for (int i = 0; i < row.Count && i < Essences.All.Length; i++)
            {
                Essence essence = Essences.All[i];
                int held = view.Store.Essence(essence.Id);
                bool open = offered(essence);
                Sprite? grey = open ? null : EssenceIcons.Grey(essence);
                row[i].Show(grey != null ? grey : EssenceIcons.Of(essence), null, InscribePane.Held(held), true,
                    dim: open ? held < cost : grey == null);
                row[i].Choose(open && essence == chosen, essence.Color);
            }
        }

        /// <summary>The essence at a clicked slot, or null; with Shift held the table's of that kind come out instead.</summary>
        public static Essence? Clicked(int index, Action<string> takeOut)
        {
            if (index < 0 || index >= Essences.All.Length)
            {
                return null;
            }
            if (TableWindow.ShiftHeld)
            {
                takeOut(Essences.All[index].Id);
                return null;
            }
            return Essences.All[index];
        }
    }
}
