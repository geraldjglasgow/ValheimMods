using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Heads;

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
                .Concat(Shaped.Wood("RunePost", "wood_pole2", Words + "runepost", 3, CarvedPosts.Runes, Tier.Woods))
                .Concat(Shaped.Wood("CarvedBeam", "wood_beam", Words + "carvedbeam", 3, CarvedBeams.RingChain, Tier.Woods))
                .Concat(Shaped.Wood("CarvedPanel", "woodwall", Words + "carvedpanel", 3, CarvedPanels.Great, Tier.Woods))
                .Concat(Heads()).ToArray());

        private static IEnumerable<PieceDef> Heads() => new (string, System.Action<Shape, Timber>)[]
        {
            ("HeadDragon", DragonHead.Carve), ("HeadRaven", RavenHead.Carve), ("HeadWolf", WolfHead.Carve), ("HeadSerpent", SerpentHead.Carve),
        }.SelectMany(head => Shaped.Wood(head.Item1, "wood_dragon1", Words + head.Item1.ToLowerInvariant(), 3, head.Item2, Tier.Woods, (piece, _) => piece.IconFromBehind = true));
    }
}