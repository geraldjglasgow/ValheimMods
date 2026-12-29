using System.Collections.Generic;
using System.Linq;
using BundlePrefabs;
using EliteCreaturesPack.Outlaws.Data;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EliteCreaturesPack.Outlaws.Build
{
    /// <summary>
    /// An outlaw's body as he falls: the game's Draugr corpse (how long it lies, its puff, the drops it holds) with the
    /// outlaw's own look on it, its limbs joined as that corpse's are. A server without graphics makes it bare; it still
    /// holds and drops the loot.
    /// </summary>
    internal static class OutlawCorpse
    {
        private const string Game = "Draugr_ragdoll", Layer = "effect";

        /// <summary>A limb: its bone, the bone it reaches to, the limb it hangs on, how thick and how heavy.</summary>
        private static readonly (string bone, string next, string on, float thick, float mass)[] Limbs =
        {
            ("Hips", "Spine1", "", 0.15f, 3.1f), ("Spine1", "Neck", "Hips", 0.16f, 3.1f), ("Head", "", "Spine1", 0.12f, 1.25f),
            ("LeftUpLeg", "LeftLeg", "Hips", 0.08f, 1.9f), ("LeftLeg", "LeftFoot", "LeftUpLeg", 0.06f, 1.9f),
            ("RightUpLeg", "RightLeg", "Hips", 0.08f, 1.9f), ("RightLeg", "RightFoot", "RightUpLeg", 0.06f, 1.9f),
            ("LeftArm", "LeftForeArm", "Spine1", 0.05f, 1.25f), ("LeftForeArm", "LeftHand", "LeftArm", 0.045f, 1.25f),
            ("RightArm", "RightForeArm", "Spine1", 0.05f, 1.25f), ("RightForeArm", "RightHand", "RightArm", 0.045f, 1.25f),
        };

        public static GameObject Build(ZNetScene scene, OutlawKind kind)
        {
            GameObject corpse = PrefabBench.Copy(scene.GetPrefab(Game), kind.Corpse);
            foreach (Transform child in corpse.transform.Cast<Transform>().ToArray())
            {
                Object.DestroyImmediate(child.gameObject);
            }
            Object.DestroyImmediate(corpse.GetComponent<VisEquipment>());
            corpse.GetComponent<Ragdoll>().m_mainModel = null;
            if (OutlawLook.Drawn)
            {
                GameObject rig = OutlawLook.Build(kind, corpse.transform, Layer);
                Loosen(OutlawFile.Of(kind.Who), rig.transform, kind.Radius > 0.5f ? 1.7f : 1f);
            }
            return corpse;
        }

        private static void Loosen(OutlawFile file, Transform rig, float girth)
        {
            Transform[] bones = OutlawLook.Bones(file, rig);
            var made = new Dictionary<string, Rigidbody>();
            foreach ((string bone, string next, string on, float thick, float mass) in Limbs)
            {
                Transform at = bones[file.Bone(bone)];
                Vector3 along = next.Length == 0 ? Vector3.up * 0.14f : at.InverseTransformPoint(bones[file.Bone(next)].position);
                bool trunk = bone == "Hips" || bone == "Spine1";
                Flesh(at.gameObject, along, thick * (trunk ? girth : 1f));
                var body = at.gameObject.AddComponent<Rigidbody>();
                (body.mass, body.angularDamping, body.maxDepenetrationVelocity) = (mass, 0.3f, 3f);
                made[bone] = body;
                if (on.Length > 0)
                {
                    Join(at.gameObject, made[on], Swing(bone));
                }
            }
        }

        private static void Flesh(GameObject limb, Vector3 along, float thick)
        {
            limb.layer = LayerMask.NameToLayer(Layer);
            var shape = limb.AddComponent<CapsuleCollider>();
            (float x, float y, float z) = (Mathf.Abs(along.x), Mathf.Abs(along.y), Mathf.Abs(along.z));
            shape.direction = x > y && x > z ? 0 : y > z ? 1 : 2;
            (shape.radius, shape.height, shape.center) = (thick, along.magnitude + thick, along / 2f);
        }

        private static float Swing(string bone) => bone.EndsWith("ForeArm") ? 22f : bone.EndsWith("Arm") ? 60f : bone.EndsWith("UpLeg") ? 35f : 22f;

        private static void Join(GameObject limb, Rigidbody to, float swing)
        {
            var joint = limb.AddComponent<CharacterJoint>();
            (joint.connectedBody, joint.enableProjection) = (to, true);
            joint.lowTwistLimit = new SoftJointLimit { limit = -25f };
            joint.highTwistLimit = new SoftJointLimit { limit = 25f };
            joint.swing1Limit = new SoftJointLimit { limit = swing };
            joint.swing2Limit = new SoftJointLimit { limit = swing };
        }
    }
}
