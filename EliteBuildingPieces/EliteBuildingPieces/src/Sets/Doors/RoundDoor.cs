using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Darkwood;
using EliteBuildingPieces.Sets.LogHouse;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The round door: a wheel of felloes as big as a 2 m wall allows, in a boarded panel like the round crystal window's,
    /// and in it a round leaf of boards on two ledges. The rim's foot and head are only looks (a player is taller than the
    /// hole and steps over its edge); the four corners stop whatever does not walk through the middle.
    /// </summary>
    public static class RoundDoor
    {
        private const float Outer = 0.985f, RimWide = 0.15f, RimDeep = 0.38f, LogRim = 0.095f, Thick = 0.11f, Ledge = 0.4f, LedgeHigh = 0.15f;
        private const int Felloes = 14;

        public static void Build(Shape s, Timber t)
        {
            DoorPlan plan = DoorPlan.Small;
            Outline rim = Outline.Round(Outer, Felloes), leaf = t.Round ? Outline.Round(Outer - LogRim * 1.8f, Felloes) : rim.Inset(RimWide - DoorPlan.Lap);
            // The panel's boards end in the sills: in the middle of a log, a hair under a squared timber's face.
            float end = 1f - (t.Round ? LogRim : Joinery.Short);
            OutlineWork.Around(s, rim.Inset(RimWide * 0.45f), 1f, -end, end, 8, t.Round ? 0.11f : 0.17f, t.Board, true);
            if (t.Round)
                LogWheel(s, t);
            else
                Timbers(s, Heavy.Of(t), rim);
            float hinge = leaf.Bounds().Max.x;
            plan.Solid(s, hinge, plan.Head, Joinery.FrameDeep);
            foreach (float x in new[] { 0.74f, -0.74f })
            {
                foreach (float y in new[] { 0.81f, -0.81f })
                    s.Collider(Frame.At(x, y, 0f), new Vector3(0.2f, 0.38f, Joinery.FrameDeep), true);
            }
            plan.Hang(s, hinge, one => Leaf(one, t, leaf.Moved(-hinge, 0f), hinge));
            plan.Snaps(s, 0f);
        }

        // Two sills and the wheel.
        private static void Timbers(Shape s, Swatch heavy, Outline rim)
        {
            foreach (float y in new[] { -1f, 1f - Joinery.Sill })
                Joinery.Squared(s, Frame.Identity, Frame.At(0f, y + Joinery.Sill * 0.5f, 0f), new Vector3(2f - Joinery.Short * 2f, Joinery.Sill, Joinery.FrameDeep), heavy, 0, 0.028f);
            OutlineWork.Rim(s, rim, RimWide, RimDeep, heavy, 0.03f);
        }

        // In core wood the sills are logs, and the wheel is one log bent round.
        private static void LogWheel(Shape s, Timber t)
        {
            foreach (float y in new[] { LogRim - 1f, 1f - LogRim })
                s.Log(new Vector3(-1f, y, 0f), new Vector3(1f, y, 0f), LogRim, LogRim, t.Frame, 8);
            Vector3[] round = new Vector3[18];
            for (int i = 0; i < round.Length; i++)
            {
                float a = 2f * Mathf.PI * i / round.Length;
                round[i] = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * (Outer - LogRim);
            }
            s.Sweep(round, _ => LogRim * 1.12f, t.Frame, 8, true);
        }

        // In the hinge's frame: the leaf hangs toward -x, its middle its own radius away.
        private static void Leaf(Shape s, Timber t, Outline line, float radius)
        {
            OutlineWork.Fill(s, line, 0.28f, Thick, t.Board);
            foreach (float y in new[] { Ledge, -Ledge })
            {
                Joinery.Squared(s, Frame.Identity, Frame.At(-radius, y, 0f), new Vector3(radius * 2f, LedgeHigh, Thick + 0.07f), t.Round ? SplitLogs.Dark : Heavy.Of(t), 0, 0.02f, line.Inset(0.012f).Saws());
                foreach (int side in new[] { 1, -1 })
                    DarkwoodIron.Strap(s, t, y, 0.95f, 0.08f, Thick * 0.5f + 0.035f, side);
            }
            foreach (int side in new[] { 1, -1 })
                LeafIron.Ring(s, t.Iron, -radius, -0.06f, 0.095f, Thick * 0.5f, side);
            s.Collider(Frame.At(-radius, 0f, 0f), new Vector3(radius * 2f, radius * 1.1f, Thick), true);
            s.Collider(Frame.At(-radius, 0f, 0f), new Vector3(radius * 1.2f, radius * 1.94f, Thick), true);
        }
    }
}
