using BundlePrefabs;
using EliteEquipment.Casters;
using UnityEngine;

using Object = UnityEngine.Object;
using SharedData = ItemDrop.ItemData.SharedData;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// A metal's throwing knives: a copy of the game's Copper Knife (the Knives skill, its place on the hip, its sounds) that
    /// stacks, never wears and is thrown, both attacks made from the Flint Spear's throw: a projectile that uses one up and
    /// leaves it where it lands. The knife that flies is a copy of the spear's projectile, ours turning end over end in it.
    /// In the hand two more lie hidden beside the first, for the fan (<see cref="KnifeHold"/>).
    /// </summary>
    public static class KnifeItem
    {
        public const string Model = "ee_tknife", FanLeft = "ee_tknife_left", FanRight = "ee_tknife_right";

        private const string Holder = "attach";
        private const string Trail = "trail";
        private const float FanTurn = 24f, FanStamina = 2.4f, FanDamage = 0.85f;
        private const float Speed = 32f, Gravity = 7f, Flight = 2.5f, Spin = 1500f, Backstab = 4f, Weight = 0.3f, Force = 10f, TrailSize = 0.35f;
        // The middle of a fist's hole in the hand's attach, where the wands are held too (HeldModel); a knife's balance point.
        private static readonly Vector3 InFist = new Vector3(0.025f, 0f, 0f);
        private const float Balance = 0.09f;

        public static void Build(KnifeSet set, GameObject knife, GameObject spear, Material matte)
        {
            GameObject item = PrefabBench.Copy(knife, set.Prefab);
            Transform holder = item.transform.Find(Holder);
            HeldModel.Clear(holder);
            GameObject model = InHand(set, holder, Model, 0f, matte);
            Bounds bounds = ModelBounds.In(model, holder);
            InHand(set, holder, FanLeft, -FanTurn, matte).SetActive(false);
            InHand(set, holder, FanRight, FanTurn, matte).SetActive(false);
            HeldModel.Collide(holder, bounds);
            HeldModel.Glow(holder, bounds);
            RangedLook.Describe(item, set.Asset, set.Token, set.DescriptionToken);
            Attack thrown = spear.GetComponent<ItemDrop>().m_itemData.m_shared.m_secondaryAttack;
            set.Projectile = Flying(set, thrown.m_attackProjectile, matte);
            Stats(item.GetComponent<ItemDrop>().m_itemData.m_shared, set, thrown);
            set.Item = item;
        }

        private static GameObject InHand(KnifeSet set, Transform holder, string name, float turn, Material matte)
        {
            GameObject model = RangedLook.Place(set.Asset, name, holder, matte);
            model.transform.localPosition = InFist;
            model.transform.localRotation = Quaternion.AngleAxis(turn, Vector3.up);
            return model;
        }

        private static void Stats(SharedData shared, KnifeSet set, Attack thrown)
        {
            shared.m_maxStackSize = KnifeSet.Stack;
            shared.m_maxQuality = 1;
            shared.m_useDurability = false;
            shared.m_weight = Weight;
            shared.m_damages = set.Damage;
            shared.m_damagesPerLevel = new HitData.DamageTypes();
            shared.m_attackForce = Force;
            shared.m_backstabBonus = Backstab;
            shared.m_hitVariant = WandItem.PlainHit;
            shared.m_animationState = ItemDrop.ItemData.AnimationState.Knives;
            shared.m_attack = Throw(set, thrown, set.Stamina, 1f);
            shared.m_secondaryAttack = Throw(set, thrown, set.Stamina * FanStamina, FanDamage);
            // The game's knives swish from an event in their own clips, which a throw's has not: heard as the knife flies.
            shared.m_attack.m_triggerEffect = shared.m_secondaryAttack.m_triggerEffect = shared.m_trailStartEffect;
        }

        /// <summary>A throw out of the spear's: ours in the air, faster, flat, on the move (<see cref="KnifeAttack"/> names the motion).</summary>
        private static Attack Throw(KnifeSet set, Attack thrown, float stamina, float damage)
        {
            Attack attack = thrown.Clone();
            attack.m_attackAnimation = KnifeAttack.State;
            attack.m_attackProjectile = set.Projectile;
            attack.m_consumeItem = true;
            attack.m_attackStamina = stamina;
            attack.m_damageMultiplier = damage;
            attack.m_forceMultiplier = 1f;
            attack.m_projectileVel = Speed;
            attack.m_projectileAccuracy = 0.4f;
            attack.m_attackHeight = 1.5f;
            attack.m_attackRange = 0.6f;
            attack.m_attackOffset = 0.2f;
            attack.m_speedFactor = 0.7f;
            attack.m_speedFactorRotation = 0.8f;
            return attack;
        }

        private static GameObject Flying(KnifeSet set, GameObject game, Material matte)
        {
            GameObject copy = PrefabBench.Copy(game, "EE_projectile_" + set.Asset.Substring(3));
            RangedLook.Strip(copy);
            var turning = new GameObject("visual");
            turning.layer = copy.layer;
            turning.transform.SetParent(copy.transform, false);
            // On its edge, as it leaves the hand, and turning about its balance.
            GameObject model = RangedLook.Place(set.Asset, Model, turning.transform, matte);
            model.transform.localRotation = Quaternion.AngleAxis(90f, Vector3.forward);
            model.transform.localPosition = new Vector3(0f, 0f, -Balance);
            Thin(copy.transform.Find(Trail));
            Fly(copy.GetComponent<Projectile>(), turning);
            return copy;
        }

        /// <summary>The spear's trail of puffs at a knife's size.</summary>
        private static void Thin(Transform trail)
        {
            if (trail == null)
                return;
            trail.localPosition = new Vector3(0f, 0f, -Balance);
            foreach (ParticleSystem system in trail.GetComponentsInChildren<ParticleSystem>(true))
            {
                ParticleSystem.MainModule main = system.main;
                main.startSizeMultiplier *= TrailSize;
            }
        }

        /// <summary>
        /// It lies where it hits, for the picking up; one that hits nothing before its time is up drops there (it never both
        /// hits and runs out: it is gone the moment it hits, whatever the spear's own would do), 80 m out at most, where the
        /// land is still loaded: a projectile that leaves it is gone, and its knife with it.
        /// </summary>
        private static void Fly(Projectile projectile, GameObject visual)
        {
            projectile.m_visual = visual;
            projectile.m_canChangeVisuals = false;
            projectile.m_rotateVisual = Spin;
            projectile.m_gravity = Gravity;
            projectile.m_ttl = Flight;
            projectile.m_respawnItemOnHit = true;
            projectile.m_spawnOnTtl = true;
            projectile.m_stayAfterHitStatic = false;
            projectile.m_stayAfterHitDynamic = false;
            projectile.m_attachToRigidBody = false;
            projectile.m_attachToClosestBone = false;
            projectile.m_hideOnHit = null;
        }
    }
}
