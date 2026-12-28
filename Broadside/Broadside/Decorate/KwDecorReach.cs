using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Whether a turned rectangle lies on cells that all pass a test (standable ground, somewhere people walk), at any angle:
    /// every cell's distance to the nearest failing one, worked out once, so most rectangles are answered by one look at
    /// their middle and only those near something are walked over, half a metre a step. Plain arithmetic.
    /// </summary>
    public sealed class KwDecorReach
    {
        private const float Every = 0.5f, Inset = 0.05f, HalfCell = 0.36f;
        private readonly KwDecorGrid grid;
        private readonly KwDecorNear failing;

        public KwDecorReach(KwDecorGrid grid, Func<int, bool> bad)
        {
            this.grid = grid;
            failing = new KwDecorNear(grid, bad);
        }

        /// <summary>No failing cell under the rectangle; with <paramref name="inside"/> it must also lie wholly in the area.</summary>
        public bool Clear(KwDecorBox box, bool inside)
        {
            if (inside && !Within(box))
                return false;
            if (grid.CellOf(box.Centre, out int middle))
            {
                float far = failing.Distance(middle);
                if (far <= 0f)
                    return false;
                if (far - HalfCell > Mathf.Sqrt(box.HalfX * box.HalfX + box.HalfZ * box.HalfZ))
                    return true;
            }
            return Walked(box);
        }

        private bool Within(KwDecorBox box)
        {
            for (int c = 0; c < 4; c++)
            {
                if (!grid.Contains(box.Corner(c)))
                    return false;
            }
            return true;
        }

        private bool Walked(KwDecorBox box)
        {
            float hx = Mathf.Max(0f, box.HalfX - Inset), hz = Mathf.Max(0f, box.HalfZ - Inset);
            int across = Mathf.Max(1, Mathf.CeilToInt(2f * hx / Every)), along = Mathf.Max(1, Mathf.CeilToInt(2f * hz / Every));
            Vector3 forward = box.Forward, corner = box.Centre - box.Right * hx - forward * hz;
            Vector3 stepX = box.Right * (2f * hx / across), stepZ = forward * (2f * hz / along);
            for (int i = 0; i <= across; i++)
            {
                Vector3 row = corner + stepX * i;
                for (int j = 0; j <= along; j++)
                {
                    if (grid.CellOf(row + stepZ * j, out int k) && failing.Of(k) == k)
                        return false;
                }
            }
            return true;
        }
    }
}
