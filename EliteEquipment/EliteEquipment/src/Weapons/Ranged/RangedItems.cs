using System;
using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// Makes the crossbows, throwing knives and bolts once per process, on every peer (dedicated server included), when
    /// <see cref="WeaponItems"/> first sees the game's items, and adds them (and what flies, to the scene) to every scene's and
    /// database's list. They exist whether the switch is on or not, so those already made always load. One that cannot be made
    /// is logged and left out.
    /// </summary>
    public static class RangedItems
    {
        private const string Arbalest = "CrossbowArbalest";
        private static bool built;

        /// <summary>Everything in the list, made first when it has not been (the main menu's list is empty at first).</summary>
        public static void Prepare(List<GameObject> prefabs, bool scene)
        {
            Build(prefabs);
            foreach (CrossbowSet set in CrossbowSets.All)
                Add(prefabs, set.Item);
            foreach (KnifeSet set in KnifeSets.All)
            {
                Add(prefabs, set.Item);
                Add(prefabs, scene ? set.Projectile : null);
            }
            foreach (BoltSet set in BoltSets.All)
            {
                Add(prefabs, set.Item);
                Add(prefabs, scene ? set.Projectile : null);
            }
        }

        private static void Build(List<GameObject> prefabs)
        {
            if (built || prefabs == null || Find(prefabs, Arbalest) == null)
                return;
            built = true;
            Material matte = RangedLook.Matte(Need(prefabs, "Club"));
            GameObject arbalest = Need(prefabs, Arbalest), bow = Need(prefabs, "Bow"), knife = Need(prefabs, "KnifeCopper");
            GameObject spear = Need(prefabs, "SpearFlint"), bolt = Need(prefabs, "BoltIron");
            ReloadSounds.FromBow(bow.GetComponent<ItemDrop>());
            foreach (CrossbowSet set in CrossbowSets.All)
                Make(set.Prefab, () => set.Item = CrossbowItem.Build(set, arbalest, bow, matte));
            foreach (KnifeSet set in KnifeSets.All)
                Make(set.Prefab, () => KnifeItem.Build(set, knife, spear, matte));
            foreach (BoltSet set in BoltSets.All)
                Make(set.Prefab, () => BoltItem.Build(set, bolt, matte));
        }

        private static void Make(string prefab, Action build)
        {
            try
            {
                build();
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"EliteEquipment: the {prefab} could not be made and is not in the game: {e}");
            }
        }

        private static void Add(List<GameObject> prefabs, GameObject prefab)
        {
            if (prefab != null && !prefabs.Contains(prefab))
                prefabs.Add(prefab);
        }

        private static GameObject Need(List<GameObject> prefabs, string name) =>
            Find(prefabs, name) ?? throw new InvalidOperationException($"the game has no {name}");

        private static GameObject Find(List<GameObject> prefabs, string name) => prefabs.Find(p => p != null && p.name == name);
    }
}
