using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a flag's cloth wears (<see cref="KwFlagSpec"/>): the game's own sail cloth (<see cref="KwSailCloth"/>'s linen) with
    /// its field dyed whole at the cloth's own lightness and its pattern painted over as a sail's is
    /// (<see cref="KwSailPaint"/>), a quarter of the sails' texture. Made once for each cloth and shared by every flag alike, at
    /// most <see cref="Most"/> kept (past that a new one stays plain cloth); one whose picture is still to come is painted again
    /// in place when it does (<see cref="KwPictures.Wait"/>). Screens only.
    /// </summary>
    public static class KwFlagLooks
    {
        private const int Size = 128, Most = 96;
        private const float Kept = 0.12f;
        private static readonly Dictionary<string, Material> made = new Dictionary<string, Material>();
        private static Material? of;

        /// <summary>The cloth of a flag so wide and high.</summary>
        public static Material? Of(KwFlagSpec spec, float wide, float high)
        {
            Material? linen = KwSailCloth.Of(KwSailCloth.Plain);
            if (linen == null || linen.mainTexture == null || !KwSailPixels.Drawn)
                return linen;
            if (of != linen)
            {
                // another world's cloth: the last one's looks forgotten, not destroyed, as the prefabs may wear them
                made.Clear();
                of = linen;
            }
            KwSailFrame frame = KwSailFrame.Of(0, wide, high);
            string key = $"{spec.Field}|{spec.Pattern}|{frame.Key}|{(spec.Pattern.HasEmblem ? KwSailEmblems.Stamp(spec.Pattern.Art) : "")}";
            if (made.TryGetValue(key, out Material look) && look != null)
                return look;
            if (made.Count >= Most)
                return linen;
            Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, true, false)
            {
                name = "broadside_flag", wrapMode = TextureWrapMode.Clamp, filterMode = linen.mainTexture.filterMode, anisoLevel = 4,
            };
            Paint(texture, linen.mainTexture, spec, frame);
            return made[key] = new Material(linen) { name = "broadside_flag_" + key, mainTexture = texture };
        }

        // The cloth, its field dyed, its pattern over it; kept readable only while its picture is still to come.
        private static void Paint(Texture2D texture, Texture cloth, KwFlagSpec spec, KwSailFrame frame)
        {
            Color32[] pixels = KwSailPixels.Read(cloth, Size, Size);
            if (spec.Field >= 0)
                Dye(pixels, KwSailDye.Colour(spec.Field));
            KwEmblemArt? art = spec.Pattern.HasEmblem ? KwSailEmblems.Art(spec.Pattern.Art) : null;
            bool awaited = art == null && spec.Pattern.HasEmblem && KwPictures.Awaited(spec.Pattern.Art);
            texture.SetPixels32(spec.Pattern.IsPlain ? pixels : KwSailPaint.Paint(pixels, Size, spec.Pattern, frame, art));
            texture.Apply(true, !awaited);
            if (awaited)
                KwPictures.Wait(spec.Pattern.Art, () => Again(texture, cloth, spec, frame));
        }

        private static void Again(Texture2D texture, Texture cloth, KwFlagSpec spec, KwSailFrame frame)
        {
            if (texture != null && cloth != null)
                Paint(texture, cloth, spec, frame);
        }

        /// <summary>Every texel in a dye at the cloth's own lightness there, a little of the cloth left in; its cut-out edges kept.</summary>
        public static void Dye(Color32[] cloth, Color32 dye)
        {
            double sum = 0;
            foreach (Color32 c in cloth)
                sum += Light(c);
            float mean = Mathf.Max(1f, (float)(sum / Mathf.Max(1, cloth.Length)));
            for (int i = 0; i < cloth.Length; i++)
            {
                Color32 own = cloth[i];
                float shade = Mathf.Clamp(Light(own) / mean, 0.6f, 1.35f);
                cloth[i] = new Color32(Mix(dye.r * shade, own.r), Mix(dye.g * shade, own.g), Mix(dye.b * shade, own.b), own.a);
            }
        }

        private static byte Mix(float dyed, byte own) => (byte)Mathf.Clamp(dyed * (1f - Kept) + own * Kept, 0f, 255f);

        private static float Light(Color32 c) => 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;
    }
}
