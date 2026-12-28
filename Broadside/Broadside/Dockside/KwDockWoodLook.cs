using System;
using System.Collections.Generic;
using BundlePrefabs;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Broadside
{
    /// <summary>
    /// What a dockside decoration's parts wear in each wood (<see cref="KwDockWood"/>), only where there is a screen. A bundle's
    /// dressed material (<see cref="KwDockModel"/>) has a copy a wood with its albedo painted over (<see cref="KwDockRepaint"/>:
    /// read back from the graphics card once, painted once, compressed); in core wood and fine wood the seven the workshop
    /// painted in those keep its paint (<see cref="KwDockTiers.Albedo(string, KwDockTier)"/>), so they match the ones placed
    /// before. A code-made part in the plank wood wears the wood's own (<see cref="KwDockLooks.In"/>). Everything else is left
    /// as it is. Each is made when it is first worn and shared by every piece, ghost and preview.
    /// </summary>
    public static class KwDockWoodLook
    {
        private static readonly Dictionary<Material, Material> placeholders = new Dictionary<Material, Material>();
        private static readonly Dictionary<(Material, string), Material> made = new Dictionary<(Material, string), Material>();
        private static readonly Dictionary<Material, Material> plains = new Dictionary<Material, Material>();
        private static readonly Dictionary<Material, Material> ghosts = new Dictionary<Material, Material>();

        /// <summary>A bundle's material as a decoration wears it in plain wood, and the placeholder it was dressed from (its name the bundle's).</summary>
        public static void Note(Material plain, Material placeholder) => placeholders[plain] = placeholder;

        /// <summary>A part's material in a wood: from the one it wears in plain wood, or in any other.</summary>
        public static Material In(Material worn, KwPierKind kind)
        {
            Material plain = plains.TryGetValue(worn, out Material was) && was != null ? was : worn;
            if (kind == KwPierKinds.Wood)
                return plain;
            if (made.TryGetValue((plain, kind.Id), out Material look) && look != null)
                return look;
            look = placeholders.TryGetValue(plain, out Material placeholder) ? Painted(plain, placeholder, kind) : KwDockLooks.In(plain, kind) ?? plain;
            if (look != plain)
                plains[look] = plain;
            return made[(plain, kind.Id)] = look;
        }

        /// <summary>Every drawn part under a piece put in a wood.</summary>
        public static void Dress(Transform piece, KwPierKind kind)
        {
            foreach (MeshRenderer part in piece.GetComponentsInChildren<MeshRenderer>(true))
                part.sharedMaterials = Array.ConvertAll(part.sharedMaterials, m => m != null ? In(m, kind) : m);
        }

        /// <summary>
        /// The hammer's ghost in a wood: the game has given it copies of its prefab's materials, so each part's is found from the
        /// prefab's, with what the game changes on a ghost's (no ripple, no value noise, laid out from the ghost itself).
        /// </summary>
        public static void Ghost(GameObject ghost, GameObject prefab, KwPierKind kind)
        {
            MeshRenderer[] parts = ghost.GetComponentsInChildren<MeshRenderer>(true), own = prefab.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < parts.Length && parts.Length == own.Length; i++)
                parts[i].sharedMaterials = Array.ConvertAll(own[i].sharedMaterials, m => m != null ? Ghostly(In(m, kind)) : m);
        }

        private static Material Ghostly(Material look)
        {
            if (ghosts.TryGetValue(look, out Material ghost) && ghost != null)
                return ghost;
            ghost = new Material(look);
            foreach ((string property, float value) in new[] { ("_RippleDistance", 0f), ("_ValueNoise", 0f), ("_TriplanarLocalPos", 1f) })
            {
                if (ghost.HasProperty(property))
                    ghost.SetFloat(property, value);
            }
            return ghosts[look] = ghost;
        }

        // The plain look with its albedo in the wood; the plain look itself when it cannot be painted.
        private static Material Painted(Material plain, Material placeholder, KwPierKind kind)
        {
            KwDockTier? tier = KwDockTiers.Has(placeholder.name.Substring("bs_dock_".Length)) ? KwDockTiers.OfPier(kind.Id) : null;
            Texture2D? albedo = tier != null ? KwDockTiers.Albedo(placeholder.name, tier) : Paint(plain, placeholder, kind);
            if (albedo == null)
                return plain;
            Material look = new Material(plain) { name = placeholder.name + "_" + kind.Id, mainTexture = albedo };
            // tar shines through the wood's paint as it does on a dock
            if (kind.Style != null && look.HasProperty("_Glossiness"))
                look.SetFloat("_Glossiness", Mathf.Max(look.GetFloat("_Glossiness"), KwPierFinish.Of(kind).Gloss * 0.7f));
            return look;
        }

        private static Texture2D? Paint(Material plain, Material placeholder, KwPierKind kind)
        {
            byte[]? marks = Marks(placeholder.name + "_wood.png");
            KwPierSwatch? swatch = marks != null ? KwPierSwatch.Of(kind) : null;
            Texture? from = plain.mainTexture;
            Color32[]? texels = swatch != null && from != null ? TexturePixels.Read(from, out _, out _) : null;
            if (marks == null || swatch == null || from == null || texels == null || texels.Length != marks.Length)
            {
                Log.Warn($"Broadside: {placeholder.name} could not be painted in {kind.Words}; it wears plain wood.");
                return null;
            }
            KwDockRepaint.Paint(texels, marks, Metal(placeholder, texels.Length), from.width, swatch, kind);
            Texture2D made = new Texture2D(from.width, from.height, TextureFormat.RGBA32, true) { name = placeholder.name + "_" + kind.Id, filterMode = FilterMode.Point, wrapMode = from.wrapMode };
            made.SetPixels32(texels);
            made.Apply(true);
            made.Compress(true);
            made.Apply(false, true);
            return made;
        }

        // The mask's marks, from its four greys; null when none is embedded.
        private static byte[]? Marks(string file)
        {
            Texture2D? mask = KwTextures.Load(file, true, TextureWrapMode.Clamp, TextureWrapMode.Clamp, readable: true);
            if (mask == null)
                return null;
            byte[] marks = Array.ConvertAll(mask.GetPixels32(), c => (byte)((c.r + 42) / 85));
            Object.Destroy(mask);
            return marks;
        }

        private static byte[]? Metal(Material placeholder, int length)
        {
            Texture? mask = KwDockRepaint.Fitted(placeholder.name) && placeholder.HasProperty("_MetallicGlossMap") ? placeholder.GetTexture("_MetallicGlossMap") : null;
            Color32[]? texels = mask != null ? TexturePixels.ReadLinear(mask, out _, out _) : null;
            return texels != null && texels.Length == length ? Array.ConvertAll(texels, c => c.r) : null;
        }
    }
}
