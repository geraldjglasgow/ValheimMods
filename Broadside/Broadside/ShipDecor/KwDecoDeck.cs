using System.Collections.Generic;

namespace Broadside
{
    /// <summary>What stands on deck, and the galley stove (plain data).</summary>
    public static class KwDecoDeck
    {
        public static IEnumerable<KwDecoDef> Defs()
        {
            yield return new KwDecoDef("stove", "Galley stove", "An iron stove in a box of bricks, safe on a wooden deck. Feed it wood, hang meat or fish over it: it cooks what an iron cooking station cooks, and warms the galley.",
                KwDecoMount.Floor, KwDecoStoveShapes.Stove, ("Iron", 6), ("Stone", 12), ("Wood", 4), ("Copper", 1))
            {
                Base = KwDecoGalley.Source, Fit = KwDecoGalley.Fit, Usage = Piece.UsageTagFlags.Crafting | Piece.UsageTagFlags.Decor,
            };
            yield return new KwDecoDef("awning", "Awning", "Canvas on four poles, for shade and against the rain.", KwDecoMount.Floor, KwDecoShipShapes.Awning, ("FineWood", 6), ("DeerHide", 6), ("LeatherScraps", 6));
            yield return KwDecoCabin.Seat(new KwDecoDef("deckbench", "Deck bench", "A locker with a back to it and room for two.", KwDecoMount.Floor, KwDecoShipShapes.DeckBench, ("FineWood", 8), ("LeatherScraps", 2)), 1);
            yield return new KwDecoDef("binnacle", "Binnacle", "The ship's compass, to stand before the wheel: its red point keeps to the north.", KwDecoMount.Floor, KwDecoShipShapes.Binnacle, ("FineWood", 6), ("Bronze", 3), ("Crystal", 1)) { Fit = (piece, model) => piece.AddComponent<KwDecoCompass>() };
            yield return new KwDecoDef("shipbell", "Ship's bell", "A bronze bell under a little roof. Pull the rope: everyone near hears it.", KwDecoMount.Floor, KwDecoShipShapes.Bell, ("FineWood", 6), ("Bronze", 4), ("LeatherScraps", 1)) { Fit = KwDecoBell.Fit };
            yield return new KwDecoDef("waterbutt", "Water butt", "A cask of fresh water, its ladle over the rim.", KwDecoMount.Floor, KwDecoDeckShapes.Butt, ("FineWood", 6), ("Iron", 1));
            yield return new KwDecoDef("barrels", "Lashed barrels", "Three casks lashed together so they stay where they are.", KwDecoMount.Floor, KwDecoDeckShapes.Barrels, ("FineWood", 10), ("Iron", 2), ("LeatherScraps", 2));
            yield return new KwDecoDef("hawser", "Coiled hawser", "A heavy rope coiled down on the deck.", KwDecoMount.Floor, KwDecoDeckShapes.Hawser, ("LeatherScraps", 8));
            yield return new KwDecoDef("bucket", "Bucket and mop", "For the deck, and whoever last annoyed the captain.", KwDecoMount.Floor, KwDecoDeckShapes.Bucket, ("Wood", 4), ("LeatherScraps", 2));
            yield return new KwDecoDef("fishbasket", "Fish basket", "A wicker basket heaped with the morning's catch.", KwDecoMount.Floor, KwDecoDeckShapes.Fish, ("Wood", 4), ("LeatherScraps", 2));
            yield return new KwDecoDef("pinrack", "Belaying pin rack", "Six turned pins in a board along the rail, lines made fast to three.", KwDecoMount.Rail, KwDecoDeckShapes.Pins, ("FineWood", 4), ("LeatherScraps", 3));
            yield return new KwDecoDef("fender", "Rope fender", "A fat rope fender to hang over the ship's side.", KwDecoMount.Side, KwDecoDeckShapes.Fender, ("LeatherScraps", 5), ("Bronze", 1));
        }
    }
}
