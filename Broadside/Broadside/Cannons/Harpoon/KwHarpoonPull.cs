using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A harpoon line's pull, plain numbers. It is slack up to its length; past that it draws tight over
    /// <see cref="Smooth"/> metres, gently at first (the square of the way, as the game's own harpoon,
    /// <c>SE_Harpooned</c>), draws the creature toward the ship and the ship toward the creature, and parts when it is
    /// stretched past its tier's <see cref="KwHarpoonTier.Break"/>. The creature is drawn at a speed (the game sets a
    /// creature's own speed afresh each physics step, so a pull is a speed added to it that step); the ship by a force, so
    /// a small boat is towed along and a big ship barely feels it.
    /// </summary>
    public static class KwHarpoonPull
    {
        /// <summary>Metres past its length over which the line draws tight; the shortest it is reeled to.</summary>
        public const float Smooth = 2f, Shortest = 4f;

        /// <summary>The most a line speeds a ship up, m/s a second, however small the ship.</summary>
        public const float MostPush = 1.2f;

        /// <summary>The share of its stretch to breaking past which it cannot be reeled in further.</summary>
        public const float ReelStrain = 0.5f;

        /// <summary>How tight the line is, 0 to 1, stretched so far past its length.</summary>
        public static float Taut(float stretch)
        {
            float share = Mathf.Clamp01(stretch / Smooth);
            return share * share;
        }

        /// <summary>How fast the creature is drawn toward the ship, m/s.</summary>
        public static float Creature(KwHarpoonTier tier, float stretch) => tier.Draw * Taut(stretch);

        /// <summary>How hard the ship is pulled toward the creature, newtons.</summary>
        public static float Ship(KwHarpoonTier tier, float stretch, float mass) => Mathf.Min(tier.Force, MostPush * mass) * Taut(stretch);

        public static bool Parts(KwHarpoonTier tier, float stretch) => stretch > tier.Break;

        /// <summary>
        /// The line's length after reeling for a moment: any slack is taken up at once (to a metre), then it comes in at
        /// its tier's speed while it is not strained, never shorter than <see cref="Shortest"/>.
        /// </summary>
        public static float Reeled(KwHarpoonTier tier, float length, float distance, float dt)
        {
            float held = Mathf.Min(length, distance + 1f);
            if (distance - held > tier.Break * ReelStrain)
                return Mathf.Max(Shortest, held);
            return Mathf.Max(Shortest, held - tier.Reel * dt);
        }
    }
}
