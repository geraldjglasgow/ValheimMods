using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.CarvedWood
{
    /// <summary>
    /// The set "26. Carved Wood": posts, beams and panels carved with knotwork, runes and beast heads, in every wood.
    /// </summary>
    public static class CarvedWoodSet
    {
        private const string Words = "ebp_carvedwood_";

        public static readonly PieceSet Set = new PieceSet("26. Carved Wood", "Carved Wood Pieces",
            "Posts, beams and panels with knotwork, runes and beast heads in every wood.",
            Shaped.Wood("CarvedPost", "wood_pole2", Words + "carvedpost", 3, CarvedPosts.Knotwork, Tier.Woods)
                .Concat(Shaped.Wood("CarvedBeam", "wood_beam", Words + "carvedbeam", 3, CarvedBeams.RingChain, Tier.Woods))
                .Concat(Shaped.Wood("CarvedPanel", "woodwall", Words + "carvedpanel", 3, CarvedPanels.Great, Tier.Woods)).ToArray());
    }
}