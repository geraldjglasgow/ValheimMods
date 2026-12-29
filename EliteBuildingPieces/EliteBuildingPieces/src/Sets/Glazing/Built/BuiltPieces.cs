using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crystal;

namespace EliteBuildingPieces.Sets.Glazing.Built
{
    /// <summary>The bay and the dormer window in the hammer, in every wood.</summary>
    public static class BuiltPieces
    {
        public static IEnumerable<PieceDef> All() =>
            Shaped.Wood("BayWindow", CrystalSet.Wall, "ebp_glazing_baywindow", 8, BayWindow.Build, Tier.Woods, (piece, tier) =>
            {
                (piece.Cost, piece.Dress) = (tier.Cost(8, ("Crystal", 4)), BayWindow.Dress);
                (piece.Comfort, piece.ComfortGroup) = (1, Piece.ComfortGroup.Chair);
            }).Concat(Shaped.Wood("DormerWindow", CrystalSet.Wall, "ebp_glazing_dormerwindow", 6, DormerWindow.Build, Tier.Woods, (piece, tier) =>
            {
                (piece.Cost, piece.Dress) = (tier.Cost(6, ("Crystal", 3)), CrystalSkylights.DressRoof);
                (piece.Usage, piece.IconFromBehind) = (Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Roof, true);
            }));
    }
}
