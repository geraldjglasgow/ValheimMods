using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What the layout asks of an area again and again, worked out once its cells are read, a field a step
    /// (<see cref="Step"/>; DECORATE.md, "Scenes"): the nearest path (a painted path, a door's side, a ladder's foot, a
    /// station's front, a dock's entry), water and wall from every cell, the true ways to the water and the paths, smoothed
    /// (<see cref="KwDecorFlow"/>), the yard's heart (the dry dock, else a ship or workbench, else the middle of the open
    /// ground), the ways into the yard (where docks are stepped onto and painted paths cross the area's side; with neither,
    /// the path ends: doors, ladders, stations), the walkable heights' range, and where a standing piece may stand (dry level
    /// ground or a wide floor's open middle, nothing kept clear), the same on the land alone, where people walk, and where
    /// people walk or the water is. Plain arithmetic.
    /// </summary>
    public sealed class KwDecorFields
    {
        private const float Level = 0.94f, Walkable = 0.8f, PathReach = 12f;
        private const KwCellMark Kept = KwCellMark.Clear | KwCellMark.Path | KwCellMark.Lane | KwCellMark.Access;
        private readonly KwDecorArea area;
        private readonly Func<bool>[] steps;
        private readonly bool[] path;
        private int next;

        public KwDecorFields(KwDecorArea area)
        {
            this.area = area;
            KwCell[] cells = area.Grid.Cells;
            path = new bool[cells.Length];
            steps = new Func<bool>[]
            {
                () => Did(Paths),
                () => Did(() => WaterNear = new KwDecorNear(area.Grid, k => cells[k].Kind == KwCellKind.Water)),
                () => Did(() => WallNear = new KwDecorNear(area.Grid, k => cells[k].Has(KwCellMark.Wall))),
                () => (WaterFlow ??= new KwDecorFlow(area.Grid, k => cells[k].Kind == KwCellKind.Water || cells[k].Has(KwCellMark.Afloat) ? 1f : 0f, k => cells[k].Kind != KwCellKind.Blocked && cells[k].Kind != KwCellKind.None)).Step(),
                () => (PathFlow ??= new KwDecorFlow(area.Grid, k => path[k] ? 1f : 0f, k => true)).Step(),
                () => Did(() => Ground = new KwDecorReach(area.Grid, k => !Standable(cells[k]))),
                () => Did(() => Land = new KwDecorReach(area.Grid, k => !Standable(cells[k]) || cells[k].Kind != KwCellKind.Ground)),
                () => Did(() => Walk = new KwDecorReach(area.Grid, k => !Walks(cells[k]))),
                () => Did(() => WalkWet = new KwDecorReach(area.Grid, k => !Walks(cells[k]) && cells[k].Kind != KwCellKind.Water)),
                () => Did(Middle),
            };
        }

        private static bool Did(Action work)
        {
            work();
            return true;
        }

        /// <summary>A little more of them; true once all are worked out.</summary>
        public bool Step()
        {
            if (next < steps.Length && steps[next]())
                next++;
            return next >= steps.Length;
        }

        /// <summary>The nearest path or path end, water and cell beside a wall's face, from every cell.</summary>
        public KwDecorNear PathNear { get; private set; } = null!;
        public KwDecorNear WaterNear { get; private set; } = null!;
        public KwDecorNear WallNear { get; private set; } = null!;

        /// <summary>The smoothed ways to the water and to the paths.</summary>
        public KwDecorFlow WaterFlow { get; private set; } = null!;
        public KwDecorFlow PathFlow { get; private set; } = null!;

        /// <summary>A standing piece may stand here (dry level ground or a wide floor's open middle, nothing kept clear).</summary>
        public KwDecorReach Ground { get; private set; } = null!;

        /// <summary>As <see cref="Ground"/>, on the land itself (no floor).</summary>
        public KwDecorReach Land { get; private set; } = null!;

        /// <summary>People walk here (ground not too steep, any floor).</summary>
        public KwDecorReach Walk { get; private set; } = null!;

        /// <summary>People walk here or it is water.</summary>
        public KwDecorReach WalkWet { get; private set; } = null!;

        /// <summary>How many cells of a square nobody walks on (<see cref="KwDecorFacing"/>'s open ground).</summary>
        public KwDecorTable Unwalked { get; private set; } = null!;

        /// <summary>The yard's heart: the dry dock, else the first ship or workbench, else the open ground's middle.</summary>
        public Vector3 Heart { get; private set; }

        /// <summary>The ways into the yard: dock entries and painted paths at the area's side (else doors, ladders, stations).</summary>
        public List<Vector3> Entrances { get; private set; } = new List<Vector3>();

        /// <summary>The lowest and highest walkable surface.</summary>
        public float Low { get; private set; }
        public float High { get; private set; }

        /// <summary>Metres to the nearest path or path end within 12 m; far otherwise.</summary>
        public float PathAway(int k) => PathNear.Distance(k) <= PathReach ? PathNear.Distance(k) : KwDecorNear.None;

        public static bool Standable(KwCell cell) =>
            ((cell.Kind == KwCellKind.Ground && cell.Up >= Level) || (cell.Kind == KwCellKind.Deck && cell.Has(KwCellMark.Open))) && !cell.Has(Kept);

        public static bool Walks(KwCell cell) => (cell.Kind == KwCellKind.Ground && cell.Up >= Walkable) || cell.Kind == KwCellKind.Deck;

        // Painted path cells, and the cells under each path end.
        private void Paths()
        {
            for (int k = 0; k < path.Length; k++)
                path[k] = area.Grid.Cells[k].Has(KwCellMark.Path);
            foreach (List<Vector3> ends in new[] { area.Ways, area.Entries })
            {
                foreach (Vector3 end in ends)
                {
                    if (area.Grid.CellOf(end, out int k))
                        path[k] = true;
                }
            }
            PathNear = new KwDecorNear(area.Grid, k => path[k]);
        }

        private void Middle()
        {
            Unwalked = new KwDecorTable(area.Grid, k => !Walks(area.Grid.Cells[k]));
            Heart = FindHeart(area);
            Entrances = FindEntrances(area);
            (Low, High) = Heights(area.Grid);
        }

        private static Vector3 FindHeart(KwDecorArea area)
        {
            if (area.DryDock is KwDecorBox dock)
                return dock.Centre;
            if (area.Yards.Count > 0)
                return area.Yards[0];
            (Vector3 sum, int count) = (Vector3.zero, 0);
            for (int k = 0; k < area.Grid.Cells.Length; k++)
            {
                if (Standable(area.Grid.Cells[k]))
                    (sum, count) = (sum + area.Grid.On(k), count + 1);
            }
            return count > 0 ? sum / count : area.Grid.Centre;
        }

        // Dock entries and every fourth painted path cell on the area's outer ring; with none, the path ends.
        private static List<Vector3> FindEntrances(KwDecorArea area)
        {
            KwDecorGrid grid = area.Grid;
            List<Vector3> found = new List<Vector3>(area.Entries);
            for (int t = 0; t < grid.N; t += 4)
            {
                foreach (int k in new[] { grid.Index(t, 0), grid.Index(t, grid.N - 1), grid.Index(0, t), grid.Index(grid.N - 1, t) })
                {
                    if (grid.Cells[k].Has(KwCellMark.Path))
                        found.Add(grid.On(k));
                }
            }
            return found.Count > 0 ? found : new List<Vector3>(area.Ways);
        }

        private static (float, float) Heights(KwDecorGrid grid)
        {
            (float low, float high) = (float.MaxValue, float.MinValue);
            foreach (KwCell cell in grid.Cells)
            {
                if (Walks(cell))
                    (low, high) = (Mathf.Min(low, cell.Y), Mathf.Max(high, cell.Y));
            }
            return low <= high ? (low, high) : (grid.Centre.y, grid.Centre.y);
        }
    }
}
