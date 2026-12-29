using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// Looks after whoever rides a moving platform. The physics carries them; two things are left to do. Whoever stands half
    /// over the edge is eased inwards before the floor above would catch them, on the peer that owns them. And
    /// other players and animals, whose places arrive a moment late, are drawn standing on the platform instead of
    /// sinking into it or hovering over it.
    /// </summary>
    public static class LiftRiders
    {
        // Metres a second: gently for one who stands, faster than a run for one who walks out under the floor.
        private const float Gentle = 3f, Firm = 9f, Near = 0.8f, HeadRoom = 0.6f;

        /// <summary>On the owner of each rider, while the platform moves near the upper floor.</summary>
        public static void Ease(LiftCar car, float half)
        {
            float top = Mathf.Max(car.Run.From, car.Run.To);
            foreach (Character rider in Character.GetAllCharacters())
            {
                if (rider == null || !rider.IsOwner() || rider.IsAttached() || !Rides(car, rider, half, out Vector3 at))
                    continue;
                // The floor above is thinner than half a metre; below it by more than their height there is nothing to be caught on.
                if (car.Height > top - 0.02f || car.Height + rider.GetHeight() < top - HeadRoom)
                    continue;
                float room = Mathf.Max(0f, half - rider.GetRadius() - 0.03f);
                Vector3 inside = new Vector3(Mathf.Clamp(at.x, -room, room), at.y, Mathf.Clamp(at.z, -room, room));
                float step = (rider.GetMoveDir().sqrMagnitude > 0.01f ? Firm : Gentle) * Time.fixedDeltaTime;
                if (inside != at)
                    rider.m_body.position += car.transform.TransformVector(Vector3.MoveTowards(at, inside, step) - at);
            }
        }

        /// <summary>For those another peer owns, on this screen: feet on the deck, at this height of the world.</summary>
        public static void Stand(LiftCar car, float half, float deck)
        {
            foreach (Character rider in Character.GetAllCharacters())
            {
                if (rider == null || rider.IsOwner() || rider.m_animator == null || !Rides(car, rider, half, out _) || !rider.m_animator.GetBool(Character.s_onGround))
                    continue;
                Vector3 at = rider.transform.position;
                rider.transform.position = new Vector3(at.x, deck, at.z);
            }
        }

        // Whose middle is over the platform. Who stands on the floor beside the shaft is not taken for a rider as it passes.
        private static bool Rides(LiftCar car, Character rider, float half, out Vector3 at)
        {
            at = car.transform.InverseTransformPoint(rider.transform.position);
            return Mathf.Abs(at.x) < half && Mathf.Abs(at.z) < half && Mathf.Abs(at.y - car.Height - LiftShape.Top) < Near;
        }
    }
}
