using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// What a plant in a raised bed is let off, on every peer. It is marked in its own ZDO when it is planted (its place is one of
    /// a bed's) and so is the crop it becomes, so nothing has to find the bed again, however things load. A marked plant needs no
    /// tilled ground under it and has its room from the bed; sun, biome, heat and cold count as for any other.
    /// </summary>
    public static class BedCrop
    {
        private static readonly int Mark = "ebp_bed".GetStableHashCode();

        public static bool Marked(ZNetView view) => view != null && view.IsValid() && view.GetZDO().GetBool(Mark);

        public static void Set(ZNetView view)
        {
            if (view != null && view.IsValid() && view.IsOwner())
                view.GetZDO().Set(Mark, true);
        }
    }

    /// <summary>A plant wakes: one just planted at a bed's place is marked, and a marked one no longer asks for tilled ground.</summary>
    [HarmonyPatch(typeof(Plant), nameof(Plant.Awake))]
    public static class BedPlantAwakePatch
    {
        [HarmonyPostfix]
        private static void Postfix(Plant __instance)
        {
            ZNetView view = __instance.m_nview;
            if (view == null || !view.IsValid() || !__instance.m_needCultivatedGround)
                return;
            if (RaisedBed.Any && view.IsOwner() && !BedCrop.Marked(view) && RaisedBed.Holds(__instance.transform.position))
                BedCrop.Set(view);
            if (BedCrop.Marked(view))
                __instance.m_needCultivatedGround = false;
        }
    }

    /// <summary>The bed gives a marked plant its room: its own boards and soil would else be in the way.</summary>
    [HarmonyPatch(typeof(Plant), nameof(Plant.HaveGrowSpace))]
    public static class BedPlantSpacePatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Plant __instance, ref bool __result)
        {
            if (!BedCrop.Marked(__instance.m_nview))
                return true;
            __result = true;
            return false;
        }
    }

    /// <summary>A marked plant is grown: what it became is marked too.</summary>
    [HarmonyPatch(typeof(Plant), nameof(Plant.Grow))]
    public static class BedPlantGrowPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Plant __instance, out bool __state) => __state = BedCrop.Marked(__instance.m_nview);

        [HarmonyPostfix]
        private static void Postfix(GameObject __result, bool __state)
        {
            if (__state && __result != null)
                BedCrop.Set(__result.GetComponent<ZNetView>());
        }
    }

    /// <summary>
    /// A ripe crop sinks to the ground by itself where the game finds it in the air; one in a bed stays, on a roof terrace too.
    /// </summary>
    [HarmonyPatch(typeof(StaticPhysics), nameof(StaticPhysics.SUpdate))]
    public static class BedCropRestPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(StaticPhysics __instance) => !BedCrop.Marked(__instance.m_nview);
    }
}
