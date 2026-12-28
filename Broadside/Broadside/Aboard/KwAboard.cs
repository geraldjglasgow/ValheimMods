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
    /// The working fittings built aboard a launched ship (<c>Aboard/ABOARD.md</c>; the user, 2026-12-25: "do all of the
    /// decoration things", from a list of ideas: crew oars, a ram, a tow cleat ...): hammer pieces at a workbench, built only
    /// on a launched ship, which they ride (<see cref="KwShipRider"/>), at their own recipe. Each is a copy of the game's
    /// wood floor (its Piece, WearNTear and network view), stripped, wearing parts made in code from the game's own
    /// materials (<see cref="KwAboardDef"/>). Made once when the network scene first wakes, after the net winch, on every
    /// peer (a dedicated server too), registered every time it wakes; then the hammer is refreshed.
    /// </summary>
    public static class KwAboard
    {
        public const string Prefix = "BS_aboard_";
        private const string Source = "wood_floor";
        private static readonly List<GameObject> built = new List<GameObject>();
        private static List<KwAboardDef>? defs;

        /// <summary>The fittings' prefabs, once made.</summary>
        public static IReadOnlyList<GameObject> All => built;

        /// <summary>Every fitting, in the hammer's order.</summary>
        public static IReadOnlyList<KwAboardDef> Defs => defs ??= Find();

        /// <summary>A fitting by its prefab's name; null for any other piece.</summary>
        public static KwAboardDef? Of(string prefab)
        {
            if (!prefab.StartsWith(Prefix, StringComparison.Ordinal))
                return null;
            foreach (KwAboardDef def in Defs)
            {
                if (def.Prefab == prefab)
                    return def;
            }
            return null;
        }

        /// <summary>Once, from the plugin, after the pieces that give the others their wood and rope.</summary>
        public static void Install(Harmony harmony) =>
            NetPrefabs.OnSceneAwake(harmony, scene => Guard.Run("Broadside fittings aboard", () => Build(scene)));

        private static List<KwAboardDef> Find() => typeof(KwAboard).Assembly.GetTypes()
            .Where(t => typeof(IKwAboardSet).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .Select(t => (IKwAboardSet)Activator.CreateInstance(t)).OrderBy(s => s.Order).SelectMany(s => s.Pieces()).ToList();

        private static void Build(ZNetScene scene)
        {
            if (built.Count == 0)
                Create(scene);
            foreach (GameObject prefab in built)
                NetPrefabs.Register(scene, prefab);
            KwHammer.Refresh();
        }

        private static void Create(ZNetScene scene)
        {
            GameObject? floor = scene.GetPrefab(Source);
            if (floor == null || floor.GetComponent<Piece>() == null)
            {
                Log.Warn($"Broadside: the game's {Source} was not found; no fittings aboard.");
                return;
            }
            foreach (KwAboardDef def in Defs)
                built.Add(Make(floor, def));
            Log.Info($"Broadside: {built.Count} fittings built aboard ships ({KwIcons.RenderAll(built)} hammer icons rendered).");
        }

        private static GameObject Make(GameObject floor, KwAboardDef def)
        {
            GameObject copy = PrefabBench.Copy(floor, def.Prefab);
            KwPrefabs.Strip(copy);
            GameObject model = new GameObject("model") { layer = copy.layer };
            model.transform.SetParent(copy.transform, false);
            KwPrefabs.Anchor(model);
            Configure(copy, def, model);
            def.Build(copy, model);
            return copy;
        }

        private static void Configure(GameObject copy, KwAboardDef def, GameObject model)
        {
            Piece piece = copy.GetComponent<Piece>();
            (piece.m_name, piece.m_description) = (def.Label, def.Description);
            (piece.m_category, piece.m_enabled, piece.m_noClipping) = (Piece.PieceCategory.Misc, true, false);
            // the build menu's Transportation filter, as Broadside's pieces and the game's own ships carry
            piece.m_usage = Piece.UsageTagFlags.Transport;
            WearNTear wear = copy.GetComponent<WearNTear>();
            if (wear == null)
                return;
            (wear.m_noSupportWear, wear.m_noRoofWear, wear.m_supports, wear.m_health) = (false, false, false, def.Health);
            wear.m_new = wear.m_worn = wear.m_broken = model;
            (wear.m_wet, wear.m_fragmentRoots) = (null, null);
        }
    }

    /// <summary>
    /// The fittings built aboard in the hammer's Misc tab after the net winch (<see cref="KwHammer"/> adds them, so the
    /// saved ships still come last), each costing its recipe, given back when removed (an item the game lacks left out,
    /// with a warning), at the wood floor's station: a workbench in range. Idempotent.
    /// </summary>
    public static class KwAboardHammer
    {
        public static void Add(ObjectDB database, List<GameObject> pieces)
        {
            foreach (GameObject prefab in KwAboard.All)
            {
                KwAboardDef? def = KwAboard.Of(prefab.name);
                if (def != null)
                    prefab.GetComponent<Piece>().m_resources = Cost(database, def);
                if (!pieces.Contains(prefab))
                    pieces.Add(prefab);
            }
        }

        private static Piece.Requirement[] Cost(ObjectDB database, KwAboardDef def)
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
