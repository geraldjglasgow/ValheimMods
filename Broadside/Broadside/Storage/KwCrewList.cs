using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Broadside
{
    /// <summary>
    /// Who a sea chest is locked to, as its ZDO keeps it (<see cref="KwCrewLock"/>): <c>crew1|id:name|id:name</c>, the player
    /// ids the game knows characters by and the names they went by, whoever locked it first; empty when it is not locked.
    /// Names lose the two separators and anything that would read as markup. An entry that does not read is passed over.
    /// Plain data, checked offline.
    /// </summary>
    public sealed class KwCrewList
    {
        /// <summary>The most a chest is locked to.</summary>
        public const int Most = 64;

        private const string Head = "crew1";
        private readonly List<(long Id, string Name)> crew = new List<(long Id, string Name)>();

        public IReadOnlyList<(long Id, string Name)> Crew => crew;
        public bool Empty => crew.Count == 0;

        /// <summary>One more of the crew; no one twice, and no one past <see cref="Most"/>.</summary>
        public void Add(long id, string name)
        {
            if (id != 0L && crew.Count < Most && !Has(id))
                crew.Add((id, Clean(name)));
        }

        public bool Has(long id)
        {
            foreach ((long one, _) in crew)
            {
                if (one == id)
                    return true;
            }
            return false;
        }

        public string Write() => Empty ? "" : Head + string.Concat(crew.Select(c => "|" + c.Id.ToString(CultureInfo.InvariantCulture) + ":" + c.Name));

        public static KwCrewList Read(string text)
        {
            KwCrewList list = new KwCrewList();
            string[] parts = text.Split('|');
            for (int i = 1; i < parts.Length && parts[0] == Head; i++)
            {
                int cut = parts[i].IndexOf(':');
                if (cut > 0 && long.TryParse(parts[i].Substring(0, cut), NumberStyles.Integer, CultureInfo.InvariantCulture, out long id))
                    list.Add(id, parts[i].Substring(cut + 1));
            }
            return list;
        }

        /// <summary>The names in words: "Anna, Bo and Cato", or the first few "and 3 more".</summary>
        public string Names(int most)
        {
            List<string> names = crew.Select(c => c.Name).ToList();
            if (names.Count <= 1)
                return names.Count == 1 ? names[0] : "";
            if (names.Count <= most)
                return string.Join(", ", names.Take(names.Count - 1)) + " and " + names[names.Count - 1];
            return string.Join(", ", names.Take(most)) + $" and {names.Count - most} more";
        }

        private static string Clean(string name)
        {
            string kept = new string((name ?? "").Where(c => c != '|' && c != ':' && c != '<' && c != '>' && c != '$' && !char.IsControl(c)).ToArray()).Trim();
            return kept.Length == 0 ? "someone" : kept.Length > 24 ? kept.Substring(0, 24) : kept;
        }
    }
}
