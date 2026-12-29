using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// Where the builder's ghost of this set goes after the game has placed it: a seed to its place in a raised bed
    /// (<see cref="BedPlanting"/>), a tree platform round the trunk aimed at (<see cref="TreeAim"/>). The same ghost is what the
    /// game then builds, so nothing else about building changes.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.UpdatePlacementGhost))]
    public static class GroundsGhost
    {
        [HarmonyPostfix]
        private static void Postfix(Player __instance, bool flashGuardStone)
        {
            GameObject ghost = __instance.m_placementGhost;
            if (ghost == null || __instance != Player.m_localPlayer || !ghost.TryGetComponent(out Piece piece))
                return;
            if (ghost.TryGetComponent(out TreeDeck deck))
                TreeAim.Aim(__instance, ghost, deck, piece);
            else
                BedPlanting.Aim(__instance, ghost, piece, flashGuardStone);
        }

        /// <summary>Says whether the ghost may be built where it is now.</summary>
        public static void Judge(Player player, Player.PlacementStatus status)
        {
            player.m_placementStatus = status;
            player.SetPlacementGhostValid(status == Player.PlacementStatus.Valid);
        }
    }
}
