using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// How much quicker a launched ship's helm swings than a plain one: its rudder's tier (<see cref="KwShipTrim.Helm"/>) times
    /// its captain's wheel's while it is steered from the wheel (<see cref="KwShipTrim.Wheel"/>). The game turns the rudder on
    /// the helmsman's own game (<c>Ship.ApplyControlls</c>, the only place it reads <c>m_rudderSpeed</c>, whose value it then
    /// sends the ship's owner), so that is where the share is added; every other peer sees the ship's synced rudder. Until
    /// 2026-12-25 the rudder's share was set round <c>Ship.UpdateRudder</c>, which only draws it, and did nothing. Never slower
    /// than the game's: a missing or shot rudder loses its turning push, not the helm's swing. The game's own ships have no trim.
    /// </summary>
    [HarmonyPatch(typeof(Ship), nameof(Ship.ApplyControlls))]
    public static class KwHelmSwing
    {
        [HarmonyPrefix]
        private static void Prefix(Ship __instance, Vector3 dir)
        {
            if (dir.x != 0f && __instance.TryGetComponent(out KwShipTrim trim) && trim.Swing > 1f)
                Guard.Run("Broadside helm's swing", static (at, way) => Turn(at.Ship, at.Share, way), (Ship: __instance, Share: trim.Swing), dir.x);
        }

        /// <summary>The share's own part of a step's turn: the game's step (half speed amidships, whole hard over) times what is over one.</summary>
        public static float Extra(float way, float rudder, float speed, float share, float dt) =>
            way * Mathf.Lerp(0.5f, 1f, Mathf.Abs(rudder)) * speed * (share - 1f) * dt;

        // The share's part of the helmsman's turn, before the game adds its own and sends it.
        private static void Turn(Ship ship, float share, float way) =>
            ship.m_rudderValue = Mathf.Clamp(ship.m_rudderValue + Extra(way, ship.m_rudderValue, ship.m_rudderSpeed, share, Time.fixedDeltaTime), -1f, 1f);
    }
}
