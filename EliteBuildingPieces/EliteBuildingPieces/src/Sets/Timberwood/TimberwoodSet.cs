using System;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Timberwood
{
    /// <summary>
    /// The set "6. Timberwood": what the Deep North's Timberwood lacks beside its walls, beams and 6 m gate. All stand in
    /// the hammer's Deep North tab after the game's stave wall, cost Frostwood (Timberwood's item) and hold like it.
    /// </summary>
    public static class TimberwoodSet
    {
        private const string Wall = "stave_wall_2x2";
        private const float Nailed = 1200f;

        public static readonly PieceSet Set = new PieceSet("6. Timberwood", "Timberwood Pieces",
            "Timberwood half and quarter walls, a shuttered window, a door and floors, to go with the Deep North's Timberwood walls and beams.",
            Still("EBP_TimberwoodHalfWall", "ebp_timberwood_half_wall", TimberWalls.Half, 2, Piece.UsageTagFlags.Wall, "Wall2x1", Wall),
            Still("EBP_TimberwoodQuarterWall", "ebp_timberwood_quarter_wall", TimberWalls.Quarter, 1, Piece.UsageTagFlags.Wall, "Wall1x1"),
            Moving("EBP_TimberwoodWindow", "wood_window", "ebp_timberwood_window", TimberWindow.Window, 5, "Window"),
            Moving("EBP_TimberwoodDoor", "wood_door", "ebp_timberwood_door", TimberDoor.Door, 6, "DoorSmall"),
            Still("EBP_TimberwoodFloor2x2", "ebp_timberwood_floor", TimberFloors.Large, 4, Piece.UsageTagFlags.Floor, "Floor2x2"),
            Still("EBP_TimberwoodFloor1x1", "ebp_timberwood_floor_small", TimberFloors.Small, 1, Piece.UsageTagFlags.Floor, "Floor1x1"));

        private static PieceDef Still(string prefab, string word, Action<Shape> build, int wood, Piece.UsageTagFlags kind, string family, string after = null) =>
            Shaped.Joined(new PieceDef(prefab, Wall, word, build)
            {
                After = after, Cost = new[] { ("Frostwood", wood) }, Usage = Piece.UsageTagFlags.Building | kind,
            }, Tier.Timberwood, family);

        // The game's plain door and window shutter, whose animators sit on their roots and so outlive the change of look.
        // Iron nailed: half as strong again as the staves alone.
        private static PieceDef Moving(string prefab, string source, string word, Action<Shape> build, int wood, string family)
        {
            PieceDef piece = Shaped.Joined(new PieceDef(prefab, source, word, build) { Cost = new[] { ("Frostwood", wood), ("IronNails", 4) } }, Tier.Timberwood, family);
            (piece.Health, piece.Dress) = (Nailed, Leaves.Hang);
            return piece;
        }
    }
}
