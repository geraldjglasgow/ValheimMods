using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>The rows of pieces that finish a roof of one slope: what each is called, copies and costs, in every material it is made in.</summary>
    public static class RoofFinishers
    {
        public static IEnumerable<PieceDef> Of(RoofPitch pitch) =>
            Row("RoofTip", pitch, pitch.Ridge, RoofFinish.Tip, 2, 5)
                .Concat(Row("RoofNarrow", pitch, pitch.Slope, RoofShapes.NarrowSlope, 1, 3))
                .Concat(Row("RidgeNarrow", pitch, pitch.Ridge, RoofShapes.NarrowRidge, 1, 3))
                .Concat(Row("RoofCrest", pitch, pitch.Ridge, RoofFinish.Crest, 1, 2))
                .Concat(Row("RoofEave", pitch, pitch.Slope, RoofFinish.Eave, 1, 2))
                .Concat(Row("RoofEaveCorner", pitch, pitch.Outer, RoofFinish.EaveCorner, 1, 3))
                .Concat(Row("VergeBoard", pitch, pitch.Slope, VergeBoards.Board, 1, 2))
                .Concat(Row("VergePeak", pitch, pitch.Ridge, VergeBoards.Peak, 1, 2))
                .Concat(Row("VergeCrossed", pitch, pitch.Ridge, VergeBoards.Crossed, 2, 3));

        /// <summary>The four turf finishers of a slope: a name of its own, of wood only, dressed like turf.</summary>
        public static IEnumerable<PieceDef> Turf(RoofPitch pitch) => new[]
        {
            RoofingSet.One("Tip", pitch.Ridge, pitch, RoofFinish.Tip, 3),
            RoofingSet.One("Narrow", pitch.Slope, pitch, RoofShapes.NarrowSlope, 2),
            RoofingSet.One("RidgeNarrow", pitch.Ridge, pitch, RoofShapes.NarrowRidge, 2),
            RoofingSet.One("Crest", pitch.Ridge, pitch, RoofFinish.Crest, 1),
        };

        private static IEnumerable<PieceDef> Row(string shape, RoofPitch pitch, string source, Action<Shape, RoofPitch, RoofCover> build, int wood, int stones)
        {
            string name = shape + pitch.Name, word = "ebp_roofing_" + name.ToLowerInvariant();
            return Shaped.Wood(name, source, word, wood, (s, t) => build(s, pitch, RoofCovers.Of(t.Tier)), Tier.Woods, RoofingSet.More)
                .Concat(Shaped.Stone(name, source, word, stones, (s, m) => build(s, pitch, RoofCovers.Of(m.Tier)), Tier.Stones, RoofingSet.More));
        }
    }
}
