using System.Collections.Generic;
using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Shift + E at a launched Broadside ship's helm (its tiller or its captain's wheel) opens the ship's plans
    /// (<see cref="KwFitOutWindow"/>) in place of taking the helm, for a player aboard whom the ward lets build there.
    /// </summary>
    [HarmonyPatch(typeof(ShipControlls), nameof(ShipControlls.Interact))]
    public static class KwFitOutHelm
    {
        [HarmonyPrefix]
        private static bool Prefix(ShipControlls __instance, Humanoid character, bool repeat, bool alt, ref bool __result)
        {
            if (!alt || __instance.m_ship == null || !__instance.m_ship.TryGetComponent(out KwFitOut fit))
                return true;
            __result = !repeat && Guard.Run<KwFitOut, Humanoid, bool>("Broadside ship's plans", Open, fit, character);
            return false;
        }

        private static bool Open(KwFitOut fit, Humanoid user)
        {
            Player? player = user as Player;
            if (player == null || player != Player.m_localPlayer || fit.Zdo == null || !PrivateArea.CheckAccess(fit.transform.position))
                return false;
            if (KwFitOutWork.Busy || fit.Taken)
                player.Message(MessageHud.MessageType.Center, "The fit-out is being placed");
            else
                KwFitOutWindow.Open(player, fit);
            return true;
        }
    }

    /// <summary>
    /// The helm's hover on a launched ship ends with the plans' key, and while some of its fit-out is still to place with how
    /// many pieces and what they cost in all. Worked out at most once a second (the hover is read every frame).
    /// </summary>
    [HarmonyPatch(typeof(ShipControlls), nameof(ShipControlls.GetHoverText))]
    public static class KwFitOutHover
    {
        private static KwFitOut? last;
        private static string words = "";
        private static float made = -99f;

        [HarmonyPostfix]
        [HarmonyPriority(Priority.Low)]
        private static void Postfix(ShipControlls __instance, ref string __result)
        {
            if (__instance.m_ship != null && __instance.m_ship.TryGetComponent(out KwFitOut fit))
                __result += Guard.Run("Broadside ship's plans hover", Cached, fit);
        }

        private static string Cached(KwFitOut fit)
        {
            if (fit == last && Time.time - made < 1f)
                return words;
            (last, made) = (fit, Time.time);
            return words = Localization.instance.Localize("\n" + (fit.Pending ? Left(fit) + KwFitOutWords.Key + "Place the fit-out, or save the ship as a design"
                : KwFitOutWords.Key + "Save this ship, and all built aboard it, as a design"));
        }

        private static string Left(KwFitOut fit)
        {
            List<KwBpPiece> left = fit.Left().ConvertAll(p => p.Piece);
            return $"<color=orange>Fit-out to place: {KwFitOutWords.Pieces(left.Count)}</color>, {KwBpCost.Words(KwFitOutCost.Total(left))}\n";
        }
    }
}
