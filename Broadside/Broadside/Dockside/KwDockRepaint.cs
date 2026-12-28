using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A bundle decoration's albedo painted over in another wood: every texel its mask marks as wood
    /// (<c>bs_dock_&lt;id&gt;_wood.png</c>: a sawn face with its grain down or across the picture, or bark) takes the wood's own
    /// grain and colour (<see cref="KwPierSwatch"/>), shaded as light or as dark as the workshop painted that texel against the
    /// rest of the piece's wood, so its seams, knots, worn edges and weathered boards all stay. Its fittings
    /// (<see cref="Fitted"/>, by the bundle's own metal mask) take the wood's metal the same way where that wood's docks are
    /// fitted with one: silver, black metal, flametal, bloodgold; a tool, a kettle, an anchor or the bronze bell never does. Rope, cloth, stone and glass are left alone. Plain arithmetic on texels, the lowest row first.
    /// </summary>
    public static class KwDockRepaint
    {
        /// <summary>A mask's marks: sawn wood with its grain up and down the picture, with its grain across it, and bark.</summary>
        public const byte Down = 1, Across = 2, Bark = 3;

        // The decorations whose metal is fittings: bands, a shackle, shield bosses, a fire basket, a vane, a lantern's arm.
        private static readonly string[] Bands = { "bs_dock_mooringpost", "bs_dock_anchor", "bs_dock_shieldrack", "bs_dock_beacon", "bs_dock_vane", "bs_dock_lanternpole" };

        private const float Least = 0.25f, Most = 1.6f, Kept = 0.75f;

        // Each fitted wood's metal from its deepest shade to its light, as in its docks' bands (tools/pier/woods.py).
        private static readonly Dictionary<string, Color32[]> Metals = new Dictionary<string, Color32[]>
        {
            ["silverwood"] = new[] { new Color32(74, 80, 92, 255), new Color32(138, 146, 160, 255), new Color32(186, 193, 204, 255), new Color32(236, 240, 246, 255) },
            ["tarredwood"] = new[] { new Color32(21, 24, 22, 255), new Color32(45, 52, 47, 255), new Color32(68, 78, 70, 255), new Color32(122, 134, 124, 255) },
            ["ashwood"] = new[] { new Color32(30, 36, 45, 255), new Color32(66, 77, 93, 255), new Color32(104, 117, 138, 255), new Color32(176, 190, 212, 255) },
            ["timberwood"] = new[] { new Color32(104, 40, 11, 255), new Color32(170, 82, 20, 255), new Color32(212, 128, 28, 255), new Color32(246, 188, 82, 255) },
        };

        /// <summary>Whether a bundle's metal is fittings, which go with its wood.</summary>
        public static bool Fitted(string bundle) => System.Array.IndexOf(Bands, bundle) >= 0;

        /// <summary>The texels painted in a wood; the marks (and, where it has any, the metal, over 100) texel for texel with them.</summary>
        public static void Paint(Color32[] texels, byte[] marks, byte[]? metal, int wide, KwPierSwatch swatch, KwPierKind kind)
        {
            float wood = Mean(texels, i => marks[i] != 0), iron = metal != null ? Mean(texels, i => marks[i] == 0 && metal[i] > 100) : 0f;
            Metals.TryGetValue(kind.Id, out Color32[]? bar);
            for (int i = 0; i < texels.Length; i++)
            {
                if (marks[i] != 0 && wood > 0f)
                    texels[i] = Shaded(Grain(swatch, marks[i], i % wide, i / wide), Mathf.Clamp(1f - Kept + Kept * Light(texels[i]) / wood, Least, Most));
                else if (bar != null && metal != null && metal[i] > 100 && iron > 0f)
                    texels[i] = Ramp(bar, 0.5f + 0.5f * (Light(texels[i]) / iron - 1f));
            }
        }

        // The wood's texel for a place in the picture: along the grain the way the mark says it runs.
        private static Color32 Grain(KwPierSwatch swatch, byte mark, int x, int y)
        {
            (int along, int across) = mark == Across ? (x, y) : (y, x);
            return (mark == Bark ? swatch.Bark : swatch.Sawn)[across % KwPierSwatch.High * KwPierSwatch.Long + along % KwPierSwatch.Long];
        }

        private static float Light(Color32 c) => (c.r + c.g + c.b) / 3f;

        private static float Mean(Color32[] texels, System.Func<int, bool> counts)
        {
            (double sum, int count) = (0, 0);
            for (int i = 0; i < texels.Length; i++)
            {
                if (counts(i))
                    (sum, count) = (sum + Light(texels[i]), count + 1);
            }
            return count > 0 ? (float)(sum / count) : 0f;
        }

        private static Color32 Shaded(Color32 c, float shade) => new Color32(Byte(c.r * shade), Byte(c.g * shade), Byte(c.b * shade), 255);

        private static Color32 Ramp(Color32[] bar, float t)
        {
            float at = Mathf.Clamp01(t) * (bar.Length - 1);
            int i = Mathf.Min((int)at, bar.Length - 2);
            return Color32.Lerp(bar[i], bar[i + 1], at - i);
        }

        private static byte Byte(float v) => (byte)Mathf.Clamp(v, 0f, 255f);
    }
}
