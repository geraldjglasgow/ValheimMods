using System.Collections.Generic;
using BundlePrefabs;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The materials the ship decorations wear, each the game's own found on a prefab that wears it (never copied into the
    /// mod): the woods and metals shared as they are (<see cref="KwTierMaterials"/>), and copies of the plank wood's material
    /// (the game's piece shader, so rain, snow, the build highlight and a ship's copy work) wearing another thing's picture:
    /// the cartography table's map, the red door hanging, the jute carpet, the candle's wax, the oven's clay as bricks, a
    /// fish. The glass is the dock lantern's (its bundle's), the canvas and the rope painted here (<see cref="KwDecoPaint"/>). A look the
    /// game lacks is the plank wood, logged once. Made on first use and kept.
    /// </summary>
    public static class KwDecoLooks
    {
        private const string GlassBundle = "bs_dock_lanternhead", GlassPart = "glass";
        private static readonly Dictionary<KwDecoLook, Material?> made = new Dictionary<KwDecoLook, Material?>();

        // a look wearing another prefab's picture: the prefab, its material's name, the tint over it, its gloss
        private static readonly Dictionary<KwDecoLook, (string Prefab, string Material, Color Tint, float Gloss)> Pictures = new Dictionary<KwDecoLook, (string Prefab, string Material, Color Tint, float Gloss)>
        {
            [KwDecoLook.Cloth] = ("piece_cloth_hanging_door", "Banner_door_low_mat", Color.white, 0.05f),
            [KwDecoLook.Carpet] = ("jute_carpet", "jute_carpet", Color.white, 0.05f),
            [KwDecoLook.Chart] = ("piece_cartographytable", "Cartographer_mat", Color.white, 0.1f),
            [KwDecoLook.Parchment] = ("piece_cartographytable", "Cartographer_mat", new Color(1.1f, 1.08f, 1.02f), 0.1f),
            [KwDecoLook.Wax] = ("Candle_resin", "candle_mat", Color.white, 0.3f),
            [KwDecoLook.Brick] = ("piece_oven", "Oven_new", new Color(0.86f, 0.5f, 0.37f), 0.08f),
            [KwDecoLook.Fish] = ("Fish1", "fish1", Color.white, 0.45f),
        };

        /// <summary>The look's material; null only when the kit has no plank wood either.</summary>
        public static Material? Of(KwDecoLook look)
        {
            if (made.TryGetValue(look, out Material? material) && material != null)
                return material;
            return made[look] = Make(look) ?? KwPrefabs.Planks;
        }

        /// <summary>Whether a look casts no shadow (glass, a glow, paper and water lying flat).</summary>
        public static bool Shadowless(KwDecoLook look) =>
            look is KwDecoLook.Glass or KwDecoLook.Ember or KwDecoLook.Chart or KwDecoLook.Parchment or KwDecoLook.Water or KwDecoLook.Carpet;

        private static Material? Make(KwDecoLook look) => look switch
        {
            KwDecoLook.Planks => KwPrefabs.Planks,
            KwDecoLook.FineWood => KwTierMaterials.Of(KwLook.FineWood),
            KwDecoLook.DarkWood => KwTierMaterials.Of(KwLook.DarkWood),
            KwDecoLook.Iron => KwTierMaterials.Of(KwLook.Iron),
            KwDecoLook.Bronze => KwTierMaterials.Of(KwLook.Bronze),
            KwDecoLook.Silver => KwTierMaterials.Of(KwLook.Silver),
            KwDecoLook.Leather => KwTierMaterials.Of(KwLook.Leather),
            KwDecoLook.Ember => KwTierMaterials.Of(KwLook.Ember),
            KwDecoLook.Coal => KwTierMaterials.Of(KwLook.Coal),
            KwDecoLook.Gold => KwTierMaterials.Of(KwLook.Bloodgold),
            KwDecoLook.Copper => Borrowed("bar_copper_stack", "copper") ?? KwTierMaterials.Of(KwLook.Bronze),
            KwDecoLook.Water => Water(),
            KwDecoLook.Hide => KwHammockCloth.Material,
            KwDecoLook.Canvas => KwDecoPaint.Canvas,
            KwDecoLook.Rope => KwDecoPaint.Rope,
            KwDecoLook.Glass => Glass(),
            _ => Pictured(look),
        };

        // Still water in a cask or a basin: dark, clear and shining.
        private static Material? Water()
        {
            if (KwPrefabs.Planks == null)
                return null;
            Material water = Blank("BS_deco_water", 0.9f);
            (water.mainTexture, water.color) = (null, new Color(0.13f, 0.21f, 0.23f));
            return water;
        }

        // A copy of the plank wood's material wearing another material's picture, no relief of its own, tinted.
        private static Material? Pictured(KwDecoLook look)
        {
            (string prefab, string name, Color tint, float gloss) = Pictures[look];
            Material? source = Borrowed(prefab, name);
            if (source == null || KwPrefabs.Planks == null)
                return null;
            Material copy = Blank("BS_deco_" + look.ToString().ToLowerInvariant(), gloss);
            (copy.mainTexture, copy.color) = (source.mainTexture, tint);
            return copy;
        }

        /// <summary>The plank wood's material without its picture, relief or scale, for a picture of its own.</summary>
        public static Material Blank(string name, float gloss)
        {
            Material copy = GameMaterials.Plain(new Material(KwPrefabs.Planks!) { name = name }, gloss);
            if (copy.HasProperty("_BumpMap"))
                copy.SetTexture("_BumpMap", null);
            (copy.mainTextureScale, copy.mainTextureOffset, copy.color) = (Vector2.one, Vector2.zero, Color.white);
            return copy;
        }

        // The material of that name on any of the prefab's renderers but its particles.
        private static Material? Borrowed(string prefab, string name)
        {
            GameObject? source = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(prefab) : null;
            foreach (Renderer renderer in source != null ? source.GetComponentsInChildren<Renderer>(true) : new Renderer[0])
            {
                foreach (Material material in renderer is ParticleSystemRenderer ? new Material[0] : renderer.sharedMaterials)
                {
                    if (material != null && material.name == name)
                        return material;
                }
            }
            Log.Warn($"Broadside ship decorations: the game's {prefab} has no {name}; its parts wear another look.");
            return null;
        }

        // The dock lantern's glass: the bundle's own see-through material (its shader is in the bundle).
        private static Material? Glass()
        {
            GameObject? head = KwDockModel.Load(GlassBundle)?.Model;
            Transform? glass = head != null ? GameMaterials.Find(head.transform, GlassPart) : null;
            Renderer? pane = glass != null ? glass.GetComponentInChildren<Renderer>(true) : null;
            return pane != null ? pane.sharedMaterial : null;
        }
    }
}
