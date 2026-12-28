using BundlePrefabs;
using LimbIk;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// A player's right hand on the crossbow, after each pose. The clips were made with the hand on each part of one crossbow a
    /// reload; this brings it onto the same part of the crossbow really held, and onto the grip whenever nothing is being
    /// reloaded (the game's own crossbow stances hold the hand where the Arbalest's longer stock is). The fist keeps the
    /// clip's own turn, as the Bone Crossbow taught: turning it wrings the wrist. Two-bone IK on the right arm.
    /// </summary>
    public sealed class CrossbowHand
    {
        // A hand this far from the grip is busy with something else (a wave, a door): let go between the two.
        private const float Near = 0.28f, Far = 0.48f;
        // On the way to or from the hip the clip leads: the crossbow's own spot has the hand only this near its end of the way.
        private const float Hand = 0.4f;

        private readonly Transform arm;
        private readonly Transform forearm;
        private readonly Transform hand;
        private readonly BoneKeeper keeper;

        public readonly Transform Fist;

        private CrossbowHand(Transform arm, Transform forearm, Transform hand, Transform fist)
        {
            this.arm = arm;
            this.forearm = forearm;
            this.hand = hand;
            Fist = fist;
            keeper = new BoneKeeper(arm, forearm, hand);
        }

        public static CrossbowHand Of(Transform visual)
        {
            Transform a = GameMaterials.Find(visual, "RightArm"), f = GameMaterials.Find(visual, "RightForeArm"), h = GameMaterials.Find(visual, "RightHand");
            Transform fist = GameMaterials.Find(visual, "RightHand_Attach");
            return a == null || f == null || h == null || fist == null ? null : new CrossbowHand(a, f, h, fist);
        }

        /// <summary>The hand put for this moment of the reload; <paramref name="time"/> below 0 while there is none.</summary>
        public void Apply(Transform body, CrossbowModel crossbow, ReloadPlan plan, float time)
        {
            keeper.Restore();
            (Vector3 goal, float weight) = time < 0f ? OnGrip(crossbow) : Reloading(body, crossbow, plan, time);
            if (weight > 0.001f)
                Bring(Vector3.Lerp(Fist.position, goal, weight));
            keeper.Keep();
        }

        private (Vector3, float) OnGrip(CrossbowModel crossbow)
        {
            Vector3 grip = crossbow.Root.TransformPoint(ReloadPlan.OnGrip(crossbow.Shape));
            return (grip, 1f - Track.Ease((Fist.position - grip).magnitude, Near, Far));
        }

        private static (Vector3, float) Reloading(Transform body, CrossbowModel crossbow, ReloadPlan plan, float time)
        {
            int i = plan.KeyAt(time);
            HandKey from = plan.Hand[i], to = plan.Hand[Mathf.Min(i + 1, plan.Hand.Length - 1)];
            float along = to.At > from.At ? Mathf.InverseLerp(from.At, to.At, time) : 0f;
            Vector3 At(Spot spot) => crossbow.Root.TransformPoint(plan.Place(spot, crossbow.Shape, time));
            if (from.Spot == Spot.Hip)
                return to.Spot == Spot.Hip ? (Vector3.zero, 0f) : (At(to.Spot), Track.Ease(along, 1f - Hand, 1f));
            if (to.Spot == Spot.Hip)
                return (At(from.Spot), 1f - Track.Ease(along, 0f, Hand));
            float s = Track.Ease(along, 0f, 1f);
            Vector3 arch = from.Spot != to.Spot ? body.TransformDirection(to.Bow) * (4f * s * (1f - s)) : Vector3.zero;
            return (Vector3.Lerp(At(from.Spot), At(to.Spot), s) + arch, 1f);
        }

        private void Bring(Vector3 fist)
        {
            Quaternion held = hand.rotation;
            Vector3 goal = fist - (Fist.position - hand.position), elbow = forearm.position, middle = (arm.position + hand.position) * 0.5f;
            TwoBoneIk.Solve(arm, forearm, hand, goal, elbow + (elbow - middle).normalized * 0.3f);
            hand.rotation = held;
        }
    }
}
