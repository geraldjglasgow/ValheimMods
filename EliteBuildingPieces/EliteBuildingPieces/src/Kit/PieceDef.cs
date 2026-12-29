using System;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// One new piece as plain data: its prefab name (a save key: never renamed), the game piece it copies (which gives
    /// the networked parts, sounds, damage rules and anything it does), its words, cost, station and place in the
    /// hammer, how it holds, and the shape it wears (<see cref="Build"/>). What the copy must do beyond the game piece is
    /// added by <see cref="Dress"/>. Made into a prefab by <see cref="PiecePrefabs"/>.
    /// </summary>
    public sealed class PieceDef
    {
        public const string Workbench = "piece_workbench", Stonecutter = "piece_stonecutter", Forge = "forge", BlackForge = "blackforge";

        /// <summary>
        /// A piece by its prefab name (<c>EBP_...</c>), the game piece it copies, its word key (the name; the
        /// description is the key + <c>_desc</c>) and the shape it wears.
        /// </summary>
        public PieceDef(string prefab, string source, string word, Action<Shape> build)
        {
            (Prefab, Source, Word, Build) = (prefab, source, word, build);
        }

        public string Prefab { get; }
        public string Source { get; }
        public string Word { get; }

        /// <summary>Fills in the piece's shape. Plain arithmetic only: it also runs outside the game, in the preview.</summary>
        public Action<Shape> Build { get; }

        /// <summary>What it costs: item prefab names and amounts, all given back when it is taken down.</summary>
        public (string Item, int Amount)[] Cost { get; set; } = Array.Empty<(string, int)>();

        /// <summary>The station it needs nearby (its prefab name); null for the game piece's own.</summary>
        public string Station { get; set; } = Workbench;

        /// <summary>The hammer's tab and the build menu's filters; the game piece's own where unset.</summary>
        public Piece.PieceCategory? Category { get; set; }
        public Piece.UsageTagFlags? Usage { get; set; }

        /// <summary>The hammer entry it stands after (a game piece or one of ours); null: after the piece before it in its set.</summary>
        public string After { get; set; }

        /// <summary>Its health and what it holds like; the game piece's own where unset.</summary>
        public float? Health { get; set; }
        public WearNTear.MaterialType? Holds { get; set; }

        /// <summary>
        /// The game piece whose damage rules, weathering and sounds it takes (its material's), where the piece it copies is
        /// of another stuff; null keeps the copied piece's own.
        /// </summary>
        public string Traits { get; set; }

        /// <summary>
        /// The shape it is one material of ("wall_2x2"; the same word for every material): the hammer shows one entry for
        /// all of them and a key switches it (<see cref="Families"/>). Null: an entry of its own.
        /// </summary>
        public string Family { get; set; }

        /// <summary>What it is made of, for the switch: its stuff, and its place among that stuff's materials.</summary>
        public Stuff Stuff { get; set; }
        public int Rank { get; set; }

        /// <summary>The key of its material's name word, put before its shape's name ("Finewood" + "wall"); null for a name of its own.</summary>
        public string Of { get; set; }

        /// <summary>Comfort and its group (one of a group counts); 0 for none.</summary>
        public int Comfort { get; set; }
        public Piece.ComfortGroup ComfortGroup { get; set; }

        /// <summary>The game piece's children to keep (their names): its flame, its light, the point an item hangs on.</summary>
        public string[] Keep { get; set; } = Array.Empty<string>();

        /// <summary>Its hammer icon shows it from behind (+z): a roof or a stair, seen from below at its front.</summary>
        public bool IconFromBehind { get; set; }

        /// <summary>What the copy gets beyond that (its own components, a Door's name): once, on the prefab, on every peer.</summary>
        public Action<GameObject> Dress { get; set; }

        /// <summary>The prefab; null until the scene first woke, or when the game piece is missing.</summary>
        public GameObject Built { get; set; }

        /// <summary>A number for how it looks (<see cref="PieceStamp"/>), under which its icon is kept between launches.</summary>
        public string Stamp { get; set; }

        /// <summary>Made without a fault. One that was not is still registered, but is not in the hammer.</summary>
        public bool Whole { get; set; }

        public string NameToken => Of == null ? Lang.Token(Word) : Lang.Token(Of) + " " + Lang.Token(Word);
        public string DescriptionToken => Lang.Token(Word + "_desc");

        /// <summary>The piece's shape, the same every time and on every peer.</summary>
        public Shape Shaped()
        {
            Shape shape = Shape.For(Prefab);
            Build(shape);
            return shape;
        }
    }
}
