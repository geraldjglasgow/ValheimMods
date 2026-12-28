using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A climber's short way onto the ratlines or off them (<see cref="KwRatClimber"/>), in the frame of what carries them:
    /// from where he is to where he goes, eased, a little higher on the way so he clears the railing, longer for a longer
    /// way.
    /// </summary>
    internal sealed class KwRatGlide
    {
        private const float Speed = 4.5f, Shortest = 0.28f, Longest = 0.8f;

        private readonly Vector3 from, to;
        private readonly Quaternion turn, facing;
        private readonly float lift, total;
        private float time;

        public KwRatGlide(Transform climber, Vector3 to, Quaternion facing, float lift)
        {
            (from, turn, this.to, this.facing, this.lift) = (climber.localPosition, climber.localRotation, to, facing, lift);
            total = Mathf.Clamp((to - from).magnitude / Speed, Shortest, Longest);
        }

        /// <summary>His place and turn a step later, and whether he is there.</summary>
        public (Vector3 At, Quaternion Turn, bool There) Step(float dt)
        {
            time += dt;
            float share = Mathf.Clamp01(time / total), eased = Mathf.SmoothStep(0f, 1f, share);
            Vector3 at = Vector3.Lerp(from, to, eased) + new Vector3(0f, lift * Mathf.Sin(Mathf.PI * share), 0f);
            return (at, Quaternion.Slerp(turn, facing, eased), share >= 1f);
        }
    }
}
