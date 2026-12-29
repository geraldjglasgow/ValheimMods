using System.Collections.Generic;
using System.Linq;
using EliteCreaturesPack.Outlaws.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace EliteCreaturesPack.Outlaws.Build
{
    /// <summary>
    /// An outlaw's visible self: his own skeleton with the reshaped body, clothes, beard, animal head and weapons on it.
    /// Put on the creature (posed by <see cref="Look.OutlawPose"/>) and on his corpse. Not made on a dedicated server,
    /// which draws nothing; nothing of the fight depends on it.
    /// </summary>
    internal static class OutlawLook
    {
        public const string Rig = "OutlawRig";

        /// <summary>Whether this machine draws at all.</summary>
        public static bool Drawn => SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;

        public static GameObject Build(OutlawKind kind, Transform parent, string layer)
        {
            OutlawFile file = OutlawFile.Of(kind.Who);
            var root = new GameObject(Rig) { layer = LayerMask.NameToLayer(layer) };
            root.transform.SetParent(parent, false);
            root.transform.localScale = Vector3.one * file.Size;
            Transform[] bones = Skeleton(file, root.transform);
            Matrix4x4[] bind = bones.Select(b => b.worldToLocalMatrix * root.transform.localToWorldMatrix).ToArray();
            Dress(kind.Who, file, root, bones, bind);
            foreach (OutlawPart held in file.Held)
            {
                Hold(held, bones[file.Bone(held.Bone)], root.layer);
            }
            Stand(file, bones);
            return root;
        }

        private static Transform[] Skeleton(OutlawFile file, Transform root)
        {
            Transform[] bones = file.Bones.Select(name => new GameObject(name).transform).ToArray();
            for (int i = 0; i < bones.Length; i++)
            {
                bones[i].SetParent(file.Up[i] < 0 ? root : bones[file.Up[i]], false);
                (bones[i].localPosition, bones[i].localRotation) = (file.At[i], file.Turn[i]);
            }
            return bones;
        }

        private static void Dress(string who, OutlawFile file, GameObject root, Transform[] bones, Matrix4x4[] bind)
        {
            SkinnedMeshRenderer player = ZNetScene.instance.GetPrefab("Player").GetComponent<VisEquipment>().m_bodyModel;
            Skin(root, "body", OutlawShape.Reshape(file, player, player.sharedMesh, bind), bones, OutlawPaint.Body(file, who, player.sharedMaterials));
            foreach (OutlawPart part in file.Worn)
            {
                Skin(root, part.Name, part.Build(bind), bones, new[] { OutlawPaint.Clothes(who) });
            }
            if (file.Beard > 0)
            {
                SkinnedMeshRenderer beard = OutlawPaint.GameItem("Beard" + file.Beard).GetComponentInChildren<SkinnedMeshRenderer>(true);
                Skin(root, "beard", OutlawShape.Reshape(file, player, beard.sharedMesh, bind), bones, new[] { OutlawPaint.Beard(file, beard.sharedMaterial) });
            }
            OutlawHead? head = OutlawHead.Of(who);
            if (head != null)
            {
                GameObject trophy = OutlawPaint.GameItem(head.Trophy);
                MeshFilter model = trophy.GetComponentsInChildren<MeshFilter>(true).First(m => m.name == "model");
                Skin(root, "head", head.Build(file, trophy.transform, model, bind), bones, OutlawPaint.Head(head.Trophy, model.GetComponent<MeshRenderer>().sharedMaterials));
            }
        }

        private static void Skin(GameObject root, string name, Mesh mesh, Transform[] bones, Material[] materials)
        {
            var holder = new GameObject(name) { layer = root.layer };
            holder.transform.SetParent(root.transform, false);
            var skin = holder.AddComponent<SkinnedMeshRenderer>();
            (skin.sharedMesh, skin.bones, skin.rootBone, skin.sharedMaterials) = (mesh, bones, bones[0], materials);
            skin.shadowCastingMode = ShadowCastingMode.On;
            // Wide enough for any blow, about the hips: the clips move him well out of the box he stands in.
            skin.localBounds = new Bounds(Vector3.zero, Vector3.one * 4f);
        }

        private static void Hold(OutlawPart part, Transform hand, int layer)
        {
            var held = new GameObject(part.Name) { layer = layer };
            held.transform.SetParent(hand, false);
            (held.transform.localPosition, held.transform.localRotation) = (part.At, part.Turn);
            held.AddComponent<MeshFilter>().sharedMesh = part.Build(null);
            held.AddComponent<MeshRenderer>().sharedMaterial = OutlawPaint.Held(part.Name);
        }

        /// <summary>From the pose he is bound in to how he stands, which is how his corpse starts to fall.</summary>
        private static void Stand(OutlawFile file, Transform[] bones)
        {
            OutlawMove idle = file.Moves["idle"];
            bones[0].localPosition = idle.Hips[0];
            for (int i = 0; i < bones.Length; i++)
            {
                bones[i].localRotation = idle.Turns[0][i];
            }
        }

        /// <summary>His bones under a rig, in the file's order.</summary>
        public static Transform[] Bones(OutlawFile file, Transform rig)
        {
            Dictionary<string, Transform> named = rig.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
            return file.Bones.Select(name => named[name]).ToArray();
        }
    }
}
