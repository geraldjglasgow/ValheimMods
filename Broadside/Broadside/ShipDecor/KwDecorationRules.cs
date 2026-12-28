using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>What a hammer piece is, read once from its prefab: its build menu flags and tab, and what it does (<see cref="KwDecorationRules"/>).</summary>
    public struct KwPieceFacts
    {
        public Piece.UsageTagFlags Usage;
        public Piece.PieceCategory Tab;

        /// <summary>It gives comfort.</summary>
        public bool Comfort;

        /// <summary>It is something the game's build menu may have no flag for but that is plainly furniture: sat on, holds or shows a thing, is written on, burns.</summary>
        public bool Furnishes;

        /// <summary>It works: a crafting station or its extension, a smelter, fermenter, cooking station, hive, portal, ward, shield, trap, turret, door or bed.</summary>
        public bool Works;

        /// <summary>It holds things.</summary>
        public bool Holds;
    }

    /// <summary>
    /// Which pieces are decorations, that may be built on a launched ship and sail with it (<see cref="KwShipRiderRules"/>,
    /// AllowDecorationsOnShips): the game's and other mods' furniture, rugs, banners, lights, signs, item and armour stands,
    /// pots, chairs, tables and carvings. Told by the build menu's own flags on the piece (Furniture, Lighting or Decoration,
    /// and none of a building's, a station's, a gate's or a defence's), by its tab and what it is when it carries no flags (an
    /// older mod's piece), and by what it does: nothing that works (a station, a smelter, a portal, a ward, a door, a bed) is
    /// one, nor a chest, for which there are the storage crates. Never by name, but for Broadside's own dockside
    /// decorations, those that would stand on a ship. Plain data, checked offline against every piece in the game's hammer.
    /// </summary>
    public static class KwDecorationRules
    {
        private const Piece.UsageTagFlags Wanted = Piece.UsageTagFlags.Furniture | Piece.UsageTagFlags.Lighting | Piece.UsageTagFlags.Decor;

        private const Piece.UsageTagFlags Unwanted = Piece.UsageTagFlags.Crafting | Piece.UsageTagFlags.Floor | Piece.UsageTagFlags.Wall | Piece.UsageTagFlags.Roof |
            Piece.UsageTagFlags.Architecture | Piece.UsageTagFlags.Stairs | Piece.UsageTagFlags.Doors | Piece.UsageTagFlags.Defense | Piece.UsageTagFlags.Transport;

        // Broadside's dockside decorations that belong aboard as well, by id (a wood tier's copy adds _core or _fine).
        private static readonly string[] Dockside =
        {
            "anchor", "oarrack", "shieldrack", "creels", "toolwall", "ropecoils", "ropespool", "sailbolts", "nailbarrels", "ironanchor", "fenders", "hangnet", "lanternpole", "bell", "noticeboard",
            "nailbarrels2", "nailbarrels3", "creels2", "creels3", "ropecoils2", "barrel", "bucket", "cratestack", "fishbasket", "plankpile", "sacks", "chopblock",
        };

        private static readonly Dictionary<string, bool> known = new Dictionary<string, bool>();

        /// <summary>Whether a piece (its prefab or its ghost) is a decoration; read once a prefab.</summary>
        public static bool Decoration(Piece piece)
        {
            string prefab = Utils.GetPrefabName(piece.gameObject);
            if (!known.TryGetValue(prefab, out bool decoration))
                known[prefab] = decoration = prefab.StartsWith(KwDockside.Prefix, StringComparison.Ordinal) ? Aboard(prefab) : Decoration(Read(piece));
            return decoration;
        }

        /// <summary>The rule as plain data.</summary>
        public static bool Decoration(KwPieceFacts piece)
        {
            if (piece.Works || (piece.Usage & Unwanted) != 0)
                return false;
            bool decor = (piece.Usage & Piece.UsageTagFlags.Decor) != 0;
            if (piece.Holds && !decor)
                return false;
            if ((piece.Usage & Wanted) != 0)
                return true;
            // no flags at all: an older mod's piece, told by its tab and by what it is
            return piece.Usage == 0 && !Built(piece.Tab) && (piece.Tab == Piece.PieceCategory.Furniture || piece.Comfort || piece.Furnishes);
        }

        private static bool Built(Piece.PieceCategory tab) =>
            tab is Piece.PieceCategory.Crafting or Piece.PieceCategory.BuildingWorkbench or Piece.PieceCategory.BuildingStonecutter;

        /// <summary>Whether a dockside decoration belongs aboard too.</summary>
        public static bool Aboard(string prefab)
        {
            string id = prefab.Substring(KwDockside.Prefix.Length);
            foreach (string wood in new[] { "_core", "_fine" })
                id = id.EndsWith(wood, StringComparison.Ordinal) ? id.Substring(0, id.Length - wood.Length) : id;
            return Array.IndexOf(Dockside, id) >= 0;
        }

        private static KwPieceFacts Read(Piece piece) => new KwPieceFacts
        {
            Usage = piece.m_usage, Tab = piece.m_category, Comfort = piece.m_comfort > 0, Holds = Has<Container>(piece), Works = Works(piece),
            Furnishes = Has<Chair>(piece) || Has<ItemStand>(piece) || Has<ArmorStand>(piece) || Has<Sign>(piece) || Has<Fireplace>(piece),
        };

        private static bool Works(Piece piece) =>
            Has<CraftingStation>(piece) || Has<StationExtension>(piece) || Has<Smelter>(piece) || Has<Fermenter>(piece) || Has<CookingStation>(piece) ||
            Has<Beehive>(piece) || Has<SapCollector>(piece) || Has<Incinerator>(piece) || Has<Windmill>(piece) || Has<TeleportWorld>(piece) || Has<PrivateArea>(piece) ||
            Has<ShieldGenerator>(piece) || Has<Trap>(piece) || Has<Turret>(piece) || Has<Door>(piece) || Has<Bed>(piece) || Has<Plant>(piece);

        private static bool Has<T>(Piece piece) where T : Component => piece.GetComponentInChildren<T>(true) != null;
    }
}
