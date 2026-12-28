using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// An anchor windlass on a launched ship (a drawn copy of the blueprint's piece, <see cref="KwAnchor"/>): E at it drops
    /// or weighs the ship's anchor (<see cref="KwShipAnchor"/>), with a word on the screen, and its hover says which. The
    /// first windlass shows the anchor and its cable, led as the blueprint's pieces lead it (<see cref="KwAnchorPlan"/>,
    /// the same as on the dock): weighed, the anchor hangs over the side at the fairlead, the cable from the drum along the
    /// deck through the fairlead and down to its ring; dropped, it lies tipped over on the sea floor where it was let go,
    /// the cable from the fairlead down to it. With no clear place found the lead is the one straight out abeam to the
    /// nearest side, drawn the same; only with no lead at all (no hull round it) is the anchor stowed on the deck while
    /// weighed, the cable run over the side abeam of it when it is down. It wears its blueprint's tier
    /// (<see cref="KwFittedLooks"/>). Weighed, the anchor and the cable lie in the windlass's own frame and it does nothing but
    /// look at the ship's state ten times a second; with the anchor down they are laid again each frame the ship moved. Only
    /// drawn: a dedicated server makes none (<see cref="KwShipBody.Drawn"/>); the anchor itself is the ship's.
    /// </summary>
    public sealed class KwShipWindlass : MonoBehaviour, Interactable, Hoverable
    {
        private const float Tipped = 80f, Look = 0.1f;

        private KwShipAnchor? anchor;
        private KwAnchorLead? lead;
        private Transform? model;
        private LineRenderer? cable;
        private List<Vector3>? weighed, dropped;
        private string title = "Anchor windlass", perk = "";

        // The state as last looked at, and how the anchor and cable were last laid while it is down.
        private bool down, laid;
        private float next;
        private Vector3 at, lastAt, lastPlace;
        private Quaternion lastTurn;

        /// <summary>Makes a ship's copy of a windlass work; the one that shows (given its lead) keeps its anchor and gets the cable.</summary>
        public static void Make(Transform made, KwBpPiece piece, KwShipAnchor anchor, KwAnchorLead? lead)
        {
            KwShipWindlass windlass = made.gameObject.AddComponent<KwShipWindlass>();
            windlass.anchor = anchor;
            windlass.Wear(piece, lead != null);
            BoxCollider box = made.gameObject.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 0.44f, 0f);
            box.size = new Vector3(1.3f, 0.88f, 0.7f);
            KwHoverForward.OnColliders(made);
            Transform? stowed = made.Find(KwAnchor.AnchorName);
            if (lead == null)
            {
                if (stowed != null)
                    stowed.gameObject.SetActive(false);
                return;
            }
            (windlass.lead, windlass.model, windlass.cable) = (lead, stowed, KwAnchorLook.Cable(made));
            if (!lead.Found)
                return;
            KwAnchorLook.Fairlead(made, lead);
            (windlass.weighed, windlass.dropped) = (lead.Cable(true), lead.Cable(false));
        }

        // Its tier's look and words; what its tier is worth is said by the one whose cable holds the ship.
        private void Wear(KwBpPiece piece, bool holds)
        {
            KwBiomeTier? tier = KwFitted.Saved(piece.Data);
            KwFittedLooks.Dress(transform, piece.Prefab, tier);
            (title, perk) = (KwFitted.Title("Anchor windlass", tier), holds ? KwFitted.Perk(piece.Prefab, tier) : "");
        }

        // The anchor where the ship's state puts it, and the cable to it.
        private void LateUpdate()
        {
            if (anchor == null || lead == null || model == null || cable == null)
                return;
            if (Time.time >= next)
                Read();
            if (down)
                Follow();
        }

        // The ship's state looked at; the anchor weighed (or the ship just built) laid at rest once.
        private void Read()
        {
            next = Time.time + Look;
            bool now = anchor!.Down;
            if (now)
                at = anchor.At;
            if (laid && now == down)
                return;
            (down, laid, lastTurn) = (now, true, default);
            if (!down)
                Weighed();
        }

        // Weighed: hanging at its fairlead's ring, the cable along the deck to it; with no lead stowed on the deck, no cable.
        private void Weighed()
        {
            cable!.enabled = lead!.Found;
            if (!lead.Found)
            {
                KwAnchorLook.Stow(model!);
                return;
            }
            KwAnchorLook.Hang(model!, lead);
            KwAnchorLook.Rest(cable, weighed!);
        }

        // Down: the anchor where it was let go and the cable to it, laid again when the ship has moved since the last frame.
        private void Follow()
        {
            transform.GetPositionAndRotation(out Vector3 place, out Quaternion turn);
            if (place == lastPlace && turn.Equals(lastTurn) && at == lastAt)
                return;
            (lastPlace, lastTurn, lastAt) = (place, turn, at);
            Floor();
            if (lead!.Found)
                KwAnchorLook.Set(cable!, transform, dropped!, model!.position);
            else
                Unled();
        }

        // Down with no lead: the cable from the drum over the side abeam of it to the anchor.
        private void Unled()
        {
            cable!.enabled = cable.useWorldSpace = true;
            cable.positionCount = 3;
            cable.SetPosition(0, transform.TransformPoint(KwMesh.ToUnity(KwAnchorRoute.DrumTop)));
            cable.SetPosition(1, anchor!.transform.TransformPoint(anchor.Hawse));
            cable.SetPosition(2, model!.position);
        }

        // The anchor tipped over on the sea floor where it was let go.
        private void Floor() =>
            model!.SetPositionAndRotation(at + Vector3.up * 0.1f, Quaternion.Euler(0f, anchor!.transform.eulerAngles.y, Tipped));

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || anchor == null)
                return false;
            bool down = anchor.Down;
            anchor.Ask();
            user.Message(MessageHud.MessageType.Center, down ? "You weigh the anchor" : "You let go the anchor");
            return true;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        public string GetHoverText()
        {
            bool down = anchor != null && anchor.Down;
            string kept = lead != null && !lead.Found ? $"\nIts anchor is kept on the deck: {lead.Why}" : "";
            return Localization.instance.Localize(
                $"{title}{(down ? " (at anchor)" : "")}\n[<color=yellow><b>$KEY_Use</b></color>] {(down ? "Weigh anchor" : "Drop anchor")}{kept}{perk}");
        }

        public string GetHoverName() => "Anchor windlass";

        public float GetHoverOffset() => 0f;
    }
}
