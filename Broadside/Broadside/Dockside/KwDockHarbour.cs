namespace Broadside
{
    /// <summary>
    /// The first eight dockside decorations (2026-11-02; <see cref="KwDockside.Defs"/>), by the water and on the docks, plain
    /// data: a mooring post (seated over a dock's piling, <see cref="KwDockMooring"/>), a stone anchor, an oar rack, a shield
    /// rack, a net drying rack, lobster pots, a harbour beacon (a standing brazier's fire in its basket,
    /// <see cref="KwDockFire"/>) and a weather vane (<see cref="KwDockVane"/>). Models from the workshop's bundles; each one's
    /// <see cref="KwDockDef.Decor"/> is its mesh's own footprint.
    /// </summary>
    public static class KwDockHarbour
    {
        private const string Brazier = "piece_brazierfloor01";

        /// <summary>The first eight in the hammer's order.</summary>
        public static readonly KwDockDef[] Defs =
        {
            new KwDockDef("mooringpost", "Mooring post", "A thick oak bollard, iron-banded, with a hawser wound round it.", 0.4f, ("Wood", 6), ("LeatherScraps", 2))
            {
                Fit = KwDockMooring.Fit,
                Decor = new KwDecorFit(-0.45f, 0.32f, -0.2f, 0.43f, 1.05f, KwDecorPlace.Shore) { Spacing = 0.8f, Wet = true, Sink = 0.25f, Reaches = 0.75f },
            },
            new KwDockDef("anchor", "Stone anchor", "A killick anchor: a stone held in a lashed timber frame, its line coiled.", 0.6f, ("Stone", 6), ("Wood", 4), ("LeatherScraps", 2))
            {
                Decor = new KwDecorFit(-0.88f, 0.77f, -0.43f, 0.42f, 0.45f, KwDecorPlace.Shore) { Spacing = 0.8f, Wet = true, Rest = KwDecorRest.Loose, Lean = 16f, Sink = 0.07f },
            },
            new KwDockDef("oarrack", "Oar rack", "Eight oars standing blades up in a rack.", 0f, ("Wood", 12))
            {
                Decor = new KwDecorFit(2f, 0.7f, 2.9f, KwDecorPlace.Deck | KwDecorPlace.Ground) { Spacing = 0.8f, Sink = 0.08f },
            },
            new KwDockDef("shieldrack", "Shield rack", "Four painted round shields hung ready for a ship's rail.", 0.3f, ("Wood", 10), ("Resin", 2), ("LeatherScraps", 4))
            {
                Decor = new KwDecorFit(2f, 0.6f, 1.3f, KwDecorPlace.Deck | KwDecorPlace.Ground) { Spacing = 0.8f, Sink = 0.08f },
            },
            new KwDockDef("netrack", "Net drying rack", "A fishing net drying over a pole, cork floats along its head and stones at its foot.", 0f, ("Wood", 6), ("LeatherScraps", 4), ("Stone", 2))
            {
                Decor = new KwDecorFit(-1.7f, 1.7f, -0.37f, 0.44f, 2.3f, KwDecorPlace.Ground | KwDecorPlace.Deck | KwDecorPlace.Shore) { Spacing = 1f, Rest = KwDecorRest.Level, Sink = 0.1f },
            },
            new KwDockDef("creels", "Lobster pots", "Three domed lobster pots, a marker buoy and a coil of line.", 0f, ("Wood", 6), ("LeatherScraps", 3), ("Resin", 2))
            {
                Decor = new KwDecorFit(-0.49f, 0.69f, -0.41f, 0.58f, 0.9f, KwDecorPlace.Deck | KwDecorPlace.Ground | KwDecorPlace.Shore) { Spacing = 0.6f, Rest = KwDecorRest.Loose, Sink = 0.08f },
            },
            new KwDockDef("beacon", "Harbour beacon", "A landing beacon: an iron fire basket on a tall post, fed like a standing brazier.", 0.4f, ("Wood", 10), ("Bronze", 2))
            {
                Base = Brazier, Usage = Piece.UsageTagFlags.Lighting, KeepsComfort = true, Fit = KwDockFire.Light,
                Decor = new KwDecorFit(1.2f, 1.2f, 4.6f, KwDecorPlace.Deck | KwDecorPlace.Ground | KwDecorPlace.Shore) { Spacing = 1.5f, Sink = 0.2f },
            },
            new KwDockDef("vane", "Weather vane", "A gilt vane on a tall post that turns to the wind.", 0.7f, ("Wood", 6), ("Stone", 4), ("Bronze", 2))
            {
                Fit = KwDockVane.Fit,
                Decor = new KwDecorFit(1.46f, 1.46f, 4.65f, KwDecorPlace.Ground | KwDecorPlace.Deck | KwDecorPlace.Shore) { Spacing = 1.5f, Sink = 0.2f },
            },
        };
    }
}
