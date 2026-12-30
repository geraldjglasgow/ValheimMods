using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Roofing;

namespace EliteBuildingPieces.Sets.Diagonals
{
    /// <summary>
    /// The set "22. Diagonals": floors, walls and roofs that run from corner to corner of a 2 m tile, for bays, towers and houses with eight sides.
    /// Each shape is a row here: its cost is that of the straight piece of the same job by its size.
    /// </summary>
    public static class DiagonalsSet
    {
        private const string Words = "ebp_diagonals_", StoneWall = "stone_wall_2x1";

        // As the set of roofs says: stone holds nothing sideways, the game's own stone roof holds like grausten.
        private const WearNTear.MaterialType Hung = WearNTear.MaterialType.Ashstone;

        public static readonly PieceSet Set = new PieceSet("22. Diagonals", "Diagonal Pieces",
            "Walls, floors and roofs that run from corner to corner of a tile.",
            Floors().Concat(Walls()).Concat(Beams()).Concat(Roofs(RoofPitch.Low)).Concat(Roofs(RoofPitch.Mid)).ToArray());

        // The game has the black marble one.
        private static IEnumerable<PieceDef> Floors() =>
            Wood("DiagonalFloor", "wood_floor", 1, DiagonalFloors.Floor, (piece, _) => (piece.After, piece.Dress) = ("wood_floor_1x1", Diagonal.Weigh(0.33f, 0.33f)))
                .Concat(Stone("DiagonalFloor", "stone_floor_2x2", 3, DiagonalMasonry.Floor, (piece, tier) =>
                {
                    (piece.After, piece.Dress) = ("blackmarble_floor_triangle", Diagonal.Weigh(0.33f, 0.33f));
                    Grausten(piece, tier, 1000f, 2);
                }, Tier.Marble));

        private static IEnumerable<PieceDef> Walls() =>
            Wood("DiagonalWall", "woodwall", 3, DiagonalWalls.Wall, (piece, tier) =>
                {
                    piece.After = "wood_wall_quarter";
                    Costs(piece, tier, 6, 6);
                })
                .Concat(Stone("DiagonalWall", StoneWall, 8, DiagonalMasonry.Wall, (piece, tier) =>
                {
                    piece.After = StoneWall;
                    Grausten(piece, tier, 2500f, 8);
                }))
                .Concat(Wood("DiagonalWallHalf", "wood_wall_half", 1, DiagonalWalls.Half, (piece, tier) => Costs(piece, tier, 3, 3)))
                .Concat(Stone("DiagonalWallHalf", StoneWall, 6, DiagonalMasonry.HalfWall, (piece, tier) => Grausten(piece, tier, 1500f, 6)));

        // The stones have no straight beam but a lintel.
        private static IEnumerable<PieceDef> Beams() =>
            Wood("DiagonalBeam", "wood_beam", 3, DiagonalBeams.Beam, (piece, tier) =>
                {
                    piece.After = "wood_beam";
                    Costs(piece, tier, 1, 3);
                })
                .Concat(Stone("DiagonalLintel", StoneWall, 6, DiagonalMasonry.Lintel, (piece, tier) => Grausten(piece, tier, 1500f, 6)));

        private static IEnumerable<PieceDef> Roofs(RoofPitch pitch)
        {
            string shape = "DiagonalRoof" + pitch.Name;
            return Wood(shape, pitch.Outer, 1, (s, t) => DiagonalRoof.Lay(s, pitch, GameCovers.Of(t.Tier)), Roof)
                .Concat(Stone(shape, pitch.Outer, 3, (s, m) => DiagonalRoof.Lay(s, pitch, GameCovers.Of(m.Tier)), Roof));

            void Roof(PieceDef piece, Tier tier)
            {
                (piece.IconFromBehind, piece.Dress) = (true, RoofDress.Dress);
                piece.After = pitch == RoofPitch.Low ? "EBP_RoofOuter26_Grausten" : "EBP_RoofOuter45_Marble";
                if (tier.Stuff == Stuff.Masonry)
                    piece.Holds = Hung;
                Grausten(piece, tier, 800f, 3);
            }
        }

        // The straight log and Timberwood pieces cost otherwise than the plain wood ones: so do these.
        private static void Costs(PieceDef piece, Tier tier, int logs, int timbers)
        {
            if (tier == Tier.CoreWood || tier == Tier.Timberwood)
                piece.Cost = new[] { (tier.Item, tier == Tier.CoreWood ? logs : timbers) };
        }

        // Grausten's health goes by size in the game, and its floor costs less than the other stones'.
        private static void Grausten(PieceDef piece, Tier tier, float health, int stones)
        {
            if (tier == Tier.Grausten)
                (piece.Health, piece.Cost) = (health, tier.Cost(stones));
        }
        private static IEnumerable<PieceDef> Wood(string shape, string source, int units, Action<Shape, Timber> build, Action<PieceDef, Tier> more = null) =>
            Shaped.Wood(shape, source, Word(shape), units, build, Tier.Woods, more);

        private static IEnumerable<PieceDef> Stone(string shape, string source, int stones, Action<Shape, Mason> build, Action<PieceDef, Tier> more = null, params Tier[] have) =>
            Shaped.Stone(shape, source, Word(shape), stones, build, Tier.But(Tier.Stones, have), more);

        private static string Word(string shape) => Words + shape.Substring("Diagonal".Length).ToLowerInvariant();
    }
}
