using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Where a climber's hands and feet are on the ratlines (<see cref="KwRatWeb"/>), from his height up them alone, so every
    /// screen that sees him there places them alike and nothing is sent. Each hand and foot rests on its rung while he rises
    /// past it and then steps up two (down two as he comes down), the left foot and right hand together, then the right foot
    /// and left hand: the left foot and right hand take every other rung, the right foot and left hand the ones between. Pure.
    /// </summary>
    public static class KwRatGait
    {
        // The share of each step's cycle a limb is moving in; how far off the web it is lifted between two rungs.
        private const float Swing = 0.45f, Lift = 0.1f;

        // How far over the climber's feet's height a foot's and a hand's lowest rung is about, in rungs.
        private const float FootLead = 0.4f, HandLead = 4.4f;

        // How far to each side of the web's middle a foot and a hand go, where it is wide enough.
        private const float FootAside = 0.12f, HandAside = 0.2f;

        /// <summary>Where between two rungs a climber's feet's height is with every hand and foot at rest on one, in rungs.</summary>
        public const float Still = -0.35f;

        /// <summary>The height nearest a climber's, on the way he was going (0: either), where he hangs still with every hand and foot on a rung.</summary>
        public static float Rest(KwRatWeb web, float z, float way)
        {
            float x = (z - web.Rung(0)) / web.Pitch - Still;
            float rung = way > 0f ? Mathf.Ceil(x - 0.05f) : way < 0f ? Mathf.Floor(x + 0.05f) : Mathf.Round(x);
            return Mathf.Clamp(web.Rung(0) + (rung + Still) * web.Pitch, web.Low, web.High);
        }

        /// <summary>A foot's place on its rung with the climber's feet at a height (the web's kit axes).</summary>
        public static Vector3 Foot(KwRatWeb web, float z, bool right) => Limb(web, z, right, right ? 1 : 0, FootLead, FootAside);

        /// <summary>A hand's place on its rung.</summary>
        public static Vector3 Hand(KwRatWeb web, float z, bool right) => Limb(web, z, right, right ? 0 : 1, HandLead, HandAside);

        // A limb that takes every other rung, the odd ones or the even, a lead over the climber's height.
        private static Vector3 Limb(KwRatWeb web, float z, bool right, int odd, float lead, float aside)
        {
            float turn = ((z - web.Rung(0)) / web.Pitch + lead + 1f - odd) / 2f, step = Mathf.Floor(turn);
            float moved = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((turn - step - (1f - Swing)) / Swing));
            int rung = 2 * (int)step + odd;
            float off = (right ? -web.Side : web.Side) * aside;
            Vector3 from = web.Hold(rung, off), to = web.Hold(rung + 2, off);
            return Vector3.Lerp(from, to, moved) + web.Out * (Lift * Mathf.Sin(Mathf.PI * moved) * ((to - from).sqrMagnitude > 0.01f ? 1f : 0f));
        }
    }
}
