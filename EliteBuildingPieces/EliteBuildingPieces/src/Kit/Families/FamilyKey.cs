using BepInEx.Configuration;
using HarmonyLib;
using Hotkeys;
using SyncedConfig;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// The keys that change the material (<see cref="Families"/>): with the build menu open every shape of the stuff under
    /// the mouse changes at once, with it closed the piece in hand does, its turn kept. Each player's own keys, not synced.
    /// Every such piece says the key in its description.
    /// </summary>
    [HarmonyPatch(typeof(Hud), nameof(Hud.UpdateBuild))]
    public static class FamilyKey
    {
        private static ConfigEntry<KeyboardShortcut> next, back;

        public static void Initialize(SyncedConfiguration synced)
        {
            next = synced.Bind("General", "Next Material Key", new KeyboardShortcut(KeyCode.Y),
                "While building: switches the piece to the next material you have found (finewood, core wood, ... or copper, bronze, ...).", synced: false);
            back = synced.Bind("General", "Previous Material Key", new KeyboardShortcut(KeyCode.Y, KeyCode.LeftShift),
                "While building: switches the piece to the material before.", synced: false);
            next.SettingChanged += (_, _) => Describe();
        }

        /// <summary>Writes the key into the descriptions of the pieces it works on.</summary>
        public static void Describe()
        {
            string key = KeyNames.Short(next.Value);
            foreach (PieceSet set in PieceSets.All)
            {
                foreach (PieceDef def in set.Pieces)
                {
                    if (def.Built != null && key.Length > 0 && Families.Switches(def))
                        def.Built.GetComponent<Piece>().m_description = $"{def.DescriptionToken}\n[<color=yellow><b>{key}</b></color>] {Lang.Token("ebp_switch")}";
                }
            }
        }

        [HarmonyPostfix]
        private static void Postfix(Hud __instance, Player player)
        {
            int way = Hotkey.Pressed(next) ? 1 : Hotkey.Pressed(back) ? -1 : 0;
            if (way == 0 || !player.InPlaceMode())
                return;
            bool open = Hud.IsPieceSelectionVisible();
            Piece piece = open ? __instance.m_hoveredPiece : player.GetSelectedPiece();
            if (Families.Of(piece) == null)
                return;
            Piece other = Families.Next(piece, way, player.m_buildPieces);
            if (other == null)
            {
                player.Message(MessageHud.MessageType.Center, Lang.Token("ebp_switch_none"));
                return;
            }
            Families.Pick(other);
            player.PlayButtonSound();
            if (open)
                FamilyMenu.Refresh(__instance.m_buildUi);
            else
                player.SetSelectedPiece(other);
        }
    }

    /// <summary>What the player takes in hand is what they build with: the other shapes follow.</summary>
    [HarmonyPatch(typeof(Player), nameof(Player.SetupPlacementGhost))]
    public static class FamilyInHand
    {
        [HarmonyPostfix]
        private static void Postfix(Player __instance)
        {
            if (__instance == Player.m_localPlayer && __instance.m_buildPieces != null)
                Families.Pick(__instance.m_buildPieces.GetSelectedPiece());
        }
    }
}