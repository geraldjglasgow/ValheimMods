using System.Collections.Generic;
using EliteCrafting.Rolling;
using EliteCrafting.Rules;
using EliteCrafting.Text;

namespace EliteCrafting.Stones
{
    /// <summary>
    /// A Tempering Rune clicked onto an item with several inscriptions it could improve: the game's yes/no popup asks
    /// about each in turn ("Temper +7 health T6?"), Yes tempers that one, No asks about the next, No on the last keeps the
    /// rune. The one tempered last on the same item is asked about first, so using a stack takes one Yes each. The Rune
    /// Table shows them all to pick from instead. Local player only.
    /// </summary>
    internal static class LineChooser
    {
        private static ItemDrop.ItemData? _lastItem;
        private static string? _lastLine;

        public static void Ask(StoneJob job)
        {
            if (!UnifiedPopup.IsAvailable())
            {
                StoneFeedback.Show(job.Player, StoneResult.Refuse("temper_at_table").Refusal!);
                return;
            }
            List<string> lines = TemperOps.Candidates(job.State, job.RollContext());
            if (_lastItem == job.Target && _lastLine != null && lines.Remove(_lastLine))
            {
                lines.Insert(0, _lastLine);
            }
            AskAt(job, lines, 0);
        }

        private static void AskAt(StoneJob job, List<string> lines, int index)
        {
            if (index >= lines.Count)
            {
                return;
            }
            AffixDef? def = job.Rules.Affixes.Get(lines[index]);
            string line = StoneNames.Line(job.State.Affixes[job.State.IndexOf(lines[index])], def);
            string title = Words.Localize("$ecf_ui_temper_title", job.ItemName);
            string body = Words.Localize("$ecf_ui_temper_body", line);
            UnifiedPopup.Push(new YesNoPopup(title, body, () => Chosen(job, lines[index]), () => Next(job, lines, index), localizeText: false));
        }

        private static void Next(StoneJob job, List<string> lines, int index)
        {
            UnifiedPopup.Pop();
            AskAt(job, lines, index + 1);
        }

        // Every check again (the inventory may have changed while the popup was open), aimed at the line, then the commit.
        private static void Chosen(StoneJob asked, string line)
        {
            UnifiedPopup.Pop();
            Player player = Player.m_localPlayer;
            if (player == null)
            {
                return;
            }
            _lastItem = asked.Target;
            _lastLine = line;
            StoneJob job = asked.AtLine(player, line);
            StoneResult result = StonePipeline.Evaluate(job);
            if (result.Refused)
            {
                StoneFeedback.Show(player, result.Refusal!);
                return;
            }
            StoneCommit.Commit(job, result);
        }
    }
}
