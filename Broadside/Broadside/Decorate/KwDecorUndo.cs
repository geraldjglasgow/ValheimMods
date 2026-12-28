using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The last auto-decoration taken back (DECORATE.md, "Undo"): Ctrl + Z with the tool in hand removes each piece of the
    /// last batch still standing the hammer's way (<c>WearNTear.Remove</c>: its owner removes it and drops its recipe, the
    /// usual refund), each checked as the hammer checks: this player made it, it may be removed, no no-build place, a ward
    /// the player may build in, the workbench in range, not in use. The ground levelled and worn for it is put back as it was
    /// (<see cref="KwGroundWork.Back"/>), but where someone has changed it since, and the levelled places stay when anything
    /// else stands on them now. Only the last batch, once, this session; a piece already removed or out of the loaded world
    /// is passed over.
    /// </summary>
    public static class KwDecorUndo
    {
        private const float Beside = 1.5f;
        private static readonly List<ZDOID> last = new List<ZDOID>(), building = new List<ZDOID>();
        private static KwGroundWork? ground, working;

        public static bool Any => last.Count > 0;

        /// <summary>A new batch, with the ground work done for it.</summary>
        public static void Begin(KwGroundWork? work)
        {
            building.Clear();
            working = work;
        }

        public static void Placed(Piece? piece)
        {
            ZDO? zdo = piece != null && piece.m_nview != null ? piece.m_nview.GetZDO() : null;
            if (zdo != null)
                building.Add(zdo.m_uid);
        }

        public static void End()
        {
            if (building.Count == 0 && working == null)
                return;
            last.Clear();
            last.AddRange(building);
            building.Clear();
            (ground, working) = (working, null);
        }

        public static void Undo(Player player)
        {
            if (last.Count == 0 && ground == null)
            {
                player.Message(MessageHud.MessageType.Center, "No auto-decoration to take back");
                return;
            }
            int taken = 0, kept = 0;
            foreach (ZDOID id in last)
            {
                GameObject? found = ZNetScene.instance != null ? ZNetScene.instance.FindInstance(id) : null;
                Piece? piece = found != null ? found.GetComponent<Piece>() : null;
                if (piece == null)
                    continue;
                if (Take(player, piece))
                    taken++;
                else
                    kept++;
            }
            string held = kept > 0 ? $"; {kept} kept (a ward, no workbench near, or in use)" : "";
            string soil = Ground(kept > 0);
            last.Clear();
            player.Message(MessageHud.MessageType.Center, $"{taken} decorations taken back, their materials dropped{held}{soil}");
        }

        // The ground put back as it was, but its levelled places where something else stands on them now.
        private static string Ground(bool some)
        {
            KwGroundWork? work = ground;
            ground = null;
            if (work == null)
                return "";
            bool stands = work.Levelled > 0 && (some || Stood(work.LevelledPoints()));
            if (!work.Back(stands))
                return "\nThe ground stays as it is";
            return stands ? "\nThe worn ground is as it was; the levelled ground stays, something stands on it" : "\nThe ground is as it was";
        }

        // A building piece not of the batch on or beside a levelled point.
        private static bool Stood(List<Vector3> points)
        {
            HashSet<ZDOID> mine = new HashSet<ZDOID>(last);
            foreach (Piece piece in Piece.s_allPieces)
            {
                ZDO? zdo = piece != null && piece.m_nview != null ? piece.m_nview.GetZDO() : null;
                if (zdo == null || mine.Contains(zdo.m_uid))
                    continue;
                Vector3 at = piece!.transform.position;
                if (points.Exists(p => Mathf.Abs(p.y - at.y) < Beside && KwDecorLikes.Flat(p - at) < Beside))
                    return true;
            }
            return false;
        }

        private static bool Take(Player player, Piece piece)
        {
            WearNTear wear = piece.GetComponent<WearNTear>();
            if (wear == null || !Removable(player, piece))
                return false;
            piece.GetComponent<IRemoved>()?.OnRemoved();
            wear.Remove();
            return true;
        }

        private static bool Removable(Player player, Piece piece)
        {
            Vector3 at = piece.transform.position;
            CraftingStation station = piece.m_craftingStation;
            bool near = player.NoCostCheat() || station == null || ZoneSystem.instance.GetGlobalKey(GlobalKeys.NoWorkbench)
                || CraftingStation.HaveBuildStationInRange(station.m_name, player.transform.position);
            return piece.GetCreator() == player.GetPlayerID() && piece.m_canBeRemoved && near && piece.CanBeRemoved()
                && !Location.IsInsideNoBuildLocation(at) && PrivateArea.CheckAccess(at, 0f, false, false);
        }
    }
}
