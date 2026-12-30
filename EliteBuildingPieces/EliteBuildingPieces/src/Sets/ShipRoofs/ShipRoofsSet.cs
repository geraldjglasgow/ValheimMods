using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// The set "25. Ship Roofs": a hall roof made of an overturned longship, its ribs seen from inside and a carved stem at each end.
    /// </summary>
    public static class ShipRoofsSet
    {
        private const string Words = "ebp_shiproofs_";

        // The game's darkwood roof the very first piece stands after; every other piece follows by itself.
        private const string After = "darkwood_roof_top_67";

        // One row per shape: the game piece it copies, its word, its cost in the plain wood piece's wood, whether it is
        // a roof (the curl is no roof, only weighed), and where its weight lies in the piece's frame.
        private static readonly (string Shape, string Source, string Word, int Units, bool Roof, Action<Shape, Timber> Build, Vector3 Weight)[] Rows =
        {
            ("ShipHull", "wood_roof", "hull", 10, true, ShipShapes.Middle, new Vector3(0f, 0.4f, 0f)),
            ("ShipHullSmoke", "wood_roof", "smoke", 10, true, ShipShapes.Smoke, new Vector3(0f, 0.4f, 0f)),
            ("ShipBow", "wood_roof", "bow", 12, true, ShipShapes.Narrowing, new Vector3(0f, 0.4f, -0.9f)),
            ("ShipStem", "wood_roof", "stem", 8, true, ShipShapes.StemEnd, new Vector3(0f, 1.6f, -0.4f)),
            ("StemCurl", "wood_dragon1", "curl", 4, false, StemCurl.Carve, new Vector3(0f, 0.3f, 0f)),
        };

        public static readonly PieceSet Set = new PieceSet("25. Ship Roofs", "Ship Roof Pieces",
            "A hall roof made of an overturned longship: hull, ribs and carved stems.",
            Rows.SelectMany(Row).ToArray());

        // One shape in every wood, at units in the plain wood piece's wood (Tier.Cost makes that the tier's own), seen
        // from behind and weighed at its weight. The curl's cost is 4 of the tier's item in every wood, Timberwood too,
        // darkwood's tar as well, as the beast heads of the carved wood set are: not units, because Tier.Cost would
        // multiply by Timberwood's 2.
        private static IEnumerable<PieceDef> Row((string Shape, string Source, string Word, int Units, bool Roof, Action<Shape, Timber> Build, Vector3 Weight) row) =>
            Shaped.Wood(row.Shape, row.Source, Words + row.Word, row.Units, row.Build, Tier.Woods, (piece, tier) =>
            {
                (piece.IconFromBehind, piece.Dress) = (true, row.Roof ? HullDress.Roof(row.Weight) : HullDress.Weighed(row.Weight));
                if (piece.Prefab == "EBP_ShipHull_Wood")
                    piece.After = After;
                if (!row.Roof)
                    piece.Cost = Price(tier);
            });

        private static (string Item, int Amount)[] Price(Tier tier)
        {
            List<(string Item, int Amount)> cost = new List<(string Item, int Amount)> { (tier.Item, 4) };
            if (tier.Extra != null)
                cost.Add((tier.Extra, 1));
            return cost.ToArray();
        }
    }
}