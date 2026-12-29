using EliteBuildingPieces.Sets.Crossings;
using HarmonyLib;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// Hangs a planned line, on the game of the player who does it, as <see cref="BridgeHanging"/> hangs a bridge: the wards and
    /// the places nobody may build are asked at both ends and between, the cost is checked and taken as the game does for a
    /// hammer piece, and the game's own placement makes the networked piece, its creator and its sound.
    /// </summary>
    public static class LineHanging
    {
        /// <summary>True when it hangs; the player is told why not.</summary>
        public static bool Hang(Player player, LinePlan plan)
        {
            GameObject prefab = ZNetScene.instance.GetPrefab(plan.Prefab);
            if (prefab == null || !MayBuild(player, plan))
                return false;
            Piece piece = prefab.GetComponent<Piece>();
            piece.m_resources = plan.Requirements();
            bool free = player.NoCostCheat() || ZoneSystem.instance.GetGlobalKey(piece.FreeBuildKey());
            if (!free && !player.HaveRequirements(piece, Player.RequirementMode.CanBuild))
                return Say(player, Lang.Format("ebp_grounds_line_needs", BridgeCost.Text(piece.m_resources)));
            Place(player, plan, piece);
            if (!free)
                player.ConsumeResources(piece.m_resources, 0);
            return true;
        }

        private static bool MayBuild(Player player, LinePlan plan)
        {
            foreach (Vector3 at in new[] { plan.From, plan.Middle, plan.To })
            {
                if (Location.IsInsideNoBuildLocation(at))
                    return Say(player, "$msg_nobuildzone");
                if (!PrivateArea.CheckAccess(at))
                    return Say(player, "$msg_privatezone");
            }
            return true;
        }

        private static void Place(Player player, LinePlan plan, Piece piece)
        {
            bool cheated = (player.NoCostCheat() || player.GetInventory().ItemCheated(piece.m_resources)) && !PlayerProfile.s_bypassCheatChecks;
            HungLine.Hanging = plan;
            try
            {
                player.PlacePiece(piece, plan.Middle, plan.Turn, false, cheated);
            }
            finally
            {
                HungLine.Hanging = null;
            }
        }

        private static bool Say(Player player, string text)
        {
            player.Message(MessageHud.MessageType.Center, text);
            return false;
        }
    }

    /// <summary>
    /// A line's material comes back at one of its posts (<see cref="HungLine.Bank"/>): the game drops it at the piece's own
    /// place, over the water or the gorge. The piece is on its way out, so it is moved there for the moment.
    /// </summary>
    [HarmonyPatch(typeof(Piece), nameof(Piece.DropResources))]
    public static class LineRefundPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Piece __instance, out Vector3? __state)
        {
            __state = null;
            if (!__instance.TryGetComponent(out HungLine line))
                return;
            __state = __instance.transform.position;
            __instance.transform.position = line.Bank();
        }

        [HarmonyPostfix]
        private static void Postfix(Piece __instance, Vector3? __state)
        {
            if (__state.HasValue)
                __instance.transform.position = __state.Value;
        }
    }

    /// <summary>Taking a line down with the hammer needs access at both its ends, not only at the piece's own place.</summary>
    [HarmonyPatch(typeof(Player), nameof(Player.CheckCanRemovePiece))]
    public static class LineWardPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Player __instance, Piece piece, ref bool __result)
        {
            if (!__result || piece == null || !piece.TryGetComponent(out HungLine line) || line.Allowed())
                return;
            __instance.Message(MessageHud.MessageType.Center, "$msg_privatezone");
            __result = false;
        }
    }
}
