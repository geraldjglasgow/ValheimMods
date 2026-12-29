using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// A winch that works the nearest portcullis within reach. Using it uses that gate's own door, so the gate's ward, its
    /// owner and its state are handled exactly as if the player had used the gate. It keeps nothing itself: every player
    /// sees its drum turned as far as the gate is raised, whoever used it and whenever they came by.
    /// </summary>
    public sealed class GateWinch : MonoBehaviour, Hoverable, Interactable
    {
        private const float Reach = 10f, DegreesPerMetre = 380f;

        private static readonly List<GateWinch> standing = new List<GateWinch>();

        private readonly List<MeshRenderer> fittings = new List<MeshRenderer>();
        private Transform drum;

        /// <summary>Makes a prefab a winch.</summary>
        public static void Fit(GameObject winch)
        {
            CastleStone.Weight(0f, 0.4f, 0f)(winch);
            winch.AddComponent<GateWinch>();
        }

        /// <summary>Fills the list with the winches that work this gate: those it is the nearest one to.</summary>
        public static void On(Portcullis gate, List<GateWinch> found)
        {
            found.Clear();
            foreach (GateWinch winch in standing)
            {
                if (winch.Gate() == gate)
                    found.Add(winch);
            }
        }

        private void Awake()
        {
            drum = transform.Find(CastleWinch.Drum);
            foreach (MeshRenderer part in GetComponentsInChildren<MeshRenderer>(true))
            {
                // Not those it shows when worn, which keep their rust.
                if (part.name == Swatches.Iron.Look.Material && part.transform.parent.name != PieceModel.WornName)
                    fittings.Add(part);
            }
            // Not the ghost in a builder's hands: it has no ZDO.
            if (TryGetComponent(out ZNetView view) && view.GetZDO() != null)
                standing.Add(this);
        }

        // A winch built or loaded beside a gate that is there already.
        private void Start()
        {
            Portcullis gate = standing.Contains(this) ? Gate() : null;
            if (gate != null)
                gate.Meet(this);
        }

        private void OnDestroy() => standing.Remove(this);

        private Portcullis Gate() => Portcullis.Nearest(transform.position, Reach);

        /// <summary>Its bands and cranks are of the metal of the grate it works: iron, as it was made, for the iron one.</summary>
        public void Match(Material metal)
        {
            foreach (MeshRenderer part in fittings)
            {
                if (metal != null && part != null)
                    part.sharedMaterial = metal;
            }
        }

        /// <summary>Shows the drum as it stands with the grate this far up.</summary>
        public void Turn(float lift)
        {
            if (drum != null)
                drum.localRotation = Quaternion.Euler(lift * DegreesPerMetre, 0f, 0f);
        }

        public string GetHoverName() => Lang.Get("ebp_castle_winch");

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            Portcullis gate = Gate();
            if (gate == null)
                return GetHoverName() + "\n" + Lang.Format("ebp_castle_winch_none", Reach);
            if (!PrivateArea.CheckAccess(transform.position, 0f, false) || !PrivateArea.CheckAccess(gate.transform.position, 0f, false))
                return Localization.instance.Localize(GetHoverName() + "\n$piece_noaccess");
            string use = Lang.Get(gate.Raised ? "ebp_castle_winch_drop" : "ebp_castle_winch_raise");
            return Localization.instance.Localize(GetHoverName() + "\n[<color=yellow><b>$KEY_Use</b></color>] " + use);
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold)
                return false;
            Portcullis gate = Gate();
            if (gate == null)
            {
                user.Message(MessageHud.MessageType.Center, Lang.Format("ebp_castle_winch_none", Reach));
                return false;
            }
            return !PrivateArea.CheckAccess(transform.position) || gate.Door.Interact(user, false, alt);
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;
    }
}
