using System.Collections.Generic;

namespace Broadside
{
    /// <summary>The cabin's furniture and fittings (plain data).</summary>
    public static class KwDecoCabin
    {
        public static IEnumerable<KwDecoDef> Defs()
        {
            yield return new KwDecoDef("desk", "Captain's desk", "A desk with charts on it. Use the chart to read what the crew has mapped and open your map, the ink to write down what you have found.",
                KwDecoMount.Floor, KwDecoRoomShapes.Desk, ("FineWood", 14), ("Bronze", 2), ("LeatherScraps", 4))
            {
                Base = KwDecoDesk.Source, Fit = KwDecoDesk.Fit, Carries = true, Comfort = 1, Group = Piece.ComfortGroup.Table, Usage = Piece.UsageTagFlags.Furniture,
            };
            yield return Seat(new KwDecoDef("chair", "Captain's chair", "An armchair in dark wood and hide.", KwDecoMount.Floor, KwDecoRoomShapes.Chair, ("FineWood", 6), ("DeerHide", 1), ("BronzeNails", 6)), 2);
            yield return new KwDecoDef("bunk", "Bunk", "A bunk with boards to keep you in it when the ship rolls. Sleep in it, or make it your spawn point: it moves with the ship.",
                KwDecoMount.Floor, KwDecoRoomShapes.Bunk, ("FineWood", 10), ("DeerHide", 4), ("BronzeNails", 8))
            {
                Base = KwDecoBunk.Source, Fit = KwDecoBunk.Fit, Comfort = 1, Group = Piece.ComfortGroup.Bed, Usage = Piece.UsageTagFlags.Furniture,
            };
            yield return new KwDecoDef("messtable", "Mess table", "A trestle table with a fiddle round its edge, so the bowls stay on it.", KwDecoMount.Floor, KwDecoRoomShapes.Mess, ("FineWood", 10), ("Copper", 1))
            {
                Carries = true, Comfort = 1, Group = Piece.ComfortGroup.Table, Usage = Piece.UsageTagFlags.Furniture,
            };
            yield return Seat(new KwDecoDef("messbench", "Mess bench", "A bench for two.", KwDecoMount.Floor, KwDecoRoomShapes.Bench, ("FineWood", 6)), 1);
            yield return new KwDecoDef("washstand", "Washstand", "A cupboard with a bronze basin, a jug and a cloth.", KwDecoMount.Floor, KwDecoRoomShapes.Washstand, ("FineWood", 8), ("Bronze", 2), ("LeatherScraps", 1)) { Usage = Piece.UsageTagFlags.Furniture };
            yield return new KwDecoDef("globe", "Globe", "The known world, and a good deal that is guessed, turned in a bronze ring.", KwDecoMount.Floor, KwDecoSmallShapes.Globe, ("FineWood", 6), ("Bronze", 1), ("LeatherScraps", 2)) { Comfort = 1, Group = Piece.ComfortGroup.Display };
            yield return new KwDecoDef("hourglass", "Hourglass", "Turned once a watch. For a desk or a shelf.", KwDecoMount.Floor, KwDecoSmallShapes.Hourglass, ("FineWood", 1), ("Bronze", 1), ("Crystal", 1));
            foreach (KwDecoDef def in Walls())
                yield return def;
        }

        private static IEnumerable<KwDecoDef> Walls()
        {
            yield return new KwDecoDef("shelf", "Wall shelf", "A shelf with a rail along it, books and bottles at one end.", KwDecoMount.Wall, KwDecoWallShapes.Shelf, ("FineWood", 4), ("Bronze", 1), ("LeatherScraps", 2)) { Carries = true, Level = true, Usage = Piece.UsageTagFlags.Furniture | Piece.UsageTagFlags.Decor };
            yield return new KwDecoDef("hooks", "Coat hooks", "Four iron hooks, a cloak on one and a coil of line on another.", KwDecoMount.Wall, KwDecoWallShapes.Hooks, ("FineWood", 2), ("Iron", 1), ("LeatherScraps", 2)) { Level = true };
            yield return new KwDecoDef("weaponpegs", "Weapon pegs", "Two pegs on a carved board that hold one weapon, tool or shield, as an item stand does.", KwDecoMount.Wall, KwDecoWallShapes.Pegs, ("FineWood", 3), ("BronzeNails", 4))
            {
                Base = KwDecoPegs.Source, Fit = KwDecoPegs.Fit, Comfort = 1, Group = Piece.ComfortGroup.Display,
            };
            yield return new KwDecoDef("wallmap", "Wall map", "A great chart on two rollers.", KwDecoMount.Wall, KwDecoWallShapes.Map, ("FineWood", 2), ("DeerHide", 2)) { Comfort = 1, Group = Piece.ComfortGroup.Decor };
            yield return new KwDecoDef("carpet", "Cabin carpet", "A red carpet for the cabin floor.", KwDecoMount.Floor, KwDecoWallShapes.Carpet, ("LeatherScraps", 6), ("DeerHide", 2)) { Carries = true, Comfort = 1, Group = Piece.ComfortGroup.Carpet };
        }

        /// <summary>A piece sat on at each of its seat points (<see cref="KwDecoSeats"/>).</summary>
        public static KwDecoDef Seat(KwDecoDef def, int comfort)
        {
            (def.Fit, def.Comfort, def.Group, def.Usage) = (KwDecoSeats.Fit, comfort, Piece.ComfortGroup.Chair, Piece.UsageTagFlags.Furniture);
            return def;
        }
    }
}
