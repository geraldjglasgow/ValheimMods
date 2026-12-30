using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// The set "30. Columns and Vaults": columns with a base and a capital, and vaulted ceilings, in every stone, for crypts and throne rooms.
    /// </summary>
    public static class VaultsSet
    {
        private const string Wall = "stone_wall_2x1";

        public static readonly PieceSet Set = new PieceSet("30. Columns and Vaults", "Column and Vault Pieces",
            "Columns with base and capital, and vaulted ceilings, in every stone.", Columns().Concat(Vaults()).ToArray());

        private static IEnumerable<PieceDef> Columns() =>
            Of("ColumnBase", 3, ColumnShapes.Base).Concat(Of("ColumnRound2m", 6, ColumnShapes.Round(2f))).Concat(Of("ColumnRound1m", 3, ColumnShapes.Round(1f)))
                .Concat(Of("ColumnSquare2m", 6, ColumnShapes.Square(2f))).Concat(Of("ColumnSquare1m", 3, ColumnShapes.Square(1f))).Concat(Of("ColumnCapital", 3, ColumnShapes.Capital));

        private static IEnumerable<PieceDef> Vaults() =>
            Of("VaultBarrel", 16, VaultShapes.Barrel).Concat(Of("VaultEnd", 6, VaultShapes.EndWall)).Concat(Of("VaultCross", 28, VaultShapes.Cross)).Concat(Of("VaultHalf", 9, VaultShapes.Leaning));

        private static IEnumerable<PieceDef> Of(string shape, int stones, Action<Shape, Mason> build) =>
            Shaped.Stone(shape, Wall, "ebp_vaults_" + shape.ToLowerInvariant(), stones, build, Tier.Stones);
    }
}
