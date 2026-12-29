using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// The game's materials behind the looks, taken from its prefabs while the pieces are made (shared with the game's own
    /// pieces and never changed, so rain, snow and the build highlight work as on them). A look whose material is gone
    /// wears the plain planks, logged once.
    /// </summary>
    public sealed class LookMaterials
    {
        private readonly List<GameObject> prefabs;
        private readonly Dictionary<string, Material> found = new Dictionary<string, Material>();

        public LookMaterials(List<GameObject> prefabs)
        {
            this.prefabs = prefabs;
        }

        public Material New(Look look) => Find(look.Prefab, look.Material) ?? Fallback(look.Material);

        /// <summary>The worn piece's material; the new one's when the look has none.</summary>
        public Material Worn(Look look) => (look.Worn != null ? Find(look.WornPrefab, look.Worn) : null) ?? New(look);

        private Material Find(string prefab, string name)
        {
            if (found.TryGetValue(name, out Material material))
                return material;
            GameObject source = prefabs.Find(p => p != null && p.name == prefab);
            if (source != null)
            {
                material = source.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials)
                    .FirstOrDefault(m => m != null && m.name == name);
            }
            if (material == null)
                Plugin.Log.LogWarning($"EliteBuildingPieces: the game's {prefab} has no material {name}");
            return found[name] = material;
        }

        private Material Fallback(string name) => name == Looks.Planks.Material ? null : New(Looks.Planks);
    }
}
