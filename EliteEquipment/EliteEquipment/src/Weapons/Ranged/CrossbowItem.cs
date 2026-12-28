using System.Linq;
using BundlePrefabs;
using EliteEquipment.Casters;
using UnityEngine;

using Object = UnityEngine.Object;
using SharedData = ItemDrop.ItemData.SharedData;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// A crossbow item: a copy of the game's Arbalest for the game's crossbow handling (held in the left hand, the reload a
    /// minor action, its loaded state shared by the game, the Crossbows skill, any bolt as ammo, its place on the back), with
    /// our own model in place of the Arbalest's two (the game's switch between "Unloaded" and "Loaded" is left with nothing to
    /// show: <see cref="CrossbowHold"/> moves ours), our own reload, damage, bolt speed and kick.
    /// </summary>
    public static class CrossbowItem
    {
        private const string Holder = "attach";
        private const string Smoke = "vfx_arbalest_fire";
        // What a level adds, as the game's own bows and crossbows have it.
        private const float PerLevel = 3f;

        public static GameObject Build(CrossbowSet set, GameObject arbalest, GameObject bow, Material matte)
        {
            GameObject item = PrefabBench.Copy(arbalest, set.Prefab);
            Transform holder = item.transform.Find(Holder);
            Empty(holder.Find("Unloaded"));
            Empty(holder.Find("Loaded"));
            GameObject model = RangedLook.Place(set.Asset, CrossbowModel.Name, holder, matte);
            CrossbowModel parts = CrossbowModel.In(holder) ?? throw new System.InvalidOperationException($"{set.Asset} lacks its limbs");
            parts.Pose(0f, 0f, 1f);
            parts.Bolt(false);
            Fit(holder, ModelBounds.In(model, holder));
            RangedLook.Describe(item, set.Asset, set.Token, set.DescriptionToken);
            SharedData shared = item.GetComponent<ItemDrop>().m_itemData.m_shared;
            shared.m_damages = set.Damage;
            shared.m_damagesPerLevel = new HitData.DamageTypes { m_pierce = PerLevel };
            shared.m_attackForce = set.Force;
            shared.m_hitVariant = WandItem.PlainHit;
            Shoot(shared, set, bow.GetComponent<ItemDrop>().m_itemData.m_shared);
            return item;
        }

        /// <summary>The Arbalest's shot with our reload, speed and kick, flying where it is aimed (the Arbalest shoots a degree low).</summary>
        private static void Shoot(SharedData shared, CrossbowSet set, SharedData bow)
        {
            Attack attack = shared.m_attack;
            attack.m_reloadTime = set.Seconds;
            attack.m_projectileVel = set.Speed;
            attack.m_recoilPushback = set.Kick;
            attack.m_launchAngle = 0f;
            shared.m_triggerEffect = NoSmoke(shared.m_triggerEffect);
            attack.m_triggerEffect = NoSmoke(attack.m_triggerEffect);
            if (set.Reload != ReloadKind.Hand)
                return;
            // One spanned by hand twangs like a bow; the Arbalest's crack is a windlass's.
            shared.m_triggerEffect = bow.m_triggerEffect;
            attack.m_triggerEffect = bow.m_attack.m_triggerEffect;
        }

        private static EffectList NoSmoke(EffectList effects) => new EffectList
        {
            m_effectPrefabs = effects.m_effectPrefabs.Where(e => e.m_prefab == null || e.m_prefab.name != Smoke).ToArray(),
        };

        /// <summary>One of the Arbalest's two models emptied, its object left for the game's switch.</summary>
        private static void Empty(Transform slot)
        {
            if (slot == null)
                return;
            Object.DestroyImmediate(slot.GetComponent<MeshRenderer>());
            Object.DestroyImmediate(slot.GetComponent<MeshFilter>());
            for (int i = slot.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(slot.GetChild(i).gameObject);
        }

        /// <summary>A box round ours in place of the Arbalest's mesh collider, and the upgrade glow over it.</summary>
        private static void Fit(Transform holder, Bounds bounds)
        {
            Transform old = holder.Find("Collider");
            if (old != null)
                Object.DestroyImmediate(old.GetComponent<MeshCollider>());
            HeldModel.Collide(holder, bounds);
            HeldModel.Glow(holder, bounds);
        }
    }
}
