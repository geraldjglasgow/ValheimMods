using System;
using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Where a fitting built aboard may stand (<see cref="KwAboard"/>), for the local player's ghost only: on a launched
    /// Broadside ship and nowhere else, and one that belongs somewhere on it (a ram at the bow, an oar at the side, a cleat at
    /// the stern) is set there when the ship is aimed at near enough (<see cref="KwAboardDef.Snap"/>), in the ship's frame as
    /// it is drawn. The point is moved before the game's own checks (wards, no-build places) run at it, and the ghost set
    /// exactly there after the game has placed it, as a cannon's in its gunport (<see cref="KwArmPortSnap"/>). What is
    /// refused says why when the player tries to place it.
    /// </summary>
    [HarmonyPatch(typeof(Player), "PieceRayTest")]
    public static class KwAboardAim
    {
        private static KwAboardSpot spot;
        private static KwShipRiders? on;

        /// <summary>Why the ghost was refused this frame; null when it was not.</summary>
        public static string? Refusal { get; private set; }

        // After the ship's own placement ray (KwShipRiderAim), which finds the launched ship aimed at this frame.
        [HarmonyPostfix, HarmonyPriority(Priority.Low)]
        private static void Postfix(Player __instance, bool __result, ref Vector3 point)
        {
            if (__instance != Player.m_localPlayer)
                return;
            on = null;
            if (!__result || KwShipRiderAim.Ship == null || KwShipRiders.Loaded.Count == 0)
                return;
            try
            {
                if (Find(__instance, point))
                    point = on!.transform.TransformPoint(spot.At);
            }
            catch (Exception e)
            {
                Guard.Report(e, "Broadside fitting placement");
            }
        }

        private static bool Find(Player player, Vector3 point)
        {
            KwAboardDef? def = Held(player);
            if (def?.Snap == null)
                return false;
            KwShipRiders ship = KwShipRiderAim.Ship!;
            spot = def.Snap(ship, ship.transform.InverseTransformPoint(point));
            on = ship;
            return true;
        }

        // The fitting in the player's hammer; null for any other piece.
        private static KwAboardDef? Held(Player player)
        {
            GameObject? ghost = player.m_placementGhost;
            return ghost != null ? KwAboard.Of(ghost.name) : null;
        }

        /// <summary>After the game has placed the ghost: set where it belongs on the ship, and refused where it may not stand.</summary>
        public static void Fit(Player player)
        {
            if (player != Player.m_localPlayer)
                return;
            Refusal = null;
            GameObject? ghost = player.m_placementGhost;
            if (ghost == null || !ghost.activeSelf || Held(player) == null)
                return;
            if (on != null)
                ghost.transform.SetPositionAndRotation(on.transform.TransformPoint(spot.At), on.transform.rotation * spot.Turn);
            string? why = on != null ? spot.Why : KwShipRiderAim.Ship == null ? KwAboardWords.Afloat : null;
            if (why == null || player.m_placementStatus != Player.PlacementStatus.Valid)
                return;
            Refusal = why;
            player.m_placementStatus = Player.PlacementStatus.Invalid;
            player.SetPlacementGhostValid(false);
        }
    }

    /// <summary>A fitting's ghost set where it belongs, after the game has placed it (<see cref="KwAboardAim.Fit"/>).</summary>
    [HarmonyPatch(typeof(Player), "UpdatePlacementGhost")]
    public static class KwAboardGhost
    {
        [HarmonyPostfix]
        private static void Postfix(Player __instance) => Guard.Run("Broadside fitting placement", KwAboardAim.Fit, __instance);
    }

    /// <summary>The reason a fitting was refused, said when the player tries to place it (after the game's own "invalid placement").</summary>
    [HarmonyPatch(typeof(Player), nameof(Player.TryPlacePiece))]
    public static class KwAboardRefused
    {
        [HarmonyPostfix]
        private static void Postfix(Player __instance, bool __result)
        {
            if (!__result && KwAboardAim.Refusal != null && __instance == Player.m_localPlayer)
                __instance.Message(MessageHud.MessageType.Center, KwAboardAim.Refusal);
        }
    }

    /// <summary>The words every fitting built aboard shares.</summary>
    public static class KwAboardWords
    {
        public const string Afloat = "This is built on a launched Broadside ship";
        public const string Use = "[<color=yellow><b>$KEY_Use</b></color>] ", Grey = "<color=#888888>{0}</color>";
    }
}
