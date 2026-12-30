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
            Shaped.Stone(stone.Shape, "stone_wall_2x1", "ebp_sagastones_" + stone.Shape.Substring(4).ToLowerInvariant(), stone.Units, (s, m) => Slab.Build(s, m, stone), Tier.Stones);
    }
}
