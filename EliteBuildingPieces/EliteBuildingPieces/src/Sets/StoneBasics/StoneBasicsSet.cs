using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using EliteBuildingPieces.Sets.Rounds;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StoneBasics
{
    /// <summary>
    /// The set "13. Stone Basics": the shapes one stone has and another lacks, so stone, black marble and grausten can each
    /// build a whole house or castle. On the game's own snap points, each as thick as its stone's walls. The rest of the
    /// stones' shapes are the game's or the castle set's.
    /// </summary>
    public static class StoneBasicsSet
    {
        private const string Wall = "stone_wall_2x1";
        private const Piece.UsageTagFlags Building = Piece.UsageTagFlags.Building;

        public static readonly PieceSet Set = new PieceSet("13. Stone Basics", "Stone Basic Pieces",
            "Walls, gables, floors, stairs, battlements and arrow slits in every stone.",
            Walls().Concat(Gables()).Concat(Inverted()).Concat(Peaks()).Concat(Bearing()).Concat(Ground()).Concat(Tops()).Concat(Fences()).Concat(Rails()).Concat(Spans()).ToArray());

        private static IEnumerable<PieceDef> Walls() =>
            Of("Wall1x1", Wall, 2, StoneSmall.Wall, null, "Piece_grausten_wall_1x2", Tier.Stone, Tier.Marble);

        // The low and the middle one stand beside the castle set's; the game weighs each from inside its tall side.
        private static IEnumerable<PieceDef> Gables() =>
            Of("Gable67", Wall, 6, StoneGables.Steep, CastleStone.Weight(0.3f, 0.9f, 0f), "EBP_StoneGable45")
                .Concat(Of("Gable26", Wall, 3, StoneGables.Low, CastleStone.Weight(0.3f, 0.35f, 0f), null, Tier.Stone))
                .Concat(Of("Gable45", Wall, 4, StoneGables.Mid, CastleStone.Weight(0.3f, 0.7f, 0f), null, Tier.Stone));

        // Weighed from the upper end of their upright side: stone holds nothing sideways, so what holds them has to lie below
        // that point, a course of the wall beside them or the gable they lie on.
        private static IEnumerable<PieceDef> Inverted() =>
            Of("GableInverted26", Wall, 3, StoneGables.LowInverted, CastleStone.Weight(0.85f, 1.1f, 0f))
                .Concat(Of("GableInverted45", Wall, 4, StoneGables.MidInverted, CastleStone.Weight(0.85f, 1.95f, 0f)))
                .Concat(Of("GableInverted67", Wall, 6, StoneGables.SteepInverted, CastleStone.Weight(0.85f, -0.3f, 0f)));

        private static IEnumerable<PieceDef> Peaks() =>
            Of("GablePeak26", Wall, 2, StoneGables.LowPeak)
                .Concat(Of("GablePeak45", Wall, 3, StoneGables.MidPeak))
                .Concat(Of("GablePeak67", Wall, 4, StoneGables.SteepPeak));

        private static IEnumerable<PieceDef> Bearing() =>
            Of("Lintel", Wall, 4, StoneBearers.Lintel, null, "stone_arch", Tier.Grausten)
                .Concat(Of("Buttress", Wall, 5, StoneBearers.Buttress, CastleStone.Weight(0f, 0.5f, -0.45f)));

        private static IEnumerable<PieceDef> Ground() =>
            Of("Floor1x1", "stone_floor_2x2", 3, StoneSmall.Floor, null, "stone_floor_2x2", Tier.Grausten)
                .Concat(Of("Ladder", "Piece_grausten_stone_ladder", 5, StoneSmall.SteepStair, Stepped, "stone_stair", Tier.Grausten).Select(Stair));

        // The game shifts the picture on each of its grausten pieces by a chance of its own; on another stone's that would show
        // the wrong part of it.
        private static void Stepped(GameObject stair)
        {
            CastleStone.Weight(0f, 0.5f, 0.15f)(stair);
            if (stair.TryGetComponent(out RandomMaterialValues shifted))
                UnityEngine.Object.DestroyImmediate(shifted);
        }

        private static PieceDef Stair(PieceDef stair)
        {
            (stair.IconFromBehind, stair.Keep) = (true, StoneSmall.JumpTriggers);
            return stair;
        }

        // The walkway is weighed from just over the wall it hangs on, whose top then lies below.
        private static IEnumerable<PieceDef> Tops() =>
            Of("Battlement", Wall, 5, AshlarTops.Battlement, null, null, Tier.Stone)
                .Concat(Of("BattlementCorner", Wall, 7, AshlarTops.Corner, null, null, Tier.Stone))
                .Concat(Of("ArrowSlit", Wall, 5, AshlarTops.ArrowSlit, null, null, Tier.Stone))
                .Concat(Of("Walkway", Wall, 6, StoneBearers.Walkway, CastleStone.Weight(0f, 0.3f, -0.1f), "EBP_StoneArrowSlit").Select(p => Used(p, Piece.UsageTagFlags.Defense | Piece.UsageTagFlags.Floor)));

        private static IEnumerable<PieceDef> Fences() =>
            Of("Railing", Wall, 4, StoneFences.Balustrade, null, "stone_fence", Tier.Stone).Concat(Shaped.Stone("FenceGate", "iron_grate", Word("FenceGate"), 4, StoneFences.Gate, Tier.Stones, Swinging));

        // The game has the big wall and floor in stone and grausten; black marble's cost two and four of its small ones.
        private static IEnumerable<PieceDef> Spans() =>
            Of("Wall4x2", Wall, 8, (s, _) => StoneSpans.Wall(s), null, "blackmarble_2x2x1", Tier.Stone, Tier.Grausten)
                .Concat(Of("Floor4x4", "stone_floor_2x2", 16, (s, _) => StoneSpans.Floor(s), null, "blackmarble_floor", Tier.Stone, Tier.Grausten));

        // The balustrade going up: beside a straight stair, and round a spiral one both ways.
        private static IEnumerable<PieceDef> Rails() =>
            Of("StairRail", Wall, 4, StoneStairRails.Straight, null, "stone_fence")
                .Concat(Of("SpiralRail", Wall, 4, StoneStairRails.Spiral, Spiralled(1f), "stone_fence").Select(Outside))
                .Concat(Of("SpiralRailMirrored", Wall, 4, (s, m) => OtherHand.Of(s, o => StoneStairRails.Spiral(o, m)), Spiralled(-1f), "stone_fence").Select(Outside));

        // Weighed on the rail itself, a long way from its pivot at the newel.
        private static Action<GameObject> Spiralled(float side)
        {
            Vector3 middle = TowerRing.At(TowerRing.Section * 0.5f, StoneStairRails.Radius, 0.9f);
            return CastleStone.Weight(middle.x * side, middle.y, middle.z);
        }

        // Its icon shows it from outside the stair.
        private static PieceDef Outside(PieceDef rail)
        {
            rail.IconFromBehind = true;
            return rail;
        }

        // With its metal leaves it is half as strong again as the stone alone, as every banded door.
        private static void Swinging(PieceDef gate, Tier tier)
        {
            (gate.Cost, gate.Health, gate.Dress) = (tier.Cost(4, (tier.Metal.Item, 2)), tier.Health * 1.5f, Swing.Dress);
            Used(gate, Building | Piece.UsageTagFlags.Doors);
        }

        private static PieceDef Used(PieceDef piece, Piece.UsageTagFlags usage)
        {
            piece.Usage = usage;
            return piece;
        }

        private static string Word(string shape) => "ebp_stonebasics_" + shape.ToLowerInvariant();

        // The shape in every stone but those that have it.
        private static IEnumerable<PieceDef> Of(string shape, string source, int stones, Action<Shape, Mason> build, Action<GameObject> weigh = null, string after = null, params Tier[] have) =>
            Shaped.Stone(shape, source, Word(shape), stones, build, Tier.But(Tier.Stones, have), (piece, tier) =>
            {
                (piece.Dress, piece.After) = (weigh, after);
                // Grausten's health goes by size in the game: 1000 a square metre, 2000 for two by two.
                if (tier == Tier.Grausten && stones <= 3)
                    piece.Health = tier.Health * 0.5f;
            });
    }
}
