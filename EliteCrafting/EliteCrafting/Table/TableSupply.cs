using EliteCrafting.Rolling;
using EliteCrafting.Stones;
using EliteCrafting.Text;

namespace EliteCrafting.Tables
{
    /// <summary>
    /// The Rune Table paying for one use (rune-table.md section 4): the rune, chisel or gem from the table's store, and,
    /// when an essence was added, one of it per item level. Only what the table holds (user 2026-10-07: "the chisel must be
    /// in the table to use it with the cut socket button"); stones you carry are used the normal way, clicked onto an item.
    /// Made per press; pays on the client that holds the table open (its ZDO owner).
    /// </summary>
    internal sealed class TableSupply : IRuneSupply
    {
        private readonly TableStore _store;
        private readonly Essence? _essence;

        public TableSupply(TableStore store, Essence? essence)
        {
            _store = store;
            _essence = essence;
        }

        public string? Essence => _essence?.Id;

        public int Held(string? runeId) => runeId == null ? 0 : _store.Runes(runeId);

        public StoneMessage? Shortfall(StoneJob job)
        {
            if (!_store.Writable)
            {
                return new StoneMessage("table_lost", new string[0]);
            }
            if (_essence == null)
            {
                return null;
            }
            if (!EssenceReach.Offered(_essence.Id, job.RollContext()))
            {
                return new StoneMessage("essence_too_few", new[] { Words.Localize(_essence.ItemKey) });
            }
            return NotEnough(_store, _essence, Essences.CostOn(job.Target));
        }

        /// <summary>The refusal when the table holds less than <paramref name="cost"/> of the essence, else null.</summary>
        public static StoneMessage? NotEnough(TableStore store, Essence essence, int cost) =>
            store.Essence(essence.Id) >= cost
                ? null
                : new StoneMessage("not_enough_essence", new[] { cost.ToString(), Words.Localize(essence.ItemKey) });

        public void Pay(StoneJob job)
        {
            string? runeId = job.Def?.Id;
            if (runeId != null && job.Cost > 0)
            {
                _store.TakeRunes(runeId, job.Cost);
            }
            if (runeId != null)
            {
                _store.MarkCast(runeId);
            }
            if (_essence != null)
            {
                _store.TakeEssence(_essence.Id, Essences.CostOn(job.Target));
            }
        }
    }
}
