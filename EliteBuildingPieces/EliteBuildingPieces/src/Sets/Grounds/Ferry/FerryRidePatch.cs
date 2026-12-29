using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// Whoever stands on a ferry's raft goes with it. The game adds the speed of the body under a walker's feet to their own; for
    /// a body that is moved and not pushed that speed is the engine's guess, so here it is the raft's own word. Runs on the
    /// game that moves the character (each player their own), as the game's own carrying does.
    /// </summary>
    [HarmonyPatch(typeof(Character), nameof(Character.ApplyGroundForce))]
    public static class FerryRidePatch
    {
        [HarmonyPrefix]
        private static void Prefix(ref Vector3 vel, out Vector3 __state) => __state = vel;

        [HarmonyPostfix]
        private static void Postfix(Character __instance, ref Vector3 vel, Vector3 __state)
        {
            if (!FerryRaft.Any || __instance.m_lastGroundBody == null || __instance.m_groundForceTimer > 0f || !__instance.IsOnGround())
                return;
            FerryRaft raft = FerryRaft.Of(__instance.m_lastGroundBody);
            if (raft != null)
                vel = __state + raft.Velocity;
        }
    }
}
