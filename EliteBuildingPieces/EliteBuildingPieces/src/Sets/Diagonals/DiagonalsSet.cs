using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Roofing;

namespace EliteBuildingPieces.Sets.Diagonals
{
    /// <summary>
    /// The set "22. Diagonals": floors, walls and roofs that run from corner to corner of a 2 m tile, for bays, towers and houses with eight sides.
    /// </summary>
    public static class DiagonalsSet
    {
        public static readonly PieceSet Set = new PieceSet("22. Diagonals", "Diagonal Pieces",
            "Walls, floors and roofs that run from corner to corner of a tile.",
            Roofs(RoofPitch.Low).Concat(Roofs(RoofPitch.Mid)).ToArray());

        private static IEnumerable<PieceDef> Roofs(RoofPitch pitch)
        {
            string shape = "DiagonalRoof" + pitch.Name, word = "ebp_diagonals_roof" + pitch.Name;
            return Shaped.Wood(shape, pitch.Outer, word, 1, (s, t) => DiagonalRoof.Lay(s, pitch, RoofCovers.Of(t.Tier)), Tier.But(Tier.Woods, Tier.Wood, Tier.Darkwood))
                .Concat(Shaped.Stone(shape, pitch.Outer, word, 3, (s, m) => DiagonalRoof.Lay(s, pitch, RoofCovers.Of(m.Tier)), Tier.Stones));
        }
    }
}
