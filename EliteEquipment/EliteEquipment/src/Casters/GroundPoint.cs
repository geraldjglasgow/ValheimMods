using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>The ground (terrain, rock or a built floor) under a point, for an effect drawn on the ground there.</summary>
    public static class GroundPoint
    {
        private const float Above = 0.5f;
        private const float Down = 6f;
        private const float FarDown = 60f;

        private static int mask;

        /// <summary>The first ground below the point (looked for from half a metre above it), else the point itself.</summary>
        public static Vector3 Below(Vector3 point) => Find(point, Above, Down, out Vector3 ground) ? ground : point;

        /// <summary>The ground under what the crosshair is on, or under the farthest point within reach that way.</summary>
        public static Vector3 Aimed(Player caster, float reach)
        {
            Vector3 from = caster.GetEyePoint();
            Vector3 point = from + Vector3.ClampMagnitude(TipSpawn.AimPoint(caster) - from, reach);
            return Find(point, Above, FarDown, out Vector3 ground) ? ground : point;
        }

        /// <summary>One step over the ground: false at something solid in the way, or where the ground rises or falls away too far.</summary>
        public static bool Step(ref Vector3 at, Vector3 step, float climb, float fall)
        {
            Vector3 from = at + Vector3.up * climb;
            if (Physics.Raycast(from, step, step.magnitude, Mask, QueryTriggerInteraction.Ignore) || !Find(at + step, climb, climb + fall, out Vector3 ground))
                return false;
            at = ground;
            return true;
        }

        private static int Mask => mask != 0 ? mask : mask = LayerMask.GetMask("Default", "static_solid", "terrain", "piece");

        private static bool Find(Vector3 point, float above, float down, out Vector3 ground)
        {
            bool found = Physics.Raycast(point + Vector3.up * above, Vector3.down, out RaycastHit hit, down, Mask, QueryTriggerInteraction.Ignore);
            ground = found ? hit.point : point;
            return found;
        }
    }
}
