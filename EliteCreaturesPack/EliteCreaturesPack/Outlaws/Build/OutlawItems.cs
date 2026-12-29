using System;
using System.Linq;
using BundlePrefabs;
using EliteCreaturesPack.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EliteCreaturesPack.Outlaws.Build
{
    /// <summary>
    /// The outlaws' attacks: items only they carry, each a copy of a game creature's attack (for its sounds, hit effects
    /// and arrow) with the strike's own numbers. They draw nothing: the weapons are part of the outlaw's look.
    /// </summary>
    internal static class OutlawItems
    {
        /// <summary>
        /// A trigger the player's animator has and leaves alone outside a looping attack: the game must start some
        /// animation, and an outlaw's is his own (<see cref="Fight.OutlawBody"/>).
        /// </summary>
        private const string Unseen = "attack_abort";

        public static GameObject Build(ZNetScene scene, OutlawKind kind, OutlawStrike strike)
        {
            GameObject item = PrefabBench.Copy(Donor(scene, strike), kind.Item(strike));
            foreach (Transform child in item.transform.Cast<Transform>().Where(c => c.name.StartsWith("attach")).ToArray())
            {
                Object.DestroyImmediate(child.gameObject);
            }
            ItemDrop.ItemData.SharedData shared = item.GetComponent<ItemDrop>().m_itemData.m_shared;
            shared.m_name = "$item_ecp_outlaw_" + strike.Clip;
            shared.m_damages = new HitData.DamageTypes { m_blunt = strike.Blunt, m_slash = strike.Slash, m_pierce = strike.Pierce };
            (shared.m_attackForce, shared.m_toolTier, shared.m_backstabBonus) = (strike.Force, 0, 1f);
            (shared.m_blockable, shared.m_dodgeable) = (true, true);
            Mind(shared, strike);
            Shape(shared.m_attack, strike);
            Sound(scene, shared, strike);
            return item;
        }

        private static GameObject Donor(ZNetScene scene, OutlawStrike strike)
        {
            Humanoid? creature = scene.GetPrefab(strike.Donor)?.GetComponent<Humanoid>();
            GameObject? item = creature == null ? null : creature.m_defaultItems.Concat(creature.m_randomWeapon ?? Array.Empty<GameObject>()).FirstOrDefault(i => i != null && i.name == strike.DonorItem);
            return item ?? throw new InvalidOperationException($"the game's {strike.Donor} has no {strike.DonorItem}");
        }

        /// <summary>When the AI uses it.</summary>
        private static void Mind(ItemDrop.ItemData.SharedData shared, OutlawStrike strike)
        {
            (shared.m_aiAttackRange, shared.m_aiAttackRangeMin, shared.m_aiAttackInterval) = (strike.Stand, strike.StandMin, strike.Every);
            shared.m_aiAttackMaxAngle = 10f;
            shared.m_aiPrioritized = strike.First;
            shared.m_aiTargetType = ItemDrop.ItemData.AiTarget.Enemy;
        }

        private static void Shape(Attack attack, OutlawStrike strike)
        {
            (attack.m_attackAnimation, attack.m_attackChainLevels, attack.m_attackRandomAnimations) = (Unseen, 0, 0);
            // rooted while he strikes, turning at a quarter of his speed until the blow: the game's own people do the same
            (attack.m_speedFactor, attack.m_speedFactorRotation) = (0f, 0.25f);
            if (strike.Range <= 0f)
            {
                return;
            }
            attack.m_attackType = strike.Upright ? Attack.AttackType.Vertical : Attack.AttackType.Horizontal;
            (attack.m_attackRange, attack.m_attackAngle, attack.m_attackHeight, attack.m_attackRayWidth) = (strike.Range, strike.Angle, strike.Height, strike.Ray);
            (attack.m_attackOffset, attack.m_lowerDamagePerHit) = (0f, false);
        }

        /// <summary>No creature's voice comes with a borrowed attack: only what the outlaw's own names.</summary>
        private static void Sound(ZNetScene scene, ItemDrop.ItemData.SharedData shared, OutlawStrike strike)
        {
            shared.m_startEffect.m_effectPrefabs = shared.m_startEffect.m_effectPrefabs.Where(e => e.m_prefab != null && e.m_prefab.name == "sfx_bow_draw").ToArray();
            if (strike.Sound.Length == 0)
            {
                return;
            }
            GameObject? sound = scene.GetPrefab(strike.Sound);
            if (sound == null)
            {
                Log.Warn($"Outlaws: the game has no {strike.Sound}; the {strike.Clip} is silent.");
                return;
            }
            shared.m_triggerEffect = new EffectList { m_effectPrefabs = new[] { new EffectList.EffectData { m_prefab = sound, m_enabled = true } } };
        }
    }
}
