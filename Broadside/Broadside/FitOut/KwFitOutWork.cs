using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A fit-out placed (<see cref="KwFitOut"/>), on the placing player's game: the turn asked of the ship's owner and waited
    /// for, then a few pieces a frame (<see cref="KwBpRunner"/>, <see cref="KwFitOutRun"/>), the owner told now and then which
    /// are done, and the turn given back with a message saying what was placed and what was not.
    /// </summary>
    public static class KwFitOutWork
    {
        private const int AFrame = 2, AReport = 12;
        private const float Patience = 5f;

        public static bool Busy { get; private set; }

        public static void Start(Player player, KwFitOut fit)
        {
            if (Busy)
                return;
            Busy = true;
            KwBpRunner.Run("Broadside fit-out", Placing(player, fit), () => Busy = false);
        }

        private static IEnumerator Placing(Player player, KwFitOut fit)
        {
            fit.Claim();
            for (float until = Time.time + Patience; fit != null && !fit.Mine && player != null && Time.time < until;)
                yield return null;
            if (fit == null || player == null || !fit.Mine)
            {
                KwFitOutRun.Say(player, fit != null && fit.Taken ? "Another player is placing the fit-out" : "The ship did not answer: try again");
                yield break;
            }
            KwFitOutRun run = new KwFitOutRun(player, fit);
            KwBpPace pace = new KwBpPace(AFrame);
            foreach ((int index, KwBpPiece piece) in fit.Left())
            {
                if (!run.Next(index, piece))
                    break;
                if (!pace.Spent())
                    continue;
                run.Report(AReport);
                yield return null;
                pace.Restart();
            }
            run.End();
        }
    }

    /// <summary>
    /// One player's turn at a ship's fit-out: each piece through the game's own placement (<c>Player.PlacePiece</c>: a
    /// networked piece with the player as its creator) where it stood in the design on the ship as it is drawn now, given its
    /// look (<see cref="KwFitOutKeys"/>), made to ride (<see cref="KwShipRider.Place"/>) and paid for as it is placed, so a
    /// break anywhere leaves nothing paid and unplaced. A piece already standing there (placed before a crash, its mark not yet
    /// written) is only marked done, so none is ever placed twice. One this game or its rules can never build aboard is marked
    /// done too and named; one refused for now (its cost, its station, a ward) stays for later.
    /// </summary>
    public sealed class KwFitOutRun
    {
        private const float Same = 0.05f, SameTurn = 3f, Reach = 60f;
        private readonly Player player;
        private readonly KwFitOut fit;
        private readonly KwFitOutTally tally = new KwFitOutTally();
        private readonly List<int> done = new List<int>();
        private string? broken;

        public KwFitOutRun(Player player, KwFitOut fit) => (this.player, this.fit) = (player, fit);

        /// <summary>The next piece dealt with; false, and why kept, when the work must stop here.</summary>
        public bool Next(int index, KwBpPiece piece)
        {
            broken = Broken();
            if (broken != null)
                return false;
            One(piece, index, fit.GetComponent<KwShipRiders>(), fit.GetComponent<KwShipBody>().Hull!);
            return true;
        }

        // Why the work stops here, in words; null while it can go on.
        private string? Broken()
        {
            if (fit == null || fit.Zdo == null)
                return "the ship is gone";
            if (player == null || player.IsDead() || player.IsTeleporting() || (player.transform.position - fit.transform.position).sqrMagnitude > Reach * Reach)
                return "stopped, you are too far from the ship";
            if (fit.GetComponent<KwShipRiders>().Id == 0L || fit.GetComponent<KwShipBody>().Hull == null)
                return "the ship is not ready yet, try again in a moment";
            return fit.Mine ? null : "stopped, your turn at it ran out";
        }

        /// <summary>The owner told of the pieces done, once there are so many.</summary>
        public void Report(int least)
        {
            if (done.Count < least || fit == null)
                return;
            fit.Done(done);
            done.Clear();
        }

        /// <summary>The rest told, the turn given back, the player told what became of the pieces.</summary>
        public void End()
        {
            Report(1);
            if (fit != null)
                fit.Free();
            Say(player, tally.Words(broken));
        }

        // One piece: already there, refused (for good: done, or for now: left), or placed and paid.
        private void One(KwBpPiece piece, int index, KwShipRiders ship, KwBpHull hull)
        {
            Transform drawn = ship.transform;
            (Vector3 at, Quaternion turn) = KwShipRiderPose.World(drawn.position, drawn.rotation, piece.Position, piece.Rotation);
            Piece? prefab = KwFitOutCost.Prefab(piece);
            bool standing = Standing(ship, piece);
            KwFitOutWhy why = standing ? KwFitOutWhy.None : KwFitOutRules.Why(player, hull, piece, at, prefab);
            if (why != KwFitOutWhy.None)
                tally.Leave(why, KwFitOutWords.Name(piece, prefab));
            else if (!standing)
            {
                Place(ship, piece, prefab!, at, turn);
                tally.Placed++;
            }
            if (why <= KwFitOutWhy.Away)
                done.Add(index);
        }

        private void Place(KwShipRiders ship, KwBpPiece piece, Piece prefab, Vector3 at, Quaternion turn)
        {
            Piece.Requirement[] cost = KwFitOutCost.Of(piece, prefab);
            player.PlacePiece(prefab, at, turn, false, player.NoCostCheat());
            Piece? made = KwPierBuild.Newest(prefab.gameObject.name, player.GetPlayerID());
            KwFitOutCost.Take(player, cost);
            if (made == null)
            {
                Log.Warn($"Broadside fit-out: the {prefab.gameObject.name} just placed was not found; it stands where it was put.");
                return;
            }
            KwFitOutKeys.Give(made.gameObject, piece.Data);
            KwShipRider.Place(made.gameObject, ship);
        }

        // Whether a piece of that prefab rides the ship at that very place already.
        private static bool Standing(KwShipRiders ship, KwBpPiece piece)
        {
            int prefab = piece.Prefab.GetStableHashCode();
            foreach (KwShipRider rider in ship.Riders)
            {
                if (rider == null || KwShipRiderPose.Moved(rider.Local, rider.Turn, piece.Position, piece.Rotation, Same, SameTurn))
                    continue;
                ZNetView? view = rider.GetComponent<ZNetView>();
                if (view != null && view.IsValid() && view.GetZDO().GetPrefab() == prefab)
                    return true;
            }
            return false;
        }

        public static void Say(Player? player, string text)
        {
            if (player != null)
                player.Message(MessageHud.MessageType.Center, text);
        }
    }
}
