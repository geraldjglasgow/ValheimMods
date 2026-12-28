using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The true way to something wide seen from near it (the water, a path), smoothed: the area blurred over about 3 m each
    /// way, cells that say nothing (a rock or a house at the shore) left out, and the way the blur rises. Along a straight
    /// shoreline that is square to it at any angle; along a crooked one it follows the bays and not every stone. Three box
    /// blurs along rows and columns, one a step (<see cref="Step"/>), plain arithmetic.
    /// </summary>
    public sealed class KwDecorFlow
    {
        private const int Radius = 5, Passes = 3, Apart = 2;
        private const float Least = 0.004f;
        private readonly KwDecorGrid grid;
        private readonly float[] field, known, spare;
        private int pass;

        /// <param name="value">How much of it a cell is (0 to 1).</param>
        /// <param name="counts">Whether the cell says anything.</param>
        public KwDecorFlow(KwDecorGrid grid, Func<int, float> value, Func<int, bool> counts)
        {
            this.grid = grid;
            int count = grid.Cells.Length;
            (field, known, spare) = (new float[count], new float[count], new float[count]);
            for (int k = 0; k < count; k++)
                (field[k], known[k]) = counts(k) ? (value(k), 1f) : (0f, 0f);
        }

        /// <summary>One more of its blurs; true once it can be asked.</summary>
        public bool Step()
        {
            if (pass < 2 * Passes)
                Blur(pass % 2 == 0 ? field : known, spare);
            else if (pass == 2 * Passes)
            {
                for (int k = 0; k < field.Length; k++)
                    field[k] = known[k] > 1e-4f ? field[k] / known[k] : 0f;
            }
            return pass++ >= 2 * Passes;
        }

        // Along the rows, then the columns.
        private void Blur(float[] cells, float[] spare)
        {
            for (int line = 0; line < grid.N; line++)
                Line(cells, spare, line * grid.N, 1);
            for (int line = 0; line < grid.N; line++)
                Line(spare, cells, line, grid.N);
        }

        // Each cell the mean of those within the radius along the line, those past its ends left out.
        private void Line(float[] from, float[] to, int start, int step)
        {
            (float sum, int held) = (0f, 0);
            for (int t = 0; t < Radius && t < grid.N; t++)
                (sum, held) = (sum + from[start + t * step], held + 1);
            for (int t = 0; t < grid.N; t++)
            {
                if (t + Radius < grid.N)
                    (sum, held) = (sum + from[start + (t + Radius) * step], held + 1);
                if (t - Radius - 1 >= 0)
                    (sum, held) = (sum - from[start + (t - Radius - 1) * step], held - 1);
                to[start + t * step] = sum / held;
            }
        }

        /// <summary>The level way toward more of it from a cell; zero too far from any to tell.</summary>
        public Vector3 Way(int k)
        {
            int i = k % grid.N, j = k / grid.N;
            float x = At(i + Apart, j) - At(i - Apart, j), z = At(i, j + Apart) - At(i, j - Apart);
            if (x * x + z * z < Least * Least)
                return Vector3.zero;
            return (grid.Right * x + grid.Forward * z).normalized;
        }

        private float At(int i, int j) => field[grid.Index(Mathf.Clamp(i, 0, grid.N - 1), Mathf.Clamp(j, 0, grid.N - 1))];
    }
}
