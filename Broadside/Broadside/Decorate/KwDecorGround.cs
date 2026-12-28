using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The ground and the water in the read area (DECORATE.md, "Reading the area"). Painted ground (the hoe's path, a paved
    /// road) is a path kept clear where its strip is 4.5 m across or less; a wider painted yard is open ground. Each cell's
    /// distance to the nearest water as the crow flies (up to 16 m); dry walkable ground within 1.5 m of water and the
    /// waterline itself (0.4 m deep at most, beside dry ground) are the shore.
    /// </summary>
    public static class KwDecorGround
    {
        private const float PathWidth = 4.5f, ShoreReach = 1.5f, Waterline = 0.4f, Far = 16f, Step = KwDecorGrid.Step;

        public static void Read(KwDecorArea area)
        {
            Paths(area.Grid);
            Water(area.Grid);
        }

        private static void Paths(KwDecorGrid grid)
        {
            int count = grid.Cells.Length;
            int[] rx = new int[count], px = new int[count], rz = new int[count], pz = new int[count];
            KwDecorRuns.Along(grid, 0, k => grid.Cells[k].Has(KwCellMark.Paint) ? 0 : -1, rx, px);
            KwDecorRuns.Along(grid, 1, k => grid.Cells[k].Has(KwCellMark.Paint) ? 0 : -1, rz, pz);
            for (int k = 0; k < count; k++)
            {
                if (grid.Cells[k].Has(KwCellMark.Paint) && Mathf.Min(rx[k], rz[k]) * Step <= PathWidth)
                    grid.Cells[k].Marks |= KwCellMark.Path;
            }
        }

        // Distance to water from every cell, and the shore.
        private static void Water(KwDecorGrid grid)
        {
            KwDecorNear near = new KwDecorNear(grid, k => grid.Cells[k].Kind == KwCellKind.Water);
            for (int k = 0; k < grid.Cells.Length; k++)
            {
                ref KwCell cell = ref grid.Cells[k];
                cell.Water = Mathf.Min(Far, near.Distance(k));
                bool dry = cell.Kind == KwCellKind.Ground && cell.Water <= ShoreReach;
                if (dry || (cell.Kind == KwCellKind.Water && cell.Depth <= Waterline && BesideDry(grid, k)))
                    cell.Marks |= KwCellMark.Shore;
            }
        }

        private static bool BesideDry(KwDecorGrid grid, int k)
        {
            for (int dir = 0; dir < 4; dir++)
            {
                int next = grid.Next(k, dir);
                if (next >= 0 && grid.Cells[next].Kind == KwCellKind.Ground)
                    return true;
            }
            return false;
        }
    }
}
