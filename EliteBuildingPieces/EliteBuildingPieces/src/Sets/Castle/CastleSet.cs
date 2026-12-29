using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// The set "4. Stone Castle": what the game's stone lacks for a castle, worked from its own rough blocks
    /// (<see cref="Hewn"/>), on its snap points and paid in stone like it.
    /// </summary>
    public static class CastleSet
    {
        private const string Wall = "stone_wall_2x1", Floor = "stone_floor_2x2", Stair = "stone_stair";

        // Which shape each is, among those made in every stone (the hammer's one entry a shape).
        private static readonly Dictionary<string, string> families = new Dictionary<string, string>
        {
            ["EBP_StoneBattlementStraight"] = "Battlement",
            ["EBP_StoneBattlementCorner"] = "BattlementCorner",
            ["EBP_StoneArrowSlit"] = "ArrowSlit",
            ["EBP_StoneGable26"] = "Gable26",
            ["EBP_StoneGable45"] = "Gable45",
            ["EBP_TowerWall"] = "TowerWall",
            ["EBP_TowerBattlement"] = "TowerBattlement",
            ["EBP_TowerFloor"] = "TowerFloor",
            ["EBP_TowerStair"] = "SpiralStair",
        };

        public static readonly PieceSet Set = new PieceSet("4. Stone Castle", "Stone Castle Pieces",
            "Battlements, arrow slits, gables, round tower walls, a spiral stair and a portcullis, to go with the game's stone walls.",
            Stone("EBP_StoneBattlementStraight", Wall, "ebp_castle_battlement", 5, In(CastleWalls.Battlement), after: Stair),
            Stone("EBP_StoneBattlementCorner", Wall, "ebp_castle_battlement_corner", 7, In(CastleWalls.Corner)),
            Stone("EBP_StoneArrowSlit", Wall, "ebp_castle_arrow_slit", 5, In(CastleWalls.ArrowSlit)),
            Stone("EBP_StoneGable26", Wall, "ebp_castle_gable26", 3, In(CastleGables.Low), CastleStone.Weight(0.3f, 0.35f, 0f)),
            Stone("EBP_StoneGable45", Wall, "ebp_castle_gable45", 4, In(CastleGables.Steep), CastleStone.Weight(0.3f, 0.7f, 0f)),
            Stone("EBP_TowerWall", Wall, "ebp_castle_tower_wall", 6, In(CastleTower.Wall)),
            Stone("EBP_TowerBattlement", Wall, "ebp_castle_tower_battlement", 6, In(CastleTower.Battlement)),
            Stone("EBP_TowerFloor", Floor, "ebp_castle_tower_floor", 5, In(CastleTower.Floor), CastleStone.Weight(0f, 0f, 1.2f)),
            Stone("EBP_TowerStair", Stair, "ebp_castle_tower_stair", 6, In(CastleStair.Section), CastleStone.Weight(0f, 0.5f, 0f), behind: true),
            new PieceDef("EBP_Portcullis", "iron_grate", "ebp_castle_portcullis", In(CastleGate.Portcullis))
            {
                Cost = new[] { ("Stone", 14), ("Iron", 6) }, Station = PieceDef.Stonecutter, Holds = WearNTear.MaterialType.Stone,
                Dress = Portcullis.Fit,
            },
            new PieceDef("EBP_GateWinch", "wood_pole_log", "ebp_castle_winch", CastleWinch.Winch)
            {
                Cost = new[] { ("RoundLog", 4), ("Wood", 6), ("LeatherScraps", 4), ("Iron", 1) }, Station = PieceDef.Stonecutter,
                Category = Piece.PieceCategory.BuildingStonecutter, Usage = Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Defense,
                Dress = GateWinch.Fit,
            });

        private static Action<Shape> In(Action<Shape, Mason> shape) => s => shape(s, Mason.Of(Tier.Stone));

        private static PieceDef Stone(string prefab, string source, string word, int stones, Action<Shape> shape, Action<GameObject> dress = null, string after = null, bool behind = false) =>
            Shaped.Joined(new PieceDef(prefab, source, word, shape) { Cost = new[] { ("Stone", stones) }, Dress = dress, After = after, IconFromBehind = behind }, Tier.Stone, families[prefab]);
    }
}
