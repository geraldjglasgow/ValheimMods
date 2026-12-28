using System.Collections.Generic;
using Translations;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// What a page found again is good for (features/casters.md, "Ranks"): used on a book that already holds its spell, it
    /// raises the spell a rank, to <see cref="Most"/>, each rank above the first <see cref="Saving"/> off its eitr. Kept on
    /// the book beside its pages (item custom data <see cref="Key"/>: <c>mend=2,volley=3</c>; a spell not named is at rank
    /// 1), so it goes where the book goes; taking the page out gives back every page that went in.
    /// </summary>
    public static class PageRanks
    {
        public const string Key = "EliteEquipment.ranks";
        public const int Most = 3;
        public const float Saving = 0.15f;

        private static readonly string[] Numerals = { "", "", " II", " III" };

        public static int Of(ItemDrop.ItemData book, Spell spell)
        {
            if (book == null || spell == null || !book.m_customData.TryGetValue(Key, out string text))
                return 1;
            foreach (string entry in text.Split(','))
            {
                int at = entry.IndexOf('=');
                if (at > 0 && entry.Substring(0, at) == spell.Key && int.TryParse(entry.Substring(at + 1), out int rank))
                    return Mathf.Clamp(rank, 1, Most);
            }
            return 1;
        }

        /// <summary>One rank more; false at the highest.</summary>
        public static bool Raise(ItemDrop.ItemData book, Spell spell)
        {
            int rank = Of(book, spell);
            if (rank >= Most)
                return false;
            Set(book, spell, rank + 1);
            return true;
        }

        public static void Clear(ItemDrop.ItemData book, Spell spell) => Set(book, spell, 1);

        /// <summary>The spell's name with its rank in this book ("Mend II"), the first rank unsaid.</summary>
        public static string Title(ItemDrop.ItemData book, Spell spell) => Lang.Get(spell.Token) + Numerals[Of(book, spell)];

        /// <summary>What is left of a spell's eitr at its rank in the caster's held book.</summary>
        public static float CostLeft(Humanoid caster, Spell spell) => 1f - Saving * (Of(CasterGearWorn.Book(caster), spell) - 1);

        /// <summary>The book's pages and ranks as saved, compared to see whether either changed.</summary>
        public static string Stamp(ItemDrop.ItemData book) =>
            BookPages.Text(book) + "|" + (book.m_customData.TryGetValue(Key, out string ranks) ? ranks : "");

        private static void Set(ItemDrop.ItemData book, Spell spell, int rank)
        {
            var entries = new List<string>();
            foreach (Spell other in Spells.All)
            {
                int now = other == spell ? rank : Of(book, other);
                if (now > 1)
                    entries.Add(other.Key + "=" + now);
            }
            if (entries.Count > 0)
                book.m_customData[Key] = string.Join(",", entries);
            else
                book.m_customData.Remove(Key);
        }
    }
}
