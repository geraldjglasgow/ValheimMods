using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A tow rope's pull and a towed boat's own way through the water, plain numbers. The rope is slack up to its length;
    /// stretched, it speeds the boat toward the cleat as a spring that never pushes, damped as the two part
    /// (<see cref="Speedup"/>, m/s a second whatever the boat weighs); the towing ship feels the same pull back by the
    /// boat's weight. A towed boat with nobody aboard is not braked to a stop as the game brakes an empty ship: it keeps its
    /// way and loses it to the water, little along its keel, much across it.
    /// </summary>
    public static class KwTowPull
    {
        /// <summary>The rope's shortest and longest; how far it stretches before it parts; how near a boat must lie to be taken in tow.</summary>
        public const float Shortest = 5f, Longest = 10f, Break = 6f, Near = 14f;

        private const float Stiff = 5f, Damped = 3.5f, Most = 9f, Along = 0.12f, AlongSquare = 0.025f, Across = 2.5f, Swing = 1.2f;

        /// <summary>How fast the rope speeds the boat toward the cleat, stretched so far, the two parting at so many m/s.</summary>
        public static float Speedup(float stretch, float parting) =>
            stretch <= 0f ? 0f : Mathf.Clamp(Stiff * stretch + Damped * parting, 0f, Most);

        /// <summary>A towed, empty boat's level velocity after a moment in the water, from what it was; `forward` its level heading.</summary>
        public static Vector3 Way(Vector3 velocity, Vector3 forward, float dt)
        {
            float along = Vector3.Dot(velocity, forward);
            Vector3 across = new Vector3(velocity.x, 0f, velocity.z) - forward * along;
            float kept = Mathf.Clamp01(1f - (Along + AlongSquare * Mathf.Abs(along)) * dt);
            return forward * (along * kept) + across * Mathf.Clamp01(1f - Across * dt);
        }

        /// <summary>The share of its swing about the upright a towed boat keeps over a moment.</summary>
        public static float Swung(float dt) => Mathf.Clamp01(1f - Swing * dt);
    }
}
