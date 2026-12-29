using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// The set "19. Castle Works": what defends a castle beyond its walls (an overhanging battlement, a tar cauldron, an alarm
    /// bell, levers that open doors from afar) and the arches that carry a road to its gate.
    /// </summary>
    public static class DefencesSet
    {
        private const string Wall = "stone_wall_2x1", Candle = "Candle_resin";
        private const Piece.UsageTagFlags Defence = Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Defense, Decor = Piece.UsageTagFlags.Decor | Piece.UsageTagFlags.Doors;

        public static readonly PieceSet Set = new PieceSet("19. Castle Works", "Castle Work Pieces",
            "An overhanging battlement, a tar cauldron, an alarm bell, a secret lever and bridge arches.",
            Stones().Concat(Works()).ToArray());

        private static IEnumerable<PieceDef> Stones() =>
            Shaped.Stone("OverhangBattlement", Wall, "ebp_defences_overhang", 8, Overhang.Straight, Tier.Stones,
                    (piece, tier) => (piece.Usage, piece.Dress, piece.After) = (Defence, CastleStone.Weight(0f, -0.6f, 0f), First(tier, "stone_stair")))
                .Concat(Shaped.Stone("OverhangCorner", Wall, "ebp_defences_overhang_corner", 14, Overhang.Corner, Tier.Stones,
                    (piece, _) => (piece.Usage, piece.Dress) = (Defence, CastleStone.Weight(0.5f, -0.6f, 0.5f))))
                .Concat(Shaped.Stone("BridgeArch8", Wall, "ebp_defences_arch8", 14, BridgeArch.Eight.Half, Tier.Stones,
                    (piece, tier) => (piece.Dress, piece.After) = (BridgeArch.Eight.Foot, First(tier, "stone_arch"))))
                .Concat(Shaped.Stone("BridgeArch12", Wall, "ebp_defences_arch12", 26, BridgeArch.Twelve.Half, Tier.Stones,
                    (piece, _) => piece.Dress = BridgeArch.Twelve.Foot))
                .Concat(Shaped.Stone("BridgeParapet", Wall, "ebp_defences_parapet", 4, BridgeArch.Parapet, Tier.Stones));

        // Only a shape's first material names its place in the hammer; the others stand with it.
        private static string First(Tier tier, string after) => tier == Tier.Stone ? after : null;

        private static IEnumerable<PieceDef> Works()
        {
            yield return new PieceDef("EBP_TarCauldron", "wood_pole_log", "ebp_defences_cauldron", CauldronShape.Build)
            {
                Cost = new[] { ("Iron", 6), ("Wood", 10), ("Tar", 2) }, Station = PieceDef.Forge, Usage = Defence,
                Category = Piece.PieceCategory.BuildingWorkbench, Health = 600f, Dress = TarCauldron.Fit,
            };
            yield return new PieceDef("EBP_AlarmBell", "wood_pole_log", "ebp_defences_bell", BellShape.Build)
            {
                Cost = new[] { ("Bronze", 8), ("RoundLog", 6), ("Wood", 8), ("LeatherScraps", 4) }, Station = PieceDef.Forge, Usage = Defence,
                Category = Piece.PieceCategory.BuildingWorkbench, Dress = AlarmBell.Fit,
            };
            yield return new PieceDef("EBP_SecretCandlestick", Candle, "ebp_defences_candle", LeverShapes.Candlestick)
            {
                After = Candle, Cost = new[] { ("Bronze", 1), ("IronNails", 4), ("Resin", 2) }, Usage = Decor, Category = Piece.PieceCategory.Furniture,
                Holds = WearNTear.MaterialType.HardWood, Keep = new[] { DefencesDress.Flame }, Dress = DefencesDress.Candlestick,
            };
            yield return new PieceDef("EBP_SecretBooks", Candle, "ebp_defences_books", LeverShapes.Books)
            {
                Cost = new[] { ("FineWood", 2), ("LeatherScraps", 4), ("IronNails", 4) }, Usage = Decor, Category = Piece.PieceCategory.Furniture,
                Holds = WearNTear.MaterialType.HardWood, Dress = DefencesDress.Books,
            };
        }
    }
}
