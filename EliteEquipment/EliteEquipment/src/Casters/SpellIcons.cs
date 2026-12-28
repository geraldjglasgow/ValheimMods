using System.Collections.Generic;
using PlateColumn;
using UnityEngine;
using UnityEngine.Rendering;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// A spell's icon (<see cref="Of"/>: the ring, the Spellbook, the spell bar, its status effects) and its page's
    /// (<see cref="Page"/>), each loaded once: the first fourteen spells' out of the bundle <c>ee_spells_meadows</c>, the
    /// stage spells' from the PNGs embedded beside it (<c>assets/spells/&lt;name&gt;.png</c>, the workshop's
    /// <c>assets/ee_spells_stages</c>). None on a machine that draws nothing.
    /// </summary>
    public static class SpellIcons
    {
        private static readonly Dictionary<string, Sprite> found = new Dictionary<string, Sprite>();

        public static Sprite Of(Spell spell) => Get(spell.Icon);

        /// <summary>The page item's icon.</summary>
        public static Sprite Page(Spell spell) => Get(spell.ItemIcon);

        private static Sprite Get(string name)
        {
            if (found.TryGetValue(name, out Sprite icon))
                return icon;
            icon = CasterBundles.Find(CasterBundles.Spells, name);
            if (icon == null && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null)
                icon = CasterSafe.Run("spell icon " + name, () =>
                    EmbeddedSprite.Load(typeof(SpellIcons).Assembly, "EliteEquipment.assets.spells." + name + ".png", name));
            if (icon == null && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null)
                Plugin.Log.LogWarning($"EliteEquipment: there is no icon {name}");
            found[name] = icon;
            return icon;
        }
    }
}
