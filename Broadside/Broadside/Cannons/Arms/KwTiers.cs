using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The biome tiers the ship cannons and their ammunition are graded by, in the order the world is met: Meadows 1 to
    /// Deep North 8. An item is made at its tier's crafting station unless it names its own (<see cref="Station"/>). Only
    /// the tiers up to <see cref="Offered"/> are offered (<see cref="Shown"/>): all of them.
    /// </summary>
    public static class KwTiers
    {
        public const int Meadows = 1, BlackForest = 2, Swamp = 3, Mountains = 4, Plains = 5, Mistlands = 6, Ashlands = 7, DeepNorth = 8;

        /// <summary>
        /// The highest tier offered: every one since 2026-12-25 (the Black Forest from 2026-10-26, the Swamp from 2026-10-28). A cannon of a higher tier stays out of the
        /// hammer (<see cref="KwCannonHammer"/>) and an item of one has no recipe (<see cref="KwItems"/>), but both stay
        /// registered with the game, so the cannons and items a world already has still load.
        /// </summary>
        public const int Offered = DeepNorth;

        /// <summary>Whether a cannon or an item of the tier is offered now: in the hammer, or crafted.</summary>
        public static bool Shown(int tier) => tier <= Offered;

        // Each tier's station and level: the workbench, the forge as it grows, the black forge.
        private static readonly (string Station, int Level)[] Stations =
        {
            ("piece_workbench", 1), ("piece_workbench", 1), ("forge", 1), ("forge", 2), ("forge", 3), ("forge", 4), ("blackforge", 1), ("blackforge", 2), ("blackforge", 3),
        };

        /// <summary>The crafting station prefab and level an item of the tier is made at.</summary>
        public static (string Station, int Level) Station(int tier) => Stations[Mathf.Clamp(tier, Meadows, DeepNorth)];
    }
}
