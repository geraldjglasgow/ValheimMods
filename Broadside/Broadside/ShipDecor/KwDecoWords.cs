namespace Broadside
{
    /// <summary>What the ship decorations say: where each goes, and why its ghost is refused somewhere else.</summary>
    public static class KwDecoWords
    {
        public const string Free = "Hold Shift to place it freely.";

        /// <summary>Where a decoration goes, for its description.</summary>
        public static string Goes(KwDecoMount mount) => mount switch
        {
            KwDecoMount.Rail => $"Stands on a railing, square to it. {Free}",
            KwDecoMount.Mast => $"Goes on a mast or a post. {Free}",
            KwDecoMount.Wall => $"Hangs on a wall. {Free}",
            KwDecoMount.Ceiling => $"Hangs under a deck, a ceiling or a yard. {Free}",
            KwDecoMount.Side => $"Hangs over a ship's side. {Free}",
            _ => $"Stands on a deck, a floor or a table, square to the ship. {Free}",
        };

        /// <summary>Why a ghost is refused where it is aimed.</summary>
        public static string Refused(KwDecoMount mount) => mount switch
        {
            KwDecoMount.Rail => "Aim at the top of a railing (hold Shift to place it freely)",
            KwDecoMount.Mast => "Aim at a mast or a post (hold Shift to place it freely)",
            KwDecoMount.Wall => "Aim at a wall (hold Shift to place it freely)",
            KwDecoMount.Ceiling => "Aim at the underside of a deck, a ceiling or a yard (hold Shift to place it freely)",
            KwDecoMount.Side => "Aim at the edge of the ship's side, a hull's outside or a wall (hold Shift to place it freely)",
            _ => "Aim at a deck or a floor (hold Shift to place it freely)",
        };
    }
}
