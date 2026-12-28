using System;
using System.Collections.Generic;
using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A sea chest's snap points, as the game's (inactive children tagged <c>snappoint</c>, their names shown as the snap keys
    /// step through them): the middles of its two ends and its back at the floor, and on the chest that stacks its foot and
    /// its lid. A chest in hand meets only another chest's points, end to end, back to back or foot to lid, and only from a
    /// point the player picked: without that a chest on a wooden floor jumped to the floor's own corners, and by itself it
    /// is set snug instead (<see cref="KwChestSnug"/>).
    /// </summary>
    [HarmonyPatch(typeof(Player), "FindClosestSnapPoints")]
    public static class KwChestSnaps
    {
        private const string End = "Chest end", Back = "Chest back", Foot = "Chest foot", Lid = "Chest lid";

        public static void Add(Transform piece, KwChestSpec c)
        {
            Point(piece, End + " (left)", new Vector3(0f, c.Wide / 2f, 0f));
            Point(piece, End + " (right)", new Vector3(0f, -c.Wide / 2f, 0f));
            Point(piece, Back, new Vector3(-c.Deep / 2f, 0f, 0f));
            if (!c.Stacks)
                return;
            Point(piece, Foot, Vector3.zero);
            Point(piece, Lid, new Vector3(0f, 0f, c.Tall));
        }

        private static void Point(Transform piece, string name, Vector3 kit)
        {
            GameObject point = new GameObject(name) { tag = "snappoint", layer = piece.gameObject.layer };
            point.transform.SetParent(piece, false);
            point.transform.localPosition = KwMesh.ToUnity(kit);
            point.SetActive(false);
        }

        /// <summary>Whether a chest's point meets another's.</summary>
        public static bool Fits(string a, string b) =>
            Is(a, End) && Is(b, End) || Is(a, Back) && Is(b, Back) || Is(a, Foot) && Is(b, Lid) || Is(a, Lid) && Is(b, Foot);

        private static bool Is(string name, string kind) => name.StartsWith(kind, StringComparison.Ordinal);

        [HarmonyPrefix]
        [HarmonyPriority(Priority.Low)]
        private static bool Prefix(Player __instance, Transform ghost, float maxSnapDistance, ref Transform a, ref Transform b, List<Piece> pieces, ref bool __result)
        {
            if (KwChestSnug.Spec(ghost.gameObject) == null)
                return true;
            (Transform? mine, Transform? theirs) = Guard.Run("Broadside sea chest snapping", () => Find(__instance, ghost, maxSnapDistance, pieces));
            (a, b, __result) = (mine!, theirs!, mine != null);
            return false;
        }

        // The point the player picked and the nearest within reach it may meet; none when he picked none.
        private static (Transform? Mine, Transform? Theirs) Find(Player player, Transform ghost, float reach, List<Piece> pieces)
        {
            List<Transform> mine = player.m_tempSnapPoints1, theirs = player.m_tempSnapPoints2;
            mine.Clear();
            ghost.GetComponent<Piece>().GetSnapPoints(mine);
            if (player.m_manualSnapPoint < 0 || player.m_manualSnapPoint >= mine.Count)
                return (null, null);
            theirs.Clear();
            pieces.Clear();
            Piece.GetSnapPoints(ghost.position, 10f, theirs, pieces);
            Transform picked = mine[player.m_manualSnapPoint];
            Transform? near = null;
            foreach (Transform other in theirs)
            {
                float far = Vector3.Distance(other.position, picked.position);
                if (far <= reach && Fits(picked.name, other.name))
                    (near, reach) = (other, far);
            }
            return near != null ? (picked, near) : (null, null);
        }
    }
}
