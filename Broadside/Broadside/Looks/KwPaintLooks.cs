using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The paint a surface wears (<see cref="KwPaint"/>): a copy of the look it has bare (a tier's planking or deck, the
    /// plank wood of railings and frames, a door's wood) whose albedo is that wood painted over, texel by texel: the paint's
    /// colour times how light the wood is there against the texture's own middle, so the grain and the dark seams show
    /// through, with a little of the wood's own colour left in. Paint covers metal and glow, so the copy has neither, but for
    /// the gilding, which shines as gold leaf does; its normal map and its texture's scale are the wood's. The wood is read
    /// from its embedded file again (the shown texture is compressed and no longer readable, <see cref="KwTextures"/>), the
    /// game's own from the graphics card (<see cref="KwSailPixels"/>), and the painted copy compressed as the wood's. A look
    /// whose texture cannot be read is tinted instead (paint times the wood). Made on first use, once per look and colour,
    /// only where there is a screen; shared, never changed.
    /// </summary>
    public static class KwPaintLooks
    {
        private const float WoodLeft = 0.12f, GoldWoodLeft = 0.04f, Gloss = 0.26f, GoldGloss = 0.5f, GoldMetal = 0.62f;
        private const int MostRead = 1024;
        private static readonly Dictionary<string, Material> made = new Dictionary<string, Material>();

        /// <summary>A tier's planking in a colour of the palette; null before the kit's looks are made.</summary>
        public static Material? For(KwBiomeTier tier, int colour) => Over(KwBiomeLooks.For(KwPart.Hull, tier), colour);

        /// <summary>
        /// A surface's look with the coat its part's saved text gives it (<see cref="KwCoat"/>): the look itself for bare wood,
        /// and on a dedicated server, which draws nothing.
        /// </summary>
        public static Material? Coat(string saved, string coat, Material? wood)
        {
            if (wood == null || string.IsNullOrEmpty(saved) || saved.IndexOf("paint=", System.StringComparison.Ordinal) < 0)
                return wood;
            int colour = KwPaint.Coat(KwPaint.Of(saved), coat);
            return colour < 0 ? wood : Over(wood, colour);
        }

        /// <summary>The coat of a part whose whole mesh is one surface (a deck's boards, a railing); the look itself for any other tool.</summary>
        public static Material? Whole(string tool, string saved, Material? wood) =>
            tool == "deck" ? Coat(saved, KwCoat.Boards, wood) : tool == KwBiomeCost.Rail ? Coat(saved, KwCoat.Rails, wood) : wood;

        /// <summary>A look painted over in a colour of the palette (null for none).</summary>
        public static Material? Over(Material? wood, int colour)
        {
            if (wood == null || !KwShipBody.Drawn)
                return wood;
            colour = Mathf.Clamp(colour, 0, KwPaint.Colours.Length - 1);
            string name = $"{wood.name}_paint_{KwPaint.Names[colour]}";
            if (made.TryGetValue(name, out Material look) && look != null)
                return look;
            look = new Material(wood) { name = name };
            Painted(look, wood.mainTexture, KwPaint.Colours[colour], colour == KwPaint.Gold ? GoldWoodLeft : WoodLeft);
            Finish(look, colour == KwPaint.Gold);
            return made[name] = look;
        }

        // The albedo painted over; a texture that cannot be read leaves the look tinted.
        private static void Painted(Material look, Texture? shown, Color paint, float left)
        {
            Texture2D? file = shown is Texture2D own && !own.isReadable ? KwTextures.Load(shown.name + ".png", false, shown.wrapModeU, shown.wrapModeV, readable: true) : null;
            Texture? wood = file != null ? file : shown;
            look.color = shown == null ? paint : Color.white;
            if (wood == null)
                return;
            int width = Mathf.Min(wood.width, file != null ? wood.width : MostRead), height = Mathf.Min(wood.height, file != null ? wood.height : MostRead);
            Color32[] texels = KwSailPixels.Read(wood, width, height);
            float middle = Middle(texels);
            for (int i = 0; i < texels.Length; i++)
                texels[i] = Over(texels[i], paint, middle, left);
            Texture2D painted = new Texture2D(width, height, TextureFormat.RGBA32, true, false) { name = look.name };
            painted.SetPixels32(texels);
            painted.Apply(true);
            (painted.filterMode, painted.anisoLevel, painted.wrapModeU, painted.wrapModeV) = (wood.filterMode, wood.anisoLevel, wood.wrapModeU, wood.wrapModeV);
            KwTextures.Settle(painted);
            if (file != null)
                Object.Destroy(file);
            look.mainTexture = painted;
        }

        // One texel painted: the paint as light or dark as the wood is against its middle, a little of the wood left in.
        private static Color32 Over(Color32 wood, Color paint, float middle, float left)
        {
            Color w = wood;
            float grain = Mathf.Pow(Mathf.Clamp(Light(w) / middle, 0.25f, 1.6f), 0.8f);
            Color c = Color.Lerp(paint * grain, w, left);
            c.a = w.a;
            return c;
        }

        private static float Light(Color c) => 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;

        // The texture's middle lightness (never quite black, so a dark texture still paints).
        private static float Middle(Color32[] texels)
        {
            double sum = 0;
            foreach (Color32 t in texels)
                sum += Light(t);
            return Mathf.Max(0.05f, (float)(sum / Mathf.Max(1, texels.Length)));
        }

        // No metal and no glow under the paint, a little more gloss than bare wood; gilding is metal all over.
        private static void Finish(Material look, bool gold)
        {
            if (look.HasProperty("_MetallicTex"))
                look.SetTexture("_MetallicTex", gold ? Texture2D.whiteTexture : null);
            Number(look, "_Metallic", gold ? 1f : 0f);
            Number(look, "_MetallicAlphaGloss", gold ? GoldMetal : 0f);
            Number(look, "_Glossiness", gold ? GoldGloss : Gloss);
            if (look.HasProperty("_EmissionMap"))
                look.SetTexture("_EmissionMap", null);
            if (look.HasProperty("_EmissionColor"))
                look.SetColor("_EmissionColor", Color.black);
        }

        private static void Number(Material look, string property, float value)
        {
            if (look.HasProperty(property))
                look.SetFloat(property, value);
        }
    }
}
