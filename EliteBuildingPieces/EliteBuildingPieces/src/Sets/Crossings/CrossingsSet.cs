using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// The set "7. Bridges and Wheels": the post a rope bridge hangs from (the bridge itself is no hammer piece: two posts
    /// hang it between them, <see cref="BridgePost"/>, <see cref="BridgePrefab"/>) and the waterwheel.
    /// </summary>
    public static class CrossingsSet
    {
        public static readonly PieceSet Set = new PieceSet("7. Bridges and Wheels", "Bridge and Wheel Pieces",
            "A rope bridge hung between two ends, and a waterwheel that turns in water.",
            new PieceDef("EBP_RopeBridgePost", "wood_pole_log", "ebp_crossings_post", BridgePostShape.Build)
            {
                After = "piece_drawbridge_log", Cost = new[] { ("RoundLog", 4), ("LeatherScraps", 2) }, Dress = BridgePostShape.Dress,
            },
            new PieceDef("EBP_Waterwheel", "wood_pole_log", "ebp_crossings_wheel", WheelShape.Build)
            {
                After = "windmill", Cost = new[] { ("Wood", 30), ("RoundLog", 10), ("IronNails", 20) }, Station = "piece_artisanstation",
                Category = Piece.PieceCategory.Crafting, Usage = Piece.UsageTagFlags.Crafting, Health = 1000f, Dress = WaterWheel.Dress,
            });
    }
}
