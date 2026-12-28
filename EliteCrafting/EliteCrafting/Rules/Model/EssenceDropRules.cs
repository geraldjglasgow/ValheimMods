using System;
using System.Collections.Generic;

namespace EliteCrafting.Rules
{
    /// <summary>
    /// <c>drops.essences</c> (drops.md section 15): what starred and mutated creatures and bosses drop to steer a rune
    /// with. A plain creature and a chest never drop essence.
    /// </summary>
    public sealed class EssenceDropRules
    {
        /// <summary>Percent per star.</summary>
        public float StarChance { get; internal set; } = 20f;

        /// <summary>Percent more for a mutated creature (Elite Creatures Reborn).</summary>
        public float MutationChance { get; internal set; } = 20f;

        /// <summary>How many kinds a boss drops; one more per star, at most every kind.</summary>
        public int BossKinds { get; internal set; } = 2;

        /// <summary>How many of a kind one drop holds, by tier (8 entries).</summary>
        public IReadOnlyList<float> Amount { get; internal set; } = new[] { 1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f };

        /// <summary>The chance, in percent, that a creature that is no boss drops an essence.</summary>
        public float ChanceFor(int stars, bool mutated) =>
            Math.Min(100f, Math.Max(0, stars) * StarChance + (mutated ? MutationChance : 0f));

        public int AmountAt(int tier) =>
            tier >= 1 && tier <= Amount.Count ? (int)Math.Round(Amount[tier - 1], MidpointRounding.AwayFromZero) : 0;
    }
}
