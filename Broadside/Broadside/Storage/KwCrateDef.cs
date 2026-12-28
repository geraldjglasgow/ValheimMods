namespace Broadside
{
    /// <summary>
    /// One storage crate or sea chest as plain data (<see cref="KwCrates"/>): its prefab (<c>BS_crate_&lt;id&gt;</c>), its
    /// name, its slots, its recipe (items by the game's prefab names, given back when it is removed) and its perks. A crate
    /// wears its workshop bundle (<c>bs_crate_&lt;id&gt;</c>, with the sprite <c>bs_crate_&lt;id&gt;_icon</c>); a sea chest is
    /// made in code from its measures (<see cref="Chest"/>). Without a perk set, everything is as the wood chest has it.
    /// </summary>
    public sealed class KwCrateDef
    {
        private readonly string? words;

        public KwCrateDef(string id, string label, int width, int height, params (string Item, int Amount)[] cost)
        {
            (Prefab, Bundle, Label) = (KwCrates.Prefix + id, "bs_crate_" + id, label);
            (Width, Height, Cost) = (width, height, cost);
        }

        /// <summary>A sea chest: its measures and what the hammer says of it.</summary>
        public KwCrateDef(string id, string label, KwChestSpec chest, string words, int width, int height, params (string Item, int Amount)[] cost)
            : this(id, label, width, height, cost) => (Chest, this.words) = (chest, words);

        public string Prefab { get; }
        public string Bundle { get; }
        public string Label { get; }
        public int Width { get; }
        public int Height { get; }
        public (string Item, int Amount)[] Cost { get; }

        /// <summary>A sea chest's measures and look; null for a crate (a workshop bundle's model).</summary>
        public KwChestSpec? Chest { get; }

        /// <summary>Whether each crate wears its own marks from a seed (<see cref="KwCrateCoat"/>): the slatted crates.</summary>
        public bool Marked { get; set; }

        /// <summary>The highest drop from a crane it takes whole (m, <see cref="KwCrateBreak"/>); infinite for one that never breaks.</summary>
        public float Drop { get; set; } = KwCrateBreak.Height;

        /// <summary>Whether it floats free with its goods when its ship is wrecked (<see cref="KwChestAfloat"/>) instead of breaking.</summary>
        public bool Floats { get; set; }

        /// <summary>Whether it locks to a crew (<see cref="KwCrewLock"/>).</summary>
        public bool Locks { get; set; }

        /// <summary>Whether rain and sea water leave it alone; whether fire, the Ashlands' ash and lava do.</summary>
        public bool Weatherproof { get; set; }
        public bool Fireproof { get; set; }

        /// <summary>Its health; 0 for the wood chest's.</summary>
        public float Health { get; set; }

        public string Description => words != null ? $"{words} {Width * Height} slots."
            : $"A {(Marked ? "slatted" : "rope-lashed plank")} crate with {Width * Height} slots, built on land or on a launched ship's deck.";
    }
}
