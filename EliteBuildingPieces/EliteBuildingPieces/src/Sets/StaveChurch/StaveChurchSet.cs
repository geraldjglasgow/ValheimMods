using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using EliteBuildingPieces.Sets.Roofing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StaveChurch
{
    /// <summary>
    /// The set "27. Stave Church": what a stave church needs beyond the other sets: skirt roofs in tiers, a carved doorway, open galleries and a spire.
    /// A row here is one shape in every wood: the game piece it copies, its cost in that wood, and where the game weighs it from.
    /// </summary>
    public static class StaveChurchSet
    {
        private const string Words = "ebp_stavechurch_";

        // Rain does not wear what stands outside a church, as it does not wear the game's fences and gables. (Before Set, which uses it.)
        private static readonly Action<GameObject> Outdoors = piece => piece.GetComponent<WearNTear>().m_noRoofWear = false;

        public static readonly PieceSet Set = new PieceSet("27. Stave Church", "Stave Church Pieces",
            "Skirt roofs in tiers, a carved doorway, open galleries and a spire.",
            Skirts().Concat(Walks()).Concat(Ridge()).ToArray());

        private static IEnumerable<PieceDef> Skirts() => Row("SkirtRoof45", "wood_roof_45", 2, Pitched(SkirtRoofs.Straight), Roof("wood_roof_icorner_45"))
            .Concat(Row("SkirtOuter45", "wood_roof_ocorner_45", 2, Pitched(SkirtRoofs.Outer), Roof(null)))
            .Concat(Row("SkirtInner45", "wood_roof_icorner_45", 1, Pitched(SkirtRoofs.Inner), Roof(null, 0f)));

        private static IEnumerable<PieceDef> Walks() => Row("CarvedDoorway", "woodwall", 8, Doorways.Carved, Open("wood_door"))
            .Concat(Row("GalleryBay", "woodwall", 3, Galleries.Bay, Open(null)))
            .Concat(Row("GalleryPost", "wood_pole2", 2, Galleries.Post, Open(null)))
            .Concat(Row("CrossBrace", "wood_beam", 2, Galleries.Brace, Open(null)));

        // The higher a spire stands, the less holds it: its parts are weighed as near what they stand on as the game still sees that below them.
        private static IEnumerable<PieceDef> Ridge() => Row("SpireShaft", "woodwall", 10, Spires.Shaft, Open("wood_roof_top_67", 0.2f))
            .Concat(Row("SpireFoot", "wood_roof_top_45", 4, Spires.Foot, Roof(null, 0.2f)))
            .Concat(Row("SpirePoint", "wood_roof_top_67", 3, Spires.Tip, Roof(null, 0.2f)))
            .Concat(Row("RidgeTurret", "wood_roof_top_45", 6, Spires.Turret, Roof(null, 0.2f)));

        private static Action<Shape, Timber> Pitched(Action<Shape, RoofPitch, Timber> build) => (s, t) => build(s, RoofPitch.Mid, t);

        // A roof to the game, shown from its high side; weighed from this height, or where the kit does.
        private static Action<PieceDef> Roof(string after, float? weighed = null) => piece =>
            (piece.After, piece.IconFromBehind, piece.Dress) = (after, true, RoofDress.Dress + Weight(weighed));

        private static Action<PieceDef> Open(string after, float? weighed = null) => piece => (piece.After, piece.Dress) = (after, Outdoors + Weight(weighed));

        private static Action<GameObject> Weight(float? height) => height is float y ? CastleStone.Weight(0f, y, 0f) : null;

        // Only the first wood names the piece it stands after: the others follow it.
        private static IEnumerable<PieceDef> Row(string shape, string source, int units, Action<Shape, Timber> build, Action<PieceDef> more) =>
            Shaped.Wood(shape, source, Words + shape.ToLowerInvariant(), units, build, Tier.Woods, (piece, tier) =>
            {
                more(piece);
                piece.After = tier == Tier.Wood ? piece.After : null;
            });
    }
}