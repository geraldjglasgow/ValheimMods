using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Which way a scene's front turns at a place (<see cref="KwFacing"/>; DECORATE.md, "Facing rules"), a level unit vector:
    /// square to the water's edge or the path as it really runs there (<see cref="KwDecorFlow"/>), square to the side of the
    /// dry dock it stands beside, or toward the yard's heart; or, for a scene that wants open ground in front of it, square to
    /// what it stands by (a building's wall within 5 m, a floor under it, the dry dock, a path, the shore, else the area) and
    /// of those four ways the one with the most open walkable ground (a 6 m square 4.5 m out, the fewest cells nobody walks
    /// on, cells past the area's side counted as such; ties toward the heart). Zero when it has nowhere to face.
    /// </summary>
    public static class KwDecorFacing
    {
        private const float Out = 4.5f, Half = 3f, SlipWater = 8f, ByWall = 5f, ByDock = 12f, ByPath = 6f, ByWater = 10f, WaterReach = 16f, Agree = 0.3f;

        public static Vector3 Of(KwDecorLayout layout, KwFacing facing, int cell)
        {
            KwDecorArea area = layout.Area;
            switch (facing)
            {
                case KwFacing.Water: return Water(area, cell);
                case KwFacing.Path: return Path(area, cell) is Vector3 path && path != Vector3.zero ? path : Open(area, cell);
                case KwFacing.Heart: return area.DryDock is KwDecorBox dock ? Beside(area.Grid, cell, dock) : Toward(area.Grid, cell, area.Fields!.Heart);
                case KwFacing.Slip: return area.Grid.Cells[cell].Water <= SlipWater || !(area.DryDock is KwDecorBox by) ? Water(area, cell) : Beside(area.Grid, cell, by);
                default: return Open(area, cell);
            }
        }

        /// <summary>Square to the water's edge near a cell, toward the water; zero with none within 16 m.</summary>
        public static Vector3 Water(KwDecorArea area, int cell) =>
            area.Fields!.WaterNear.Distance(cell) <= WaterReach ? Smooth(area.Fields.WaterFlow, area.Fields.WaterNear, cell) : Vector3.zero;

        private static Vector3 Path(KwDecorArea area, int cell) =>
            area.Fields!.PathAway(cell) < KwDecorNear.None ? Smooth(area.Fields.PathFlow, area.Fields.PathNear, cell) : Vector3.zero;

        // The smoothed way where it goes with the nearest one's, else straight to the nearest.
        private static Vector3 Smooth(KwDecorFlow flow, KwDecorNear near, int cell)
        {
            Vector3 straight = near.Way(cell), smooth = flow.Way(cell);
            return smooth != Vector3.zero && (straight == Vector3.zero || Vector3.Dot(smooth, straight) > Agree) ? smooth : straight;
        }

        private static Vector3 Toward(KwDecorGrid grid, int cell, Vector3 at)
        {
            Vector3 way = at - grid.On(cell);
            way.y = 0f;
            return way.sqrMagnitude < 1f ? Vector3.zero : way.normalized;
        }

        // Square to the side of the dry dock it stands along; past its ends, toward its nearest corner.
        private static Vector3 Beside(KwDecorGrid grid, int cell, KwDecorBox dock)
        {
            Vector3 at = grid.On(cell), d = at - dock.Centre, forward = dock.Forward;
            float x = Mathf.Clamp(Vector3.Dot(d, dock.Right), -dock.HalfX, dock.HalfX), z = Mathf.Clamp(Vector3.Dot(d, forward), -dock.HalfZ, dock.HalfZ);
            return Toward(grid, cell, dock.Centre + dock.Right * x + forward * z);
        }

        private static Vector3 Open(KwDecorArea area, int cell)
        {
            Vector3 at = area.Grid.On(cell), heart = (area.Fields!.Heart - at).normalized, way = Square(area, cell);
            (Vector3 best, float least) = (Vector3.zero, float.MaxValue);
            for (int turn = 0; turn < 4; turn++)
            {
                float bad = Blocked(area, at + way * Out) - 0.01f * Vector3.Dot(way, heart);
                if (bad < least)
                    (best, least) = (way, bad);
                way = new Vector3(way.z, 0f, -way.x);
            }
            return best;
        }

        // What it stands square to.
        private static Vector3 Square(KwDecorArea area, int cell)
        {
            KwDecorFields fields = area.Fields!;
            if (fields.WallNear.Distance(cell) <= ByWall && area.WallAt(fields.WallNear.Of(cell)) is KwWallSpot wall)
                return wall.Normal;
            if (area.Grid.Cells[cell].Kind == KwCellKind.Deck)
                return area.Grid.Forward;
            if (area.DryDock is KwDecorBox dock && dock.Distance(area.Grid.On(cell)) <= ByDock)
                return dock.Right;
            Vector3 way = fields.PathAway(cell) <= ByPath ? Path(area, cell) : fields.WaterNear.Distance(cell) <= ByWater ? Water(area, cell) : Vector3.zero;
            return way != Vector3.zero ? way : area.Grid.Forward;
        }

        // Cells nobody walks on in a square about a point, those past the area's side counted.
        private static int Blocked(KwDecorArea area, Vector3 middle)
        {
            KwDecorGrid grid = area.Grid;
            Vector2 c = grid.Coords(middle);
            int r = Mathf.RoundToInt(Half / KwDecorGrid.Step), i0 = Mathf.RoundToInt(c.x) - r, j0 = Mathf.RoundToInt(c.y) - r;
            int i1 = i0 + 2 * r, j1 = j0 + 2 * r;
            int wide = Mathf.Max(0, Mathf.Min(grid.N, i1) - Mathf.Max(0, i0)), deep = Mathf.Max(0, Mathf.Min(grid.N, j1) - Mathf.Max(0, j0));
            return area.Fields!.Unwalked.Count(i0, j0, i1, j1) + 4 * r * r - wide * deep;
        }
    }
}
