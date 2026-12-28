using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Where a sea chest stands snug (<see cref="KwChestSnug"/>), plain arithmetic, checked offline. By another chest, in that
    /// chest's frame (Unity's: x along it, z out of its front): plinth to plinth at either end with their backs in one line,
    /// back to back, or square on the lid of one that stacks. By a wall: its back to it, square to it.
    /// </summary>
    public static class KwChestBeside
    {
        /// <summary>How near a chest has to be brought to a place to take it (m), and how nearly turned to it (degrees); the gap left.</summary>
        public const float Reach = 0.45f, Turned = 40f, Gap = 0.004f;

        /// <summary>
        /// The snug place nearest a chest held at this pose by one standing at that, or false when none is in reach: its place
        /// and turn in the world.
        /// </summary>
        public static bool Place(KwChestSpec other, Vector3 otherAt, Quaternion otherTurn, KwChestSpec held, ref Vector3 at, ref Quaternion turn, ref float best)
        {
            Quaternion back = KwShipRiderPose.Inverse(otherTurn);
            Vector3 here = back * (at - otherAt), way = back * (turn * Vector3.forward);
            float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, along = (other.Wide + held.Wide) / 2f + Gap, behind = (held.Deep - other.Deep) / 2f;
            (Vector3 At, float Yaw)[] places =
            {
                (new Vector3(along, 0f, behind), 0f), (new Vector3(-along, 0f, behind), 0f),
                (new Vector3(0f, 0f, -(other.Deep + held.Deep) / 2f - Gap), 180f), (new Vector3(0f, other.Tall, 0f), 0f),
            };
            bool found = false;
            for (int i = 0; i < (other.Stacks && held.Stacks ? 4 : 3); i++)
            {
                float far = (places[i].At - here).magnitude;
                if (far >= best || Mathf.Abs(Mathf.DeltaAngle(yaw, places[i].Yaw)) > Turned)
                    continue;
                (best, found) = (far, true);
                (at, turn) = (otherAt + otherTurn * places[i].At, places[i].Yaw == 0f ? otherTurn : otherTurn * new Quaternion(0f, 1f, 0f, 0f));
            }
            return found;
        }

        /// <summary>
        /// A chest held at this pose set back against a wall through a point with this way out of it, square to it; false when the
        /// wall leans too far, or the chest is turned too far from it.
        /// </summary>
        public static bool Against(Vector3 wall, Vector3 outward, float deep, ref Vector3 at, ref Quaternion turn)
        {
            if (Mathf.Abs(outward.y) > 0.35f)
                return false;
            Vector3 way = new Vector3(outward.x, 0f, outward.z).normalized, front = turn * Vector3.forward;
            if (Vector3.Dot(way, new Vector3(front.x, 0f, front.z).normalized) < Mathf.Cos(Turned * Mathf.Deg2Rad))
                return false;
            float half = Mathf.Atan2(way.x, way.z) / 2f;
            turn = new Quaternion(0f, Mathf.Sin(half), 0f, Mathf.Cos(half));
            at += way * (deep / 2f + Gap - Vector3.Dot(at - wall, way));
            return true;
        }
    }
}
