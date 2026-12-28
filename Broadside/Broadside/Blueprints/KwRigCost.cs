using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a ship's rig and ladders cost a ship built from the hammer (<see cref="KwBpCost"/>), in their tier's own timber
    /// (<see cref="KwBiomeTier.Timber"/>: wood for the Meadows and for a part saved before they had a tier): a ladder one
    /// for every metre of its height, at least one; a mast one for every metre of its height, at least two, its ropes
    /// and rigging included, and past the Meadows what binds it (<see cref="KwBiomeTier.Binding"/>, by the metre); and each
    /// sail on the mast, in the item its cloth is made of (<see cref="KwSailCloth.Item"/>),
    /// one for every 2 m² of its area, at least one a sail, and what else it carries (a crow's nest, a fighting top, a
    /// pennant); a bowsprit by its length, bound as a mast is, and its jibs by their area (<see cref="Bowsprit"/>). Worked out from the part's
    /// saved text (a mast's sails as they are placed to fit it, <see cref="KwMastSpec.TryParse"/>; a bowsprit's jibs as
    /// they are cut to the blueprint's foremast), so every peer, the hammer's requirements and the click agree. Nothing for
    /// a part whose saved text does not read.
    /// </summary>
    public static class KwRigCost
    {
        private const int LeastMast = 2, NestWood = 6, TopWood = 8, LeastRope = 2;
        private const float SailArea = 2f, Scraps = 0.5f, Threads = 0.34f;

        /// <summary>A ladder's cost, from its saved text ("ladder|length") and its tier.</summary>
        public static List<(string Item, int Amount)> Ladder(string saved, KwBiomeTier tier)
        {
            List<(string Item, int Amount)> cost = new List<(string Item, int Amount)>();
            if (KwLadder.TryLength(saved, out float length))
                cost.Add((tier.Timber, Amount(length, 1)));
            return cost;
        }

        /// <summary>A mast's cost and its sails', from its saved text ("mast|height|sail|sail|...") and its tier.</summary>
        public static List<(string Item, int Amount)> Mast(string saved, KwBiomeTier tier)
        {
            List<(string Item, int Amount)> cost = new List<(string Item, int Amount)>();
            if (!KwMastSpec.TryParse(saved, out KwMastSpec mast))
                return cost;
            Spar(cost, mast.Mast, 0, tier);
            foreach (KwSailSpec sail in mast.Sails)
                KwBpCost.Add(cost, KwSailCloth.Item(sail.Cloth), Amount(sail.Area / SailArea, 1));
            Tops(cost, mast, tier);
            return cost;
        }

        // A spar of a length and so many light ones besides: its tier's timber by the metre, and what binds it.
        private static void Spar(List<(string Item, int Amount)> cost, float length, int light, KwBiomeTier tier)
        {
            cost.Add((tier.Timber, Amount(length, LeastMast) + light));
            if (tier.Binding.Length > 0)
                KwBpCost.Add(cost, tier.Binding, Amount(length * tier.Bound, 1));
        }

        // What the mast carries besides its sails: a crow's nest six wood, a fighting top eight (its climbing pegs are the
        // mast's), a pennant one of its cloth's item (the sails' cloth, or linen thread dyed), climbable rigging its rope.
        private static void Tops(List<(string Item, int Amount)> cost, KwMastSpec mast, KwBiomeTier tier)
        {
            KwMastTops tops = mast.Tops;
            KwBpCost.Add(cost, tier.Timber, (tops.Nest ? NestWood : 0) + (tops.HasTop ? TopWood : 0));
            if (tops.HasPennant)
                KwBpCost.Add(cost, KwSailCloth.Item(tops.Pennant == KwPennantLook.Cloth && mast.Sails.Count > 0 ? mast.Sails[0].Cloth : KwSailCloth.Plain), 1);
            if (tops.Climb)
                KwBpCost.Add(cost, Threaded(tier) ? "LinenThread" : "LeatherScraps", Amount(mast.Mast * (Threaded(tier) ? Threads : Scraps), LeastRope));
        }

        // Climbable rigging's shrouds and ratlines: leather scraps, one for every 2 m of the mast's height; from the Plains on,
        // where flax grows, linen thread, one for every 3 m.
        private static bool Threaded(KwBiomeTier tier) => KwBiomeTiers.IndexOf(tier) >= KwBiomeTiers.IndexOf(KwBiomeTiers.Of("plains"));

        /// <summary>
        /// A bowsprit's cost and its jibs': one timber for every metre of its length, at least two, and one for each jib's club;
        /// each jib in its cloth's item, one for every 2 m² of it, at least one. Its jibs are cut to the stay to the
        /// blueprint's foremast (<see cref="KwJibStay.InBlueprint"/>), as the launched ship sets them; with no foremast they
        /// are not set, and cost nothing.
        /// </summary>
        public static List<(string Item, int Amount)> Bowsprit(KwBlueprint blueprint, KwBpPiece piece)
        {
            List<(string Item, int Amount)> cost = new List<(string Item, int Amount)>();
            if (!KwBowsprit.TryParse(KwShipParts.Saved(piece), out KwBowsprit spec))
                return cost;
            KwJibStay? stay = KwJibStay.InBlueprint(blueprint, piece);
            List<KwJibCut> jibs = stay != null ? KwJibPlan.Of(spec, stay) : new List<KwJibCut>();
            Spar(cost, spec.Length, jibs.Count, KwBiomeTiers.Of(piece.Data));
            foreach (KwJibCut jib in jibs)
                KwBpCost.Add(cost, KwSailCloth.Item(spec.Cloth), Amount(jib.Area / SailArea, 1));
            return cost;
        }

        // A whole number for a share, rounded up (a hair over a whole one not counted), at least the least.
        private static int Amount(float share, int least) => Mathf.Max(least, Mathf.CeilToInt(share - 0.001f));
    }
}
