using System;
using System.Collections.Generic;
using BundlePrefabs;
using UnityEngine;

namespace Broadside
{
    /// <summary>What a part of a code-made dockside decoration is made of (<see cref="KwDockLooks"/>).</summary>
    public enum KwDockLook
    {
        /// <summary>The piece's own wood: plain, or its tier's (<see cref="KwDockTier"/>).</summary>
        Wood,

        /// <summary>Old tarred wood (barrel staves, wheels, crate slats); in any but plain wood that wood gone dark.</summary>
        Dark,

        /// <summary>Fresh cut wood (a sawn face, chips, treenails); in any but plain wood that wood fresh from the saw.</summary>
        Pale, Iron, Bronze, Rope, Sack, Wicker, Fish,
    }

    /// <summary>
    /// The materials of the code-made decorations (<see cref="KwDockMade"/>): the kit's plank wood (<see cref="KwPrefabs.Planks"/>,
    /// the game's own piece shader, so rain, snow and the build highlight work) as it is, and tinted for the wood tiers, old
    /// wood and fresh cuts; the game's iron and bronze (<see cref="KwTierMaterials"/>); and copies of the plank wood wearing
    /// small textures painted once at load: a rope's strands, sackcloth, wickerwork, fish. Point filtered as the game's own.
    /// Made when first asked for, only where there is a screen.
    /// </summary>
    public static class KwDockLooks
    {
        private static readonly Color Core = new Color(0.7f, 0.57f, 0.45f), Fine = new Color(1f, 0.9f, 0.72f), Tarred = new Color(0.66f, 0.55f, 0.45f), Cut = new Color(1f, 0.95f, 0.8f), Aged = new Color(0.76f, 0.73f, 0.7f), Sawn = new Color(1.24f, 1.22f, 1.18f);
        // The docks' texels a metre against the pen's half a turn of a texture a metre.
        private const float Texels = KwPierAtlas.Density / KwDockPen.Grain;
        private static readonly Dictionary<string, Material?> made = new Dictionary<string, Material?>();

        public static Material? Of(KwDockLook look, KwDockTier? tier)
        {
            string key = look == KwDockLook.Wood && tier != null ? look + tier.Id : look.ToString();
            if (made.TryGetValue(key, out Material? found) && found != null)
                return found;
            return made[key] = Make(look, tier);
        }

        /// <summary>
        /// What a code-made part wears in a wood instead of its plain wood's look: its own wood (<see cref="Wood"/>), that gone
        /// dark for its old tarred parts, or fresh from the saw for its cut faces; null for a part of anything else.
        /// </summary>
        public static Material? In(Material plain, KwPierKind kind)
        {
            if (plain == KwPrefabs.Planks)
                return Wood(kind);
            if (plain == Of(KwDockLook.Dark, null))
                return Shade(KwDockLook.Dark, kind, Aged);
            return plain == Of(KwDockLook.Pale, null) ? Shade(KwDockLook.Pale, kind, Sawn) : null;
        }

        private static Material? Shade(KwDockLook look, KwPierKind kind, Color tint)
        {
            string key = look + kind.Id;
            if (made.TryGetValue(key, out Material? found) && found != null)
                return found;
            Material? wood = Wood(kind);
            return made[key] = wood == null ? null : new Material(wood) { name = wood.name + "_" + look, color = wood.color * tint };
        }

        /// <summary>
        /// The piece's own wood in a dock wood (<see cref="KwDockWood"/>): the plank wood in plain; else that wood's own grain
        /// (<see cref="KwPierSwatch"/>) laid along the timbers at the docks' texels a metre, its gloss the docks'.
        /// </summary>
        public static Material? Wood(KwPierKind kind)
        {
            if (kind == KwPierKinds.Wood)
                return KwPrefabs.Planks;
            if (made.TryGetValue(kind.Id, out Material? found) && found != null)
                return found;
            KwPierSwatch? swatch = KwPrefabs.Planks != null ? KwPierSwatch.Of(kind) : null;
            if (swatch == null)
                return KwPrefabs.Planks;
            Material look = GameMaterials.Plain(new Material(KwPrefabs.Planks) { name = "bs_dock_wood_" + kind.Id, color = Color.white }, KwPierFinish.Of(kind).Gloss);
            if (look.HasProperty("_BumpMap"))
                look.SetTexture("_BumpMap", null);
            look.mainTexture = swatch.Picture;
            (look.mainTextureScale, look.mainTextureOffset) = (new Vector2(Texels / KwPierSwatch.Long, Texels / KwPierSwatch.High), Vector2.zero);
            return made[kind.Id] = look;
        }

