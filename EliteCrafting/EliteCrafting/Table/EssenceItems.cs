using System;
using System.Collections.Generic;
using EliteCrafting.Core;
using EliteCrafting.Items;
using EliteCrafting.Rules;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EliteCrafting.Tables
{
    /// <summary>
    /// The essences as items (rune-table.md section 3): <c>ECF_EssenceMight</c> and its four siblings, dropped by starred
    /// and mutated creatures and bosses, traded for trophies at the Rune Table and spent there; and Raw Essence,
    /// <c>ECF_Essence</c>, the one essence there was before 2026-12-25, which old tables and Elite Creatures Reborn's arena
    /// still pay and which trades for any kind. Each is a copy of the game's Wisp (a soft glowing orb) in its essence's
    /// colour, with its own name and icon and without anything that clears the mist. Made on every peer before any
    /// inventory or ZDO loads: added to the net scene's prefab list before its Awake and to every object database, as the
    /// runes are.
    /// </summary>
    [HarmonyPatch]
    internal static class EssenceItems
    {
        public const string RawPrefab = "ECF_Essence";
        private const string Base = "Wisp";
        private const int Stack = 100;

        private static readonly List<GameObject> Prefabs = new List<GameObject>();
        private static GameObject? _holder;

        public static GameObject? Raw => Find(RawPrefab);

        /// <summary><c>might</c>: <c>ECF_EssenceMight</c>.</summary>
        public static string PrefabFor(string essenceId) => RawPrefab + Ids.Pascal(essenceId);

        public static GameObject? Get(string essenceId) => Find(PrefabFor(essenceId));

        /// <summary>The essence an item is, or null (Raw Essence is none of them).</summary>
        public static string? KindOf(ItemDrop.ItemData? item)
        {
            string? prefab = ItemTier.PrefabName(item);
            return prefab == null ? null : Array.Find(EssenceKinds.All, id => PrefabFor(id) == prefab);
        }

        public static bool IsRaw(ItemDrop.ItemData? item) => ItemTier.PrefabName(item) == RawPrefab;

        private static GameObject? Find(string prefab) => Prefabs.Find(p => p != null && p.name == prefab);

        [HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.Awake))]
        [HarmonyPrefix]
        private static void SceneAwake(ZNetScene __instance) => Guard(() => AddTo(__instance.m_prefabs, null));

        [HarmonyPatch(typeof(ObjectDB), nameof(ObjectDB.Awake))]
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        private static void DatabaseAwake(ObjectDB __instance) => Guard(() => AddTo(__instance.m_items, __instance));

        [HarmonyPatch(typeof(ObjectDB), nameof(ObjectDB.CopyOtherDB))]
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        private static void DatabaseCopy(ObjectDB __instance) => Guard(() => AddTo(__instance.m_items, __instance));

        private static void AddTo(List<GameObject> list, ObjectDB? database)
        {
            if (Prefabs.Count == 0)
            {
                BuildAll(list.Find(p => p != null && p.name == Base));
            }
            bool added = false;
            foreach (GameObject prefab in Prefabs)
            {
                if (!list.Contains(prefab))
                {
                    list.Add(prefab);
                    added = true;
                }
            }
            if (added)
            {
                database?.UpdateRegisters();
            }
        }

        private static void BuildAll(GameObject? wisp)
        {
            if (wisp == null || wisp.GetComponent<ItemDrop>() == null)
            {
                return;
            }
            _holder = new GameObject("EliteCrafting_Essence");
            _holder.SetActive(false);
            Object.DontDestroyOnLoad(_holder);
            Prefabs.Add(Build(wisp, RawPrefab, "$ecf_essence_item", null));
            foreach (Essence essence in Essences.All)
            {
                Prefabs.Add(Build(wisp, PrefabFor(essence.Id), essence.ItemKey, essence));
            }
            Log.Info($"{Prefabs.Count} essence items built");
        }

        private static GameObject Build(GameObject wisp, string name, string nameKey, Essence? essence)
        {
            GameObject copy = Object.Instantiate(wisp, _holder!.transform, false);
            copy.name = name;
            StripMistClearing(copy);
            Configure(copy.GetComponent<ItemDrop>(), copy, nameKey, essence);
            if (essence != null && !StoneVisuals.Headless)
            {
                new StoneLook(copy).Tint(essence.Color);
            }
            return copy;
        }

        private static void Configure(ItemDrop drop, GameObject prefab, string nameKey, Essence? essence)
        {
            ItemDrop.ItemData.SharedData shared = drop.m_itemData.m_shared;
            shared.m_name = nameKey;
            shared.m_description = nameKey + "_desc";
            shared.m_maxStackSize = Stack;
            shared.m_weight = 0.1f;
            shared.m_teleportable = true;
            shared.m_itemType = ItemDrop.ItemData.ItemType.Material;
            Sprite? icon = essence != null && !StoneVisuals.Headless ? Window.EssenceIcons.Of(essence) : null;
            if (icon != null)
            {
                shared.m_icons = new[] { icon };
            }
            drop.m_itemData.m_dropPrefab = prefab;
        }

        // The Wisp's own job (pushing the Mistlands mist away) stays with the Wisp.
        private static void StripMistClearing(GameObject copy)
        {
            foreach (Component part in copy.GetComponentsInChildren<Component>(true))
            {
                if (part != null && (part.GetType().Name == "Demister" || part.GetType().Name == "ParticleSystemForceField"))
                {
                    Object.DestroyImmediate(part);
                }
            }
        }

        private static void Guard(Action work)
        {
            try
            {
                work();
            }
            catch (Exception e)
            {
                // Never out of ZNetScene.Awake or ObjectDB.Awake: a throw there stops the world loading.
                Log.Error($"the essence items could not be made: {e}");
            }
        }
    }
}
