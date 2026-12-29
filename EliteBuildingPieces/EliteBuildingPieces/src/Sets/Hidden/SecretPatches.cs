using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hidden
{
    /// <summary>Hands each state the game's Door shows to its hidden leaf, if it has one.</summary>
    [HarmonyPatch(typeof(Door), nameof(Door.SetState))]
    public static class SecretStatePatch
    {
        [HarmonyPostfix]
        private static void Postfix(Door __instance, int state)
        {
            if (SecretLeaf.Of(__instance, out SecretLeaf leaf))
                leaf.Follow(state);
        }
    }

    /// <summary>No hover text on a hidden door for whoever is not to know: the crosshair stays as it is on any wall.</summary>
    [HarmonyPatch(typeof(Door), nameof(Door.GetHoverText))]
    public static class SecretHoverTextPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Door __instance, ref string __result)
        {
            if (!SecretLeaf.Of(__instance, out _) || SecretAccess.Knows(__instance))
                return true;
            __result = "";
            return false;
        }
    }

    /// <summary>Nor its name, wherever the game would say it.</summary>
    [HarmonyPatch(typeof(Door), nameof(Door.GetHoverName))]
    public static class SecretHoverNamePatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Door __instance, ref string __result)
        {
            if (!SecretLeaf.Of(__instance, out _) || SecretAccess.Knows(__instance))
                return true;
            __result = "";
            return false;
        }
    }

    /// <summary>The use key does nothing at all behind a ward that keeps the player out: no flash of the ward, no gesture.</summary>
    [HarmonyPatch(typeof(Door), nameof(Door.Interact))]
    public static class SecretUsePatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Door __instance, ref bool __result)
        {
            if (!SecretLeaf.Of(__instance, out _) || SecretAccess.Opens(__instance))
                return true;
            __result = false;
            return false;
        }
    }

    /// <summary>
    /// An item used on it from the hotbar gets the answer a wall gives ("use it on what?") and not the one that names
    /// what it was used on. Food and gear are left to the game, which eats or wears them wherever one looks.
    /// </summary>
    [HarmonyPatch(typeof(Door), nameof(Door.UseItem))]
    public static class SecretUseItemPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Door __instance, Humanoid user, ItemDrop.ItemData item, ref bool __result)
        {
            if (!SecretLeaf.Of(__instance, out _) || SecretAccess.Knows(__instance))
                return true;
            __result = false;
            if (item.m_shared.m_itemType != ItemDrop.ItemData.ItemType.Consumable && !item.IsEquipable())
            {
                user.Message(MessageHud.MessageType.Center, Localization.instance.Localize("$msg_useonwhat", item.m_shared.m_name));
                user.m_useItemBlockMessage = 1;
            }
            return false;
        }
    }

    /// <summary>
    /// Copied with the hammer by whoever is not to know, it is the piece it looks like: the game would pick the hidden
    /// door itself in the build menu, through a ward too.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.SetSelectedPiece), typeof(Piece))]
    public static class SecretCopyPatch
    {
        [HarmonyPrefix]
        private static void Prefix(ref Piece p)
        {
            if (p == null || !p.TryGetComponent(out Door door) || !SecretLeaf.Of(door, out SecretLeaf leaf) || SecretAccess.Knows(door))
                return;
            GameObject plain = ZNetScene.instance.GetPrefab(leaf.m_slides ? "stone_wall_2x1" : BookcaseShape.Plain);
            if (plain != null)
                p = plain.GetComponent<Piece>();
        }
    }
}
