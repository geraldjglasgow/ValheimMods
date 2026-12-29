using System;
using System.Text;
using EliteBuildingPieces.Kit;
using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>
    /// What a runestone needs beyond the game's sign, from which it is copied: it is hit, breaks and sounds like stone
    /// (<see cref="Harden"/>), and its long words are shown in lines under the crosshair, where a sign's fifty letters
    /// need only one.
    /// </summary>
    public static class StoneWords
    {
        public const int LongText = 200, ShortText = 60;

        private const int Line = 44;
        private static string lastText = "", lastLines = "";

        /// <summary>
        /// Gives the runestones the game's stone wall's place, hit and break effects and damage rules. Every peer does it, as
        /// a hit is judged on the piece's owner. Nothing is changed when the game has no such wall.
        /// </summary>
        public static void Harden(ZNetScene scene)
        {
            GameObject wall = scene.GetPrefab("stone_wall_2x1");
            if (wall == null || !wall.TryGetComponent(out WearNTear stone) || !wall.TryGetComponent(out Piece wallPiece))
                return;
            foreach (PieceDef piece in MonumentsSet.Set.Pieces)
            {
                if (piece.Built == null || !piece.Built.TryGetComponent(out Sign _) || !piece.Built.TryGetComponent(out WearNTear own))
                    continue;
                piece.Built.GetComponent<Piece>().m_placeEffect = wallPiece.m_placeEffect;
                (own.m_hitEffect, own.m_destroyedEffect, own.m_switchEffect) = (stone.m_hitEffect, stone.m_destroyedEffect, stone.m_switchEffect);
                (own.m_damages, own.m_burnable, own.m_ashDamageResist) = (stone.m_damages, stone.m_burnable, stone.m_ashDamageResist);
                own.m_autoCreateFragments = stone.m_autoCreateFragments;
            }
        }

        /// <summary>The hover text with its long lines broken between words; the last one is kept, as it is asked for every frame.</summary>
        public static string InLines(string text)
        {
            if (text == lastText)
                return lastLines;
            StringBuilder lines = new StringBuilder(text.Length + 8);
            foreach (string line in text.Split('\n'))
            {
                if (lines.Length > 0)
                    lines.Append('\n');
                Break(line, lines);
            }
            (lastText, lastLines) = (text, lines.ToString());
            return lastLines;
        }

        private static void Break(string line, StringBuilder lines)
        {
            // The key hint: on a gamepad it holds a picture's tag, with a space inside it.
            if (line.Contains("<color=yellow>"))
            {
                lines.Append(line);
                return;
            }
            int room = Line;
            foreach (string word in line.Split(' '))
            {
                string rest = word;
                if (rest.Length > room && room < Line)
                {
                    lines.Append('\n');
                    room = Line;
                }
                for (; rest.Length > Line; rest = rest.Substring(Line))
                    lines.Append(rest, 0, Line).Append('\n');
                lines.Append(rest).Append(' ');
                room -= rest.Length + 1;
            }
        }
    }

    /// <summary>
    /// Once the scene knows every prefab, on every peer: the runestones become stone.
    /// </summary>
    [HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.Awake))]
    public static class MonumentsScenePatch
    {
        [HarmonyPostfix]
        private static void Postfix(ZNetScene __instance)
        {
            try
            {
                StoneWords.Harden(__instance);
            }
            catch (Exception e)
            {
                // Never out of ZNetScene.Awake: a throw there leaves the world loading for ever.
                Plugin.Log.LogError($"EliteBuildingPieces: the monuments could not be finished: {e}");
            }
        }
    }

    /// <summary>A runestone's long words in lines under the crosshair; the game's own signs are left alone.</summary>
    [HarmonyPatch(typeof(Sign), nameof(Sign.GetHoverText))]
    public static class StoneWordsHoverPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Sign __instance, ref string __result)
        {
            if (__instance.m_characterLimit == StoneWords.LongText && __instance.m_name.EndsWith("ebp_monuments_runestone") && __result != null)
                __result = StoneWords.InLines(__result);
        }
    }
}
