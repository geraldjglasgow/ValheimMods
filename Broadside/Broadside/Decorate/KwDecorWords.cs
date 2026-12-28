using System.Collections.Generic;
using System.Text;

namespace Broadside
{
    /// <summary>Every word the auto-decorate tool shows (English in the code, as the rest of Broadside's).</summary>
    public static class KwDecorWords
    {
        public const string Name = "Auto-decorate";
        public const string UndoKey = "Ctrl + Z";

        public const string Description =
            "Dresses a shipyard in scenes that belong together: carpentry, steam bending, a ship slip, rope works, a sail loft, fishing, ship gear, and quay furniture along the docks.\n"
            + "Click reads the area aimed at; click again inside it places. Alt + wheel or [ ]: its size, then how busy. N: another layout. Esc: let it go. Ctrl + Z: take the last back.\n"
            + "I: the wood they are made in, their docks' or one you know.\n"
            + "On one preview: middle click takes it away, Shift + wheel turns it, H swaps it, Shift + N lays its scene out again.\n"
            + "Levels the ground a little under big pieces and wears it where people work and walk (P: leave the ground alone). Keeps lanes, doors, ladders, stations and paths clear.";

        public const string NoAim = "Aim at the ground, a dock or the water within reach";
        public const string Placing = "Still placing the last decorations";
        public const string NothingFits = "Nothing fits here: no open ground, dock edge or shore clear of lanes, paths and doors";
        public const string NoKinds = "No dockside decorations are loaded";
        public const string Again = "Still laying that scene out again";
        public const string Nowhere = "That scene fits nowhere else here";
        public const string NoTurn = "It fits turned no other way there";
        public const string Fixed = "It stands against its edge or wall and cannot be turned";
        public const string NoSwap = "Nothing else fits in its place";
        public const string NoAgain = "The quay's furniture goes with the dock: middle click takes one away, H puts another in its place";

        private static readonly string[] Densities = { "A few touches", "A light yard", "A working yard", "A busy yard", "A bustling yard" };

        /// <summary>The lines while aiming.</summary>
        public static string Aiming(float half) =>
            $"<b>{Name}</b>: an area {half * 2f:0} m across\n"
            + $"Click reads it · Alt + wheel or [ ]: its size ({KwDecorSession.MinHalf * 2f:0} to {KwDecorSession.MaxHalf * 2f:0} m) · the wheel zooms as usual";

        /// <summary>The lines while a locked area is read (its share done) or its layout worked out (a share under 0).</summary>
        public static string Working(float share) =>
            (share >= 0f ? $"<b>{Name}</b>: reading the area... {share * 100f:0}%" : $"<b>{Name}</b>: laying out the yard...") + "\nEsc lets it go";

        /// <summary>The lines once the layout shows: how busy, the scenes and pieces, the cost, the keys.</summary>
        public static string Ready(Player player, List<KwDecorPlan> shown, KwDecorLayout layout, KwGroundMap? ground, KwDecorPlan? aimed)
        {
            List<Piece.Requirement> sum = KwDecorCost.Sum(shown);
            string? station = KwDecorCost.MissingStation(player, shown);
            string pay = station != null ? $"<color=#ff7a6a>Needs a {Localize(station)} in range</color>"
                : KwDecorCost.CanPay(player, sum) ? "Click places them" : "<color=#ff7a6a>Not enough for all</color>: Shift + click places what you can pay for";
            return $"<b>{Name}</b>: {Busy(layout, shown.Count)}: {List(layout.Names(shown))}, {Pieces(shown.Count)}\n"
                + $"Cost: {KwDecorCost.Text(player, sum)}\n{pay} · Alt + wheel or [ ]: more or fewer · N: another layout · Esc lets it go\n{Wood(layout)}\n{Ground(layout, shown, ground)}{Aimed(layout, aimed)}";
        }

        // What the decorations are made of.
        private static string Wood(KwDecorLayout layout) => layout.Wood == null
            ? "Wood: each goes with the dock it stands on, plain wood elsewhere · I: all in one wood"
            : $"Wood: all in {layout.Wood.Words} · I: another";

        // What will be done to the ground, before it is.
        private static string Ground(KwDecorLayout layout, List<KwDecorPlan> shown, KwGroundMap? ground)
        {
            if (!layout.GroundWork)
                return "The ground is left alone · P: work it as well";
            if (ground == null || !ground.Any)
                return "Nothing to do to the ground here";
            int pads = KwDecorWorn.Pads(layout, shown).Count;
            string level = pads == 0 ? "" : pads == 1 ? "levelled a little in 1 place" : $"levelled a little in {pads} places";
            string worn = ground.Worn > 0 ? "worn to dirt where people work and walk" : "";
            return $"<color=#e0b070>The ground will change</color>: {level}{(level.Length > 0 && worn.Length > 0 ? ", " : "")}{worn} · P: leave the ground alone";
        }

        // The one preview aimed at and what can be done with it.
        private static string Aimed(KwDecorLayout layout, KwDecorPlan? plan)
        {
            if (plan == null)
                return KwDecorEdits.Any ? $"\nAim at one to change it · {UndoKey}: the last change back" : "\nAim at one to change it";
            string turn = KwDecorEdits.Turns(plan) ? " · Shift + wheel: turn it" : "", again = plan.Group >= 0 && layout.SceneOf(plan.Group) != null ? " · Shift + N: this scene again" : "";
            return $"\n<color=#ffd24d>{Localize(KwDockWoods.Name(plan.Kind.Def, plan.Wood))}</color> ({layout.NameOf(plan.Group)}) · Middle click: take it away{turn} · H: another in its place{again}"
                + (KwDecorEdits.Any ? $" · {UndoKey}: the last change back" : "");
        }

        /// <summary>The lines when nothing fits, or every preview was taken away.</summary>
        public static string Nothing()
        {
            string back = KwDecorEdits.Any ? $" · {UndoKey}: the last change back" : "";
            return NothingFits + (KwDecorSession.GroundWork ? "" : "\nThe ground is left alone · P: level it where it must be") + "\nN: another layout · Esc lets the area go" + back;
        }

        // "A busy yard (4 of 5)", and whether turning it up would add anything.
        private static string Busy(KwDecorLayout layout, int count)
        {
            int density = KwDecorSession.Density;
            string more = density < KwDecorLayout.Densities && layout.Shown(KwDecorLayout.Densities).Count == count ? ", nothing more fits" : "";
            return $"{Densities[density - 1]} ({density} of {KwDecorLayout.Densities}{more})";
        }

        private static string Pieces(int count) => count == 1 ? "1 piece" : $"{count} pieces";

        // "a, b and c".
        private static string List(List<string> names)
        {
            StringBuilder text = new StringBuilder();
            for (int n = 0; n < names.Count; n++)
                text.Append(n == 0 ? "" : n == names.Count - 1 ? " and " : ", ").Append(names[n]);
            return text.ToString();
        }

        public static string Localize(string text) => Localization.instance != null ? Localization.instance.Localize(text) : text;
    }
}
