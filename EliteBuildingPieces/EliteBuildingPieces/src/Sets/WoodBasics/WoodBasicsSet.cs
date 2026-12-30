using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using EliteBuildingPieces.Sets.LogHouse;
using EliteBuildingPieces.Sets.Rounds;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The set "12. Wood Basics": the plain building shapes in every wood that lacks them, so a house can be built of one wood
    /// from the floor to the ridge. Each shape is a row here: the game piece it copies, its cost in that piece's wood, and
    /// the woods that have it already. On the game pieces' sizes and snap points, so every wood goes with every other.
    /// </summary>
    public static class WoodBasicsSet
    {
        private const string Words = "ebp_woodbasics_";
        private const Piece.UsageTagFlags Defence = Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Wall | Piece.UsageTagFlags.Defense;

        // The game has these in plain wood, core wood, darkwood, ashwood or Timberwood, or an earlier set of ours does.
        private static readonly Tier[] framed = { Tier.Wood, Tier.CoreWood, Tier.Darkwood, Tier.Ashwood, Tier.Timberwood };

        // Rain does not wear it, as it does not wear the game's own gables, rafters, fences and stakewalls, though the wood's walls
        // do weather. (Before Set, which uses it.)
        private static readonly Action<GameObject> Outdoors = piece => piece.GetComponent<WearNTear>().m_noRoofWear = false;

        public static readonly PieceSet Set = new PieceSet("12. Wood Basics", "Wood Basic Pieces",
            "Walls, gables, floors, stairs, beams, ladders and railings in every wood the game leaves them out of.",
            Walls().Concat(Roofs()).Concat(Frames()).Concat(Ways()).Concat(Rails()).Concat(Defences()).Concat(Long()).Concat(Short()).ToArray());

        private static IEnumerable<PieceDef> Walls() => Row("Wall2x2", "woodwall", 2, WoodWalls.Wall, framed)
            .Concat(Row("Wall2x1", "wood_wall_half", 1, WoodWalls.Half, framed))
            .Concat(Row("Wall1x1", "wood_wall_quarter", 1, WoodWalls.Quarter, framed))
            .Concat(Row("Floor2x2", "wood_floor", 2, WoodFloors.Large, framed))
            .Concat(Row("Floor1x1", "wood_floor_1x1", 1, WoodFloors.Small, framed));

        // The bigger wall and floor, and the longer and shorter timbers, in the woods the game has no such piece in.
        private static IEnumerable<PieceDef> Long() => Row("Wall4x2", "woodwall", 4, Spans.Wall, new Tier[0])
            .Concat(Row("Floor4x4", "wood_floor", 8, Spans.Floor, new Tier[0]))
            .Concat(Row("Pole4m", "wood_pole2", 4, Lengths.Pole(4f), new[] { Tier.CoreWood, Tier.Darkwood, Tier.Timberwood }))
            .Concat(Row("Beam4m", "wood_beam", 4, Lengths.Beam(4f), new[] { Tier.CoreWood, Tier.Darkwood, Tier.Timberwood }));

        private static IEnumerable<PieceDef> Short() => Row("Pole1m", "wood_pole", 1, Lengths.Pole(1f), new[] { Tier.Wood, Tier.Ashwood }, Halved)
            .Concat(Row("Beam1m", "wood_beam_1", 1, Lengths.Beam(1f), new[] { Tier.Wood, Tier.Ashwood }, Halved));

        // The game's Timberwood pole of 2 m costs two Frostwood, so half of it costs one.
        private static void Halved(PieceDef piece, Tier tier)
        {
            if (tier == Tier.Timberwood)
                piece.Cost = new[] { (tier.Item, 1) };
        }

        // Upright, inverted and crossed under the ridge, for the three slopes of the game's roofs.
        private static IEnumerable<PieceDef> Roofs()
        {
            Tier[] inverted = { Tier.Wood, Tier.Darkwood, Tier.Ashwood, Tier.Timberwood }, crossed = { Tier.Wood, Tier.Ashwood, Tier.Timberwood };
            foreach ((string slope, string gable, string cross, float rise, float top, int logs) in new[]
            {
                ("26", "wood_wall_roof_a", "wood_wall_roof_top", 1f, 1.25f, 2),
                ("45", "wood_wall_roof_45", "wood_wall_roof_top_45", 2f, 2.25f, 3),
                ("67", "wood_wall_roof_67_a", "wood_wall_roof_top_67", 4f, 0f, 4),
            })
            {
                foreach (PieceDef piece in Row("Gable" + slope, gable, 2, WoodGables.Upright(rise), framed, Dry)
                    .Concat(Row("GableInverted" + slope, gable, 2, WoodGables.Inverted(rise, top), inverted, (piece, tier) => Logged(piece, tier, logs)))
                    .Concat(Row("GablePeak" + slope, cross, 2, WoodBeams.Cross(rise), crossed, Dry)))
                    yield return piece;
            }
        }

        private static IEnumerable<PieceDef> Frames() => Row("Pole", "wood_pole2", 2, WoodBeams.Pole, framed)
            .Concat(Row("Beam", "wood_beam", 2, WoodBeams.Beam, framed))
            .Concat(Row("Beam26", "wood_beam_26", 2, WoodBeams.Rafter(1f, 0f), framed, Dry))
            .Concat(Row("Beam45", "wood_beam_45", 2, WoodBeams.Rafter(2f, -1f), framed, Dry))
            .Concat(Row("Beam67", "wood_beam_67", 2, WoodBeams.Rafter(4f, 0f), framed, Dry))
            .Concat(Row("Arch", "darkwood_arch", 2, WoodArches.Arch, new[] { Tier.Darkwood, Tier.Ashwood }));

        private static IEnumerable<PieceDef> Ways() => Row("Stair", "wood_stair", 2, WoodStairs.Stair, new[] { Tier.Wood, Tier.Darkwood, Tier.Ashwood }, (piece, _) => piece.IconFromBehind = true)
            .Concat(Row("Ladder", "wood_stepladder", 2, WoodLadders.Ladder, new[] { Tier.Wood, Tier.CoreWood }, (piece, _) => piece.Keep = WoodLadders.Triggers))
            .Concat(Row("Railing", "wood_fence", 1, Railings.Railing, new[] { Tier.Wood }, Dry))
            .Concat(Row("FenceGate", "wood_fence_gate", 4, FenceGates.Gate, new[] { Tier.Wood }, (piece, _) => piece.Dress = Swinging));

        // The level railing going up: beside a straight stair, and round a spiral one both ways.
        private static IEnumerable<PieceDef> Rails() => Row("StairRail", "wood_fence", 1, StairRails.Straight, new Tier[0], Dry)
            .Concat(Row("SpiralRail", "wood_fence", 1, StairRails.Spiral, new Tier[0], Spiralled(1f)))
            .Concat(Row("SpiralRailMirrored", "wood_fence", 1, (s, t) => OtherHand.Of(s, o => StairRails.Spiral(o, t)), new Tier[0], Spiralled(-1f)));

        // Weighed on the rail itself, a long way from its pivot at the newel; its icon shows it from outside.
        private static Action<PieceDef, Tier> Spiralled(float side) => (piece, _) =>
        {
            Vector3 middle = TowerRing.At(TowerRing.Section * 0.5f, StairRails.Radius, 0.9f);
            (piece.Dress, piece.IconFromBehind) = (Outdoors + CastleStone.Weight(middle.x * side, middle.y, middle.z), true);
        };

        private static IEnumerable<PieceDef> Defences() => Row("Stakewall", "stake_wall", 4, StakeWalls.Wall, new[] { Tier.Wood, Tier.CoreWood, Tier.Yggdrasil, Tier.Ashwood }, Staked)
            .Concat(Row("Walkway", "stake_wall", 5, Walkways.Walkway, new[] { Tier.CoreWood }, (piece, _) =>
                (piece.Usage, piece.Dress) = (Piece.UsageTagFlags.Defense | Piece.UsageTagFlags.Floor, Outdoors + Palisade.Weigh)))
            .Concat(Row("ArrowSlit", "woodwall", 3, ArrowSlits.Slit, new Tier[0], (piece, _) => (piece.Usage, piece.Dress) = (Defence, Outdoors)))
            .Concat(Row("Battlement", "woodwall", 3, Parapets.Straight, new Tier[0], (piece, _) => (piece.Usage, piece.Dress) = (Defence, Outdoors)))
            .Concat(Row("BattlementCorner", "woodwall", 5, Parapets.Turned, new Tier[0], (piece, _) => (piece.Usage, piece.Dress) = (Defence, Outdoors + Parapets.Weigh)));

        // One shape in every wood but those that have it, beside the game piece it copies.
        private static IEnumerable<PieceDef> Row(string shape, string source, int units, Action<Shape, Timber> build, Tier[] have, Action<PieceDef, Tier> more = null) =>
            Shaped.Wood(shape, source, Words + shape.ToLowerInvariant(), units, build, Tier.But(Tier.Woods, have), (piece, tier) =>
            {
                piece.After = source;
                more?.Invoke(piece, tier);
            });

        // For what stands in the open or under a roof's edge.
        private static void Dry(PieceDef piece, Tier tier) => piece.Dress = Outdoors;

        // The log gables cost more the higher they are; upside down as much.
        private static void Logged(PieceDef piece, Tier tier, int logs)
        {
            Dry(piece, tier);
            if (tier == Tier.CoreWood)
                piece.Cost = tier.Cost(logs);
        }

        // The game's stakewall is two and a half times as strong as its wood's walls; so are these.
        private static void Staked(PieceDef piece, Tier tier) => (piece.Health, piece.Dress) = (tier.Health * 2.5f, Outdoors);

        private static void Swinging(GameObject gate)
        {
            Swing.Dress(gate);
            Outdoors(gate);
        }
    }
}
