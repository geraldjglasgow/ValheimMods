using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A tier's timber: what the parts made of plain wood wear in it (masts and their spars, bowsprits, ladders, railings,
    /// the frames of doors and windows). The game's plank wood, whose own texture scale their UVs are made for
    /// (PROBLEMS.md, "Railings in the deck wood"), so the grain keeps running along every rail and spar; tinted a tier: Meadows
    /// as the game has it, Black Forest's fine wood warm, the Swamp's bark grey and dark, the Mountains weathered, the Plains
    /// tarred brown, Yggdrasil's red-brown, Ashwood nearly black, Timberwood light and peach (the game's own is; the plank wood is far darker, so its tint is over 1). A part keeps its tier where hull
    /// parts keep theirs (<see cref="KwBiomeTiers.Key"/>); one saving none is Meadows. Copies made once a tier and shared,
    /// never changed; a dedicated server, which draws nothing, keeps the plank wood.
    /// </summary>
    public static class KwTimber
    {
        private static readonly Dictionary<string, Color> Tints = new Dictionary<string, Color>
        {
            ["blackforest"] = new Color(0.95f, 0.82f, 0.68f),
            ["swamp"] = new Color(0.62f, 0.6f, 0.52f),
            ["mountains"] = new Color(0.78f, 0.77f, 0.78f),
            ["plains"] = new Color(0.56f, 0.46f, 0.37f),
            ["mistlands"] = new Color(0.88f, 0.64f, 0.57f),
            ["ashlands"] = new Color(0.36f, 0.31f, 0.31f),
            ["deepnorth"] = new Color(1.6f, 1.5f, 2.05f),
        };

        private static readonly Dictionary<string, Material> made = new Dictionary<string, Material>();
        private static Material? from;

        /// <summary>A tier's timber; the plank wood itself for Meadows (null before the kit is made).</summary>
        public static Material? For(KwBiomeTier tier)
        {
            Material? planks = KwPrefabs.Planks;
            if (planks == null || !KwShipBody.Drawn || !Tints.TryGetValue(tier.Id, out Color tint))
                return planks;
            if (from != planks)
                made.Clear();
            from = planks;
            if (made.TryGetValue(tier.Id, out Material timber) && timber != null)
                return timber;
            Color own = planks.color;
            timber = new Material(planks) { name = "kw_timber_" + tier.Id, color = new Color(own.r * tint.r, own.g * tint.g, own.b * tint.b, own.a) };
            return made[tier.Id] = timber;
        }

        /// <summary>Whether a tool's part is made of plain timber in its tier: a railing, a ladder, a mast, a bowsprit.</summary>
        public static bool Wears(string tool) =>
            tool == KwBiomeCost.Rail || tool == KwLadderTool.Tool || tool == KwSailTool.Tool || tool == KwBowsprit.Tool;

        /// <summary>A blueprint's timber part's look, from its saved tier; null for a part of another kind.</summary>
        public static Material? Of(string tool, List<KwBpValue> data) => Wears(tool) ? For(KwBiomeTiers.Of(data)) : null;

        /// <summary>
        /// A mast's or bowsprit's object marked with its tier before its loose spars are made (a gaff, a boom, a jib's club),
        /// which are cut from the same timber (<see cref="Under"/>).
        /// </summary>
        public static void Mark(GameObject part, KwBiomeTier tier)
        {
            if (!part.TryGetComponent(out KwTimberMark mark))
                mark = part.AddComponent<KwTimberMark>();
            mark.Tier = tier;
        }

        /// <summary>The timber of the marked part an object is under; the plank wood for none.</summary>
        public static Material? Under(Transform part)
        {
            KwTimberMark? mark = part.GetComponentInParent<KwTimberMark>(true);
            return mark != null ? For(mark.Tier) : KwPrefabs.Planks;
        }
    }

    /// <summary>The tier a rig part's timber is of (<see cref="KwTimber.Mark"/>); nothing of its own to do.</summary>
    public sealed class KwTimberMark : MonoBehaviour
    {
        public KwBiomeTier Tier { get; set; } = KwBiomeTiers.Meadows;
    }
}
