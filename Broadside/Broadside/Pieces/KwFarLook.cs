using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Broadside
{
    /// <summary>
    /// A piece's look cheaper the farther it is (2026-12-25: nothing of Broadside's had any level of detail, and a full
    /// shipyard drew every peg of it from across the bay): the full model near, its meshes thinned (<see cref="KwFarMesh"/>,
    /// made once for each mesh off the main thread, <see cref="KwFarWork"/>, and shared) once it stands less than
    /// <see cref="Thin"/> of the screen's height, a small piece's shadow gone at <see cref="Bare"/>, and nothing at all under
    /// <see cref="Gone"/>; all by the game's own object detail setting, as its own pieces'. Each mesh's thinned copy is a
    /// child of the part it stands for, in the part's own materials, so a part that turns (a lid, a bell, a vane) or is shown
    /// and hidden (an ammunition pile's steps) takes it along, and a ship's or a crate's own materials reach it.
    /// <see cref="Fit"/> on a prefab once its look is on it, one line: safe for any code-made or bundle look; a prefab, a
    /// ghost, a preview and an icon are untouched (the levels are laid on a placed piece only), a dedicated server adds
    /// nothing, and a piece with levels of its own keeps them. Only the meshes the prefab wears are thinned: one a piece makes
    /// for itself (a dock lantern's post), one Unity cannot read or one that thinning hardly helps is drawn whole until the
    /// piece is gone; so is the lantern pole, whose meshes are trimmed as it stands (<see cref="KwDockTrim"/>).
    /// </summary>
    public sealed class KwFarLook : MonoBehaviour
    {
        /// <summary>Shares of the screen's height a piece stands, at the game's plain object detail, where its look steps down (2 m tall: 17, 52 and 130 m).</summary>
        public const float Thin = 0.09f, Bare = 0.03f, Gone = 0.012f;

        // A piece smaller than this casts no shadow far off; a thinned mesh's cell as a share of the piece's size.
        private const float Small = 3f, Cell = 1f / 28f;
        private const string FarName = "far", BareName = "far_bare";
        private LODGroup? group;
        private bool lagging;

        /// <summary>The meshes its prefab wears, shared by all its pieces; set on the prefab (a public field, so the game's copies keep it).</summary>
        public Mesh[] Shared = new Mesh[0];

        /// <summary>A prefab's placed pieces drawn in levels from now on; nothing where there is no screen or it has levels already.</summary>
        public static void Fit(GameObject piece)
        {
            if (!KwIcons.CanRender || piece.GetComponent<KwFarLook>() != null || piece.GetComponentInChildren<LODGroup>(true) != null)
                return;
            MeshFilter[] worn = Array.FindAll(piece.GetComponentsInChildren<MeshFilter>(true), f => f.sharedMesh != null);
            piece.AddComponent<KwFarLook>().Shared = Array.ConvertAll(worn, f => f.sharedMesh);
        }

        /// <summary>A placed piece whose look was made after it woke, or made again: its levels laid anew.</summary>
        public static void Again(GameObject piece)
        {
            if (piece.TryGetComponent(out KwFarLook look) && look.group != null)
                look.Lay();
        }

        /// <summary>Whether a renderer is one of the stand-ins made here, not a part of the look itself.</summary>
        public static bool Copied(Renderer renderer) => renderer.name == FarName || renderer.name == BareName;

        // Only a placed piece: a ghost or a preview has no network data.
        private void Start()
        {
            ZNetView? view = GetComponent<ZNetView>();
            if (view != null && view.IsValid() && KwIcons.CanRender)
                KwShipBody.Step("Broadside far look", Lay);
        }

        private void OnDestroy()
        {
            if (lagging)
                KwFarWork.Forget(this);
        }

        /// <summary>The levels laid over the meshes there are now; those still being thinned laid again once they are (<see cref="KwFarWork"/>).</summary>
        public void Lay()
        {
            List<MeshRenderer> parts = Parts();
            if (parts.Count == 0)
                return;
            (Vector3 centre, float size) = Reach(parts);
            bool whole = GetComponent<KwDockTrim>() != null;
            lagging = false;
            List<Renderer> far = new List<Renderer>(), bare = new List<Renderer>();
            foreach (MeshRenderer part in parts)
            {
                Mesh mesh = part.GetComponent<MeshFilter>().sharedMesh;
                Mesh? thin = whole || Array.IndexOf(Shared, mesh) < 0 ? null : KwFarWork.Of(mesh, size * Cell, this, ref lagging);
                far.Add(thin != null ? Copy(part, thin, FarName, part.shadowCastingMode) : part);
                bare.Add(Copy(part, thin != null ? thin : mesh, BareName, ShadowCastingMode.Off));
            }
            group = group != null ? group : gameObject.AddComponent<LODGroup>();
            (group.localReferencePoint, group.size) = (centre, size);
            group.SetLODs(Levels(parts.ToArray(), far.ToArray(), size < Small ? bare.ToArray() : null));
        }

        private static LOD[] Levels(Renderer[] near, Renderer[] far, Renderer[]? bare) => bare == null
            ? new[] { new LOD(Thin, near), new LOD(Gone, far) }
            : new[] { new LOD(Thin, near), new LOD(Bare, far), new LOD(Gone, bare) };

        // The look's own drawn parts (hidden ones too: a pile's steps), none of the copies made here.
        private List<MeshRenderer> Parts()
        {
            List<MeshRenderer> parts = new List<MeshRenderer>();
            foreach (MeshRenderer renderer in GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!Copied(renderer) && renderer.enabled && renderer.shadowCastingMode != ShadowCastingMode.ShadowsOnly
                    && renderer.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null)
                    parts.Add(renderer);
            }
            return parts;
        }

        // The parts' middle and the longest side of the box round them, in the piece's own frame.
        private (Vector3 Centre, float Size) Reach(List<MeshRenderer> parts)
        {
            Vector3 lo = Vector3.positiveInfinity, hi = Vector3.negativeInfinity;
            foreach (MeshRenderer part in parts)
            {
                Bounds box = part.GetComponent<MeshFilter>().sharedMesh.bounds;
                Matrix4x4 at = transform.worldToLocalMatrix * part.transform.localToWorldMatrix;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = at.MultiplyPoint3x4(box.center + Vector3.Scale(box.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1)));
                    (lo, hi) = (Vector3.Min(lo, corner), Vector3.Max(hi, corner));
                }
            }
            Vector3 side = hi - lo;
            return ((lo + hi) / 2f, Mathf.Max(side.x, Mathf.Max(side.y, side.z)));
        }

        // A part's stand-in under it, made the first time: a mesh in the part's own materials.
        private static MeshRenderer Copy(MeshRenderer part, Mesh mesh, string name, ShadowCastingMode shadows)
        {
            Transform? old = part.transform.Find(name);
            GameObject made = old != null ? old.gameObject : new GameObject(name) { layer = part.gameObject.layer };
            if (old == null)
                made.transform.SetParent(part.transform, false);
            MeshRenderer renderer = old != null ? made.GetComponent<MeshRenderer>() : made.AddComponent<MeshRenderer>();
            (old != null ? made.GetComponent<MeshFilter>() : made.AddComponent<MeshFilter>()).sharedMesh = mesh;
            renderer.sharedMaterials = part.sharedMaterials;
            (renderer.shadowCastingMode, renderer.receiveShadows) = (shadows, part.receiveShadows);
            return renderer;
        }
    }
}
