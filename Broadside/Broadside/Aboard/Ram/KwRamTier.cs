using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>One biome's ram, as plain data: its look, its recipe, its health and how hard it strikes at a good speed.</summary>
    public sealed class KwRamTier
    {
        public KwRamTier(KwAboardTier tier, string metal, float damage, float health, params (string Item, int Amount)[] cost) =>
            (Tier, Metal, Damage, Health, Cost) = (tier, metal, damage, health, cost);

        public KwAboardTier Tier { get; }
        public string Metal { get; }

        /// <summary>Its damage to a creature by a 20 t ship at <see cref="KwRamBlow.Good"/> (<see cref="KwRamBlow"/>).</summary>
        public float Damage { get; }
        public float Health { get; }
        public (string Item, int Amount)[] Cost { get; }

        public string Id => KwRams.Id + Tier.Id;
        public string Label => Metal + " ram";
    }

    /// <summary>The rams, one a biome, each harder than the last.</summary>
    public static class KwRamTiers
    {
        public static readonly IReadOnlyList<KwRamTier> All = new[]
        {
            new KwRamTier(KwAboardTiers.Meadows, "Flint-shod", 40f, 400f, ("Wood", 20), ("Flint", 10), ("LeatherScraps", 8)),
            new KwRamTier(KwAboardTiers.BlackForest, "Bronze", 65f, 600f, ("RoundLog", 10), ("FineWood", 10), ("Bronze", 8)),
            new KwRamTier(KwAboardTiers.Swamp, "Iron", 95f, 850f, ("ElderBark", 20), ("Iron", 12), ("Chain", 1)),
            new KwRamTier(KwAboardTiers.Mountains, "Silver", 125f, 1100f, ("FineWood", 20), ("Silver", 12), ("Obsidian", 6)),
            new KwRamTier(KwAboardTiers.Plains, "Black metal", 160f, 1400f, ("FineWood", 20), ("BlackMetal", 14), ("Tar", 6)),
            new KwRamTier(KwAboardTiers.Mistlands, "Carapace", 200f, 1750f, ("YggdrasilWood", 20), ("Carapace", 12), ("Eitr", 4)),
            new KwRamTier(KwAboardTiers.Ashlands, "Flametal", 245f, 2100f, ("Blackwood", 20), ("FlametalNew", 12), ("CharredBone", 6)),
            new KwRamTier(KwAboardTiers.DeepNorth, "Bloodgold", 295f, 2500f, ("Frostwood", 20), ("Gold", 12), ("FrostCore", 2)),
        };

        /// <summary>A ram by its prefab's name; null for any other piece.</summary>
        public static KwRamTier? Of(string prefab)
        {
            foreach (KwRamTier tier in All)
            {
                if (KwAboard.Prefix + tier.Id == prefab)
                    return tier;
            }
            return null;
        }
    }

    /// <summary>
    /// How hard a ram strikes, plain numbers: its tier's damage times how fast the two close against a good speed (to the
    /// power 1.5, at most <see cref="MostSpeed"/> of it) times the ship's weight against 20 t (its fourth root, 0.7 to 1.8:
    /// a skiff stings, a great ship breaks). Slower than <see cref="Least"/> it does nothing, so a ship lying alongside or
    /// drifting never hurts anything.
    /// </summary>
    public static class KwRamBlow
    {
        public const float Good = 6f, Least = 3f, MostSpeed = 1.6f, Ton = 20000f;

        /// <summary>Seconds between two strikes; times as hard on a ship as on a creature; the share of its health a strike costs the ram.</summary>
        public const float Cooldown = 2.5f, OnShips = 1.5f, Wear = 0.03f;

        public static float Speed(float closing) => closing < Least ? 0f : Mathf.Pow(Mathf.Min(closing / Good, MostSpeed), 1.5f);

        public static float Weight(float mass) => Mathf.Clamp(Mathf.Pow(Mathf.Max(mass, 1f) / Ton, 0.25f), 0.7f, 1.8f);

        public static float Damage(float tier, float closing, float mass) => tier * Speed(closing) * Weight(mass);
    }
}
