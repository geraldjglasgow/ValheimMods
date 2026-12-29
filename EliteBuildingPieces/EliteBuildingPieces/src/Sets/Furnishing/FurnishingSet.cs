using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// The set "10. Furnishings": a rack that shows six weapons, a bookshelf, pantry shelves that show their food, three
    /// chandeliers and a rack of mead barrels.
    /// </summary>
    public static class FurnishingSet
    {
        private const Piece.UsageTagFlags Decor = Piece.UsageTagFlags.Furniture | Piece.UsageTagFlags.Decor;
        private const Piece.UsageTagFlags Storage = Piece.UsageTagFlags.Furniture | Piece.UsageTagFlags.Storage;

        public static readonly PieceSet Set = new PieceSet("10. Furnishings", "Furnishing Pieces",
            "A weapon rack, a bookshelf, pantry shelves, chandeliers and a mead barrel rack.",
            new PieceDef("EBP_WeaponRack", "itemstand", "ebp_furnishing_weaponrack", WeaponRackShape.Rack)
            {
                After = "itemstandh", Cost = new[] { ("FineWood", 14), ("BronzeNails", 6), ("LeatherScraps", 2) },
                Usage = Decor | Storage, Health = 200f, Comfort = 1, ComfortGroup = Piece.ComfortGroup.Display, Dress = FurnishingDress.Rack,
            },
            new PieceDef("EBP_Bookshelf", "piece_table_oak", "ebp_furnishing_bookshelf", BookshelfShape.Shelf)
            {
                Cost = new[] { ("FineWood", 10), ("LeatherScraps", 8), ("BoneFragments", 2) },
                Usage = Decor, Health = 200f, Comfort = 1, ComfortGroup = Piece.ComfortGroup.Decor,
            },
            new PieceDef("EBP_PantryShelves", "piece_chest", "ebp_furnishing_pantry", PantryShape.Stand)
            {
                After = "piece_chest", Cost = new[] { ("FineWood", 14), ("Iron", 2) }, Usage = Storage, Health = 400f, Dress = FurnishingDress.Pantry,
            },
            new PieceDef("EBP_MeadBarrelRack", "piece_chest_barrel", "ebp_furnishing_barrels", BarrelRackShape.Rack)
            {
                After = "piece_chest_barrel", Cost = new[] { ("Wood", 34), ("BarrelRings", 3) }, Usage = Storage, Health = 600f, Dress = FurnishingDress.Barrels,
            },
            new PieceDef("EBP_ChandelierAntler", "piece_brazierceiling01", "ebp_furnishing_chandelier_antler", ChandelierShapes.Antler)
            {
                After = "piece_brazierceiling01", Cost = new[] { ("TrophyDeer", 3), ("FineWood", 2), ("LeatherScraps", 4), ("Resin", 6) },
                Comfort = 1, ComfortGroup = Piece.ComfortGroup.Lantern, Keep = ChandelierLight.Keep,
                Dress = piece => ChandelierLight.Warm(piece, ChandelierShapes.AntlerFlames()),
            },
            new PieceDef("EBP_ChandelierIron", "piece_brazierceiling01", "ebp_furnishing_chandelier_iron", ChandelierShapes.Iron)
            {
                Cost = new[] { ("Iron", 4), ("Chain", 1), ("Resin", 8) }, Station = PieceDef.Forge, Health = 200f,
                Comfort = 1, ComfortGroup = Piece.ComfortGroup.Lantern, Keep = ChandelierLight.Keep,
                Dress = piece => ChandelierLight.Warm(piece, ChandelierShapes.IronFlames()),
            },
            new PieceDef("EBP_ChandelierCrystal", "piece_brazierceiling01", "ebp_furnishing_chandelier_crystal", ChandelierShapes.Crystal)
            {
                Cost = new[] { ("Crystal", 10), ("Silver", 3), ("Chain", 1), ("GreydwarfEye", 6) }, Station = PieceDef.Forge,
                Comfort = 1, ComfortGroup = Piece.ComfortGroup.Lantern, Keep = ChandelierLight.Keep,
                Dress = piece => ChandelierLight.Cool(piece, ChandelierShapes.CrystalFlames()),
            });
    }
}
