using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A body's mass, centre of mass and turning, read and put back (set by hand, they stay as they are when a child's
    /// colliders join the body; put back all the same, so no rider ever changes how the ship floats).
    /// </summary>
    public readonly struct KwBodyMass
    {
        private readonly bool known;
        private readonly float mass;
        private readonly Vector3 centre, tensor;
        private readonly Quaternion tensorTurn;

        private KwBodyMass(Rigidbody body) =>
            (known, mass, centre, tensor, tensorTurn) = (true, body.mass, body.centerOfMass, body.inertiaTensor, body.inertiaTensorRotation);

        public static KwBodyMass Of(Rigidbody? body) => body != null ? new KwBodyMass(body) : default;

        public void Put(Rigidbody? body)
        {
            if (!known || body == null)
                return;
            (body.mass, body.centerOfMass, body.inertiaTensor, body.inertiaTensorRotation) = (mass, centre, tensor, tensorTurn);
        }
    }
}
