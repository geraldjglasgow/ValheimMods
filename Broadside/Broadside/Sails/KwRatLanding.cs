using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Where a climber on the ratlines is put down (<see cref="KwRatClimber"/>): on the deck inside the railing at the
    /// rigging's foot, where he stood when he took hold if that is near; or on the platform the rigging leads up to. A place
    /// counts when it has a floor of the ship (or the dock) under it and his body fits there (<see cref="KwClimbRoom"/>);
    /// with none, beside the mast's foot. Physics queries on the climbing player's own game.
    /// </summary>
    internal static class KwRatLanding
    {
        private const float Near = 3.5f, Down = 5f, Over = 0.4f;
        private static readonly float[] Inboard = { 0.7f, 0.9f, 1.15f, 1.45f, 1.8f, 2.2f, 2.7f };
        private static readonly float[] Along = { 0f, 0.45f, -0.45f, 0.9f, -0.9f };

        /// <summary>On the deck inside the railing at the rigging's foot; stood, where he took hold from (the carrier's frame), if anywhere aboard.</summary>
        public static Vector3 Deck(KwRatlines web, Player me, Vector3? stood)
        {
            Vector3 foot = web.World(web.Web.Middle(web.Web.Foot));
            if (stood != null)
            {
                Vector3 was = web.Carrier.TransformPoint(stood.Value) + Vector3.up * 0.03f;
                if ((was - foot).sqrMagnitude < Near * Near && KwClimbRoom.Fits(me, was))
                    return was;
            }
            Vector3 inward = web.Way(-web.Web.Out), along = web.Way(Vector3.right);
            inward = new Vector3(inward.x, 0f, inward.z).normalized;
            foreach (float into in Inboard)
            {
                foreach (float shift in Along)
                {
                    Vector3? spot = Standing(web, me, foot + inward * into + along * shift, foot.y);
                    if (spot != null)
                        return spot.Value;
                }
            }
            return web.World(new Vector3(0f, web.Web.Side * (web.Mast + 0.6f), 0.05f));
        }

        // The highest floor under a point, no higher than the rigging's foot, that he fits standing on; null with none. A
        // piece built aboard (a cannon, a chest) is no floor.
        private static Vector3? Standing(KwRatlines web, Player me, Vector3 at, float foot)
        {
            RaycastHit[] hits = Physics.RaycastAll(at + Vector3.up, Vector3.down, Down, me.m_placeRayMask, QueryTriggerInteraction.Ignore);
            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (RaycastHit hit in hits)
            {
                if (hit.normal.y < 0.7f || hit.point.y > foot + Over || hit.collider.GetComponentInParent<KwShipRider>() != null)
                    continue;
                Vector3 feet = hit.point + Vector3.up * 0.03f;
                if (KwClimbRoom.Fits(me, feet))
                    return feet;
            }
            return null;
        }

        /// <summary>On the platform the rigging leads up to, where the mast's own climb puts a player (<see cref="KwMastClimb"/>).</summary>
        public static Vector3 Top(KwRatlines web) => web.World(web.Floor ?? web.Web.Root(web.Web.High));
    }

    /// <summary>
    /// A player let go from the rigging: however far he drops, onto the deck, the ground or into the sea, he takes no harm,
    /// this one fall (the game counts a fall from the highest he was; held to a little over where he is until he lands).
    /// On the local player only, gone once he has landed.
    /// </summary>
    internal sealed class KwSoftLanding : MonoBehaviour
    {
        // The game hurts a fall of over 4 m; the least time watched (he still counts as standing just after a step off).
        private const float Most = 2.5f, Least = 0.4f, Longest = 12f;

        private Player me = null!;
        private float time;

        public static void On(Player player)
        {
            KwSoftLanding? had = player.GetComponent<KwSoftLanding>();
            KwSoftLanding made = had != null ? had : player.gameObject.AddComponent<KwSoftLanding>();
            (made.me, made.time) = (player, 0f);
            made.Hold();
        }

        private void FixedUpdate()
        {
            Hold();
            time += Time.fixedDeltaTime;
            bool down = me.IsOnGround() || me.IsSwimming() || me.IsAttached() || me.IsDead();
            if ((time > Least && down) || time > Longest)
                Destroy(this);
        }

        private void Hold() => me.m_maxAirAltitude = Mathf.Min(me.m_maxAirAltitude, me.transform.position.y + Most);
    }
}
