using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The layout of a dock material's texture atlas, <c>bs_pier_&lt;material&gt;.png</c> (1024 px square; the first three painted
    /// in the asset workshop: <c>ValheimAssets/Assets/Ships/Keelwright/PierPlanks</c>, whose <c>atlas.py</c> this mirrors; the
    /// later ones by <c>Broadside/tools/pier/paint.py</c>; change both together). Pixel rows count from the image's top. The top 16 px are a row of 64 end-grain tiles, 16 px square; under
    /// them the square timbers (8 px across, 0.2 m) or, for core wood, the bark round a log (32 px, periodic across); for
    /// wood (the rough tier) then round poles with bark patches (24 px round, periodic), twisted rope (8 px round) and
    /// narrow boards (8 px, 0.186 m); then the deck boards, a board's width across. The later materials have metal bands (8 px)
    /// before their boards and, in the last 64 rows, plain wood that repeats both ways (<see cref="Plain"/>). Every strip is 512 px long with the
    /// grain along u, at <see cref="Density"/> px a metre, two side by side in a row; every strip's top and height a
    /// multiple of four texels, so no compressed block or near mip level mixes two of them.
    /// </summary>
    public sealed class KwPierAtlas
    {
        public const int Size = 1024, Length = 512, Tile = 16, Ends = 64;

        /// <summary>Texels a metre along the grain (Broadside's pieces).</summary>
        public const float Density = 43f;

        // wood: 40 timbers, 16 poles, 4 ropes, 64 narrow and 64 wide boards; core wood: 24 barks, 104 boards; fine wood:
        // 64 timbers, 188 boards.
        private static readonly KwPierAtlas Wood = new KwPierAtlas(new KwPierStrips(16, 8, 20, 0.2f), new KwPierStrips(640, 12, 32, 0.28f))
        {
            Poles = new KwPierStrips(176, 24, 8, 1f), Ropes = new KwPierStrips(368, 8, 2, 1f), Narrow = new KwPierStrips(384, 8, 32, 0.186f),
        };

        private static readonly KwPierAtlas CoreWood = new KwPierAtlas(new KwPierStrips(16, 32, 12, 0.75f), new KwPierStrips(400, 12, 52, 0.3f));
        private static readonly KwPierAtlas FineWood = new KwPierAtlas(new KwPierStrips(16, 8, 32, 0.2f), new KwPierStrips(272, 8, 94, 0.18f));

        // ancient bark and Yggdrasil wood: bark round everything that is not a board, their logs' strips their timbers' too.
        private static readonly Dictionary<string, KwPierAtlas> Later = new Dictionary<string, KwPierAtlas>
        {
            ["elderbark"] = new KwPierAtlas(new KwPierStrips(16, 32, 10, 0.75f), new KwPierStrips(368, 12, 49, 0.3f)) { Metal = Bands(336) },
            ["silverwood"] = new KwPierAtlas(new KwPierStrips(16, 8, 24, 0.2f), new KwPierStrips(240, 8, 90, 0.2f)) { Metal = Bands(208) },
            ["tarredwood"] = new KwPierAtlas(new KwPierStrips(16, 12, 16, 0.26f), new KwPierStrips(240, 12, 60, 0.27f)) { Metal = Bands(208) },
            ["yggdrasil"] = new KwPierAtlas(new KwPierStrips(16, 24, 10, 0.6f), new KwPierStrips(288, 8, 84, 0.19f)) { Metal = Bands(256) },
            ["ashwood"] = new KwPierAtlas(new KwPierStrips(16, 12, 16, 0.28f), new KwPierStrips(240, 12, 60, 0.29f)) { Metal = Bands(208) },
            ["timberwood"] = new KwPierAtlas(new KwPierStrips(16, 8, 12, 0.2f), new KwPierStrips(336, 8, 78, 0.2f)) { Poles = new KwPierStrips(112, 24, 8, 1f), Metal = Bands(304) },
        };

        /// <summary>The first row and the height of the plain wood at the foot of a later material's atlas.</summary>
        public const int Plain = 960, PlainHeight = 64;

        private static KwPierStrips Bands(int top) => new KwPierStrips(top, 8, 4, 0.08f);

        private KwPierAtlas(KwPierStrips timbers, KwPierStrips boards)
        {
            (Timbers, Boards) = (timbers, boards);
        }

        /// <summary>The square timbers' strips, or core wood's bark.</summary>
        public KwPierStrips Timbers { get; }

        /// <summary>The deck boards' strips (wood's wider boards).</summary>
        public KwPierStrips Boards { get; }

        /// <summary>Wood's narrow boards, round poles and rope; null for the other materials.</summary>
        public KwPierStrips? Narrow { get; private set; }
        public KwPierStrips? Poles { get; private set; }
        public KwPierStrips? Ropes { get; private set; }

        /// <summary>The later materials' metal bands; null for the first three.</summary>
        public KwPierStrips? Metal { get; private set; }

        public static KwPierAtlas Of(KwPierKind kind) => Later.TryGetValue(kind.Id, out KwPierAtlas atlas) ? atlas
            : kind == KwPierKinds.CoreWood ? CoreWood : kind == KwPierKinds.FineWood ? FineWood : Wood;

        /// <summary>A family's strips (<see cref="KwPierUv.Boards"/> ...): one the atlas lacks falls back to the boards or the timbers.</summary>
        public KwPierStrips Family(int family) => family switch
        {
            KwPierUv.Narrow => Narrow ?? Boards,
            KwPierUv.Poles => Poles ?? Timbers,
            KwPierUv.Ropes => Ropes ?? Timbers,
            KwPierUv.Metal => Metal ?? Timbers,
            KwPierUv.Timbers => Timbers,
            _ => Boards,
        };

        /// <summary>Whether the atlas has strips of its own for that family (wood's narrow boards, poles and rope).</summary>
        public bool Has(int family) => family switch
        {
            KwPierUv.Narrow => Narrow != null,
            KwPierUv.Poles => Poles != null,
            KwPierUv.Ropes => Ropes != null,
            KwPierUv.Metal => Metal != null,
            _ => true,
        };

        /// <summary>The texture coordinate of a point in the image, in pixels right and down from its top left corner.</summary>
        public static Vector2 At(float x, float y) => new Vector2(x / Size, 1f - y / Size);

        /// <summary>The middle of an end-grain tile, in pixels.</summary>
        public static Vector2 TileMiddle(int tile) => new Vector2(tile * Tile + Tile * 0.5f, Tile * 0.5f);
    }

    /// <summary>One kind of strip in an atlas: rows of two strips from pixel row <see cref="Top"/>, each <see cref="Height"/> px, standing for <see cref="Across"/> metres across the grain.</summary>
    public sealed class KwPierStrips
    {
        public KwPierStrips(int top, int height, int rows, float across)
        {
            (Top, Height, Rows, Across) = (top, height, rows, across);
        }

        public int Top { get; }
        public int Height { get; }
        public int Rows { get; }
        public float Across { get; }

        public int Count => Rows * 2;

        /// <summary>A strip's top left corner in pixels (the first two side by side in the first row, and so on down).</summary>
        public Vector2 Corner(int i) => new Vector2(i % 2 * KwPierAtlas.Length, Top + i / 2 * Height);
    }
}
