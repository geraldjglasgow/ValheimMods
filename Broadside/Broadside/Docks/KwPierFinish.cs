using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// How a dock material shines: its wood's gloss, and for a later material with metal bands in its atlas
    /// (<see cref="KwPierAtlas.Metal"/>) how much of a metal they are and their gloss, the game's way for pieces
    /// (<c>_MetallicTex</c>, red its metal, alpha its gloss). The bands are whole rows of the atlas, so the mask is a small
    /// texture made here, four texels wide and a texel for every four rows, never a file. Plain and core wood as the game's
    /// planks (0.18), the planed fine wood a soft sheen over it, tar a wet one; silver, black metal, flametal and bloodgold near
    /// the game's own; chitin glossy but hardly metal.
    /// </summary>
    public readonly struct KwPierFinish
    {
        private const int Rows = 4, Wide = 4;

        private static readonly Dictionary<string, KwPierFinish> Finishes = new Dictionary<string, KwPierFinish>
        {
            ["wood"] = new KwPierFinish(0.18f, 0f, 0f),
            ["corewood"] = new KwPierFinish(0.2f, 0f, 0f),
            ["finewood"] = new KwPierFinish(0.26f, 0f, 0f),
            ["elderbark"] = new KwPierFinish(0.16f, 0.8f, 0.45f),
            ["silverwood"] = new KwPierFinish(0.2f, 1f, 0.65f),
            ["tarredwood"] = new KwPierFinish(0.4f, 0.9f, 0.6f),
            ["yggdrasil"] = new KwPierFinish(0.24f, 0.3f, 0.6f),
            ["ashwood"] = new KwPierFinish(0.17f, 0.95f, 0.66f),
            ["timberwood"] = new KwPierFinish(0.24f, 0.9f, 0.62f),
        };

        private readonly float gloss, metal, shine;

        private KwPierFinish(float gloss, float metal, float shine)
        {
            (this.gloss, this.metal, this.shine) = (gloss, metal, shine);
        }

        public static KwPierFinish Of(KwPierKind kind) => Finishes.TryGetValue(kind.Id, out KwPierFinish finish) ? finish : Finishes["wood"];

        /// <summary>Its wood's gloss, for whatever else wears that wood.</summary>
        public float Gloss => gloss;

        /// <summary>The look given its gloss, and its bands the shine of metal; one with no bands is left as it is but for the gloss.</summary>
        public void Apply(Material look, KwPierStrips? bands)
        {
            Number(look, "_Glossiness", gloss);
            if (bands == null || metal <= 0f || !look.HasProperty("_MetallicTex"))
                return;
            look.SetTexture("_MetallicTex", Mask(look.name, bands, metal));
            look.EnableKeyword("_METALLICGLOSSMAP");
            Number(look, "_Metallic", 1f);
            Number(look, "_MetallicAlphaGloss", shine);
        }

        private static Texture2D Mask(string name, KwPierStrips bands, float metal)
        {
            int high = KwPierAtlas.Size / Rows, top = bands.Top / Rows, foot = (bands.Top + bands.Rows * bands.Height) / Rows;
            Texture2D mask = new Texture2D(Wide, high, TextureFormat.RGBA32, false, true) { name = name + "_m", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            Color32 band = new Color32((byte)(metal * 255f), 0, 0, 255), wood = new Color32(0, 0, 0, 0);
            Color32[] texels = new Color32[Wide * high];
            for (int i = 0; i < texels.Length; i++)
            {
                // the texture counts rows up, the atlas down
                int row = high - 1 - i / Wide;
                texels[i] = row >= top && row < foot ? band : wood;
            }
            mask.SetPixels32(texels);
            mask.Apply(false, true);
            return mask;
        }

        private static void Number(Material look, string property, float value)
        {
            if (look.HasProperty(property))
                look.SetFloat(property, value);
        }
    }
}
