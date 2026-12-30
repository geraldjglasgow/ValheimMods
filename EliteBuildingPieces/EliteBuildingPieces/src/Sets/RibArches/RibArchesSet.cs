using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// The set "31. Rib Arches": arches of giant ribs that carry the roof of a hall.
    /// </summary>
    public static class RibArchesSet
    {
        public static readonly PieceSet Set = new PieceSet("31. Rib Arches", "Rib Arch Pieces",
            "Arches of giant ribs that carry the roof of a hall.",
            new PieceDef("EBP_RibArch2m", "stone_wall_1x1", "ebp_ribarches_arch2m", RibArch.Two)
            {
                Cost = new[] { ("BoneFragments", 8) }, Station = PieceDef.Workbench, Health = 1000f,
                Holds = WearNTear.MaterialType.Stone, Traits = "stone_wall_2x1", Usage = Piece.UsageTagFlags.Building,
                Category = Piece.PieceCategory.BuildingWorkbench, After = "stone_arch", Dress = RibDress.Arch(RibCurve.Two) + RibWorn.Dress,
            },
            new PieceDef("EBP_RibArch3m", "stone_wall_1x1", "ebp_ribarches_arch3m", RibArch.Three)
            {
                Cost = new[] { ("BoneFragments", 12) }, Station = PieceDef.Workbench, Health = 1000f,
                Holds = WearNTear.MaterialType.Stone, Traits = "stone_wall_2x1", Usage = Piece.UsageTagFlags.Building,
                Category = Piece.PieceCategory.BuildingWorkbench, Dress = RibDress.Arch(RibCurve.Three) + RibWorn.Dress,
            },
            new PieceDef("EBP_RibArch4m", "stone_wall_1x1", "ebp_ribarches_arch4m", RibArch.Four)
            {
                Cost = new[] { ("BoneFragments", 16) }, Station = PieceDef.Workbench, Health = 1000f,
                Holds = WearNTear.MaterialType.Stone, Traits = "stone_wall_2x1", Usage = Piece.UsageTagFlags.Building,
                Category = Piece.PieceCategory.BuildingWorkbench, Dress = RibDress.Arch(RibCurve.Four) + RibWorn.Dress,
            },
            new PieceDef("EBP_RibPost", "stone_wall_1x1", "ebp_ribarches_post", RibPost.Build)
            {
                Cost = new[] { ("BoneFragments", 6) }, Station = PieceDef.Workbench, Health = 1000f,
                Holds = WearNTear.MaterialType.Stone, Traits = "stone_wall_2x1", Usage = Piece.UsageTagFlags.Building,
                Category = Piece.PieceCategory.BuildingWorkbench, Dress = RibWorn.Dress,
            },
            new PieceDef("EBP_RibSpine", "stone_wall_1x1", "ebp_ribarches_spine", RibSpine.Build)
            {
                Cost = new[] { ("BoneFragments", 4) }, Station = PieceDef.Workbench, Health = 1000f,
                Holds = WearNTear.MaterialType.Stone, Traits = "stone_wall_2x1", Usage = Piece.UsageTagFlags.Building,
                Category = Piece.PieceCategory.BuildingWorkbench, Dress = RibDress.Spine + RibWorn.Dress,
            },
            new PieceDef("EBP_JawGate", "stone_wall_1x1", "ebp_ribarches_jaw", JawGate.Build)
            {
                Cost = new[] { ("BoneFragments", 24) }, Station = PieceDef.Workbench, Health = 1000f,
                Holds = WearNTear.MaterialType.Stone, Traits = "stone_wall_2x1", Usage = Piece.UsageTagFlags.Building,
                Category = Piece.PieceCategory.BuildingWorkbench, Dress = RibDress.Jaw + RibWorn.Dress,
            });
    }
}