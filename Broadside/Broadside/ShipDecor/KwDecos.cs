using System;
using System.Collections.Generic;
using System.Linq;
using BundlePrefabs;
using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The ship decorations (<c>ShipDecor/SHIPDECOR.md</c>; the user, 2026-12-25: "I want to have players have the ability to
    /// decorate ships well"): lanterns, the cabin's furniture, the galley stove and what stands about a deck, each made in
    /// code (<see cref="KwDecoModel"/>) on a copy of a game piece whose placement, health and sounds it keeps, built with the
    /// hammer at a workbench, aboard a launched ship, which it then rides (<see cref="KwShipRiderRules"/>), and on land. Each
    /// goes where it belongs and squares itself to it (<see cref="KwDecoSnap"/>). Made once when the network scene first
    /// wakes, after everything else of Broadside's, on every peer (a dedicated server makes no meshes), registered every time
    /// it wakes; then the hammer is refreshed (<see cref="KwDecoHammer"/>). One that fails is left out alone, logged.
    /// </summary>
    public static class KwDecos
    {
        /// <summary>Raise it with any change to a decoration's look, so the icons kept from an earlier launch are rendered again.</summary>
        private const string Stamp = "shipdecor-1";

        private const string Workbench = "piece_workbench";
        private static readonly List<GameObject> built = new List<GameObject>();
        private static readonly Dictionary<string, KwDecoDef> byPrefab = new Dictionary<string, KwDecoDef>();
        private static bool made;

        /// <summary>Every decoration in the hammer's order: the lights, the cabin's, the galley's and the deck's.</summary>
        public static readonly KwDecoDef[] Defs = KwDecoLights.Defs().Concat(KwDecoCabin.Defs()).Concat(KwDecoDeck.Defs()).ToArray();

        /// <summary>The decoration pieces, once made.</summary>
        public static IReadOnlyList<GameObject> All => built;

        /// <summary>A decoration by its prefab's name; null for any other piece.</summary>
        public static KwDecoDef? Find(string prefab) => byPrefab.TryGetValue(prefab, out KwDecoDef def) ? def : null;

        /// <summary>Once, from the plugin, last of the pieces.</summary>
        public static void Install(Harmony harmony) =>
            NetPrefabs.OnSceneAwake(harmony, scene => Guard.Run("Broadside ship decorations", () => Build(scene)));

        private static void Build(ZNetScene scene)
        {
            if (!made)
            {
                made = true;
                Create(scene);
            }
            foreach (GameObject prefab in built)
                NetPrefabs.Register(scene, prefab);
            KwHammer.Refresh();
        }

        private static void Create(ZNetScene scene)
        {
            CraftingStation? bench = scene.GetPrefab(Workbench)?.GetComponent<CraftingStation>();
            foreach (KwDecoDef def in Defs)
            {
                GameObject? piece = Attempt(scene, def, bench);
                if (piece == null)
                    continue;
                built.Add(piece);
                byPrefab[def.Prefab] = def;
            }
            Log.Info($"Broadside: {built.Count} of {Defs.Length} ship decorations built ({KwIcons.RenderAll(built, Stamp)} icons rendered).");
        }

        // One decoration; null (logged) when it could not be made, so the others still are.
        private static GameObject? Attempt(ZNetScene scene, KwDecoDef def, CraftingStation? bench)
        {
            try
            {
                return Make(scene, def, bench);
            }
            catch (Exception e)
            {
                Log.Warn($"Broadside: {def.Prefab} could not be made and is left out: {e}");
                return null;
            }
        }

        private static GameObject? Make(ZNetScene scene, KwDecoDef def, CraftingStation? bench)
        {
            GameObject? source = scene.GetPrefab(def.Base);
            if (source == null || source.GetComponent<Piece>() == null || source.GetComponent<WearNTear>() == null)
            {
                Log.Warn($"Broadside: the game's {def.Base} was not found; no {def.Label}.");
                return null;
            }
            GameObject copy = PrefabBench.Copy(source, def.Prefab);
            Configure(copy.GetComponent<Piece>(), def, bench);
            KwDecoModel.Wear(copy, def);
            KwFarLook.Fit(copy);
            return copy;
        }

        // In Broadside's build menu entry (Transportation's flag) and the game's own filters, at a workbench; placed by its
        // snapping, so none of the game's own surface rules.
        private static void Configure(Piece piece, KwDecoDef def, CraftingStation? bench)
        {
            (piece.m_name, piece.m_description) = (def.Label, def.Description);
            (piece.m_category, piece.m_usage) = (Piece.PieceCategory.Misc, Piece.UsageTagFlags.Transport | def.Usage);
            (piece.m_enabled, piece.m_canRotate) = (true, true);
            (piece.m_comfort, piece.m_comfortGroup, piece.m_comfortObject) = (def.Comfort, def.Group, null);
            (piece.m_noClipping, piece.m_notOnTiltingSurface, piece.m_notOnFloor, piece.m_inCeilingOnly) = (false, false, false, false);
            (piece.m_noInWater, piece.m_notOnWood, piece.m_groundPiece, piece.m_groundOnly) = (false, false, false, false);
            piece.m_extraPlacementDistance = 1;
            if (bench != null)
                piece.m_craftingStation = bench;
            // its recipe is set with the hammer (KwDecoHammer), once the item database is up
            piece.m_resources = new Piece.Requirement[0];
        }
    }

    /// <summary>
    /// The ship decorations in the hammer's Misc tab after Broadside's other pieces (<see cref="KwHammer"/>) and in its build
    /// menu entry (<see cref="KwBuildMenu"/>), each at its recipe, given back when it is removed (an item the game lacks left
    /// out, with a warning). Idempotent.
    /// </summary>
    public static class KwDecoHammer
    {
        public static void Add(ObjectDB database, List<GameObject> pieces)
        {
            foreach (GameObject prefab in KwDecos.All)
            {
                KwDecoDef? def = KwDecos.Find(prefab.name);
                if (def != null)
                    prefab.GetComponent<Piece>().m_resources = Cost(database, def);
                if (!pieces.Contains(prefab))
                    pieces.Add(prefab);
            }
        }

        private static Piece.Requirement[] Cost(ObjectDB database, KwDecoDef def)
        {
            List<Piece.Requirement> cost = new List<Piece.Requirement>();
            foreach ((string item, int amount) in def.Cost)
            {
                ItemDrop? drop = database.GetItemPrefab(item)?.GetComponent<ItemDrop>();
                if (drop != null)
                    cost.Add(new Piece.Requirement { m_resItem = drop, m_amount = amount, m_recover = true });
                else
                    Log.Warn($"Broadside: {def.Prefab} costs {item}, which the game does not have; left out.");
            }
            return cost.ToArray();
        }
    }
}
