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
        private const float Strong = 800f;

        public static readonly PieceSet Set = new PieceSet("6. Timberwood", "Timberwood Pieces",
            "Timberwood half and quarter walls, a shuttered window, a door and floors, to go with the Deep North's Timberwood walls and beams.",
            Still("EBP_TimberwoodHalfWall", "ebp_timberwood_half_wall", TimberWalls.Half, 2, Strong, Piece.UsageTagFlags.Wall, Wall),
            Still("EBP_TimberwoodQuarterWall", "ebp_timberwood_quarter_wall", TimberWalls.Quarter, 1, Strong * 0.5f, Piece.UsageTagFlags.Wall),
            Moving("EBP_TimberwoodWindow", "wood_window", "ebp_timberwood_window", TimberWindow.Window, 5),
            Moving("EBP_TimberwoodDoor", "wood_door", "ebp_timberwood_door", TimberDoor.Door, 6),
            Still("EBP_TimberwoodFloor2x2", "ebp_timberwood_floor", TimberFloors.Large, 4, Strong, Piece.UsageTagFlags.Floor),
            Still("EBP_TimberwoodFloor1x1", "ebp_timberwood_floor_small", TimberFloors.Small, 1, Strong * 0.5f, Piece.UsageTagFlags.Floor));

        private static PieceDef Still(string prefab, string word, Action<Shape> build, int wood, float health, Piece.UsageTagFlags kind, string after = null) =>
            new PieceDef(prefab, Wall, word, build)
            {
                After = after, Cost = new[] { ("Frostwood", wood) }, Category = Piece.PieceCategory.DeepNorth,
                Usage = Piece.UsageTagFlags.Building | kind, Holds = WearNTear.MaterialType.Timberwood, Health = health,
            };

        // The game's plain door and window shutter, whose animators sit on their roots and so outlive the change of look.
        private static PieceDef Moving(string prefab, string source, string word, Action<Shape> build, int wood) =>
            new PieceDef(prefab, source, word, build)
            {
                Cost = new[] { ("Frostwood", wood), ("IronNails", 4) }, Category = Piece.PieceCategory.DeepNorth,
                Holds = WearNTear.MaterialType.Timberwood, Health = Strong, Dress = Leaves.Hang,
            };
    }
}