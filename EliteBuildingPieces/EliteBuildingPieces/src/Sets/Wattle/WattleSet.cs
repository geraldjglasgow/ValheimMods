using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Wattle
{
    /// <summary>
    /// The set "28. Wattle": walls, fences and a gate of branches woven between stakes: the cheapest and weakest walls,
    /// half a wood wall's cost and health, for the first days.
    /// </summary>
    public static class WattleSet
    {
        // Rain wears it as it wears the game's wood wall, though the gables and fences copied here are spared by it in
        // the game. (Before Set, which uses it.)
        private static readonly Action<GameObject> Woven = piece => piece.GetComponent<WearNTear>().m_noRoofWear = true;

        // The gate swings on its leaves as the game's gate does, and rain wears it as the rest.
        private static readonly Action<GameObject> Hinged = gate =>
        {
            Woven(gate);
            Swing.Dress(gate);
        };

        public static readonly PieceSet Set = new PieceSet("28. Wattle", "Wattle Pieces",
            "Walls, fences and a gate of branches woven between stakes.",
            Row("EBP_WattleWall2x2", "woodwall", "ebp_wattle_wall2x2", WattleWalls.Large, 1, 200f, Woven, "woodwall"),
            Row("EBP_WattleWall2x1", "wood_wall_half", "ebp_wattle_wall2x1", WattleWalls.Half, 1, 200f, Woven),
            Row("EBP_WattleWall1x1", "wood_wall_quarter", "ebp_wattle_wall1x1", WattleWalls.Quarter, 1, 200f, Woven),
            Row("EBP_WattleWindow", "woodwall", "ebp_wattle_window", WattleWalls.Window, 1, 200f, Woven),
            Row("EBP_WattleGable26Left", "wood_wall_roof_a", "ebp_wattle_gable26left", WattleGables.Left26, 1, 200f, Woven),
            Row("EBP_WattleGable26Right", "wood_wall_roof_a", "ebp_wattle_gable26right", WattleGables.Right26, 1, 200f, Woven),
            Row("EBP_WattleGable45Left", "wood_wall_roof_45", "ebp_wattle_gable45left", WattleGables.Left45, 1, 200f, Woven),
            Row("EBP_WattleGable45Right", "wood_wall_roof_45", "ebp_wattle_gable45right", WattleGables.Right45, 1, 200f, Woven),
            Row("EBP_WattleFence", "wood_fence", "ebp_wattle_fence", WattleFences.Fence, 1, 100f, Woven),
            Row("EBP_WattleGate", "wood_fence_gate", "ebp_wattle_gate", WattleFences.Gate, 2, 100f, Hinged));

        // One row: what it copies, its words, its shape, its cost in wood, its health, what its Dress adds, and the
        // hammer entry it stands after.
        private static PieceDef Row(string prefab, string source, string word, Action<Shape> build, int wood, float health, Action<GameObject> dress, string after = null)
        {
            PieceDef piece = new PieceDef(prefab, source, word, build) { Cost = new[] { ("Wood", wood) }, Health = health, Dress = dress };
            if (after != null)
                piece.After = after;
            return piece;
        }
    }
}
