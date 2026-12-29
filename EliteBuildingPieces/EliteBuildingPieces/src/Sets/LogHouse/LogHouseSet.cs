using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.LogHouse
{
    /// <summary>
    /// The set "3. Log House": the rest of the core wood family. Walls of stacked logs, gables, floors, a corner and a
    /// shuttered window on the wood pieces' sizes and snap points, and a walkway and ladder for behind the palisade. All
    /// paid in core wood and as strong as the game's log beams.
    /// </summary>
    public static class LogHouseSet
    {
        // Which shape each is, among those made in every wood (the hammer's one entry a shape).
        private static readonly Dictionary<string, string> families = new Dictionary<string, string>
        {
            ["EBP_LogWall2x2"] = "Wall2x2",
            ["EBP_LogWall2x1"] = "Wall2x1",
            ["EBP_LogWall1x1"] = "Wall1x1",
            ["EBP_LogGable26"] = "Gable26",
            ["EBP_LogGable45"] = "Gable45",
            ["EBP_LogGable67"] = "Gable67",
            ["EBP_LogWindow"] = "Window",
            ["EBP_LogFloor2x2"] = "Floor2x2",
            ["EBP_LogFloor1x1"] = "Floor1x1",
            ["EBP_PalisadeWalkway"] = "Walkway",
            ["EBP_LogLadder"] = "Ladder",
        };

        public static readonly PieceSet Set = new PieceSet("3. Log House", "Log House Pieces",
            "Core wood floors, half walls, gables, a shuttered window and a palisade walkway, to go with the core wood walls and the stakewall.",
            First(Make("EBP_LogWall2x2", "woodwall", "wall", LogWalls.Wall, 4)),
            Make("EBP_LogWall2x1", "wood_wall_half", "wall_half", LogWalls.HalfWall, 2),
            Make("EBP_LogWall1x1", "wood_wall_quarter", "wall_quarter", LogWalls.QuarterWall, 1),
            Make("EBP_LogCorner", "woodwall", "corner", LogWalls.Corner, 2),
            Make("EBP_LogGable26", "wood_wall_roof_a", "gable_26", LogWalls.Gable26, 2),
            Make("EBP_LogGable45", "wood_wall_roof_45", "gable_45", LogWalls.Gable45, 3),
            Make("EBP_LogGable67", "wood_wall_roof_67_a", "gable_67", LogWalls.Gable67, 4),
            Window(Make("EBP_LogWindow", "wood_window", "window", LogWindow.Window, 2)),
            Make("EBP_LogFloor2x2", "wood_floor", "floor", LogFloors.Large, 2),
            Make("EBP_LogFloor1x1", "wood_floor_1x1", "floor_small", LogFloors.Small, 1),
            Walkway(Make("EBP_PalisadeWalkway", "stake_wall", "walkway", Palisade.Walkway, 5)),
            Ladder(Make("EBP_LogLadder", "wood_stepladder", "ladder", Palisade.Ladder, 2)));

        private static PieceDef Make(string prefab, string source, string word, Action<Shape> shape, int logs)
        {
            PieceDef piece = new PieceDef(prefab, source, "ebp_loghouse_" + word, shape) { Cost = new[] { ("RoundLog", logs) } };
            return families.TryGetValue(prefab, out string family) ? Shaped.Joined(piece, Tier.CoreWood, family) : Shaped.Made(piece, Tier.CoreWood);
        }

        // The set follows the last of the game's own log pieces.
        private static PieceDef First(PieceDef wall)
        {
            wall.After = "wood_log_67";
            return wall;
        }

        private static PieceDef Window(PieceDef window)
        {
            window.Cost = new[] { ("RoundLog", 2), ("Wood", 4) };
            window.Dress = LogWindow.Swing;
            return window;
        }

        // The stakewall's copy: as strong as it, placed by its foot and not worn by rain either.
        private static PieceDef Walkway(PieceDef walkway)
        {
            (walkway.Health, walkway.Traits) = (null, null);
            walkway.Usage = Piece.UsageTagFlags.Defense | Piece.UsageTagFlags.Floor;
            walkway.Dress = Palisade.Weigh;
            return walkway;
        }

        private static PieceDef Ladder(PieceDef ladder)
        {
            ladder.Keep = new[] { "jump_trigger", "jump_trigger (1)", "jump_trigger (2)" };
            return ladder;
        }
    }
}
