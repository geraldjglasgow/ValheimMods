using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The ship's plans, opened with Shift + E at a launched ship's helm (<see cref="KwFitOutHelm"/>): place what is left of its
    /// fit-out, save the ship with everything aboard as a design, or forget the fit-out (pressed twice). The small sizes window
    /// (<see cref="KwForm"/>) with a button to a line; the note says what is left and what the player lacks.
    /// </summary>
    public static class KwFitOutWindow
    {
        private const string Title = "Ship's plans", Place = "Place the fit-out", Save = "Save as a design", Drop = "Forget the fit-out", Sure = "Forget it: are you sure?";
        private const int NoteLength = 120;

        public static void Open(Player player, KwFitOut fit)
        {
            KwForm.Open(Title, Rows(player, fit, false), _ => { }, _ => { }, noted: true);
            Note(player, fit);
        }

        private static List<KwField> Rows(Player player, KwFitOut fit, bool asked)
        {
            List<string> buttons = new List<string> { Save };
            if (fit.Pending)
            {
                buttons.Insert(0, Place);
                buttons.Add(asked ? Sure : Drop);
            }
            return new List<KwField> { KwField.Buttons("plans", "", buttons.ToArray(), -1, i => Press(player, fit, buttons[i]), 1) };
        }

        private static void Press(Player player, KwFitOut fit, string button)
        {
            if (fit == null || fit.Zdo == null)
            {
                KwForm.Close();
                return;
            }
            if (button == Drop)
            {
                KwForm.Refill(Title, Rows(player, fit, true));
                KwForm.Say("What is left of the fit-out is taken off this ship; the design keeps it");
                return;
            }
            KwForm.Close();
            if (button == Place)
                KwFitOutWork.Start(player, fit);
            else if (button == Sure)
                fit.Forget();
            else
                KwFitOutSave.Ask(player, fit.GetComponent<KwShipBody>(), "");
        }

        private static void Note(Player player, KwFitOut fit)
        {
            if (!fit.Pending)
                return;
            List<KwBpPiece> left = fit.Left().ConvertAll(p => p.Piece);
            string? lacking = KwFitOutCost.Free(player) ? null : KwBpCost.Missing(player, KwFitOutCost.Total(left));
            string text = lacking == null ? $"{KwFitOutWords.Pieces(left.Count)} to place, you can pay for all of it"
                : $"{KwFitOutWords.Pieces(left.Count)} to place, as many as you can pay for; short of {lacking}";
            KwForm.Say(text.Length > NoteLength ? text.Substring(0, NoteLength) + "..." : text);
        }
    }
}
