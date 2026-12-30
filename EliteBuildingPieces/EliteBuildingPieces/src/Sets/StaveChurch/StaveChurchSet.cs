using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Roofing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StaveChurch
{
    /// <summary>
    /// The set "27. Stave Church": what a stave church needs beyond the other sets: skirt roofs in tiers, a carved doorway, open galleries and a spire.
    /// </summary>
    public static class StaveChurchSet
    {
        private const string Words = "ebp_stavechurch_";

        public static readonly PieceSet Set = new PieceSet("27. Stave Church", "Stave Church Pieces",
            "Skirt roofs in tiers, a carved doorway, open galleries and a spire.",
            Row("SkirtRoof45", "wood_roof_45", 2, Pitched(SkirtRoofs.Straight))
                .Concat(Row("SkirtOuter45", "wood_roof_ocorner_45", 2, Pitched(SkirtRoofs.Outer)))
                .Concat(Row("SkirtInner45", "wood_roof_icorner_45", 1, Pitched(SkirtRoofs.Inner)))
                .Concat(Row("CarvedDoorway", "woodwall", 10, Doorways.Carved))
                .Concat(Row("GalleryBay", "woodwall", 3, Galleries.Bay))
                .Concat(Row("GalleryPost", "wood_pole2", 2, Galleries.Post))
                .Concat(Row("CrossBrace", "wood_beam", 2, Galleries.Brace))
                .Concat(Row("SpireShaft", "woodwall", 8, Spires.Shaft))
                .Concat(Row("SpireFoot", "wood_roof_top_45", 6, Spires.Foot))
                .Concat(Row("SpirePoint", "wood_roof_top_67", 4, Spires.Tip))
                .Concat(Row("RidgeTurret", "wood_roof_top_45", 6, Spires.Turret))
                .ToArray());

        private static Action<Shape, Timber> Pitched(Action<Shape, RoofPitch, Timber> build) => (s, t) => build(s, RoofPitch.Mid, t);

        // One shape in every wood.
        private static IEnumerable<PieceDef> Row(string shape, string source, int units, Action<Shape, Timber> build, Action<PieceDef, Tier> more = null) =>
            Shaped.Wood(shape, source, Words + shape.ToLowerInvariant(), units, build, Tier.Woods, more);
    }
}