using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// Stands any weapon in a place of the rack the same way: upright in the trough (a sword on its point, the rest head
    /// up), its flat side toward the room, its back on the rails. The game's hand models lie every which way (an atgeir leans 20 degrees in the hand), so the
    /// pose comes from the model's own shape: the long axis of its main mesh goes up, its thin one toward the room, each
    /// the way round the game's item stand shows it (that stand gives a hand model its own turn, then its z up and its y
    /// to the room: so a spear's point is up and a shield's face to the front).
    /// </summary>
    public static class WeaponPose
    {
        private const float Tallest = 2.25f, Crowded = 0.32f, Stagger = 0.035f, Broad = 1.25f, Flat = 0.7f;

        // A mesh of the model as a box: the middle, and the half sizes as ways, all in the holder's frame.
        private readonly struct Box
        {
            public Box(Matrix4x4 to, Bounds bounds)
            {
                Middle = to.MultiplyPoint3x4(bounds.center);
                X = to.MultiplyVector(new Vector3(bounds.extents.x, 0f, 0f));
                Y = to.MultiplyVector(new Vector3(0f, bounds.extents.y, 0f));
                Z = to.MultiplyVector(new Vector3(0f, 0f, bounds.extents.z));
            }

            public Vector3 Middle { get; }
            public Vector3 X { get; }
            public Vector3 Y { get; }
            public Vector3 Z { get; }
            public float Size => X.sqrMagnitude + Y.sqrMagnitude + Z.sqrMagnitude;

            // How far it reaches along a way, from its middle.
            public float Reach(Vector3 way) => Mathf.Abs(Vector3.Dot(X, way)) + Mathf.Abs(Vector3.Dot(Y, way)) + Mathf.Abs(Vector3.Dot(Z, way));
        }

        /// <summary>A copy of the item's hand model standing in the place, or null when it has none to show.</summary>
        public static GameObject Hang(GameObject item, Transform place, int index, int variant, int quality)
        {
            GameObject attach = ItemStand.GetAttachPrefab(item);
            if (attach == null)
                return null;
            GameObject holder = new GameObject("ebp_hung") { layer = place.gameObject.layer };
            holder.transform.SetParent(place, false);
            GameObject model = Object.Instantiate(ItemStand.GetAttachGameObject(attach), holder.transform, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = attach.transform.localRotation;
            model.transform.localScale = Vector3.Scale(attach.transform.localScale, item.GetComponent<ItemDrop>().m_itemData.GetScale(quality));
            foreach (Collider collider in model.GetComponentsInChildren<Collider>(true))
                Object.Destroy(collider);
            foreach (ParticleIntensityScaler glow in model.GetComponentsInChildren<ParticleIntensityScaler>())
                glow.SetQuality(quality);
            model.GetComponentInChildren<IEquipmentVisual>()?.Setup(variant);
            List<Box> boxes = Boxes(holder.transform);
            if (boxes.Count > 0)
                Stand(holder.transform, boxes, index);
            return holder;
        }

        private static List<Box> Boxes(Transform holder)
        {
            List<Box> boxes = new List<Box>();
            foreach (MeshFilter filter in holder.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.sharedMesh != null && filter.TryGetComponent(out MeshRenderer _))
                    boxes.Add(new Box(holder.worldToLocalMatrix * filter.transform.localToWorldMatrix, filter.sharedMesh.bounds));
            }
            foreach (SkinnedMeshRenderer skin in holder.GetComponentsInChildren<SkinnedMeshRenderer>())
                boxes.Add(new Box(holder.worldToLocalMatrix * skin.transform.localToWorldMatrix, skin.localBounds));
            return boxes;
        }

        // In the place's frame y goes up the rails and -z toward the room; its origin is where the weapons stand.
        private static void Stand(Transform holder, List<Box> boxes, int index)
        {
            (Vector3 up, Vector3 toRoom) = Ways(Biggest(boxes));
            Vector3 side = Vector3.Cross(up, -toRoom);
            (float bottom, float top) = Span(boxes, up);
            (float back, _) = Span(boxes, toRoom);
            (float left, float right) = Span(boxes, side);
            float scale = Mathf.Min(1f, Tallest / Mathf.Max(top - bottom, 0.01f));
            // The hand's grip is on the shaft: it goes between the pegs, though an axe's head hangs out to one side.
            float shaft = left < 0f && right > 0f ? 0f : (left + right) * 0.5f;
            // Shields and other wide things reach over their neighbours: each a little in front of the next.
            float forward = right - left > Crowded ? index % 3 * Stagger : 0f;
            holder.localScale = new Vector3(scale, scale, scale);
            holder.localRotation = Quaternion.Inverse(Quaternion.LookRotation(-toRoom, up));
            holder.localPosition = new Vector3(-shaft * scale, -bottom * scale, back * scale - forward - 0.004f);
        }

        private static Box Biggest(List<Box> boxes)
        {
            Box best = boxes[0];
            foreach (Box box in boxes)
            {
                if (box.Size > best.Size)
                    best = box;
            }
            return best;
        }

        private static (Vector3 Up, Vector3 ToRoom) Ways(Box main)
        {
            List<Vector3> axes = new List<Vector3> { main.X, main.Y, main.Z };
            axes.Sort((a, b) => b.sqrMagnitude.CompareTo(a.sqrMagnitude));
            // A shield is as wide as it is high: the side the item stand turns up stays up.
            bool wide = axes[0].magnitude < axes[1].magnitude * Broad && Mathf.Abs(axes[1].normalized.z) > Mathf.Abs(axes[0].normalized.z);
            Vector3 up = axes[wide ? 1 : 0].normalized;
            axes.RemoveAt(wide ? 1 : 0);
            // A round shaft has no flat side: the item stand's again.
            bool flat = axes[1].magnitude < axes[0].magnitude * Flat;
            Vector3 toRoom = axes[flat || Mathf.Abs(axes[1].normalized.y) > Mathf.Abs(axes[0].normalized.y) ? 1 : 0].normalized;
            if (Mathf.Abs(up.z) > 0.2f ? up.z < 0f : Vector3.Dot(main.Middle, up) < 0f)
                up = -up;
            return (up, toRoom.y < 0f ? -toRoom : toRoom);
        }

        private static (float Low, float High) Span(List<Box> boxes, Vector3 way)
        {
            (float low, float high) = (float.MaxValue, float.MinValue);
            foreach (Box box in boxes)
            {
                float middle = Vector3.Dot(box.Middle, way), reach = box.Reach(way);
                (low, high) = (Mathf.Min(low, middle - reach), Mathf.Max(high, middle + reach));
            }
            return (low, high);
        }
    }
}
