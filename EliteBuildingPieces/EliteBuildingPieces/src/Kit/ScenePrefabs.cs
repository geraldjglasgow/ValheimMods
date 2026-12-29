using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// The game's prefabs by name while the pieces are made: some five thousand of them are asked for several thousand times,
    /// and reading a prefab's name costs a call into the engine each time.
    /// </summary>
    public sealed class ScenePrefabs
    {
        private readonly Dictionary<string, GameObject> byName = new Dictionary<string, GameObject>();

        public ScenePrefabs(List<GameObject> prefabs)
        {
            foreach (GameObject prefab in prefabs)
            {
                if (prefab != null && !byName.ContainsKey(prefab.name))
                    byName.Add(prefab.name, prefab);
            }
        }

        /// <summary>The prefab of this name, or null.</summary>
        public GameObject Find(string name) => name != null && byName.TryGetValue(name, out GameObject prefab) ? prefab : null;

        /// <summary>Takes one of ours in; false when the scene has it already.</summary>
        public bool Add(GameObject prefab)
        {
            if (byName.ContainsKey(prefab.name))
                return false;
            byName.Add(prefab.name, prefab);
            return true;
        }
    }
}