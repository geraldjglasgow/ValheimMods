using System.Linq;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// The set "25. Ship Roofs": a hall roof made of an overturned longship, its ribs seen from inside and a carved stem at each end.
    /// </summary>
    public static class ShipRoofsSet
    {
        public static readonly PieceSet Set = new PieceSet("25. Ship Roofs", "Ship Roof Pieces",
            "A hall roof made of an overturned longship: hull, ribs and carved stems.",
            Shaped.Wood("ShipHull", "wood_roof", "ebp_shiproofs_hull", 10, ShipShapes.Middle, Tier.Woods)
                .Concat(Shaped.Wood("ShipHullSmoke", "wood_roof", "ebp_shiproofs_smoke", 10, ShipShapes.Smoke, Tier.Woods))
                .Concat(Shaped.Wood("ShipBow", "wood_roof", "ebp_shiproofs_bow", 10, ShipShapes.Narrowing, Tier.Woods))
                .Concat(Shaped.Wood("ShipStem", "wood_roof", "ebp_shiproofs_stem", 8, ShipShapes.StemEnd, Tier.Woods))
                .Concat(Shaped.Wood("StemCurl", "wood_dragon1", "ebp_shiproofs_curl", 4, ShipShapes.Curl, Tier.Woods))
                .ToArray());
    }
}
