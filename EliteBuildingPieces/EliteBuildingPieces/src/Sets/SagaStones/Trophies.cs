using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// The item a carved block is known by: a boss' block shows in the hammer only after the player has held that boss'
    /// trophy, which stays out of the block's cost.
    /// </summary>
    internal static class Trophies
    {
        private static readonly Dictionary<string, string> ByShape = Sagas.All
            .Where(stone => stone.Trophy != null)
            .ToDictionary(stone => stone.Shape, stone => stone.Trophy);

        /// <summary>The trophy a piece waits for, or null when it waits for none.</summary>
        public static string Of(Piece piece)
        {
            PieceDef def = Families.Of(piece);
            return def != null && def.Family != null && ByShape.TryGetValue(def.Family, out string trophy) ? trophy : null;
        }

        /// <summary>Whether the player has held the item; false when the database or the item is missing.</summary>
        public static bool Held(Player player, string item)
        {
            GameObject prefab = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab(item) : null;
            ItemDrop drop = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
            return drop != null && player.IsMaterialKnown(drop.m_itemData.m_shared.m_name);
        }
    }

    /// <summary>
    /// A boss' block answers known false while the player has not held its trophy, so the hammer shows it only after the
    /// fight. The trophy is not part of the cost: the block costs only its stone.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.HaveRequirements), typeof(Piece), typeof(Player.RequirementMode))]
    public static class TrophyKnown
    {
        /// <summary>Turns the known answer to false while the trophy is unheld; the other modes are left as they are.</summary>
        [HarmonyPostfix]
        private static void Postfix(Player __instance, Piece piece, Player.RequirementMode mode, ref bool __result)
        {
            if (mode != Player.RequirementMode.IsKnown || !__result)
                return;
            string trophy = Trophies.Of(piece);
            if (trophy != null && !Trophies.Held(__instance, trophy))
                __result = false;
        }
    }

    /// <summary>
    /// A new boss block speaks its own stone's name once, the way the game speaks a new piece, instead of the family patch's
    /// tier message or silence. One message a boss, not one for each of its three stones.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.AddKnownPiece))]
    public static class TrophyNews
    {
        /// <summary>Says the stone's name before the family patch sees the piece; the piece itself is learned as usual.</summary>
        [HarmonyPrefix, HarmonyPriority(Priority.First)]
        private static void Prefix(Player __instance, Piece piece)
        {
            if (Trophies.Of(piece) == null || __instance.m_knownRecipes.Contains(piece.m_name))
                return;
            string word = Translations.Lang.Token(Families.Of(piece).Word);
            if (__instance.m_knownRecipes.Add(word))
                MessageHud.instance.QueueUnlockMsg(piece.m_icon, "$msg_newpiece", piece.m_name);
        }
    }
}
