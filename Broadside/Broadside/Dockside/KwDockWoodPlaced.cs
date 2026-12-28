using HarmonyLib;
using PatchGuard;

namespace Broadside
{
    /// <summary>
    /// The player's click with a piece in hand that comes in the woods, for as long as it lasts (<c>Player.TryPlacePiece</c>
    /// prefix and postfix round everything else on it): what is placed meanwhile is that piece, paid for as the hammer shows it.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.TryPlacePiece))]
    public static class KwDockWoodClick
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static void Before(Player __instance, Piece piece) =>
            KwDockWoodHand.Placing = __instance == Player.m_localPlayer && KwDockWoodHand.Steps(piece) ? piece : null;

        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        private static void After() => KwDockWoodHand.Placing = null;
    }

    /// <summary>
    /// The piece that click placed made in the wood in hand (<c>Player.PlacePiece</c> postfix, the first of them), in the same
    /// frame and before the ship it may stand on takes it as built aboard and its materials for its own
    /// (<see cref="KwShipRiderPlaced"/>). A piece placed by the Auto-decorate tool or a fit-out is given its wood by them.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.PlacePiece))]
    public static class KwDockWoodPlaced
    {
        [HarmonyPostfix]
        [HarmonyPriority(Priority.First)]
        private static void Postfix(Player __instance, Piece piece)
        {
            if (piece != null && piece == KwDockWoodHand.Placing)
                Guard.Run("Broadside decoration's wood", Made, __instance, piece);
        }

        private static void Made(Player player, Piece piece)
        {
            Piece? placed = KwPierBuild.Newest(piece.name, player.GetPlayerID());
            if (placed != null)
                KwDockWood.Take(placed.gameObject, KwDockWoodHand.Kind);
        }
    }
}
