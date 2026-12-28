using System.Collections.Generic;
using EliteCrafting.Affixes;
using EliteCrafting.Rolling;
using EliteCrafting.Rules;

namespace EliteCrafting.Stones
{
    /// <summary>
    /// <c>temper</c> (the Tempering Rune, user decision 2026-12-25; it took the Cleansing Rune's place, id and tablet): one
    /// inscription the player picks rolls its tier and value again, and the better of the old and the new one stays
    /// (<see cref="TemperOps"/>). The Rune Table hands the pick in (<see cref="StoneJob.Line"/>); a rune clicked onto an item
    /// asks for it when more than one inscription could improve (<see cref="LineChooser"/>). The rune is used either way:
    /// what is left to chance is whether it helps.
    /// </summary>
    internal sealed class TemperVerb : IStoneVerb
    {
        public StoneResult Run(StoneJob job)
        {
            RollContext context = job.RollContext();
            List<string> lines = TemperOps.Candidates(job.State, context);
            if (lines.Count == 0)
            {
                return StoneResult.Refuse("temper_nothing", job.ItemName);
            }
            string? line = job.Line ?? (lines.Count == 1 ? lines[0] : null);
            if (line == null)
            {
                return StoneResult.ChooseLine();
            }
            return lines.Contains(line) ? Temper(job, line, context) : StoneResult.Refuse("temper_best", StoneNames.Affix(job.Rules, line));
        }

        private static StoneResult Temper(StoneJob job, string line, RollContext context)
        {
            AffixRoll held = job.State.Affixes[job.State.IndexOf(line)];
            RollOutcome outcome = ItemRoller.Temper(job.State, line, context, out AffixRoll rolled);
            if (!outcome.Success)
            {
                return StoneResult.Refuse("temper_nothing", job.ItemName);
            }
            AffixDef def = job.Rules.Affixes.Get(line)!;
            bool better = TemperOps.Better(def, rolled.Value, held.Value);
            return StoneResult.Success(outcome.State!, better ? "tempered" : "temper_held", StoneNames.Line(rolled, def));
        }
    }
}
