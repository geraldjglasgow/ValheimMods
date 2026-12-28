using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>What a ship decoration goes on (<see cref="KwDecoSnap"/> sets its ghost there); Shift places any of them freely.</summary>
    public enum KwDecoMount
    {
        /// <summary>Stands on a deck, a floor or a table.</summary>
        Floor,

        /// <summary>Stands on a railing's top, square to it.</summary>
        Rail,

        /// <summary>Fixed to a mast or a post, plumb, looking out from it.</summary>
        Mast,

        /// <summary>Fixed to a wall: a cabin's, a hull's inside, a house's.</summary>
        Wall,

        /// <summary>Hangs from what is over it: a deck's or a cabin roof's underside, a ceiling, a square sail's yard.</summary>
        Ceiling,

        /// <summary>Hangs on the outside of a hull (or any wall on land).</summary>
        Side,
    }

    /// <summary>
    /// One ship decoration as plain data (<see cref="KwDecos"/>): its prefab (<c>BS_deco_&lt;id&gt;</c>), name and words, what it
    /// goes on, its shape (<see cref="KwDecoDraft"/>), its recipe (the game's prefab names, given back when it is removed),
    /// the game piece it is a copy of, its comfort and what it does beyond standing there (<see cref="Fit"/>).
    /// </summary>
    public sealed class KwDecoDef
    {
        public const string Prefix = "BS_deco_";

        public KwDecoDef(string id, string label, string blurb, KwDecoMount mount, Action<KwDecoDraft> shape, params (string Item, int Amount)[] cost)
        {
            (Prefab, Label, Blurb) = (Prefix + id, label, blurb);
            (Mount, Shape, Cost) = (mount, shape, cost);
        }

        public string Prefab { get; }
        public string Label { get; }
        public string Blurb { get; }
        public KwDecoMount Mount { get; }
        public Action<KwDecoDraft> Shape { get; }
        public (string Item, int Amount)[] Cost { get; }

        /// <summary>The game piece copied: its table (wood furniture, no component of its own) unless set.</summary>
        public string Base { get; set; } = KwDockside.Table;

        /// <summary>Its comfort and the group only one of which counts; none unless set.</summary>
        public int Comfort { get; set; }
        public Piece.ComfortGroup Group { get; set; }

        /// <summary>The build menu's filters it is found under, besides Broadside's own entry.</summary>
        public Piece.UsageTagFlags Usage { get; set; } = Piece.UsageTagFlags.Decor;

        /// <summary>Whether other pieces may stand on it (a table, a shelf, a desk).</summary>
        public bool Carries { get; set; }

        /// <summary>A wall piece kept level where the wall leans (a shelf on a hull's inside), not lying flat on it.</summary>
        public bool Level { get; set; }

        /// <summary>
        /// Run on the copy (still holding its base's children) and its own model just made, before the base's children go: what
        /// it keeps of its base and adds of its own. Null for a plain decoration.
        /// </summary>
        public Action<GameObject, Transform>? Fit { get; set; }

        /// <summary>Its words in the hammer: what it is, and where it goes.</summary>
        public string Description => $"{Blurb} {KwDecoWords.Goes(Mount)}";
    }
}
