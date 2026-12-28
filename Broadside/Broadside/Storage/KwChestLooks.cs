using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>What a sea chest's parts are made of, each a material of the game's (<see cref="KwChestLooks"/>).</summary>
    public enum KwChestLook
    {
        Planks, Leather, FineWood, Bronze, DarkWood, Iron, CarvedWood, Silver, Tarred, BlackMetal, Ashwood, Flametal, Ember, Timberwood, Bloodgold, Rope,
    }

    /// <summary>
    /// The sea chests' materials: the rudders' and cannons' looks of the game's own (<see cref="KwTierMaterials"/>), the
    /// game's rope, and tarred boards (a dark copy of the plank wood). Found once.
    /// </summary>
    public static class KwChestLooks
    {
        private static readonly Color Tar = new Color(0.33f, 0.29f, 0.27f);
        private static readonly Dictionary<KwChestLook, Material?> found = new Dictionary<KwChestLook, Material?>();

        /// <summary>The look's material; null only when the kit has no plank wood either.</summary>
        public static Material? Of(KwChestLook look)
        {
            if (found.TryGetValue(look, out Material? made) && made != null)
                return made;
            return found[look] = Make(look);
        }

        private static Material? Make(KwChestLook look) => look switch
        {
            KwChestLook.Tarred => Tarred(),
            KwChestLook.Rope => KwSailCloth.Rope != null ? KwSailCloth.Rope : KwTierMaterials.Of(KwLook.Leather),
            _ => KwTierMaterials.Of(Shared(look)),
        };

        /// <summary>The rudders' look a chest's look is; the plank wood for the chests' own.</summary>
        public static KwLook Shared(KwChestLook look) => look switch
        {
            KwChestLook.Leather => KwLook.Leather,
            KwChestLook.FineWood => KwLook.FineWood,
            KwChestLook.Bronze => KwLook.Bronze,
            KwChestLook.DarkWood => KwLook.DarkWood,
            KwChestLook.Iron => KwLook.Iron,
            KwChestLook.CarvedWood => KwLook.CarvedWood,
            KwChestLook.Silver => KwLook.Silver,
            KwChestLook.BlackMetal => KwLook.BlackMetal,
            KwChestLook.Ashwood => KwLook.Ashwood,
            KwChestLook.Flametal => KwLook.Flametal,
            KwChestLook.Ember => KwLook.Ember,
            KwChestLook.Timberwood => KwLook.Timberwood,
            KwChestLook.Bloodgold => KwLook.Bloodgold,
            _ => KwLook.Planks,
        };

        private static Material? Tarred()
        {
            Material? planks = KwPrefabs.Planks;
            return planks == null ? null : new Material(planks) { name = "bs_tarred", color = Tar };
        }
    }
}
