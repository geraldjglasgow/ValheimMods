using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The layout's last step (DECORATE.md, "Woods"): every decoration that comes in the docks' woods (<see cref="KwDockWoods"/>)
    /// is made in one. The player's choice when he has made one (<see cref="KwDecorLayout.Wood"/>), else the wood that goes with
    /// where it stands. On or beside a dock section (its deck within 1.5 m), that dock's material
    /// (<see cref="KwPierDeck.Material"/>); on a game floor (the floor read under it), the wood going with that floor
    /// (<see cref="KwPierKinds.OfFloor"/>); on the shore (in the water, or within 4 m of it) within 12 m of a dock section, the
    /// nearest one's; anywhere else plain wood. The same footprint, so nothing else of the layout changes. Plain arithmetic but
    /// the docks read.
    /// </summary>
    public static class KwDecorTiers
    {
        private const float OnDock = 1.5f, NearDock = 12f, Shore = 4f;

        /// <summary>Every decoration of the layout in its wood.</summary>
        public static void Apply(KwDecorLayout layout)
        {
            foreach (KwDecorPlan plan in layout.Plans)
                Dress(layout, plan);
        }

        /// <summary>A plan in its wood; plain wood when it comes in no other.</summary>
        public static KwDecorPlan Dress(KwDecorLayout layout, KwDecorPlan plan)
        {
            plan.Wood = !KwDockWoods.Has(plan.Kind.Def) ? KwPierKinds.Wood : layout.Wood ?? Of(layout.Area.Grid, plan);
            return plan;
        }

        /// <summary>The wood going with where a decoration stands.</summary>
        public static KwPierKind Of(KwDecorGrid grid, KwDecorPlan plan)
        {
            KwPierDeck? deck = Nearest(plan.Slot.At, OnDock) ?? Nearest(plan.Position, OnDock);
            if (deck != null)
                return KwPierKinds.Of(deck.Material);
            Piece? floor = Floor(grid, plan.Position) ?? Floor(grid, plan.Slot.At);
            if (floor != null)
                return Wood(floor);
            return Shored(grid, plan.Position) ? KwPierKinds.Of(Nearest(plan.Position, NearDock)?.Material) : KwPierKinds.Wood;
        }

        // The built dock section whose deck is nearest a point, within a level distance.
        private static KwPierDeck? Nearest(Vector3 at, float within)
        {
            KwPierDeck? best = null;
            foreach (KwPierDeck deck in KwPierDeck.Near(at, within))
            {
                if (best == null || deck.Distance(at) < best.Distance(at))
                    best = deck;
            }
            return best;
        }

        // The floor piece read under a point (a deck cell's).
        private static Piece? Floor(KwDecorGrid grid, Vector3 at) =>
            grid.CellOf(at, out int k) && grid.Cells[k].Kind == KwCellKind.Deck ? grid.Cells[k].Floor : null;

        // A floor's wood: a dock section's material, or the one going with a game floor.
        private static KwPierKind Wood(Piece floor)
        {
            KwPier? pier = floor.GetComponent<KwPier>();
            WearNTear? wear = pier == null ? floor.GetComponent<WearNTear>() : null;
            return pier != null ? pier.Material : KwPierKinds.OfFloor(Utils.GetPrefabName(floor.gameObject), wear != null ? wear.m_materialType : (WearNTear.MaterialType?)null);
        }

        // In the water, or on the land within a few metres of it.
        private static bool Shored(KwDecorGrid grid, Vector3 at) =>
            grid.CellOf(at, out int k) && (grid.Cells[k].Kind == KwCellKind.Water || grid.Cells[k].Water <= Shore);
    }
}
