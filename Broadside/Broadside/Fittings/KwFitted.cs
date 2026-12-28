using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The deck fittings a biome tier makes (FITTINGS.md): the three hatches, the captain's wheel, the anchor windlass and
    /// the name board. Each keeps its tier where a hull part does (<see cref="KwBiomeTiers.Key"/>), written as it is placed
    /// (<see cref="KwFittedPiece"/>); one built or saved before they had one keeps none, and looks, reads and costs as it
    /// always did (<see cref="Saved(ZDO)"/> is null for it). What a tier is worth, worked out from the tier alone, so every
    /// peer and the dock agree: a hatch takes more from a shot through it (<see cref="Shot"/>), a wheel swings the helm
    /// quicker (<see cref="Swing"/>), a windlass holds the ship closer to its anchor (<see cref="KwMooring.Ride"/>); a name
    /// board is looks only. Plain data.
    /// </summary>
    public static class KwFitted
    {
        /// <summary>How much quicker a wheel swings the helm for each tier past Meadows.</summary>
        public const float SwingPerTier = 0.03f;

        private const string Grey = "\n<color=#B8B8B8>", End = "</color>";

        public static bool Is(string prefab) =>
            KwHatch.Opening(prefab) != null || KwWheel.Is(prefab) || KwAnchor.Is(prefab) || prefab == KwNameBoard.Prefab;

        /// <summary>The tier a placed fitting saves; null for one that saves none.</summary>
        public static KwBiomeTier? Saved(ZDO? zdo) => Named(zdo?.GetString(KwBiomeTiers.Hash));

        /// <summary>The tier a blueprint's fitting saves; null for one that saves none.</summary>
        public static KwBiomeTier? Saved(List<KwBpValue> data) => Named(KwBpData.Text(data, KwBiomeTiers.Hash));

        private static KwBiomeTier? Named(string? id) => string.IsNullOrEmpty(id) ? null : KwBiomeTiers.Of(id);

        /// <summary>A tier's place in the list, Meadows 0; 0 for none.</summary>
        public static int Rank(KwBiomeTier? tier) => tier == null ? 0 : Mathf.Max(0, KwBiomeTiers.IndexOf(tier));

        /// <summary>How many times what a plain hatch takes from a shot this one does (as its tier's planking, <see cref="KwBiomeTiers.Strength"/>).</summary>
        public static float Shot(KwBiomeTier? tier) => KwBiomeTiers.Strength(Rank(tier));

        /// <summary>How many times as quick as a plain wheel this one swings the helm: 1 to 1.21.</summary>
        public static float Swing(KwBiomeTier? tier) => 1f + SwingPerTier * Rank(tier);

        /// <summary>"Hatch" for a fitting that saves no tier, "Hatch (Swamp)" for one that does.</summary>
        public static string Title(string name, KwBiomeTier? tier) => tier == null ? name : $"{name} ({tier.Name})";

        /// <summary>What a fitting's tier is worth as its hover's last line; "" for a plain one or a name board.</summary>
        public static string Perk(string prefab, KwBiomeTier? tier)
        {
            string words = Worth(prefab, tier);
            return words.Length > 0 ? Grey + words + End : "";
        }

        /// <summary>The same in plain words.</summary>
        public static string Worth(string prefab, KwBiomeTier? tier)
        {
            int rank = Rank(tier);
            if (rank == 0)
                return "";
            if (KwWheel.Is(prefab))
                return $"Swings the helm {KwBpFiguresText.N((Swing(tier) - 1f) * 100f, 0)}% quicker than a plain wheel";
            if (KwAnchor.Is(prefab))
                return $"Holds the ship within {KwBpFiguresText.N(KwMooring.Ride(rank), 1)} m of its anchor in a full wind (a plain one: {KwBpFiguresText.N(KwMooring.Ride(0), 1)} m)";
            return KwHatch.Opening(prefab) != null ? $"Takes {KwBpFiguresText.N(Shot(tier), 1)} times what a plain hatch does from a shot through it" : "";
        }
    }
}
