using BundlePrefabs;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A sea chest's look and box, made in code from its measures (<see cref="KwChestSpec"/>) onto the stripped copy of the
    /// wood chest, once, for the prefab: under <c>model</c> the body's woodwork (its own mesh), its irons, rope and seam, the
    /// <c>lid</c> on its hinge with its own wood and irons (<see cref="KwCrateLid"/> opens it), the box <c>col_box_body</c>
    /// round it all (the crane's, the cart's and the players') and the placing box (<see cref="KwPrefabs.Anchor"/>); beside
    /// it the snap points the hammer's snap keys step through (<see cref="KwChestSnaps"/>). A dedicated server makes the box
    /// and the points and no mesh.
    /// </summary>
    public static class KwChestModel
    {
        /// <summary>Raised when a change alters how the chests look, so their kept icons are drawn again (<see cref="KwIconCache"/>).</summary>
        public const string Stamp = "seachest1";

        public static void Wear(GameObject piece, KwCrateDef def)
        {
            KwChestSpec c = def.Chest!;
            KwPrefabs.Strip(piece);
            GameObject model = new GameObject("model") { layer = piece.layer };
            model.transform.SetParent(piece.transform, false);
            Transform lid = Node(model.transform, KwCrateLid.LidName, c.Pivot);
            if (KwIcons.CanRender)
                Draw(model.transform, lid, c, def.Prefab);
            Transform box = Node(model.transform, KwCrate.BodyBox, new Vector3(0f, 0f, c.Tall / 2f));
            box.gameObject.AddComponent<BoxCollider>().size = new Vector3(c.Wide, c.Tall, c.Deep);
            KwPrefabs.Anchor(model);
            KwChestSnaps.Add(piece.transform, c);
            KwCrateModel.Worn(piece, model);
            piece.AddComponent<KwCrateLid>().Angle = c.OpenAngle();
            KwFarLook.Fit(piece);
        }

        private static void Draw(Transform model, Transform lid, KwChestSpec c, string name)
        {
            Vector3 lidAt = new Vector3(0f, 0f, -c.HingeUp);
            Mesh(model, name, c.Wood, b => KwChestWood.Body(b, c));
            Part(model, "irons", Vector3.zero, name, c.Iron, b => KwChestIrons.Body(b, c));
            Part(model, "rope", Vector3.zero, name, KwChestLook.Rope, b => KwChestWood.Beckets(b, c));
            if (c.Seam.HasValue)
                Part(model, "seam", Vector3.zero, name, c.Seam.Value, b => KwChestIrons.Line(b, c));
            Part(lid, "lid_wood", lidAt, name, c.Wood, b => KwChestWood.Lid(b, c));
            Part(lid, "lid_irons", lidAt, name, c.Iron, b => KwChestIrons.Lid(b, c));
        }

        private static void Part(Transform parent, string part, Vector3 kit, string name, KwChestLook look, System.Action<KwChestMesh> shape) =>
            Mesh(Node(parent, part, kit), name + "_" + part, look, shape);

        // An empty child at a kit point, on the piece's layer.
        private static Transform Node(Transform parent, string name, Vector3 kit)
        {
            Transform node = new GameObject(name) { layer = parent.gameObject.layer }.transform;
            node.SetParent(parent, false);
            node.localPosition = KwMesh.ToUnity(kit);
            return node;
        }

        // A shape's mesh in its look, an item atlas's look showing its clean part (KwRudderWindows).
        private static void Mesh(Transform node, string name, KwChestLook look, System.Action<KwChestMesh> shape)
        {
            KwChestMesh b = new KwChestMesh();
            shape(b);
            Mesh mesh = b.ToMesh(name);
            KwRudderWindows.Fit(mesh, KwChestLooks.Shared(look));
            node.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer renderer = node.gameObject.AddComponent<MeshRenderer>();
            Material? material = KwChestLooks.Of(look);
            if (material != null)
                renderer.sharedMaterial = material;
        }
    }
}
