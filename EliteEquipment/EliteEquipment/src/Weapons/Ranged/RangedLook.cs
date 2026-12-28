using BundlePrefabs;
using EliteEquipment.Casters;
using UnityEngine;

using Object = UnityEngine.Object;
using SharedData = ItemDrop.ItemData.SharedData;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>What the crossbows, knives and bolts share as they are made: the workshop model in the game's own material, with the metal's shine, and the words and icon.</summary>
    public static class RangedLook
    {
        // Between the game's Silver Shield (0.65) and its Flametal Shield (0.77) lies polished; these are working tools.
        private const float MetalGloss = 0.5f;

        /// <summary>A copy of a bundle model under a parent, dressed, on its layer, with no colliders of its own.</summary>
        public static GameObject Place(string asset, string name, Transform parent, Material game)
        {
            GameObject model = RangedBundles.Model(asset);
            if (model == null)
                throw new System.InvalidOperationException($"the bundle has no {asset}");
            GameObject copy = Object.Instantiate(model, parent, false);
            copy.name = name;
            foreach (Transform part in copy.GetComponentsInChildren<Transform>(true))
                part.gameObject.layer = parent.gameObject.layer;
            HeldModel.Dress(copy, game, MetalGloss);
            return copy;
        }

        public static void Describe(GameObject item, string asset, string name, string description)
        {
            SharedData shared = item.GetComponent<ItemDrop>().m_itemData.m_shared;
            shared.m_name = name;
            shared.m_description = description;
            Sprite icon = RangedBundles.Icon(asset);
            if (icon != null)
                shared.m_icons = new[] { icon };
        }

        /// <summary>Every direct child that draws a mesh goes, and a LOD group that would keep switching to it.</summary>
        public static void Strip(GameObject copy)
        {
            WeaponParts.RemoveGameModel(copy.transform);
            WeaponParts.NoLod(copy);
        }

        /// <summary>The matte material the workshop's held things are lit with: the game's club's.</summary>
        public static Material Matte(GameObject club) => GameMaterials.Borrow(club, "attach");
    }
}
