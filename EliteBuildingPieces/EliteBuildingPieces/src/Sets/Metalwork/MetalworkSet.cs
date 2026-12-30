using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using EliteBuildingPieces.Sets.Furnishing;
using EliteBuildingPieces.Sets.Hearthside;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// The set "18. Metalwork": what the game has in iron or bronze only, in all of its metals, and the gateways its portcullis
    /// grates stand in. Every light burns resin, greydwarf eyes or guck, each in its own colour (<see cref="Fuels"/>).
    /// </summary>
    public static class MetalworkSet
    {
        private const Piece.UsageTagFlags Building = Piece.UsageTagFlags.Building, Doors = Piece.UsageTagFlags.Doors, Defense = Piece.UsageTagFlags.Defense, Architecture = Piece.UsageTagFlags.Architecture;
        private const string Words = "ebp_metalwork_";

        // The part of a gate's health the smaller things have.
        private const float Panel = 0.5f, Small = 0.25f, Lamp = 0.1f;

        public static readonly PieceSet Set = new PieceSet("18. Metalwork", "Metalwork Pieces",
            "Grates, gates, bars, railings, braziers, chandeliers, torches, lanterns and flues in every metal, and gateways for the grates.",
            new[] { Gateways(), Gates(), Bars(), Railings(), Braziers(), Lights(), Flues() }.SelectMany(pieces => pieces).ToArray());

        static MetalworkSet()
        {
            Join(FurnishingSet.Set, "EBP_ChandelierIron", "ChandelierRing").Dress = MetalFires.Chandelier;
            Join(HearthsideSet.Set, "EBP_IronFluePipe", "FluePipe");
            Join(HearthsideSet.Set, "EBP_IronFlueHat", "FlueHat");
        }

        private static IEnumerable<PieceDef> Gateways() =>
            Shaped.Wood("Gateway", "woodwall", Words + "gateway", 12, GatewayShapes.Wood, Tier.Woods, (piece, tier) =>
                {
                    piece.Cost = tier.Cost(12, (tier.Metal.Item, 1));
                    piece.Usage = Building | Architecture | Defense;
                })
                .Concat(Shaped.Stone("Gateway", "stone_wall_2x1", Words + "gateway", 14, GatewayShapes.Stone, Tier.Stones, (piece, tier) =>
                {
                    piece.Usage = Building | Architecture | Defense;
                    // The game's grausten goes by size: this is as big as two of its 4 m walls.
                    if (tier == Tier.Grausten)
                        piece.Health = 3000f;
                }));

        private static IEnumerable<PieceDef> Gates() =>
            Make("Grate", "iron_grate", 6, 1f, GrateShape.Grate, Metal.All, Building | Doors | Defense, grate => grate.AddComponent<Portcullis>())
                .Concat(Make("SwingGate", "iron_grate", 4, 1f, SwingGateShape.Gate, But(Metal.Iron, Metal.Flametal), null, Swing.Dress));

        private static IEnumerable<PieceDef> Bars() =>
            Make("BarsWall2x2", "iron_wall_2x2", 2, Panel, CageShapes.Wall2x2, But(Metal.Copper, Metal.Iron))
                .Concat(Make("BarsWall1x1", "iron_wall_1x1", 1, Small, CageShapes.Wall1x1, But(Metal.Iron)))
                .Concat(Make("BarsFloor2x2", "iron_floor_2x2", 2, Panel, CageShapes.Floor2x2, But(Metal.Iron)))
                .Concat(Make("BarsFloor1x1", "iron_floor_1x1_v2", 1, Small, CageShapes.Floor1x1, But(Metal.Iron)));

        // They stand among the cage walls: the panel copies one, the gate the iron gate.
        private static IEnumerable<PieceDef> Railings() =>
            Make("MetalRailing", "iron_wall_2x2", 2, Small, RailingShapes.Panel, Metal.All, Building | Architecture)
                .Concat(Make("MetalRailingGate", "iron_grate", 2, Small, RailingShapes.Gate, Metal.All, Building | Doors, Swing.Dress))
                .Concat(Make("MetalStairRail", "iron_wall_2x2", 2, Small, MetalStairRails.Straight, Metal.All, Building | Architecture));

        private static IEnumerable<PieceDef> Braziers() =>
            Burning("BrazierStanding", "piece_brazierfloor01", 5, BrazierShapes.Standing, But(Metal.Bronze), MetalFires.BrazierParts, MetalFires.Brazier, Piece.ComfortGroup.Fire, ("Coal", 2))
                .Concat(Burning("BrazierHanging", "piece_brazierceiling01", 5, BrazierShapes.Hanging, But(Metal.Bronze), MetalFires.BrazierParts, MetalFires.Brazier, Piece.ComfortGroup.Fire, ("Coal", 2), ("Chain", 1)))
                .Concat(Burning("BrazierWall", "piece_brazierceiling01", 3, BrazierShapes.OnWall, Metal.All, MetalFires.BrazierParts, MetalFires.WallBrazier, Piece.ComfortGroup.Fire, ("Coal", 2)));

        private static IEnumerable<PieceDef> Lights() =>
            Burning("ChandelierRing", "piece_brazierceiling01", 4, RingShape.Chandelier, But(Metal.Iron), ChandelierLight.Keep, MetalFires.Chandelier, Piece.ComfortGroup.Lantern, ("Chain", 1), ("Resin", 8))
                .Concat(Burning("TorchStanding", "piece_groundtorch", 2, TorchShape.Standing, But(Metal.Iron), MetalFires.TorchParts, MetalFires.Torch, Piece.ComfortGroup.None, ("Resin", 2)))
                .Concat(Burning("LanternWall", "piece_walltorch", 2, LanternShapes.OnWall, But(Metal.Copper), MetalFires.TorchParts, MetalFires.Lantern(LanternShapes.WallFlame), Piece.ComfortGroup.Lantern, ("Chain", 1), ("Resin", 2)))
                .Concat(Burning("LanternPole", "piece_groundtorch", 4, LanternShapes.OnPole, But(Metal.Copper), MetalFires.TorchParts, MetalFires.Lantern(LanternShapes.PoleFlame), Piece.ComfortGroup.Lantern, ("Chain", 1), ("Resin", 2)));

        private static IEnumerable<PieceDef> Flues() =>
            Flue("FluePipe", 2, FlueShapes.Pipe, Vents.Open(2f)).Concat(Flue("FlueHat", 1, FlueShapes.Hat, Vents.Round(IronFlueShapes.HatHalf, IronFlueShapes.HatOpening)));

        // ---- How they are made ----

        private static IEnumerable<Metal> But(params Metal[] have) => Metal.All.Where(m => !have.Contains(m));

        // One shape in these metals, in the tab the game piece it copies is in and beside it in the hammer.
        private static PieceDef[] Make(string shape, string source, int bars, float share, Action<Shape, Metal> build, IEnumerable<Metal> metals, Piece.UsageTagFlags? usage = null, Action<GameObject> dress = null, Action<PieceDef, Metal> more = null)
        {
            PieceDef[] made = Shaped.InMetal(shape, source, Words + shape.ToLowerInvariant(), bars, share, build, metals, (piece, metal) =>
            {
                (piece.Category, piece.Usage, piece.Dress) = (null, usage, dress);
                // What it copies is the game's metal already, with rules of its own: a cage wall resists arrows, a gate does not.
                if (metal != Metal.Flametal)
                    piece.Traits = null;
                more?.Invoke(piece, metal);
                if (metal == Metal.Flametal)
                    piece.Dress += Fireproof;
            }).ToArray();
            made[0].After = source;
            return made;
        }

        // The game's flametal gate only resists the Ashlands' ash and burns in lava; our flametal minds neither.
        private static void Fireproof(GameObject piece) => piece.GetComponent<WearNTear>().m_ashDamageImmune = true;

        // A fire holds on like the game's own, which is wood's hold whatever it is made of.
        private static PieceDef[] Burning(string shape, string source, int bars, Action<Shape, Metal> build, IEnumerable<Metal> metals, string[] keep, Action<GameObject> dress, Piece.ComfortGroup comfort, params (string Item, int Amount)[] beside) =>
            Make(shape, source, bars, Lamp, build, metals, null, dress, (piece, metal) =>
            {
                piece.Cost = new[] { (metal.Item, bars) }.Concat(beside).ToArray();
                (piece.Holds, piece.Keep) = (null, keep);
                (piece.Comfort, piece.ComfortGroup) = (comfort == Piece.ComfortGroup.None ? 0 : 1, comfort);
            });

        private static PieceDef[] Flue(string shape, int bars, Action<Shape, Metal> build, Vents vents) =>
            Make(shape, "stone_pillar", bars, Panel, build, new[] { Metal.Copper, Metal.BlackMetal }, Building | Architecture, vents.Cut, (piece, _) => piece.Traits = "iron_wall_2x2");

        // A released iron piece takes its place among the metals; its name, look and cost stay.
        private static PieceDef Join(PieceSet set, string prefab, string family)
        {
            PieceDef piece = set.Pieces.First(p => p.Prefab == prefab);
            (piece.Family, piece.Stuff, piece.Rank) = (family, Stuff.Metal, Array.IndexOf(Metal.All, Metal.Iron));
            return piece;
        }
    }
}