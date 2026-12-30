using System.Collections.Generic;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>Each material's covering. Plain wood's and darkwood's go on from the game's own straight roofs: its thatch and its shingles.</summary>
    public static class RoofCovers
    {
        private static readonly Dictionary<Tier, RoofCover> all = new Dictionary<Tier, RoofCover>
        {
            [Tier.Wood] = new Thatch(),
            [Tier.Darkwood] = new DarkShingles(),
            [Tier.Finewood] = new FineShakes(),
            [Tier.CoreWood] = new SplitLogCover(),
            [Tier.Yggdrasil] = new CurvedBoards(),
            [Tier.Ashwood] = new CharredShingles(),
            [Tier.Timberwood] = new PointedScales(),
            [Tier.Stone] = new RoughSlates(),
            [Tier.Marble] = new MarbleTiles(),
            [Tier.Grausten] = new GraustenSlabs(),
        };

        public static readonly RoofCover Turf = new TurfSods();

        public static RoofCover Of(Tier tier) => all[tier];
    }
}