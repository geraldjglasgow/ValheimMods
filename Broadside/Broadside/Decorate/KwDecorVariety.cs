using System;
using System.Collections.Generic;

namespace Broadside
{
    /// <summary>
    /// The decorations that stand in for each other, so a full yard does not repeat one model (DECORATE.md, "Variety"): the
    /// other looks of the props a yard has most of, and the small clutter. Each of a family fits the footprint of its first,
    /// which the scenes are measured with. The one a layout has least of is taken, a throw of the dice between equals. A piece
    /// not in the game is passed over. Plain data.
    /// </summary>
    public static class KwDecorVariety
    {
        /// <summary>Each family, its first the one the scenes name.</summary>
        public static readonly string[][] Families =
        {
            new[] { "nailbarrels", "nailbarrels2", "nailbarrels3" },
            new[] { "creels", "creels2", "creels3" },
            new[] { "ropecoils", "ropecoils2" },
            new[] { "mooringpost", "mooringpost2" },
            new[] { "cratestack", "sacks", "barrel", "chopblock" },
            new[] { "fishbasket", "bucket" },
        };

        /// <summary>The small clutter put about the scenes (<see cref="KwDecorFill"/>), on the land and on a dock's edge.</summary>
        public static readonly string[] Yard = { "barrel", "bucket", "cratestack", "sacks", "chopblock", "plankpile" };
        public static readonly string[] Shore = { "fishbasket", "bucket", "barrel", "cratestack" };
        public static readonly string[] Quay = { "cratestack", "barrel", "sacks", "fishbasket" };

        /// <summary>One of a decoration's family (itself with none): the one the layout and these plans have least of.</summary>
        public static KwDecorKind Pick(KwDecorLayout layout, List<KwDecorPlan> more, KwDecorKind kind)
        {
            string[]? family = Array.Find(Families, f => f[0] == kind.Def.Id);
            return family != null ? Least(layout, more, family, null) ?? kind : kind;
        }

        /// <summary>The one of some decorations there is least of, a test passed; null when none is in the game.</summary>
        public static KwDecorKind? Least(KwDecorLayout layout, List<KwDecorPlan> more, string[] ids, Predicate<KwDecorKind>? takes)
        {
            (KwDecorKind? best, double fewest) = (null, double.MaxValue);
            foreach (string id in ids)
            {
                KwDecorKind? kind = KwDecorKind.Find(id);
                if (kind == null || (takes != null && !takes(kind)))
                    continue;
                double count = Count(layout.Plans, kind) + Count(more, kind) + layout.Dice.NextDouble() * 0.9;
                if (count < fewest)
                    (best, fewest) = (kind, count);
            }
            return best;
        }

        private static int Count(List<KwDecorPlan> plans, KwDecorKind kind)
        {
            int count = 0;
            foreach (KwDecorPlan plan in plans)
                count += plan.Kind == kind ? 1 : 0;
            return count;
        }
    }
}
