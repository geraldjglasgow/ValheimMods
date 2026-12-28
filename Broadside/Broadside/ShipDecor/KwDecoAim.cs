using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What the placing player's aim means for a ship decoration in hand: the game's own placement ray once more for the
    /// collider it met (a railing's box known by its name on a launched ship), and, for one that goes on a mast or hangs from
    /// a yard, the ship's spars, whose hit shapes are on a layer no building ray meets (<see cref="KwRigDamageBoxes"/>). A
    /// yard that swings with a boom is passed over, since a piece riding the ship would not swing with it. On a ship every
    /// point is carried to where it is drawn (<see cref="KwShipRiders.Shown"/>). Local, only while such a piece is in hand.
    /// </summary>
    public static class KwDecoAim
    {
        private const float Reach = 50f, Thicker = 0.03f;

        // Hung over the side from the deck: how far below what is aimed at, how near the edge that must be, and half the
        // height the side's lean is felt over.
        private const float Below = 0.15f, Edge = 0.7f, Tilt = 0.1f;
        private const string RailName = "rail";
        private static readonly RaycastHit[] hits = new RaycastHit[24];

        /// <summary>
        /// The surface aimed at; null for none in reach. <paramref name="ship"/>: the launched ship it is part of, when the aim
        /// met one of its spars, which the game's own ray had passed.
        /// </summary>
        public static KwDecoSurface? Of(Player player, KwDecoMount mount, bool found, Vector3 point, Vector3 normal, out KwShipRiders? ship)
        {
            ship = null;
            if (GameCamera.instance == null)
                return null;
            Transform eye = GameCamera.instance.transform;
            float nearest = found ? Vector3.Distance(eye.position, point) + 0.02f : Reach;
            if ((mount == KwDecoMount.Mast || mount == KwDecoMount.Ceiling) && Spar(player, eye, mount, nearest, out RaycastHit spar))
            {
                ship = spar.collider.attachedRigidbody.GetComponent<KwShipRiders>();
                return Round(ship, (CapsuleCollider)spar.collider, spar);
            }
            if (!found)
                return null;
            KwDecoSurface surface = Frame(KwShipRiderAim.Ship);
            (surface.At, surface.Normal) = (point, normal);
            if (mount == KwDecoMount.Rail && Physics.Raycast(eye.position, eye.forward, out RaycastHit hit, Reach, player.m_placeRayMask))
                Railing(ref surface, hit);
            if (mount == KwDecoMount.Side && KwShipRiderAim.Ship != null)
                Overboard(KwShipRiderAim.Ship, ref surface);
            return surface;
        }

        // The up and heading of what is aimed at: the ship as it is drawn, or the world.
        private static KwDecoSurface Frame(KwShipRiders? ship)
        {
            if (ship == null)
                return new KwDecoSurface { Up = Vector3.up, Heading = Vector3.forward };
            Transform drawn = ship.transform;
            return new KwDecoSurface { Up = drawn.up, Heading = drawn.forward, Ship = true, Middle = drawn.position };
        }

        // The nearest mast (or level yard) of a launched ship on the aim, nearer than what the game's ray met and within reach.
        private static bool Spar(Player player, Transform eye, KwDecoMount mount, float nearest, out RaycastHit best)
        {
            best = default;
            if (KwShipRiders.Loaded.Count == 0)
                return false;
            string kind = mount == KwDecoMount.Mast ? KwShipHitRouter.Mast : KwShipHitRouter.Yard;
            int count = Physics.RaycastNonAlloc(eye.position, eye.forward, hits, nearest, 1 << KwRigDamageBoxes.Layer);
            float reach = player.m_maxPlaceDistance + 1f;
            bool any = false;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = hits[i];
                if (any && hit.distance >= best.distance || Vector3.Distance(player.m_eye.position, hit.point) > reach || !Fixed(hit.collider, kind))
                    continue;
                (best, any) = (hit, true);
            }
            return any;
        }

        private static bool Fixed(Collider collider, string kind) =>
            collider is CapsuleCollider && collider.attachedRigidbody != null && collider.TryGetComponent(out KwShipHitPart part) && part.Kind == kind &&
            part.Part < KwRigSpar.Boom && collider.attachedRigidbody.TryGetComponent(out KwShipRiders _);

        // A spar as its hit shape has it: a capsule along its own z, a little thicker than the spar.
        private static KwDecoSurface Round(KwShipRiders ship, CapsuleCollider capsule, RaycastHit hit)
        {
            KwDecoSurface surface = Frame(ship);
            (surface.At, surface.Normal) = ship.Shown(hit.point, hit.normal);
            Transform at = capsule.transform;
            Vector3 way = at.forward;
            surface.SparWay = way;
            surface.SparMiddle = at.position + way * Vector3.Dot(surface.At - at.position, way);
            surface.SparRadius = Mathf.Max(0.03f, capsule.radius - Thicker);
            return surface;
        }

        // From the deck nobody can aim at the outside of the hull (seen in game 2026-12-28): the top or the inside of the ship's
        // side aimed at, close by its edge, is the outside below it, square out of the planking there.
        private static void Overboard(KwShipRiders ship, ref KwDecoSurface surface)
        {
            Transform drawn = ship.transform;
            Vector3 at = drawn.InverseTransformPoint(surface.At), facing = drawn.InverseTransformDirection(surface.Normal);
            float side = at.x < 0f ? -1f : 1f, high = at.y - Below;
            if (facing.x * side > 0.5f || !(KwHullProbe.Side(ship, side, high, at.z) is float half) || half - Mathf.Abs(at.x) > Edge)
                return;
            float lean = (KwHullProbe.Side(ship, side, high + Tilt, at.z) ?? half) - (KwHullProbe.Side(ship, side, high - Tilt, at.z) ?? half);
            surface.At = drawn.TransformPoint(new Vector3(side * half, high, at.z));
            surface.Normal = drawn.TransformDirection(new Vector3(side * 2f * Tilt, -lean, 0f).normalized);
        }

        // A launched ship's railing box, its length along its own z: the line along its top's middle, kept off its ends.
        private static void Railing(ref KwDecoSurface surface, RaycastHit hit)
        {
            if (hit.collider.name != RailName || !(hit.collider is BoxCollider box) || !surface.Ship)
                return;
            Transform at = box.transform;
            Vector3 local = at.InverseTransformPoint(surface.At), half = box.size / 2f;
            local.z = Mathf.Clamp(local.z, -half.z, half.z);
            (surface.RailTop, surface.RailWay) = (at.TransformPoint(new Vector3(0f, half.y, local.z)), at.forward);
        }
    }
}
