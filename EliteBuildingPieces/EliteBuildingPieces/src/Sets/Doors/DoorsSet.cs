using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The set "15. Doors": a small door, a large one and double doors in every tier the game or an earlier set left without,
    /// one look a tier; shuttered windows where there were none; and in every wood a round door, a trapdoor and a gate for
    /// livestock. Each copies a game piece that swings and holds up what stands on it (the game's ashwood and hexagonal
    /// doors hold nothing), so those two lend only their looks.
    /// </summary>
    public static class DoorsSet
    {
        private const string Light = "wood_door", Gate = "wood_gate", Heavy = "darkwood_gate", Shutter = "wood_window";
        private const Piece.UsageTagFlags Door = Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Doors;

        public static readonly PieceSet Set = new PieceSet("15. Doors", "Door Pieces",
            "Small, large and double doors and shuttered windows in every wood and stone, a round door, a trapdoor and a livestock gate.",
            Small().Concat(Large()).Concat(Double()).Concat(Windows()).Concat(Others()).ToArray());

        private static IEnumerable<PieceDef> Small() => new[]
        {
            After(Light, Wooden("DoorSmall", Light, "small", 4, 1, PanelDoor.Build, Tier.Finewood, DoorPlan.Small)),
            Wooden("DoorSmall", Light, "small", 4, 1, LogDoor.Build, Tier.CoreWood, DoorPlan.Small),
            Wooden("DoorSmall", Heavy, "small", 4, 1, HexDoor.Build, Tier.Yggdrasil, DoorPlan.Small),
            Wooden("DoorSmall", Heavy, "small", 4, 1, ArchDoor.Build, Tier.Ashwood, DoorPlan.Small),
        }.Concat(Tier.Stones.Select(tier => Masoned("DoorSmall", "small", 4, 4, 1, tier, DoorPlan.Small)));

        private static IEnumerable<PieceDef> Large() => new[]
        {
            After(Gate, Wooden("DoorLarge", Gate, "large", 10, 2, PanelDoor.Build, Tier.Finewood, DoorPlan.Large(3f))),
            Wooden("DoorLarge", Heavy, "large", 8, 2, HexDoor.Build, Tier.Yggdrasil, DoorPlan.Large(4f)),
        }.Concat(Tier.Stones.Select(tier => Masoned("DoorLarge", "large", 6, 6, 2, tier, DoorPlan.Large(3f))));

        // Two of the game's gates cost what two of them cost.
        private static IEnumerable<PieceDef> Double() => new[]
        {
            Wooden("DoorDouble", Gate, "double", 24, 2, GateHalves.Wood, Tier.Wood, DoorPlan.Double(3f)),
            Wooden("DoorDouble", Gate, "double", 18, 4, PanelDoor.Build, Tier.Finewood, DoorPlan.Double(3f)),
            Costing(Wooden("DoorDouble", Heavy, "double", 32, 8, GateHalves.Darkwood, Tier.Darkwood, DoorPlan.Double(4f)), ("Wood", 32), ("Iron", 8), ("Tar", 4)),
            Wooden("DoorDouble", Heavy, "double", 10, 2, ArchDoor.Build, Tier.Ashwood, DoorPlan.Double(3f)),
            Wooden("DoorDouble", Heavy, "double", 24, 8, GateHalves.Timberwood, Tier.Timberwood, DoorPlan.Double(6f)),
        }.Concat(Tier.Stones.Select(tier => Masoned("DoorDouble", "double", 10, 12, 4, tier, DoorPlan.Double(3f))));

        private static IEnumerable<PieceDef> Windows() =>
            Shaped.Wood("Window", Shutter, "ebp_doors_window", 4, Shutters.Wooden, new[] { Tier.Finewood, Tier.Yggdrasil }, (piece, tier) => Hung(piece, tier, 4, 1, 0f))
                .Concat(Shaped.Stone("Window", Shutter, "ebp_doors_window", 5, Shutters.Stone, new[] { Tier.Stone, Tier.Marble }, (piece, tier) =>
                {
                    Hung(piece, tier, 5, 1, 0f);
                    piece.Cost = new[] { (tier.Item, 5), (Boards(tier), 2), (tier.Metal.Item, 1) };
                }));

        private static IEnumerable<PieceDef> Others() =>
            Shaped.Wood("DoorRound", Light, "ebp_doors_round", 6, RoundDoor.Build, Tier.Woods, (piece, tier) => Hung(piece, tier, 6, 1, 0f))
                .Concat(Shaped.Wood("Trapdoor", Light, "ebp_doors_trapdoor", 6, Trapdoor.Build, Tier.Woods, (piece, tier) =>
                {
                    Hung(piece, tier, 6, 1, 0f);
                    (piece.Usage, piece.Dress) = (Door | Piece.UsageTagFlags.Floor, Hatch.Dress);
                }))
                .Concat(Shaped.Wood("LivestockGate", "wood_fence", "ebp_doors_livestock", 4, LivestockShape.Build, Tier.Woods, (piece, tier) =>
                {
                    (piece.Usage, piece.Dress) = (Piece.UsageTagFlags.Misc | Piece.UsageTagFlags.Doors, LivestockGate.Dress);
                    piece.After = tier == Tier.Wood ? "wood_fence_gate" : null;
                }));

        private static PieceDef Wooden(string shape, string source, string word, int units, int bars, Action<Shape, Timber, DoorPlan> build, Tier tier, DoorPlan plan) =>
            Shaped.Wood(shape, source, "ebp_doors_" + word, units, (s, t) => build(s, t, plan), new[] { tier }, (piece, _) => Hung(piece, tier, units, bars, Middle(plan))).Single();

        private static PieceDef Masoned(string shape, string word, int stones, int boards, int bars, Tier tier, DoorPlan plan) =>
            Costing(Shaped.Stone(shape, Heavy, "ebp_doors_" + word, stones, (s, m) => StoneDoor.Build(s, m, plan), new[] { tier }, (piece, _) => Hung(piece, tier, stones, bars, Middle(plan))).Single(),
                (tier.Item, stones), (Boards(tier), boards), (tier.Metal.Item, bars));

        // The wood of a stone tier's leaves, as StoneDoor shows it.
        private static string Boards(Tier tier) => tier == Tier.Marble ? Tier.Yggdrasil.Item : tier == Tier.Grausten ? Tier.Ashwood.Item : Tier.Wood.Item;

        // Where a door is weighed from: a metre up, the tall gates 2 m, as the game's.
        private static float Middle(DoorPlan plan) => plan.Head > 2.5f ? 1f : 0f;

        /// <summary>What every door, shutter and hatch has: its metal, half as much health again as its tier, and leaves that swing.</summary>
        private static void Hung(PieceDef piece, Tier tier, int units, int bars, float middle)
        {
            bool nails = tier.Metal == Metal.Bronze || tier.Metal == Metal.Iron;
            piece.Cost = tier.Cost(units, nails ? (tier.Metal.Key + "Nails", bars * 4) : (tier.Metal.Item, bars));
            (piece.Health, piece.Usage) = (tier.Health * 1.5f, Door);
            piece.Dress = door =>
            {
                door.GetComponent<WearNTear>().m_comOffset = new Vector3(0f, middle, 0f);
                Swing.Dress(door);
            };
        }

        private static PieceDef Costing(PieceDef piece, params (string Item, int Amount)[] cost)
        {
            piece.Cost = cost;
            return piece;
        }

        private static PieceDef After(string place, PieceDef piece)
        {
            piece.After = place;
            return piece;
        }
    }
}
