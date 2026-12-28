using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// One side's climbable rigging in the world (<see cref="KwRatWeb"/>), under a mast's ropes, made and gone with them (tied
    /// on again, a sea edit), only where something is drawn: E on it climbs (<see cref="KwRatClimber"/>), from the deck, from
    /// the water or a dock alongside, or from a platform it leads to (<see cref="KwMastClimb"/>). It has no collider: a box
    /// on it, on any layer the game's use ray meets, would stop arrows, shots, blows and the building ray too, so where the
    /// player aims is worked out against its plain shape (<see cref="KwRatlineHover"/>), and nothing of it is in anyone's
    /// way. Climbed only while its shrouds stand: gone with a mast shot down from under their heads.
    /// </summary>
    public sealed class KwRatlines : MonoBehaviour, Interactable, Hoverable
    {
        private const string Name = "ratline_climb";
        private const float Margin = 0.15f, Around = 30f, Clear = 0.35f;
        private static readonly List<KwRatlines> all = new List<KwRatlines>();
        private static readonly RaycastHit[] hits = new RaycastHit[16];

        private KwRigDamage? damage;

        /// <summary>Every climbable side on this screen.</summary>
        public static IReadOnlyList<KwRatlines> All => all;

        public KwRatWeb Web { get; private set; } = null!;

        /// <summary>What it is carried by: a launched ship, or on the dock the mast itself.</summary>
        public Transform Carrier { get; private set; } = null!;

        /// <summary>Its mast's index in a launched ship's blueprint (0 on the dock).</summary>
        public int Index { get; private set; }

        /// <summary>Where a climber stands on the platform it leads up to (the mast's kit axes); null with none.</summary>
        public Vector3? Floor { get; private set; }

        /// <summary>The mast's own radius, for a place at its foot.</summary>
        public float Mast { get; private set; }

        /// <summary>A mast's climbable sides, under its ropes just laid; nothing for a plain mast or where nothing is drawn.</summary>
        public static void Fit(Transform ropes, KwRigPlan plan, KwSailLayout m)
        {
            if (!KwShipBody.Drawn || plan.Webs.Count == 0)
                return;
            KwShipBody? body = ropes.GetComponentInParent<KwShipBody>();
            foreach (KwRatWeb web in plan.Webs)
            {
                GameObject made = new GameObject(Name) { layer = ropes.gameObject.layer };
                made.transform.SetParent(ropes, false);
                KwRatlines side = made.AddComponent<KwRatlines>();
                (side.Web, side.Mast) = (web, m.Radius);
                (side.Carrier, side.Index) = body != null ? (body.transform, Piece(body, ropes.parent)) : (ropes.parent, 0);
                side.Floor = web.Floor > 0f ? KwMastClimb.Stand(m.Mast, m.Tops, m.Square ? -1f : 1f, web.Floor, web.Side) : (Vector3?)null;
            }
            KwRatPose.Watch();
        }

        // The mast's index among the ship's pieces: the one standing where its fitting does.
        private static int Piece(KwShipBody body, Transform mast) => body.Blueprint == null ? -1
            : body.Blueprint.Pieces.FindIndex(p => p.Prefab == KwSailTool.Made && (p.Position - mast.localPosition).sqrMagnitude < 0.0025f);

        private void OnEnable() => all.Add(this);

        private void OnDisable() => all.Remove(this);

        /// <summary>The side of the same mast's rigging as it is now (its ropes may have been tied on again); null when it is gone.</summary>
        public static KwRatlines? Find(Transform carrier, int index, float side)
        {
            foreach (KwRatlines web in all)
            {
                if (web.Carrier == carrier && web.Index == index && web.Web.Side == side)
                    return web;
            }
            return null;
        }

        /// <summary>Whether its shrouds stand: their mast has not broken under their heads.</summary>
        public bool Standing
        {
            get
            {
                if (damage == null && !Carrier.TryGetComponent(out damage))
                    return true;
                KwRigMark? fall = damage!.Condition?.FallOf(Index);
                return fall == null || fall.Value.A - KwRigPieceRead.Under > Web.Head + 0.05f;
            }
        }

        public Vector3 World(Vector3 kit) => transform.TransformPoint(KwMesh.ToUnity(kit));

        public Vector3 Way(Vector3 kit) => transform.TransformDirection(KwMesh.ToUnity(kit));

        public Vector3 Kit(Vector3 world) => KwMesh.ToKit(transform.InverseTransformPoint(world));

        /// <summary>How a climber at a height is turned: facing the web, upright along it.</summary>
        public Quaternion Facing => Quaternion.LookRotation(Way(-Web.Out), Way(Web.Up));

        /// <summary>
        /// The climbable side the player aims at within the game's use reach, nothing solid standing before it; null for none.
        /// </summary>
        public static KwRatlines? Aimed(Player me)
        {
            Transform eye = GameCamera.instance.transform;
            foreach (KwRatlines web in all)
            {
                if ((web.transform.position - me.transform.position).sqrMagnitude < Around * Around && web.Met(me, eye) && web.Standing)
                    return web;
            }
            return null;
        }

        private bool Met(Player me, Transform eye)
        {
            Vector3 from = Kit(eye.position), way = KwMesh.ToKit(transform.InverseTransformDirection(eye.forward));
            float? along = Web.Met(from, way, Margin);
            return along != null && Vector3.Distance(me.m_eye.position, eye.position + eye.forward * along.Value) < me.m_maxInteractDistance
                && !Blocked(me, eye, along.Value - Clear);
        }

        // Something other than the player before a point that far along the camera's ray.
        private static bool Blocked(Player me, Transform eye, float along)
        {
            int count = Physics.RaycastNonAlloc(eye.position, eye.forward, hits, Mathf.Max(0f, along), me.m_interactMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Rigidbody? body = hits[i].collider.attachedRigidbody;
                if (body == null || body.gameObject != me.gameObject)
                    return true;
            }
            return false;
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || !(user is Player me) || me != Player.m_localPlayer)
                return false;
            if (KwRatClimber.Mine != null)
                KwRatClimber.Mine.StepOff();
            else
                KwRatClimber.Begin(me, this, Web.HeightOf(Kit(me.transform.position)));
            return false;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        public string GetHoverText() => Localization.instance.Localize("Rigging\n" + (KwRatClimber.Mine?.Words ?? "[<color=yellow><b>$KEY_Use</b></color>] Climb the rigging"));

        public string GetHoverName() => "Rigging";

        public float GetHoverOffset() => 0f;
    }
}
