using HarmonyLib;
using PatchGuard;

namespace Broadside
{
    /// <summary>
    /// The crew's lock (<see cref="KwCrewLock"/>) where the game asks who may use a chest: its own access check
    /// (<c>Container.CheckAccess</c>, made on the user's game as he opens it, takes all or, by another mod, crafts or stacks
    /// from it, and on the chest's owner as each of those is asked for) says no for anyone not of the crew, with the game's
    /// own words; the hammer cannot remove a locked chest but for its builder or an admin (<c>Piece.CanBeRemoved</c>); its
    /// hover tells who it is locked to; and the builder's alternate use on it locks and unlocks it, after the crane's and the
    /// cart's own say (<see cref="KwCratePatches"/>: a crate on the game's cart is unloaded by the same keys). Wards are the
    /// game's, asked before any of this. Each leaves at one count while no such chest is loaded.
    /// </summary>
    public static class KwCrewPatches
    {
        [HarmonyPatch(typeof(Container), nameof(Container.CheckAccess))]
        private static class Access
        {
            [HarmonyPostfix]
            private static void Postfix(Container __instance, long playerID, ref bool __result)
            {
                if (__result && KwCrewLock.Loaded > 0 && __instance.TryGetComponent(out KwCrewLock crew) && !crew.Allows(playerID))
                    __result = false;
            }
        }

        [HarmonyPatch(typeof(Container), nameof(Container.Interact))]
        private static class Use
        {
            [HarmonyPrefix]
            [HarmonyPriority(Priority.Low)]
            private static bool Prefix(Container __instance, Humanoid character, bool hold, bool alt, ref bool __result)
            {
                if (hold || !alt || KwCrewLock.Loaded == 0 || !(character is Player player) || player != Player.m_localPlayer
                    || !__instance.TryGetComponent(out KwCrewLock crew) || Carted(__instance) || !crew.Mine())
                    return true;
                // a ward says no with its own flash; else locked or unlocked
                if (!__instance.m_checkGuardStone || PrivateArea.CheckAccess(__instance.transform.position))
                    Guard.Run("Broadside chest lock", () => crew.Turn(player, __instance));
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(Container), nameof(Container.GetHoverText))]
        private static class Hover
        {
            [HarmonyPostfix]
            private static void Postfix(Container __instance, ref string __result)
            {
                if (KwCrewLock.Loaded == 0 || !__instance.TryGetComponent(out KwCrewLock crew)
                    || __instance.m_checkGuardStone && !PrivateArea.CheckAccess(__instance.transform.position, 0f, flash: false))
                    return;
                __result = Guard.Run("Broadside chest hover", static (c, on) => c.Hover(on.Text, on.Box, !Carted(on.Box)), crew, (Box: __instance, Text: __result));
            }
        }

        [HarmonyPatch(typeof(Piece), nameof(Piece.CanBeRemoved))]
        private static class Remove
        {
            [HarmonyPostfix]
            private static void Postfix(Piece __instance, ref bool __result)
            {
                if (__result && KwCrewLock.Loaded > 0 && __instance.TryGetComponent(out KwCrewLock crew) && !crew.Crew.Empty && !crew.Mine())
                    __result = false;
            }
        }

        // Riding the game's cart, whose own alternate use unloads it.
        private static bool Carted(Container box) => box.TryGetComponent(out KwCartRider rider) && rider.On != null;
    }
}
