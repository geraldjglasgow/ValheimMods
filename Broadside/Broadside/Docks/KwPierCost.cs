using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a dock costs in its material's item: 1 per 2 m² of deck, 1 per 4 m of its length (joists, cap beams and curbs) and
    /// 1 per 4 m of pilings, rounded up for each section; and, for a material something binds (<see cref="KwPierKind.Bound"/>:
    /// the silver, or the tar and black metal), its share of that for each section, rounded up too. So the section's piece
    /// gives back exactly what it took when it is removed with the hammer (its own requirements, set from its saved shape on
    /// every peer, <see cref="KwPier"/>; the game's own drop on removal or when it breaks), and a dock of several sections costs
    /// what they give back together. A ladder and a lantern's post go by the same shares. Plain numbers.
    /// </summary>
    public static class KwPierCost
    {
        private const float PerDeckArea = 0.5f, PerLength = 0.25f, PerPiling = 0.25f;

        /// <summary>One section's cost in its material's item (at least 1).</summary>
        public static int Amount(KwPierSpec spec)
        {
            float piles = 0f;
            foreach (Vector2 depth in spec.Depths)
                piles += depth.x + depth.y;
            float cost = spec.Length * spec.Width * PerDeckArea + spec.Length * PerLength + piles * PerPiling;
            return Mathf.Max(1, Mathf.CeilToInt(cost - 0.001f));
        }

        /// <summary>So many of a material's item, with what binds them.</summary>
        public static List<(string Item, int Amount)> Items(KwPierKind kind, int amount)
        {
            List<(string Item, int Amount)> items = new List<(string Item, int Amount)> { (kind.Item, amount) };
            foreach ((string item, float share) in kind.Bound)
                items.Add((item, Mathf.Max(1, Mathf.CeilToInt(amount * share - 0.001f))));
            return items;
        }

        /// <summary>Several sections' cost together, item by item: the sum of what each one gives back.</summary>
        public static List<(string Item, int Amount)> Items(KwPierKind kind, IEnumerable<KwPierSpec> sections)
        {
            List<(string Item, int Amount)> total = new List<(string Item, int Amount)>();
            foreach (KwPierSpec spec in sections)
            {
                foreach ((string item, int amount) in Items(kind, Amount(spec)))
                    KwBpCost.Add(total, item, amount);
            }
            return total;
        }

        /// <summary>So many of a material's item and what binds them, as the game's requirements.</summary>
        public static Piece.Requirement[] Requirements(KwPierKind kind, int amount, bool recover) => Requirements(Items(kind, amount), recover);

        /// <summary>
        /// Items as the game's requirements (recovered: a built piece's, given back when it is removed; not: the tool's, which the
        /// game takes at the click). An item the game lacks is left out.
        /// </summary>
        public static Piece.Requirement[] Requirements(IEnumerable<(string Item, int Amount)> items, bool recover)
        {
            List<Piece.Requirement> made = new List<Piece.Requirement>();
            foreach ((string item, int amount) in items)
            {
                ItemDrop? drop = Drop(item);
                if (drop != null && amount > 0)
                    made.Add(new Piece.Requirement { m_resItem = drop, m_amount = amount, m_recover = recover });
            }
            return made.ToArray();
        }

        /// <summary>
        /// Whether the player has met everything a material is made of (or builds free): the game's hammer drops a piece that
        /// costs an item its player has never held, so nothing in hand is ever priced in one.
        /// </summary>
        public static bool Known(Player player, KwPierKind kind)
        {
            if (!Known(player, kind.Item))
                return false;
            foreach ((string item, _) in kind.Bound)
            {
                if (!Known(player, item))
                    return false;
            }
            return true;
        }

        private static bool Known(Player player, string item)
        {
            ItemDrop? drop = Drop(item);
            return drop != null && (player.NoCostCheat() || player.m_knownMaterial.Contains(drop.m_itemData.m_shared.m_name));
        }

        private static ItemDrop? Drop(string item) => ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab(item)?.GetComponent<ItemDrop>() : null;
    }
}
