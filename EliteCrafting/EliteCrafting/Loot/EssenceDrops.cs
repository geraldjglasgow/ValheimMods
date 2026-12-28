using System;
using System.Collections.Generic;
using EliteCrafting.Rules;

namespace EliteCrafting.Loot
{
    /// <summary>
    /// The essences a death drops (drops.md section 15, user decision 2026-12-25: "Essence comes from hard creatures"), as a
    /// pure function like the rest of <see cref="LootPlanner"/>: a creature with stars or a mutation has a chance at one
    /// kind, its mutation's own (<see cref="EcrMutations"/>) or a random one; a boss always drops several different kinds,
    /// more with stars. One drop holds what one use costs on gear of the creature's biome. A plain creature and a chest
    /// drop none.
    /// </summary>
    internal static class EssenceDrops
    {
        public static void Add(DropRules drops, in LootInput input, Random random, LootPlan plan)
        {
            int amount = drops.Essences.AmountAt(plan.Tier);
            if (!input.EssencesOn || input.Source == LootSource.Chest || amount <= 0)
            {
                return;
            }
            if (plan.IsBoss)
            {
                AddBoss(drops.Essences.BossKinds + Math.Max(0, input.Stars), amount, random, plan);
            }
            else if (random.NextDouble() * 100.0 < drops.Essences.ChanceFor(input.Stars, input.Ecr.Mutations != 0))
            {
                string kind = EcrMutations.KindOf(input.Ecr.Mutations, random) ?? Any(EssenceKinds.All, random);
                plan.Essences.Add(new EssenceDrop(kind, amount));
            }
        }

        // Different kinds each, at most all of them.
        private static void AddBoss(int kinds, int amount, Random random, LootPlan plan)
        {
            List<string> left = new List<string>(EssenceKinds.All);
            for (int i = 0; i < kinds && left.Count > 0; i++)
            {
                string kind = Any(left, random);
                left.Remove(kind);
                plan.Essences.Add(new EssenceDrop(kind, amount));
            }
        }

        private static string Any(IReadOnlyList<string> kinds, Random random) => kinds[random.Next(kinds.Count)];
    }

    /// <summary>One essence kind (<see cref="EssenceKinds"/>) and how many of it drop.</summary>
    public readonly struct EssenceDrop
    {
        public EssenceDrop(string kind, int amount)
        {
            Kind = kind;
            Amount = amount;
        }

        public string Kind { get; }
        public int Amount { get; }
    }
}
