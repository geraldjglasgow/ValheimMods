using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A launched ship's own solid shape felt out by rays, in the ship's frame, on whatever peer asks (its boxes are on every
    /// peer, a dedicated server too): where its stem stands at a height, how far out its side is, where the top of its side
    /// (its railing or sheer) runs. The rays run through the ship as its body stands; hits on anything built aboard, on
    /// triggers and on other things are passed over. A few rays when a fitting is placed or comes aboard, never each frame.
    /// </summary>
    public static class KwHullProbe
    {
        private static readonly RaycastHit[] hits = new RaycastHit[32];

        /// <summary>The nearest hit on the ship's own boxes along a ray in its frame, as a point in its frame; null for none.</summary>
        public static Vector3? Hit(KwShipRiders ship, Vector3 from, Vector3 way, float far)
        {
            (Vector3 at, Quaternion turn) = ship.Pose;
            Vector3 start = at + turn * from, along = turn * way.normalized;
            int count = Physics.RaycastNonAlloc(start, along, hits, far, 1 << Layer, QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance < nearest && Own(ship, hits[i].collider))
                    nearest = hits[i].distance;
            }
            return nearest < float.MaxValue ? from + way.normalized * nearest : (Vector3?)null;
        }

        private static int layer = -1;

        private static int Layer => layer >= 0 ? layer : layer = LayerMask.NameToLayer("vehicle");

        private static bool Own(KwShipRiders ship, Collider? collider)
        {
            if (collider == null || collider.attachedRigidbody == null || collider.attachedRigidbody.transform != ship.transform)
                return false;
            Piece? piece = collider.GetComponentInParent<Piece>();
            return piece == null || piece.transform == ship.transform;
        }

        /// <summary>How far forward the stem stands at a height on the centre line; null when nothing is met there.</summary>
        public static float? Stem(KwShipRiders ship, float height, float length) =>
            Hit(ship, new Vector3(0f, height, length), Vector3.back, 2f * length)?.z;

        /// <summary>How far out the hull's side is at a height and a place along the ship; null when nothing is met there.</summary>
        public static float? Side(KwShipRiders ship, float side, float height, float z)
        {
            Vector3? hit = Hit(ship, new Vector3(side * 12f, height, z), new Vector3(-side, 0f, 0f), 12f);
            return hit.HasValue ? Mathf.Abs(hit.Value.x) : (float?)null;
        }

        /// <summary>
        /// The top of the ship's side abreast of a place on its deck: going out from it, the last thing met from above before
        /// open water, within a reach; null when the side is not reached.
        /// </summary>
        public static Vector3? Rail(KwShipRiders ship, Vector3 deck, float side, float reach)
        {
            Vector3? last = null;
            for (float o = 0f; o <= reach; o += 0.06f)
            {
                Vector3? top = Hit(ship, new Vector3(deck.x + side * o, deck.y + 2f, deck.z), Vector3.down, 2.3f);
                if (top == null)
                    return last;
                last = top;
            }
            return null;
        }
    }
}
