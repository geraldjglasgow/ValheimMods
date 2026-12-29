using HarmonyLib;

namespace EliteBuildingPieces.Sets.Glazing.Greenhouse
{
    /// <summary>
    /// A crop under a greenhouse roof grows as if in the open and in its own biome. The game decides a plant's state from its
    /// own fields, on every peer that has it loaded, and its owner lets it grow: for that one question the plant under glass
    /// is given every biome, heat and cold, and its own values are put back after it, so everything else the game asks for
    /// (cultivated ground, room, a wall for vines) still counts.
    /// </summary>
    [HarmonyPatch(typeof(Plant), nameof(Plant.UpdateHealth))]
    public static class GreenhouseClimate
    {
        /// <summary>On the plant: it has stood under glass in a land that is not its own. Written by its owner, once.</summary>
        private const string UnderGlass = "ebp_under_glass";

        private const Heightmap.Biome Anywhere = (Heightmap.Biome)(-1);

        /// <summary>A plant's own values, while it is asked about under glass.</summary>
        public readonly struct Own
        {
            public Own(Plant plant)
            {
                (Glass, Biome, Heat, Cold) = (true, plant.m_biome, plant.m_tolerateHeat, plant.m_tolerateCold);
            }

            public bool Glass { get; }
            public Heightmap.Biome Biome { get; }
            public bool Heat { get; }
            public bool Cold { get; }
        }

        // Last, after other mods have set the plant's fields: theirs are what is put back.
        [HarmonyPrefix]
        [HarmonyPriority(Priority.Last)]
        private static void Prefix(Plant __instance, out Own __state)
        {
            __state = default;
            if (!Glasshouse.Over(__instance.transform.position))
                return;
            __state = new Own(__instance);
            (__instance.m_biome, __instance.m_tolerateHeat, __instance.m_tolerateCold) = (Anywhere, true, true);
        }

        [HarmonyPostfix]
        private static void Restore(Plant __instance, Own __state)
        {
            if (!__state.Glass)
                return;
            (__instance.m_biome, __instance.m_tolerateHeat, __instance.m_tolerateCold) = (__state.Biome, __state.Heat, __state.Cold);
            Remember(__instance);
        }

        private static void Remember(Plant plant)
        {
            ZNetView view = plant.m_nview;
            if (view == null || !view.IsValid() || !view.IsOwner() || view.GetZDO().GetBool(UnderGlass))
                return;
            Heightmap land = Heightmap.FindHeightmap(plant.transform.position);
            if (land != null && Foreign(plant, land.GetBiome(plant.transform.position)))
                view.GetZDO().Set(UnderGlass, true);
        }

        private static bool Foreign(Plant plant, Heightmap.Biome biome) => (biome & plant.m_biome) == 0
            || (!plant.m_tolerateHeat && biome == Heightmap.Biome.AshLands)
            || (!plant.m_tolerateCold && (biome == Heightmap.Biome.DeepNorth || biome == Heightmap.Biome.Mountain));

        /// <summary>
        /// Whether a crop fails only for want of the glass it stood under: gone, or not loaded yet, since the crop may load
        /// well before the roof over it. The game would destroy it then.
        /// </summary>
        public static bool Waits(Plant plant)
        {
            Plant.Status status = plant.GetStatus();
            return (status == Plant.Status.WrongBiome || status == Plant.Status.TooHot || status == Plant.Status.TooCold)
                && plant.m_nview != null && plant.m_nview.IsValid() && plant.m_nview.GetZDO().GetBool(UnderGlass);
        }
    }

    /// <summary>The game's roof over a crop is none when it is a greenhouse's glass.</summary>
    [HarmonyPatch(typeof(Plant), nameof(Plant.HaveRoof))]
    public static class GreenhouseLight
    {
        [HarmonyPostfix]
        private static void Postfix(Plant __instance, ref bool __result)
        {
            if (__result && Glasshouse.Over(__instance.transform.position))
                __result = false;
        }
    }

    /// <summary>
    /// A crop from another land whose glass is not there withers but stays: when its time comes it waits for the roof instead
    /// of being destroyed.
    /// </summary>
    [HarmonyPatch(typeof(Plant), nameof(Plant.Grow))]
    public static class GreenhouseWait
    {
        [HarmonyPrefix]
        private static bool Prefix(Plant __instance) => !GreenhouseClimate.Waits(__instance);
    }
}
