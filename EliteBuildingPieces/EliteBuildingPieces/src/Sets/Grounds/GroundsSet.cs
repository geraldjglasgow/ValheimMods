using System;
using System.Linq;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The set "20. Land and Water": a well, a fountain in every stone, a raised bed in every wood, the posts a rope ferry and a zip
    /// line hang between (the raft and the line are no hammer pieces: <see cref="LinePrefabs"/>), and the tree platforms, a small one and one for oaks.
    /// </summary>
    public static class GroundsSet
    {
        /// <summary>A comfort group of our own: fountains of three stones are still one fountain's comfort.</summary>
        private const Piece.ComfortGroup Fountains = (Piece.ComfortGroup)7201;

        public static readonly PieceSet Set = new PieceSet("20. Land and Water", "Land and Water Pieces",
            "A well, a fountain, raised beds, a rope ferry, a zip line and a tree platform.",
            new[] { Well() }
                .Concat(Shaped.Stone("Fountain", "stone_wall_1x1", "ebp_grounds_fountain", 30, FountainShape.Build, Tier.Stones, Fountain))
                .Concat(Shaped.Wood("RaisedBed", "wood_floor", "ebp_grounds_raisedbed", 10, RaisedBedShape.Build, Tier.Woods, Bed))
                .Concat(new[] { Ferry(), Zip(), Tree("EBP_TreePlatform", "treeplatform", 30, TreeDeckShape.Small, 0.14f, 1.25f), Tree("EBP_OakPlatform", "oakplatform", 50, TreeDeckShape.Large, 0.45f, 2.4f) }).ToArray());

        private static PieceDef Well() => new PieceDef("EBP_Well", "stone_wall_1x1", "ebp_grounds_well", WellShape.Build)
        {
            After = "piece_bathtub", Cost = new[] { ("Stone", 20), ("Wood", 10), ("LeatherScraps", 2) }, Station = PieceDef.Stonecutter,
            Category = Piece.PieceCategory.Misc, Usage = Piece.UsageTagFlags.Misc, Dress = Grounds.Well.Dress,
        };

        private static void Fountain(PieceDef piece, Tier tier)
        {
            (piece.Category, piece.Usage) = (Piece.PieceCategory.Misc, Piece.UsageTagFlags.Decor);
            (piece.Comfort, piece.ComfortGroup, piece.Dress) = (1, Fountains, FountainFlow.Dress);
        }

        private static void Bed(PieceDef piece, Tier tier)
        {
            (piece.Category, piece.Usage) = (Piece.PieceCategory.Misc, Piece.UsageTagFlags.Misc);
            piece.Dress = RaisedBed.Dress;
        }

        private static PieceDef Ferry() => new PieceDef("EBP_FerryPost", "wood_pole_log", "ebp_grounds_ferrypost", FerryPostShape.Build)
        {
            After = "EBP_RopeBridgePost", Cost = new[] { ("RoundLog", 4), ("LeatherScraps", 2) },
            Category = Piece.PieceCategory.Misc, Usage = Piece.UsageTagFlags.Transport, Dress = FerryPost.Dress,
        };

        private static PieceDef Zip() => new PieceDef("EBP_ZipPost", "wood_pole_log", "ebp_grounds_zippost", ZipPostShape.Build)
        {
            Cost = new[] { ("RoundLog", 4), ("Iron", 1), ("LeatherScraps", 2) },
            Category = Piece.PieceCategory.Misc, Usage = Piece.UsageTagFlags.Transport, Dress = ZipPost.Dress,
        };

        // For trunks between two radii.
        private static PieceDef Tree(string prefab, string word, int wood, Action<Shape> build, float thinnest, float thickest) =>
            new PieceDef(prefab, "wood_floor", "ebp_grounds_" + word, build)
            {
                Cost = new[] { ("Wood", wood), ("LeatherScraps", 4) }, Usage = Piece.UsageTagFlags.Floor, IconFromBehind = true,
                Dress = made => TreeDeck.Dress(made, thinnest, thickest),
            };
    }
}
