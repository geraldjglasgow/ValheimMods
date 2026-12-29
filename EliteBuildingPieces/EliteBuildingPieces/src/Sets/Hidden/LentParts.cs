using System;
using EliteBuildingPieces.Kit;
using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hidden
{
    /// <summary>
    /// What the hidden stone door borrows from other pieces of the game once the scene has registered them: the wood
    /// gate's animator, whose states time the use of a Door, and the grinding of the dvergr's secret door. On every peer,
    /// each time the scene wakes; the same references again do no harm.
    /// </summary>
    [HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.Awake))]
    public static class LentParts
    {
        private const string Gate = "wood_gate", Grinding = "dvergrtown_secretdoor";

        [HarmonyPostfix]
        private static void Postfix(ZNetScene __instance)
        {
            try
            {
                Lend(__instance, HiddenSet.StoneDoor.Built);
            }
            catch (Exception e)
            {
                // Never out of ZNetScene.Awake: a throw there leaves the world loading for ever.
                Plugin.Log.LogError($"EliteBuildingPieces: the hidden stone door will not open: {e}");
            }
        }

        private static void Lend(ZNetScene scene, GameObject piece)
        {
            if (piece == null)
                return;
            Door gate = Of(scene, Gate), grinding = Of(scene, Grinding) ?? gate;
            if (gate == null)
            {
                Plugin.Log.LogWarning($"EliteBuildingPieces: the game's {Gate} was not found: the hidden stone door will not open");
                return;
            }
            Door door = piece.GetComponent<Door>();
            piece.GetComponent<Animator>().runtimeAnimatorController = gate.GetComponent<Animator>().runtimeAnimatorController;
            door.m_openEffects = grinding.m_openEffects;
            door.m_closeEffects = grinding.m_closeEffects.HasEffects() ? grinding.m_closeEffects : grinding.m_openEffects;
        }

        private static Door Of(ZNetScene scene, string prefab)
        {
            GameObject found = scene.GetPrefab(prefab);
            return found != null && found.TryGetComponent(out Door door) ? door : null;
        }
    }
}