using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Darkwood
{
    /// <summary>
    /// The set "2. Darkwood": what the game's darkwood lacks beside its beams, roofs and gate. Tarred frames round brown
    /// boards on the plain wood pieces' sizes and snap points. Each costs what its wood piece costs and one tar, as the
    /// game's darkwood beams and roofs do; what swings also takes iron nails. No prefab name here is the start of another:
    /// the game does not snap a piece to where one stands whose name starts with its own (a gable on an inverted one).
    /// </summary>
    public static class DarkwoodSet
    {
        private const float Banded = 600f;
        private const string Low = "wood_wall_roof_a", Mid = "wood_wall_roof_45", Steep = "wood_wall_roof_67_a";

        // Which shape each is, among those made in every wood (the hammer's one entry a shape).
        private static readonly Dictionary<string, string> families = new Dictionary<string, string>
        {
            ["EBP_DarkwoodWall2x2"] = "Wall2x2",
            ["EBP_DarkwoodWall2x1"] = "Wall2x1",
            ["EBP_DarkwoodWall1x1"] = "Wall1x1",
            ["EBP_DarkwoodGable26"] = "Gable26",
            ["EBP_DarkwoodInverted26"] = "GableInverted26",
            ["EBP_DarkwoodGable45"] = "Gable45",
            ["EBP_DarkwoodInverted45"] = "GableInverted45",
            ["EBP_DarkwoodGable67"] = "Gable67",
            ["EBP_DarkwoodInverted67"] = "GableInverted67",
            ["EBP_DarkwoodFloor2x2"] = "Floor2x2",
            ["EBP_DarkwoodFloor1x1"] = "Floor1x1",
            ["EBP_DarkwoodStair"] = "Stair",
            ["EBP_DarkwoodDoor"] = "DoorSmall",
            ["EBP_DarkwoodWindow"] = "Window",
        };

        public static readonly PieceSet Set = new PieceSet("2. Darkwood", "Darkwood Pieces",
            "Darkwood walls, gables, floors, stairs, a door and a window, to go with the game's darkwood beams and roofs.",
            First(Plain("EBP_DarkwoodWall2x2", "woodwall", "ebp_darkwood_wall", In(DarkwoodWalls.Wall), 2)),
            Plain("EBP_DarkwoodWall2x1", "wood_wall_half", "ebp_darkwood_wall_half", In(DarkwoodWalls.Half), 1),
            Plain("EBP_DarkwoodWall1x1", "wood_wall_quarter", "ebp_darkwood_wall_quarter", In(DarkwoodWalls.Quarter), 1),
            Gable("EBP_DarkwoodGable26", Low, "ebp_darkwood_gable26", In(DarkwoodGables.Low)),
            Gable("EBP_DarkwoodInverted26", Low, "ebp_darkwood_gable26_inverted", In(DarkwoodGables.LowInverted)),
            Gable("EBP_DarkwoodGable45", Mid, "ebp_darkwood_gable45", In(DarkwoodGables.Mid)),
            Gable("EBP_DarkwoodInverted45", Mid, "ebp_darkwood_gable45_inverted", In(DarkwoodGables.MidInverted)),
            Gable("EBP_DarkwoodGable67", Steep, "ebp_darkwood_gable67", In(DarkwoodGables.Steep)),
            Gable("EBP_DarkwoodInverted67", Steep, "ebp_darkwood_gable67_inverted", In(DarkwoodGables.SteepInverted)),
            Plain("EBP_DarkwoodFloor2x2", "wood_floor", "ebp_darkwood_floor", In(DarkwoodFloors.Floor), 2),
            Plain("EBP_DarkwoodFloor1x1", "wood_floor_1x1", "ebp_darkwood_floor_small", In(DarkwoodFloors.Small), 1),
            Stair(Plain("EBP_DarkwoodStair", "wood_stair", "ebp_darkwood_stair", In(DarkwoodStair.Stair), 2)),
            Swinging("EBP_DarkwoodDoor", "wood_door", "ebp_darkwood_door", In(DarkwoodDoors.Door), 4),
            Swinging("EBP_DarkwoodWindow", "wood_window", "ebp_darkwood_window", In(DarkwoodWindow.Window), 2));

        private static Action<Shape> In(Action<Shape, Timber> shape) => s => shape(s, Timber.Of(Tier.Darkwood));

        private static PieceDef Plain(string prefab, string source, string word, Action<Shape> shape, int wood) =>
            Shaped.Joined(new PieceDef(prefab, source, word, shape) { Cost = new[] { ("Wood", wood), ("Tar", 1) } }, Tier.Darkwood, families[prefab]);

        private static PieceDef Stair(PieceDef stair)
        {
            stair.IconFromBehind = true;
            return stair;
        }

        // With its iron bands it is half as strong again as the boards alone.
        private static PieceDef Swinging(string prefab, string source, string word, Action<Shape> shape, int nails)
        {
            PieceDef piece = Plain(prefab, source, word, shape, 4);
            (piece.Cost, piece.Health, piece.Dress) = (new[] { ("Wood", 4), ("Tar", 1), ("IronNails", nails) }, Banded, Swing.Dress);
            return piece;
        }

        // The game's inverted gables are stretched a little in depth, so both ways copy the upright one. Its steep pieces
        // stand in the Deep North tab: ours stay with the rest of the set.
        private static PieceDef Gable(string prefab, string source, string word, Action<Shape> shape) => Plain(prefab, source, word, shape, 2);

        private static PieceDef First(PieceDef piece)
        {
            piece.After = "darkwood_gate";
            return piece;
        }
    }
}
