using System.Collections.Generic;

namespace Broadside
{
    /// <summary>
    /// One biome's look for the working fittings built aboard (the harpoon mounts, the rams): the biome tier's saved id
    /// (<see cref="KwBiomeTiers"/>'s own words), its number as the cannons count (<see cref="KwTiers"/>, Meadows 1), and the
    /// game materials its timber, its bands and its point wear.
    /// </summary>
    public sealed class KwAboardTier
    {
        public KwAboardTier(string id, int number, KwLook wood, KwLook band, KwLook tip) =>
            (Id, Number, Wood, Band, Tip) = (id, number, wood, band, tip);

        public string Id { get; }
        public int Number { get; }
        public KwLook Wood { get; }
        public KwLook Band { get; }
        public KwLook Tip { get; }
    }

    /// <summary>
    /// The biome tiers of the fittings built aboard, in the order the world is met, Meadows to the Deep North (the user,
    /// 2026-12-25: "essentially through every stage of the game, so things just get more powerful as you go on"). Index
    /// them by this list, never by a count of their own.
    /// </summary>
    public static class KwAboardTiers
    {
        public static readonly KwAboardTier Meadows = new KwAboardTier("meadows", 1, KwLook.Planks, KwLook.Leather, KwLook.Coal);
        public static readonly KwAboardTier BlackForest = new KwAboardTier("blackforest", 2, KwLook.FineWood, KwLook.Bronze, KwLook.Bronze);
        public static readonly KwAboardTier Swamp = new KwAboardTier("swamp", 3, KwLook.Bark, KwLook.Iron, KwLook.Iron);
        public static readonly KwAboardTier Mountains = new KwAboardTier("mountains", 4, KwLook.FineWood, KwLook.Silver, KwLook.Silver);
        public static readonly KwAboardTier Plains = new KwAboardTier("plains", 5, KwLook.DarkWood, KwLook.BlackMetal, KwLook.BlackMetal);
        public static readonly KwAboardTier Mistlands = new KwAboardTier("mistlands", 6, KwLook.Yggdrasil, KwLook.BlackMetal, KwLook.Eitr);
        public static readonly KwAboardTier Ashlands = new KwAboardTier("ashlands", 7, KwLook.Ashwood, KwLook.Flametal, KwLook.Flametal);
        public static readonly KwAboardTier DeepNorth = new KwAboardTier("deepnorth", 8, KwLook.Timberwood, KwLook.Bloodgold, KwLook.Bloodgold);

        public static readonly IReadOnlyList<KwAboardTier> All = new[]
        {
            Meadows, BlackForest, Swamp, Mountains, Plains, Mistlands, Ashlands, DeepNorth,
        };
    }
}
