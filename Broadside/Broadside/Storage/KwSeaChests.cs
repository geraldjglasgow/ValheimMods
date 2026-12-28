namespace Broadside
{
    /// <summary>
    /// The sea chests, one for each stage of the game (<c>Storage/STORAGE.md</c>; the user, 2026-12-25: "wood, bronze, iron,
    /// silver chests", and the whole mod "more powerful as you go on"): plain data, in the hammer's order after the crates.
    /// Each is bigger and tougher than the last and keeps the perks of the one before: the bronze one takes a 6 m drop from
    /// a crane, the iron one 10 m and floats free of a wreck with its goods, the silver one never breaks from a drop and
    /// locks to a crew, the black metal one is tougher and bigger, the flametal one does not burn, the bloodgold one holds
    /// the most. Slots and recipes follow the game's own chests (10, 24, 32 and 40 slots; the reinforced chest 10 fine wood
    /// and 2 iron, the black metal one 10 fine wood, 2 tar and 6 black metal).
    /// </summary>
    public static class KwSeaChests
    {
        private const float Never = float.PositiveInfinity;

        public static readonly KwCrateDef[] Defs =
        {
            new KwCrateDef("sea_wood", "Wooden sea chest", Wood(),
                "A small, low chest with leather corners and rope handles. It fits under a bunk or a bench, and another one stacks on its lid.",
                5, 2, ("Wood", 10), ("LeatherScraps", 4)) { Health = 250f },
            new KwCrateDef("sea_bronze", "Bronze sea chest", Bronze(),
                "A sailor's domed chest banded in bronze. A cargo crane can drop it from 6 m without breaking it.",
                5, 4, ("FineWood", 8), ("Bronze", 2), ("LeatherScraps", 2)) { Health = 500f, Drop = 6f },
            new KwCrateDef("sea_iron", "Iron sea chest", Iron(),
                "A heavy iron-bound chest, caulked tight. If its ship is wrecked it floats free with everything in it. Takes a 10 m drop.",
                6, 4, ("ElderBark", 10), ("Iron", 3)) { Health = 900f, Drop = 10f, Floats = true, Weatherproof = true },
            new KwCrateDef("sea_silver", "Silver sea chest", Silver(),
                "A captain's chest in silver that locks to its crew. It floats free of a wreck and no drop breaks it.",
                8, 4, ("FineWood", 14), ("Silver", 4)) { Health = 1300f, Drop = Never, Floats = true, Weatherproof = true, Locks = true },
            new KwCrateDef("sea_blackmetal", "Black metal sea chest", BlackMetal(),
                "Tarred boards under heavy black metal. It locks to its crew, floats free of a wreck and no drop breaks it.",
                8, 5, ("FineWood", 14), ("BlackMetal", 6), ("Tar", 4)) { Health = 1800f, Drop = Never, Floats = true, Weatherproof = true, Locks = true },
            new KwCrateDef("sea_flametal", "Flametal sea chest", Flametal(),
                "Ashwood bound in flametal. Fire, ash and lava leave it alone. It locks to its crew, floats free of a wreck and no drop breaks it.",
                8, 5, ("Blackwood", 16), ("FlametalNew", 4)) { Health = 2500f, Drop = Never, Floats = true, Weatherproof = true, Locks = true, Fireproof = true },
            new KwCrateDef("sea_gold", "Bloodgold sea chest", Gold(),
                "The greatest of sea chests, timberwood under bloodgold. Nothing burns or breaks it open but an enemy's blows. It locks to its crew and floats free of a wreck.",
                8, 6, ("Frostwood", 18), ("Gold", 6)) { Health = 3500f, Drop = Never, Floats = true, Weatherproof = true, Locks = true, Fireproof = true },
        };

        // Low and nearly flat-lidded, in plain boards and leather.
        private static KwChestSpec Wood() => new KwChestSpec(0.68f, 0.44f, 0.27f, 0.045f, 0.03f, 4)
            { Boards = 2, Bands = 2, BandWide = 0.05f, Metal = 0.005f, Corner = 0.055f, Stacks = true, Wood = KwChestLook.Planks, Iron = KwChestLook.Leather };

        private static KwChestSpec Bronze() => new KwChestSpec(0.86f, 0.52f, 0.33f, 0.04f, 0.1f, 8)
            { Boards = 2, Bands = 2, BandWide = 0.055f, Corner = 0.075f, Studs = 3, Wood = KwChestLook.FineWood, Iron = KwChestLook.Bronze };

        private static KwChestSpec Iron() => new KwChestSpec(0.94f, 0.58f, 0.38f, 0.05f, 0.11f, 8)
            { Boards = 3, Bands = 3, BandWide = 0.06f, Metal = 0.008f, Corner = 0.09f, Studs = 4, Rims = true, Wood = KwChestLook.DarkWood, Iron = KwChestLook.Iron };

        // Longer and lower for its size, under a high round lid.
        private static KwChestSpec Silver() => new KwChestSpec(1.06f, 0.6f, 0.37f, 0.04f, 0.17f, 10)
            { Boards = 2, Bands = 2, BandWide = 0.085f, Metal = 0.007f, Corner = 0.11f, Studs = 5, Rims = true, Wood = KwChestLook.CarvedWood, Iron = KwChestLook.Silver };

        // Square and heavy: a low lid, four broad bands.
        private static KwChestSpec BlackMetal() => new KwChestSpec(1.14f, 0.66f, 0.46f, 0.07f, 0.08f, 6)
            { Boards = 3, Bands = 4, BandWide = 0.075f, Metal = 0.01f, Corner = 0.12f, Studs = 4, Rims = true, Wood = KwChestLook.Tarred, Iron = KwChestLook.BlackMetal };

        private static KwChestSpec Flametal() => new KwChestSpec(1.2f, 0.68f, 0.45f, 0.06f, 0.15f, 8)
            { Boards = 3, Bands = 3, BandWide = 0.12f, Metal = 0.011f, Corner = 0.13f, Studs = 5, Rims = true, Wood = KwChestLook.Ashwood, Iron = KwChestLook.Flametal, Seam = KwChestLook.Ember };

        private static KwChestSpec Gold() => new KwChestSpec(1.32f, 0.7f, 0.46f, 0.05f, 0.2f, 12)
            { Boards = 3, Bands = 5, BandWide = 0.07f, Metal = 0.01f, Corner = 0.14f, Studs = 5, Rims = true, Wood = KwChestLook.Timberwood, Iron = KwChestLook.Bloodgold };
    }
}
