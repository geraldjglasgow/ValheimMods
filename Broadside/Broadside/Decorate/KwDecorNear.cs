using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The nearest of some cells (the water, the paths, the walls) from every cell of the read area, as the crow flies: which
    /// one, how far and the way there. Two sweeps over the grid, each cell taking the nearest its neighbours know. Plain
    /// arithmetic.
    /// </summary>
    public sealed class KwDecorNear
    {
        /// <summary>The distance where there is none, metres.</summary>
        public const float None = 1000f;

        private readonly KwDecorGrid grid;
        private readonly int[] seed;

        public KwDecorNear(KwDecorGrid grid, Func<int, bool> seeds)
        {
            this.grid = grid;
            seed = new int[grid.Cells.Length];
            for (int k = 0; k < seed.Length; k++)
                seed[k] = seeds(k) ? k : -1;
            for (int j = 0; j < grid.N; j++)
                Row(j, -1);
            for (int j = grid.N - 1; j >= 0; j--)
                Row(j, 1);
        }

        // One row from the row before it in the sweep, then along it both ways.
        private void Row(int j, int from)
        {
            for (int i = 0; i < grid.N; i++)
            {
                for (int side = -1; side <= 1; side++)
                    Take(i, j, i + side, j + from);
                Take(i, j, i - 1, j);
            }
            for (int i = grid.N - 1; i >= 0; i--)
                Take(i, j, i + 1, j);
        }

        private void Take(int i, int j, int ni, int nj)
        {
            if (!grid.Inside(ni, nj))
                return;
            int k = grid.Index(i, j), theirs = seed[grid.Index(ni, nj)];
            if (theirs >= 0 && (seed[k] < 0 || Squared(k, theirs) < Squared(k, seed[k])))
                seed[k] = theirs;
        }

        private int Squared(int a, int b)
        {
            int di = a % grid.N - b % grid.N, dj = a / grid.N - b / grid.N;
            return di * di + dj * dj;
        }

        /// <summary>The nearest one's cell; -1 for none in the area.</summary>
        public int Of(int k) => seed[k];

        /// <summary>Metres to the nearest one's middle.</summary>
        public float Distance(int k) => seed[k] < 0 ? None : Mathf.Sqrt(Squared(k, seed[k])) * KwDecorGrid.Step;

        /// <summary>The level way to it; zero on it or for none.</summary>
        public Vector3 Way(int k)
        {
            if (seed[k] < 0 || seed[k] == k)
                return Vector3.zero;
            return (grid.At(seed[k]) - grid.At(k)).normalized;
        }
    }
}
