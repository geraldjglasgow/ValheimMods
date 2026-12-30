using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// The set "32. Saga Stones": wall blocks carved with ships, warriors and the fights with the bosses, after the picture stones of Gotland.
    /// </summary>
    public static class SagaStonesSet
    {
        public static readonly PieceSet Set = new PieceSet("32. Saga Stones", "Saga Stone Pieces",
            "Wall blocks carved with ships, warriors and the fights with the bosses.", Sagas.All.SelectMany(Of).ToArray());

        private static IEnumerable<PieceDef> Of(SagaStone stone) =>
            Shaped.Stone(stone.Shape, "stone_wall_2x1", "ebp_sagastones_" + stone.Shape.Substring(4).ToLowerInvariant(),
                stone.Units, (s, m) => Slab.Build(s, m, stone), Tier.Stones, (p, t) => More(p, t, stone));

        // Grausten's health goes by size in the game, 2000 for its wall of 2 m by 2 m and 1000 for smaller ones. The set stands after
        // the castle's arrow slit, on the first stone of every tier, so the hammer files it beside the walls.
        private static void More(PieceDef piece, Tier tier, SagaStone stone)
        {
            if (tier == Tier.Grausten && stone.Tablet != Tablet.Large)
                piece.Health = tier.Health * 0.5f;
            if (stone == Sagas.All[0])
                piece.After = "EBP_StoneArrowSlit";
        }
    }
}
