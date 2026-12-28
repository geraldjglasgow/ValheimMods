using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A scene tried whole at a place (DECORATE.md, "Scenes"): the ground levelled under its big rigid pieces where it must be
    /// (<see cref="KwDecorSoil"/>), then each piece where the scene's frame puts it, settled on the surface there
    /// (<see cref="KwDecorSettle"/>), turned with the scene a degree or so off at random, a look of its own among its
    /// variants (<see cref="KwDecorVariety"/>), and every check a decoration has (<see cref="KwDecorFitCheck"/>: its cells,
    /// apart from other scenes' pieces and those standing, the game's rules, nothing solid in its way); a wall piece on the
    /// nearest building wall within 7 m that faces the scene. Every core piece must fit and the core must stand within 1.2 m
    /// of height, or nothing of the scene is placed and no ground levelled; a filler that does not fit is left out. Placed,
    /// its pieces join the layout with the density each first shows at (the scene's, a second copy's later, a filler's later
    /// still) and the scene's room is kept from the scenes after it.
    /// </summary>
    public sealed class KwDecorStage
    {
        private const float Uneven = 1.2f, WallReach = 7f;
        private const int WallTries = 12;
        private readonly KwDecorLayout layout;
        private readonly KwSceneShape shape;
        private readonly KwSiteFrame frame;
        private readonly int level, group;
        private readonly List<KwDecorPlan> plans = new List<KwDecorPlan>();

        private KwDecorStage(KwDecorLayout layout, KwSceneShape shape, KwSiteFrame frame, int level, int group)
        {
            (this.layout, this.shape, this.frame, this.level, this.group) = (layout, shape, frame, level, group);
        }

        /// <summary>The scene placed there whole, under a group it had or a new one; null, and nothing changed, when it does not fit.</summary>
        public static KwPlacedScene? Try(KwDecorLayout layout, KwSceneShape shape, int copy, KwSceneSite site, int group)
        {
            KwSiteFrame frame = new KwSiteFrame(layout.Area.Grid, site.Cell, site.Front, site.Mirror);
            int pads = layout.Soil.Pads.Count, owner = group >= 0 ? group : layout.NextGroup;
            KwDecorStage stage = new KwDecorStage(layout, shape, frame, shape.Scene.Level + copy * shape.Scene.Later, owner);
            if (!stage.Levelled() || !stage.Stood() || !stage.Even())
            {
                layout.Soil.Pads.RemoveRange(pads, layout.Soil.Pads.Count - pads);
                return null;
            }
            if (group < 0)
                layout.Group(shape.Scene.Name);
            layout.Plans.AddRange(stage.plans);
            KwPlacedScene placed = new KwPlacedScene(shape, copy, frame, owner, stage.Room());
            layout.Scenes.Add(placed);
            return placed;
        }

        private int At(KwScenePiece piece) => Mathf.Min(KwDecorLayout.Densities, level + piece.Member.Extra);

        // The ground under the core's big rigid pieces, before anything is settled on or beside it.
        private bool Levelled()
        {
            foreach (KwScenePiece piece in shape.Pieces)
            {
                if (piece.Member.Extra > 0 || !piece.Stands || piece.Kind.Fit.Rest != KwDecorRest.Level)
                    continue;
                Vector3 at = frame.World(piece.Member.X, piece.Member.Z);
                float yaw = frame.YawOf(piece.Member);
                if (KwDecorSettle.On(layout.Soil, piece.Kind.Fit, at, yaw, level, out _, out _))
                    continue;
                if (!Level(piece.Kind.Fit, at, yaw, level))
                    return false;
            }
            return true;
        }

        private bool Level(KwDecorFit fit, Vector3 at, float yaw, int density)
        {
            if (!layout.GroundWork)
                return false;
            KwDecorBox box = KwDecorFoot.Box(fit, at, Quaternion.Euler(0f, yaw, 0f));
            List<KwDecorPlan> standing = new List<KwDecorPlan>(layout.Plans);
            standing.AddRange(plans);
            return layout.Soil.Level(box, density, group, standing);
        }

        private bool Stood()
        {
            foreach (KwScenePiece piece in shape.Pieces)
            {
                int pads = layout.Soil.Pads.Count;
                KwDecorKind kind = KwDecorVariety.Pick(layout, plans, piece.Kind);
                KwDecorPlan? plan = piece.Stands ? Standing(piece, kind) : OnWall(piece, kind);
                if (plan != null)
                    plans.Add(plan);
                else if (piece.Member.Extra == 0)
                    return false;
                else
                    layout.Soil.Pads.RemoveRange(pads, layout.Soil.Pads.Count - pads);
            }
            return true;
        }

        private KwDecorPlan? Standing(KwScenePiece piece, KwDecorKind kind)
        {
            Vector3 at = frame.World(piece.Member.X, piece.Member.Z);
            float yaw = KwDecorPose.Free(frame.YawOf(piece.Member), layout.Dice);
            KwDecorPlan? plan = KwDecorStand.At(layout, kind, piece.Member.Place, at, yaw, At(piece), group);
            if (plan == null && Level(kind.Fit, at, yaw, At(piece)))
                plan = KwDecorStand.At(layout, kind, piece.Member.Place, at, yaw, At(piece), group);
            return plan != null && KwDecorFitCheck.Fits(layout.Area, plan, layout.Plans) ? plan : null;
        }

        // The nearest wall faces within reach that face the scene, the first that takes the piece.
        private KwDecorPlan? OnWall(KwScenePiece piece, KwDecorKind kind)
        {
            KwDecorArea area = layout.Area;
            List<KwWallSpot> spots = area.Walls.FindAll(w => KwDecorLikes.Flat(w.Point - frame.Origin) <= WallReach && Vector3.Dot(w.Normal, frame.Origin - w.Point) > 0f);
            spots.Sort((a, b) => KwDecorLikes.Flat(a.Point - frame.Origin).CompareTo(KwDecorLikes.Flat(b.Point - frame.Origin)));
            for (int n = 0; n < Mathf.Min(WallTries, spots.Count); n++)
            {
                KwCell cell = area.Grid.Cells[spots[n].Cell];
                Vector3 at = new Vector3(spots[n].Point.x, cell.Y, spots[n].Point.z);
                KwSlot slot = new KwSlot(KwDecorPlace.Wall, spots[n].Cell, at, -spots[n].Normal, true, cell.Region);
                (Vector3 position, Quaternion turn) = KwDecorPose.Hung(slot, kind.Fit);
                KwDecorPlan plan = new KwDecorPlan(kind, position, turn, slot, At(piece), group);
                if (KwDecorFitCheck.Fits(area, plan, layout.Plans))
                    return plan;
            }
            return null;
        }

        // The standing pieces within 1.2 m of height (a scene never straddles a terrace).
        private bool Even()
        {
            (float low, float high) = (float.MaxValue, float.MinValue);
            foreach (KwDecorPlan plan in plans)
            {
                if (plan.Slot.Place != KwDecorPlace.Wall)
                    (low, high) = (Mathf.Min(low, plan.Position.y), Mathf.Max(high, plan.Position.y));
            }
            return high - low <= Uneven;
        }

        // The scene's footprint with its margin, and its working spaces.
        private List<KwDecorBox> Room()
        {
            List<KwDecorBox> boxes = new List<KwDecorBox> { frame.Box(shape.Bounds.Grow(shape.Scene.Margin)) };
            foreach ((float x0, float z0, float x1, float z1) in shape.Scene.Aprons)
                boxes.Add(frame.Box(new KwRect(x0, z0, x1, z1)));
            return boxes;
        }
    }

    /// <summary>A free-standing decoration planned at a point: on the surface there, settled on all its feet.</summary>
    public static class KwDecorStand
    {
        /// <summary>The plan; null outside the area or where the ground under it is too uneven for it. Its place is not yet checked.</summary>
        public static KwDecorPlan? At(KwDecorLayout layout, KwDecorKind kind, KwDecorPlace place, Vector3 at, float yaw, int level, int group)
        {
            KwDecorGrid grid = layout.Area.Grid;
            if (!grid.CellOf(at, out int k) || !KwDecorSettle.On(layout.Soil, kind.Fit, at, yaw, level, out Vector3 position, out Quaternion turn))
                return null;
            KwDecorPlan plan = new KwDecorPlan(kind, position, turn, new KwSlot(place, k, position, Vector3.zero, false, grid.Cells[k].Region), level, group);
            return layout.Soil.Steady(plan.Box, level) ? plan : null;
        }
    }
}
