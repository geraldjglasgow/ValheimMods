using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What the docks wear: a copy of the kit's plank wood material (<see cref="KwPrefabs.Planks"/>: the game's Custom/Piece
    /// from the wood wall's body renderer, never its snow overlay, so rain, snow, value noise and the build highlight still
    /// work), drawn white, dressed in each dock material's own atlas painted in the asset workshop
    /// (<c>ValheimAssets/Assets/Ships/Keelwright/PierPlanks</c>): the albedo <c>bs_pier_&lt;material&gt;.png</c> and its normal
    /// map <c>bs_pier_&lt;material&gt;_n.png</c>, embedded, point filtered as the game's own textures, clamped
    /// (<see cref="KwPierAtlas"/>, mapped by <see cref="KwPierUv"/>); a later material's by <c>Broadside/tools/pier</c>, its normal
    /// map made on load from its relief <c>_h.png</c> (<see cref="KwRelief"/>), its metal bands marked as metal
    /// (<see cref="KwPierFinish"/>). Made once a session when first asked for, shared by
    /// every section, the preview and the tool; dressed only where there is a screen (a dedicated server draws nothing). A
    /// material whose albedo is not embedded keeps the plank wood's texture, logged.
    /// </summary>
    public static class KwPierLooks
    {
        private static readonly Dictionary<string, Material> made = new Dictionary<string, Material>();

        /// <summary>The material's look; null before the kit has found the plank wood.</summary>
        public static Material? Of(KwPierKind kind)
        {
            if (made.TryGetValue(kind.Id, out Material look))
                return look;
            Material? planks = KwPrefabs.Planks;
            if (planks == null)
                return null;
            look = new Material(planks) { name = "bs_pier_" + kind.Id, color = Color.white, mainTextureScale = Vector2.one, mainTextureOffset = Vector2.zero };
            if (KwIcons.CanRender)
                Dress(look, kind);
            made[kind.Id] = look;
            return look;
        }

        private static void Dress(Material look, KwPierKind kind)
        {
            Texture2D? albedo = Load(look.name + ".png", false);
            if (albedo == null)
            {
                Log.Warn($"Broadside docks: {look.name}.png is not embedded; those docks wear the plank wood.");
                return;
            }
            look.mainTexture = albedo;
            Texture2D? normals = Load(look.name + "_n.png", true) ?? Relief(look.name + "_h.png");
            if (normals != null && look.HasProperty("_BumpMap"))
                look.SetTexture("_BumpMap", normals);
            KwPierFinish.Of(kind).Apply(look, KwPierAtlas.Of(kind).Metal);
        }

        // A later material's normal map, made from its relief and sampled as the others'.
        private static Texture2D? Relief(string file)
        {
            Texture2D? normals = KwRelief.Normals(file, TextureWrapMode.Clamp, TextureWrapMode.Clamp);
            if (normals != null)
                normals.filterMode = FilterMode.Point;
            return normals;
        }

        // An embedded texture, compressed as the kit's big ones (KwTextures), sampled nearest-texel.
        private static Texture2D? Load(string file, bool linear)
        {
            Texture2D? texture = KwTextures.Load(file, linear, TextureWrapMode.Clamp, TextureWrapMode.Clamp);
            if (texture != null)
                texture.filterMode = FilterMode.Point;
            return texture;
        }
    }
}
