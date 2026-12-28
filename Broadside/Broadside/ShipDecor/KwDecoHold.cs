using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A lantern on a launched ship's mast or yard comes down with it: on the piece's owner, every two seconds, the spar it
    /// was seen on is looked for at its foot (<see cref="KwDecoAim"/>'s shapes, off once the spar has fallen); gone on two
    /// looks running, the lantern is destroyed the game's way and its recipe dropped, as a hammock comes down with its wall
    /// (<see cref="KwHammockHold"/>). One never seen on a spar (under a deck, on a post, placed freely) is left alone, and so
    /// is one whose ship is still being built or is not here. Nothing is sent but the game's own destroy.
    /// </summary>
    public sealed class KwDecoHold : MonoBehaviour
    {
        private const float Every = 2f, Reach = 0.12f;
        private const int Strikes = 2;
        private static readonly Collider[] touching = new Collider[8];
        private ZNetView? view;
        private bool held;
        private int strikes;

        private void Start()
        {
            view = GetComponent<ZNetView>();
            if (view != null && view.GetZDO() != null)
                InvokeRepeating(nameof(Look), Every + Random.value, Every);
        }

        private void Look()
        {
            KwShipRiders? ship = TryGetComponent(out KwShipRider rider) ? rider.On : null;
            if (ship == null || !ship.TryGetComponent(out KwShipBody body) || !body.Built)
            {
                (held, strikes) = (false, 0);
                return;
            }
            bool now = Spar(ship);
            held |= now;
            strikes = now || !held ? 0 : strikes + 1;
            if (strikes >= Strikes && view != null && view.IsValid() && view.IsOwner())
                Fall();
        }

        // A mast or yard of its ship at its foot, looked for where the ship's colliders are.
        private bool Spar(KwShipRiders ship)
        {
            (Vector3 at, Quaternion turn) = ship.Pose;
            Vector3 foot = KwShipRiderPose.Carry(ship.transform.position, ship.transform.rotation, at, turn, transform.position);
            int count = Physics.OverlapSphereNonAlloc(foot, Reach, touching, 1 << KwRigDamageBoxes.Layer);
            for (int i = 0; i < count; i++)
            {
                if (touching[i].TryGetComponent(out KwShipHitPart part) && (part.Kind == KwShipHitRouter.Mast || part.Kind == KwShipHitRouter.Yard))
                    return true;
            }
            return false;
        }

        private void Fall()
        {
            CancelInvoke(nameof(Look));
            Log.Info("Broadside: a lantern came down with the spar it hung on.");
            GetComponent<WearNTear>().Destroy(null, false);
        }
    }
}
