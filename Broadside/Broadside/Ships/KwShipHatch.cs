using System.Collections.Generic;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A hatch on a launched ship: a working copy of the blueprint's hatch (its coaming and its leaves, the leaves' boxes
    /// to walk on while shut). It has no ZDO of its own: whether it is open lives in the ship's, under the hatch's number
    /// on the ship (<c>kw_hatch3_open</c>), flipped by the ship's owner on a call named for it (<c>KW_Hatch3_Toggle</c>),
    /// and every peer swings the leaves toward it, as a placed hatch does (<see cref="KwHatchCover"/>). The deck under it
    /// is cut open in the ship's look and its colliders (<see cref="KwShipDeckHoles"/>). It wears its blueprint's tier
    /// (<see cref="KwFittedLooks"/>), and one of a tier past the Meadows is tagged for the shot router with its piece, so a
    /// shot through it spends what that tier's wood asks (<see cref="KwShipHitTakers"/>).
    /// </summary>
    public sealed class KwShipHatch : MonoBehaviour, Interactable, Hoverable
    {
        private const float SwingPerSecond = 2f, OpenAngle = 110f;
        private static readonly List<KwShipHatch> all = new List<KwShipHatch>();

        private ZNetView? ship;
        private int key;
        private string call = "";
        private Transform? leaf0, leaf1;
        private bool doors;
        private const float Look = 0.1f;
        private float stage, next;
        private string title = "Hatch", perk = "";

        public bool IsOpen => ship != null && ship.IsValid() && ship.GetZDO().GetBool(key);

        /// <summary>
        /// Makes a working hatch of a ship's copy of a hatch piece, numbered among the ship's numbered fittings; the piece's
        /// place in the blueprint, which a tag keeps for the shots.
        /// </summary>
        public static void Make(Transform made, KwBpPiece piece, int place, ZNetView ship, int index)
        {
            KwShipHatch hatch = made.gameObject.AddComponent<KwShipHatch>();
            KwHatchCover? kind = ZNetScene.instance.GetPrefab(piece.Prefab)?.GetComponent<KwHatchCover>();
            hatch.Wear(piece, place);
            hatch.ship = ship;
            hatch.doors = kind != null && kind.Doors;
            hatch.key = ("kw_hatch" + index + "_open").GetStableHashCode();
            hatch.call = "KW_Hatch" + index + "_Toggle";
            hatch.leaf0 = made.Find("leaf0");
            hatch.leaf1 = made.Find("leaf1");
            ship.Register(hatch.call, sender => Guard.Run("Broadside ship hatch", hatch.Flip));
            hatch.stage = hatch.IsOpen ? 1f : 0f;
            hatch.Pose();
            all.Add(hatch);
        }

        // Its tier's look and words, and its tag for the shots; one that saves no tier is as it always was.
        private void Wear(KwBpPiece piece, int place)
        {
            KwBiomeTier? tier = KwFitted.Saved(piece.Data);
            KwFittedLooks.Dress(transform, piece.Prefab, tier);
            (title, perk) = (KwFitted.Title("Hatch", tier), KwFitted.Perk(piece.Prefab, tier));
            if (KwFitted.Rank(tier) > 0)
                KwShipHitRouter.Tag(gameObject, KwShipHitRouter.Fitting, place);
        }

        /// <summary>The nearest ship hatch within range of a point, or null.</summary>
        public static KwShipHatch? Nearest(Vector3 point, float range)
        {
            KwShipHatch? best = null;
            float bestSq = range * range;
            foreach (KwShipHatch hatch in all)
            {
                float sq = hatch != null ? (hatch.transform.position - point).sqrMagnitude : float.MaxValue;
                if (sq < bestSq)
                    (best, bestSq) = (hatch, sq);
            }
            return best;
        }

        private void OnDestroy()
        {
            all.Remove(this);
            if (ship != null && call.Length > 0)
                ship.Unregister(call);
        }

        // At rest the ship's ZDO is looked at ten times a second, as its openings' states are.
        private void Update()
        {
            if (Time.time < next)
                return;
            float target = IsOpen ? 1f : 0f;
            if (Mathf.Approximately(stage, target))
            {
                next = Time.time + Look;
                return;
            }
            stage = Mathf.MoveTowards(stage, target, SwingPerSecond * Time.deltaTime);
            Pose();
        }

        // As a placed hatch: one leaf lifts its fore edge about its aft hinge; two doors lift their middle edges.
        private void Pose()
        {
            float angle = Mathf.SmoothStep(0f, OpenAngle, stage);
            if (leaf0 != null)
                leaf0.localRotation = doors ? Quaternion.Euler(0f, 0f, angle) : Quaternion.Euler(-angle, 0f, 0f);
            if (leaf1 != null)
                leaf1.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }

        // On the ship's owner: open becomes shut and shut open.
        private void Flip()
        {
            if (ship != null && ship.IsValid() && ship.IsOwner())
                ship.GetZDO().Set(key, !IsOpen);
        }

        /// <summary>Asks for the hatch to open, if it is shut (a player climbing up to it).</summary>
        public void OpenUp()
        {
            if (!IsOpen && ship != null && ship.IsValid())
                ship.InvokeRPC(call);
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || ship == null || !ship.IsValid())
                return false;
            ship.InvokeRPC(call);
            return true;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        public string GetHoverText() =>
            Localization.instance.Localize($"{title}\n[<color=yellow><b>$KEY_Use</b></color>] {(IsOpen ? "Shut" : "Open")}{perk}");

        public string GetHoverName() => "Hatch";

        public float GetHoverOffset() => 0f;
    }
}
