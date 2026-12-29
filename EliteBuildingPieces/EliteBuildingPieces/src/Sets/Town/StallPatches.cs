using HarmonyLib;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>The game's shop window opens on a stall, or on a trader of its own.</summary>
    [HarmonyPatch(typeof(StoreGui), nameof(StoreGui.Show))]
    public static class StallShowPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreGui __instance)
        {
            StallTrader trader = StallWindow.Of(__instance);
            if (trader != null)
                StallWindow.Dress(__instance, trader);
            else
                StallWindow.Undress();
        }
    }

    [HarmonyPatch(typeof(StoreGui), nameof(StoreGui.Hide))]
    public static class StallHidePatch
    {
        [HarmonyPostfix]
        private static void Postfix() => StallWindow.Undress();
    }

    [HarmonyPatch(typeof(StoreGui), nameof(StoreGui.FillList))]
    public static class StallLinesPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreGui __instance)
        {
            StallTrader trader = StallWindow.Of(__instance);
            if (trader != null)
                StallWindow.Lines(__instance, trader);
        }
    }

    /// <summary>The buy button at a stall is the stall's: the game's own trade would make the goods anew.</summary>
    [HarmonyPatch(typeof(StoreGui), nameof(StoreGui.BuySelectedItem))]
    public static class StallBuyPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(StoreGui __instance)
        {
            StallTrader trader = StallWindow.Of(__instance);
            if (trader == null)
                return true;
            if (__instance.m_selectedItem != null)
                trader.Choose(__instance.m_selectedItem);
            return false;
        }
    }

    /// <summary>The sell button at a stall collects its owner's coins; nothing can be sold to a stall.</summary>
    [HarmonyPatch(typeof(StoreGui), nameof(StoreGui.SellItem))]
    public static class StallSellPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(StoreGui __instance)
        {
            StallTrader trader = StallWindow.Of(__instance);
            if (trader == null)
                return true;
            if (trader.Stall.Mine)
                trader.Stall.Deal(StallDeals.Collect);
            return false;
        }
    }

    [HarmonyPatch(typeof(StoreGui), nameof(StoreGui.UpdateSellButton))]
    public static class StallSellButtonPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreGui __instance)
        {
            StallTrader trader = StallWindow.Of(__instance);
            if (trader != null)
                StallWindow.Takings(__instance, trader);
        }
    }

    [HarmonyPatch(typeof(StoreGui), nameof(StoreGui.UpdateBuyButton))]
    public static class StallBuyButtonPatch
    {
        // The owner's button sets prices: neither coins nor room are needed for that.
        [HarmonyPostfix]
        private static void Postfix(StoreGui __instance)
        {
            StallTrader trader = StallWindow.Of(__instance);
            if (trader == null || !trader.Stall.Mine)
                return;
            __instance.m_buyButton.interactable = __instance.m_selectedItem != null;
            __instance.m_buyButton.GetComponent<UITooltip>().m_text = "";
        }
    }
}
