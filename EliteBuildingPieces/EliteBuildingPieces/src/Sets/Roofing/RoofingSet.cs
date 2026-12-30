using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// The set "17. Roofs": the game's three roof slopes, each with its ridge and corners, in every wood and stone the game has
    /// no roof of, and a turf roof.
    /// </summary>
    public static class RoofingSet
    {
        private const int Wood = 2, Stones = 5, TurfWood = 3;

        // Stone holds nothing sideways and marble little: a second row of tiles would fall while the roof is being built. The game
        // gives its own stone roof grausten's hold, which carries one from the wall to the ridge of a 6 m wide house.
        private const WearNTear.MaterialType Hung = WearNTear.MaterialType.Ashstone;

        // The game has roofs of plain wood (thatch) and darkwood (shingles).
        private static readonly Tier[] woods = Tier.But(Tier.Woods, Tier.Wood, Tier.Darkwood).ToArray();

        public static readonly PieceSet Set = new PieceSet("17. Roofs", "Roof Pieces",
            "Roofs of three slopes with ridges and corners in every wood and stone, and turf roofs.",
            RoofPitch.All.SelectMany(Pieces).Concat(Turf(RoofPitch.Low)).Concat(Turf(RoofPitch.Mid)).ToArray());

        // The game has grausten's 45 degree slope and the two halves of its valley, but no ridge and no hip.
        private static IEnumerable<PieceDef> Pieces(RoofPitch pitch)
        {
            IEnumerable<Tier> stones = pitch == RoofPitch.Mid ? Tier.But(Tier.Stones, Tier.Grausten) : Tier.Stones;
            return Shape("Roof", pitch, pitch.Slope, RoofShapes.Slope, stones)
                .Concat(Shape("Ridge", pitch, pitch.Ridge, RoofShapes.Ridge, Tier.Stones))
                .Concat(Shape("RoofInner", pitch, pitch.Inner, RoofShapes.Inner, stones))
                .Concat(Shape("RoofOuter", pitch, pitch.Outer, RoofShapes.Outer, Tier.Stones))
                .Concat(RoofFinishers.Of(pitch));
        }

        private static IEnumerable<PieceDef> Shape(string shape, RoofPitch pitch, string source, Action<Shape, RoofPitch, RoofCover> build, IEnumerable<Tier> stones)
        {
            string name = shape + pitch.Name, word = "ebp_roofing_" + name.ToLowerInvariant();
            return Shaped.Wood(name, source, word, Wood, (s, t) => build(s, pitch, RoofCovers.Of(t.Tier)), woods, More)
                .Concat(Shaped.Stone(name, source, word, Stones, (s, m) => build(s, pitch, RoofCovers.Of(m.Tier)), stones, More));
        }

        /// <summary>What every piece of a roof is besides its shape and cost.</summary>
        internal static void More(PieceDef piece, Tier tier)
        {
            (piece.IconFromBehind, piece.Dress) = (true, RoofDress.Dress);
            // The first of all stands after the game's last shingle roof, the rest after one another.
            if (piece.Prefab == "EBP_Roof26_Finewood")
                piece.After = "darkwood_roof_top_67";
            if (tier.Stuff == Stuff.Masonry)
                piece.Holds = Hung;
            if (tier == Tier.Grausten)
                piece.Health = 800f;
        }

        // A turf roof has a name of its own and no other material; the four finishers follow the four basic pieces.
        private static IEnumerable<PieceDef> Turf(RoofPitch pitch) => new[]
        {
            One("Roof", pitch.Slope, pitch, RoofShapes.Slope, TurfWood), One("Ridge", pitch.Ridge, pitch, RoofShapes.Ridge, TurfWood),
            One("Inner", pitch.Inner, pitch, RoofShapes.Inner, TurfWood), One("Outer", pitch.Outer, pitch, RoofShapes.Outer, TurfWood),
        }.Concat(RoofFinishers.Turf(pitch));

        /// <summary>One turf piece of a shape: a name of its own, made of wood, dressed like turf.</summary>
        internal static PieceDef One(string shape, string source, RoofPitch pitch, Action<Shape, RoofPitch, RoofCover> build, int wood) =>
            new PieceDef("EBP_Turf" + shape + pitch.Name, source, "ebp_roofing_turf_" + (shape + pitch.Name).ToLowerInvariant(), s => build(s, pitch, RoofCovers.Turf))
            {
                Cost = new[] { ("Wood", wood) }, Category = Piece.PieceCategory.BuildingWorkbench, IconFromBehind = true, Dress = RoofDress.DressTurf,
            };
    }
}