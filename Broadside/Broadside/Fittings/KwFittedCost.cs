using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a deck fitting of a tier costs a ship built from the hammer (<see cref="KwBpCost"/>): its tier's timber by its
    /// size, and past the Meadows what binds it (<see cref="KwBiomeTier.Binding"/>), nails by the count and bars a fifth as
    /// many (<see cref="KwBiomeTier.Bound"/>), so none costs more than two bars. One saving no tier costs the one wood it
    /// always did (null here).
    /// </summary>
    public static class KwFittedCost
    {
        // Each fitting's timbers and its nails: hatches by their openings, small to large.
        private static readonly Dictionary<string, (int Timber, int Nails)> Sizes = new Dictionary<string, (int Timber, int Nails)>
        {
            [KwHatch.Prefix + "small"] = (3, 4),
            [KwHatch.Prefix + "medium"] = (5, 5),
            [KwHatch.Prefix + "large"] = (8, 10),
            [KwWheel.Prefab] = (4, 5),
            [KwAnchor.Prefab] = (6, 10),
            [KwNameBoard.Prefab] = (2, 2),
        };

        /// <summary>A blueprint's fitting's cost in the tier it saves; null for any other piece, or one saving no tier.</summary>
        public static List<(string Item, int Amount)>? Of(KwBpPiece piece) =>
            KwFitted.Is(piece.Prefab) && KwFitted.Saved(piece.Data) is KwBiomeTier tier ? Of(piece.Prefab, tier) : null;

        /// <summary>A fitting's cost in a tier.</summary>
        public static List<(string Item, int Amount)> Of(string prefab, KwBiomeTier tier)
        {
            (int timber, int nails) = Sizes[prefab];
            List<(string Item, int Amount)> cost = new List<(string Item, int Amount)> { (tier.Timber, timber) };
            if (tier.Binding.Length > 0)
                cost.Add((tier.Binding, Mathf.Max(1, Mathf.CeilToInt(nails * tier.Bound - 0.001f))));
            return cost;
        }
    }
}
