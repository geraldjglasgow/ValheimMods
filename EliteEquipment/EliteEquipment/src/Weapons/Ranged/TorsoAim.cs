using System.Linq;
using BundlePrefabs;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// The chest turned to where a throw goes. The game plays an upper body on whatever the legs do, and its stances stand
    /// turned by very different amounts (an eighth of a turn with knives at rest, straight ahead at a run), so a throw that
    /// goes ahead standing would go far to the left running. The way the body faces now is measured (hips and shoulders
    /// together, as the game's own clips are based), and the spine makes up the difference to how it faced when the throws
    /// were made, a third in each of its three joints, and leans up or down with the player's aim.
    /// </summary>
    public sealed class TorsoAim
    {
        private const float MostTurn = 50f, MostLean = 30f, LeanShare = 0.6f;

        private readonly Transform[] spine;
        private readonly Transform[] ends;
        private readonly BoneKeeper keeper;

        private TorsoAim(Transform[] spine, Transform[] ends)
        {
            this.spine = spine;
            this.ends = ends;
            keeper = new BoneKeeper(spine);
        }

        public static TorsoAim Of(Transform visual)
        {
            Transform[] Bones(params string[] names) => names.Select(name => GameMaterials.Find(visual, name)).ToArray();
            Transform[] spine = Bones("Spine", "Spine1", "Spine2"), ends = Bones("LeftUpLeg", "RightUpLeg", "LeftArm", "RightArm");
            return spine.Concat(ends).Any(bone => bone == null) ? null : new TorsoAim(spine, ends);
        }

        /// <summary>The turn for this frame; weight 0 leaves the pose as it is.</summary>
        public void Turn(Player player, float madeFacing, float weight)
        {
            keeper.Restore();
            if (weight > 0.001f)
            {
                Transform body = player.transform;
                float share = weight / spine.Length;
                float turn = Mathf.Clamp(Mathf.DeltaAngle(Facing(body), madeFacing), -MostTurn, MostTurn);
                Quaternion each = Quaternion.AngleAxis(turn * share, Vector3.up) * Quaternion.AngleAxis(-Up(player) * share, body.right);
                foreach (Transform bone in spine)
                    bone.rotation = each * bone.rotation;
            }
            keeper.Keep();
        }

        /// <summary>How far the body leans up with the aim; the aim of others is not known here.</summary>
        private static float Up(Player player)
        {
            if (player != Player.m_localPlayer)
                return 0f;
            float up = Mathf.Asin(Mathf.Clamp(player.GetLookDir().y, -1f, 1f)) * Mathf.Rad2Deg;
            return Mathf.Clamp(up * LeanShare, -MostLean, MostLean);
        }

        /// <summary>Degrees the body stands turned to the right of the way the player faces.</summary>
        private float Facing(Transform body)
        {
            Vector3 legs = (ends[0].position + ends[1].position) * 0.5f, shoulders = (ends[2].position + ends[3].position) * 0.5f;
            Vector3 side = (ends[3].position - ends[2].position) + (ends[1].position - ends[0].position);
            Vector3 ahead = Vector3.ProjectOnPlane(Vector3.Cross(side, shoulders - legs), Vector3.up);
            return Vector3.SignedAngle(body.forward, ahead, Vector3.up);
        }
    }
}
