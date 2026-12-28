using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a layout does to the ground (DECORATE.md, "On the ground" and "Worn ground"), a point a metre as the game's
    /// terrain has them: the height a point is brought to, and how much bare dirt shows there. Plain data.
    /// </summary>
    public sealed class KwGroundMap
    {
        /// <summary>Less dirt than this is left out.</summary>
        public const float Least = 0.08f;

        private readonly float[] heights, dirt;

        public KwGroundMap(int x0, int z0, int wide, int deep)
        {
            (X0, Z0, Wide, Deep) = (x0, z0, wide, deep);
            (heights, dirt) = (new float[wide * deep], new float[wide * deep]);
            for (int i = 0; i < heights.Length; i++)
                heights[i] = float.NaN;
        }

        /// <summary>Its first point and how many each way, in whole world metres.</summary>
        public int X0 { get; }
        public int Z0 { get; }
        public int Wide { get; }
        public int Deep { get; }

        /// <summary>How many points are brought to another height, and how many are worn to dirt.</summary>
        public int Levelled { get; private set; }
        public int Worn { get; private set; }

        public bool Any => Levelled > 0 || Worn > 0;

        private bool Inside(int x, int z) => x >= X0 && z >= Z0 && x < X0 + Wide && z < Z0 + Deep;

        private int Index(int x, int z) => (z - Z0) * Wide + x - X0;

        /// <summary>The height a point is brought to, world metres; null for as it lies.</summary>
        public float? Height(int x, int z) => Inside(x, z) && !float.IsNaN(heights[Index(x, z)]) ? heights[Index(x, z)] : (float?)null;

        /// <summary>How much dirt shows at a point, 0 to 1.</summary>
        public float Dirt(int x, int z) => Inside(x, z) ? dirt[Index(x, z)] : 0f;

        public void Bring(int x, int z, float y)
        {
            if (!Inside(x, z))
                return;
            Levelled += float.IsNaN(heights[Index(x, z)]) ? 1 : 0;
            heights[Index(x, z)] = y;
        }

        /// <summary>At least this much dirt at a point.</summary>
        public void Wear(int x, int z, float share)
        {
            if (!Inside(x, z) || share < Least)
                return;
            int i = Index(x, z);
            Worn += dirt[i] <= 0f ? 1 : 0;
            dirt[i] = Mathf.Max(dirt[i], Mathf.Clamp01(share));
        }

        /// <summary>Every point with something to do.</summary>
        public IEnumerable<(int X, int Z)> Points()
        {
            for (int i = 0; i < heights.Length; i++)
            {
                if (!float.IsNaN(heights[i]) || dirt[i] > 0f)
                    yield return (X0 + i % Wide, Z0 + i / Wide);
            }
        }
    }
}
