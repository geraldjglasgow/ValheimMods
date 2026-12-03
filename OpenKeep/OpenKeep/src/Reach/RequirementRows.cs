using System;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace OpenKeep.Reach
{
    /// <summary>
    /// The requirement rows of the crafting panel and the build panel both go through the static
    /// <c>InventoryGui.SetupRequirement</c>, which writes the required amount and blinks it red when the inventory
    /// is short. The postfix shows the amount per Requirement Display, colours the container part, never leaves a
    /// row red when inventory plus storage covers it, and paints the flash after a pull. Available is a display
    /// preference rather than a Reach feature, so its rows show the carried count while Reach does not apply.
    /// </summary>
    [HarmonyPatch(typeof(InventoryGui), nameof(InventoryGui.SetupRequirement))]
    public static class RequirementRows
    {
        [HarmonyPostfix]
        public static void Postfix(Transform elementRoot, Piece.Requirement req, Player player, int quality, int craftMultiplier, bool __result)
        {
            if (!__result || req == null || req.m_resItem == null || player == null)
                return;
            bool reach = ReachRules.Active(ReachRules.FromQuality(quality));
            bool available = ReachSettings.Display.Value == RequirementDisplay.Available;
            TMP_Text amountText = reach || available ? AmountText(elementRoot) : null;
            if (amountText == null)
                return;
            string name = Requirements.Name(req);
            int need = req.GetAmount(quality) * craftMultiplier;
            int have = player.GetInventory().CountItems(name);
            int stored = reach && (available || have < need) ? ReachCount.InContainers(name, -1, true) : 0;
            if (available)
                ShowAvailable(amountText, name, need, have, stored);
            else
                Show(amountText, name, need, have, stored);
        }

        private static TMP_Text AmountText(Transform elementRoot)
        {
            Transform amountRoot = elementRoot.Find("res_amount");
            return amountRoot != null ? amountRoot.GetComponent<TMP_Text>() : null;
        }

        private static void Show(TMP_Text text, string name, int need, int have, int stored)
        {
            float flash = ReachFlash.Weight(name);
            if (flash > 0f)
            {
                text.text = need.ToString();
                text.color = Color.Lerp(Color.white, ReachSettings.Colour(), flash);
                return;
            }
            int fromInventory = Math.Min(have, need);
            int fromStorage = Math.Min(stored, need - fromInventory);
            if (fromStorage <= 0 || have + stored < need)
                return;
            text.color = Color.white;
            text.text = Format(need, fromInventory, fromStorage);
        }

        /// <summary>
        /// "available/need". Short of it, the game's colour (its red blink) stays; covered only with the containers'
        /// help, the count is in the storage colour and the row white; the flash after a pull as in the other modes.
        /// </summary>
        private static void ShowAvailable(TMP_Text text, string name, int need, int have, int stored)
        {
            int total = have + stored;
            float flash = ReachFlash.Weight(name);
            bool storagePays = have < need && total >= need;
            if (flash > 0f)
                text.color = Color.Lerp(Color.white, ReachSettings.Colour(), flash);
            else if (storagePays)
                text.color = Color.white;
            string count = storagePays && flash <= 0f ? $"<color={ReachSettings.ColourHex()}>{total}</color>" : total.ToString();
            text.text = count + "/" + need;
        }

        private static string Format(int need, int fromInventory, int fromStorage)
        {
            string hex = ReachSettings.ColourHex();
            switch (ReachSettings.Display.Value)
            {
                case RequirementDisplay.Split: return $"{fromInventory} + <color={hex}>{fromStorage}</color>";
                case RequirementDisplay.Total: return $"<color={hex}>{need}</color>";
                default: return need.ToString();
            }
        }
    }
}
