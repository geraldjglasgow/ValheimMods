using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using EliteBuildingPieces.Sets.Roofing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.TurfHouses
{
    /// <summary>
    /// The set "24. Turf Houses": walls of stacked sods with grass on top, to go under the turf roofs.
    /// </summary>
    public static class TurfHousesSet
    {
        public static readonly PieceSet Set = new PieceSet("24. Turf Houses", "Turf House Pieces",
            "Walls of stacked sods, their gables, corners and a doorway.",
            One("EBP_TurfWall2x2", "wall2x2", TurfWalls.Whole, 2, 4, null),
            One("EBP_TurfWall2x1", "wall2x1", TurfWalls.HalfHigh, 1, 2, null),
            One("EBP_TurfCorner1x2", "corner1x2", TurfCorner.Whole, 1, 2, null),
            One("EBP_TurfCorner1x1", "corner1x1", TurfCorner.HalfHigh, 1, 1, null),
            One("EBP_TurfGable26", "gable26", TurfWalls.Low, 1, 2, CastleStone.Weight(0.3f, 0.35f, 0f)),
            One("EBP_TurfGable45", "gable45", TurfWalls.Steep, 2, 2, CastleStone.Weight(0.3f, 0.7f, 0f)),
            One("EBP_TurfPeak26", "peak26", TurfWalls.LowPeak, 1, 1, null),
            One("EBP_TurfPeak45", "peak45", TurfWalls.SteepPeak, 1, 1, null),
            One("EBP_TurfDoorway", "doorway", TurfOpenings.Doorway, 6, 2, null),
            One("EBP_TurfWindow", "window", TurfOpenings.Window, 4, 4, null));

        private static PieceDef One(string prefab, string word, Action<Shape> shape, int wood, int stone, Action<GameObject> dress) =>
            new PieceDef(prefab, "stone_wall_2x1", "ebp_turfhouses_" + word, shape) { Cost = new[] { ("Wood", wood), ("Stone", stone) }, Dress = dress };
    }
}
