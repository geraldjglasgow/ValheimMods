using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crystal;

namespace EliteBuildingPieces.Sets.Glazing
{
    /// <summary>
    /// The crystal windows and skylights of the set "5. Crystal Windows" in the woods and stones it lacks: one piece a
    /// material of each shape. A stone window's bars are in that stone's metal, and it costs one of it.
    /// </summary>
    public static class TierWindows
    {
        private static readonly Tier[] woods = Tier.But(Tier.Woods, Tier.Wood, Tier.Darkwood).ToArray();

        public static IEnumerable<PieceDef> All() =>
            Window("CrystalWindow1x1", 1, 1, 2, CrystalWindows.Small, CrystalWindows.Small)
                .Concat(Window("CrystalWindow1x2", 2, 2, 3, CrystalWindows.Tall, CrystalWindows.Tall))
                .Concat(Window("CrystalWindow2x2", 4, 2, 4, CrystalWindows.Large, CrystalWindows.Large))
                .Concat(Window("CrystalWindowRound", 3, 4, 5, CrystalRoundWindow.Panel, CrystalRoundWindow.Panel))
                .Concat(Skylight("Skylight26", CrystalSkylights.Low26, CrystalSkylights.Dress26))
                .Concat(Skylight("Skylight45", CrystalSkylights.Steep45, CrystalSkylights.Dress45));

        private static IEnumerable<PieceDef> Window(string shape, int crystal, int wood, int stone, Action<Shape, Timber> timber, Action<Shape, Mason> masonry)
        {
            string word = "ebp_glazing_" + shape.ToLowerInvariant();
            return Shaped.Wood(shape, CrystalSet.Wall, word, wood, timber, woods, (piece, tier) => More(piece, tier, wood))
                .Concat(Shaped.Stone(shape, CrystalSet.Wall, word, stone, masonry, Tier.Stones, (piece, tier) => More(piece, tier, stone)));

            void More(PieceDef piece, Tier tier, int units)
            {
                piece.Cost = tier.Cost(units, ("Crystal", crystal), (tier.Metal.Item, tier.Stuff == Stuff.Masonry ? 1 : 0));
                (piece.Health, piece.Dress) = (CrystalSet.Strength(tier, crystal == 1), CrystalSet.Framed);
            }
        }

        private static IEnumerable<PieceDef> Skylight(string shape, Action<Shape, SkylightStuff> build, Action<UnityEngine.GameObject> dress)
        {
            string word = "ebp_glazing_" + shape.ToLowerInvariant();
            return Shaped.Wood(shape, CrystalSet.Wall, word, 3, (s, t) => build(s, SkylightStuff.Of(t.Tier)), Tier.But(Tier.Woods, Tier.Darkwood), More)
                .Concat(Shaped.Stone(shape, CrystalSet.Wall, word, 4, (s, m) => build(s, SkylightStuff.Of(m.Tier)), Tier.Stones, More));

            void More(PieceDef piece, Tier tier)
            {
                bool stone = tier.Stuff == Stuff.Masonry;
                piece.Cost = tier.Cost(stone ? 4 : 3, ("Crystal", 2), (tier.Metal.Item, stone ? 1 : 0));
                (piece.Usage, piece.IconFromBehind, piece.Dress) = (Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Roof, true, dress);
                if (tier == Tier.Grausten)
                    piece.Health = 800f;
            }
        }
    }
}
