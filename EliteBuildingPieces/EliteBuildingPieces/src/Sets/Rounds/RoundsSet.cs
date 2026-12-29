using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// The set "14. Round Towers": the stone castle's round tower and its spiral stair in every wood and stone, both ways
    /// round, all on one plan (<see cref="TowerRing"/>), so that a finewood stair climbs a grausten tower.
    /// </summary>
    public static class RoundsSet
    {
        private const string Turn = "SpiralStair", OtherTurn = "SpiralStairMirrored", Wall = "TowerWall", Battlement = "TowerBattlement", Floor = "TowerFloor", Cone = "ConeRoof", Dome = "DomeRoof";
        private const string Word = "ebp_rounds_";

        // Stone the castle set has already, but for the stair that turns the other way.
        private static readonly IEnumerable<Tier> stones = Tier.But(Tier.Stones, Tier.Stone);

        public static readonly PieceSet Set = new PieceSet("14. Round Towers", "Round Tower Pieces",
            "Spiral stairs, round walls, floors, battlements and tower roofs in every wood and stone.", Woods().Concat(Stones()).ToArray());

        private static IEnumerable<PieceDef> Woods() =>
            Shaped.Wood(Turn, "wood_stair", Word + "stair", 3, WoodSpiral.Section, Tier.Woods, Stair("wood_stepladder"))
                .Concat(Shaped.Wood(OtherTurn, "wood_stair", Word + "stair_left", 3, (s, t) => OtherHand.Of(s, o => WoodSpiral.Section(o, t)), Tier.Woods, Stair()))
                .Concat(Shaped.Wood(Wall, "woodwall", Word + "wall", 3, WoodTower.Wall, Tier.Woods, Outside))
                .Concat(Shaped.Wood(Battlement, "woodwall", Word + "battlement", 3, WoodTower.Battlement, Tier.Woods, Outside))
                .Concat(Shaped.Wood(Floor, "wood_floor", Word + "floor", 2, WoodSlice.Floor, Tier.Woods, (piece, _) => piece.Dress = CastleStone.Weight(0f, 0.1f, 1.2f)))
                .Concat(Shaped.Wood(Cone, "wood_roof_45", Word + "cone", 5, RoundRoofs.Cone, Tier.Woods, Roof))
                .Concat(Shaped.Wood(Dome, "wood_roof_45", Word + "dome", 5, RoundRoofs.Dome, Tier.Woods, Roof));

        private static IEnumerable<PieceDef> Stones() =>
            Shaped.Stone(Turn, "stone_stair", Word + "stair", 6, SawnTower.Spiral, stones, Stair("EBP_TowerStair"))
                .Concat(Shaped.Stone(OtherTurn, "stone_stair", Word + "stair_left", 6, (s, m) => OtherHand.Of(s, o => Spiral(o, m)), Tier.Stones, Stair()))
                .Concat(Shaped.Stone(Wall, "stone_wall_2x1", Word + "wall", 6, SawnTower.Wall, stones))
                .Concat(Shaped.Stone(Battlement, "stone_wall_2x1", Word + "battlement", 6, SawnTower.Battlement, stones))
                .Concat(Shaped.Stone(Floor, "stone_floor_2x2", Word + "floor", 5, SawnTower.Floor, stones, (piece, _) => piece.Dress = CastleStone.Weight(0f, 0f, 1.2f)))
                .Concat(Shaped.Stone(Cone, "piece_grausten_roof_45", Word + "cone", 9, RoundRoofs.Cone, Tier.Stones, Roof))
                .Concat(Shaped.Stone(Dome, "piece_grausten_roof_45", Word + "dome", 9, RoundRoofs.Dome, Tier.Stones, Roof));

        private static void Spiral(Shape s, Mason m)
        {
            if (m.Sawn)
                SawnTower.Spiral(s, m);
            else
                CastleStair.Section(s, m);
        }

        // Weighed at the newel, where the sections stand on each other.
        private static Action<PieceDef, Tier> Stair(string after = null) => (piece, tier) =>
        {
            (piece.Dress, piece.IconFromBehind, piece.After) = (CastleStone.Weight(0f, 0.5f, 0f), true, after);
            // The cost of the game's own stair of it, metal band and all.
            if (tier == Tier.Yggdrasil)
                piece.Cost = tier.Cost(5, ("Copper", 2));
        };

        private static void Roof(PieceDef piece, Tier tier) => (piece.Dress, piece.IconFromBehind) = (made => RoofDress.Fit(made, tier == Tier.Darkwood), true);

        // A round piece's front, where the builder stands, is the tower's inside: its icon shows the other face.
        private static void Outside(PieceDef piece, Tier tier) => piece.IconFromBehind = true;
    }
}
