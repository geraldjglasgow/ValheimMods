using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The dockside decorations in the docks' woods (2026-12-25, the user's words: "allow building materials ... to be built
    /// from any Biome, so essentially through every stage of the game"; CLAUDE.md, "Dockside decorations"): which of them have
    /// wood in them, and what each costs in a wood. Plain wood is a decoration's own recipe. In any other all its wood (Wood,
    /// core wood, fine wood) is that wood's, as many, where the first of them stood in the recipe, with what binds it
    /// (<see cref="KwPierKind.Bound"/>) after it, as far as the build menu has room; the rest of the recipe is as it was. The core wood and fine wood copies made
    /// before (<see cref="KwDockTiers"/>) keep their own recipes and stay as they are. The hammock and the trawl net winch come
    /// in the woods the same way (<see cref="Others"/>). Plain data.
    /// </summary>
    public static class KwDockWoods
    {
        // The most items a recipe may have: the game's build panel has six slots and puts the workbench in the one after the
        // last item, so a sixth would leave it none (Hud.SetupPieceInfo reads past its slots and throws, every frame).
        private const int Room = 5;

        private static readonly string[] Timber = { "Wood", "RoundLog", "FineWood" };
        private static readonly Dictionary<(string, string), Piece.Requirement[]> costs = new Dictionary<(string, string), Piece.Requirement[]>();
        private static Dictionary<string, KwDockDef>? byPrefab;

        // No decorations, but made of plank wood as they are.
        private static readonly KwDockDef[] Others =
        {
            KwDockDef.Other(KwHammocks.Prefab, KwHammocks.Label, KwHammockWords.Description, KwHammocks.Cost),
            KwDockDef.Other(KwTrawl.Prefab, KwTrawl.Label, KwTrawl.Description, KwTrawl.Cost),
        };
        private static ObjectDB? priced;

        /// <summary>Every piece that may come in the woods, once made.</summary>
        public static IEnumerable<GameObject> Prefabs()
        {
            foreach (IReadOnlyList<GameObject> made in new[] { KwDockside.All, KwHammocks.All, KwTrawl.All })
            {
                foreach (GameObject prefab in made)
                    yield return prefab;
            }
        }

        /// <summary>A decoration's definition by its prefab's name, or the hammock's or the net winch's; null for any other piece.</summary>
        public static KwDockDef? Def(string prefab)
        {
            if (byPrefab == null)
            {
                byPrefab = new Dictionary<string, KwDockDef>();
                foreach (KwDockDef def in KwDockside.Defs)
                    byPrefab[def.Prefab] = def;
                foreach (KwDockDef def in Others)
                    byPrefab[def.Prefab] = def;
            }
            return byPrefab.TryGetValue(prefab, out KwDockDef found) ? found : null;
        }

        /// <summary>Whether a decoration may be made in any of the woods: one with wood to be seen in it, and not a core or fine wood copy of another.</summary>
        public static bool Has(KwDockDef? def) => def != null && def.Tier == null && !def.OneWood && Array.Exists(def.Cost, c => Array.IndexOf(Timber, c.Item) >= 0);

        /// <summary>A decoration's recipe in a wood.</summary>
        public static List<(string Item, int Amount)> Cost(KwDockDef def, KwPierKind kind)
        {
            if (kind == KwPierKinds.Wood || !Has(def))
                return new List<(string Item, int Amount)>(def.Cost);
            int wood = 0;
            foreach ((string item, int amount) in def.Cost)
                wood += Array.IndexOf(Timber, item) >= 0 ? amount : 0;
            List<(string Item, int Amount)> cost = new List<(string Item, int Amount)>();
            foreach ((string item, int amount) in def.Cost)
            {
                if (Array.IndexOf(Timber, item) < 0)
                {
                    KwBpCost.Add(cost, item, amount);
                    continue;
                }
                if (wood > 0)
                    Add(cost, KwPierCost.Items(kind, wood), Room - Rest(def));
                wood = 0;
            }
            return cost;
        }

        private static void Add(List<(string Item, int Amount)> cost, List<(string Item, int Amount)> items, int most)
        {
            for (int i = 0; i < items.Count && i < most; i++)
                KwBpCost.Add(cost, items[i].Item, items[i].Amount);
        }

        // How many items of a recipe are no wood.
        private static int Rest(KwDockDef def) => Array.FindAll(def.Cost, c => Array.IndexOf(Timber, c.Item) < 0).Length;

        /// <summary>The recipe as the game's requirements, given back when the piece is removed; one array a decoration and wood.</summary>
        public static Piece.Requirement[] Requirements(KwDockDef def, KwPierKind kind)
        {
            if (priced != ObjectDB.instance)
                costs.Clear();
            priced = ObjectDB.instance;
            if (costs.TryGetValue((def.Prefab, kind.Id), out Piece.Requirement[] cost))
                return cost;
            return costs[(def.Prefab, kind.Id)] = KwPierCost.Requirements(Cost(def, kind), true);
        }

        /// <summary>"Mooring post", "Mooring post (ashwood)".</summary>
        public static string Name(KwDockDef def, KwPierKind kind) => kind == KwPierKinds.Wood ? def.Label : $"{def.Label} ({kind.Words})";

        /// <summary>What the hammer says of a decoration in the wood it would be built in, and how to change that.</summary>
        public static string Description(KwDockDef def, KwPierKind kind) => $"{def.Blurb} In {kind.Words}. Alt + wheel: another wood.";
    }
}
