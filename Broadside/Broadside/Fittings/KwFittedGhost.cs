using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The material the next deck fitting is placed in: that of what it is aimed at (a hatch's, a wheel's or a windlass's
    /// deck or cabin, a name board's planking), Meadows off the ship; or one picked with Alt + wheel, kept until the wheel
    /// comes round to "as what it stands on" again. Local to this player, this session.
    /// </summary>
    public static class KwFittedChoice
    {
        private static KwBiomeTier? picked;
        private static KwBiomeTier under = KwBiomeTiers.Meadows;

        /// <summary>The tier a fitting placed now takes.</summary>
        public static KwBiomeTier Now => picked ?? under;

        /// <summary>What it is aimed at: a tool's part gives its own tier.</summary>
        public static void Stand(Piece? aimed)
        {
            ZDO? zdo = aimed != null && aimed.m_nview != null && aimed.m_nview.IsValid() ? aimed.m_nview.GetZDO() : null;
            bool part = zdo != null && Utils.GetPrefabName(aimed!.gameObject).StartsWith(KwToolPieces.PartPrefix, System.StringComparison.Ordinal);
            under = part ? KwBiomeTiers.Of(zdo!.GetString(KwBiomeTiers.Hash)) : KwBiomeTiers.Meadows;
        }

        /// <summary>One step round the materials: as what it stands on, then Meadows to the Deep North.</summary>
        public static void Step(int way)
        {
            int count = KwBiomeTiers.All.Count + 1, at = picked == null ? 0 : KwBiomeTiers.IndexOf(picked) + 1;
            at = (at + way + count) % count;
            picked = at == 0 ? null : KwBiomeTiers.All[at - 1];
        }

        /// <summary>"Material: Swamp, as what it stands on (Alt + wheel: another)".</summary>
        public static string Words => picked == null
            ? $"Material: {under.Name}, as what it stands on (Alt + wheel: another)"
            : $"Material: {picked.Name} (Alt + wheel: another)";
    }

    /// <summary>
    /// A deck fitting's ghost in the material it would be placed in (<see cref="KwFittedChoice"/>), dressed again only when
    /// that changes; Alt + wheel steps it (the plain wheel turns the piece, as the game has it), and the tool hint line says
    /// it once whenever it changes. On a fitting already standing the line says what a click does (<see cref="KwFittedClick"/>).
    /// Hidden while an edit's window is open. Runs after the game has placed the ghost. Local to this player.
    /// </summary>
    [HarmonyPatch(typeof(Player), "UpdatePlacementGhost")]
    public static class KwFittedGhost
    {
        private static GameObject? dressed;
        private static KwBiomeTier worn = KwBiomeTiers.Meadows;
        private static int turnedAt = -1;

        // The piece under the crosshair as last looked at, and the fitting's kind it is (none for anything else); whether the
        // line is to be said again.
        private static Piece? over;
        private static KwEditKind? kind;
        private static bool quiet;

        [HarmonyPostfix]
        private static void Postfix(Player __instance) => Guard.Run("Broadside fitting ghost", Refresh, __instance);

        private static void Refresh(Player player)
        {
            if (player != Player.m_localPlayer)
                return;
            GameObject? ghost = player.m_placementGhost;
            Piece? held = ghost != null ? player.GetSelectedPiece() : null;
            if (held == null || !KwFitted.Is(held.name))
            {
                (dressed, over, kind, quiet) = (null, null, null, false);
                return;
            }
            if (KwForm.IsOpen)
            {
                ghost!.SetActive(false);
                return;
            }
            Turn(player);
            Look(KwTools.Aim(player)?.Piece);
            Wear(ghost!, held.name);
            Say(player);
        }

        // The piece aimed at read once, as the crosshair comes to it: its material, and whether a click changes it.
        private static void Look(Piece? aimed)
        {
            if (aimed == over && quiet)
                return;
            KwBiomeTier before = KwFittedChoice.Now;
            KwEditKind? was = kind;
            over = aimed;
            KwFittedChoice.Stand(aimed);
            kind = aimed != null && KwSwitchRule.KindOf(Utils.GetPrefabName(aimed.gameObject)) is KwFittingEdit mine ? mine : null;
            quiet &= kind == was && KwFittedChoice.Now == before;
        }

        // Alt + wheel, read once a frame (the game places the ghost again on a click).
        private static void Turn(Player player)
        {
            if (turnedAt == Time.frameCount || !player.TakeInput() || Hud.IsPieceSelectionVisible())
                return;
            turnedAt = Time.frameCount;
            KwToolWheel.Own(KwToolWheel.Alt);
            int notches = KwToolWheel.Alt ? KwToolWheel.Notches() : 0;
            if (notches == 0)
                return;
            KwFittedChoice.Step(notches);
            quiet = false;
        }

        // The ghost dressed when it is a new one or its material changed; a new one is plain already.
        private static void Wear(GameObject ghost, string prefab)
        {
            KwBiomeTier now = KwFittedChoice.Now;
            if (ghost != dressed)
                (dressed, worn) = (ghost, KwBiomeTiers.Meadows);
            if (now == worn)
                return;
            worn = now;
            KwFittedLooks.Dress(ghost.transform, prefab, now, true);
            // the game's red for a refused place goes on the new parts too
            MaterialMan? blocks = MaterialMan.instance;
            if (blocks != null && blocks.m_blocks.ContainsKey(ghost.GetInstanceID()))
                blocks.RegisterRenderers(ghost, true);
        }

        private static void Say(Player player)
        {
            if (quiet)
                return;
            quiet = true;
            player.Message(MessageHud.MessageType.Center, kind != null ? KwFittingEdit.Hint(kind.One) : KwFittedChoice.Words);
        }
    }

    /// <summary>
    /// A click with a deck fitting in the hammer on a fitting already standing: its material's window opened
    /// (<see cref="KwFittingEdit"/>), with Shift for every one of its kind on the dock, as a tool's click on its own part
    /// does; nothing is placed. Any other click is the game's.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.TryPlacePiece))]
    public static class KwFittedClick
    {
        [HarmonyPrefix]
        private static bool Prefix(Player __instance, Piece piece, ref bool __result)
        {
            if (piece == null || !KwFitted.Is(piece.name) || !Guard.Run<Player, bool>("Broadside fitting click", Taken, __instance))
                return true;
            return __result = false;
        }

        private static bool Taken(Player player)
        {
            if (KwForm.IsOpen)
                return true;
            Piece? aimed = KwTools.Aim(player)?.Piece;
            KwEditKind? kind = aimed != null ? KwSwitchRule.KindOf(Utils.GetPrefabName(aimed.gameObject)) : null;
            if (!(kind is KwFittingEdit))
                return false;
            KwEdit.Open(player, kind, aimed!);
            return true;
        }
    }
}
