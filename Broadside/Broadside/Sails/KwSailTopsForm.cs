using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The sail window's second page (<see cref="KwSailForm"/>): what the mast carries besides its sails
    /// (<see cref="KwMastTops"/>). A crow's nest, none or round and railed, and the height of its floor; a fighting top, none,
    /// square or round, and the height of its floor; and a pennant at the masthead, none or in the sails' cloth (a dyed
    /// colour only on a mast saved with one, <see cref="KwPennantLook"/>). A platform not put up shows the height it would be offered at, clear of the sails
    /// (<see cref="KwMastTopFit"/>), so putting it up takes that height unless the player types another. Last its rigging:
    /// plain, one shroud a side, or climbable, a fan of shrouds a side with ratlines to climb (<see cref="KwShroudFan"/>). A
    /// new mast given its first platform is offered climbable rigging, and plain again with its last taken off, until the
    /// player picks the rigging himself; a mast already built keeps what it has.
    /// </summary>
    internal static class KwSailTopsForm
    {
        private static readonly string[] Nests = { "None", "Round, railed" };
        private static readonly string[] TopLabels = { "None", "Square", "Round" };
        private static readonly string[] Riggings = { "Plain", "Climbable" };

        public static List<KwField> Fields(KwSailDraft draft)
        {
            KwMastSpec mast = draft.Fitted;
            KwMastTops tops = mast.Tops;
            return new List<KwField>
            {
                KwField.Choice("nest", "Crow's nest", Nests, tops.Nest ? 1 : 0),
                KwField.Number("nestAt", "Nest height", tops.Nest ? tops.NestAt : KwMastTopFit.Nest(mast), KwMastTops.MinAt, Most(mast, 0.15f), 0.25f),
                KwField.Choice("top", "Fighting top", TopLabels, tops.Top),
                KwField.Number("topAt", "Top height", tops.HasTop ? tops.TopAt : KwMastTopFit.Top(mast), KwMastTops.MinAt, Most(mast, 0.6f), 0.25f),
                Pennant(tops.Pennant),
                KwField.Choice("rigging", "Rigging", Riggings, tops.Climb ? 1 : 0),
            };
        }

        /// <summary>
        /// The page's values into the draft's platforms, pennant and rigging; true when the rigging was changed for the player
        /// (a new mast given its first platform, or its last taken off), so the page must be built again to show it.
        /// </summary>
        public static bool Read(KwFormValues values, KwSailDraft draft, bool fresh)
        {
            KwMastTops was = draft.Tops;
            bool nest = values.ChoiceIndex("nest") == 1;
            int top = Mathf.Clamp(values.ChoiceIndex("top"), 0, KwMastTops.TopShapes.Length - 1);
            string pennant = KwPennantLook.CodeOf(values.Choice("pennant"));
            bool climb = values.ChoiceIndex("rigging") == 1;
            draft.RiggingPicked |= climb != was.Climb;
            KwMastTops now = new KwMastTops(nest, values.Number("nestAt"), top, values.Number("topAt"), pennant, climb);
            bool offered = fresh && !draft.RiggingPicked && now.Any != was.Any && climb != now.Any;
            draft.Tops = offered ? now.With(climb: now.Any) : now;
            return offered;
        }

        // The pennant row: the colours offered, and the mast's own after them when it is another (a dyed one saved before).
        private static KwField Pennant(string code)
        {
            string[] labels = KwPennantLook.Choices(code);
            return KwField.Choice("pennant", "Pennant", labels, System.Math.Max(0, System.Array.IndexOf(labels, KwPennantLook.Label(code))));
        }

        // The highest a floor may be: under the masthead by that much.
        private static float Most(KwMastSpec mast, float under) => Mathf.Max(KwMastTops.MinAt, mast.Mast - under);
    }
}
