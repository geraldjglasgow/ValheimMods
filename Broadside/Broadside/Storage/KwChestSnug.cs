using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A sea chest's placement ghost set snug, after the game has placed it: beside another sea chest it is brought near to
    /// (<see cref="KwChestBeside.Place"/>), turned as that one stands, so a row on a ship's deck is in line whatever way the
    /// ship lies; else flat back against a wall close behind it (a cabin's, a house's, <see cref="KwChestBeside.Against"/>),
    /// on a ship where the wall is drawn. Not while the game's alternate placement is held (its own way to place without
    /// snapping) nor while the player has picked a snap point. The game's own checks have been made at the aim, at most half
    /// a metre away. Local to the placing player, one ray a frame while a sea chest is in hand; the chest is placed where
    /// the ghost then stands and rides a ship as any (<see cref="KwShipRiderPlaced"/>).
    /// </summary>
    [HarmonyPatch(typeof(Player), "UpdatePlacementGhost")]
    public static class KwChestSnug
    {
        // How far behind its back a wall draws it (m), and how far round it another chest is looked at.
        private const float Draw = 0.3f, Round = 3f;
        private static readonly RaycastHit[] hits = new RaycastHit[8];
        private static GameObject? held;
        private static KwChestSpec? spec;

        [HarmonyPostfix]
        private static void Postfix(Player __instance)
        {
            if (__instance == Player.m_localPlayer && __instance.m_placementGhost != null)
                Guard.Run("Broadside sea chest placing", Fit, __instance);
        }

        private static void Fit(Player player)
        {
            GameObject ghost = player.m_placementGhost;
            KwChestSpec? chest = Spec(ghost);
            if (chest == null || !ghost.activeSelf || player.m_placementStatus != Player.PlacementStatus.Valid || player.m_manualSnapPoint >= 0 || KwArmPortSnap.Held(player))
                return;
            Vector3 at = ghost.transform.position;
            Quaternion turn = ghost.transform.rotation;
            if (Beside(chest, ref at, ref turn) || Wall(chest, ref at, ref turn))
                ghost.transform.SetPositionAndRotation(at, turn);
        }

        /// <summary>The sea chest in hand, looked up once for each ghost; null for any other piece.</summary>
        public static KwChestSpec? Spec(GameObject ghost)
        {
            if (ghost != held)
                (held, spec) = (ghost, KwCrates.Of(ghost)?.Chest);
            return spec;
        }

        // By the chest whose snug place is nearest, of those standing free or on a ship (never one on a crane or a cart).
        private static bool Beside(KwChestSpec chest, ref Vector3 at, ref Quaternion turn)
        {
            (Vector3 from, Quaternion facing, float best, bool found) = (at, turn, KwChestBeside.Reach, false);
            foreach (KwCrate crate in KwCrate.Loaded)
            {
                KwChestSpec? other = crate != null ? crate.Def?.Chest : null;
                if (other == null || (crate!.transform.position - from).sqrMagnitude > Round * Round || !crate.Crane.IsNone() || KwCartRider.Carted(crate.View?.GetZDO()))
                    continue;
                (Vector3 there, Quaternion turned) = (from, facing);
                if (!KwChestBeside.Place(other, crate.transform.position, crate.transform.rotation, chest, ref there, ref turned, ref best))
                    continue;
                (at, turn, found) = (there, turned, true);
            }
            return found;
        }

        // Back against the nearest thing standing close behind it, at half its height.
        private static bool Wall(KwChestSpec chest, ref Vector3 at, ref Quaternion turn)
        {
            Vector3 from = at + Vector3.up * (chest.Tall / 2f), back = turn * Vector3.back;
            int count = Physics.RaycastNonAlloc(from, back, hits, chest.Deep / 2f + Draw, KwCargo.Solid, QueryTriggerInteraction.Ignore);
            int nearest = -1;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance > 0f && (nearest < 0 || hits[i].distance < hits[nearest].distance))
                    nearest = i;
            }
            if (nearest < 0)
                return false;
            (Vector3 point, Vector3 way) = (hits[nearest].point, hits[nearest].normal);
            if (hits[nearest].rigidbody != null && hits[nearest].rigidbody.TryGetComponent(out KwShipRiders ship))
                (point, way) = ship.Shown(point, way);
            return KwChestBeside.Against(point, way, chest.Deep, ref at, ref turn);
        }
    }
}
