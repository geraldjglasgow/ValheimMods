using BundlePrefabs;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// A crossbow's moving parts, in a hand, on a back or lying about: two limbs, each in two pieces that bend so the string
    /// neither stretches nor sags, the string in two halves from the tips to its middle, the lever or crank, the claw that
    /// carries the string, the lever's two rods, the bolt in the groove. <see cref="Pose"/> puts all of it by three numbers.
    /// The left limb is the right one under a mirrored node, so both turn by the same angle.
    /// </summary>
    public sealed class CrossbowModel
    {
        /// <summary>The model's name under the item's <c>attach</c>.</summary>
        public const string Name = "ee_crossbow";

        // The outer piece of a limb bends half again as far as the inner.
        private const float OuterBend = 1.5f;

        public readonly Transform Root;
        public readonly CrossbowShape Shape;

        private readonly Transform[] inner;
        private readonly Transform[] outer;
        private readonly Transform[] tips;
        private readonly Transform[] halves;
        private readonly Transform[] rods;
        private readonly Transform mech;
        private readonly Transform claw;
        private readonly Transform bolt;

        private CrossbowModel(Transform root)
        {
            Root = root;
            Shape = new CrossbowShape(root);
            Transform right = root.Find("right"), left = root.Find("mirror/left");
            inner = new[] { right, left };
            outer = new[] { right.Find("outer"), left.Find("outer") };
            tips = new[] { outer[0].Find("tip"), outer[1].Find("tip") };
            halves = new[] { root.Find("string_a"), root.Find("string_b") };
            rods = new[] { root.Find("rod_a"), root.Find("rod_b") };
            mech = root.Find("mech");
            claw = root.Find("claw");
            bolt = root.Find("bolt");
        }

        /// <summary>The parts of our crossbow somewhere under this instance; null when it is not one of ours.</summary>
        public static CrossbowModel In(Transform instance)
        {
            Transform root = instance != null ? GameMaterials.Find(instance, Name) : null;
            return root != null && root.Find("right/outer/tip") != null && root.Find("mirror/left/outer/tip") != null ? new CrossbowModel(root) : null;
        }

        /// <summary>The string's draw (0 let go, 1 spanned), the lever's or crank's turn in degrees, the claw's place as a draw.</summary>
        public void Pose(float drawn, float turned, float clawAt)
        {
            float bend = Shape.Bend * drawn;
            Vector3 middle = Shape.String(drawn);
            for (int side = 0; side < 2; side++)
            {
                inner[side].localRotation = Quaternion.AngleAxis(bend, Vector3.up);
                outer[side].localRotation = Quaternion.AngleAxis(bend * OuterBend, Vector3.up);
                Stretch(halves[side], Root.InverseTransformPoint(tips[side].position), middle);
            }
            if (mech != null)
                mech.localRotation = Quaternion.AngleAxis(turned, Vector3.right);
            if (claw == null)
                return;
            Vector3 at = Shape.String(clawAt);
            claw.localPosition = at;
            if (rods[0] == null || rods[1] == null)
                return;
            Vector3 pin = Shape.Pin(turned);
            Stretch(rods[0], new Vector3(-0.050f, pin.y, pin.z), at + new Vector3(-0.046f, 0.004f, -0.022f));
            Stretch(rods[1], new Vector3(0.050f, pin.y, pin.z), at + new Vector3(0.046f, 0.004f, -0.022f));
        }

        /// <summary>The bolt out of sight, or in the groove.</summary>
        public void Bolt(bool shown)
        {
            bolt.gameObject.SetActive(shown);
            if (shown)
                bolt.SetPositionAndRotation(Root.position, Root.rotation);
        }

        /// <summary>The bolt in a fist, its nock <paramref name="behind"/> it, swung into the groove as <paramref name="laid"/> goes to 1.</summary>
        public void BoltIn(Transform fist, float behind, float laid)
        {
            Vector3 nock = Vector3.Lerp(fist.position - fist.forward * behind, Root.TransformPoint(Shape.Nut), laid);
            Quaternion way = Quaternion.Slerp(fist.rotation, Root.rotation, laid);
            bolt.gameObject.SetActive(true);
            bolt.SetPositionAndRotation(nock - way * Shape.Nut, way);
        }

        /// <summary>A part one metre long laid from one place to another.</summary>
        private static void Stretch(Transform part, Vector3 from, Vector3 to)
        {
            Vector3 way = to - from;
            float length = way.magnitude;
            if (part == null || length < 0.001f)
                return;
            part.localPosition = from;
            part.localRotation = Quaternion.LookRotation(way, Vector3.up);
            part.localScale = new Vector3(1f, 1f, length);
        }
    }
}
