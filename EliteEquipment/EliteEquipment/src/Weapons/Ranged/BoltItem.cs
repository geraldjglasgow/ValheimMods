using BundlePrefabs;
using EliteEquipment.Casters;
using UnityEngine;

using SharedData = ItemDrop.ItemData.SharedData;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// A bolt: a copy of the game's Iron Bolt (its stack, weight and ammo type, so any crossbow shoots it) and of what it
    /// flies as, each wearing ours; the trail behind it stays the game's.
    /// </summary>
    public static class BoltItem
    {
        private const string Model = "ee_bolt";
        // Ours has its nock at its origin and is 0.62 m long: its middle, and how far the game's bolt lies behind its point of flight.
        private const float Middle = 0.31f, Behind = 0.56f;

        public static void Build(BoltSet set, GameObject game, Material matte)
        {
            GameObject item = PrefabBench.Copy(game, set.Prefab);
            SharedData shared = item.GetComponent<ItemDrop>().m_itemData.m_shared;
            GameObject flies = shared.m_attack.m_attackProjectile;
            RangedLook.Strip(item);
            GameObject model = RangedLook.Place(set.Asset, Model, item.transform, matte);
            model.transform.localPosition = new Vector3(0f, 0f, -Middle);
            HeldModel.Collide(item.transform, ModelBounds.In(model, item.transform));
            RangedLook.Describe(item, set.Asset, set.Token, set.DescriptionToken);
            shared.m_damages = set.Damage;
            set.Projectile = Flying(set, flies, matte);
            shared.m_attack.m_attackProjectile = set.Projectile;
            set.Item = item;
        }

        private static GameObject Flying(BoltSet set, GameObject game, Material matte)
        {
            GameObject copy = PrefabBench.Copy(game, "EE_projectile_" + set.Asset.Substring(3));
            RangedLook.Strip(copy);
            GameObject model = RangedLook.Place(set.Asset, Model, copy.transform, matte);
            model.transform.localPosition = new Vector3(0f, 0f, -Behind);
            Projectile projectile = copy.GetComponent<Projectile>();
            if (projectile.m_visual == null)
                projectile.m_visual = model;
            return copy;
        }
    }
}
