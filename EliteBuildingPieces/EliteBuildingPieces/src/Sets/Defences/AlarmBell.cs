using EliteBuildingPieces.Sets.Castle;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// The alarm bell one works: rung with the use key, and by itself when something that hunts comes near
    /// (<see cref="BellWatch"/>). Only the ZDO's owner keeps watch, once every few seconds and not while the bell rests after an
    /// alarm. It writes when the bell was rung and for whom, and every peer that has the bell loaded swings and sounds it from
    /// that and tells its own player: whoever is at home, and nobody on the far side of the world.
    /// </summary>
    public sealed class AlarmBell : MonoBehaviour, Hoverable, Interactable
    {
        // Seconds between two looks round, of rest after an alarm, of ringing, and of ringing one must wait to ring it again.
        private const float Watch = 3f, Rest = 120f, Rings = 6f, Again = 2.5f;

        // Metres within which players are told (as far as the bell is heard), seconds from one side to the other, degrees it swings at first.
        private const float Told = 90f, Stroke = 0.85f, Swing = 32f;

        private const string RingRpc = "EBP_BellRing", Sound = "sfx_fader_bell";
        private static readonly int whenKey = "ebp_bell_when".GetStableHashCode(), alarmKey = "ebp_bell_alarm".GetStableHashCode(), whoKey = "ebp_bell_who".GetStableHashCode();

        private ZNetView view;
        private Transform bell;
        private uint looked = uint.MaxValue;
        private long heard;
        private float at;
        private int strokes;

        /// <summary>Makes a prefab an alarm bell.</summary>
        public static void Fit(GameObject piece)
        {
            CastleStone.Weight(0f, 0.6f, 0f)(piece);
            // Made to stand in the open: the rain does not wear it as it does the log it copies.
            piece.GetComponent<WearNTear>().m_noRoofWear = false;
            piece.AddComponent<AlarmBell>();
        }

        private void Awake()
        {
            enabled = false;
            bell = transform.Find(BellShape.Bell);
            view = GetComponent<ZNetView>();
            if (view == null || view.GetZDO() == null)
                return;
            view.Register(RingRpc, RPC_Ring);
            InvokeRepeating(nameof(Look), 0f, 0.2f);
            InvokeRepeating(nameof(KeepWatch), Random.Range(1f, Watch), Watch);
        }

        private void KeepWatch()
        {
            if (!view.IsOwner() || GameClock.Since(view.GetZDO().GetLong(alarmKey)) < Rest)
                return;
            Character hunter = BellWatch.Hunter(transform.position);
            if (hunter == null)
                return;
            view.GetZDO().Set(alarmKey, GameClock.Now);
            Ring(hunter.m_name);
        }

        // By the owner; who: the name of what comes, nothing when a player rings it.
        private void Ring(string who)
        {
            view.GetZDO().Set(whoKey, who);
            view.GetZDO().Set(whenKey, GameClock.Now);
        }

        private void RPC_Ring(long sender)
        {
            if (view.IsOwner() && GameClock.Since(view.GetZDO().GetLong(whenKey)) >= Again)
                Ring("");
        }

        // What the ZDO says now, whenever it changed. A ringing long past, seen for the first time, is not rung again.
        private void Look()
        {
            if (!view.IsValid() || looked == view.GetZDO().DataRevision)
                return;
            ZDO zdo = view.GetZDO();
            looked = zdo.DataRevision;
            long when = zdo.GetLong(whenKey);
            if (when != heard && GameClock.Since(when) < Rings)
                Toll(zdo.GetString(whoKey));
            heard = when;
        }

        private void Toll(string who)
        {
            (at, strokes, enabled) = (0f, 0, !ZNet.instance.IsDedicated());
            Player player = Player.m_localPlayer;
            if (player == null || Vector3.Distance(player.transform.position, transform.position) > Told)
                return;
            if (who.Length > 0)
                player.Message(MessageHud.MessageType.Center, Lang.Format("ebp_defences_bell_alarm", Localization.instance.Localize(who)));
            else
                player.Message(MessageHud.MessageType.TopLeft, Lang.Get("ebp_defences_bell_rung"));
        }

        // Swings to and fro, less and less, and strikes twice while it still swings hard: each stroke rings on for ten seconds.
        private void Update()
        {
            at += Time.deltaTime;
            float left = Mathf.Clamp01(1f - at / (Rings + 1.5f));
            bell.localRotation = Quaternion.Euler(Mathf.Sin(at / Stroke * Mathf.PI) * Swing * left, 0f, 0f);
            if (at < Rings && at >= (strokes * 4 + 0.5f) * Stroke)
            {
                strokes++;
                Strike();
            }
            enabled = left > 0f;
        }

        // The game's bell is a boss' and tolls for 14 s: a smaller one sounds higher, shorter and less loud.
        private void Strike()
        {
            GameObject sound = LocalCopy.Make(Sound, bell.position, 12f);
            if (sound == null || !sound.TryGetComponent(out ZSFX toll))
                return;
            (toll.m_minPitch, toll.m_maxPitch) = (1.42f, 1.48f);
            (toll.m_minVol, toll.m_maxVol) = (1f, 1f);
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || !view.IsValid())
                return false;
            if (!PrivateArea.CheckAccess(transform.position))
                return true;
            if (!view.HasOwner())
                view.ClaimOwnership();
            view.InvokeRPC(RingRpc);
            return true;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        public string GetHoverName() => Lang.Get("ebp_defences_bell");

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            bool mine = PrivateArea.CheckAccess(transform.position, 0f, false);
            return Localization.instance.Localize(GetHoverName() + (mine ? "\n[<color=yellow><b>$KEY_Use</b></color>] " + Lang.Get("ebp_defences_bell_ring") : "\n$piece_noaccess"));
        }
    }
}
