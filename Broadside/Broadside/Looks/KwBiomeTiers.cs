using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>The three kinds of generated hull part a biome tier dresses: the planking, the keel (with its ribs and post caps), the deck.</summary>
    public enum KwPart
    {
        Hull,
        Keel,
        Deck,
    }

    /// <summary>
    /// One biome's tier for a ship's parts: its saved id, its name in the tools' windows, and for each kind of hull part the
    /// two materials it is made of (the game's item prefab names), the bulk of it first, its fittings second; the timber its
    /// spars, ladders and railings are cut from and what binds a spar (<see cref="Timber"/>, <see cref="Binding"/>). What it
    /// looks like is <see cref="KwBiomeLooks"/> and <see cref="KwTimber"/>; what a ship built from the hammer pays for it,
    /// <see cref="KwBiomeCost"/> and <see cref="KwRigCost"/>; what it is worth, <see cref="KwShipStats"/>. On the dock a tier
    /// is a look only: every part there is free.
    /// </summary>
    public sealed class KwBiomeTier
    {
        private readonly (string Main, string Trim)[] materials;

        public KwBiomeTier(string id, string name, (string, string) hull, (string, string) keel, (string, string) deck)
        {
            Id = id;
            Name = name;
            materials = new[] { hull, keel, deck };
        }

        public string Id { get; }
        public string Name { get; }

        /// <summary>The wood its masts, bowsprits, ladders and platforms are made of.</summary>
        public string Timber { get; set; } = "Wood";

        /// <summary>What binds its spars, and how many of it a metre; none ("") for a plain pole.</summary>
        public string Binding { get; set; } = "";
        public float Bound { get; set; }

        /// <summary>
        /// The share of the usual amount of fittings a part of it takes: 1 where they are nails, resin or hide, far less where
        /// they are whole bars or rare finds, so a plated hull costs a sensible number of bars (<see cref="KwBiomeCost"/>).
        /// </summary>
        public float Trims { get; set; } = 1f;

        public (string Main, string Trim) Materials(KwPart part) => materials[(int)part];
    }

    /// <summary>
    /// The eight biome tiers of a ship's parts, Meadows to the Deep North, and where a part keeps its own: its ZDO's
    /// <see cref="Key"/>, set when a tool builds it, saved in blueprints with the part's other values (<see cref="KwBpData"/>).
    /// A part with no tier saved, or one this list does not know, is Meadows. All eight are offered for new work since
    /// 2026-12-25 (the user's words: "allow building materials for each piece of the ship to now have the ability to be built
    /// from any Biome, so essentially through every stage of the game, so things just get more powerful as you go on"; from
    /// 2026-10-26 until then only the first two were). Each tier is stronger than the one before (<see cref="Strength"/>).
    /// The game calls its Elder Bark Ancient Bark, its Blackwood Ashwood, its Frostwood Timberwood and its Gold Bloodgold.
    /// </summary>
    public static class KwBiomeTiers
    {
        public const string Key = "kw_tier";
        public static readonly int Hash = Key.GetStableHashCode();

        // Fittings in whole bars or rare finds: this share of what nails would be.
        private const float Bars = 0.24f;

        public static readonly IReadOnlyList<KwBiomeTier> All = new[]
        {
            new KwBiomeTier("meadows", "Meadows", ("Wood", "Resin"), ("Wood", "Stone"), ("Wood", "LeatherScraps")),
            new KwBiomeTier("blackforest", "Black Forest", ("FineWood", "BronzeNails"), ("RoundLog", "Bronze"), ("FineWood", "Resin"))
            { Timber = "FineWood", Binding = "BronzeNails", Bound = 1f },
            new KwBiomeTier("swamp", "Swamp", ("ElderBark", "IronNails"), ("ElderBark", "Iron"), ("ElderBark", "FineWood"))
            { Timber = "ElderBark", Binding = "IronNails", Bound = 1f },
            new KwBiomeTier("mountains", "Mountains", ("FineWood", "Silver"), ("ElderBark", "Silver"), ("ElderBark", "WolfPelt"))
            { Timber = "FineWood", Binding = "Silver", Bound = 0.2f, Trims = Bars },
            new KwBiomeTier("plains", "Plains", ("FineWood", "BlackMetal"), ("FineWood", "Tar"), ("FineWood", "LinenThread"))
            { Timber = "FineWood", Binding = "BlackMetal", Bound = 0.2f, Trims = Bars },
            new KwBiomeTier("mistlands", "Mistlands", ("YggdrasilWood", "Carapace"), ("YggdrasilWood", "Eitr"), ("YggdrasilWood", "Sap"))
            { Timber = "YggdrasilWood", Binding = "Carapace", Bound = 0.2f, Trims = Bars },
            new KwBiomeTier("ashlands", "Ashlands", ("Blackwood", "FlametalNew"), ("Blackwood", "FlametalNew"), ("Blackwood", "CharredBone"))
            { Timber = "Blackwood", Binding = "FlametalNew", Bound = 0.2f, Trims = Bars },
            new KwBiomeTier("deepnorth", "Deep North", ("Frostwood", "Gold"), ("Frostwood", "Gold"), ("Frostwood", "MooseHide"))
            { Timber = "Frostwood", Binding = "Gold", Bound = 0.2f, Trims = Bars },
        };

        /// <summary>The tiers the tools' and edit windows offer for new work: every one of them.</summary>
        public static IReadOnlyList<KwBiomeTier> Offered => All;

        public static KwBiomeTier Meadows => All[0];

        /// <summary>The last tier's place in the list.</summary>
        public static int Last => All.Count - 1;

        /// <summary>
        /// How much tougher wood of an average tier is than Meadows', for what a shot must spend on it (a wall, a spar): 5% more
        /// for the Black Forest, as before, then climbing faster: 1.17, 1.36, 1.62, 1.95, 2.35 and 2.82 for the Deep North.
        /// </summary>
        public static float Strength(float tier)
        {
            float t = Mathf.Clamp(tier, 0f, Last);
            return 1f + 0.05f * t + 0.035f * t * Mathf.Max(0f, t - 1f);
        }

        /// <summary>Whether new work may pick this tier.</summary>
        public static bool Offers(KwBiomeTier tier) => IndexOf(tier) >= 0;

        /// <summary>A tier's place in the list, Meadows 0; -1 for one not in it.</summary>
        public static int IndexOf(KwBiomeTier tier)
        {
            for (int i = 0; i < All.Count; i++)
            {
                if (All[i] == tier)
                    return i;
            }
            return -1;
        }

        /// <summary>The tier saved under this id; Meadows for none or an unknown one.</summary>
        public static KwBiomeTier Of(string? id)
        {
            foreach (KwBiomeTier tier in All)
            {
                if (tier.Id == id)
                    return tier;
            }
            return Meadows;
        }

        public static KwBiomeTier Of(ZDO? zdo) => Of(zdo?.GetString(Key));

        /// <summary>A blueprint piece's tier, from its saved values.</summary>
        public static KwBiomeTier Of(List<KwBpValue> data) => Of(KwBpData.Text(data, Hash));

        /// <summary>The kind of part a tool's generated part is, when the tiers dress it (planking, deck, keel, rib); null for the others.</summary>
        public static KwPart? PartOf(string tool) => tool switch
        {
            "planking" => KwPart.Hull,
            "deck" => KwPart.Deck,
            KwShapeTool.Keel or KwShapeTool.Rib => KwPart.Keel,
            _ => (KwPart?)null,
        };
    }
}
