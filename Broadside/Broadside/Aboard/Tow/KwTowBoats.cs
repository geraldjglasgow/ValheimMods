using System.Collections.Generic;
using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The boats in tow on this peer, each with the cleat that has it (<see cref="KwTowCleat"/>), and which boats may be
    /// towed: the game's raft and karve, or a Broadside ship of at most <see cref="Share"/> of the towing ship's weight, not
    /// steered, not at anchor, not towed already and not itself towing.
    /// </summary>
    public static class KwTowBoats
    {
        private const float Share = 0.4f;
        private static readonly Dictionary<Ship, KwTowCleat> towed = new Dictionary<Ship, KwTowCleat>();

        /// <summary>Whether any boat is in tow here (one test a step a ship when none is).</summary>
        public static bool Any => towed.Count != 0;

        public static KwTowCleat? By(Ship boat) => towed.TryGetValue(boat, out KwTowCleat cleat) ? cleat : null;

        public static void Take(Ship boat, KwTowCleat cleat) => towed[boat] = cleat;

        /// <summary>A cleat's boat no longer in its tow (one another cleat has since taken stays that one's).</summary>
        public static void Free(Ship? boat, KwTowCleat cleat)
        {
            if (!ReferenceEquals(boat, null) && towed.TryGetValue(boat, out KwTowCleat by) && by == cleat)
                towed.Remove(boat);
        }

        /// <summary>The nearest boat a cleat may take in tow; null for none.</summary>
        public static Ship? Nearest(KwTowCleat cleat, Ship tower)
        {
            Ship? best = null;
            float nearest = KwTowPull.Near;
            foreach (IMonoUpdater one in Ship.Instances)
            {
                if (!(one is Ship boat) || boat == tower || !Fits(boat, tower))
                    continue;
                float off = Vector3.Distance(Bow(boat), cleat.transform.position);
                if (off < nearest)
                    (nearest, best) = (off, boat);
            }
            return best;
        }

        private static bool Fits(Ship boat, Ship tower)
        {
            if (boat.m_nview == null || !boat.m_nview.IsValid() || By(boat) != null || boat.HaveControllingPlayer())
                return false;
            if (boat.TryGetComponent(out KwShipAnchor anchor) && anchor.Down)
                return false;
            if (boat.TryGetComponent(out KwShipBody body))
                return body.Built && boat.m_body.mass <= tower.m_body.mass * Share && !Tows(boat);
            string name = Utils.GetPrefabName(boat.gameObject);
            return name == "Raft" || name == "Karve";
        }

        private static bool Tows(Ship ship)
        {
            foreach (KwTowCleat cleat in towed.Values)
            {
                if (cleat != null && cleat.Aboard.Game == ship)
                    return true;
            }
            return false;
        }

        /// <summary>Where a boat's rope is made fast: at its bow, a little over the water.</summary>
        public static Vector3 Bow(Ship boat)
        {
            if (boat.TryGetComponent(out KwShipBody body) && body.Hull != null && boat.TryGetComponent(out KwShipHydro hydro))
                return boat.transform.TransformPoint(new Vector3(0f, hydro.Waterline + 0.45f, body.Hull.Length * 0.46f));
            BoxCollider box = boat.m_floatCollider;
            return box != null ? box.transform.TransformPoint(box.center + new Vector3(0f, box.size.y * 0.5f, box.size.z * 0.48f)) : boat.transform.position;
        }
    }

    /// <summary>
    /// A towed boat's physics step, on the boat's owner. The game brakes a ship with nobody aboard to a tenth of its speed
    /// every step (and a launched ship's own step does the same, <see cref="KwShipDrive"/>), so nothing could be towed: for a
    /// boat in tow its velocity from before the step is put back, less what the water takes (<see cref="KwTowPull.Way"/>);
    /// then its rope pulls it by the bow. With someone aboard the boat's step is left as it is and only the rope pulls.
    /// First, before a launched ship's step takes the game's place; the postfix runs either way.
    /// </summary>
    [HarmonyPatch(typeof(Ship), nameof(Ship.CustomFixedUpdate))]
    public static class KwTowStep
    {
        [HarmonyPrefix, HarmonyPriority(Priority.First)]
        private static void Before(Ship __instance, out Vector3 __state) =>
            __state = KwTowBoats.Any && __instance.m_body != null ? __instance.m_body.linearVelocity : Vector3.zero;

        [HarmonyPostfix]
        private static void After(Ship __instance, float fixedDeltaTime, Vector3 __state)
        {
            if (!KwTowBoats.Any || __instance.m_nview == null || !__instance.m_nview.IsValid() || !__instance.m_nview.IsOwner() || KwTowBoats.By(__instance) is not KwTowCleat cleat)
                return;
            Guard.Run("Broadside towed boat", static (c, s) => c.Tow(s.Boat, s.Velocity, s.Dt), cleat, (Boat: __instance, Velocity: __state, Dt: fixedDeltaTime));
        }
    }
}
