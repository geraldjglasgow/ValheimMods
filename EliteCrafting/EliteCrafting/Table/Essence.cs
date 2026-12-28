using UnityEngine;

namespace EliteCrafting.Tables
{
    /// <summary>
    /// How one essence looks at the Rune Table (rune-table.md section 3). Which inscriptions it guarantees is the rules'
    /// (<c>AffixDef.Essence</c>), its item is <see cref="EssenceItems"/>'s.
    /// </summary>
    internal sealed class Essence
    {
        public Essence(string id, string iconItem, Color color)
        {
            Id = id;
            IconItem = iconItem;
            Color = color;
        }

        /// <summary>One of <c>Rules.EssenceKinds</c>.</summary>
        public string Id { get; }

        /// <summary>The game item whose icon stands for it when its own is missing.</summary>
        public string IconItem { get; }

        /// <summary>Its colour: the name in texts, the pills, the chosen mark, the item's glow.</summary>
        public Color Color { get; }

        /// <summary>The localization key of its name: "Might".</summary>
        public string NameKey => "$ecf_essence_" + Id;

        /// <summary>The localization key of its item: "Essence of Might".</summary>
        public string ItemKey => "$ecf_essence_item_" + Id;
    }
}
