using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Garden
{
    /// <summary>
    /// The set "23. Garden": hedges, trellises with vines, pergolas and stepping stones. The plants cost what one plants them
    /// from: beech seeds for a hedge, dandelions for a flowering vine.
    /// </summary>
    public static class GardenSet
    {
        // (Before Set, which uses it.)
        private static readonly Action<GameObject> Planted = hedge =>
        {
            Calm.Leaves(hedge);
            // An axe goes through it as through any wood of the game; the rest is the vine's: it falls apart in leaves, not in lumps.
            WearNTear wear = hedge.GetComponent<WearNTear>();
            (wear.m_damages.m_chop, wear.m_autoCreateFragments) = (HitData.DamageModifier.Weak, false);
        };

        // On the point aimed at, as the game's stone floor lies.
        private static readonly Action<GameObject> Laid = stones => stones.GetComponent<Piece>().m_clipGround = true;

        public static readonly PieceSet Set = new PieceSet("23. Garden", "Garden Pieces",
            "Hedges, trellises, pergolas and stepping stones.", All().ToArray());

        private static IEnumerable<PieceDef> All() => new[]
            {
                Hedge("EBP_HedgeStraight", "hedge", Hedges.Straight, 2, "wood_gate"),
                Hedge("EBP_HedgeCorner", "hedge_corner", Hedges.Corner, 2),
                Hedge("EBP_HedgeEnd", "hedge_end", Hedges.End, 1),
                Hedge("EBP_HedgeArch", "hedge_arch", HedgeArch.Arch, 4),
            }
            .Concat(Grown("TrellisWall", "trellis_wall", 2, 1, 0.5f, Trellis.OnWall))
            .Concat(Grown("TrellisFree", "trellis_free", 3, 1, 0.5f, Trellis.Free))
            .Concat(Grown("Pergola", "pergola", 8, 2, 1f, Pergola.Bay))
            .Concat(Shaped.Stone("SteppingStones", "stone_floor_2x2", "ebp_garden_steppingstones", 1, SteppingStones.Path, Tier.Stones, (piece, tier) =>
            {
                piece.Dress = Laid;
                if (tier == Tier.Stone)
                    piece.Station = PieceDef.Workbench;
            }));

        // Set like the game's fence (its foot where one aims on the ground, spared by rain), as strong as its wood wall since it
        // stands in for one; hurt, burnt and rustling as its green vine, so a blow knocks leaves off it.
        private static PieceDef Hedge(string prefab, string word, Action<Shape> build, int each, string after = null) =>
            new PieceDef(prefab, "wood_fence", "ebp_garden_" + word, build)
            {
                Cost = new[] { ("Wood", each), ("BeechSeeds", each) }, Category = Piece.PieceCategory.BuildingWorkbench, After = after,
                Health = 400f, Traits = "VineGreen", Dress = Planted,
            };

        // Timber with a vine on it, in every wood: copies of the game's fence, which rain spares.
        private static IEnumerable<PieceDef> Grown(string shape, string word, int wood, int dandelions, float strong, Action<Shape, Timber> build) =>
            Shaped.Wood(shape, "wood_fence", "ebp_garden_" + word, wood, build, Tier.Woods, (piece, tier) =>
            {
                piece.Cost = tier.Cost(wood, ("Dandelion", dandelions));
                piece.Health = tier.Health * strong;
            });
    }
}
