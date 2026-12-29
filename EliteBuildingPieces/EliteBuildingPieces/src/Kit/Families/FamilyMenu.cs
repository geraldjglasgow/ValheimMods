using System.Collections.Generic;
using HarmonyLib;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// The build menu's side of <see cref="Families"/>: its lists by use and by material show one entry a shape, changed in
    /// place when the material does, and a search for a material's name ("ashwood door") turns the shape's entry to it.
    /// </summary>
    public static class FamilyMenu
    {
        /// <summary>Turns every entry of the open menu to the material built with now.</summary>
        public static void Refresh(BuildUi menu)
        {
            if (!Narrowed(menu))
                return;
            foreach (BuildUiPieceButton button in menu.m_pieceButtons)
            {
                Piece shown = Families.Of(button.Piece) != null ? Families.Shown(button.Piece, menu.m_currentBuildTool) : null;
                if (shown != null && shown != button.Piece)
                    button.Setup(shown, menu);
            }
            if (menu.m_currentHoveredPieceButton != null)
                Hud.instance.OnHoverPiece(menu.m_currentHoveredPieceButton.Piece);
        }

        // Favourites and recent pieces are the very pieces the player chose; under one material's tab only that one belongs.
        private static bool Narrowed(BuildUi menu)
        {
            IPieceList list = menu.m_pieceLists[menu.m_currentPieceList];
            return list is ByUsagePieceList || (list is ByMaterialPieceList && menu.m_currentTagId == -1);
        }

        /// <summary>Turns each shape's entry to the material the player searches for, and back when the search is gone.</summary>
        public static void Search(BuildUi menu, string term)
        {
            term = term.Replace(" ", "").ToLowerInvariant();
            if (!Narrowed(menu) || menu.m_currentBuildTool == null)
                return;
            foreach (BuildUiPieceButton button in menu.m_pieceButtons)
            {
                PieceDef def = Families.Of(button.Piece);
                Piece wanted = def == null ? null : term.Length == 0 || Named(Families.Shown(button.Piece, menu.m_currentBuildTool), term)
                    ? Families.Shown(button.Piece, menu.m_currentBuildTool) : Match(def, term, menu.m_currentBuildTool);
                if (wanted != null && wanted != button.Piece)
                    button.Setup(wanted, menu);
            }
        }

        private static Piece Match(PieceDef def, string term, PieceTable table)
        {
            foreach (PieceDef one in Families.Found(def, table))
            {
                Piece piece = one.Built.GetComponent<Piece>();
                if (Named(piece, term))
                    return piece;
            }
            return null;
        }

        private static bool Named(Piece piece, string term) =>
            piece != null && Localization.instance.Localize(piece.m_name).ToLowerInvariant().Replace(" ", "").Contains(term);
    }

    /// <summary>One entry a shape in the list by use.</summary>
    [HarmonyPatch(typeof(ByUsagePieceList), nameof(ByUsagePieceList.GetAvailablePiecesWithTag))]
    public static class FamilyByUse
    {
        [HarmonyPostfix]
        private static void Postfix(IList<Piece> resultOut) => Families.Narrow(resultOut);
    }

    /// <summary>One entry a shape in the list by material; under a material's tab it is the one made of that.</summary>
    [HarmonyPatch(typeof(ByMaterialPieceList), nameof(ByMaterialPieceList.GetAvailablePiecesWithTag))]
    public static class FamilyByMaterial
    {
        [HarmonyPostfix]
        private static void Postfix(IList<Piece> resultOut) => Families.Narrow(resultOut);
    }

    /// <summary>Before the game hides what the search does not match.</summary>
    [HarmonyPatch(typeof(BuildUi), nameof(BuildUi.UpdateSearch))]
    public static class FamilySearch
    {
        [HarmonyPrefix]
        private static void Prefix(BuildUi __instance, string term) => FamilyMenu.Search(__instance, term);
    }

    /// <summary>
    /// Finding a new wood unlocks a whole tier at once: one message for the material instead of one for every shape, which
    /// would fill the corner of the screen for minutes. The pieces are learned as the game learns its own.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.AddKnownPiece))]
    public static class FamilyNews
    {
        [HarmonyPrefix]
        private static bool Prefix(Player __instance, Piece piece)
        {
            PieceDef def = Families.Of(piece);
            if (def?.Of == null)
                return true;
            string tier = Lang(def.Of);
            if (__instance.m_knownRecipes.Add(piece.m_name) && __instance.m_knownRecipes.Add(tier))
                MessageHud.instance.QueueUnlockMsg(piece.m_icon, "$msg_newpiece", tier + " $ebp_tier_pieces");
            return false;
        }

        private static string Lang(string word) => Translations.Lang.Token(word);
    }
}