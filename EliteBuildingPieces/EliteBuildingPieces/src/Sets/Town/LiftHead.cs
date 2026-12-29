using System;
using System.Collections.Generic;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// A lift's upper stop. The lift under it goes up as far as the floor it stands on; using it sends that lift, as using the
    /// lift itself does. It keeps nothing: its drum shows how far the lift is up. Broken or taken down, it lets the lift down.
    /// </summary>
    public sealed class LiftHead : MonoBehaviour, Hoverable, Interactable
    {
        /// <summary>How high a lift goes at most, how little it has to, and how far off the shaft's middle the hoist may hang.</summary>
        private const float Highest = 12.1f, Lowest = 1f, Aside = 0.6f, DegreesPerMetre = 390f;

        private static readonly List<LiftHead> standing = new List<LiftHead>();

        /// <summary>Half the width of the lift it is made for; set on the prefab.</summary>
        public float m_half = LiftShape.Small;

        private Transform drum;
        private string title;

        /// <summary>Where the rope hangs from.</summary>
        public Vector3 Hoist => transform.TransformPoint(LiftHeadShape.Hoist(m_half));

        /// <summary>Makes a prefab a head for a lift of this size.</summary>
        public static Action<GameObject> Fit(float half) => piece =>
        {
            // Weighed over its posts: the beams stand out over the shaft, where nothing holds them.
            Castle.CastleStone.Weight(0f, 0.4f, 0.3f)(piece);
            piece.AddComponent<LiftHead>().m_half = half;
        };

        /// <summary>The head over a lift (the lowest, if there are several) and how high it lets the lift go; null without one.</summary>
        public static LiftHead Over(Lift lift, out float height)
        {
            LiftHead found = null;
            height = 0f;
            foreach (LiftHead head in standing)
            {
                Vector3 at = lift.transform.InverseTransformPoint(head.transform.TransformPoint(0f, 0f, -head.m_half));
                if (at.y < Lowest || at.y > Highest || at.x * at.x + at.z * at.z > Aside * Aside || (found != null && at.y >= height))
                    continue;
                (found, height) = (head, at.y);
            }
            return found;
        }

        private void Awake()
        {
            drum = transform.Find(LiftHeadShape.Drum);
            // Not the ghost in a builder's hands: it has no ZDO.
            if (!TryGetComponent(out ZNetView view) || !view.IsValid())
                return;
            standing.Add(this);
            title = GetComponent<Piece>().m_name;
            WearNTear wear = GetComponent<WearNTear>();
            wear.m_onDestroyed = (Action)Delegate.Combine(wear.m_onDestroyed, new Action(LetDown));
        }

        private void OnDestroy() => standing.Remove(this);

        private Lift Below()
        {
            foreach (Lift lift in Lift.Standing)
            {
                if (Over(lift, out _) == this)
                    return lift;
            }
            return null;
        }

        private void LetDown()
        {
            Lift lift = Below();
            if (lift != null)
                lift.Lower();
        }

        /// <summary>Shows the drum as it stands with the lift this far up.</summary>
        public void Turn(float height)
        {
            if (drum != null)
                drum.localRotation = Quaternion.Euler(height * DegreesPerMetre, 0f, 0f);
        }

        public string GetHoverName() => title;

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            Lift lift = Below();
            if (lift == null)
                return Localization.instance.Localize(GetHoverName()) + "\n" + Lang.Get("ebp_town_lift_none");
            if (!PrivateArea.CheckAccess(lift.transform.position, 0f, false))
                return Localization.instance.Localize(GetHoverName() + "\n$piece_noaccess");
            return Localization.instance.Localize(GetHoverName() + lift.Hint());
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold)
                return false;
            Lift lift = Below();
            if (lift != null)
                return lift.Pull(user);
            user.Message(MessageHud.MessageType.Center, Lang.Get("ebp_town_lift_none"));
            return false;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;
    }
}
