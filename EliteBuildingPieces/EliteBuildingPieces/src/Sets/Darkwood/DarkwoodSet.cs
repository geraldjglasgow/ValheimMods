using System;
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
        private const string Low = "wood_wall_roof_a", Mid = "wood_wall_roof_45", Steep = "wood_wall_roof_67_a";

        public static readonly PieceSet Set = new PieceSet("2. Darkwood", "Darkwood Pieces",
            "Darkwood walls, gables, floors, stairs, a door and a window, to go with the game's darkwood beams and roofs.",
            First(Plain("EBP_DarkwoodWall2x2", "woodwall", "ebp_darkwood_wall", DarkwoodWalls.Wall, 2)),
            Plain("EBP_DarkwoodWall2x1", "wood_wall_half", "ebp_darkwood_wall_half", DarkwoodWalls.Half, 1),
            Plain("EBP_DarkwoodWall1x1", "wood_wall_quarter", "ebp_darkwood_wall_quarter", DarkwoodWalls.Quarter, 1),
            Gable("EBP_DarkwoodGable26", Low, "ebp_darkwood_gable26", DarkwoodGables.Low),
            Gable("EBP_DarkwoodInverted26", Low, "ebp_darkwood_gable26_inverted", DarkwoodGables.LowInverted),
            Gable("EBP_DarkwoodGable45", Mid, "ebp_darkwood_gable45", DarkwoodGables.Mid),
            Gable("EBP_DarkwoodInverted45", Mid, "ebp_darkwood_gable45_inverted", DarkwoodGables.MidInverted),
            Gable("EBP_DarkwoodGable67", Steep, "ebp_darkwood_gable67", DarkwoodGables.Steep),
            Gable("EBP_DarkwoodInverted67", Steep, "ebp_darkwood_gable67_inverted", DarkwoodGables.SteepInverted),
            Plain("EBP_DarkwoodFloor2x2", "wood_floor", "ebp_darkwood_floor", DarkwoodFloors.Floor, 2),
            Plain("EBP_DarkwoodFloor1x1", "wood_floor_1x1", "ebp_darkwood_floor_small", DarkwoodFloors.Small, 1),
            Stair(Plain("EBP_DarkwoodStair", "wood_stair", "ebp_darkwood_stair", DarkwoodStair.Stair, 2)),
            Swinging("EBP_DarkwoodDoor", "wood_door", "ebp_darkwood_door", DarkwoodDoors.Door, 4),
            Swinging("EBP_DarkwoodWindow", "wood_window", "ebp_darkwood_window", DarkwoodWindow.Window, 2));

        private static PieceDef Plain(string prefab, string source, string word, Action<Shape> shape, int wood) =>
            new PieceDef(prefab, source, word, shape) { Cost = new[] { ("Wood", wood), ("Tar", 1) }, Dress = Tar };

        private static PieceDef Stair(PieceDef stair)
        {
            stair.IconFromBehind = true;
            return stair;
        }

        private static PieceDef Swinging(string prefab, string source, string word, Action<Shape> shape, int nails) =>
            new PieceDef(prefab, source, word, shape)
            {
                Cost = new[] { ("Wood", 4), ("Tar", 1), ("IronNails", nails) },
                Dress = piece =>
                {
                    Tar(piece);
                    DarkwoodSwing.Dress(piece);
                },
            };

        // The game's inverted gables are stretched a little in depth, so both ways copy the upright one. Its steep pieces
        // stand in the Deep North tab: ours stay with the rest of the set.
        private static PieceDef Gable(string prefab, string source, string word, Action<Shape> shape)
        {
            PieceDef gable = Plain(prefab, source, word, shape, 2);
            gable.Category = Piece.PieceCategory.BuildingWorkbench;
            return gable;
        }

        private static PieceDef First(PieceDef piece)
        {
            piece.After = "darkwood_gate";
            return piece;
        }

        // Tar keeps the rain out: none of the game's darkwood wears without a roof, all of its plain wood copied here does.
        private static void Tar(GameObject piece) => piece.GetComponent<WearNTear>().m_noRoofWear = false;
    }
}