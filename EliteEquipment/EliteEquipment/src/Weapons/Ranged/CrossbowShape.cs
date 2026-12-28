using BundlePrefabs;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// One crossbow's own measures, in the hand's attach frame (the left fist at the origin, the bolt flying +Z): the string's
    /// middle let go and spanned, the grip, the lever's or crank's axle and handle, how far the limbs bend. Read from the
    /// marker nodes in its prefab (the workshop's <c>assets/ee_ranged/build.py</c>).
    /// </summary>
    public sealed class CrossbowShape
    {
        /// <summary>How far along the lever's arm its rods are pinned.</summary>
        private const float RodAt = 0.745f;

        public readonly Vector3 Rest;
        public readonly Vector3 Nut;
        public readonly Vector3 Grip;
        public readonly Vector3 Pivot;
        public readonly Vector3 Hold;
        public readonly float Bend;

        public CrossbowShape(Transform root)
        {
            Rest = Marker(root, "rest");
            Nut = Marker(root, "nut");
            Grip = Marker(root, "grip");
            Pivot = Marker(root, "mech");
            Hold = Marker(root, "hold");
            Bend = Marker(root, "bend").x;
        }

        /// <summary>The string's middle, 0 let go to 1 in the nut.</summary>
        public Vector3 String(float drawn) => Rest + (Nut - Rest) * drawn;

        /// <summary>The middle of the lever's or crank's handle, turned so many degrees.</summary>
        public Vector3 Handle(float degrees) => Pivot + Quaternion.AngleAxis(degrees, Vector3.right) * Hold;

        /// <summary>Where the rods meet the lever, turned so many degrees.</summary>
        public Vector3 Pin(float degrees) => Pivot + Quaternion.AngleAxis(degrees, Vector3.right) * (Hold * RodAt);

        /// <summary>How far the lever's claw stands toward the nut: its rods are stiff and it stays on the rail.</summary>
        public float Claw(float degrees)
        {
            Vector3 pin = Pin(degrees);
            float rod = (Nut - Pin(0f)).magnitude, up = Nut.y - pin.y;
            float z = pin.z + Mathf.Sqrt(Mathf.Max(rod * rod - up * up, 0f));
            return Mathf.Clamp((Rest.z - z) / (Rest.z - Nut.z), -0.02f, 1.04f);
        }

        private static Vector3 Marker(Transform root, string name)
        {
            Transform found = GameMaterials.Find(root, name);
            return found != null ? found.localPosition : Vector3.zero;
        }
    }
}
