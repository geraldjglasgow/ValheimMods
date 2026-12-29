using System.Collections.Generic;
using System.Linq;
using BundlePrefabs;
using EliteCreaturesPack.Core;
using EliteCreaturesPack.Outlaws.Build;
using HarmonyLib;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws
{
    /// <summary>
    /// The Meadows outlaws: Lookout, Shieldman, Archer and Chief (features/outlaws.md). Builds each one's creature, corpse
    /// and attack items once, on every peer alike, and registers them whenever ZNetScene wakes. Nothing spawns them yet:
    /// their camps are still to be decided, so they come only by the game's spawn command.
    /// </summary>
    public static class OutlawPrefabs
    {
        private static readonly Dictionary<string, GameObject[]> built = new Dictionary<string, GameObject[]>();

        public static void Install(Harmony harmony) => NetPrefabs.OnSceneAwake(harmony, scene =>
        {
            foreach (OutlawKind kind in OutlawKind.All)
            {
                // one that cannot be built is logged and left out; the others still are
                SafeCall.Run("OutlawPrefabs.Build " + kind.Prefab, () => Register(scene, harmony, kind));
            }
        });

        private static void Register(ZNetScene scene, Harmony harmony, OutlawKind kind)
        {
            if (!built.TryGetValue(kind.Prefab, out GameObject[] prefabs))
            {
                built[kind.Prefab] = prefabs = Make(scene, harmony, kind);
                Log.Info($"Outlaw ready: {kind.Prefab}.");
            }
            foreach (GameObject prefab in prefabs)
            {
                NetPrefabs.Register(scene, prefab);
            }
        }

        private static GameObject[] Make(ZNetScene scene, Harmony harmony, OutlawKind kind)
        {
            GameObject[] items = kind.Strikes.Select(strike => OutlawItems.Build(scene, kind, strike)).ToArray();
            foreach (GameObject item in items)
            {
                ItemPrefabs.Register(harmony, item);
            }
            GameObject corpse = OutlawCorpse.Build(scene, kind);
            return items.Append(corpse).Append(OutlawCreature.Build(scene, kind, items, corpse)).ToArray();
        }
    }
}
