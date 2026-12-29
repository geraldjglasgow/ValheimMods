using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// Puts a shape on the copy of a game piece: the copy's own look, colliders and snap points go (but the children it is
    /// told to keep), and the shape's take their place. The still parts are drawn twice, new and worn (the game shows one
    /// by the piece's health), sharing their meshes; the moving ones (<see cref="Shape.Node"/>) once, as children of the
    /// piece by their names. The same on every peer; a dedicated server gets the meshes too and draws nothing.
    /// </summary>
    public static class PieceModel
    {
        public const string NewName = "ebp_new", WornName = "ebp_worn";
        private const string Leaky = "leaky", SnapTag = "snappoint";
        private const float MostUp = 0.4f;

        public static void Wear(GameObject piece, Shape shape, LookMaterials materials, string[] keep)
        {
            Strip(piece, keep);
            GameObject fresh = Child(piece.transform, NewName, Frame.Identity, piece.layer);
            GameObject worn = Child(piece.transform, WornName, Frame.Identity, piece.layer);
            foreach (MeshPart part in shape.Parts)
            {
                Mesh mesh = part.ToMesh(piece.name + "_" + part.Look.Material);
                Draw(fresh, part.Look.Material, mesh, materials.New(part.Look));
                Draw(worn, part.Look.Material, mesh, materials.Worn(part.Look));
            }
            worn.SetActive(false);
            Colliders(piece.transform, shape, piece.layer);
            Snaps(piece.transform, shape);
            foreach (Shape node in shape.Nodes)
                Moving(piece.transform, node, materials, piece);
            Point(piece.GetComponent<WearNTear>(), fresh, worn);
            Weigh(piece.GetComponent<WearNTear>(), shape);
        }

        // Everything the game piece drew or collided with; the root's scripts, view and animator stay.
        private static void Strip(GameObject piece, string[] keep)
        {
            for (int i = piece.transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = piece.transform.GetChild(i).gameObject;
                if (Array.IndexOf(keep, child.name) < 0)
                    Object.DestroyImmediate(child);
            }
            foreach (Type kind in new[] { typeof(LODGroup), typeof(Renderer), typeof(MeshFilter), typeof(Collider) })
            {
                foreach (Component part in piece.GetComponents(kind))
                    Object.DestroyImmediate(part);
            }
        }

        private static GameObject Child(Transform parent, string name, Frame at, int layer)
        {
            GameObject child = new GameObject(name) { layer = layer };
            child.transform.SetParent(parent, false);
            child.transform.localPosition = at.Origin;
            child.transform.localRotation = at.Rotation;
            return child;
        }

        private static void Draw(GameObject parent, string name, Mesh mesh, Material material)
        {
            GameObject child = Child(parent.transform, name, Frame.Identity, parent.layer);
            child.AddComponent<MeshFilter>().sharedMesh = mesh;
            child.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        // A moving part: its look, its colliders (they move with it) and its own moving parts, round its pivot.
        private static void Moving(Transform parent, Shape node, LookMaterials materials, GameObject piece)
        {
            GameObject child = Child(parent, node.Name, node.Pivot, piece.layer);
            foreach (MeshPart part in node.Parts)
                Draw(child, part.Look.Material, part.ToMesh(piece.name + "_" + node.Name + "_" + part.Look.Material), materials.New(part.Look));
            Colliders(child.transform, node, piece.layer);
            foreach (Shape inner in node.Nodes)
                Moving(child.transform, inner, materials, piece);
        }

        /// <summary>
        /// Gives each moving part with colliders a body of its own, as the game's door leaves have: the game then leaves it
        /// out of what the piece stands on, and lets nothing be built on it. After Dress, which may have given it one.
        /// </summary>
        public static void Loosen(Transform parent, Shape shape)
        {
            foreach (Shape node in shape.Nodes)
            {
                Transform part = parent.Find(node.Name);
                if (part == null)
                    continue;
                if (node.Boxes.Count > 0 && !part.TryGetComponent(out Rigidbody _))
                    part.gameObject.AddComponent<Rigidbody>().isKinematic = true;
                Loosen(part, node);
            }
        }

        private static void Colliders(Transform parent, Shape shape, int layer)
        {
            foreach (ShapeBox box in shape.Boxes)
            {
                GameObject child = Child(parent, "collider", box.Middle, layer);
                child.AddComponent<BoxCollider>().size = box.Size;
                if (box.Leaky)
                    child.tag = Leaky;
            }
        }

        // The game reads snap points from the piece's own children by their tag; the build hud shows their names.
        private static void Snaps(Transform piece, Shape shape)
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            foreach (ShapeSnap snap in shape.Snaps)
            {
                counts[snap.Place] = counts.TryGetValue(snap.Place, out int n) ? n + 1 : 1;
                GameObject point = Child(piece, $"$hud_snappoint_{snap.Place} {counts[snap.Place]}", Frame.At(snap.At), piece.gameObject.layer);
                point.tag = SnapTag;
                point.SetActive(false);
            }
        }

        /// <summary>
        /// Where the game weighs a piece from, to find what holds it: the pivot, unless told otherwise. A pivot at the foot
        /// lies right on the piece below, which the game then does not see as below (stone loses all its hold and falls), so
        /// such a piece is weighed from a little up its body. A set's Dress may still say better.
        /// </summary>
        private static void Weigh(WearNTear wear, Shape shape)
        {
            if (wear == null || shape.Boxes.Count == 0)
                return;
            float low = float.MaxValue, high = float.MinValue;
            foreach (ShapeBox box in shape.Boxes)
            {
                Vector3 half = box.Size * 0.5f;
                float reach = Mathf.Abs(box.Middle.X.y) * half.x + Mathf.Abs(box.Middle.Y.y) * half.y + Mathf.Abs(box.Middle.Z.y) * half.z;
                (low, high) = (Mathf.Min(low, box.Middle.Origin.y - reach), Mathf.Max(high, box.Middle.Origin.y + reach));
            }
            float up = low + Mathf.Min(MostUp, (high - low) * 0.5f);
            if (wear.m_comOffset.y < up)
                wear.m_comOffset.y = up;
        }

        // Without fragment roots the game breaks the whole piece into fragments, as it does for pieces that name none.
        private static void Point(WearNTear wear, GameObject fresh, GameObject worn)
        {
            if (wear == null)
                return;
            (wear.m_new, wear.m_worn, wear.m_broken, wear.m_wet) = (fresh, worn, worn, null);
            (wear.m_snow, wear.m_snowWorn, wear.m_snowBroken, wear.m_fragmentRoots) = (null, null, null, null);
            wear.m_nonSolidRenderers = wear.m_nonSolidRenderers.Where(r => r != null).ToList();
        }
    }
}
