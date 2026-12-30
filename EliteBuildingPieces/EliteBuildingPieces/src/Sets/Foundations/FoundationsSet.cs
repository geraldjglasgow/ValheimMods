using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Foundations
{
    /// <summary>
    /// The set "29. Foundations": footings and retaining walls of rough fieldstone, so a house sits well on a slope.
    /// Stone that the workbench is enough for, weathering and breaking as the game's stone walls.
    /// </summary>
    public static class FoundationsSet
    {
        private const float Under = 0.1f;

        public static readonly PieceSet Set = new PieceSet("29. Foundations", "Foundation Pieces",
            "Footings and retaining walls of fieldstone, for houses on a slope.",
            Piece("EBP_Footing2x1", "footing_2x1", Footings.Straight, 6, Footings.Top, "stone_fence"),
            Piece("EBP_Footing2x2", "footing_2x2", Footings.Block, 10, Footings.Top),
            Piece("EBP_FootingOuter", "footing_outer", Footings.Outer, 6, Footings.Top),
            Piece("EBP_FootingInner", "footing_inner", Footings.Inner, 4, Footings.Top),
            Piece("EBP_PostStone", "poststone", PostStone.Stone, 3, Footings.Top),
            Piece("EBP_RetainWall2x2", "retaining_2x2", Retaining.Wall, 10, 2f),
            Piece("EBP_RetainWall2x1", "retaining_2x1", Retaining.Half, 6, 1f));

        // A copy of the game's stone wall (health, hold, damage, weathering, sounds) that goes into the ground.
        private static PieceDef Piece(string prefab, string word, Action<Shape> build, int stone, float top, string after = null) =>
            new PieceDef(prefab, "stone_wall_2x1", "ebp_foundations_" + word, build)
            {
                Cost = new[] { ("Stone", stone) },
                Station = PieceDef.Workbench, Category = Piece.PieceCategory.BuildingWorkbench,
                After = after,
                Dress = piece => Ground(piece, top),
            };

        /// <summary>
        /// Placed like the game's stone floor, its pivot at the point aimed at on the ground, and weighed from just under
        /// its top, so what stands on it is held nearly as well as by the ground.
        /// </summary>
        private static void Ground(GameObject piece, float top)
        {
            piece.GetComponent<Piece>().m_clipGround = true;
            if (piece.TryGetComponent(out WearNTear wear))
                wear.m_comOffset = new Vector3(0f, top - Under, 0f);
        }
    }
}
