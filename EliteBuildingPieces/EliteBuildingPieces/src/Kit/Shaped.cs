using System;
using System.Collections.Generic;
using System.Linq;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// One shape made in every material of a stuff: each material gives a piece of its own (<c>EBP_Wall2x2_Finewood</c>), with
    /// that material's cost, station, health, hold and damage rules, all of one family so the hammer shows them as one
    /// entry. The shape function gets the material's look.
    /// </summary>
    public static class Shaped
    {
        /// <summary>A wooden shape in the tiers given; units is its cost in the plain wood piece's wood.</summary>
        public static IEnumerable<PieceDef> Wood(string shape, string source, string word, int units, Action<Shape, Timber> build, IEnumerable<Tier> tiers, Action<PieceDef, Tier> more = null) =>
            tiers.Select(tier => Make(shape, source, word, units, s => build(s, Timber.Of(tier)), tier, more));

        /// <summary>A stone shape in the tiers given; units is its cost in stone.</summary>
        public static IEnumerable<PieceDef> Stone(string shape, string source, string word, int units, Action<Shape, Mason> build, IEnumerable<Tier> tiers, Action<PieceDef, Tier> more = null) =>
            tiers.Select(tier => Make(shape, source, word, units, s => build(s, Mason.Of(tier)), tier, more));

        /// <summary>A metal shape in the metals given; bars is its cost, share the part of a gate's health it has (bars a half).</summary>
        public static IEnumerable<PieceDef> InMetal(string shape, string source, string word, int bars, float share, Action<Shape, Metal> build, IEnumerable<Metal> metals, Action<PieceDef, Metal> more = null) =>
            metals.Select(metal =>
            {
                PieceDef piece = new PieceDef("EBP_" + shape + "_" + metal.Key, source, word, s => build(s, metal))
                {
                    Cost = new[] { (metal.Item, bars) }, Station = metal.Station, Health = metal.Health * share, Holds = WearNTear.MaterialType.Iron,
                    Traits = metal == Metal.Flametal ? "flametal_gate" : "iron_grate", Category = Piece.PieceCategory.BuildingWorkbench,
                    Family = shape, Stuff = Stuff.Metal, Rank = Array.IndexOf(Metal.All, metal), Of = metal.Word,
                };
                more?.Invoke(piece, metal);
                return piece;
            });

        private static PieceDef Make(string shape, string source, string word, int units, Action<Shape> build, Tier tier, Action<PieceDef, Tier> more)
        {
            PieceDef piece = new PieceDef("EBP_" + shape + "_" + tier.Key, source, word, build) { Cost = tier.Cost(units), Family = shape, Of = tier.Word };
            Made(piece, tier);
            more?.Invoke(piece, tier);
            return piece;
        }

        /// <summary>A piece that has a name of its own joins the entry its shape has in the hammer, in its tier.</summary>
        public static PieceDef Joined(PieceDef piece, Tier tier, string family)
        {
            piece.Family = family;
            return Made(piece, tier);
        }

        /// <summary>
        /// Gives a piece its tier's station, tab, health, hold, damage rules and place in the switch (not its cost, name or
        /// family): also for the pieces made before the tiers were.
        /// </summary>
        public static PieceDef Made(PieceDef piece, Tier tier)
        {
            (piece.Station, piece.Category, piece.Health, piece.Holds, piece.Traits) = (tier.Station, tier.Category, tier.Health, tier.Holds, tier.Traits);
            piece.Stuff = tier.Stuff;
            piece.Rank = Array.IndexOf(tier.Stuff == Stuff.Timber ? Tier.Woods : Tier.Stones, tier);
            return piece;
        }
    }
}