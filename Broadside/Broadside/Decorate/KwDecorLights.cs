using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The quay's lantern poles (DECORATE.md, "The quay"): on a dock section's water side, or a narrow pier end's corner, each
    /// stands over the free piling station nearest its place in the rhythm (<see cref="KwDockMooring.Over"/>, as one placed by
    /// hand on a dock): its post on the piling's axis, so the piling reads as rising through the deck into it, turned so its
    /// lamp (the model's -X) hangs in over the deck toward the dock's middle, drawn and placed without its cairn
    /// (<see cref="KwDockTrim"/>); the section's curb is cut round it once placed. A station where another dock branches off,
    /// a dock ladder hangs or a mooring post or lantern stands or is planned is passed over, and one where the dock is
    /// stepped onto or in a zone kept clear is left empty. The deck holds it at full support wherever along the section it
    /// stands (DOCKS.md, "Support"). On a dock of the game's own floors, which has no such pilings, it stands on the deck
    /// against the edge, cairn and all.
    /// </summary>
    public static class KwDecorLights
    {
        private const string Piece = "lanternpole";
        private const float Ends = 0.3f, Gap = 0.08f;

        /// <summary>A lantern pole over a piling near a distance along a water run, added when it fits.</summary>
        public static bool OnPiling(KwDecorLayout layout, KwEdgeRun run, float t, int level)
        {
            KwDecorKind? kind = KwDecorKind.Find(Piece);
            if (kind == null || t < Ends || t > run.Length - Ends)
                return false;
            KwDecorGrid grid = layout.Area.Grid;
            Vector3 point = run.PointAt(grid, t);
            KwPierDeck? deck = KwDecorMoorings.Deck(point);
            if (deck == null)
                return OnFloor(layout, run, t, kind, level);
            (Vector3 At, Quaternion Turn)? pose = KwDockMooring.Over(deck, point, KwDecorMoorings.Planned(layout), kind.Name);
            if (pose == null || !Open(grid, pose.Value.At))
                return false;
            int k = run.CellAt(t);
            KwSlot slot = new KwSlot(KwDecorPlace.Deck, k, pose.Value.At, grid.Dir(run.Out), true, grid.Cells[k].Region);
            KwDecorPlan plan = new KwDecorPlan(kind, pose.Value.At, pose.Value.Turn, slot, level, -1);
            if (!KwDecorFitCheck.Spaced(layout.Area, plan, layout.Plans) || !KwDecorRules.Allowed(grid, plan) || !KwDecorMoorings.Clear(plan))
                return false;
            layout.Plans.Add(plan);
            return true;
        }

        // On a dock of the game's floors, which has no pilings of its own to rise from: standing on the deck in its cairn,
        // its back (the model's +X) against the edge and its lamp in over the deck. A dock too narrow to pass it gets one
        // only at its end.
        private static bool OnFloor(KwDecorLayout layout, KwEdgeRun run, float t, KwDecorKind kind, int level)
        {
            KwDecorGrid grid = layout.Area.Grid;
            float deep = kind.Fit.MaxX - kind.Fit.MinX + Gap;
            if (!run.Tip && KwDecorQuay.Reach(run) < deep)
                return false;
            int k = run.CellAt(t);
            Vector3 back = grid.Dir(run.Out), line = KwDecorWorld.Line(run.PointAt(grid, t), back, 0.05f);
            Quaternion turn = Quaternion.LookRotation(-back) * Quaternion.Euler(0f, 90f, 0f);
            KwSlot slot = new KwSlot(KwDecorPlace.Deck, k, line, back, true, grid.Cells[k].Region, deep + 0.05f);
            return layout.TryAdd(new KwDecorPlan(kind, line - back * (kind.Fit.MaxX + Gap), turn, slot, level, -1));
        }

        // Not where the dock is stepped onto (its access) nor in a zone kept clear (a ladder's, a door's, a way between them).
        private static bool Open(KwDecorGrid grid, Vector3 at) => grid.CellOf(at, out int k) && !grid.Cells[k].Has(KwCellMark.Access | KwCellMark.Clear);

        /// <summary>Whether a plan is a lantern pole over a dock's piling (previewed and placed without its cairn), its slot the pole's own place.</summary>
        public static bool Seated(KwDecorPlan plan) => plan.Kind.Name == KwDockside.Prefix + Piece && plan.Slot.Pushed && plan.Slot.At == plan.Position;
    }
}
