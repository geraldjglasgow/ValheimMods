using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// What is in a lift's way: someone under the platform, something built in the shaft, a cart that sticks out over the edge
    /// and would be caught by the floor above.
    /// </summary>
    public static class LiftSpace
    {
        /// <summary>How far above a head it holds still: others see a player a moment late, and it needs a little to stop.</summary>
        private const float Room = 0.7f;

        /// <summary>
        /// Those whose middle is outside the platform are pushed aside, not down: who waits at the edge does not stop it. The
        /// widest player or small animal has a radius of about half a metre.
        /// </summary>
        private const float Edge = 0.45f;

        private static readonly Collider[] found = new Collider[64];
        private static readonly int movers = LayerMask.GetMask("character", "character_net", "character_ghost", "character_noenv", "vehicle");
        private static readonly int built = LayerMask.GetMask("Default", "static_solid", "Default_small", "piece", "terrain");

        // The cart's corners in its own frame: its wheels, its back and the ends of its shafts.
        private static readonly Vector3[] cart =
        {
            new Vector3(0.95f, 0f, -0.13f), new Vector3(-0.95f, 0f, -0.13f), new Vector3(0.75f, 0f, -1.1f), new Vector3(-0.75f, 0f, -1.1f),
            new Vector3(0.65f, 0f, 2.2f), new Vector3(-0.65f, 0f, 2.2f),
        };

        /// <summary>Someone, or a cart, is under the platform and it is about to touch them.</summary>
        public static bool Under(Lift lift, float height)
        {
            float under = height + LiftShape.Under;
            if (under < 0.1f)
                return false;
            int count = Box(lift, 0f, under, lift.m_half - Edge, movers);
            for (int i = 0; i < count; i++)
            {
                if (!found[i].isTrigger && found[i].bounds.max.y - lift.transform.position.y > under - Room)
                    return true;
            }
            return false;
        }

        /// <summary>Something is built in the middle of the shaft between two heights. What only reaches in from its sides is not in the way.</summary>
        public static bool Built(Lift lift, float low, float high)
        {
            if (high - low < 0.05f)
                return false;
            int count = Box(lift, low, high, lift.m_half * 0.6f, built);
            for (int i = 0; i < count; i++)
            {
                if (!found[i].isTrigger && found[i].attachedRigidbody == null && found[i].GetComponentInParent<Lift>() != lift)
                    return true;
            }
            return false;
        }

        private static int Box(Lift lift, float low, float high, float half, int layers) =>
            Physics.OverlapBoxNonAlloc(lift.transform.TransformPoint(0f, (low + high) * 0.5f, 0f), new Vector3(half, (high - low) * 0.5f, half), found, lift.transform.rotation, layers);

        /// <summary>A cart stands on the platform, but not with all of it.</summary>
        public static bool CartOver(Lift lift, float height)
        {
            foreach (Vagon vagon in Vagon.m_instances)
            {
                if (vagon == null || Mathf.Abs(lift.transform.InverseTransformPoint(vagon.transform.position).y - height) > 1f)
                    continue;
                int on = 0;
                foreach (Vector3 corner in cart)
                    on += On(lift, vagon.transform.TransformPoint(corner)) ? 1 : 0;
                if (on < cart.Length && (on > 0 || On(lift, vagon.transform.position)))
                    return true;
            }
            return false;
        }

        private static bool On(Lift lift, Vector3 point)
        {
            Vector3 at = lift.transform.InverseTransformPoint(point);
            return Mathf.Abs(at.x) < lift.m_half + 0.05f && Mathf.Abs(at.z) < lift.m_half + 0.05f;
        }
    }
}
