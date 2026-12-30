using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Heads;
using EliteBuildingPieces.Sets.Castle;

namespace EliteBuildingPieces.Sets.CarvedWood
{
    /// <summary>
    /// The set "26. Carved Wood": posts, beams and panels carved with knotwork, runes and beast heads, in every wood.
    /// </summary>
    public static class CarvedWoodSet
    {
        private const string Words = "ebp_carvedwood_";

        // What a shape costs in the tier's own item: the amount for the five plain woods (Wood, Finewood, Darkwood,
        // Yggdrasil, Ashwood), then core wood and Timberwood. Core wood and Timberwood differ from the plain woods
        // because the game's own pieces there do: a core wood log is one piece of a log pole, and the game's
        // Timberwood pole costs 2 and its wall 4. Darkwood's tar is not here: the tier's Extra adds it.
        private static readonly (int Plain, int Core, int Timber) Post = (3, 2, 3);
        private static readonly (int Plain, int Core, int Timber) Panel = (3, 6, 6);
        private static readonly (int Plain, int Core, int Timber) Head = (4, 4, 4);

        public static readonly PieceSet Set = new PieceSet("26. Carved Wood", "Carved Wood Pieces",
            "Posts, beams and panels with knotwork, runes and beast heads in every wood.",
            Row("CarvedPost", "wood_pole2", "wood_pole2", Post, CarvedPosts.Knotwork)
                .Concat(Row("RunePost", "wood_pole2", null, Post, CarvedPosts.Runes))
                .Concat(Row("CarvedBeam", "wood_beam", "wood_beam", Post, CarvedBeams.RingChain))
                .Concat(Heads())
                .Concat(Row("CarvedPanel", "woodwall", "woodwall", Panel, CarvedPanels.Great))
                .ToArray());

        // The four beast heads, each shown from behind: it faces away from the post or beam it crowns. The game's dragon, which they
        // copy, is three times as long and weighed a metre in front of its foot; these are weighed over the timber they stand on.
        private static IEnumerable<PieceDef> Heads() => new (string, Action<Shape, Timber>)[]
        {
            ("HeadDragon", DragonHead.Carve), ("HeadRaven", RavenHead.Carve), ("HeadWolf", WolfHead.Carve), ("HeadSerpent", SerpentHead.Carve),
        }.SelectMany(head => Row(head.Item1, "wood_dragon1", null, Head, head.Item2, (piece, _) => (piece.IconFromBehind, piece.Dress) = (true, CastleStone.Weight(0f, 0.3f, 0f))));

        // One shape in every wood, at the cost the table above gives it, standing after `after` (null: after the piece
        // before it in the set). The cost is set as the amount it is, not as units, because Tier.Cost would multiply
        // by Timberwood's 2.
        private static IEnumerable<PieceDef> Row(string shape, string source, string after, (int Plain, int Core, int Timber) cost, Action<Shape, Timber> build, Action<PieceDef, Tier> more = null) =>
            Shaped.Wood(shape, source, Words + shape.ToLowerInvariant(), cost.Plain, build, Tier.Woods, (piece, tier) =>
            {
                piece.Cost = Price(tier, Amount(tier, cost));
                piece.After = after;
                more?.Invoke(piece, tier);
            });

        private static int Amount(Tier tier, (int Plain, int Core, int Timber) cost) =>
            tier == Tier.CoreWood ? cost.Core : tier == Tier.Timberwood ? cost.Timber : cost.Plain;

        private static (string Item, int Amount)[] Price(Tier tier, int amount)
        {
            List<(string Item, int Amount)> cost = new List<(string Item, int Amount)> { (tier.Item, amount) };
            if (tier.Extra != null)
                cost.Add((tier.Extra, 1));
            return cost.ToArray();
        }
    }
}