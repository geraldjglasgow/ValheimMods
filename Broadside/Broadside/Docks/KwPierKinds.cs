using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The dock materials, in the order the wheel steps through them: wood, core wood and fine wood (Meadows and Black Forest),
    /// then one for each later biome (2026-12-25, the user's words: "allow building materials ... to be built from any Biome, so
    /// essentially through every stage of the game, so things just get more powerful as you go on"). The Mountains and the
    /// Plains have no wood of their own, so theirs is fine wood shod in silver, and fine wood tarred and bound in black metal.
    /// Their ids are saved (prefab names, lantern posts, decorations): never change one, add new ones at the end.
    /// </summary>
    public static class KwPierKinds
    {
        public static readonly KwPierKind Wood = new KwPierKind("wood", "Wood", "Wood", 1000f, false);

        public static readonly KwPierKind CoreWood = new KwPierKind("corewood", "Core wood", "RoundLog", 1500f, true)
        {
            Board = 0.3f, Gap = 0.015f, Thick = 0.08f, BoardRun = 2f, Joist = new Vector2(0.2f, 0.2f), Cap = new Vector2(0.24f, 0.24f),
            Curb = new Vector2(0.16f, 0.16f), Post = 0.3f, LanternHalf = 0.15f,
        };

        public static readonly KwPierKind FineWood = new KwPierKind("finewood", "Fine wood", "FineWood", 1200f, false)
        {
            Board = 0.18f, Gap = 0.006f, Thick = 0.05f, BoardRun = 2f, Joist = new Vector2(0.1f, 0.16f), Cap = new Vector2(0.14f, 0.16f),
            Curb = new Vector2(0.1f, 0.09f), Post = 0.2f,
        };

        /// <summary>The Swamp's: slabs with their bark on, on root-wound trunks, held with iron.</summary>
        public static readonly KwPierKind ElderBark = new KwPierKind("elderbark", "Ancient bark", "ElderBark", 1800f, false)
        {
            Wear = WearNTear.MaterialType.HardWood, Style = new KwPierBark(), LanternHalf = 0.15f,
            Board = 0.32f, Gap = 0.022f, Thick = 0.08f, BoardRun = 3f, Joist = new Vector2(0.2f, 0.2f), Cap = new Vector2(0.26f, 0.26f),
            Curb = new Vector2(0.18f, 0.17f), Post = 0.34f,
        };

        /// <summary>The Mountains': planed boards behind a rim, every end and corner shod in silver.</summary>
        public static readonly KwPierKind SilverWood = new KwPierKind("silverwood", "Silver-bound", "FineWood", 2200f, false)
        {
            Words = "silver-bound wood", Bound = new[] { ("Silver", 0.1f) }, Wear = WearNTear.MaterialType.HardWood, Style = new KwPierShod(),
            Board = 0.24f, Gap = 0.005f, Thick = 0.06f, BoardRun = 2.4f, Joist = new Vector2(0.12f, 0.16f), Cap = new Vector2(0.18f, 0.2f),
            Curb = new Vector2(0.13f, 0.12f), Post = 0.24f,
        };

        /// <summary>The Plains': tarred boards under black metal runners, a raised rail, crossed braces.</summary>
        public static readonly KwPierKind TarredWood = new KwPierKind("tarredwood", "Tarred", "FineWood", 2700f, false)
        {
            Words = "tarred wood", Bound = new[] { ("Tar", 0.1f), ("BlackMetal", 0.06f) }, Wear = WearNTear.MaterialType.HardWood, Hardy = KwPierHardy.Dry, Style = new KwPierTarred(),
            Board = 0.27f, Gap = 0.01f, Thick = 0.07f, BoardRun = 3.2f, Joist = new Vector2(0.14f, 0.18f), Cap = new Vector2(0.2f, 0.2f),
            Curb = new Vector2(0.16f, 0.2f), Post = 0.26f,
        };

        /// <summary>The Mistlands': boards either side of a middle plank, twisted stems for pilings, two vines for a curb.</summary>
        public static readonly KwPierKind Yggdrasil = new KwPierKind("yggdrasil", "Yggdrasil wood", "YggdrasilWood", 3200f, false)
        {
            Words = "Yggdrasil wood", Wear = WearNTear.MaterialType.HardWood, Hardy = KwPierHardy.Dry, Style = new KwPierRooted(), LanternHalf = 0.15f,
            Board = 0.19f, Gap = 0.007f, Thick = 0.06f, BoardRun = 2.8f, Joist = new Vector2(0.16f, 0.16f), Cap = new Vector2(0.2f, 0.2f),
            Curb = new Vector2(0.17f, 0.17f), Post = 0.3f,
        };

        /// <summary>The Ashlands': charred beams clamped in pairs round heavy posts, flametal along its edge. Fire does nothing to it.</summary>
        public static readonly KwPierKind Ashwood = new KwPierKind("ashwood", "Ashwood", "Blackwood", 3900f, false)
        {
            Wear = WearNTear.MaterialType.HardWood, Hardy = KwPierHardy.Fireproof, Style = new KwPierClamped(),
            Board = 0.29f, Gap = 0.012f, Thick = 0.09f, BoardRun = 3f, Joist = new Vector2(0.16f, 0.2f), Cap = new Vector2(0.24f, 0.24f),
            Curb = new Vector2(0.18f, 0.16f), Post = 0.32f,
        };

        /// <summary>The Deep North's: long planks laid along it in panels, bark-clad pilings, bloodgold fittings.</summary>
        public static readonly KwPierKind Timberwood = new KwPierKind("timberwood", "Timberwood", "Frostwood", 4600f, false)
        {
            Wear = WearNTear.MaterialType.Timberwood, Hardy = KwPierHardy.Winterproof, Style = new KwPierPanelled(), LanternHalf = 0.145f,
            Board = 0.2f, Gap = 0.004f, Thick = 0.07f, BoardRun = 2f, Joist = new Vector2(0.16f, 0.18f), Cap = new Vector2(0.2f, 0.22f),
            Curb = new Vector2(0.14f, 0.15f), Post = 0.29f,
        };

        public static readonly KwPierKind[] All = { Wood, CoreWood, FineWood, ElderBark, SilverWood, TarredWood, Yggdrasil, Ashwood, Timberwood };

        /// <summary>A material by its id; wood for one unknown.</summary>
        public static KwPierKind Of(string? id) => Array.Find(All, k => k.Id == id) ?? Wood;

        /// <summary>A material by its dock prefab's name; null for any other prefab.</summary>
        public static KwPierKind? OfPrefab(string prefab) => Array.Find(All, k => k.Prefab == prefab);

        /// <summary>
        /// The material going with a game floor: ashwood's and timberwood's own, tarred wood for the game's darkwood (which is
        /// tarred), core wood for any other hard wood or a log floor; else wood.
        /// </summary>
        public static KwPierKind OfFloor(string prefab, WearNTear.MaterialType? wear)
        {
            bool Named(string part) => prefab.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0;
            if (wear == WearNTear.MaterialType.Timberwood)
                return Timberwood;
            if (Named("ashwood"))
                return Ashwood;
            if (Named("darkwood"))
                return TarredWood;
            return wear == WearNTear.MaterialType.HardWood || Named("_log") ? CoreWood : Wood;
        }

        /// <summary>The material a number of wheel notches on from this one, round them all.</summary>
        public static KwPierKind Step(KwPierKind kind, int steps)
        {
            int i = Array.IndexOf(All, kind) + steps;
            return All[(i % All.Length + All.Length) % All.Length];
        }
    }
}
