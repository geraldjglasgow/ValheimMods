using HarmonyLib;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A ship whose ram has just struck is spared the game's knocks while it drives through what it struck, a little longer
    /// than the ram waits between two strikes. Two ships that touch knock each other and themselves every half second
    /// (<c>ImpactEffect</c> on both), so sparing the ramming ship its own knock left it the other's: a longship lost 73% of
    /// its health on a karve (seen in game 2026-12-28). So the hits are left out where they arrive, on the ramming ship's
    /// owner (<c>WearNTear.RPC_Damage</c>, the game that strikes): knocks alone (a boat's hit with no attacker), never a shot,
    /// a blow or another ship's ram.
    /// </summary>
    [HarmonyPatch(typeof(WearNTear), "RPC_Damage")]
    public static class KwRamSpare
    {
        private const float Longer = 0.5f;
        private static Ship? ship;
        private static float until;

        /// <summary>This ship's ram has struck, on the ship's owner. One at a time: a game steers one ship.</summary>
        public static void Spare(Ship striking) => (ship, until) = (striking, Time.time + KwRamBlow.Cooldown + Longer);

        [HarmonyPrefix]
        private static bool Prefix(WearNTear __instance, HitData hit) =>
            Time.time > until || hit == null || hit.m_hitType != HitData.HitType.Boat || !hit.m_attacker.IsNone() || ship == null || __instance.gameObject != ship.gameObject;
    }
}
