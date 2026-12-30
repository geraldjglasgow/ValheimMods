using UnityEngine;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// The block a picture is cut into: its size, and how wide the rim is that is left standing round the cut back field, at
    /// its sides and at its top and foot. A border that runs on has no rim at the ends it runs on through.
    /// </summary>
    public sealed class Tablet
    {
        public static readonly Tablet Large = new Tablet(2f, 2f, 0.09f, 0.09f), Tall = new Tablet(1f, 2f, 0.08f, 0.09f);

        // The corner's rim is a little wider than the borders', or the cut sides of both would lie in one plane where they meet.
        public static readonly Tablet Strip = new Tablet(2f, 0.5f, 0f, 0.055f), Upright = new Tablet(0.5f, 2f, 0.055f, 0f), Corner = new Tablet(0.5f, 0.5f, 0.058f, 0.058f);

        private Tablet(float wide, float high, float side, float rim)
        {
            (Wide, High, Side, Rim) = (wide, high, side, rim);
        }

        public float Wide { get; }
        public float High { get; }
        public float Side { get; }
        public float Rim { get; }

        /// <summary>The room for the picture, whose origin is the middle of its foot.</summary>
        public Vector2 Field => new Vector2(Wide - Side * 2f, High - Rim * 2f);
    }

    /// <summary>One saga stone as data, made in every stone: its shape's name, block and picture, what it costs and the trophy it is known by.</summary>
    public sealed class SagaStone
    {
        public SagaStone(string shape, Tablet tablet, Picture picture, int units, string trophy = null)
        {
            (Shape, Tablet, Picture, Units, Trophy) = (shape, tablet, picture, units, trophy);
        }

        /// <summary>Its part of the prefab names (a save key).</summary>
        public string Shape { get; }
        public Tablet Tablet { get; }
        public Picture Picture { get; }

        /// <summary>What it costs of its stone.</summary>
        public int Units { get; }

        /// <summary>The item the player must have held before the hammer shows it; null for none.</summary>
        public string Trophy { get; }
    }
}
