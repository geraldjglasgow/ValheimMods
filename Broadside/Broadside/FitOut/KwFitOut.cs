using System.Collections.Generic;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// On every launched ship, every peer: its fit-out still to place (<see cref="KwFitOutStore"/>) and who is placing it. One
    /// player places at a time: his game asks the ship's owner for the turn (<see cref="ClaimCall"/>), who writes his session
    /// and until when it is his (<see cref="ByKey"/>, <see cref="TillKey"/>, network time) into the ship's ZDO; as he places,
    /// his game tells the owner which pieces are done (<see cref="DoneCall"/>, which also lengthens his turn), and gives the
    /// turn back at the end (<see cref="FreeCall"/>). A turn left by a player who logs off or walks away runs out by itself
    /// (<see cref="Turn"/>), and the rest is any crewmate's to place, at once or another day: it is all in the ZDO, so it goes
    /// with the ship whoever owns it. Only the owner writes; a call from anyone but the one whose turn it is does nothing.
    /// </summary>
    public sealed class KwFitOut : MonoBehaviour
    {
        public const string ByKey = "bs_fitout_by", TillKey = "bs_fitout_till";
        public const string ClaimCall = "BS_FitOut_Claim", DoneCall = "BS_FitOut_Done", FreeCall = "BS_FitOut_Free", ForgetCall = "BS_FitOut_Forget";
        private const double Turn = 20.0;
        private static readonly int ByHash = ByKey.GetStableHashCode(), TillHash = TillKey.GetStableHashCode();

        private ZNetView? view;
        private string text = "", marked = "";
        private List<KwBpPiece> pieces = new List<KwBpPiece>();
        private KwFitOutMarks marks = new KwFitOutMarks();

        public ZDO? Zdo => view != null && view.IsValid() ? view.GetZDO() : null;

        /// <summary>Whether some of the ship's fit-out is still to place.</summary>
        public bool Pending => Zdo is ZDO zdo && zdo.GetString(KwFitOutStore.Hash).Length > 0;

        /// <summary>Whether this game has the turn to place it, as the ship's ZDO has it.</summary>
        public bool Mine => Zdo is ZDO zdo && zdo.GetLong(ByHash) == ZDOMan.GetSessionID() && zdo.GetLong(TillHash) > Now;

        /// <summary>Whether another player is placing it now.</summary>
        public bool Taken => Zdo is ZDO zdo && zdo.GetLong(ByHash) != 0L && zdo.GetLong(ByHash) != ZDOMan.GetSessionID() && zdo.GetLong(TillHash) > Now;

        private static long Now => ZNet.instance != null ? (long)(ZNet.instance.GetTimeSeconds() * 1000.0) : 0L;

        private void Awake()
        {
            view = GetComponent<ZNetView>();
            if (view == null || !view.IsValid())
                return;
            view.Register(ClaimCall, sender => Owner("turn", zdo => Claimed(zdo, sender)));
            view.Register<ZPackage>(DoneCall, (sender, package) => Owner("placed", zdo => Placed(zdo, sender, package)));
            view.Register(FreeCall, sender => Owner("turn", zdo => Freed(zdo, sender)));
            view.Register(ForgetCall, sender => Owner("forgotten", zdo => Forgotten(zdo, sender)));
        }

        // A call's work, on the ship's owner only.
        private void Owner(string what, System.Action<ZDO> work) => Guard.Run("Broadside fit-out " + what, () =>
        {
            if (Zdo is ZDO zdo && zdo.IsOwner())
                work(zdo);
        });

        /// <summary>The pieces still to place, each with its number in the fit-out.</summary>
        public List<(int Index, KwBpPiece Piece)> Left()
        {
            Look();
            List<(int, KwBpPiece)> left = new List<(int, KwBpPiece)>();
            for (int i = 0; i < pieces.Count; i++)
            {
                if (!marks.Has(i))
                    left.Add((i, pieces[i]));
            }
            return left;
        }

        // The ZDO's texts read again when they changed (the packed one only then unpacked).
        private void Look()
        {
            ZDO? zdo = Zdo;
            string now = zdo?.GetString(KwFitOutStore.Hash) ?? "", done = zdo?.GetString(KwFitOutStore.DoneHash) ?? "";
            if (now != text)
                (text, pieces) = (now, now.Length > 0 ? KwFitOutStore.Unpack(now) : new List<KwBpPiece>());
            if (done != marked)
                (marked, marks) = (done, KwFitOutMarks.Read(done));
        }

        /// <summary>Asks the ship's owner for the turn to place it.</summary>
        public void Claim() => view!.InvokeRPC(ClaimCall);

        /// <summary>Tells the ship's owner which pieces are done (placed, or already standing there).</summary>
        public void Done(List<int> indices)
        {
            if (indices.Count == 0 || view == null || !view.IsValid())
                return;
            ZPackage package = new ZPackage();
            package.Write(indices.Count);
            foreach (int index in indices)
                package.Write(index);
            view.InvokeRPC(DoneCall, package);
        }

        public void Free()
        {
            if (view != null && view.IsValid())
                view.InvokeRPC(FreeCall);
        }

        /// <summary>Asks the ship's owner to forget what is left of the fit-out.</summary>
        public void Forget() => view!.InvokeRPC(ForgetCall);

        private void Claimed(ZDO zdo, long sender)
        {
            if (Blocked(zdo, sender) || zdo.GetString(KwFitOutStore.Hash).Length == 0)
                return;
            zdo.Set(ByHash, sender);
            zdo.Set(TillHash, Now + (long)(Turn * 1000.0));
        }

        // Another player's turn that has not run out.
        private static bool Blocked(ZDO zdo, long sender) => zdo.GetLong(ByHash) != 0L && zdo.GetLong(ByHash) != sender && zdo.GetLong(TillHash) > Now;

        private void Placed(ZDO zdo, long sender, ZPackage package)
        {
            if (zdo.GetLong(ByHash) != sender)
                return;
            Look();
            int count = Mathf.Clamp(package.ReadInt(), 0, KwBpFile.MostFitOut);
            for (int i = 0; i < count && package.Size() - package.GetPos() >= sizeof(int); i++)
                marks.Add(package.ReadInt(), pieces.Count);
            if (marks.Count >= pieces.Count)
            {
                KwFitOutStore.Clear(zdo);
                return;
            }
            zdo.Set(KwFitOutStore.DoneHash, marked = marks.ToString());
            zdo.Set(TillHash, Now + (long)(Turn * 1000.0));
        }

        private void Freed(ZDO zdo, long sender)
        {
            if (zdo.GetLong(ByHash) == sender)
                zdo.Set(ByHash, 0L);
        }

        private void Forgotten(ZDO zdo, long sender)
        {
            if (!Blocked(zdo, sender))
                KwFitOutStore.Clear(zdo);
        }
    }
}
