using System.Collections.Generic;
using HarmonyLib;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// One go at adding fuel by hand: what the player had of it before the game's own code ran. That code takes the item and
    /// tells the owner, or refuses with a message; only when an item is gone is the owner told its kind as well. Empty for
    /// every fire that is not one of ours.
    /// </summary>
    public readonly struct FuelAdding
    {
        private readonly FlameFuel fuel;
        private readonly Inventory bag;
        private readonly string name;
        private readonly int before;

        private FuelAdding(FlameFuel fuel, Fireplace fire, Humanoid user)
        {
            (this.fuel, bag, name) = (fuel, user.GetInventory(), FlameFuel.Name(fire.m_fuelItem));
            before = bag.CountItems(name);
        }

        /// <summary>Sets the fire to the item given, or to what the use key would add when there is none.</summary>
        public static FuelAdding Begin(Fireplace fire, Humanoid user, ItemDrop.ItemData given)
        {
            if (user == null || user.GetInventory() == null || !FuelPatches.Ours(fire, out FlameFuel fuel))
                return default;
            if (given == null)
                fuel.Offer(user);
            else
                fuel.Take(given);
            return new FuelAdding(fuel, fire, user);
        }

        public void End()
        {
            if (fuel == null)
                return;
            if (bag.CountItems(name) < before)
                fuel.Added();
            fuel.Rest();
        }
    }

    /// <summary>
    /// The places where the game's Fireplace asks for its one fuel item, each told which of a metalwork fire's fuels it is
    /// about (<see cref="FlameFuel"/>). First, so that other mods' patches see the same item.
    /// </summary>
    public static class FuelPatches
    {
        public static bool Ours(Fireplace fire, out FlameFuel fuel) => fire.TryGetComponent(out fuel) && fuel.Ready;
    }

    /// <summary>The use key.</summary>
    [HarmonyPatch(typeof(Fireplace), nameof(Fireplace.Interact))]
    public static class FuelByHand
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static void Prefix(Fireplace __instance, Humanoid user, out FuelAdding __state) => __state = FuelAdding.Begin(__instance, user, null);

        [HarmonyPostfix]
        private static void Postfix(FuelAdding __state) => __state.End();
    }

    /// <summary>An item from the hotbar or the radial menu.</summary>
    [HarmonyPatch(typeof(Fireplace), nameof(Fireplace.UseItem))]
    public static class FuelByItem
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static void Prefix(Fireplace __instance, Humanoid user, ItemDrop.ItemData item, out FuelAdding __state) =>
            __state = item == null ? default : FuelAdding.Begin(__instance, user, item);

        [HarmonyPostfix]
        private static void Postfix(FuelAdding __state) => __state.End();
    }

    /// <summary>The hover text names what the use key would add.</summary>
    [HarmonyPatch(typeof(Fireplace), nameof(Fireplace.GetHoverText))]
    public static class FuelInHover
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static void Prefix(Fireplace __instance, out FlameFuel __state)
        {
            if (FuelPatches.Ours(__instance, out __state))
                __state.Offer(Player.m_localPlayer);
            else
                __state = null;
        }

        [HarmonyPostfix]
        private static void Postfix(FlameFuel __state) => __state?.Rest();
    }

    /// <summary>The radial menu may open when the player has any of the fuels.</summary>
    [HarmonyPatch(typeof(Fireplace), nameof(Fireplace.CanUseItems))]
    public static class FuelInReach
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static void Prefix(Fireplace __instance, Player player, out FlameFuel __state)
        {
            if (FuelPatches.Ours(__instance, out __state))
                __state.Offer(player);
            else
                __state = null;
        }

        [HarmonyPostfix]
        private static void Postfix(FlameFuel __state) => __state?.Rest();
    }

    /// <summary>And it shows all of them, not only the kind that burns.</summary>
    [HarmonyPatch(typeof(Fireplace), nameof(Fireplace.TryGetItems))]
    public static class FuelInMenu
    {
        [HarmonyPostfix]
        private static void Postfix(Fireplace __instance, Player player, List<string> items, bool __result)
        {
            // Nothing in it: the game found the fire full, or the player without fuel.
            if (!__result || items == null || items.Count == 0 || !FuelPatches.Ours(__instance, out FlameFuel fuel))
                return;
            items.Clear();
            fuel.Carried(player, items);
        }
    }
}