using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a climb on the ratlines keeps an eye on (<see cref="KwRatClimber"/>): the web itself, found again when a sea edit
    /// has tied its mast's ropes on again, and waited for a moment while they are; and why the climber must let go now (the
    /// mast shot down, the ship over on its side or going under).
    /// </summary>
    internal sealed class KwRatWatchful
    {
        // How long ropes being tied on again are waited for; how often the sea's height is looked at; how deep his feet may be
        // under it; how far over the ship may lean (its own up's height).
        private const float Patience = 3f, Look = 0.25f, Deep = 1f, Over = 0.3f;

        private readonly Transform carrier;
        private readonly int index;
        private readonly float side;
        private readonly bool afloat;
        private float missing, looked;

        public KwRatWatchful(KwRatlines web)
        {
            (carrier, index, side) = (web.Carrier, web.Index, web.Web.Side);
            afloat = carrier.GetComponent<Ship>() != null;
        }

        /// <summary>Whether the web has been gone for longer than tying its ropes on again takes.</summary>
        public bool Gone => missing > Patience;

        /// <summary>The web climbed, or the one in its place when its ropes were made again; null while there is none.</summary>
        public KwRatlines? Web(KwRatlines? web, float dt)
        {
            KwRatlines? now = web != null && web.isActiveAndEnabled ? web : KwRatlines.Find(carrier, index, side);
            missing = now != null ? 0f : missing + dt;
            return now;
        }

        /// <summary>Why the climber must let go where he is, in words; null while he need not.</summary>
        public string? Lost(KwRatlines? web, Player me, float dt)
        {
            if (web != null && !web.Standing)
                return "The rigging comes down with its mast!";
            if (!afloat)
                return null;
            if (carrier.up.y < Over)
                return "The ship is going over!";
            looked += dt;
            if (looked < Look)
                return null;
            looked = 0f;
            Vector3 feet = me.transform.position;
            return Floating.GetLiquidLevel(feet) - feet.y > Deep ? "The rigging is under water" : null;
        }
    }
}
