using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Hidden
{
    /// <summary>
    /// The set "9. Hidden Doors": a bookcase, the same bookcase as a door, and a door that is a piece of stone wall. No
    /// prefab name may begin with another's: the game would refuse to snap the one where the other stands.
    /// </summary>
    public static class HiddenSet
    {
        /// <summary>Completed by <see cref="LentParts"/> once the scene knows its prefabs.</summary>
        public static readonly PieceDef StoneDoor = new PieceDef("EBP_HiddenStoneDoor", "stone_wall_2x1", "ebp_hidden_stonedoor", StoneDoorShape.Build)
        {
            After = "stone_wall_2x1", Cost = new[] { ("Stone", 8), ("Iron", 4) }, Station = PieceDef.Stonecutter,
            Usage = Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Doors, Dress = SecretMaking.Stone,
        };

        public static readonly PieceSet Set = new PieceSet("9. Hidden Doors", "Hidden Door Pieces",
            "Doors that look like a bookcase or a stone wall until they are opened.",
            new PieceDef(BookcaseShape.Plain, "woodwall", "ebp_hidden_bookcase", BookcaseShape.Bookcase)
            {
                After = "piece_table", Cost = new[] { ("FineWood", 12), ("LeatherScraps", 6), ("Resin", 2) }, Comfort = 1,
                ComfortGroup = Piece.ComfortGroup.Display, Category = Piece.PieceCategory.Furniture,
                Usage = Piece.UsageTagFlags.Furniture | Piece.UsageTagFlags.Decor,
            },
            new PieceDef("EBP_HiddenBookcase", "wood_door", "ebp_hidden_bookcasedoor", BookcaseShape.Door)
            {
                Cost = new[] { ("FineWood", 12), ("LeatherScraps", 6), ("Resin", 2), ("IronNails", 8) }, Comfort = 1,
                ComfortGroup = Piece.ComfortGroup.Display, Category = Piece.PieceCategory.Furniture,
                Usage = Piece.UsageTagFlags.Furniture | Piece.UsageTagFlags.Doors, Dress = SecretMaking.Bookcase,
            },
            StoneDoor);
    }
}