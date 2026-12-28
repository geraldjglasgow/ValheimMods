using System;
using EliteCrafting.Config;
using EliteCrafting.Text;

namespace EliteCrafting.Stones
{
    /// <summary>
    /// Pipeline step 13 (applying-stones.md section 4): runes with <c>confirm: true</c> (synced, per rune: the Serpent Rune
    /// by default) and the Rune Table's inheritance ask first, in the way this player chose (<c>Confirm destructive
    /// runes</c>, local and unsynced). Last on purpose: only a use that would succeed is ever confirmed. Local player only.
    /// <list type="bullet">
    /// <item><c>HoldShift</c>: applies only while Shift / the gamepad left trigger is held - the grid reports that as
    /// <c>Modifier.Split</c>, which vanilla ignores while an item is carried.</item>
    /// <item><c>Dialog</c>: the game's yes/no popup; Yes re-runs steps 1-12 (the inventory may have changed while it was
    /// open) and commits that fresh result. Falls back to HoldShift when no popup host exists.</item>
    /// <item><c>Off</c>: no gate.</item>
    /// </list>
    /// </summary>
    internal static class ConfirmGate
    {
        public static void Pass(StoneJob job, StoneResult result, bool shiftHeld)
        {
            if (!job.Def!.Confirm)
            {
                StoneCommit.Commit(job, result);
                return;
            }
            var ask = new Question(Words.Localize("$ecf_ui_confirm_title", job.StoneName),
                Words.Localize("$ecf_ui_confirm_body", job.ItemName, job.StoneName),
                StoneResult.Refuse("confirm_required", job.StoneName).Refusal!);
            Ask(job.Player, ask, shiftHeld, () => StoneCommit.Commit(job, result), () => Confirmed(job));
        }

        /// <summary>
        /// Runs <paramref name="now"/> when nothing needs asking (Shift held, or the gate off), else asks:
        /// <paramref name="afterYes"/> answers the dialog's Yes and must check everything again.
        /// </summary>
        public static void Ask(Player player, Question question, bool shiftHeld, Action now, Action afterYes)
        {
            ConfirmMode mode = ModSettings.ConfirmDestructiveStones?.Value ?? ConfirmMode.HoldShift;
            if (mode == ConfirmMode.Dialog && UnifiedPopup.IsAvailable())
            {
                UnifiedPopup.Push(new YesNoPopup(question.Title, question.Body, () => Yes(afterYes), UnifiedPopup.Pop, localizeText: false));
                return;
            }
            if (mode == ConfirmMode.Off || shiftHeld)
            {
                now();
                return;
            }
            StoneFeedback.Show(player, question.HoldShift);
        }

        private static void Yes(Action afterYes)
        {
            UnifiedPopup.Pop();
            afterYes();
        }

        private static void Confirmed(StoneJob asked)
        {
            Player player = Player.m_localPlayer;
            if (player == null)
            {
                return;
            }
            StoneJob job = asked.Again(player);
            StoneResult result = StonePipeline.Evaluate(job);
            if (result.Refused)
            {
                StoneFeedback.Show(player, result.Refusal!);
                return;
            }
            StoneCommit.Commit(job, result);
        }
    }

    /// <summary>What the confirm gate asks: the dialog's title and body, and the message that says to hold Shift.</summary>
    internal readonly struct Question
    {
        public Question(string title, string body, StoneMessage holdShift)
        {
            Title = title;
            Body = body;
            HoldShift = holdShift;
        }

        public string Title { get; }
        public string Body { get; }
        public StoneMessage HoldShift { get; }
    }
}
