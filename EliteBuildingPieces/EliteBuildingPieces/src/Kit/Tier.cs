using System.Collections.Generic;
using System.Linq;

namespace EliteBuildingPieces.Kit
{
    /// <summary>What a piece is built of: the hammer's key switches a piece between the materials of its own stuff.</summary>
    public enum Stuff
    {
        Timber,
        Masonry,
        Metal,
    }

    /// <summary>
    /// One building material of the game as a tier: every basic shape is made once for each. It says what the tier costs,
    /// where it is worked, how strong it is and what it holds like (the game's own pieces of that material, so a wall is
    /// never stronger than the beam it hangs on), which game piece lends its damage rules and sounds, and its usual metal.
    /// How it looks is in <see cref="Timber"/> and in the masonry's blocks.
    /// </summary>
    public sealed class Tier
    {
        private Tier(string key, Stuff stuff, string item, float units, float health, WearNTear.MaterialType holds, string traits, Metal metal)
        {
            (Key, Stuff, Item, Units, Health, Holds, Traits, Metal) = (key, stuff, item, units, health, holds, traits, metal);
        }

        /// <summary>Its part of a prefab name (a save key).</summary>
        public string Key { get; }
        public Stuff Stuff { get; }
        public string Item { get; }

        /// <summary>How many of its item one unit costs: a unit is what 1 wood is in the plain wood pieces, or 1 stone in the stone ones.</summary>
        public float Units { get; }
        public float Health { get; }
        public WearNTear.MaterialType Holds { get; }

        /// <summary>The game piece whose damage rules, weathering and sounds its pieces take.</summary>
        public string Traits { get; }

        /// <summary>What its hinges, bands and nails are made of.</summary>
        public Metal Metal { get; }

        public string Station { get; private set; } = PieceDef.Workbench;
        public Piece.PieceCategory Category { get; private set; } = Piece.PieceCategory.BuildingWorkbench;

        /// <summary>A second item every piece of it takes one of (darkwood's tar); null for none.</summary>
        public string Extra { get; private set; }

        /// <summary>The key of its name's word.</summary>
        public string Word => "ebp_tier_" + Key.ToLowerInvariant();

        public static readonly Tier Wood = new Tier("Wood", Stuff.Timber, "Wood", 1f, 400f, WearNTear.MaterialType.Wood, "woodwall", Metal.Bronze);
        public static readonly Tier Finewood = new Tier("Finewood", Stuff.Timber, "FineWood", 1f, 450f, WearNTear.MaterialType.Wood, "woodwall", Metal.Bronze);
        public static readonly Tier CoreWood = new Tier("CoreWood", Stuff.Timber, "RoundLog", 1f, 500f, WearNTear.MaterialType.HardWood, "wood_wall_log", Metal.Bronze);
        public static readonly Tier Darkwood = new Tier("Darkwood", Stuff.Timber, "Wood", 1f, 400f, WearNTear.MaterialType.Wood, "darkwood_beam", Metal.Iron) { Extra = "Tar" };
        public static readonly Tier Yggdrasil = new Tier("Yggdrasil", Stuff.Timber, "YggdrasilWood", 1f, 800f, WearNTear.MaterialType.HardWood, "piece_dvergr_spiralstair", Metal.Copper)
        {
            Station = PieceDef.BlackForge,
        };
        public static readonly Tier Ashwood = new Tier("Ashwood", Stuff.Timber, "Blackwood", 1f, 400f, WearNTear.MaterialType.Wood, "ashwood_wall_2x2", Metal.Flametal);
        public static readonly Tier Timberwood = new Tier("Timberwood", Stuff.Timber, "Frostwood", 2f, 800f, WearNTear.MaterialType.Timberwood, "stave_wall_2x2", Metal.Bloodgold)
        {
            Category = Piece.PieceCategory.DeepNorth,
        };

        public static readonly Tier Stone = Masonry("Stone", "Stone", 1500f, WearNTear.MaterialType.Stone, "stone_wall_2x1", Metal.Iron);
        public static readonly Tier Marble = Masonry("Marble", "BlackMarble", 1500f, WearNTear.MaterialType.Marble, "blackmarble_2x1x1", Metal.BlackMetal);
        public static readonly Tier Grausten = Masonry("Grausten", "Grausten", 2000f, WearNTear.MaterialType.Ashstone, "Piece_grausten_wall_2x2", Metal.Flametal);

        /// <summary>The woods, and the stones, each from the first the player finds to the last.</summary>
        public static readonly Tier[] Woods = { Wood, Finewood, CoreWood, Darkwood, Yggdrasil, Ashwood, Timberwood };
        public static readonly Tier[] Stones = { Stone, Marble, Grausten };

        private static Tier Masonry(string key, string item, float health, WearNTear.MaterialType holds, string traits, Metal metal) =>
            new Tier(key, Stuff.Masonry, item, 1f, health, holds, traits, metal)
            {
                Station = PieceDef.Stonecutter, Category = Piece.PieceCategory.BuildingStonecutter,
            };

        /// <summary>What so many units cost, and any other items beside them (nails, crystal).</summary>
        public (string Item, int Amount)[] Cost(int units, params (string Item, int Amount)[] more)
        {
            List<(string, int)> cost = new List<(string, int)> { (Item, UnityEngine.Mathf.Max(1, UnityEngine.Mathf.RoundToInt(units * Units))) };
            if (Extra != null)
                cost.Add((Extra, 1));
            return cost.Concat(more.Where(m => m.Amount > 0)).ToArray();
        }

        /// <summary>Every tier of a list but those the game, or an earlier set of ours, already has the shape in.</summary>
        public static IEnumerable<Tier> But(IEnumerable<Tier> tiers, params Tier[] have) => tiers.Where(t => !have.Contains(t));
    }
}