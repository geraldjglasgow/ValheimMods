using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The two looks painted here, once at load, small and repeating: sailcloth for awnings and mattresses (a pale weave with
    /// a stitched seam) and laid rope (three strands twisted round one another, running along a rope's length). On copies of
    /// the plank wood's material (<see cref="KwDecoLooks.Blank"/>); a dedicated server paints nothing.
    /// </summary>
    public static class KwDecoPaint
    {
        private const int Size = 64;
        private static readonly Color Flax = new Color(0.8f, 0.73f, 0.58f), Hemp = new Color(0.62f, 0.5f, 0.33f);
        private static Material? canvas, rope;

        /// <summary>The canvas, made on first use; null without the plank wood.</summary>
        public static Material? Canvas => canvas != null ? canvas : canvas = Make("BS_deco_canvas", Flax, CanvasShade);

        /// <summary>The rope, made on first use; null without the plank wood.</summary>
        public static Material? Rope => rope != null ? rope : rope = Make("BS_deco_rope", Hemp, RopeShade);

        private static Material? Make(string name, Color colour, Func<int, int, float> shade)
        {
            if (KwPrefabs.Planks == null)
                return null;
            Material made = KwDecoLooks.Blank(name, 0.03f);
            if (KwIcons.CanRender)
                made.mainTexture = Paint(name, colour, shade);
            return made;
        }

        private static Texture2D Paint(string name, Color colour, Func<int, int, float> shade)
        {
            Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, true) { name = name, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
            Color32[] pixels = new Color32[Size * Size];
            for (int i = 0; i < pixels.Length; i++)
            {
                Color c = colour * shade(i % Size, i / Size);
                pixels[i] = new Color(c.r, c.g, c.b, 1f);
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, true);
            return texture;
        }

        /// <summary>How light a texel of the canvas is: the weave, a seam with its stitches down one edge.</summary>
        public static float CanvasShade(int x, int y)
        {
            float weave = ((x + y) % 2 == 0 ? 0.02f : -0.02f) + 0.035f * Mathf.Sin(x * 1.7f + y * 0.31f) * Mathf.Sin(y * 1.3f + x * 0.17f);
            return x < 2 ? 0.8f : x == 4 && y % 4 < 2 ? 0.84f : 1f + weave;
        }

        /// <summary>How light a texel of the rope is: its strands aslant across it, round and dark where they meet, finely fibred.</summary>
        public static float RopeShade(int x, int y)
        {
            float strand = (x + y * 0.5f) / (Size / 4f) % 1f, round = Mathf.Sin(strand * Mathf.PI);
            float fibre = 0.05f * Mathf.Sin((x * 0.5f + y) * 2f * Mathf.PI * 9f / Size);
            return 0.5f + 0.62f * Mathf.Sqrt(round) + fibre;
        }
    }
}
