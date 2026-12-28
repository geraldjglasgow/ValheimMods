using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Broadside
{
    /// <summary>
    /// A ship decoration's prefab made from its drawing (<see cref="KwDecoDraft"/>): under <see cref="ModelName"/> a mesh a
    /// look, each part that moves about a pivot on a child of its own, the points its components work from, and its boxes:
    /// solid ones on the piece's layer, the others on the game's non-solid one (characters pass through; the hammer, the
    /// hover and the game's support still find them). A dedicated server makes no meshes. The base's own children, drawing
    /// parts and solid colliders go once <see cref="KwDecoDef.Fit"/> has taken what it keeps. Drawn only while it covers a
    /// share of the screen worth drawing, so a ship full of small things costs little from afar.
    /// </summary>
    public static class KwDecoModel
    {
        public const string ModelName = "model";
        private const string NonSolid = "piece_nonsolid";

        // The share of the screen's height under which a decoration is not drawn.
        private const float Seen = 0.012f;

        /// <summary>The copy of the base wearing the decoration's own model, its base stripped.</summary>
        public static void Wear(GameObject piece, KwDecoDef def)
        {
            KwDecoDraft draft = new KwDecoDraft();
            def.Shape(draft);
            Transform model = Child(piece.transform, ModelName, Vector3.zero);
            foreach (KwDecoDraft.Node node in draft.Nodes)
                Draw(node.Name == KwDecoDraft.Body ? model : Child(model, node.Name, node.Pivot), node, def.Prefab);
            foreach ((string name, Vector3 at, string node) in draft.Points)
                Point(model, draft, name, at, node);
            foreach ((string name, Vector3 min, Vector3 max, bool solid) in draft.Boxes)
                Box(model, name, min, max, solid);
            def.Fit?.Invoke(piece, model);
            if (def.Mount is KwDecoMount.Mast or KwDecoMount.Ceiling)
                piece.AddComponent<KwDecoHold>();
            Strip(piece, model.gameObject);
            Placing(model, def.Mount, draft.Boxes.Exists(b => b.Solid));
            Far(piece, model);
            Worn(piece, model.gameObject, def);
        }

        // An empty child at a kit point, on its parent's layer.
        private static Transform Child(Transform parent, string name, Vector3 kit)
        {
            Transform child = new GameObject(name) { layer = parent.gameObject.layer }.transform;
            child.SetParent(parent, false);
            child.localPosition = KwMesh.ToUnity(kit);
            return child;
        }

        private static void Point(Transform model, KwDecoDraft draft, string name, Vector3 at, string node)
        {
            Transform? parent = node == KwDecoDraft.Body ? null : model.Find(node);
            Vector3 pivot = parent != null ? Pivot(draft, node) : Vector3.zero;
            Child(parent != null ? parent : model, name, at - pivot);
        }

        private static Vector3 Pivot(KwDecoDraft draft, string node)
        {
            foreach (KwDecoDraft.Node n in draft.Nodes)
            {
                if (n.Name == node)
                    return n.Pivot;
            }
            return Vector3.zero;
        }

        private static void Draw(Transform holder, KwDecoDraft.Node node, string prefab)
        {
            if (!KwIcons.CanRender)
                return;
            foreach (KeyValuePair<KwDecoLook, MeshBuilder> drawn in node.Meshes)
            {
                Transform part = Child(holder, "look_" + drawn.Key.ToString().ToLowerInvariant(), Vector3.zero);
                part.gameObject.AddComponent<MeshFilter>().sharedMesh = drawn.Value.ToMesh($"{prefab}_{node.Name}_{drawn.Key}");
                MeshRenderer renderer = part.gameObject.AddComponent<MeshRenderer>();
                Material? material = KwDecoLooks.Of(drawn.Key);
                if (material != null)
                    renderer.sharedMaterial = material;
                if (KwDecoLooks.Shadowless(drawn.Key))
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        // A box on a child of its own, its corners in kit axes.
        private static void Box(Transform model, string name, Vector3 min, Vector3 max, bool solid)
        {
            Transform box = Child(model, name, (min + max) / 2f);
            if (!solid)
                box.gameObject.layer = LayerMask.NameToLayer(NonSolid);
            Vector3 size = KwMesh.ToUnity(max - min);
            box.gameObject.AddComponent<BoxCollider>().size = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z));
        }

        /// <summary>
        /// The 10 cm box its ghost is placed by (<see cref="KwPrefabs.Anchor"/>), against what it goes on: on the origin for one
        /// that stands, in front of it for one on a wall or mast, under it for one that hangs; not solid when nothing else of
        /// the piece is.
        /// </summary>
        private static void Placing(Transform model, KwDecoMount mount, bool solid)
        {
            KwPrefabs.Anchor(model.gameObject);
            Transform place = model.Find(KwPrefabs.PlaceName);
            BoxCollider box = place.GetComponent<BoxCollider>();
            if (mount is KwDecoMount.Wall or KwDecoMount.Mast or KwDecoMount.Side)
                box.center = new Vector3(0f, 0f, box.size.z / 2f);
            else if (mount == KwDecoMount.Ceiling)
                box.center = new Vector3(0f, -box.size.y / 2f, 0f);
            if (!solid)
                place.gameObject.layer = LayerMask.NameToLayer(NonSolid);
        }

        // Everything of the base but the model: its other children, the root's drawing parts, solid colliders, its levels of detail.
        private static void Strip(GameObject piece, GameObject model)
        {
            for (int i = piece.transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = piece.transform.GetChild(i).gameObject;
                if (child != model)
                    Object.DestroyImmediate(child);
            }
            foreach (Type kind in new[] { typeof(LODGroup), typeof(Renderer), typeof(MeshFilter), typeof(Collider) })
            {
                foreach (Component part in piece.GetComponents(kind))
                    Object.DestroyImmediate(part);
            }
        }

        // One level of detail, gone when it is too small on the screen to matter.
        private static void Far(GameObject piece, Transform model)
        {
            Renderer[] drawn = model.GetComponentsInChildren<MeshRenderer>(true);
            if (drawn.Length == 0)
                return;
            LODGroup far = piece.AddComponent<LODGroup>();
            far.SetLODs(new[] { new LOD(Seen, drawn) });
            // its size set from the meshes: Unity's own reckoning reads renderers that are not awake on the bench
            Bounds all = new Bounds();
            foreach (MeshFilter mesh in model.GetComponentsInChildren<MeshFilter>(true))
            {
                Bounds part = mesh.sharedMesh.bounds;
                part.center += model.InverseTransformPoint(mesh.transform.position);
                if (all.size == Vector3.zero)
                    all = part;
                all.Encapsulate(part);
            }
            (far.localReferencePoint, far.size) = (all.center, Mathf.Max(all.size.x, Mathf.Max(all.size.y, all.size.z)));
        }

        // The wear states all the model, no wet or snow look, no fragments (the base's went with its children); made for the
        // sea, so rain never wears it; only a table or a shelf carries other pieces.
        private static void Worn(GameObject piece, GameObject model, KwDecoDef def)
        {
            WearNTear wear = piece.GetComponent<WearNTear>();
            wear.m_new = wear.m_worn = wear.m_broken = model;
            (wear.m_wet, wear.m_fragmentRoots) = (null, null);
            (wear.m_snow, wear.m_snowWorn, wear.m_snowBroken) = (null, null, null);
            (wear.m_noRoofWear, wear.m_supports) = (false, def.Carries);
        }
    }
}
