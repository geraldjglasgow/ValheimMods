using System;
using System.Collections.Generic;
using HarmonyLib;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// Leaves our pieces out of the game's achievement for building everything: it counts whatever the hammer holds, and
    /// would otherwise ask for every one of ours as well.
    /// </summary>
    [HarmonyPatch(typeof(ObjectDB), nameof(ObjectDB.GetAllBuildPieces))]
    public static class BuildAchievement
    {
        private const string Ours = "EBP_";

        [HarmonyPostfix]
        private static void Postfix(List<Piece> __result) =>
            __result?.RemoveAll(piece => piece != null && piece.name.StartsWith(Ours, StringComparison.Ordinal));
    }
}