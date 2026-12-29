using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// A candlestick or a book that works a door from afar: any of the game's, a hidden one, a portcullis. Pulling it uses that
    /// door's own Door as if the player stood at it, so its ward, key, owner and state count as they do there. The lever's ZDO
    /// keeps where the door is, seen from the lever, and not the door's id: the game numbers every object anew when it loads a
    /// world. A door that is gone leaves the link in place, so one built again on the same spot works again. Linking is
    /// <see cref="LeverLink"/>, who is told what it is <see cref="LeverAccess"/>.
    /// </summary>
    public sealed class SecretLever : MonoBehaviour, Hoverable, Interactable
    {
        private const string PullRpc = "EBP_LeverPull", LinkRpc = "EBP_LeverLink", Creak = "sfx_build_hammer_metal";
        private const float Down = 0.25f, Held = 0.6f, Up = 1.3f, LookEvery = 0.5f;
        private static readonly int doorKey = "ebp_lever_door".GetStableHashCode(), pullsKey = "ebp_lever_pulls".GetStableHashCode();

        /// <summary>The key of the name of what it looks like: what the piece itself is called once it is built.</summary>
        public string m_plain = "";

        /// <summary>How far its handle turns about x when pulled, and moves.</summary>
        public float m_turn;
        public Vector3 m_slide;

        private ZNetView view;
        private Transform handle;
        private Vector3 rest;
        private uint looked = uint.MaxValue;
        private int pulls;
        private bool known;
        private float at, foundAt = float.MinValue;
        private Door found;

        /// <summary>Makes a prefab a lever that looks like something else.</summary>
        public static void Fit(GameObject piece, string plain, float turn, Vector3 slide)
        {
            SecretLever lever = piece.AddComponent<SecretLever>();
            (lever.m_plain, lever.m_turn, lever.m_slide) = (plain, turn, slide);
        }

        public Piece Piece { get; private set; }

        private void Awake()
        {
            enabled = false;
            handle = transform.Find(LeverShapes.Handle);
            rest = handle.localPosition;
            Piece = GetComponent<Piece>();
            view = GetComponent<ZNetView>();
            if (view == null || view.GetZDO() == null)
                return;
            // Repairing it says the piece's name.
            Piece.m_name = Lang.Token(m_plain);
            view.Register(PullRpc, RPC_Pull);
            view.Register<Vector3>(LinkRpc, RPC_Link);
            InvokeRepeating(nameof(Look), 0f, 0.2f);
        }

        private void RPC_Pull(long sender)
        {
            if (view.IsOwner())
                view.GetZDO().Set(pullsKey, view.GetZDO().GetInt(pullsKey) + 1);
        }

        private void RPC_Link(long sender, Vector3 place)
        {
            if (view.IsOwner())
                view.GetZDO().Set(doorKey, place);
        }

        // Pulled since the last look: every peer moves its handle. Pulls from before this peer knew the lever are past.
        private void Look()
        {
            if (!view.IsValid() || looked == view.GetZDO().DataRevision)
                return;
            looked = view.GetZDO().DataRevision;
            foundAt = float.MinValue;
            int now = view.GetZDO().GetInt(pullsKey);
            if (known && now != pulls)
            {
                (at, enabled) = (0f, true);
                CastleSound.Play(Creak, transform.position);
            }
            (pulls, known) = (now, true);
        }

        private void Update()
        {
            at += Time.deltaTime;
            float pulled = at < Down ? at / Down : at < Held ? 1f : 1f - (at - Held) / (Up - Held);
            pulled = Mathf.SmoothStep(0f, 1f, pulled);
            handle.localRotation = Quaternion.Euler(m_turn * pulled, 0f, 0f);
            handle.localPosition = rest + m_slide * pulled;
            enabled = at < Up;
        }

        /// <summary>The door it works, looked for again now and then; null when it has none or the door is gone.</summary>
        private Door Works(out bool linked)
        {
            linked = view.GetZDO().GetVec3(doorKey, out Vector3 place);
            if (linked && (found == null || Time.time - foundAt > LookEvery))
                (found, foundAt) = (LeverDoors.At(transform.TransformPoint(place)), Time.time);
            return linked ? found : null;
        }

        /// <summary>Links it to a door: written by the lever's owner.</summary>
        public void Link(Door door) => Ask(LinkRpc, transform.InverseTransformPoint(door.transform.position));

        private void Ask(string rpc, params object[] what)
        {
            if (!view.HasOwner())
                view.ClaimOwnership();
            view.InvokeRPC(rpc, what);
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || !view.IsValid() || !LeverAccess.Opens(this))
                return false;
            if (LeverLink.Waits(this))
            {
                LeverLink.Stop();
                user.Message(MessageHud.MessageType.Center, Lang.Get("ebp_defences_lever_stopped"));
                return false;
            }
            Door door = Works(out _);
            if (LeverAccess.Knows(this) && (alt || door == null))
            {
                LeverLink.Begin(this, user);
                return true;
            }
            if (door == null)
                return false;
            LeverLink.Stop();
            Ask(PullRpc);
            door.Interact(user, false, false);
            return true;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        public string GetHoverName() => view.IsValid() && LeverAccess.Knows(this) ? Lang.Get(m_plain) : "";

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            if (!view.IsValid() || !LeverAccess.Knows(this))
                return "";
            Door door = Works(out bool linked);
            string text = Lang.Get(m_plain), use = "\n[<color=yellow><b>$KEY_Use</b></color>] ";
            if (LeverLink.Waits(this))
                text += "\n" + Lang.Format("ebp_defences_lever_now", LeverLink.Reach) + use + Lang.Get("ebp_defences_lever_stop");
            else if (door != null)
                text += use + Lang.Format("ebp_defences_lever_pull", door.m_name) + "\n[<color=yellow><b>$KEY_AltPlace + $KEY_Use</b></color>] " + Lang.Get("ebp_defences_lever_other");
            else
                text += (linked ? "\n" + Lang.Get("ebp_defences_lever_gone") : "") + use + Lang.Get("ebp_defences_lever_choose");
            return Localization.instance.Localize(text);
        }
    }
}
