using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Broadside's pieces at the end of the hammer's Misc tab, in build order (<see cref="Steps"/>), every one free
    /// (<see cref="KwPrefabs"/>: design mode); the generated parts the tools make are never in it. Then the ship cannons
    /// the storage crates, the ammunition piles and the hammock, at their own cost (<see cref="KwCannonHammer"/>, <see cref="KwCrateHammer"/>,
    /// <see cref="KwPileHammer"/>, <see cref="KwHammockHammer"/>), and the dockside decorations (<see cref="KwDockHammer"/>). The saved ships come
    /// after them, put in by <see cref="KwBpHammer"/>, each costing what its parts do. Refreshed when the item database
    /// wakes and after the pieces are made, whichever comes last. Idempotent.
    /// </summary>
    [HarmonyPatch(typeof(ObjectDB), nameof(ObjectDB.Awake))]
    public static class KwHammer
    {
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        private static void Postfix() => Refresh();

        public static void Refresh() => Guard.Run("Broadside hammer", Apply);

        private static void Apply()
        {
            ObjectDB database = ObjectDB.instance;
            GameObject? hammer = database != null ? database.GetItemPrefab("Hammer") : null;
            PieceTable? table = hammer != null ? hammer.GetComponent<ItemDrop>()?.m_itemData.m_shared.m_buildPieces : null;
            if (table == null || KwPrefabs.All.Count == 0)
                return;
            List<GameObject> pieces = table.m_pieces;
            Own(pieces);
            Paid(database!, pieces);
            Log.Info($"Broadside: {KwPrefabs.All.Count} pieces, {KwCannonHammer.Offered} of {KwCannonPrefabs.All.Count} cannons, {KwCrates.All.Count} storage crates and {KwPiles.All.Count} ammunition piles in the hammer's Misc tab.");
        }

        // Broadside's own free pieces, in build order; the old post cap pieces stay registered for the caps already built, out of
        // the hammer: the Post cap tool makes caps now.
        private static void Own(List<GameObject> pieces)
        {
            foreach (GameObject prefab in KwPrefabs.All.Where(p => !p.name.StartsWith(KwToolPieces.PartPrefix) && !p.name.StartsWith(KwCaps.Prefix) && !KwRudderTiers.Held(p.name)).OrderBy(p => Order(p.name)).ThenBy(p => p.name))
            {
                if (!pieces.Contains(prefab))
                    pieces.Add(prefab);
            }
        }

        // The pieces at their own cost, in their order.
        private static void Paid(ObjectDB database, List<GameObject> pieces)
        {
            KwCannonHammer.Add(database, pieces);
            KwCrateHammer.Add(database, pieces);
            KwPileHammer.Add(database, pieces);
            KwHammockHammer.Add(database, pieces);
            KwTrawlHammer.Add(database, pieces);
            // then the dockside decorations, at their own cost
            KwDockHammer.Add(database, pieces);
            // then the Auto-decorate tool, placing them
            KwDecorTool.AddTo(pieces);
            // then the Dock tool, building docks at their size's cost
            KwPierHammer.Add(pieces);
            // then the working fittings built aboard a launched ship, at their own cost
            KwAboardHammer.Add(database, pieces);
            // then the ship decorations, at their own cost
            KwDecoHammer.Add(database, pieces);
            // then the flags
            KwFlags.AddTo(database, pieces);
        }

        // The build order: the dock (keel block guide, keel block), the keel tool, the name board, the rib tool, the
        // planking, deck and railing tools, hatches and the ladder tool, the Cabin, Doorway and Window tools, the rudders biome by
        // biome, the captain's wheel, the sail, bowsprit and Post cap tools, the anchor windlass, the blueprint table, then the saved ships.
        private static readonly string[] Steps =
        {
            "KW_dockguide", "KW_keelcradle", "KW_tool_keel", KwNameBoard.Prefab, "KW_tool_rib", "KW_tool_planking", "KW_tool_deck", "KW_tool_rail",
            "KW_hatch_", "KW_tool_ladder", "KW_tool_cabin", "KW_tool_doorway", "KW_tool_window", "KW_rudder_meadows", "KW_rudder_blackforest", "KW_rudder_swamp", "KW_rudder_mountains",
            "KW_rudder_plains", "KW_rudder_mistlands", "KW_rudder_ashlands", "KW_rudder_deepnorth", KwWheel.Prefab, "KW_tool_sail", "KW_tool_bowsprit", "KW_tool_cap", KwAnchor.Prefab, KwBlueprintStation.Prefab, KwBlueprintStation.EntryPrefix,
        };

        private static int Order(string name)
        {
            int step = System.Array.FindIndex(Steps, s => name.StartsWith(s, System.StringComparison.Ordinal));
            return step < 0 ? Steps.Length : step;
        }
    }
}
