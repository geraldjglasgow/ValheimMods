using System.Collections.Generic;
using System.Globalization;
using System.Text;
using EliteCrafting.Rules;

namespace EliteCrafting.Loot
{
    /// <summary>
    /// Totals of <see cref="LootRoller.Simulate"/>: how many kills, how many of each stone and each gear rarity. Console
    /// output is English and not localized (DECISIONS LOC-3).
    /// </summary>
    public sealed class LootSimulation
    {
        private readonly SortedDictionary<string, int> _stones = new SortedDictionary<string, int>(System.StringComparer.Ordinal);
        private readonly SortedDictionary<string, int> _essences = new SortedDictionary<string, int>(System.StringComparer.Ordinal);
        private readonly Dictionary<string, int> _rarities = new Dictionary<string, int>(System.StringComparer.Ordinal);

        internal LootSimulation(int tier, int stars, string? creature)
        {
            Tier = tier;
            Stars = stars;
            Creature = creature;
        }

        public int Tier { get; }
        public int Stars { get; }
        public string? Creature { get; }
        public int Kills { get; private set; }
        public int StoneCount { get; private set; }
        public int GearCount { get; private set; }

        /// <summary>Kills that dropped essence, times the kinds each dropped.</summary>
        public int EssenceDropCount { get; private set; }
        public IReadOnlyDictionary<string, int> Stones => _stones;
        public IReadOnlyDictionary<string, int> Rarities => _rarities;

        internal void Add(LootPlan plan)
        {
            Kills++;
            StoneCount += plan.Stones.Count;
            GearCount += plan.Gear.Count;
            EssenceDropCount += plan.Essences.Count;
            foreach (StoneDef stone in plan.Stones)
            {
                _stones.TryGetValue(stone.Id, out int n);
                _stones[stone.Id] = n + 1;
            }
            foreach (EssenceDrop essence in plan.Essences)
            {
                _essences.TryGetValue(essence.Kind, out int n);
                _essences[essence.Kind] = n + 1;
            }
            foreach (RarityDef rarity in plan.Gear)
            {
                _rarities.TryGetValue(rarity.Id, out int n);
                _rarities[rarity.Id] = n + 1;
            }
        }

        public override string ToString()
        {
            StringBuilder text = new StringBuilder();
            text.Append($"{Kills} kills, tier {Tier}, stars {Stars}{(Creature != null ? ", as " + Creature : "")}: ");
            text.Append($"{StoneCount} runes ({PerKill(StoneCount)}/kill), {EssenceDropCount} essences ({PerKill(EssenceDropCount)}/kill), {GearCount} gear ({PerKill(GearCount)}/kill)\n");
            AppendCounts(text, "runes", _stones, StoneCount);
            AppendCounts(text, "essences", _essences, EssenceDropCount);
            AppendCounts(text, "gear", _rarities, GearCount);
            return text.ToString();
        }

        private string PerKill(int count) =>
            (Kills == 0 ? 0.0 : (double)count / Kills).ToString("0.####", CultureInfo.InvariantCulture);

        private static void AppendCounts(StringBuilder text, string label, IEnumerable<KeyValuePair<string, int>> counts, int total)
        {
            text.Append("  ").Append(label).Append(':');
            foreach (KeyValuePair<string, int> pair in counts)
            {
                double share = total == 0 ? 0.0 : 100.0 * pair.Value / total;
                text.Append(' ').Append(pair.Key).Append(' ').Append(pair.Value)
                    .Append(" (").Append(share.ToString("0.#", CultureInfo.InvariantCulture)).Append("%)");
            }
            text.Append('\n');
        }
    }
}
