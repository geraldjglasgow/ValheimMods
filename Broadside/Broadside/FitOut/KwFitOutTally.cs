using System.Collections.Generic;
using System.Linq;

namespace Broadside
{
    /// <summary>
    /// What became of a fit-out's pieces as they were placed, and the message that says it: how many are aboard now, and
    /// each reason some are not with the pieces it kept out, by name. Plain data.
    /// </summary>
    public sealed class KwFitOutTally
    {
        private const int MostNames = 4;
        private readonly Dictionary<KwFitOutWhy, Dictionary<string, int>> left = new Dictionary<KwFitOutWhy, Dictionary<string, int>>();

        /// <summary>Pieces placed now.</summary>
        public int Placed { get; set; }

        /// <summary>Pieces not placed.</summary>
        public int Left => left.Values.Sum(names => names.Values.Sum());

        public void Leave(KwFitOutWhy why, string name)
        {
            if (!left.TryGetValue(why, out Dictionary<string, int> names))
                left[why] = names = new Dictionary<string, int>();
            names[name] = names.TryGetValue(name, out int count) ? count + 1 : 1;
        }

        public string Words(string? broken)
        {
            string placed = Placed == 1 ? "1 piece of the fit-out placed" : $"{Placed} pieces of the fit-out placed";
            string text = broken != null ? $"{placed}: {broken}" : Left == 0 ? $"{placed}: the ship is fitted out" : placed;
            foreach (KeyValuePair<KwFitOutWhy, Dictionary<string, int>> pair in left.OrderBy(p => p.Key))
                text += $"\n{Reason(pair.Key)}: {Names(pair.Value)}";
            return text;
        }

        private static string Names(Dictionary<string, int> names)
        {
            List<string> shown = names.OrderByDescending(n => n.Value).Take(MostNames).Select(n => n.Value > 1 ? $"{n.Value} {n.Key}" : n.Key).ToList();
            int more = names.Skip(MostNames).Count();
            return string.Join(", ", shown) + (more > 0 ? $" and {more} more kinds" : "");
        }

        private static string Reason(KwFitOutWhy why) => why switch
        {
            KwFitOutWhy.Unknown => "Not in this game, left out",
            KwFitOutWhy.NotAboard => "Not built on a launched ship here, left out",
            KwFitOutWhy.Away => "Not on this ship, left out",
            KwFitOutWhy.Warded => "Warded, still to place",
            KwFitOutWhy.Station => "No crafting station near, still to place",
            _ => "Not enough to pay, still to place",
        };
    }
}
