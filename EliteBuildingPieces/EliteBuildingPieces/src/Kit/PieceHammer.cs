using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// The sets' pieces in the hammer: their cost, the station they need and their place (after the entry they name, else
    /// after the piece before them in their set), while their set is switched on. Refreshed when the item database or the
    /// scene wakes and when a switch changes. Idempotent; every peer. A piece with an item the game does not have stays out,
    /// logged, rather than cost less than it should.
    /// </summary>
    [HarmonyPatch]
    public static class PieceHammer
    {
        private const string Hammer = "Hammer";

        [HarmonyPatch(typeof(ObjectDB), nameof(ObjectDB.Awake))]
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        private static void DatabaseAwake() => Refresh();

        [HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.Awake))]
        [HarmonyPostfix]
        private static void SceneAwake() => Refresh();

        public static void Refresh()
        {
            try
            {
                Apply(ObjectDB.instance);
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"EliteBuildingPieces: the pieces could not be put in the hammer: {e}");
            }
        }

        private static void Apply(ObjectDB database)
        {
            List<GameObject> table = HammerTable(database);
            if (table == null)
                return;
            HashSet<PieceDef> priced = new HashSet<PieceDef>();
            foreach (PieceDef piece in PieceSets.All.SelectMany(set => set.Pieces).Where(p => p.Built != null))
            {
                table.Remove(piece.Built);
                // Those of a switched off set too: a built one gives back what it cost.
                if (Priced(piece, database) && piece.Whole)
                    priced.Add(piece);
            }
            Dictionary<string, string> last = new Dictionary<string, string>();
            foreach (PieceSet set in PieceSets.All.Where(s => s.On))
                Insert(table, set, priced, last);
        }

        // One shape's materials stand together whatever set each is of: the menu shows them as one entry, in the first's place.
        private static void Insert(List<GameObject> table, PieceSet set, HashSet<PieceDef> priced, Dictionary<string, string> last)
        {
            string after = null;
            foreach (PieceDef piece in set.Pieces)
            {
                if (!priced.Contains(piece))
                    continue;
                string family = piece.Family != null ? piece.Family + "/" + piece.Stuff : null;
                string sister = family != null && last.TryGetValue(family, out string found) ? found : null, beside = sister ?? piece.After ?? after;
                int at = table.FindIndex(p => p != null && p.name == beside);
                table.Insert(at < 0 ? table.Count : at + 1, piece.Built);
                if (family != null)
                    last[family] = piece.Prefab;
                // Put beside a sister of another set, it does not move the place this set goes on from.
                if (after == null || sister == null || sister == after)
                    after = piece.Prefab;
            }
        }

        // The cost and the station, from the item database and the scene; false when the game lacks an item.
        private static bool Priced(PieceDef piece, ObjectDB database)
        {
            List<Piece.Requirement> cost = new List<Piece.Requirement>();
            foreach ((string item, int amount) in piece.Cost)
            {
                GameObject prefab = database.GetItemPrefab(item);
                if (prefab == null)
                {
                    // The main menu's database wakes with fewer items than a world's.
                    if (ZNetScene.instance != null)
                        Plugin.Log.LogWarning($"EliteBuildingPieces: the game has no item {item}: {piece.Prefab} is not in the hammer");
                    return false;
                }
                cost.Add(new Piece.Requirement { m_resItem = prefab.GetComponent<ItemDrop>(), m_amount = amount, m_recover = true });
            }
            Piece own = piece.Built.GetComponent<Piece>();
            own.m_resources = cost.ToArray();
            GameObject station = piece.Station != null && ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(piece.Station) : null;
            if (station != null)
                own.m_craftingStation = station.GetComponent<CraftingStation>();
            return true;
        }

        private static List<GameObject> HammerTable(ObjectDB database)
        {
            GameObject hammer = database != null ? database.GetItemPrefab(Hammer) : null;
            ItemDrop item = hammer != null ? hammer.GetComponent<ItemDrop>() : null;
            PieceTable table = item != null ? item.m_itemData.m_shared.m_buildPieces : null;
            return table != null ? table.m_pieces : null;
        }
    }
}
