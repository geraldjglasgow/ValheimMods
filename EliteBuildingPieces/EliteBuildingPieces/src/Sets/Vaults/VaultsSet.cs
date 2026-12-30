using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// The set "30. Columns and Vaults": columns with a base and a capital, and vaulted ceilings, in every stone, for crypts and throne rooms.
    /// </summary>
    public static class VaultsSet
    {
        private const string Wall = "stone_wall_2x1";

        // Where the vaults are weighed. Stone holds nothing sideways, but the game takes the mean of two supports that lie on opposite
        // sides of this point and not over it, less only what is lost upward: so a vault made whole from wall to wall, or over four
        // columns, and weighed low in its middle stands on them alone. The half vault stands on its foot.
        private static readonly Action<GameObject> middle = CastleStone.Weight(0f, -0.6f, 0f), foot = CastleStone.Weight(0.85f, -0.55f, 0f);

        public static readonly PieceSet Set = new PieceSet("30. Columns and Vaults", "Column and Vault Pieces",
            "Columns with base and capital, and vaulted ceilings, in every stone.", Columns().Concat(Vaults()).ToArray());

        // Beside the game's own pillar, of about the same stone. Weighed near their foot, so that a column 6 m high still carries
        // a vault with a storey on it.
        private static IEnumerable<PieceDef> Columns() =>
            Of("ColumnBase", 2, ColumnShapes.Base, CastleStone.Weight(0f, -0.1f, 0f), "stone_pillar")
                .Concat(Of("ColumnRound2m", 4, ColumnShapes.Round(2f), CastleStone.Weight(0f, -0.6f, 0f)))
                .Concat(Of("ColumnRound1m", 2, ColumnShapes.Round(1f), CastleStone.Weight(0f, -0.2f, 0f)))
                .Concat(Of("ColumnSquare2m", 4, ColumnShapes.Square(2f), CastleStone.Weight(0f, -0.6f, 0f)))
                .Concat(Of("ColumnSquare1m", 2, ColumnShapes.Square(1f), CastleStone.Weight(0f, -0.2f, 0f)))
                .Concat(Of("ColumnCapital", 3, ColumnShapes.Capital, CastleStone.Weight(0f, -0.1f, 0f)));

        // A little more than the floors that would cover the same ground; the end wall as the wall of its size.
        private static IEnumerable<PieceDef> Vaults() =>
            Of("VaultCross", 26, VaultShapes.Cross, middle)
                .Concat(Of("VaultBarrel", 14, VaultShapes.Barrel, middle))
                .Concat(Of("VaultHalf", 8, VaultShapes.Leaning, foot))
                .Concat(Of("VaultEnd", 6, VaultShapes.EndWall));

        private static IEnumerable<PieceDef> Of(string shape, int stones, Action<Shape, Mason> build, Action<GameObject> weigh = null, string after = null) =>
            Shaped.Stone(shape, Wall, "ebp_vaults_" + shape.ToLowerInvariant(), stones, build, Tier.Stones,
                // Only a shape's first material names its place in the hammer; the others stand with it.
                (piece, tier) => (piece.Dress, piece.After) = (weigh, tier == Tier.Stone ? after : null));
    }
}