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
        private static readonly int ColorId = Shader.PropertyToID("_Color"), MetallicId = Shader.PropertyToID("_Metallic"), SmoothId = Shader.PropertyToID("_Glossiness");

        private readonly ScenePrefabs scene;
        private readonly Dictionary<string, Material> found = new Dictionary<string, Material>();

        public LookMaterials(ScenePrefabs scene)
        {
            this.scene = scene;
        }

        public Material New(Look look) => look.Base != null ? Coloured(look, look.Material, New(look.Base)) : Find(look.Prefab, look.Material) ?? Fallback(look.Material);

        /// <summary>The worn piece's material; the new one's when the look has none.</summary>
        public Material Worn(Look look)
        {
            if (look.Base != null)
                return Coloured(look, look.Material + "_worn", Worn(look.Base));
            return (look.Worn != null ? Find(look.WornPrefab, look.Worn) : null) ?? New(look);
        }

        // A copy of our own in the look's colour, one for each look, new and worn.
        private Material Coloured(Look look, string name, Material from)
        {
            if (from == null || found.TryGetValue(name, out Material made))
                return from == null ? null : found[name];
            // The new one's colour for the worn copy too: worn iron is rust brown, and worn silver must not be.
            Material fresh = New(look.Base);
            Color own = fresh.HasProperty(ColorId) ? fresh.GetColor(ColorId) : Color.white;
            made = new Material(from) { name = name };
            made.SetColor(ColorId, new Color(own.r * look.Tint.r, own.g * look.Tint.g, own.b * look.Tint.b, own.a));
            made.SetFloat(MetallicId, look.Metallic);
            made.SetFloat(SmoothId, look.Smooth);
            return found[name] = made;
        }

        private Material Find(string prefab, string name)
        {
            if (found.TryGetValue(name, out Material material))
                return material;
            GameObject source = scene.Find(prefab);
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
