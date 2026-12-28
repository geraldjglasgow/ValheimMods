using BundlePrefabs;
using LimbIk;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// An arm or a leg of a climber on the ratlines (<see cref="KwRatPose"/>), posed after the animator by two-bone IK (the
    /// LimbIk library's <see cref="TwoBoneIk"/>): the fist's grip (the game's hand attach) or the ankle put on a target, the
    /// elbow down and a little out, the knee forward and out to its side, a foot kept as level as the animator has it.
    /// </summary>
    public sealed class KwRatLimb
    {
        /// <summary>How far behind the ball of the foot, on its rung, the ankle is, and how far over its sole; how far off a rung a fist's middle is.</summary>
        public const float Heel = 0.11f, Ankle = 0.1f, Palm = 0.02f;

        private static readonly string[] Sides = { "Left", "Right" };

        private readonly Transform upper, lower, end, grip;

        private KwRatLimb(Transform upper, Transform lower, Transform end, Transform grip, bool leg, bool right) =>
            (this.upper, this.lower, this.end, this.grip, IsLeg, Right) = (upper, lower, end, grip, leg, right);

        public bool IsLeg { get; }
        public bool Right { get; }

        /// <summary>A player's two arms and two legs, or null when the model lacks one.</summary>
        public static KwRatLimb[]? Of(Player player)
        {
            Transform visual = player.m_visual != null ? player.m_visual.transform : player.transform;
            KwRatLimb[] limbs = new KwRatLimb[4];
            for (int i = 0; i < limbs.Length; i++)
            {
                string side = Sides[i % 2];
                KwRatLimb? limb = i < 2 ? Made(visual, side + "Arm", side + "ForeArm", side + "Hand", side + "Hand_Attach", false, i == 1)
                    : Made(visual, side + "UpLeg", side + "Leg", side + "Foot", side + "Foot", true, i == 3);
                if (limb == null)
                    return null;
                limbs[i] = limb;
            }
            return limbs;
        }

        private static KwRatLimb? Made(Transform visual, string a, string b, string c, string held, bool leg, bool right)
        {
            Transform? upper = GameMaterials.Find(visual, a), lower = GameMaterials.Find(visual, b), end = GameMaterials.Find(visual, c), grip = GameMaterials.Find(visual, held);
            return upper != null && lower != null && end != null && grip != null ? new KwRatLimb(upper, lower, end, grip, leg, right) : null;
        }

        /// <summary>The fist or the ankle toward a target by a weight (1: on it, as far as the limb reaches).</summary>
        public void Reach(Vector3 target, float weight, Transform body)
        {
            Quaternion level = end.rotation;
            Vector3 goal = Vector3.Lerp(grip.position, target, weight), aside = body.right * (Right ? 1f : -1f);
            Vector3 bend = (upper.position + goal) / 2f + (IsLeg ? body.forward * 0.35f + aside * 0.3f : aside * 0.25f - body.up * 0.5f - body.forward * 0.1f);
            for (int pass = 0; pass < (IsLeg ? 1 : 2); pass++)
                TwoBoneIk.Solve(upper, lower, end, goal - (grip.position - end.position), bend);
            if (IsLeg)
                end.rotation = level;
        }
    }
}
