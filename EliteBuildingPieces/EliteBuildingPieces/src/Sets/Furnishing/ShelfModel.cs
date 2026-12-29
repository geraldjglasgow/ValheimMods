using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// An item's look on a shelf, made of its meshes and materials alone: no copy of the item itself, so none of its
    /// scripts, physics, network view or particles ever run. Made smaller when it is too big for the place, and set down
    /// on its lowest point. A few of a small thing are shown for a stack.
    /// </summary>
    public static class ShelfModel
    {
        private const float Small = 0.18f;
        private static readonly Vector3[] beside = { new Vector3(-0.55f, 0f, 0f), new Vector3(0.55f, 0f, 0.15f), new Vector3(0.05f, 0f, -0.9f) };

        // One drawn part: its mesh and materials, and where it lies in the item.
        private readonly struct Part
        {
            public Part(Renderer from, Mesh mesh, Matrix4x4 at)
            {
                (From, Mesh, At) = (from, mesh, at);
            }

            public Renderer From { get; }
            public Mesh Mesh { get; }
            public Matrix4x4 At { get; }
        }

        /// <summary>The model standing in the place, or null when the item has nothing to draw.</summary>
        public static GameObject Set(GameObject item, Transform place, int index, int quality, int copies)
        {
            List<Part> parts = Parts(item);
            if (parts.Count == 0)
                return null;
            Bounds size = Size(parts);
            Vector3 own = item.GetComponent<ItemDrop>().m_itemData.GetScale(quality), room = PantryShape.Room;
            Vector3 full = Vector3.Max(Vector3.Scale(size.size, own), Vector3.one * 0.001f);
            float fit = Mathf.Min(1f, room.x / full.x, room.y / full.y, room.z / full.z);
            float wide = Mathf.Max(full.x, full.z) * fit;
            GameObject holder = Child(place, "ebp_stored", place.gameObject.layer);
            // Long things along the shelf, and all turned a little, each its own way, as put down by hand.
            float along = full.z > full.x * 1.15f ? 90f : 0f;
            holder.transform.localRotation = Quaternion.Euler(0f, along + (index * 7 % 5 - 2) * 9f, 0f);
            Vector3 foot = Vector3.Scale(new Vector3(size.center.x, size.min.y, size.center.z), own) * fit;
            int count = wide <= Small ? copies : 1;
            for (int i = 0; i < count; i++)
                One(holder.transform, parts, own * fit, (count > 1 ? beside[i] * wide : Vector3.zero) - foot);
            return holder;
        }

        private static void One(Transform holder, List<Part> parts, Vector3 scale, Vector3 at)
        {
            GameObject one = Child(holder, "item", holder.gameObject.layer);
            (one.transform.localScale, one.transform.localPosition) = (scale, at);
            foreach (Part part in parts)
                Draw(one.transform, part);
        }

        private static GameObject Child(Transform parent, string name, int layer)
        {
            GameObject child = new GameObject(name) { layer = layer };
            child.transform.SetParent(parent, false);
            return child;
        }

        private static void Draw(Transform parent, Part part)
        {
            GameObject child = Child(parent, part.Mesh.name, parent.gameObject.layer);
            child.transform.localPosition = part.At.GetColumn(3);
            child.transform.localRotation = part.At.rotation;
            child.transform.localScale = part.At.lossyScale;
            child.AddComponent<MeshFilter>().sharedMesh = part.Mesh;
            MeshRenderer renderer = child.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = part.From.sharedMaterials;
            renderer.shadowCastingMode = part.From.shadowCastingMode;
        }

        // What the lying item draws up close: not its switched off children, nor its far away stand-ins.
        private static List<Part> Parts(GameObject item)
        {
            HashSet<Renderer> far = new HashSet<Renderer>();
            foreach (LODGroup group in item.GetComponentsInChildren<LODGroup>(true))
            {
                LOD[] steps = group.GetLODs();
                foreach (Renderer renderer in steps.Skip(1).SelectMany(s => s.renderers))
                    far.Add(renderer);
                if (steps.Length > 0)
                    far.ExceptWith(steps[0].renderers);
            }
            List<Part> parts = new List<Part>();
            foreach (Renderer renderer in item.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer.enabled && !far.Contains(renderer) && Shown(renderer.transform, item.transform) && MeshOf(renderer, out Mesh mesh, out Matrix4x4 world))
                    parts.Add(new Part(renderer, mesh, item.transform.worldToLocalMatrix * world));
            }
            return parts;
        }

        // A prefab is not in the scene, so nothing in it counts as active there: ask each parent.
        private static bool Shown(Transform part, Transform root)
        {
            for (; part != null && part != root; part = part.parent)
            {
                if (!part.gameObject.activeSelf)
                    return false;
            }
            return true;
        }

        // A skinned mesh lies where its first bone holds it in the pose it was made in.
        private static bool MeshOf(Renderer renderer, out Mesh mesh, out Matrix4x4 world)
        {
            (mesh, world) = (null, renderer.transform.localToWorldMatrix);
            if (renderer is MeshRenderer && renderer.TryGetComponent(out MeshFilter filter))
                mesh = filter.sharedMesh;
            else if (renderer is SkinnedMeshRenderer skin)
            {
                mesh = skin.sharedMesh;
                if (mesh != null && skin.bones.Length > 0 && skin.bones[0] != null && mesh.bindposes.Length > 0)
                    world = skin.bones[0].localToWorldMatrix * mesh.bindposes[0];
            }
            return mesh != null;
        }

        private static Bounds Size(List<Part> parts)
        {
            Vector3 min = Vector3.one * float.MaxValue, max = -min;
            foreach (Part part in parts)
            {
                Bounds box = part.Mesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = box.center + Vector3.Scale(box.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1));
                    Vector3 p = part.At.MultiplyPoint3x4(corner);
                    (min, max) = (Vector3.Min(min, p), Vector3.Max(max, p));
                }
            }
            Bounds size = default;
            size.SetMinMax(min, max);
            return size;
        }
    }
}
