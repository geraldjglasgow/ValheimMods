using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The dockside decorations made in code (<see cref="KwDockMade"/>; <see cref="KwDockside.Defs"/>, after the quay's), plain
    /// data: the two big work pieces of the carpentry yard (the pit saw, the figurehead bench), other looks of the props a
    /// yard has most of (nail barrels, lobster pots, rope coils, the mooring bitt, which stands over a dock's piling as the
    /// mooring post does), and small clutter (barrel, bucket, crate stack, fish basket, plank pile, sacks, handcart, chopping
    /// block). The other looks fit the footprint of the piece they stand in for (<see cref="KwDecorVariety"/>). Recipes of
    /// Meadows and Black Forest items; the lobster pots and the bitt in the docks' wood tiers too (<see cref="KwDockTiers"/>).
    /// </summary>
    public static class KwDockClutter
    {
        private const KwDecorPlace Ground = KwDecorPlace.Ground, Deck = KwDecorPlace.Deck, Shore = KwDecorPlace.Shore;
        private const KwDecorRest Loose = KwDecorRest.Loose, Level = KwDecorRest.Level;

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // A decoration made in code: its boxes are part of its fit, with anything more of its own.
        private static KwDockDef Made(string id, string label, string blurb, KwDockMade made, Action<GameObject, GameObject>? more, params (string Item, int Amount)[] cost) =>
            new KwDockDef(id, label, blurb, 0f, cost) { Made = made, Fit = more == null ? made.Box : (piece, look) => { made.Box(piece, look); more(piece, look); } };

        private static KwDockDef With(KwDockDef def, KwDecorFit fit)
        {
            def.Decor = fit;
            return def;
        }

        // Nothing of it to be seen is wood.
        private static KwDockDef Woodless(KwDockDef def)
        {
            def.OneWood = true;
            return def;
        }

        /// <summary>The code-made decorations in the hammer's order.</summary>
        public static readonly KwDockDef[] Defs =
        {
            With(Made("pitsaw", "Pit saw", "A log up on two trestles, half sawn into planks, the long saw standing in the cut.",
                    new KwDockMade(KwDockWork.PitSaw, (V(-1.95f, 1.3f, -0.22f), V(1.97f, 1.75f, 0.22f)), (V(-1.65f, 0f, -0.7f), V(-1.05f, 1.33f, 0.7f)), (V(1.05f, 0f, -0.7f), V(1.65f, 1.33f, 0.7f))),
                    null, ("Wood", 12), ("RoundLog", 6), ("Bronze", 2)),
                new KwDecorFit(-1.97f, 1.98f, -0.76f, 0.98f, 2.1f, Ground) { Spacing = 1.2f, Rest = Level, Sink = 0.06f }),
            With(Made("figurebench", "Figurehead bench", "A carver's bench, a dragon's head half finished on its blocks.",
                    new KwDockMade(KwDockWork.FigureBench, (V(-1.05f, 0f, -0.4f), V(1.05f, 0.82f, 0.4f)), (V(-0.7f, 0.82f, -0.2f), V(0.55f, 1.4f, 0.2f))) { Dress = KwDockWork.Figurehead },
                    null, ("Wood", 10), ("FineWood", 6), ("Bronze", 1)),
                new KwDecorFit(-1.06f, 1.06f, -0.45f, 0.5f, 1.6f, Ground | Deck) { Spacing = 1f, Rest = Level, Sink = 0.06f }),
            With(Made("nailbarrels2", "Nail barrels, one lying", "A keg of ship's spikes standing open, another lying on its chocks, treenails tied beside them.",
                    new KwDockMade(KwDockBarrels.NailsLying, (V(-0.7f, 0f, -0.23f), V(-0.2f, 0.6f, 0.27f)), (V(0f, 0f, -0.4f), V(0.68f, 0.52f, 0.12f))), null, ("Wood", 8), ("BronzeNails", 10)),
                new KwDecorFit(-0.73f, 0.72f, -0.45f, 0.51f, 0.72f, Ground | Deck) { Rest = Loose, Lean = 8f, Sink = 0.08f }),
            With(Made("nailbarrels3", "Nail kegs, stacked", "Three kegs stacked, an open box of spikes before them.",
                    new KwDockMade(KwDockBarrels.NailsStacked, (V(-0.68f, 0f, -0.4f), V(0.22f, 0.94f, 0.06f)), (V(0.24f, 0f, -0.06f), V(0.68f, 0.2f, 0.26f))), null, ("Wood", 8), ("BronzeNails", 10)),
                new KwDecorFit(-0.73f, 0.72f, -0.45f, 0.51f, 0.95f, Ground | Deck) { Rest = Loose, Lean = 6f, Sink = 0.08f }),
            With(Made("creels2", "Lobster pots, stacked", "Two lobster pots one on the other, a float in its coiled line beside them.",
                    new KwDockMade(KwDockTackle.PotsStacked, (V(-0.44f, 0f, -0.36f), V(0.28f, 0.64f, 0.18f))), null, ("Wood", 6), ("LeatherScraps", 3), ("Resin", 2)),
                new KwDecorFit(-0.49f, 0.69f, -0.41f, 0.58f, 0.7f, Deck | Ground | Shore) { Rest = Loose, Sink = 0.08f }),
            With(Made("creels3", "Lobster pots, tipped", "A lobster pot standing, another tipped on its end to dry, a float on its line.",
                    new KwDockMade(KwDockTackle.PotsTipped, (V(-0.45f, 0f, -0.38f), V(0.68f, 0.5f, 0.42f))), null, ("Wood", 6), ("LeatherScraps", 3), ("Resin", 2)),
                new KwDecorFit(-0.49f, 0.69f, -0.41f, 0.58f, 0.65f, Deck | Ground | Shore) { Rest = Loose, Sink = 0.08f }),
            With(Made("ropecoils2", "Rope coils, stacked", "A thick hawser in a tall coil, line laid flat and a hank on a plank beside it.",
                    new KwDockMade(KwDockTackle.Coils, (V(-0.72f, 0f, -0.45f), V(0.02f, 0.3f, 0.29f)), (V(0.07f, 0f, -0.4f), V(0.58f, 0.1f, 0.6f))) { Solid = false }, null, ("Wood", 2), ("LeatherScraps", 6)),
                new KwDecorFit(-0.77f, 0.6f, -0.52f, 0.66f, 0.38f, Deck | Ground | Shore) { Spacing = 0.5f, Rest = Loose, Lean = 16f, Sink = 0.06f }),
            With(Made("mooringpost2", "Mooring bitt", "A squared oak bitt with a crosspiece, a hawser made fast on it in figures of eight.",
                    new KwDockMade(KwDockTackle.Bitt, (V(-0.15f, 0f, -0.15f), V(0.15f, 1.05f, 0.15f))), KwDockMooring.Fit, ("Wood", 6), ("LeatherScraps", 2)),
                new KwDecorFit(-0.45f, 0.32f, -0.2f, 0.43f, 1.05f, Shore) { Spacing = 0.8f, Wet = true, Sink = 0.25f, Reaches = 0.75f }),
            With(Made("barrel", "Barrel", "A tarred barrel, its head bunged.",
                    new KwDockMade(KwDockBarrels.Single, (V(-0.3f, 0f, -0.3f), V(0.3f, 0.88f, 0.3f))), null, ("Wood", 4), ("Resin", 1)),
                new KwDecorFit(0.7f, 0.7f, 0.9f, Ground | Deck | Shore) { Spacing = 0.4f, Rest = Loose, Lean = 7f, Sink = 0.06f }),
            With(Made("bucket", "Bucket", "A bucket with a rope handle.",
                    new KwDockMade(KwDockBarrels.Bucket, (V(-0.19f, 0f, -0.19f), V(0.19f, 0.36f, 0.19f))) { Solid = false }, null, ("Wood", 2)),
                new KwDecorFit(-0.22f, 0.22f, -0.2f, 0.26f, 0.4f, Ground | Deck | Shore) { Spacing = 0.3f, Rest = Loose, Sink = 0.05f }),
            With(Made("cratestack", "Crate stack", "Two slatted crates, one askew on the other, a sack against them.",
                    new KwDockMade(KwDockGoods.Crates, (V(-0.53f, 0f, -0.3f), V(0.23f, 0.46f, 0.3f)), (V(-0.46f, 0.46f, -0.26f), V(0.08f, 0.8f, 0.24f))), null, ("Wood", 8), ("LeatherScraps", 1)),
                new KwDecorFit(-0.56f, 0.62f, -0.4f, 0.4f, 0.82f, Ground | Deck | Shore) { Spacing = 0.4f, Rest = Loose, Lean = 7f, Sink = 0.07f }),
            Woodless(With(Made("fishbasket", "Fish basket", "A wicker basket heaped with the morning's fish.",
                    new KwDockMade(KwDockGoods.FishBasket, (V(-0.3f, 0f, -0.3f), V(0.3f, 0.38f, 0.3f))) { Solid = false }, null, ("Wood", 3), ("Resin", 1)),
                new KwDecorFit(0.72f, 0.72f, 0.42f, Ground | Deck | Shore) { Spacing = 0.3f, Rest = Loose, Lean = 14f, Sink = 0.06f })),
            With(Made("plankpile", "Plank pile", "Sawn planks piled on sticks to keep them dry.",
                    new KwDockMade(KwDockGoods.Planks, (V(-1.05f, 0f, -0.4f), V(1.05f, 0.3f, 0.4f))), null, ("Wood", 10)),
                new KwDecorFit(-1.2f, 1.2f, -0.42f, 0.56f, 0.32f, Ground | Deck) { Spacing = 0.5f, Rest = Loose, Lean = 9f, Sink = 0.07f }),
            Woodless(With(Made("sacks", "Sacks", "Three full sacks, tied and dumped together.",
                    new KwDockMade(KwDockGoods.Sacks, (V(-0.5f, 0f, -0.35f), V(0.48f, 0.55f, 0.38f))) { Solid = false }, null, ("LeatherScraps", 4), ("Wood", 1)),
                new KwDecorFit(-0.56f, 0.5f, -0.38f, 0.44f, 0.65f, Ground | Deck | Shore) { Spacing = 0.4f, Rest = Loose, Sink = 0.07f })),
            With(Made("handcart", "Handcart", "A two-wheeled handcart propped level, a keg, rope and planks on it. It stays where it is built.",
                    new KwDockMade(KwDockCart.Handcart, (V(-0.45f, 0.45f, -0.8f), V(0.45f, 0.82f, 0.72f)), (V(-0.6f, 0f, -0.55f), V(0.6f, 0.45f, 0.31f)), (V(-0.4f, 0.5f, 0.72f), V(0.4f, 0.6f, 1.4f))),
                    null, ("Wood", 14), ("Bronze", 1), ("LeatherScraps", 2)),
                new KwDecorFit(-0.63f, 0.63f, -0.82f, 1.44f, 1.15f, Ground | Deck) { Spacing = 0.8f, Rest = Loose, Lean = 6f, Sink = 0.07f }),
            With(Made("chopblock", "Chopping block", "A chopping block, the axe left in it, split billets round its foot.",
                    new KwDockMade(KwDockGoods.Chopping, (V(-0.38f, 0f, -0.32f), V(0.14f, 0.44f, 0.2f))), null, ("Wood", 4), ("Stone", 1)),
                new KwDecorFit(-0.45f, 0.53f, -0.4f, 0.48f, 0.8f, Ground) { Spacing = 0.4f, Rest = Loose, Lean = 9f, Sink = 0.06f }),
        };
    }
}
