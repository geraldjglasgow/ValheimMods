using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The way a person would walk from a place to where people already go (<see cref="KwDecorTrails"/>): the cheapest way over
    /// the walkable cells to the nearest one of them, straight and diagonal steps, a little dearer beside anything that stands,
    /// on steep ground, at the water's edge, through a scene's room and much dearer across the dry dock; each way found is one of theirs for the next. The
    /// costs are small whole numbers, so the open cells are kept in a ring of lists by cost. Plain arithmetic.
    /// </summary>
    public sealed class KwDecorRoute
    {
        private const int Straight = 10, Diagonal = 14, Beside = 10, Steep = 10, Shore = 4, InRoom = 6, OnDock = 20, Most = 1600, Ring = 96;
        private const float Round = 0.25f, Level = 0.94f;
        private readonly KwDecorGrid grid;
        private readonly bool[] walked;
        private readonly int[] price, cost, from;
        private readonly List<int>[] open = new List<int>[Ring];

        public KwDecorRoute(KwDecorLayout layout)
        {
            grid = layout.Area.Grid;
            int count = grid.Cells.Length;
            (walked, price, cost, from) = (new bool[count], new int[count], new int[count], new int[count]);
            for (int n = 0; n < Ring; n++)
                open[n] = new List<int>();
            for (int k = 0; k < count; k++)
            {
                KwCell cell = grid.Cells[k];
                walked[k] = cell.Has(KwCellMark.Path);
                price[k] = !KwDecorFields.Walks(cell) ? -1 : (cell.Up < Level ? Steep : 0) + (cell.Has(KwCellMark.Shore) && cell.Kind == KwCellKind.Ground ? Shore : 0);
            }
            if (layout.Area.DryDock is KwDecorBox dock)
                Over(dock, k => price[k] += price[k] >= 0 ? OnDock : 0);
            foreach (KwPlacedScene scene in layout.Scenes)
                Over(scene.Boxes[0], k => price[k] += price[k] >= 0 ? InRoom : 0);
            foreach (KwDecorPlan plan in layout.Plans)
                Over(plan.Box.Grown(plan.Kind.Fit.InPath || plan.Kind.Fit.Hangs ? 0f : Round), k => price[k] = plan.Kind.Fit.InPath || plan.Kind.Fit.Hangs ? price[k] : -1);
            Edges();
        }

        // Every cell a box covers.
        private void Over(KwDecorBox box, System.Action<int> mark)
        {
            Vector2 c = grid.Coords(box.Centre);
            float r = Mathf.Sqrt(box.HalfX * box.HalfX + box.HalfZ * box.HalfZ) / KwDecorGrid.Step + 1f;
            int i1 = Mathf.Min(grid.N, Mathf.CeilToInt(c.x + r)), j1 = Mathf.Min(grid.N, Mathf.CeilToInt(c.y + r));
            for (int j = Mathf.Max(0, Mathf.FloorToInt(c.y - r)); j < j1; j++)
            {
                for (int i = Mathf.Max(0, Mathf.FloorToInt(c.x - r)); i < i1; i++)
                {
                    if (box.Contains(grid.At(i, j)))
                        mark(grid.Index(i, j));
                }
            }
        }

        // Dearer beside what cannot be walked.
        private void Edges()
        {
            for (int k = 0; k < price.Length; k++)
            {
                for (int dir = 0; price[k] >= 0 && dir < 4; dir++)
                {
                    int beside = grid.Next(k, dir);
                    if (beside >= 0 && price[beside] == -1)
                    {
                        price[k] += Beside;
                        break;
                    }
                }
            }
        }

        /// <summary>The cells from a start to the nearest walked one, now walked too; null when there is no way. The first of all is only marked.</summary>
        public List<int>? From(int start)
        {
            bool any = System.Array.IndexOf(walked, true) >= 0;
            int end = any && !walked[start] ? Search(start) : -1;
            walked[start] |= !any;
            if (end < 0)
                return null;
            List<int> way = new List<int>();
            for (int k = end; k >= 0; k = from[k])
                way.Add(k);
            foreach (int k in way)
                walked[k] = true;
            return way;
        }

        private int Search(int start)
        {
            for (int k = 0; k < cost.Length; k++)
                (cost[k], from[k]) = (int.MaxValue, -1);
            foreach (List<int> list in open)
                list.Clear();
            cost[start] = 0;
            open[0].Add(start);
            for (int at = 0; at < Most; at++)
            {
                List<int> list = open[at % Ring];
                for (int n = 0; n < list.Count; n++)
                {
                    int k = list[n];
                    if (cost[k] != at)
                        continue;
                    if (walked[k])
                        return k;
                    Spread(k, at);
                }
                list.Clear();
            }
            return -1;
        }

        private void Spread(int k, int at)
        {
            int i = k % grid.N, j = k / grid.N;
            for (int dj = -1; dj <= 1; dj++)
            {
                for (int di = -1; di <= 1; di++)
                {
                    if ((di == 0 && dj == 0) || !grid.Inside(i + di, j + dj))
                        continue;
                    int to = grid.Index(i + di, j + dj);
                    if (price[to] < 0)
                        continue;
                    int sum = at + (di == 0 || dj == 0 ? Straight : Diagonal) + price[to];
                    if (sum >= cost[to])
                        continue;
                    (cost[to], from[to]) = (sum, k);
                    open[sum % Ring].Add(to);
                }
            }
        }
    }
}
