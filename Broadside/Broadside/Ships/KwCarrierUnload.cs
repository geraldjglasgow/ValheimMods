using HarmonyLib;

namespace Broadside
{
    /// <summary>
    /// What a launched ship or the game's cart carries, let go before the game destroys the carrier's object out of range
    /// (<c>ZNetScene.RemoveObjects</c>, on every peer). The game takes the object's ZDO off it (<c>ZNetView.ResetZDO</c>) and
    /// tells Unity to destroy it in the next line; Unity switches off every component under it there and then, not at the
    /// frame's end. A piece let go after that whose own place was still in range (a ship lying across a zone's edge) stayed in
    /// the scene dead, and came aboard dead when the ship was back (seen in game 2026-12-28: two benches and a ram of nine
    /// pieces). So they are let go as the ZDO is taken off. No cost but a component looked for on each object unloaded.
    /// </summary>
    [HarmonyPatch]
    public static class KwCarrierUnload
    {
        private static bool removing;

        [HarmonyPatch(typeof(ZNetScene), "RemoveObjects"), HarmonyPrefix]
        private static void Begin() => removing = true;

        [HarmonyPatch(typeof(ZNetScene), "RemoveObjects"), HarmonyFinalizer]
        private static void End() => removing = false;

        [HarmonyPatch(typeof(ZNetView), nameof(ZNetView.ResetZDO)), HarmonyPrefix]
        private static void Resetting(ZNetView __instance)
        {
            if (!removing)
                return;
            KwShipRiderScene.Unloading(__instance);
            KwCartScene.Unloading(__instance);
        }
    }
}
