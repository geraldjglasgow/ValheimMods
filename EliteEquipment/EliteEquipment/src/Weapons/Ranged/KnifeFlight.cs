using HarmonyLib;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// What a flying knife leaves behind. The game gives a thrown weapon's projectile the very item in the thrower's hand,
    /// which for a stack is wrong three times over: every knife in the air would carry the same stack (EliteCrafting lets an
    /// item ride one projectile only, so all but one would land as nothing), it is marked as worn, and so would be the one
    /// picked up. Each of ours carries a single knife of its own, and leaves it once (two shield domes entered in the same
    /// step each count as a hit).
    /// </summary>
    public static class KnifeFlight
    {
        // How far off the surface it is dropped: a little more than any of the knives reaches from its grip.
        private const float Clear = 0.3f;

        [HarmonyPatch(typeof(Projectile), nameof(Projectile.Setup))]
        private static class SetupPatch
        {
            [HarmonyPostfix]
            private static void Postfix(Projectile __instance, ItemDrop.ItemData item)
            {
                if (item != null && __instance.m_spawnItem != null && KnifeSets.Is(item))
                    __instance.m_spawnItem = Single(item);
            }
        }

        /// <summary>
        /// The game drops the item where the projectile is, which at this speed is up to 0.6 m past what it hit
        /// (<c>Projectile.FixedUpdate</c> moves it before it looks): one knife in ten fell through the ground until the game's
        /// own check put it back a second or more later (seen in game 2026-12-28). Ours is dropped its own length off the point
        /// it hit.
        /// </summary>
        [HarmonyPatch(typeof(Projectile), nameof(Projectile.OnHit))]
        private static class HitPatch
        {
            [HarmonyPrefix]
            private static void Prefix(Projectile __instance, Vector3 hitPoint, Vector3 normal)
            {
                if (__instance.m_spawnItem == null || !KnifeSets.Is(__instance.m_spawnItem))
                    return;
                Transform knife = __instance.transform;
                __instance.m_spawnOffset = knife.InverseTransformDirection(hitPoint + normal * Clear - knife.position);
            }
        }

        [HarmonyPatch(typeof(Projectile), "SpawnOnHit")]
        private static class LandPatch
        {
            [HarmonyPostfix]
            private static void Postfix(Projectile __instance)
            {
                if (__instance.m_spawnItem != null && KnifeSets.Is(__instance.m_spawnItem))
                    __instance.m_spawnItem = null;
            }
        }

        private static ItemDrop.ItemData Single(ItemDrop.ItemData stack)
        {
            ItemDrop.ItemData knife = stack.Clone();
            knife.m_stack = 1;
            knife.m_equipped = false;
            knife.m_lastProjectile = null;
            return knife;
        }
    }
}
