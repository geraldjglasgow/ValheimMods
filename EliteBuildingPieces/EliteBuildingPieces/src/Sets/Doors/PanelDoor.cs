using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Darkwood;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The finewood doors: joiner's work, oak stiles and rails round narrow boards, a carved lozenge on each field, on
    /// pointed strap hinges. A taller door has a field more, never a bigger one, so all sizes keep the same measure.
    /// </summary>
    public static class PanelDoor
    {
        private const float Post = 0.22f, PostDeep = 0.36f, Sill = 0.075f, Rail = 0.17f, Thick = 0.12f, Panel = 0.75f;

        public static void Build(Shape s, Timber t, DoorPlan plan)
        {
            float inside = plan.Half - Post, lintel = plan.Head - (plan.Head > 1.5f ? 0.22f : 0.13f), sill = DoorPlan.Foot + Sill;
            Frames(s, t, plan, inside, lintel);
            plan.Solid(s, inside, lintel, PostDeep);
            float hinge = inside + DoorPlan.Lap;
            plan.Hang(s, hinge, leaf => Leaf(leaf, t, plan.LeafWide(hinge), sill - DoorPlan.Lap, lintel + DoorPlan.Lap));
            plan.Snaps(s, 0f);
        }

        /// <summary>Two posts, the lintel and the sill let into them.</summary>
        public static void Frames(Shape s, Timber t, DoorPlan plan, float inside, float lintel)
        {
            float post = plan.Half - inside;
            foreach (float side in new[] { 1f, -1f })
                Joinery.Framed(s, t, Frame.Identity, Frame.At(side * (inside + post * 0.5f), (plan.Head + DoorPlan.Foot) * 0.5f, 0f), new Vector3(post, plan.Head - DoorPlan.Foot, PostDeep), 1);
            Across(s, t, inside, lintel, plan.Head - Joinery.Short);
            Across(s, t, inside, DoorPlan.Foot + Joinery.Short, DoorPlan.Foot + Sill);
        }

        private static void Across(Shape s, Timber t, float inside, float bottom, float top) =>
            Joinery.Framed(s, t, Frame.Identity, Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(inside * 2f + 0.1f, top - bottom, Joinery.FrameDeep), 0);

        // In the hinge's frame: the leaf hangs toward -x.
        private static void Leaf(Shape s, Timber t, float wide, float bottom, float top)
        {
            foreach (float x in new[] { -Rail * 0.5f, Rail * 0.5f - wide })
                Joinery.Squared(s, Frame.Identity, Frame.At(x, (bottom + top) * 0.5f, 0f), new Vector3(Rail, top - bottom, Thick), t.Frame, 1, 0.018f);
            int rows = Mathf.Max(2, Mathf.RoundToInt((top - bottom - Rail) / (Panel + Rail)));
            float step = (top - bottom - Rail) / rows;
            for (int i = 0; i <= rows; i++)
            {
                float y = bottom + Rail * 0.5f + step * i;
                Joinery.Squared(s, Frame.Identity, Frame.At(-wide * 0.5f, y, 0f), new Vector3(wide - Rail * 2f + 0.02f, Rail, Thick - 0.012f), t.Frame, 0, 0.018f);
                if (i < rows)
                    Field(s, t, -wide + Rail, -Rail, y + Rail * 0.5f, y + step - Rail * 0.5f);
            }
            Metal(s, t, wide, bottom, step, rows);
            DoorPlan.LeafSolid(s, wide, bottom, top, Thick);
        }

        // Narrow boards let into the frame, and the lozenge nailed over their middle.
        private static void Field(Shape s, Timber t, float left, float right, float bottom, float top)
        {
            const float lap = 0.012f, board = 0.07f, proud = 0.098f;
            int count = Mathf.RoundToInt((right - left) / 0.23f);
            float each = (right - left) / count, x = (left + right) * 0.5f, y = (bottom + top) * 0.5f;
            for (int i = 0; i < count; i++)
                Joinery.Board(s, Frame.Identity, Frame.At(left + each * (i + 0.5f), y, s.Vary(-0.004f, 0.004f)), new Vector3(each, top - bottom + lap * 2f, board), t.Board);
            Vector2 half = new Vector2(0.17f, 0.25f);
            Solid lozenge = Solid.Box(new Vector3(half.x * 2f, half.y * 2f, proud));
            for (int i = 0; i < 4; i++)
                lozenge.Cut(new Vector3(0f, i < 2 ? half.y : -half.y, 0f), new Vector3(i % 2 == 0 ? half.y : -half.y, i < 2 ? half.x : -half.x, 0f));
            s.Add(lozenge, Frame.At(x, y, 0f), t.Frame);
            foreach (int side in new[] { 1, -1 })
                LeafIron.Stud(s, t.Iron, x, y, 0.045f, proud * 0.5f, side);
        }

        private static void Metal(Shape s, Timber t, float wide, float bottom, float step, int rows)
        {
            foreach (int side in new[] { 1, -1 })
            {
                foreach (int row in new[] { 0, rows })
                {
                    float y = bottom + Rail * 0.5f + step * row;
                    DarkwoodIron.Strap(s, t, y, wide * 0.62f, 0.075f, Thick * 0.5f - 0.005f, side);
                    DarkwoodIron.Plate(s, t, -0.075f, y, new Vector2(0.12f, 0.17f), Thick * 0.5f, side);
                }
                LeafIron.Ring(s, t.Iron, -wide + Rail * 0.5f, 0.02f, 0.075f, Thick * 0.5f, side);
            }
        }
    }
}
