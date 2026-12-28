using System;
using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Decorations set where they belong as they are placed (SHIPDECOR.md, "Placing"). A ship decoration's ghost
    /// (<see cref="KwDecoDef.Mount"/>) goes onto the deck, railing, mast, wall or beam aimed at, squared to it
    /// (<see cref="KwDecoPose"/>), and is refused, saying what to aim at, where it does not belong. Any other decoration built
    /// on a launched ship (the game's, the dockside's, another mod's) turns with the ship: the wheel's steps count from the
    /// ship's heading, not the world's, and it stands upright on the deck however the ship lies, so a chair or a rug can be
    /// square to the planks. Holding the game's alternate placement (Shift; <see cref="KwArmPortSnap.Held"/>) leaves every
    /// piece to the game's own placing. On land a decoration that stands on a floor is the game's to place as any piece.
    /// Three patches: <c>Player.UpdatePlacementGhost</c> opens the way, <c>Player.PieceRayTest</c> inside it (after
    /// <see cref="KwShipRiderAim"/>) reads the aim, and the game's ghost, once placed, is set. Local to the placing player.
    /// </summary>
    [HarmonyPatch]
    public static class KwDecoSnap
    {
        private static bool placing, turned, leaning;
        private static (Vector3 At, Vector3 Forward, Vector3 Up)? pose;
        private static string? refused;
        private static int steps;
        private static float degrees;

        [HarmonyPatch(typeof(Player), "UpdatePlacementGhost"), HarmonyPrefix]
        private static void Begin(Player __instance)
        {
            placing = __instance == Player.m_localPlayer;
            (pose, refused, leaning) = (null, null, false);
        }

        [HarmonyPatch(typeof(Player), "PieceRayTest"), HarmonyPostfix, HarmonyPriority(Priority.Low)]
        private static void Aimed(Player __instance, ref bool __result, ref Vector3 point, ref Vector3 normal, ref Piece piece,
            ref Heightmap heightmap, ref Collider waterSurface)
        {
            GameObject? ghost = placing ? __instance.m_placementGhost : null;
            if (ghost == null || __instance != Player.m_localPlayer)
                return;
            try
            {
                KwDecoDef? def = KwDecos.Find(ghost.name);
                if (def != null && Own(__instance, def, ref point, ref normal, __result))
                    (__result, piece, heightmap, waterSurface) = (true, null!, null!, null!);
                else if (def == null && __result && KwShipRiderAim.Ship != null)
                    WithShip(__instance, ghost, KwShipRiderAim.Ship);
            }
            catch (Exception e)
            {
                Guard.Report(e, "Broadside ship decoration placement");
            }
        }

        // One of the ship decorations: its pose worked out, or why it may not go there. True for one on a mast or yard, which
        // the game's ray passes: the ray's answer is made for it.
        private static bool Own(Player player, KwDecoDef def, ref Vector3 point, ref Vector3 normal, bool found)
        {
            if (KwArmPortSnap.Held(player))
                return false;
            KwDecoSurface? surface = KwDecoAim.Of(player, def.Mount, found, point, normal, out KwShipRiders? spar);
            if (surface == null)
                return false;
            if (spar != null)
                KwShipRiderAim.Take(spar, surface.Value.At);
            (point, normal) = (surface.Value.At, surface.Value.Normal);
            pose = KwDecoPose.Of(def.Mount, surface.Value, player.m_placeRotation, def.Level);
            if (pose == null)
                refused = KwDecoWords.Refused(def.Mount);
            else if (!surface.Value.Ship && def.Mount == KwDecoMount.Floor)
                pose = null;
            else
                point = pose.Value.At;
            return spar != null;
        }

        // Any other decoration aboard: the game's turn made of one step of the wanted number of degrees, put back after.
        private static void WithShip(Player player, GameObject ghost, KwShipRiders ship)
        {
            Piece held = ghost.GetComponent<Piece>();
            if (held == null || KwArmPortSnap.Held(player) || !KwDecorationRules.Decoration(held))
                return;
            Vector3 ahead = ship.transform.forward;
            (steps, degrees, turned, leaning) = (player.m_placeRotation, player.m_placeRotationDegrees, true, true);
            player.m_placeRotationDegrees = Mathf.Atan2(ahead.x, ahead.z) * Mathf.Rad2Deg + steps * degrees;
            player.m_placeRotation = 1;
        }

        // The wheel's own steps back, whatever happened between.
        [HarmonyPatch(typeof(Player), "UpdatePlacementGhost"), HarmonyFinalizer]
        private static void Restore(Player __instance)
        {
            placing = false;
            if (!turned)
                return;
            (__instance.m_placeRotation, __instance.m_placeRotationDegrees, turned) = (steps, degrees, false);
        }

        // After the game's own checks and the rider rules (KwShipRiderGhost), which run before it.
        [HarmonyPatch(typeof(Player), "UpdatePlacementGhost"), HarmonyPostfix, HarmonyPriority(Priority.Low)]
        private static void Set(Player __instance)
        {
            GameObject? ghost = __instance == Player.m_localPlayer ? __instance.m_placementGhost : null;
            if (ghost == null || !ghost.activeSelf)
                return;
            if (pose != null)
                ghost.transform.SetPositionAndRotation(pose.Value.At, Quaternion.LookRotation(pose.Value.Forward, pose.Value.Up));
            else if (refused != null)
                KwShipRiderGhost.Refuse(__instance, refused);
            else if (leaning && KwShipRiderAim.Ship != null)
                Lean(ghost.transform, KwShipRiderAim.Ship.transform.up, KwShipRiderAim.HitAt);
        }

        // Stood upright on the ship, turned about the point it was aimed at.
        private static void Lean(Transform ghost, Vector3 up, Vector3 at)
        {
            Quaternion lean = Quaternion.FromToRotation(Vector3.up, up);
            ghost.SetPositionAndRotation(at + lean * (ghost.position - at), lean * ghost.rotation);
        }
    }
}
