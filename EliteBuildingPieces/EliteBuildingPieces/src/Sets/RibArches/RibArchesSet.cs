using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// The set "31. Rib Arches": arches of giant ribs that carry the roof of a hall, for 26 and 45 degree roofs on 2 m walls.
    /// </summary>
    public static class RibArchesSet
    {
        // Bone on a floor of wood must hold, which nothing the game calls stone does; what it holds up may be stone.
        private const WearNTear.MaterialType Standing = WearNTear.MaterialType.Iron;

        public static readonly PieceSet Set = new PieceSet("31. Rib Arches", "Rib Arch Pieces",
            "Arches of giant ribs that carry the roof of a hall.",
            Arch(26, 2, 0.5f, 8, "stone_arch"), Arch(26, 3, 0.5f, 12), Arch(26, 4, 0.5f, 16),
            Arch(45, 2, 1f, 10), Arch(45, 3, 1f, 14), Arch(45, 4, 1f, 18),
            Bone("EBP_RibPost", "post", RibPost.Build, 6, Standing, RibDress.Post),
            Bone("EBP_RibSpine", "spine", RibSpine.Build, 4, WearNTear.MaterialType.Timberwood, RibDress.Spine),
            Bone("EBP_JawGate", "jaw", JawGate.Build, 24, WearNTear.MaterialType.Stone, RibDress.Jaw));

        private static PieceDef Arch(int degrees, int reach, float slope, int bones, string after = null)
        {
            RibLine line = new RibLine(reach, slope);
            return Bone($"EBP_RibArch{degrees}_{reach}m", $"arch{degrees}_{reach}m", s => RibArch.Build(s, line), bones, Standing, RibDress.Arch(line), after);
        }

        private static PieceDef Bone(string prefab, string word, Action<Shape> build, int bones, WearNTear.MaterialType holds, Action<GameObject> dress, string after = null) =>
            new PieceDef(prefab, "stone_wall_1x1", "ebp_ribarches_" + word, build)
            {
                Cost = new[] { ("BoneFragments", bones) }, Station = PieceDef.Workbench, Health = 1000f,
                Holds = holds, Traits = "stone_wall_2x1", Usage = Piece.UsageTagFlags.Building,
                Category = Piece.PieceCategory.BuildingWorkbench, After = after, Dress = dress + RibWorn.Dress,
            };
    }
}