        private static Material? Make(KwDockLook look, KwDockTier? tier) => look switch
        {
            KwDockLook.Wood => tier == null ? KwPrefabs.Planks : Tinted("bs_dock_wood_" + tier.Id, tier == KwDockTiers.Core ? Core : Fine),
            KwDockLook.Dark => Tinted("bs_dock_dark", Tarred),
            KwDockLook.Pale => Tinted("bs_dock_pale", Cut),
            KwDockLook.Iron => KwTierMaterials.Of(KwLook.Iron),
            KwDockLook.Bronze => KwTierMaterials.Of(KwLook.Bronze),
            KwDockLook.Rope => Painted("bs_dock_rope", 16, 32, KwDockPaint.Rope),
            KwDockLook.Sack => Painted("bs_dock_sack", 64, 64, KwDockPaint.Sack),
            KwDockLook.Wicker => Painted("bs_dock_wicker", 64, 64, KwDockPaint.Wicker),
            _ => Painted("bs_dock_fish", 32, 32, KwDockPaint.Fish),
        };

        private static Material? Tinted(string name, Color tint)
        {
            Material? planks = KwPrefabs.Planks;
            return planks == null ? null : new Material(planks) { name = name, color = planks.color * tint };
        }

        // The plank wood's material wearing a painted texture, matte, its normal map cleared.
        private static Material? Painted(string name, int wide, int high, Func<int, int, System.Random, Color> paint)
        {
            if (KwPrefabs.Planks == null)
                return null;
            Material look = GameMaterials.Plain(new Material(KwPrefabs.Planks) { name = name, color = Color.white }, 0.05f);
            if (look.HasProperty("_BumpMap"))
                look.SetTexture("_BumpMap", null);
            (look.mainTexture, look.mainTextureScale, look.mainTextureOffset) = (Picture(name, wide, high, paint), Vector2.one, Vector2.zero);
            return look;
        }

        private static Texture2D Picture(string name, int wide, int high, Func<int, int, System.Random, Color> paint)
        {
            Texture2D picture = new Texture2D(wide, high, TextureFormat.RGBA32, true) { name = name, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
            Color[] pixels = new Color[wide * high];
            System.Random random = new System.Random(23);
            for (int i = 0; i < pixels.Length; i++)
            {
                Color c = paint(i % wide, i / wide, random);
                pixels[i] = new Color(c.r, c.g, c.b, 1f);
            }
            picture.SetPixels(pixels);
            picture.Apply(true, true);
            return picture;
        }
    }

    /// <summary>The painted textures, a texel at a time, each repeating both ways. Plain arithmetic.</summary>
    public static class KwDockPaint
    {
        private static readonly Color Hemp = new Color(0.62f, 0.5f, 0.33f), Burlap = new Color(0.6f, 0.49f, 0.33f), Cane = new Color(0.55f, 0.4f, 0.22f), Scale = new Color(0.55f, 0.6f, 0.62f);

        // Three strands laid across the rope as it runs, dark where they meet.
        public static Color Rope(int x, int y, System.Random random)
        {
            float strand = (x / 16f * 2f + y / 32f * 3f) % 1f, round = Mathf.Sin(strand * Mathf.PI);
            return Hemp * (0.5f + 0.55f * round + Speck(random, 0.12f));
        }

        // Threads over and under each other, blotched.
        public static Color Sack(int x, int y, System.Random random)
        {
            bool over = (x / 2 + y / 2) % 2 == 0;
            float blotch = 0.1f * Mathf.Sin(x * 0.2f) * Mathf.Sin(y * 0.196f);
            return Burlap * ((over ? 1f : 0.82f) + blotch + Speck(random, 0.14f));
        }

        // Canes woven round uprights every eight texels.
        public static Color Wicker(int x, int y, System.Random random)
        {
            int row = x / 4, post = y % 8;
            bool behind = (row + y / 8) % 2 == 0 && post < 3;
            float round = x % 4 == 0 ? 0.6f : 1f;
            return Cane * ((behind ? 0.55f : round) + Speck(random, 0.16f));
        }

        // Rows of scales, darker along the back.
        public static Color Fish(int x, int y, System.Random random)
        {
            bool edge = (x + (y / 4 % 2) * 2) % 4 == 0 || y % 4 == 0;
            float back = 0.75f + 0.35f * Mathf.Sin(y / 32f * 2f * Mathf.PI);
            return Scale * ((edge ? 0.8f : 1.05f) * back + Speck(random, 0.08f));
        }

        private static float Speck(System.Random random, float most) => ((float)random.NextDouble() - 0.5f) * most;
    }
}
