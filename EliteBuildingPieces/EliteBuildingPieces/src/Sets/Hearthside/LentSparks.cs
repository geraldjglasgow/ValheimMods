using System;
using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>
    /// The burst when fuel is added: the hearth's is as wide as a hearth and would come out through the stone, so the
    /// fireplace borrows the campfire's, once the scene has registered its prefabs. On every peer, each time the scene
    /// wakes; the same reference again does no harm.
    /// </summary>
    [HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.Awake))]
    public static class LentSparks
    {
        [HarmonyPostfix]
        private static void Postfix(ZNetScene __instance)
        {
            try
            {
                GameObject piece = HearthsideSet.Fireplace.Built, campfire = __instance.GetPrefab("fire_pit");
                if (piece != null && campfire != null && campfire.TryGetComponent(out Fireplace fire))
                    piece.GetComponent<Fireplace>().m_fuelAddedEffects = fire.m_fuelAddedEffects;
            }
            catch (Exception e)
            {
                // Never out of ZNetScene.Awake: a throw there leaves the world loading for ever.
                Plugin.Log.LogError($"EliteBuildingPieces: the fireplace keeps the hearth's sparks: {e}");
            }
        }
    }
}