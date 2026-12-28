using System;
using System.Collections.Generic;
using EliteCrafting.Rules;

namespace EliteCrafting.Loot
{
    /// <summary>
    /// Which essence each of Elite Creatures Reborn's mutations gives up (ecr-integration.md section 5b): what made the
    /// creature hard is what it leaves. Read from <c>ecr_mask</c>, one bit per mutation in the order of ECR's
    /// <c>Traits/Mutation.cs</c>, whose numbers are saved in worlds and never change; a mutation added there later has no
    /// row here and gives a random kind until it gets one.
    /// </summary>
    internal static class EcrMutations
    {
        private static readonly string[] Kinds =
        {
            EssenceKinds.Swiftness,   // 0 Mad
            EssenceKinds.Guard,       // 1 Bloated
            EssenceKinds.Swiftness,   // 2 Cloaked
            EssenceKinds.Might,       // 3 Splintering
            EssenceKinds.Guard,       // 4 Leeching
            EssenceKinds.Guard,       // 5 Warding
            EssenceKinds.Guard,       // 6 Plated
            EssenceKinds.Elements,    // 7 Miasmic
            EssenceKinds.Might,       // 8 Devouring
            EssenceKinds.Fortune,     // 9 Thieving
            EssenceKinds.Fortune,     // 10 Gilded
            EssenceKinds.Swiftness,   // 11 Blinking
            EssenceKinds.Swiftness,   // 12 Relentless
            EssenceKinds.Guard,       // 13 Juggernaut
            EssenceKinds.Elements,    // 14 Screecher
            EssenceKinds.Elements,    // 15 Frostbound
            EssenceKinds.Swiftness,   // 16 Mudbound
            EssenceKinds.Might,       // 17 Corrodent
            EssenceKinds.Fortune,     // 18 Cloning
            EssenceKinds.Might,       // 19 Piercing
            EssenceKinds.Might,       // 20 Howling
            EssenceKinds.Swiftness,   // 21 Binding
            EssenceKinds.Elements,    // 22 Flamebound
        };

        /// <summary>The kind of one of the creature's mutations, at random when it has several; null when none has a kind.</summary>
        public static string? KindOf(int mask, Random random)
        {
            List<string> kinds = new List<string>();
            for (int bit = 0; bit < Kinds.Length; bit++)
            {
                if ((mask & (1 << bit)) != 0)
                {
                    kinds.Add(Kinds[bit]);
                }
            }
            return kinds.Count == 0 ? null : kinds[random.Next(kinds.Count)];
        }
    }
}
