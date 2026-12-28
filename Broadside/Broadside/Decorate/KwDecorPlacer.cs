using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A layout placed (DECORATE.md, "Placing"): its ground work first, then two decorations a frame, once the ground under
    /// each is as it will stand (4 s at most), each through the game's own placement
    /// (<c>Player.PlacePiece</c>: a networked piece with the player as its creator, its placing effect, the same as one placed
    /// by hand for every peer and a dedicated server) and paid the game's way as it is placed (<see cref="KwGamePay"/>).
    /// Before each, the game's rules and the solid test are asked again (something may have moved in) and its cost again;
    /// one that no longer fits or cannot be paid is left out and counted. The pieces placed are the batch the undo takes
    /// back (<see cref="KwDecorUndo"/>). The player's swing plays once, for the first.
    /// </summary>
    public static class KwDecorPlacer
    {
        private const int AFrame = 2;
        private const float GroundWait = 4f, Raised = 0.08f, Off = 0.25f;
        private static readonly Queue<KwDecorPlan> queue = new Queue<KwDecorPlan>();
        private static KwDecorGrid? grid;
        private static KwDecorSoil? soil;
        private static Player? who;
        private static int placed, left;
        private static float waitTo;
        private static bool worked;

        public static bool Busy => queue.Count > 0;

        /// <summary>These decorations of a layout placed, their ground work asked for first (<see cref="KwGroundWork"/>).</summary>
        public static void Start(Player player, List<KwDecorPlan> plans, KwDecorLayout layout)
        {
            queue.Clear();
            foreach (KwDecorPlan plan in plans)
                queue.Enqueue(plan);
            (who, grid, placed, left) = (player, layout.Area.Grid, 0, 0);
            soil = layout.Soil.With(KwDecorWorn.Pads(layout, plans));
            KwGroundMap map = KwDecorWorn.Map(layout, plans);
            KwGroundWork? ground = map.Any ? KwGroundWork.Send(map, grid.Centre, grid.Half * 1.4143f + 4f) : null;
            (worked, waitTo) = (ground != null, Time.time + GroundWait);
            KwDecorUndo.Begin(ground);
        }

        // Whether the ground a piece stands on is there yet: at once when this game keeps that ground, a moment later when
        // another player's does (his game changes it and it comes back). A piece set down before it would hang in the air.
        private static float Short(KwDecorPlan plan)
        {
            if (soil == null || soil.Pads.Count == 0 || plan.Slot.Pushed || plan.Kind.Fit.Hangs)
                return 0f;
            int x = Mathf.RoundToInt(plan.Box.Centre.x), z = Mathf.RoundToInt(plan.Box.Centre.z);
            float? now = soil.Reached(x, z) ? KwDecorWorld.Vertex(x, z) : null;
            return now != null ? Mathf.Abs(now.Value - soil.Point(x, z, KwDecorSoil.All)) : 0f;
        }

        /// <summary>
        /// A few more placed; the message once the last is. Not while the player's ghost stands on a launched ship this frame:
        /// a piece placed then would be taken as built aboard (<see cref="KwShipRiderPlaced"/>).
        /// </summary>
        public static void Step()
        {
            if (queue.Count > 0 && KwShipRiderAim.Ship != null)
                return;
            for (int n = 0; n < AFrame && queue.Count > 0; n++)
            {
                if (Short(queue.Peek()) > Raised && Time.time < waitTo)
                    return;
                One(queue.Dequeue());
            }
            if (queue.Count == 0 && who != null)
                Finish();
        }

        private static void One(KwDecorPlan plan)
        {
            Player? player = who;
            if (player == null || player.IsDead() || grid == null)
            {
                queue.Clear();
                return;
            }
            Piece piece = plan.Kind.Piece;
            if (Short(plan) > Off || !KwDecorRules.Allowed(grid, plan) || !Clear(plan) || !KwDecorCost.CanPay(player, new List<Piece.Requirement>(plan.Cost)))
            {
                left++;
                return;
            }
            player.PlacePiece(piece, plan.Position, plan.Rotation, placed == 0, player.NoCostCheat());
            Piece? made = Newest(piece.gameObject.name, player.GetPlayerID());
            KwDecorUndo.Placed(made);
            KwDockWood.Take(made != null ? made.gameObject : null, plan.Wood);
            if (!KwDecorCost.Free(player))
                KwGamePay.Take(player, plan.Cost);
            placed++;
        }

        // Nothing in its way: a mooring post or lantern pole over a dock's piling is let stand in the curb it cuts (KwDecorMoorings).
        private static bool Clear(KwDecorPlan plan) =>
            KwDockMooring.OnPiling(plan.Kind.Name) && plan.Slot.Pushed && KwPierDeck.Near(plan.Position, 0.05f).Count > 0 ? KwDecorMoorings.Clear(plan) : KwDecorSolids.Clear(plan);

        // The piece the game just placed: the newest in its list of every piece, of that prefab and this player's.
        private static Piece? Newest(string prefab, long creator)
        {
            List<Piece> all = Piece.s_allPieces;
            Piece? last = all.Count > 0 ? all[all.Count - 1] : null;
            return last != null && Utils.GetPrefabName(last.gameObject) == prefab && last.GetCreator() == creator ? last : null;
        }

        private static void Finish()
        {
            Player player = who!;
            who = null;
            KwDecorUndo.End();
            string more = left > 0 ? $"; {left} left out (something moved in, or not enough to pay)" : "";
            string undo = placed > 0 ? $"\n{KwDecorWords.UndoKey} takes them back{(worked ? ", and the ground as it was" : "")}" : "";
            player.Message(MessageHud.MessageType.Center, $"{placed} decorations placed{more}{undo}");
        }
    }
}
