using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A dock material's wood as a plain stretch of it, for whatever else is made of that wood (the dockside decorations,
    /// <see cref="KwDockRepaint"/> and <see cref="KwDockLooks"/>): 512 texels along the grain by 64 across, sawn and in its
    /// bark, cut out of its atlas (<see cref="KwPierAtlas"/>). A later material's are painted for it at the foot of the atlas
    /// and repeat both ways; core wood's and fine wood's are laid together from the middles of their strips. Read once, when a
    /// material is first worn, and only where there is a screen.
    /// </summary>
    public sealed class KwPierSwatch
    {
        public const int Long = 512, High = 64;

        private static readonly Dictionary<string, KwPierSwatch?> cut = new Dictionary<string, KwPierSwatch?>();
        private Texture2D? picture;

        private KwPierSwatch(string name, Color32[] sawn, Color32[] bark)
        {
            (Name, Sawn, Bark) = (name, sawn, bark);
        }

        private string Name { get; }

        /// <summary>Its sawn face, a row across the grain after another, each <see cref="Long"/> texels along it.</summary>
        public Color32[] Sawn { get; }

        /// <summary>The same in its bark, or its roughest face where it has none.</summary>
        public Color32[] Bark { get; }

        /// <summary>The sawn face as a texture that repeats both ways.</summary>
        public Texture2D Picture => picture != null ? picture : picture = Draw();

        /// <summary>A material's; null (logged by <see cref="KwPierLooks"/>) when its atlas is not embedded.</summary>
        public static KwPierSwatch? Of(KwPierKind kind)
        {
            if (cut.TryGetValue(kind.Id, out KwPierSwatch? known))
                return known;
            Texture2D? atlas = KwTextures.Load("bs_pier_" + kind.Id + ".png", false, TextureWrapMode.Clamp, TextureWrapMode.Clamp, readable: true);
            if (atlas == null)
                return cut[kind.Id] = null;
            Color32[] texels = atlas.GetPixels32();
            Object.Destroy(atlas);
            return cut[kind.Id] = Cut(kind, texels);
        }

        /// <summary>A material's cut from its atlas's texels, as Unity has them (the lowest row first).</summary>
        public static KwPierSwatch Cut(KwPierKind kind, Color32[] atlas)
        {
            KwPierAtlas layout = KwPierAtlas.Of(kind);
            string name = "bs_pier_" + kind.Id + "_wood";
            return kind.Style != null
                ? new KwPierSwatch(name, Block(atlas, 0), Block(atlas, Long))
                : new KwPierSwatch(name, Strips(atlas, layout.Boards), Strips(atlas, layout.Poles ?? layout.Timbers));
        }

        // The painted stretch from a column on.
        private static Color32[] Block(Color32[] atlas, int column)
        {
            Color32[] block = new Color32[Long * High];
            for (int row = 0; row < High; row++)
                System.Array.Copy(atlas, Row(KwPierAtlas.Plain + row) + column, block, row * Long, Long);
            return block;
        }

        // The middles of strip after strip, their edges (a board's shaded sides) left out.
        private static Color32[] Strips(Color32[] atlas, KwPierStrips strips)
        {
            Color32[] block = new Color32[Long * High];
            int edge = strips.Height / 6 + 1, inner = strips.Height - 2 * edge;
            for (int row = 0; row < High; row++)
            {
                Vector2 corner = strips.Corner(row / inner % strips.Count);
                System.Array.Copy(atlas, Row((int)corner.y + edge + row % inner) + (int)corner.x, block, row * Long, Long);
            }
            return block;
        }

        // Where a row of the atlas, counted from its top, starts in the texels.
        private static int Row(int fromTop) => (KwPierAtlas.Size - 1 - fromTop) * KwPierAtlas.Size;

        private Texture2D Draw()
        {
            Texture2D made = new Texture2D(Long, High, TextureFormat.RGBA32, true) { name = Name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            made.SetPixels32(Sawn);
            made.Apply(true);
            KwTextures.Settle(made);
            return made;
        }
    }
}
