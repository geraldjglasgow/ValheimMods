using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// Every door loaded on this peer, so a lever finds its own by its place without searching the scene. The game keeps no such
    /// list; a door joins as it wakes, and one that is gone is dropped at the next look.
    /// </summary>
    [HarmonyPatch(typeof(Door), nameof(Door.Awake))]
    public static class LeverDoors
    {
        // A world save keeps an object's turn to half a degree: over 20 m that moves the place by up to 9 cm.
        private const float Near = 0.4f;
        private static readonly List<Door> doors = new List<Door>();

        [HarmonyPostfix]
        private static void Postfix(Door __instance)
        {
            // Not the ghost in a builder's hands: it has no ZDO.
            if (__instance.m_nview != null && __instance.m_nview.GetZDO() != null)
                doors.Add(__instance);
        }

        /// <summary>The door that stands at this place; null when there is none.</summary>
        public static Door At(Vector3 place)
        {
            Door nearest = null;
            float best = Near * Near;
            for (int i = doors.Count - 1; i >= 0; i--)
            {
                if (doors[i] == null)
                {
                    doors.RemoveAt(i);
                    continue;
                }
                float far = (doors[i].transform.position - place).sqrMagnitude;
                if (far < best)
                    (nearest, best) = (doors[i], far);
            }
            return nearest;
        }
    }

    /// <summary>Using a door while a lever waits for one chooses that door, and leaves it as it is.</summary>
    [HarmonyPatch(typeof(Door), nameof(Door.Interact))]
    public static class LeverDoorUse
    {
        [HarmonyPrefix]
        private static bool Prefix(Door __instance, Humanoid character, bool hold, ref bool __result)
        {
            if (hold || !LeverLink.Take(__instance, character))
                return true;
            __result = true;
            return false;
        }
    }
}
