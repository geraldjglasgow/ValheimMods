using System.Collections.Generic;

namespace Broadside
{
    /// <summary>
    /// One harpoon mount and the harpoon it fires, as plain data: its look (<see cref="KwAboardTier"/>), what it and its
    /// harpoons cost, how hard a harpoon hits, and its line (<see cref="KwHarpoonPull"/>): how far it holds, how fast it
    /// draws a creature in, how hard it pulls at the ship, how far it stretches before it parts, how fast it is reeled.
    /// </summary>
    public sealed class KwHarpoonTier
    {
        public KwHarpoonTier(KwAboardTier tier, string metal) => (Tier, Metal) = (tier, metal);

        public KwAboardTier Tier { get; }

        /// <summary>The word its labels start with ("Bronze").</summary>
        public string Metal { get; }

        /// <summary>The weapon's id: <c>cannon_harpoon</c> for the first, the biome's name after it for the stronger.</summary>
        public string Id => Tier == KwAboardTiers.Meadows ? KwHarpoons.FirstId : KwHarpoons.FirstId + "_" + Tier.Id;

        /// <summary>The harpoon item's prefab.</summary>
        public string Item => KwHarpoons.ItemPrefix + Tier.Id;

        public string Label => Metal + " harpoon mount";
        public string ItemLabel => Metal + " harpoon";

        public (string Item, int Amount)[] Cost { get; set; } = new (string, int)[0];

        /// <summary>What <see cref="KwHarpoons.Batch"/> harpoons cost.</summary>
        public (string Item, int Amount)[] ItemCost { get; set; } = new (string, int)[0];

        public float Health { get; set; }

        /// <summary>The harpoon's pierce damage, its speed (m/s) and the seconds between two shots.</summary>
        public float Pierce { get; set; }
        public float Speed { get; set; }
        public float Reload { get; set; }

        /// <summary>The longest line a strike makes fast at, metres.</summary>
        public float Range { get; set; }

        /// <summary>How fast a taut line draws the creature in, m/s; how hard it pulls the ship toward it, newtons.</summary>
        public float Draw { get; set; }
        public float Force { get; set; }

        /// <summary>Metres past its length the line stretches before it parts; metres a second it is reeled in.</summary>
        public float Break { get; set; }
        public float Reel { get; set; }
    }

    /// <summary>The harpoon mounts, one a biome, each stronger than the last.</summary>
    public static class KwHarpoonTiers
    {
        public static readonly IReadOnlyList<KwHarpoonTier> All = new[]
        {
            new KwHarpoonTier(KwAboardTiers.Meadows, "Flint")
            {
                Cost = new[] { ("Wood", 12), ("Flint", 6), ("LeatherScraps", 8), ("DeerHide", 2) },
                ItemCost = new[] { ("Wood", 2), ("Flint", 2), ("LeatherScraps", 1) },
                Health = 200f, Pierce = 20f, Speed = 42f, Reload = 4f, Range = 30f, Draw = 5f, Force = 4000f, Break = 4f, Reel = 1.2f,
            },
            new KwHarpoonTier(KwAboardTiers.BlackForest, "Bronze")
            {
                Cost = new[] { ("FineWood", 12), ("Bronze", 4), ("LeatherScraps", 6), ("TrollHide", 2) },
                ItemCost = new[] { ("FineWood", 2), ("Bronze", 1), ("LeatherScraps", 1) },
                Health = 300f, Pierce = 35f, Speed = 45f, Reload = 3.8f, Range = 35f, Draw = 6.5f, Force = 6000f, Break = 4.5f, Reel = 1.5f,
            },
            new KwHarpoonTier(KwAboardTiers.Swamp, "Iron")
            {
                Cost = new[] { ("ElderBark", 14), ("Iron", 6), ("Chain", 1), ("LeatherScraps", 4) },
                ItemCost = new[] { ("ElderBark", 2), ("Iron", 1) },
                Health = 400f, Pierce = 50f, Speed = 48f, Reload = 3.6f, Range = 40f, Draw = 8f, Force = 8000f, Break = 5f, Reel = 1.8f,
            },
            new KwHarpoonTier(KwAboardTiers.Mountains, "Silver")
            {
                Cost = new[] { ("FineWood", 14), ("Silver", 6), ("Obsidian", 4), ("WolfPelt", 2) },
                ItemCost = new[] { ("FineWood", 2), ("Silver", 1), ("Obsidian", 1) },
                Health = 500f, Pierce = 65f, Speed = 50f, Reload = 3.4f, Range = 45f, Draw = 9f, Force = 10000f, Break = 5.5f, Reel = 2.1f,
            },
            new KwHarpoonTier(KwAboardTiers.Plains, "Black metal")
            {
                Cost = new[] { ("FineWood", 14), ("BlackMetal", 8), ("LinenThread", 6), ("Tar", 4) },
                ItemCost = new[] { ("FineWood", 2), ("BlackMetal", 1), ("LinenThread", 1) },
                Health = 650f, Pierce = 85f, Speed = 53f, Reload = 3.2f, Range = 50f, Draw = 10f, Force = 12500f, Break = 6f, Reel = 2.4f,
            },
            new KwHarpoonTier(KwAboardTiers.Mistlands, "Carapace")
            {
                Cost = new[] { ("YggdrasilWood", 14), ("Carapace", 6), ("Eitr", 2), ("ScaleHide", 2) },
                ItemCost = new[] { ("YggdrasilWood", 2), ("Carapace", 1) },
                Health = 800f, Pierce = 105f, Speed = 56f, Reload = 3f, Range = 55f, Draw = 11.5f, Force = 15000f, Break = 7f, Reel = 2.8f,
            },
            new KwHarpoonTier(KwAboardTiers.Ashlands, "Flametal")
            {
                Cost = new[] { ("Blackwood", 14), ("FlametalNew", 6), ("CharredBone", 4) },
                ItemCost = new[] { ("Blackwood", 2), ("FlametalNew", 1) },
                Health = 1000f, Pierce = 130f, Speed = 59f, Reload = 2.8f, Range = 60f, Draw = 13f, Force = 18000f, Break = 8f, Reel = 3.2f,
            },
            new KwHarpoonTier(KwAboardTiers.DeepNorth, "Bloodgold")
            {
                Cost = new[] { ("Frostwood", 14), ("Gold", 6), ("FrostCore", 1) },
                ItemCost = new[] { ("Frostwood", 2), ("Gold", 1) },
                Health = 1200f, Pierce = 155f, Speed = 62f, Reload = 2.6f, Range = 65f, Draw = 14.5f, Force = 21000f, Break = 9f, Reel = 3.6f,
            },
        };
    }
}
