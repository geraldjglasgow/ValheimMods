using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The set "21. Houses and Trade": balconies in every material, lifts between two floors, a market stall that sells
    /// while its owner is away, and dials that tell the hour by the sun and by the moon.
    /// </summary>
    public static class TownSet
    {
        private const Piece.UsageTagFlags Floor = Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Floor;
        private const string WoodFloor = "wood_floor", Pole = "wood_pole_log", StoneFloor = "stone_floor_2x2", StoneBlock = "stone_wall_1x1";

        public static readonly PieceSet Set = new PieceSet("21. Houses and Trade", "House and Trade Pieces",
            "A balcony, a lift, a market stall, a sundial and a moon dial.",
            Balconies().Concat(Lifts()).Concat(new[] { Stall() }).Concat(Dials()).ToArray());

        // A shape's first material stands beside a game piece in the hammer, and the others with it.
        private static IEnumerable<PieceDef> First(string after, IEnumerable<PieceDef> pieces) => pieces.Select((piece, i) =>
        {
            piece.After = i == 0 ? after : piece.After;
            return piece;
        });

        private static IEnumerable<PieceDef> Balconies() =>
            First("wood_floor_1x1", Shaped.Wood("Balcony", WoodFloor, "ebp_town_balcony", 6, BalconyWood.Straight, Tier.Woods, Hung(_ => BalconyWood.Weight(false))))
                .Concat(Shaped.Wood("BalconyCorner", WoodFloor, "ebp_town_balcony_corner", 8, BalconyWood.Corner, Tier.Woods, Hung(_ => BalconyWood.Weight(true))))
                .Concat(First("stone_floor", Shaped.Stone("Balcony", StoneFloor, "ebp_town_balcony", 8, BalconyStone.Straight, Tier.Stones, Hung(t => BalconyStone.Weight(t, false)))))
                .Concat(Shaped.Stone("BalconyCorner", StoneFloor, "ebp_town_balcony_corner", 10, BalconyStone.Corner, Tier.Stones, Hung(t => BalconyStone.Weight(t, true))));

        // Rope for the slings and the hoist, and the wood's metal for its wheels.
        private static IEnumerable<PieceDef> Lifts() =>
            First("wood_stepladder", Shaped.Wood("Lift", WoodFloor, "ebp_town_lift", 8, LiftShape.SmallLift, Tier.Woods, Hoisting(8, 6, 1, Lift.Fit(LiftShape.Small))))
                .Concat(Shaped.Wood("LiftHead", Pole, "ebp_town_lift_head", 8, LiftHeadShape.SmallHead, Tier.Woods, Hoisting(8, 4, 2, LiftHead.Fit(LiftShape.Small))))
                .Concat(Shaped.Wood("LiftLarge", WoodFloor, "ebp_town_lift_large", 24, LiftShape.LargeLift, Tier.Woods, Hoisting(24, 10, 2, Lift.Fit(LiftShape.Large))))
                .Concat(Shaped.Wood("LiftHeadLarge", Pole, "ebp_town_lift_head_large", 14, LiftHeadShape.LargeHead, Tier.Woods, Hoisting(14, 6, 3, LiftHead.Fit(LiftShape.Large))));

        private static Action<PieceDef, Tier> Hoisting(int wood, int rope, int metal, Action<GameObject> fit) => (piece, tier) =>
        {
            piece.Usage = Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Transport;
            piece.Cost = tier.Cost(wood, ("LeatherScraps", rope), (tier.Metal.Item, metal));
            piece.Dress = fit;
        };

        // The game's personal chest: only who built it may open it, and it cannot be taken down while something is in it.
        private static PieceDef Stall() => new PieceDef("EBP_MarketStall", "piece_chest_private", "ebp_town_stall", StallShape.Stall)
        {
            After = "piece_chest_private", Cost = new[] { ("FineWood", 16), ("LeatherScraps", 8), ("Raspberry", 4), ("BronzeNails", 8) },
            Usage = Piece.UsageTagFlags.Furniture | Piece.UsageTagFlags.Storage, Health = 400f, Dress = MarketStall.Fit,
        };

        private static IEnumerable<PieceDef> Dials() =>
            First("stone_pillar", Shaped.Stone("Sundial", StoneBlock, "ebp_town_sundial", 8, DialShape.Sundial, Tier.Stones, Telling(false)))
                .Concat(Shaped.Stone("MoonDial", StoneBlock, "ebp_town_moondial", 8, DialShape.MoonDial, Tier.Stones, Telling(true)));

        private static Action<PieceDef, Tier> Telling(bool night) => (piece, tier) =>
        {
            piece.Usage = Piece.UsageTagFlags.Decor;
            piece.Cost = tier.Cost(8, (DialShape.Of(tier, night).Item, night ? 2 : 1));
            piece.Dress = DialFace.Fit(night);
        };

        private static Action<PieceDef, Tier> Hung(Func<Tier, Action<GameObject>> weight) => (piece, tier) =>
        {
            piece.Usage = Floor;
            piece.Dress = weight(tier);
        };
    }
}
