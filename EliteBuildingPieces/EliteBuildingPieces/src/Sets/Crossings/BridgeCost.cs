using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>What a bridge costs: a wood for every metre and leather scraps for the ropes, one every two metres.</summary>
    public static class BridgeCost
    {
        private static readonly (string Item, float Metre)[] Parts = { ("Wood", 1f), ("LeatherScraps", 0.5f) };

        /// <summary>The cost as the game's own requirements, all of it given back.</summary>
        public static Piece.Requirement[] Of(float length)
        {
            List<Piece.Requirement> cost = new List<Piece.Requirement>();
            foreach ((string item, float metre) in Parts)
            {
                GameObject prefab = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab(item) : null;
                if (prefab != null)
                    cost.Add(new Piece.Requirement { m_resItem = prefab.GetComponent<ItemDrop>(), m_amount = Mathf.CeilToInt(length * metre), m_recover = true });
            }
            return cost.ToArray();
        }

        /// <summary>"14 Wood, 7 Leather scraps", the names still the game's word keys.</summary>
        public static string Text(Piece.Requirement[] cost)
        {
            List<string> parts = new List<string>();
            foreach (Piece.Requirement one in cost)
                parts.Add(one.m_amount + " " + one.m_resItem.m_itemData.m_shared.m_name);
            return string.Join(", ", parts);
        }
    }

    /// <summary>
    /// A bridge's material comes back on the bank (<see cref="RopeBridge.Bank"/>): the game drops it at the piece's own
    /// place, the middle of the bridge, over the water. The piece is on its way out, so it is moved there for the moment.
    /// </summary>
    [HarmonyPatch(typeof(Piece), nameof(Piece.DropResources))]
    public static class BridgeRefundPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Piece __instance, out Vector3? __state)
        {
            __state = null;
            if (!__instance.TryGetComponent(out RopeBridge bridge))
                return;
            __state = __instance.transform.position;
            __instance.transform.position = bridge.Bank();
        }

        [HarmonyPostfix]
        private static void Postfix(Piece __instance, Vector3? __state)
        {
            if (__state.HasValue)
                __instance.transform.position = __state.Value;
        }
    }

    /// <summary>
    /// Taking a bridge down (and mending it) with the hammer needs access at both its ends; the game asks only at the
    /// piece's own place, its middle, which no ward on a bank may reach.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.CheckCanRemovePiece))]
    public static class BridgeWardPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Player __instance, Piece piece, ref bool __result)
        {
            if (!__result || piece == null || !piece.TryGetComponent(out RopeBridge bridge) || bridge.Allowed())
                return;
            __instance.Message(MessageHud.MessageType.Center, "$msg_privatezone");
            __result = false;
        }
    }
}
