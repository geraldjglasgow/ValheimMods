using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The launched ship a fitting rides now, looked at a couple of times a second: its riders' list, the game's ship and
    /// whether it is built (its boxes and its float there). A small part of each fitting's own component, not a component.
    /// </summary>
    public sealed class KwAboardShip
    {
        private const float Every = 0.5f;
        private readonly Component piece;
        private float next;

        public KwAboardShip(Component piece) => this.piece = piece;

        /// <summary>The ship it rides in this game's scene; null on none, or while that ship is not loaded or built here.</summary>
        public KwShipRiders? On { get; private set; }

        public Ship? Game { get; private set; }

        /// <summary>Its ship looked at when due; true when it has come aboard another, or left its ship, since the last look.</summary>
        public bool Look()
        {
            if (Time.time < next)
                return false;
            next = Time.time + Every;
            KwShipRiders? on = piece.TryGetComponent(out KwShipRider rider) ? rider.On : null;
            if (on != null && (on.Zdo == null || !on.TryGetComponent(out KwShipBody body) || !body.Built))
                on = null;
            if (on == On)
                return false;
            (On, Game) = (on, on != null ? on.GetComponent<Ship>() : null);
            return true;
        }

        /// <summary>Whether this game runs its ship's physics now.</summary>
        public bool Mine => Game != null && Game.m_nview != null && Game.m_nview.IsValid() && Game.m_nview.IsOwner() && Game.m_body != null;

        /// <summary>Whether the local player is aboard its ship.</summary>
        public bool Carries(Player? player) => player != null && Game != null && Game.IsPlayerInBoat(player);
    }
}
