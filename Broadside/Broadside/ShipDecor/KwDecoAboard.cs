using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What the game's furniture and lights need to work on a ship that moves and floats, on every peer, put on a piece as it
    /// comes aboard (<see cref="KwShipRiders.Take"/>) and taken off again when it is let go. A seat becomes a ship's seat
    /// (<c>Chair.m_inShip</c>, as the game's own ships' are): without it a player sitting below the waterline counts as in the
    /// water. A fire looks for no water over it (the game puts out one under the sea's level, which a hold is, dry as it is)
    /// and sets nothing alight and melts no snow round it: a ship's deck is no place for a spreading fire. And the areas the
    /// game keeps by where they first stood (a fire's burning reach, what keeps monsters from spawning:
    /// <c>EffectArea</c>'s lists of bounds) are moved along with the ship once a second.
    /// </summary>
    public sealed class KwDecoAboard : MonoBehaviour
    {
        private const float Every = 1f, Moved = 0.25f;
        private readonly List<(Chair Seat, bool Was)> seats = new List<(Chair Seat, bool Was)>();
        private readonly List<EffectArea> areas = new List<EffectArea>();
        private Fireplace? fire;
        private Vector3 stood;

        /// <summary>A piece come aboard: seen to when it has a seat, a fire or an area of its own.</summary>
        public static void Boarded(GameObject rider)
        {
            if (rider.TryGetComponent(out KwDecoAboard had))
                had.Take();
            else if (rider.GetComponentInChildren<Chair>(true) != null || rider.TryGetComponent(out Fireplace _) || rider.GetComponentInChildren<EffectArea>(true) != null)
                rider.AddComponent<KwDecoAboard>().Take();
        }

        /// <summary>A piece let go of: as the game made it again.</summary>
        public static void Left(GameObject rider)
        {
            if (rider.TryGetComponent(out KwDecoAboard had))
                had.Back();
        }

        private void Take()
        {
            Back();
            foreach (Chair seat in GetComponentsInChildren<Chair>(true))
            {
                seats.Add((seat, seat.m_inShip));
                seat.m_inShip = true;
            }
            foreach (EffectArea area in GetComponentsInChildren<EffectArea>(true))
            {
                if ((area.m_type & (EffectArea.Type.Burning | EffectArea.Type.NoMonsters)) != 0)
                    areas.Add(area);
            }
            fire = GetComponent<Fireplace>();
            Fire(true);
            stood = new Vector3(0f, -10000f, 0f);
            if (areas.Count > 0)
                InvokeRepeating(nameof(Follow), Every, Every);
        }

        private void Back()
        {
            CancelInvoke(nameof(Follow));
            foreach ((Chair seat, bool was) in seats)
            {
                if (seat != null)
                    seat.m_inShip = was;
            }
            seats.Clear();
            areas.Clear();
            if (fire != null)
                Fire(false);
            fire = null;
        }

        // Aboard: never under water, its igniting and snow melting timers stopped; ashore again: the game's own checks.
        private void Fire(bool aboard)
        {
            if (fire == null)
                return;
            fire.m_checkWaterLevel = !aboard;
            fire.CancelInvoke("UpdateIgnite");
            if (aboard)
                fire.CancelInvoke("UpdateSnowMelt");
            else if (fire.m_igniteInterval > 0f && fire.m_igniteCapsuleRadius > 0f)
                fire.InvokeRepeating("UpdateIgnite", fire.m_igniteInterval, fire.m_igniteInterval);
        }

        private void Follow()
        {
            if ((transform.position - stood).sqrMagnitude < Moved * Moved)
                return;
            stood = transform.position;
            foreach (EffectArea area in areas)
            {
                if (area != null && area.m_collider != null)
                    Refresh(area);
            }
        }

        // The area's entries in the game's lists made again from where it is now, as its Awake makes them.
        private static void Refresh(EffectArea area)
        {
            Bounds bounds = area.m_collider.bounds;
            if ((area.m_type & EffectArea.Type.NoMonsters) != 0)
            {
                area.noMonsterArea = Put(EffectArea.s_noMonsterAreas, area, bounds, 0f);
                area.noMonsterCloseToArea = Put(EffectArea.s_noMonsterCloseToAreas, area, bounds, 15f);
            }
            if ((area.m_type & EffectArea.Type.Burning) != 0)
                area.burnCloseToArea = Put(EffectArea.s_BurningAreas, area, bounds, 0.25f);
        }

        private static KeyValuePair<Bounds, EffectArea> Put(List<KeyValuePair<Bounds, EffectArea>> list, EffectArea area, Bounds bounds, float wider)
        {
            bounds.Expand(wider);
            KeyValuePair<Bounds, EffectArea> now = new KeyValuePair<Bounds, EffectArea>(bounds, area);
            for (int i = 0; i < list.Count; i++)
            {
                if (ReferenceEquals(list[i].Value, area))
                    return list[i] = now;
            }
            list.Add(now);
            return now;
        }
    }

    /// <summary>
    /// A piece riding a launched ship is never under water: the hold's floor lies below the sea's level, dry, and the game
    /// would wear furniture down there as if it stood on the sea bed. <c>WearNTear.IsUnderWater</c> prefix; nothing while no
    /// launched ship is near.
    /// </summary>
    [HarmonyPatch(typeof(WearNTear), "IsUnderWater")]
    public static class KwDecoDry
    {
        [HarmonyPrefix]
        private static bool Prefix(WearNTear __instance, ref bool __result)
        {
            if (KwShipRiders.Loaded.Count == 0 || !__instance.TryGetComponent(out KwShipRider rider) || rider.On == null)
                return true;
            __result = false;
            return false;
        }
    }
}
