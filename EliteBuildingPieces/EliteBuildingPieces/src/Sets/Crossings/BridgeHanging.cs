using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// Hangs a planned bridge, on the game of the player who does it: asks the wards and the places nobody may build at both
    /// ends and between, checks and takes the cost as the game does for a hammer piece (so mods that let players build from
    /// chests work here too), and places the bridge through the game's own placement, which makes the networked piece, its
    /// creator and its sound. The bridge then saves its shape and builds itself (<see cref="RopeBridge.OnPlaced"/>).
    /// </summary>
    public static class BridgeHanging
    {
        /// <summary>True when it hangs; the player is told why not.</summary>
        public static bool Hang(Player player, BridgePlan plan)
        {
            GameObject prefab = ZNetScene.instance.GetPrefab(BridgePrefab.Name);
            if (prefab == null || !MayBuild(player, plan))
                return false;
            Piece piece = prefab.GetComponent<Piece>();
            piece.m_resources = BridgeCost.Of(plan.Spec.Length);
            bool free = player.NoCostCheat() || ZoneSystem.instance.GetGlobalKey(piece.FreeBuildKey());
            if (!free && !player.HaveRequirements(piece, Player.RequirementMode.CanBuild))
                return Say(player, Lang.Format("ebp_crossings_needs", BridgeCost.Text(piece.m_resources)));
            Place(player, plan, piece);
            if (!free)
                player.ConsumeResources(piece.m_resources, 0);
            Say(player, Lang.Format("ebp_crossings_hung", Mathf.RoundToInt(plan.Spec.Length)));
            return true;
        }

        private static bool MayBuild(Player player, BridgePlan plan)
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

        private static void Place(Player player, BridgePlan plan, Piece piece)
        {
            bool cheated = (player.NoCostCheat() || player.GetInventory().ItemCheated(piece.m_resources)) && !PlayerProfile.s_bypassCheatChecks;
            RopeBridge.Hanging = plan.Spec;
            try
            {
                player.PlacePiece(piece, plan.Middle, plan.Turn, false, cheated);
            }
            finally
            {
                RopeBridge.Hanging = null;
            }
        }

        private static bool Say(Player player, string text)
        {
            player.Message(MessageHud.MessageType.Center, text);
            return false;
        }
    }
}
