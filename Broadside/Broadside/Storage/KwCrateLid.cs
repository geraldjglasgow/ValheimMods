using BundlePrefabs;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A storage crate's lid, and the cargo crate's, on every peer: open while someone has the crate open, from the Container
    /// on its owner and the game's own in-use value in the ZDO elsewhere (the owner writes it), eased over 0.4 s about its
    /// hinge as far as its model allows (<see cref="Angle"/>); settled, it does nothing. Sends nothing. A placement ghost (no
    /// ZDO), a dedicated server or a model without a lid leaves it shut.
    /// </summary>
    public sealed class KwCrateLid : MonoBehaviour
    {
        public const string LidName = "lid";
        private const float LidTime = 0.4f;

        /// <summary>
        /// How far it opens about its hinge (degrees), the front edge up and over the back; set on the prefab (a public field, so
        /// the game's copies keep it): the crates' 100, less for a sea chest, which opens flush against a wall (<see cref="KwChestSpec.OpenAngle"/>).
        /// </summary>
        public float Angle = 100f;

        private ZNetView? view;
        private Container? box;
        private Transform? lid;
        private Quaternion rest;
        private const float Look = 0.1f;
        private float stage, next;
        private bool broken;

        private void Start()
        {
            view = GetComponent<ZNetView>();
            box = GetComponent<Container>();
            lid = GameMaterials.Find(transform, LidName);
            rest = lid != null ? lid.localRotation : Quaternion.identity;
            if (view == null || view.GetZDO() == null || lid == null || !KwIcons.CanRender)
                enabled = false;
        }

        // A throw is reported once and stops this lid, rather than once a frame; at rest it is looked at ten times a second.
        private void Update()
        {
            if (broken || Time.time < next)
                return;
            broken = true;
            Guard.Run("Broadside crate lid", static l => l.Swing(Time.deltaTime), this);
            broken = false;
        }

        private void Swing(float dt)
        {
            if (!view!.IsValid())
                return;
            bool open = view.IsOwner() ? box != null && box.IsInUse() : view.GetZDO().GetInt(ZDOVars.s_inUse) == 1;
            float goal = open ? 1f : 0f;
            if (Mathf.Approximately(stage, goal))
            {
                next = Time.time + Look;
                return;
            }
            stage = Mathf.MoveTowards(stage, goal, dt / LidTime);
            lid!.localRotation = rest * Quaternion.Euler(-Angle * Mathf.SmoothStep(0f, 1f, stage), 0f, 0f);
        }
    }
}
