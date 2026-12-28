using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A sea chest that locks to a crew, on every peer (added to the prefabs whose def <see cref="KwCrateDef.Locks"/>). The
    /// crew's list is in the chest's ZDO (<see cref="CrewHash"/>, <see cref="KwCrewList"/>), so every game, a dedicated server
    /// and a player joining later agree, and it goes with the chest wherever it is carried. Its builder, or an admin, locks
    /// and unlocks it with the game's alternate use (<see cref="Turn"/>): his game gathers the crew
    /// (<see cref="KwCrewGather"/>) and asks the chest's owner (<see cref="LockRpc"/>), who writes it. Whoever is not on it is
    /// refused by the game's own access check (<see cref="KwCrewPatches"/>) on his game and again by the chest's owner; a
    /// chest never locked is as open as any. The list is read again only when the ZDO has changed.
    /// </summary>
    public sealed class KwCrewLock : MonoBehaviour
    {
        /// <summary>RPC on the chest's view, to its owner: locked to this crew (<see cref="KwCrewList"/>), or "" for unlocked.</summary>
        public const string LockRpc = "BS_Chest_Lock";
        public static readonly int CrewHash = "bs_chest_crew".GetStableHashCode();

        private const int Named = 4;
        private const float Again = 1f;
        private static readonly KwCrewList Nobody = new KwCrewList();

        /// <summary>How many are loaded here: 0 lets the patches leave at once.</summary>
        public static int Loaded { get; private set; }

        private ZNetView? view;
        private Piece? piece;
        private KwCrewList crew = Nobody;
        private string text = "", hover = "";
        private (string Text, bool Mine, bool Barred, string Use) shown;
        private uint seen = uint.MaxValue;
        private float asked = -99f;
        private bool mine, counted;

        private void Awake()
        {
            (view, piece) = (GetComponent<ZNetView>(), GetComponent<Piece>());
            if (view == null || view.GetZDO() == null)
                return;
            (Loaded, counted) = (Loaded + 1, true);
            view.Register<string>(LockRpc, (sender, list) => Guard.Run("Broadside chest lock", () => Write(list)));
        }

        private void OnDestroy()
        {
            if (counted)
                Loaded--;
        }

        /// <summary>Who it is locked to now; empty when it is not locked.</summary>
        public KwCrewList Crew
        {
            get
            {
                ZDO? zdo = view != null ? view.GetZDO() : null;
                if (zdo == null || zdo.DataRevision == seen)
                    return crew;
                seen = zdo.DataRevision;
                string now = zdo.GetString(CrewHash);
                if (now != text)
                    (text, crew) = (now, now.Length > 0 ? KwCrewList.Read(now) : Nobody);
                return crew;
            }
        }

        public bool Allows(long player) => Crew.Empty || Crew.Has(player);

        /// <summary>Whether the local player may lock, unlock or remove it: its builder or an admin (looked at once a second).</summary>
        public bool Mine()
        {
            if (Time.time < asked + Again || Player.m_localPlayer == null)
                return mine && Player.m_localPlayer != null;
            asked = Time.time;
            long builder = Builder;
            return mine = builder == Player.m_localPlayer.GetPlayerID() || ZNet.instance != null && ZNet.instance.LocalPlayerIsAdminOrHost();
        }

        private long Builder => piece != null ? piece.GetCreator() : 0L;

        /// <summary>The builder's (or an admin's) alternate use: locked to the crew there is now, or unlocked.</summary>
        public void Turn(Player player, Container box)
        {
            if (box.IsInUse() || view!.GetZDO().GetInt(ZDOVars.s_inUse) == 1)
            {
                player.Message(MessageHud.MessageType.Center, KwCraneText.InUse);
                return;
            }
            KwCrewList now = Crew.Empty ? KwCrewGather.For(this, Builder, player) : Nobody;
            if (!view!.HasOwner())
                view.ClaimOwnership();
            view.InvokeRPC(LockRpc, now.Write());
            player.Message(MessageHud.MessageType.Center, now.Empty ? "Unlocked" : "Locked to the crew: " + now.Names(Named));
        }

        // On the owner: the list as it reads here, never anything else a game sent.
        private void Write(string list)
        {
            if (view != null && view.IsValid() && view.IsOwner())
                view.GetZDO().Set(CrewHash, KwCrewList.Read(list).Write());
        }

        /// <summary>
        /// The chest's hover: the game's own, or its "no access" words for someone not of the crew; who it is locked to; and
        /// for whoever may, the key that locks or unlocks it. Made again only when any of that changes.
        /// </summary>
        public string Hover(string game, Container box, bool keyed)
        {
            KwCrewList now = Crew;
            bool his = keyed && Mine(), barred = Player.m_localPlayer != null && !Allows(Player.m_localPlayer.GetPlayerID());
            (string, bool, bool, string) state = (text, his, barred, KwArmWords.AltUse);
            if (state != shown)
            {
                shown = state;
                string who = now.Empty ? "" : "\n<color=#888888>Locked to the crew: " + now.Names(Named) + "</color>";
                string key = his ? "\n" + state.Item4 + (now.Empty ? " Lock to the crew" : " Unlock") : "";
                hover = Localization.instance.Localize((barred ? box.m_name + "\n$piece_noaccess" : "") + who + key);
            }
            return barred ? hover : hover.Length > 0 ? game + hover : game;
        }
    }
}
