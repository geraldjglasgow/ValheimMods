using System;
using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// A stone tier's blocks. The game's plain stone is rough, so its blocks are the game's own lumpy meshes, worked to size
    /// (<see cref="Hewn"/>); black marble and grausten are cut smooth in the game, so theirs are sawn blocks with a chamfered
    /// edge in the game's texture at its own scale. The shapes are written once against this.
    /// </summary>
    public sealed class Mason
    {
        /// <summary>The paved stone floor (the 4 m one: tiles of a metre).</summary>
        private static readonly Look paving = Look.Of("stone_floor", "stonefloor", "stonefloor_worn");

        private static readonly Swatch marble = new Swatch(Look.Of("blackmarble_1x1", "blackmarble", "blackmarble_worn"), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 4f, 4f, true);
        private static readonly Swatch grausten = new Swatch(Look.Of("Piece_grausten_wall_2x2", "Grausten_mat", "Grausten_Broken_mat"), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 2.6f, 2.6f, true);

        private static readonly Dictionary<Tier, Mason> all = new Dictionary<Tier, Mason>
        {
            [Tier.Stone] = new Mason(Tier.Stone, Swatches.Stone, new Swatch(paving, Rect.MinMaxRect(0.006f, 0.004f, 0.245f, 0.053f), false, 4f, 1f),
                () => Hewn.From("stone_wall_1x1", "new/stone_hgih", Looks.Stone), () => Hewn.From("stone_wall_2x1", "new/stone_hgih", Looks.Stone),
                () => Hewn.From("stone_wall_4x2", "New/stone_high", Looks.Stone), () => Hewn.From("stone_floor", "new/high", paving)),
            [Tier.Marble] = Smooth(Tier.Marble, marble, 0.035f),
            [Tier.Grausten] = Smooth(Tier.Grausten, grausten, 0.028f),
        };

        private readonly Func<Hewn> block, two, slab, tiles;

        private Mason(Tier tier, Swatch face, Swatch pavingSide, Func<Hewn> block, Func<Hewn> two, Func<Hewn> slab, Func<Hewn> tiles)
        {
            (Tier, Face, PavingSide, this.block, this.two, this.slab, this.tiles) = (tier, face, pavingSide, block, two, slab, tiles);
        }

        public static Mason Of(Tier tier) => all[tier];

        public Tier Tier { get; }

        /// <summary>A cut through the stone.</summary>
        public Swatch Face { get; }

        /// <summary>The paved floor's side, 1 m high.</summary>
        public Swatch PavingSide { get; }

        /// <summary>The look of its hinges, bands and grates.</summary>
        public Swatch Iron => Tier.Metal.Swatch;

        /// <summary>Its blocks are sawn smooth; plain stone's are rough.</summary>
        public bool Sawn => Tier != Tier.Stone;

        /// <summary>A block 1 m each way, its middle at the origin.</summary>
        public Hewn Block() => block();

        /// <summary>The long block, 2 m by 1 m by 1 m.</summary>
        public Hewn Long() => two();

        /// <summary>The big wall slab, 4 m by 2 m by 1 m.</summary>
        public Hewn Slab() => slab();

        /// <summary>A paved floor, 4 m by 4 m in tiles of 1 m, 1 m thick.</summary>
        public Hewn Paving() => tiles();

        /// <summary>A sawn block of any size, scored every half metre so it can be bent; plain stone's is its rough block stretched.</summary>
        public Hewn Sized(Vector3 size, float bevel = 0.03f) => Sawn ? Hewn.Sawn(size, Face, bevel) : Block().Scale(size.x, size.y, size.z);

        private static Mason Smooth(Tier tier, Swatch face, float bevel)
        {
            Hewn Cut(float x, float y, float z) => Hewn.Sawn(new Vector3(x, y, z), face, bevel);
            Hewn Tiles()
            {
                Hewn all = Cut(1f, 1f, 1f).Move(-1.5f, 0f, -1.5f);
                for (int i = 1; i < 16; i++)
                    all.With(Cut(1f, 1f, 1f).Move(i % 4 - 1.5f, 0f, i / 4 - 1.5f));
                return all;
            }
            return new Mason(tier, face, face, () => Cut(1f, 1f, 1f), () => Cut(2f, 1f, 1f),
                () => Cut(2f, 2f, 1f).Move(-1f, 0f, 0f).With(Cut(2f, 2f, 1f).Move(1f, 0f, 0f)), Tiles);
        }
    }
}