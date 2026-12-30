using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using EliteBuildingPieces.Sets.Roofing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.TurfHouses
{
    /// <summary>
    /// The set "24. Turf Houses": walls of stacked sods with grass on top, to go under the turf roofs. Earth held together by
    /// roots: a copy of the game's stone wall, so it does not burn, rain does not wear it, a pickaxe breaks it quickest and it
    /// holds nothing sideways; but only half as strong, and built at the workbench of wood and a few stones.
    /// </summary>
    public static class TurfHousesSet
    {
        private const float Health = 800f;

        public static readonly PieceSet Set = new PieceSet("24. Turf Houses", "Turf House Pieces",
            "Walls of stacked sods, their gables, corners and a doorway.",
            Of("EBP_TurfWall2x2", "wall2x2", TurfWalls.Whole, 2, 4, after: "EBP_TurfOuter45"),
            Of("EBP_TurfWall2x1", "wall2x1", TurfWalls.HalfHigh, 1, 2),
            Of("EBP_TurfCorner1x2", "corner1x2", TurfCorner.Whole, 1, 2),
            Of("EBP_TurfCorner1x1", "corner1x1", TurfCorner.HalfHigh, 1, 1),
            Of("EBP_TurfGable26", "gable26", TurfWalls.Low, 1, 1, CastleStone.Weight(0.3f, 0.35f, 0f)),
            Of("EBP_TurfGable45", "gable45", TurfWalls.Steep, 1, 2, CastleStone.Weight(0.3f, 0.7f, 0f)),
            Of("EBP_TurfPeak26", "peak26", TurfWalls.LowPeak, 1, 1),
            Of("EBP_TurfPeak45", "peak45", TurfWalls.SteepPeak, 1, 1),
            Of("EBP_TurfDoorway", "doorway", TurfOpenings.Doorway, 8, 2),
            Of("EBP_TurfWindow", "window", TurfOpenings.Window, 4, 3));

        // The gables are weighed from inside their tall side, as the stone ones. The turf roofs' dress gives the grass its softer
        // cut; the roof's tag it sets is on the game's stone walls as well.
        private static PieceDef Of(string prefab, string word, Action<Shape> shape, int wood, int stones, Action<GameObject> weigh = null, string after = null) =>
            new PieceDef(prefab, "stone_wall_2x1", "ebp_turfhouses_" + word, shape)
            {
                Cost = new[] { ("Wood", wood), ("Stone", stones) }, Health = Health, Category = Piece.PieceCategory.BuildingWorkbench,
                After = after, Dress = weigh + RoofDress.DressTurf,
            };
    }
}
