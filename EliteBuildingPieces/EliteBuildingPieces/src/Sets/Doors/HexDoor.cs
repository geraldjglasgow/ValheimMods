using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The Yggdrasil doors, after the dvergr's hexagonal gate and in its own two woods: a pale leaf of level boards in a brown
    /// rim, its corners cut, with a six-sided copper ring. The small door is a hexagon; a taller one keeps the same corners
    /// and has straight sides between them. The corners outside the leaf are boarded up, so it fills a wall's place.
    /// </summary>
    public static class HexDoor
    {
        private const float Rim = 0.17f, Deep = 0.4f, LeafRim = 0.13f, Thick = 0.13f, CutWide = 0.4f;

        // The gate's pale boards, on the same picture as the brown of its rim.
        private static readonly Swatch pale = new Swatch(Look.Of("piece_hexagonal_door", "Hexagonal_mat", "HexagonalBroken_mat"), Rect.MinMaxRect(0.015f, 0.735f, 0.485f, 0.99f), false, 1.9f, 0.95f);

        public static void Build(Shape s, Timber t, DoorPlan plan)
        {
            Outline outer = Outline.Cut(plan.Half, DoorPlan.Foot, plan.Head, CutWide, 1f), opening = outer.Inset(Rim), leaf = opening.Inset(-DoorPlan.Lap);
            float hinge = leaf.Bounds().Max.x;
            OutlineWork.Rim(s, outer, Rim, Deep, t.Frame, 0.035f);
            foreach (float side in new[] { 1f, -1f })
                Corners(s, plan, side);
            plan.Solid(s, plan.Half - Rim, plan.Head - Rim, Deep * 0.8f);
            plan.Hang(s, hinge, one => Leaf(one, t, leaf.Moved(-hinge, 0f)));
            plan.Snaps(s, 0f);
        }

        // The two corners at one side, their level boards sawn along the rim.
        private static void Corners(Shape s, DoorPlan plan, float side)
        {
            const float thick = 0.2f, sunk = 0.06f;
            foreach (bool top in new[] { true, false })
            {
                float end = top ? plan.Head : DoorPlan.Foot, way = top ? 1f : -1f;
                Vector2 slope = new Vector2(1f * side, CutWide * way).normalized;
                Saw saw = new Saw(side * plan.Half - slope.x * sunk, end - way - slope.y * sunk, slope * -1f);
                for (int i = 0; i < 4; i++)
                {
                    Frame at = Frame.At(side * (plan.Half - (CutWide + sunk) * 0.5f), end - way * 0.25f * (i + 0.5f), s.Vary(-0.006f, 0.006f)).TurnZ(90f);
                    Joinery.Board(s, Frame.Identity, at, new Vector3(0.25f, CutWide + sunk, thick), pale, saw);
                }
            }
        }

        // In the hinge's frame: the leaf hangs toward -x.
        private static void Leaf(Shape s, Timber t, Outline line)
        {
            (Vector2 min, Vector2 max) = line.Bounds();
            OutlineWork.Rim(s, line, LeafRim, Thick + 0.05f, t.Frame, 0.025f);
            OutlineWork.Fill(s, line.Inset(LeafRim * 0.6f), 0.34f, Thick - 0.03f, pale, true);
            float middle = (min.y + max.y) * 0.5f;
            foreach (int side in new[] { 1, -1 })
            {
                LeafIron.Ring(s, t.Iron, min.x + 0.33f, Mathf.Min(middle, 0.3f) - 0.05f, 0.11f, Thick * 0.5f - 0.02f, side, 6);
                foreach (float way in new[] { 1f, -1f })
                {
                    // Where the upright side ends; in the small door, which has none, a little way down the slope.
                    float y = middle + way * Mathf.Max(0.27f, max.y - middle - 1f), slope = max.y - middle < 1.2f ? 0.12f : 0.01f;
                    LeafIron.Band(s, t.Iron, -0.46f, -slope, y, 0.085f, Thick * 0.5f + 0.025f, side);
                }
            }
            DoorPlan.LeafSolid(s, max.x - min.x, min.y, max.y, Thick);
        }
    }
}
